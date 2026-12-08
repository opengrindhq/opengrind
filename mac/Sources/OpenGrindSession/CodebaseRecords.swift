import Foundation
import OpenGrindCore

/// A Codebase attempt on disk: an attempt like any other (`config.json`, `practice.json`, `project/`), plus its
/// work log, one line per action as `formats/worklog.schema.json` has it, and `codebase.json` with the chat, the explain
/// answers and the runs.
extension SessionDirectory {
    public var workLogURL: URL { url.appending(path: "worklog.jsonl", directoryHint: .notDirectory) }
    public var codebaseURL: URL { url.appending(path: "codebase.json", directoryHint: .notDirectory) }
    /// The Interview's report, or a With AI practice's review once asked for.
    public var codebaseReportURL: URL { url.appending(path: "codebase-report.json", directoryHint: .notDirectory) }

    public func writeCodebaseReport(_ report: CodebaseReport) throws {
        try SessionJSON.write(report, to: codebaseReportURL)
    }

    public func readCodebaseReport() -> CodebaseReport? {
        try? SessionJSON.read(CodebaseReport.self, from: codebaseReportURL)
    }

    public func writeCodebase(_ attempt: CodebaseAttempt) throws {
        try Data(attempt.workLog.jsonLines().utf8).write(to: workLogURL, options: .atomic)
        try SessionJSON.write(attempt, to: codebaseURL)
    }

    public func readCodebase() -> CodebaseAttempt? {
        try? SessionJSON.read(CodebaseAttempt.self, from: codebaseURL)
    }

    /// `resume.json`: a Codebase practice kept to resume. Its being there, with no `practice.json`, is what makes the attempt
    /// unfinished rather than interrupted.
    public var resumeURL: URL { url.appending(path: "resume.json", directoryHint: .notDirectory) }

    public func writeResume(_ resume: CodebaseResume) throws {
        try SessionJSON.write(resume, to: resumeURL)
    }

    public func readResume() -> CodebaseResume? {
        try? SessionJSON.read(CodebaseResume.self, from: resumeURL)
    }
}

/// What a kept Codebase practice needs beyond `codebase.json` to open its room again as it was left, and what History and the
/// start sheet say about it without reading the whole attempt. Only practice is kept: an Interview, the online assessment and a
/// help session end when they are left (`PracticeModel.keepsToResume`).
public struct CodebaseResume: Codable, Sendable, Hashable {
    /// How many of the format's steps are open, and how many it has: "step 2 of 3".
    public var step: Int
    public var steps: Int
    /// Seconds of the practice so far, on its own clock: the room carries on from here.
    public var seconds: TimeInterval
    /// The phases the gate passed (a run that passed every test of the open phases): the attempt keeps the judge's, empty before
    /// Finish.
    public var gatePassed: [String]
    /// The editor's tabs and the file on screen.
    public var openFiles: [String]
    public var activeFile: String
    /// Explain answers typed and not yet submitted.
    public var answerDrafts: [String: String]
    /// On your own: the keys already shown, by question id.
    public var revealedKeys: [String: String]
    /// The Markdown files shown as formatted reading text.
    public var reading: [String]
    /// The help sessions joined so far, oldest first: the attempt counts as with help.
    public var helpSessions: [String]
    /// The plan's card was closed once: the room opens on the code, not the plan.
    public var kickoffClosed: Bool
    public var updatedAt: Date

    /// Which Codebase rooms are kept to resume when they are left: practice only. The real round can't be paused, but a practice can.
    /// An Interview's interviewer can't wait, and the online assessment is timed as the real one is: each ends when it is left, as
    /// before. A help session is a session of its own, saved when it ends, and never kept.
    public static func keeps(interview: Bool, assessment: Bool) -> Bool { !interview && !assessment }

