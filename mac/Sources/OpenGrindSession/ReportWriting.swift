import Foundation
import OpenGrindCore

/// The report call, as the session makes it at the end of an interview and as History's
/// "Write Report" makes it later: the answer is fetched, then counted and logged by the caller,
/// then read. A report cut off at the token limit, refused or unreadable is billed in full,
/// and `ReportGenerator.generate` would throw that completion away when reading fails.
struct ReportCall {
    let generator: ReportGenerator
    let model: any ChatModel

    /// The model's answer, not yet read. The final whiteboard's picture goes only to a model
    /// that can see it.
    func complete(_ input: ReportInput) async throws -> ChatCompletion {
        try await model.complete(try generator.request(for: input, images: model.acceptsImages(model: generator.model)))
    }

    /// Reads the answer and copies its quotes from what they cite in the session. A report read
    /// leniently (a near-miss value mapped, a bad entry dropped) is kept, with a notice for the log
    /// that says what was repaired; a citation that names nothing shown is removed, with a notice
    /// that counts them.
    func read(_ completion: ChatCompletion, for input: ReportInput) throws -> (report: Report, notices: [SessionEvent.Kind]) {
        let report = try generator.read(completion, for: input)
        var notices: [SessionEvent.Kind] = []
        if !report.decodingRepairs.isEmpty {
            notices.append(.notice(notice: EngineNotice(
                at: input.elapsed, kind: .modelError, message: "The report model's answer needed \(report.decodingRepairs.summary)")))
        }
        if let check = report.quoteCheck, check.dropped > 0 {
            notices.append(.notice(notice: EngineNotice(
                at: input.elapsed, kind: .modelError,
                message: "The report's quotes: \(check.dropped) of \(check.checked) cited nothing in the session, dropped")))
        }
        return (report, notices)
    }

    /// Learn's summary instead of the report: the same model and settings, its own prompt.
    func completeSummary(_ input: ReportInput) async throws -> ChatCompletion {
        let summary = try LearnSummaryGenerator(generator)
        return try await model.complete(try summary.request(for: input, images: model.acceptsImages(model: generator.model)))
    }

    func readSummary(_ completion: ChatCompletion, at elapsed: TimeInterval) throws -> (summary: LearnSummary, repairs: SessionEvent.Kind?) {
        let summary = try LearnSummaryGenerator(generator).parse(completion)
        guard !summary.decodingRepairs.isEmpty else { return (summary, nil) }
        return (summary, .notice(notice: EngineNotice(
            at: elapsed, kind: .modelError, message: "The summary model's answer needed \(summary.decodingRepairs.summary)")))
    }

    /// The call's line in `events.jsonl`, like the engine's model calls, so the log alone
    /// accounts for every billed token.
    static func logLine(_ completion: ChatCompletion) -> SessionEvent.Kind {
        .modelCall(
            purpose: .report, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
            timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime)
    }
}

extension SessionOutcome {
    /// `reportError` while the report is being written. The outcome is rewritten when the call
    /// returns, so this is only read back if OpenGrind stopped first (a crash, a forced quit).
    public static let reportPending =
        "Report pending: OpenGrind stopped while the report was being written. Everything it needs was saved."

    /// `reportError` when the report was abandoned because the app quit while it was being
    /// written (`InterviewSession.end(generateReport: false)` while finishing).
    public static let reportSkippedAtQuit =
        "Report skipped at quit: OpenGrind quit while the report was being written. Everything it needs was saved."

    /// An outcome rebuilt from a saved report input, for a session whose `outcome.json` was
    /// never written (a build older than the pending outcome, or a crash while saving). Cost
    /// and latency are unknown and start empty.
    public static func provisional(from input: ReportInput, endedAt: Date, reportError: String?) -> SessionOutcome {
        SessionOutcome(
            endedAt: endedAt, endReason: input.endReason, elapsed: input.elapsed,
            lastPhase: input.phaseTimeline.last { $0.phase != .ended }?.phase ?? .notStarted, overall: nil,
            reportError: reportError, lastRun: input.testRuns.last.map { TestTally($0.result) },
            cost: .empty, latency: .empty, finalLanguage: input.languageSwitches == nil ? nil : input.finalLanguage)
    }
}

