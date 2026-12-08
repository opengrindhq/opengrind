import Foundation
import OpenGrindCore
import OpenGrindSession

/// Writes a simulation's results: the same files an app session has (`config.json`,
/// `events.jsonl`, `transcript.json`, `code/`, `notebook.json`, `report-input.json`,
/// `report.json`, `outcome.json`), so the app's `SessionStore` can read them, plus
/// `transcript.md`, `report.md` and `simulation.json` (the candidate's moves and every model
/// call with its real latency).
enum SimulationOutput {
    struct Description: Codable {
        var problem: String
        var persona: String
        var channel: String
        var speed: String
        var talker: String
        var thinker: String
        var candidate: String
        var report: String
        /// Which board the session ran on, as a line; nil when the run did not say.
        var board: String?
    }

    struct SimulationFile: Codable {
        var description: Description
        var counters: CountersFile
        var realSeconds: TimeInterval
        var realSecondsWaitingForModels: TimeInterval
        var calls: [ModelActivity.Call]
        var moves: [CandidateMove]
    }

    struct CountersFile: Codable {
        var interviewerLines: Int
        var talkerReplies: Int
        var waits: Int
        var cutIns: Int
        var nudges: Int
        var endReason: String?
    }

    static func write(_ result: SimulationResult, description: Description, settings: OpenGrindSettings, to url: URL) throws {
        let directory = SessionDirectory(url: url)
        let input = result.reportInput
        let config = input.config
        var record = SessionRecord(
            sessionID: UUID(), startedAt: Date(timeIntervalSince1970: result.startedAt.timeIntervalSince1970.rounded(.down)),
            problem: SessionProblem(result.dossier), isRandom: false, language: config.language,
            durationMinutes: config.durationMinutes, strictness: config.strictness, mode: config.mode,
            interviewerName: config.interviewerName, candidateName: "simulated (\(result.config.persona.label))",
            settings: settings, voiceUsed: nil)
        if config.isLearning { record.kind = config.isHelp ? .help : .learn }
        try directory.writeRecord(record)
        try directory.writeTranscript(input.transcript)
        try directory.writeCode(input.codeTimeline, language: config.language)
        if let notebook = input.finalNotebook { try directory.writeNotebook(notebook) }
        try directory.writeReportInput(input)
        if let report = result.report { try directory.writeReport(report) }
        if let summary = result.summary { try directory.writeSummary(summary) }
        var outcome = SessionOutcome(
            endedAt: Date(timeIntervalSince1970: Date().timeIntervalSince1970.rounded(.down)),
            endReason: result.snapshot.endReason ?? input.endReason, elapsed: input.elapsed,
            lastPhase: input.phaseTimeline.last { $0.phase != .ended }?.phase ?? .notStarted, overall: result.report?.overall,
            reportError: result.reportError, lastRun: input.testRuns.last.map { TestTally($0.result) }, cost: result.cost,
            latency: result.latency)
        outcome.pattern = result.summary?.patternName
        try directory.writeOutcome(outcome)

        let markdown = header(result, description) + "\n## Transcript\n\n" + TranscriptMarkdown.render(
            transcript: input.transcript, phases: input.phaseTimeline,
            code: result.moves.compactMap { move in move.code.map { TranscriptMarkdown.CodeMoment(at: move.codeAt ?? move.at, code: $0) } },
            language: config.language, interviewerName: config.interviewerName,
            candidateName: config.isLearning ? "Learner" : "Candidate",
            notes: result.moves.compactMap { move in move.unreadable.map { _ in (move.at, "[the candidate's reply couldn't be read]") } }
                + lessonNotes(result),
            format: result.dossier.format, round: result.dossier.designRound)
        try Data(markdown.utf8).write(to: url.appending(path: "transcript.md"))
        if let report = result.report {
            try Data(ReportMarkdown.render(report, title: result.dossier.title, language: config.language).utf8)
                .write(to: url.appending(path: "report.md"))
        }
        if let summary = result.summary {
            let fence = config.language == .cpp ? "cpp" : config.language.rawValue
            try Data("# \(result.dossier.title): summary\n\n\(summary.markdown(fence: fence))\n".utf8)
                .write(to: url.appending(path: "summary.md"))
        }

        let counters = result.counters
        let file = SimulationFile(
            description: description,
            counters: CountersFile(
                interviewerLines: counters.linesFinished, talkerReplies: counters.replies, waits: counters.waits,
                cutIns: counters.cutIns, nudges: counters.nudges, endReason: counters.ended?.rawValue),
            realSeconds: result.realSeconds, realSecondsWaitingForModels: result.frozenRealSeconds, calls: result.calls,
            moves: result.moves)
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        encoder.dateEncodingStrategy = .iso8601
        try encoder.encode(file).write(to: url.appending(path: "simulation.json"))

        if let board = result.board {
            let lines = JSONEncoder()
            lines.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
            var out = Data()
            for entry in result.cues {
                out.append(try lines.encode(entry))
                out.append(Data("\n".utf8))
            }
            try out.write(to: url.appending(path: "cues.jsonl"))
            try board.writeCalls(to: url.appending(path: "board-calls.jsonl"))
        }
    }

