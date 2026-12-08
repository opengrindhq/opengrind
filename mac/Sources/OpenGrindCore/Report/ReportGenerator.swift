import Foundation

/// A snapshot of the editor at a moment in the interview.
public struct CodeSnapshot: Codable, Sendable, Hashable {
    /// Seconds since the interview started.
    public var at: TimeInterval
    public var code: String
    /// The editor's language when it isn't the one the interview started in; nil means the
    /// interview's own language (`InterviewConfig.language`), as in every file from before
    /// the language could change.
    public var language: CodeLanguage?
    public init(at: TimeInterval, code: String, language: CodeLanguage? = nil) {
        self.at = at; self.code = code; self.language = language
    }

    /// The snapshot's language, for an interview that started in `initial`.
    public func language(startingWith initial: CodeLanguage) -> CodeLanguage { language ?? initial }
}

/// When a phase began.
public struct PhaseMark: Codable, Sendable, Hashable {
    public var phase: Phase
    /// Seconds since the interview started.
    public var at: TimeInterval
    public init(phase: Phase, at: TimeInterval) { self.phase = phase; self.at = at }
}

/// Everything the report is written from. `InterviewEngine.reportInput()` builds one.
/// One step's lines of a lesson's notes column: its number (from 1) and title in a walkthrough, nil in a lesson without steps.
public struct LessonNotes: Codable, Sendable, Hashable {
    public var step: Int?
    public var title: String?
    public var lines: [String]

    public init(step: Int?, title: String?, lines: [String]) {
        self.step = step; self.title = title; self.lines = lines
    }
}

public struct ReportInput: Codable, Sendable {
    public var config: InterviewConfig
    public var transcript: [TranscriptEntry]
    public var codeTimeline: [CodeSnapshot]
    public var testRuns: [TestRunRecord]
    /// Observations the thinker made during the interview, in order.
    public var evidence: [Notebook.EvidenceNote]
    public var finalNotebook: Notebook?
    public var phaseTimeline: [PhaseMark]
    public var hintLevelGiven: Int
    public var endReason: EndReason?
    /// Interview time actually used, in seconds.
    public var elapsed: TimeInterval
    /// The editor's language changes, in order; nil when there were none (and in every file
    /// from before the language could change). `config.language` stays the starting language.
    public var languageSwitches: [LanguageSwitch]?
    /// The whiteboard as the candidate left it; nil when nothing was left on it (and in every
    /// file from before the board). Its picture is `board.png`, not part of this file.
    public var board: BoardPicture?
    /// The quiet checks of an interview in coding, SQL or a staged Build round,
    /// the final one last. Nil when there were none to make: checks off, no runner, Learn, system
    /// design, a classic Build round, and every file from before them. Empty: checks were on and
    /// none ran.
    public var quietChecks: [QuietCheck]?
    /// A lesson's notes column: the lines the board's notes held, grouped by the step they went up in. Nil when none went up,
    /// outside Learn, and in every file from before the column.
    public var lessonNotes: [LessonNotes]?

    public init(
        config: InterviewConfig, transcript: [TranscriptEntry], codeTimeline: [CodeSnapshot], testRuns: [TestRunRecord],
        evidence: [Notebook.EvidenceNote], finalNotebook: Notebook?, phaseTimeline: [PhaseMark], hintLevelGiven: Int,
        endReason: EndReason?, elapsed: TimeInterval, languageSwitches: [LanguageSwitch]? = nil, board: BoardPicture? = nil,
        quietChecks: [QuietCheck]? = nil, lessonNotes: [LessonNotes]? = nil
    ) {
        self.board = board
        self.quietChecks = quietChecks
        self.lessonNotes = lessonNotes
        self.config = config; self.transcript = transcript; self.codeTimeline = codeTimeline; self.testRuns = testRuns
        self.evidence = evidence; self.finalNotebook = finalNotebook; self.phaseTimeline = phaseTimeline
        self.hintLevelGiven = hintLevelGiven; self.endReason = endReason; self.elapsed = elapsed
        self.languageSwitches = languageSwitches.flatMap { $0.isEmpty ? nil : $0 }
    }

    /// The language in use at the end: the final code's.
    public var finalLanguage: CodeLanguage { (languageSwitches ?? []).finalLanguage(startingWith: config.language) }