extension SessionStore {
    /// Writes the report for a saved session that has none (History's "Write Report": the
    /// report failed, was skipped, or the app quit), from its `report-input.json`.
    ///
    /// The call is added to the saved cost summary and logged in `events.jsonl` before the
    /// answer is read, and the outcome is saved either way, so a billed report that can't be
    /// read is still counted on disk, with its error. A missing `outcome.json` is rebuilt from
    /// the report input. If the call itself fails nothing is written: nothing is known to have
    /// been billed.
    ///
    /// - Parameter choice: the report model as the settings name it. With it, a call that fails
    ///   outright is saved as the outcome's `reportFailure` (nothing billed, nothing else
    ///   written), so the report screen can say why after a restart too.
    public func writeReport(id: String, generator: ReportGenerator, model: any ChatModel, choice: RoleModel? = nil) async throws -> Report {
        let saved = try load(id: id)
        guard let input = saved.reportInput else { throw SessionError.noReportInput }
        let directory = saved.directory
        var outcome = saved.entry.outcome ?? .provisional(
            from: input, endedAt: saved.entry.record.startedAt.addingTimeInterval(input.elapsed), reportError: nil)
        let call = ReportCall(generator: generator, model: model)
        let completion: ChatCompletion
        do {
            completion = try await call.complete(input)
        } catch {
            if let choice, !(error is CancellationError) {
                outcome.reportError = ErrorText.describe(error)
                outcome.reportFailure = ModelFailure(error, role: .report, choice: choice)
                try? directory.writeOutcome(outcome)
            }
            throw error
        }
        outcome.cost.record(completion.usage, model: completion.model, purpose: .report)
        directory.append(ReportCall.logLine(completion), at: input.elapsed)
        do {
            let (report, notices) = try call.read(completion, for: input)
            for notice in notices { directory.append(notice, at: input.elapsed) }
            try directory.writeReport(report)
            outcome.overall = report.overall
            outcome.reportError = nil
            outcome.reportFailure = nil
            try directory.writeOutcome(outcome)
            return report
        } catch {
            outcome.reportError = ErrorText.describe(error)
            outcome.reportFailure = choice.map { ModelFailure(error, role: .report, choice: $0) }
            try? directory.writeOutcome(outcome)
            throw error
        }
    }
}

extension SessionStore {
    /// Writes Learn's summary for a saved session that has none (History's "Write summary"),
    /// from its `report-input.json`, the way `writeReport(id:…)` writes a report: counted and
    /// logged before it is read, the outcome saved either way.
    public func writeSummary(id: String, generator: ReportGenerator, model: any ChatModel, choice: RoleModel? = nil) async throws -> LearnSummary {
        let saved = try load(id: id)
        guard let input = saved.reportInput else { throw SessionError.noReportInput }
        let directory = saved.directory
        var outcome = saved.entry.outcome ?? .provisional(
            from: input, endedAt: saved.entry.record.startedAt.addingTimeInterval(input.elapsed), reportError: nil)
        let call = ReportCall(generator: generator, model: model)
        let completion: ChatCompletion
        do {
            completion = try await call.completeSummary(input)
        } catch {
            if let choice, !(error is CancellationError) {
                outcome.reportError = ErrorText.describe(error)
                outcome.reportFailure = ModelFailure(error, role: .report, choice: choice)
                try? directory.writeOutcome(outcome)
            }
            throw error
        }
        outcome.cost.record(completion.usage, model: completion.model, purpose: .report)
        directory.append(ReportCall.logLine(completion), at: input.elapsed)
        do {
            let (summary, repairs) = try call.readSummary(completion, at: input.elapsed)
            if let repairs { directory.append(repairs, at: input.elapsed) }
            try directory.writeSummary(summary)
            outcome.pattern = summary.patternName
            outcome.reportError = nil
            outcome.reportFailure = nil
            try directory.writeOutcome(outcome)
            return summary
        } catch {
            outcome.reportError = ErrorText.describe(error)
            outcome.reportFailure = choice.map { ModelFailure(error, role: .report, choice: $0) }
            try? directory.writeOutcome(outcome)
            throw error
        }
    }

    /// The learner's earlier problems for Learn's prompts, from History: one per problem, newest
    /// first, at most `limit`, with how each was met in the order Learn, Practice, Interview.
    /// `topics` gives a problem's topics (the catalogue's), when known.
    public static func priorProblems(
        from history: [SessionHistoryEntry], excluding problemID: String, topics: (String) -> [String] = { _ in [] },
        limit: Int = 12
    ) -> [PriorProblem] {
        var order: [String] = []
        var kinds: [String: Set<SessionKind>] = [:]
        var titles: [String: String] = [:]
        for entry in history where entry.isComplete && entry.problem.id != problemID {
            let id = entry.problem.id
            if kinds[id] == nil { order.append(id); titles[id] = entry.problem.title }
            kinds[id, default: []].insert(entry.kind)
        }
        let words: [SessionKind: String] = [.learn: "learned", .practice: "practiced", .interview: "interviewed"]
        return order.prefix(limit).map { id in
            PriorProblem(
                title: titles[id] ?? id, topics: topics(id),
                how: [SessionKind.learn, .practice, .interview].filter { kinds[id]?.contains($0) == true }.compactMap { words[$0] })
        }
    }
}

extension SessionDirectory {
    /// Appends one line to `events.jsonl` after the interview (its clock reading is 0: there is
    /// no interview clock any more). Best effort, like the session's own log.
    func append(_ kind: SessionEvent.Kind, at elapsed: TimeInterval) {
        guard let sink = try? JSONLinesEventSink(url: eventsURL) else { return }
        sink.record(SessionEvent(t: elapsed, clock: 0, kind: kind))
        sink.close()
    }
}