    public init(
        step: Int, steps: Int, seconds: TimeInterval, gatePassed: [String], openFiles: [String], activeFile: String,
        answerDrafts: [String: String] = [:], revealedKeys: [String: String] = [:], reading: [String] = [], helpSessions: [String] = [],
        kickoffClosed: Bool = true, updatedAt: Date = Date()
    ) {
        self.step = step; self.steps = steps; self.seconds = seconds; self.gatePassed = gatePassed; self.openFiles = openFiles
        self.activeFile = activeFile; self.answerDrafts = answerDrafts; self.revealedKeys = revealedKeys; self.reading = reading
        self.helpSessions = helpSessions; self.kickoffClosed = kickoffClosed; self.updatedAt = updatedAt
    }
}

/// A kept practice as the start sheet and History offer it: its directory, the attempt and how to open it again.
public struct CodebaseKept: Sendable {
    public var entry: SessionHistoryEntry
    public var resume: CodebaseResume
    public var attempt: CodebaseAttempt

    public var directory: SessionDirectory { SessionDirectory(url: entry.directory) }
    public var format: CodebaseFormat { attempt.format }
    public var language: CodeLanguage { attempt.language }
    public var startedAt: Date { entry.record.startedAt }
}

extension SessionStore {
    /// Keeps a Codebase practice to resume, as it is now: the first time (`into` nil) a session directory with the practice's
    /// record, then the same one again. `codebase.json` and the work log are written first and `resume.json` last, so a crash
    /// between leaves the one before. No `practice.json`: the attempt counts for nothing until it is finished.
    public func keepCodebasePractice(
        _ attempt: CodebaseAttempt, resume: CodebaseResume, question: CodebaseQuestion, startedAt: Date, candidateName: String?,
        settings: OpenGrindSettings, into kept: SessionDirectory? = nil
    ) throws -> SessionDirectory {
        if let kept {
            try kept.writeCodebase(attempt)
            try kept.writeResume(resume)
            return kept
        }
        var record = SessionRecord.practice(
            startedAt: startedAt, problem: question.dossier, isRandom: false, language: attempt.language,
            targetMinutes: Self.codebaseMinutes, candidateName: candidateName, settings: settings)
        record.codebaseFormat = attempt.format
        let directory = try create(record)
        do {
            try directory.writeCodebase(attempt)
            try directory.writeResume(resume)
        } catch {
            try? FileManager.default.removeItem(at: directory.url)
            throw error
        }
        return directory
    }

    /// The newest kept practice on a question (the attempt's own question id), with its attempt; nil when there is none, or its files
    /// can't be read.
    public func keptCodebasePractice(question: String, in history: [SessionHistoryEntry]? = nil) -> CodebaseKept? {
        keptCodebasePractices(question: question, in: history).first
    }

    /// Every kept practice on a question, newest first: Start fresh throws them all away.
    public func keptCodebasePractices(question: String, in history: [SessionHistoryEntry]? = nil) -> [CodebaseKept] {
        (history ?? self.history()).compactMap(Self.kept).filter { $0.attempt.question == question }
    }

    /// A History entry as a kept practice; nil when it isn't one, or its attempt can't be read.
    public static func kept(_ entry: SessionHistoryEntry) -> CodebaseKept? {
        guard let resume = entry.kept, let attempt = SessionDirectory(url: entry.directory).readCodebase() else { return nil }
        return CodebaseKept(entry: entry, resume: resume, attempt: attempt)
    }