    /// The code each language other than the final one was left with: its last snapshot.
    /// The final language's code is the timeline's last snapshot.
    public var otherDrafts: [CodeDraft] {
        var latest: [CodeLanguage: String] = [:]
        var order: [CodeLanguage] = []
        for s in codeTimeline {
            let language = s.language(startingWith: config.language)
            if latest[language] == nil { order.append(language) }
            latest[language] = s.code
        }
        return order.filter { $0 != finalLanguage }.compactMap { language in
            latest[language].flatMap { $0.trimmed.isEmpty ? nil : CodeDraft(language: language, code: $0) }
        }
    }
}

/// Builds the report request for Claude Opus 5.5 and decodes the answer.
///
/// The report runs once, after the interview, so it uses the strongest model with adaptive
/// thinking at high effort: latency doesn't matter here and calibration does.
public struct ReportGenerator: Sendable {
    public var model: String
    public var maxTokens: Int
    public var effort: Effort
    public var thinking: ThinkingMode
    public let systemTemplate: String
    /// For a system design session, unless a test gave its own template.
    private let designTemplate: String?
    private let buildTemplate: String?

    /// The output limit for thinking and the report together. Opus 5.5 always thinks and its
    /// thinking counts toward `max_tokens`; the API guide asks for at least 64K at effort xhigh
    /// or max, which Settings offers for the report. The first real session's report used
    /// 4,996 output tokens, thinking included, at high; billing is per token used, so the
    /// headroom costs nothing unless it is needed.
    public static let defaultMaxTokens = 64_000

    public init(
        model: String = "claude-opus-5-5", maxTokens: Int = ReportGenerator.defaultMaxTokens, effort: Effort = .high,
        thinking: ThinkingMode = .adaptive, template: String
    ) {
        self.model = model; self.maxTokens = maxTokens; self.effort = effort; self.thinking = thinking
        self.systemTemplate = template
        self.designTemplate = nil
        self.buildTemplate = nil
    }

    public init(
        model: String = "claude-opus-5-5", maxTokens: Int = ReportGenerator.defaultMaxTokens, effort: Effort = .high,
        thinking: ThinkingMode = .adaptive
    ) throws {
        self.model = model; self.maxTokens = maxTokens; self.effort = effort; self.thinking = thinking
        self.systemTemplate = try PromptLibrary.template(.report)
        self.designTemplate = try PromptLibrary.template(.designReport)
        self.buildTemplate = try PromptLibrary.template(.buildReport)
    }

    /// - Parameter images: whether the report model can see pictures. With a final whiteboard
    ///   whose picture is at hand, the picture follows the session's text; otherwise the text
    ///   only says the candidate used the board.
    public func request(for input: ReportInput, images: Bool = true) throws -> ChatRequest {
        let format = input.config.dossier.format
        // Help on a card or a story writes no report.
        guard !format.isTalk else { throw TalkIsHelpOnly() }
        // A Codebase Interview's report is its own (`CodebaseReportWriter`).
        guard format != .codebase else { throw CodebaseReportIsItsOwn() }
        let template = switch format {
        case .systemDesign: designTemplate ?? systemTemplate
        case .build, .codebase: buildTemplate ?? systemTemplate
        case .coding, .card, .story: systemTemplate
        }
        let name: PromptName = switch format {
        case .systemDesign: .designReport
        case .build, .codebase: .buildReport
        case .coding, .card, .story: .report
        }
        let round = input.config.dossier.designRound
        let roundValues = format == .systemDesign ? try round.promptValues(learning: input.config.isLearning) : [:]
        let system = try PromptLibrary.render(template, name: name.rawValue, values: roundValues.merging([
            // The final language: the optimal solution's code is written in it.
            "LANGUAGE": input.finalLanguage.displayName,
            "STRICTNESS": try TalkerPrompt.strictnessNote(input.config.strictness),
            "DOSSIER": DossierRenderer.render(input.config.dossier, for: .report),
        ]) { $1 })
        let picture = images ? input.board.flatMap { $0.png.isEmpty ? nil : $0.png } : nil
        var content: [ContentBlock] = [.text(Self.renderSession(input, picture: picture != nil, numbered: true))]
        if let picture { content.append(.image(picture, mediaType: "image/png")) }
        return ChatRequest(
            model: model, system: [SystemBlock(system, cache: false)], messages: [ChatMessage(role: .user, content: content)],
            maxTokens: maxTokens, thinking: thinking, effort: effort, jsonSchema: Report.schema(for: format, round: round), purpose: .report)
    }