    /// A walkthrough's marks in the transcript: each step the lesson moved to, each time the learner spoke over a line and what
    /// came of it, the engine's verdict on interruptions it heard (barge-in, backchannel, noise), a pause, and what went up on the
    /// board as its word was said. Empty for any other session.
    static func lessonNotes(_ result: SimulationResult) -> [(at: TimeInterval, text: String)] {
        guard result.events.contains(where: { if case .lessonStep = $0.kind { true } else { false } }) else { return [] }
        var notes: [(at: TimeInterval, text: String)] = []
        for event in result.events {
            switch event.kind {
            case .lessonStep(let number, let title): notes.append((event.t, "— step \(number): \(title) —"))
            case .lessonNote(_, let by, let text): notes.append((event.t, "[the reply's note: \(by)\(text.map { ", \"\($0)\"" } ?? "")]"))
            case .bargeIn(let outcome, let heard): notes.append((event.t, "[the engine heard \"\(heard)\" over the teacher and decided: \(outcome)]"))
            case .backchannel: notes.append((event.t, "[a backchannel: the teacher carries on]"))
            case .fragmentDropped(let text, let reason): notes.append((event.t, "[dropped (\(reason)): \"\(text)\"]"))
            case .paused: notes.append((event.t, "[paused]"))
            case .resumed: notes.append((event.t, "[resumed]"))
            default: break
            }
        }
        for move in result.moves {
            if let over = move.spokeOverAfter {
                let cut = move.teacherStoppedAfter.map { "the teacher stopped after: \"\($0)\"" } ?? "the teacher kept talking"
                notes.append((move.at + over, String(format: "[the learner spoke over the teacher, %.0f s into its line; %@]", over, cut)))
            } else if move.spokeAfterLine == true {
                notes.append((move.at, "[the learner waited for the end of the line, then spoke]"))
            }
            if move.pressedGoOn == true { notes.append((move.at, "[the learner pressed Go on]")) }
        }
        for cue in result.cues {
            guard let drawn = cue.drawnAt else { continue }
            let failed = cue.page.map { !$0.ok } == true ? " (the page refused it: \(cue.page?.code ?? "?"))" : ""
            notes.append((drawn, "[board: \(cue.cue)\(failed)]"))
        }
        return notes
    }

    /// A walkthrough's row: the steps in the order the lesson moved to them, and how the learner's speech went. Nil for any other session.
    static func lessonLine(_ result: SimulationResult) -> String? {
        let steps = result.events.compactMap { event -> Int? in
            if case .lessonStep(let number, _) = event.kind { number } else { nil }
        }
        guard !steps.isEmpty else { return nil }
        let spokenOver = result.moves.filter { $0.spokeOverAfter != nil }
        let cut = spokenOver.filter { $0.teacherStoppedAfter != nil }.count
        let spoke = result.moves.filter { !$0.say.isEmpty }.count
        let backchannels = result.events.filter {
            switch $0.kind {
            case .backchannel: true
            case .bargeIn(let outcome, _): outcome == "backchannel"
            default: false
            }
        }.count
        let goOns = result.moves.filter { $0.pressedGoOn == true }.count
        var line = "steps in order: \(steps.map(String.init).joined(separator: " "))"
        let repeats = Dictionary(grouping: steps, by: { $0 }).filter { $0.value.count > 1 }.keys.sorted()
        if !repeats.isEmpty { line += " (step \(repeats.map(String.init).joined(separator: ", ")) more than once)" }
        line += "; the learner spoke \(spoke) times, \(spokenOver.count) over a line (\(cut) of them stopped it), \(backchannels) backchannels heard"
        if goOns > 0 { line += ", \(goOns) Go ons" }
        let notes = result.events.compactMap { event -> String? in if case .lessonNote(_, let by, _) = event.kind { by } else { nil } }
        if !notes.isEmpty {
            let counts = Dictionary(grouping: notes, by: { $0 }).mapValues(\.count)
            line += "; notes by " + counts.sorted { $0.key < $1.key }.map { "\($0.key) \($0.value)" }.joined(separator: ", ")
        }
        return line
    }

    /// The board row: which board, and what became of the cues.
    static func boardLine(_ result: SimulationResult, _ description: Description) -> String? {
        guard let note = description.board else { return nil }
        guard let board = result.board else { return note }
        let cues = result.cues
        func codes(_ list: [String?]) -> String {
            let counts = Dictionary(grouping: list.map { $0 ?? "?" }, by: { $0 }).mapValues(\.count)
            return counts.sorted { $0.value > $1.value || ($0.value == $1.value && $0.key < $1.key) }
                .map { "\($0.key) \($0.value)" }.joined(separator: ", ")
        }
        let refused = cues.filter { $0.reader == .refused }
        let accepted = cues.filter { $0.reader == .accepted }
        let drawn = accepted.filter { $0.seq != nil }
        let pageRefused = drawn.compactMap(\.page).filter { !$0.ok }
        var line = "\(note); \(cues.count) cues read: \(accepted.count) accepted, \(refused.count) refused by the reader"
        if !refused.isEmpty { line += " (\(codes(refused.map(\.code))))" }
        line += "; \(drawn.count) reached their word"
        if board.page != nil {
            line += ", \(pageRefused.count) refused by the page after their word"
            if !pageRefused.isEmpty { line += " (\(codes(pageRefused.map(\.code))))" }
            // The pre-flight: each tag's verdict once, and the tags drawn as a fix or a repair.
            var verdicts: [String] = []
            var seen = Set<String>()
            for cue in accepted where cue.preflight != nil && seen.insert(cue.tag).inserted {
                verdicts.append(cue.preflight.map { $0.hasPrefix("refused ") ? String($0.split(separator: ",", maxSplits: 1).last ?? "").trimmingCharacters(in: .whitespaces) : $0 } ?? "?")
            }
            if !verdicts.isEmpty { line += "; trials: \(codes(verdicts))" }
        }
        // The drawer: each draw's result, real time and cost (boardDraw).
        let draws: [(result: String, ms: Double, cost: Double?)] = result.events.compactMap {
            if case .boardDraw(_, let r, let ms, _, _, let cost, _, _) = $0.kind { (r, ms, cost) } else { nil }
        }
        if !draws.isEmpty {
            let cost = draws.compactMap(\.cost).reduce(0, +)
            line += String(format: "; draws: %@, %.1f s longest, $%.3f", codes(draws.map(\.result)), (draws.map(\.ms).max() ?? 0) / 1000, cost)
        }
        if let failure = board.openFailure { line += "; the board did not open: \(failure)" }
        return line
    }

    /// The table at the top of `transcript.md` and the end-of-run summary.
    static func header(_ result: SimulationResult, _ description: Description) -> String {
        let input = result.reportInput
        let phases = input.phaseTimeline.filter { $0.phase != .notStarted }
            .map { "\($0.phase.name(for: result.dossier.format, round: result.dossier.designRound)) \(Terminal.clock($0.at))" }.joined(separator: " · ")
        let runs = input.testRuns.map { "\($0.result.passedCount)/\($0.result.testedCases.count) at \(Terminal.clock($0.at))" }
        let c = result.counters
        let candidateTurns = input.transcript.filter { $0.speaker == .candidate }.count
        var rows: [(String, String)] = [
            ("Problem", description.problem),
            ("Candidate", description.candidate),
            (input.config.isLearning ? "Mentor" : "Interviewer", "talker \(description.talker); thinker \(description.thinker)"),
            ("Channel", "\(description.channel), \(description.speed) time"),
            ("Length", (input.config.isLearning ? "no time limit (capped at \(Int(input.config.durationMinutes)) min)" : "\(Int(input.config.durationMinutes)) min planned")
                + ", \(Terminal.clock(input.elapsed)) used; ended: \(c.ended?.rawValue ?? "stopped by the simulator")"),
            ("Phases", phases),
            ("Turns", "\(c.linesFinished) interviewer lines, \(candidateTurns) candidate turns, \(c.waits) waits, \(c.cutIns) cut-ins, \(c.nudges) nudges"),
            ("Test runs", runs.isEmpty ? "none" : runs.joined(separator: ", ")),
            ("Hints given", "\(input.hintLevelGiven)"),
        ]
        if let lesson = lessonLine(result) { rows.append(("Lesson", lesson)) }
        if let report = result.report {
            rows.append(("Report", "\(report.overall.displayName): \(report.headline)"))
        } else if let summary = result.summary {
            rows.append(("Summary", "\(summary.pattern.name): \(summary.keyInsight)"))
        } else if let error = result.reportError {
            rows.append((input.config.isLearning ? "Summary" : "Report", "failed: \(error)"))
        }
        if let board = boardLine(result, description) { rows.append(("Board", board)) }
        rows.append(("Real time", String(format: "%.0f s (%.0f s waiting for the interviewer's models)", result.realSeconds, result.frozenRealSeconds)))
        rows.append(("Model latency", latencyLine(result.calls)))
        let kind = input.config.isLearning ? "Learn session" : "interview"
        var out = "# \(result.dossier.title): simulated \(kind) (\(result.config.persona.label))\n\n| | |\n|---|---|\n"
        for (key, value) in rows { out += "| \(key) | \(value.replacingOccurrences(of: "|", with: "\\|")) |\n" }
        return out
    }

    /// "talker: median first token 0.42 s, total 1.1 s (37 calls); thinker: …"
    static func latencyLine(_ calls: [ModelActivity.Call]) -> String {
        let order: [ChatRequest.Purpose] = [.talker, .thinker, .simulatedCandidate, .report]
        return order.compactMap { purpose -> String? in
            let these = calls.filter { $0.purpose == purpose && $0.outcome == .completed }
            guard !these.isEmpty else { return nil }
            let ttft = Stats.median(these.compactMap(\.firstToken)).map { String(format: "%.2f s", $0) } ?? "—"
            let total = Stats.median(these.compactMap(\.total)).map { String(format: "%.1f s", $0) } ?? "—"
            let failed = calls.filter { $0.purpose == purpose && $0.outcome == .failed }.count
            var line = "\(purpose.rawValue): first token \(ttft), total \(total) (median of \(these.count)\(failed > 0 ? ", \(failed) failed" : ""))"
            // Interview time a call took: zero when the clock waits for it, the lag otherwise.
            let lags = these.compactMap { call in call.interviewEnd.flatMap { end in call.interviewStart.map { end - $0 } } }
            if purpose == .thinker, let lag = Stats.median(lags), lag > 0.5 {
                line += String(format: ", notes %.0f s of interview time late", lag)
            }
            return line
        }.joined(separator: "; ")
    }
}