    /// Saves a Codebase practice attempt to History; `attempt.format` becomes `attempt.format` in user.db. A practice that was kept
    /// (`kept`) is finished where it was kept: its record stays, and `resume.json` goes once `practice.json` is written.
    public func saveCodebasePractice(
        _ attempt: CodebaseAttempt, question: CodebaseQuestion, startedAt: Date, endedAt: Date = Date(), candidateName: String?,
        settings: OpenGrindSettings, interview: Bool = false, helpSessions: [String] = [], run: AssessmentRunMark? = nil,
        kept: SessionDirectory? = nil
    ) throws -> SessionDirectory {
        var outcome = Self.outcome(attempt, question: question, endedAt: endedAt)
        if interview { outcome.codebaseInterview = true }
        // Help joined: a pass is "Solved with help", and History lists each help session.
        if !helpSessions.isEmpty { outcome.helpSessions = helpSessions }
        if let kept {
            try kept.writeCodebase(attempt)
            try kept.writeProject(attempt.project)
            if let start = question.start[attempt.language] { try kept.writeStart(start) }
            try kept.writePractice(outcome)
            try? FileManager.default.removeItem(at: kept.resumeURL)
            return kept
        }
        var record = SessionRecord.practice(
            startedAt: startedAt, problem: question.dossier, isRandom: false, language: attempt.language,
            targetMinutes: Self.codebaseMinutes, candidateName: candidateName, settings: settings)
        record.codebaseFormat = attempt.format
        record.run = run
        let directory = try savePractice(record, outcome: outcome, project: attempt.project, start: question.start[attempt.language])
        do {
            try directory.writeCodebase(attempt)
        } catch {
            try? FileManager.default.removeItem(at: directory.url)
            throw error
        }
        return directory
    }

    /// A Codebase round is an hour; practice has no clock, so this is only the record's target.
    public static let codebaseMinutes = 60.0

    /// The attempt as History reads every practice. Only the judge's verdict counts: Finish's, when it covered every phase the
    /// format runs, or an assessment's Submit. A run of the round judges no hidden test, so it never counts. Without the hidden
    /// tests nothing counts.
    public static func outcome(_ attempt: CodebaseAttempt, question: CodebaseQuestion, endedAt: Date) -> PracticeOutcome {
        let runsAll = Set(question.phases(for: attempt.format).filter(\.kind.hasTests).map(\.id))
        let lastCoveredAll = attempt.verdict.map { Set($0.phases.map(\.stage)) == runsAll } ?? false
        let lastRun = attempt.verdict.flatMap { run in
            lastCoveredAll && !question.testsMissing && !attempt.format.submits ? PracticeRunTally(run.result, at: run.at) : nil
        }
        var outcome = PracticeOutcome(
            endedAt: Date(timeIntervalSince1970: endedAt.timeIntervalSince1970.rounded()), timeTaken: attempt.seconds, timerUsed: false,
            targetMinutes: codebaseMinutes, lastRun: lastRun, lastSubmit: question.testsMissing ? nil : attempt.submission.map { PracticeRunTally($0.result, at: $0.at) },
            runs: attempt.log.filter { if case .run = $0.action { true } else { false } }.count, submits: attempt.submission == nil ? 0 : 1,
            finalCode: attempt.project.files[attempt.project.entry] ?? "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil,
            continuedFrom: nil)
        outcome.codebaseFormat = attempt.format
        outcome.phasesPassed = attempt.phasesPassed
        return outcome
    }
}

extension ChatModelFactory {
    /// The assistant's models for a With AI format: the assistant role's fast model, and where the format allows
    /// a strong one, the thinker's. Nil for On your own, which never reaches a model. Throws when a key, address or model is
    /// missing, or the plan names no assistant.
    public func makeCodebaseAssistant(for format: CodebaseFormat) throws -> CodebaseAssistantModels? {
        guard let rights = format.assistant else { return nil }
        let fastChoice = settings.models.assistant
        let fast = CodebaseAssistantModels.Choice(client: try makeModel(for: .assistant), model: fastChoice.model, effort: fastChoice.effort)
        guard rights.strongOnRequest else { return CodebaseAssistantModels(fast: fast) }
        let strongChoice = settings.models.thinker
        let strong = CodebaseAssistantModels.Choice(client: try makeModel(for: .thinker), model: strongChoice.model, effort: strongChoice.effort)
        return CodebaseAssistantModels(fast: fast, strong: strong)
    }
}