    /// Decodes the report from the model's reply, leniently (see `Report`); what had to be
    /// repaired is in `decodingRepairs`.
    ///
    /// - Throws: `StructuredReplyError`: `.refused`, `.cutOff` at the token limit, or
    ///   `.undecodable` naming the field when nothing usable is there.
    public func parse(_ completion: ChatCompletion) throws -> Report {
        try StructuredReply.decode(Report.self, from: completion)
    }

    /// Decodes the report and copies each piece of evidence's words from what it cites
    /// (`SessionIndex`): one that names nothing shown is removed, and `quoteCheck` says how many.
    public func read(_ completion: ChatCompletion, for input: ReportInput) throws -> Report {
        try parse(completion).citing(input)
    }

    /// Runs the report request and decodes it.
    ///
    /// A caller that accounts for model usage should call `request(for:)`, `complete` and
    /// `parse(_:)` itself: when `parse` throws here, the billed completion is lost with it.
    public func generate(_ input: ReportInput, using chatModel: any ChatModel) async throws -> (report: Report, completion: ChatCompletion) {
        let completion = try await chatModel.complete(try request(for: input))
        return (try read(completion, for: input), completion)
    }

    /// The session as one user message: facts first, then transcript, code, tests, notes, and
    /// the whiteboard when one was left. `picture`: the board's picture follows this text.
    /// `numbered`: the candidate's lines and the code carry the ids the report cites (`SessionIndex`).
    static func renderSession(
        _ input: ReportInput, picture: Bool = false, closing: String? = "Write the report.", numbered: Bool = false
    ) -> String {
        let clock = DossierRenderer.clock
        let d = input.config.dossier
        var lines: [String] = []
        let ended = input.endReason.map { ", ended: \($0.rawValue)" } ?? ""
        let hints = "Hints given: "
            + (input.hintLevelGiven > 0 ? "up to level \(input.hintLevelGiven) of \(d.hints.map(\.level).max() ?? 0)." : "none.")
        let topic = d.isDesign ? "system design, on a whiteboard, no code"
            : d.buildRound.map { "a low-level design round (\($0.format.title)), building classes in \(languageSummary(input))" }
            ?? "in \(languageSummary(input))"
        if input.config.isLearning {
            lines.append("Learn session with a mentor: \(d.title), \(topic). No time limit; "
                + "ran \(length(input.elapsed))\(ended). \(hints)")
        } else {
            lines.append("Interview: \(d.title), \(topic). Planned \(TalkerPrompt.minutes(input.config.durationMinutes)), "
                + "ran \(length(input.elapsed))\(ended). \(hints)")
        }
        if !input.phaseTimeline.isEmpty {
            lines.append("Phases: " + input.phaseTimeline.map { "\($0.phase.name(for: d.format, round: d.designRound)) \(clock($0.at))" }.joined(separator: ", ") + ".")
        }

        let index = numbered ? SessionIndex(input) : nil
        if let index { lines += index.citingLines() }
        lines.append("\n## Transcript")
        if let index { lines += index.transcriptLines() }
        for e in input.transcript where index == nil && !(e.speaker == .interviewer && e.text.isEmpty) {
            switch e.speaker {
            case .candidate: lines.append("[\(clock(e.start))] Candidate: \(e.text)")
            case .interviewer: lines.append("[\(clock(e.start))] Interviewer\(e.interrupted ? " (cut off)" : ""): \(e.text)")
            case .event: lines.append("[\(clock(e.start))] \(e.text)")
            }
        }

        if !d.isDesign {
        lines.append("\n## Code timeline")
        let switched = !(input.languageSwitches ?? []).isEmpty
        let snapshots = selectSnapshots(input.codeTimeline, limit: 5, keepLastOfEachLanguage: switched)
        if snapshots.isEmpty { lines.append("The candidate wrote no code.") }
        if let index { lines += index.codeLines() }
        for (i, s) in snapshots.enumerated() where index == nil {
            let label = i == snapshots.count - 1 ? "final code" : "code"
            let language = switched ? ", \(s.language(startingWith: input.config.language).displayName)" : ""
            lines.append("### \(label) at \(clock(s.at))\(language)")
            lines.append(TalkerTurnState.numberedExcerpt(s.code, maxLines: 200, maxChars: 12_000))
        }

        lines.append("\n## Test runs")
        if input.testRuns.isEmpty { lines.append("The candidate never ran the tests.") }
        for run in input.testRuns {
            let stages = d.isBuildRound ? BuildSpec.tallyLine(run.result, in: d).map { " By stage: \($0)." } ?? "" : ""
            lines.append("- \(clock(run.at)): \(run.result.summary)\(stages)")
        }
        // Only with quiet checks: older inputs and Learn read exactly as before.
        lines += FactSheet(input).lines()
        }

        lines.append("\n## Observations made live by a second interviewer")
        if input.evidence.isEmpty { lines.append("None recorded.") }
        for e in input.evidence {
            let quote = e.quote.map { " Quote: \"\($0)\"" } ?? ""
            lines.append("- [\(String(format: "%.1f", e.minute)) min] \(e.dimension.rawValue), \(e.polarity.rawValue): \(e.observation)\(quote)")
        }
        if let n = input.finalNotebook, !n.summary.isEmpty {
            lines.append("\n## Their last notes")
            lines += TalkerTurnState.notebookLines(n, phase: .wrapUp).filter { !$0.hasPrefix("Ready lines") && !$0.hasPrefix("  - If ") }
        }
        if let board = input.board {
            lines.append("\n## Whiteboard")
            lines.append(picture
                ? "The candidate's whiteboard as they left it (last changed at \(clock(board.at))) is the picture after this text."
                : "The candidate drew on a whiteboard (last changed at \(clock(board.at))); you can't see it.")
        }
        if let closing { lines.append("\n" + closing) }
        return lines.joined(separator: "\n")
    }

    /// "6 s", "1 min 59 s", "15 min", "1 h 5 min": how long the session ran, in words a model can't read as minutes.
    static func length(_ seconds: TimeInterval) -> String {
        let total = max(0, Int(seconds.rounded(.down)))
        let hours = total / 3600, minutes = (total % 3600) / 60, secs = total % 60
        if hours > 0 { return minutes > 0 ? "\(hours) h \(minutes) min" : "\(hours) h" }
        if minutes == 0 { return "\(secs) s" }
        return secs > 0 ? "\(minutes) min \(secs) s" : "\(minutes) min"
    }

    /// "Java (started in Python 3, switched the editor to Java at 12:30; …)", or just the language.
    static func languageSummary(_ input: ReportInput) -> String {
        let switches = input.languageSwitches ?? []
        guard !switches.isEmpty else { return input.config.language.displayName }
        let clock = DossierRenderer.clock
        let moves = switches.map { "to \($0.to.displayName) at \(clock($0.at))" }.joined(separator: ", then ")
        return "\(input.finalLanguage.displayName) (started in \(input.config.language.displayName), switched the editor "
            + "\(moves); each language kept its own draft and nothing was translated, so the final code is "
            + "\(input.finalLanguage.displayName))"
    }

    /// The final snapshot plus up to `limit - 1` earlier ones, evenly spread, skipping repeats.
    /// With `keepLastOfEachLanguage`, the last snapshot before each language change is kept as
    /// well (a draft the candidate left behind), so the report sees what was written in each.
    static func selectSnapshots(_ timeline: [CodeSnapshot], limit: Int, keepLastOfEachLanguage: Bool = false) -> [CodeSnapshot] {
        var distinct: [CodeSnapshot] = []
        for s in timeline where !s.code.trimmed.isEmpty && (s.code != distinct.last?.code || s.language != distinct.last?.language) {
            distinct.append(s)
        }
        guard distinct.count > limit, limit > 1 else { return distinct }
        let step = Double(distinct.count - 1) / Double(limit - 1)
        var picked = Set((0..<limit).map { Int((Double($0) * step).rounded()) })
        if keepLastOfEachLanguage {
            for i in distinct.indices.dropLast() where distinct[i].language != distinct[i + 1].language { picked.insert(i) }
        }
        return picked.sorted().map { distinct[$0] }
    }
}
