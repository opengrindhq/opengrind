import Foundation

/// What changed since the thinker's previous run. Its new lines and test runs join the
/// interview log; the rest describes this run only (`ThinkerSession`).
public struct ThinkerUpdate: Sendable {
    public enum Reason: String, Sendable, Hashable, CaseIterable {
        case candidateTurn, codeChanged, testRun, periodic, stall, phaseChange, boardChanged, quietCheck
        /// A stepped Socratic lesson opened a step: its deciding question is written for it.
        case stepOpened
    }

    /// What the thinker learns about the whiteboard on this run.
    public enum Board: Sendable, Hashable {
        /// The board as it is now, settled at `at`: the picture follows this run's log block.
        case picture(BoardSnapshot, at: TimeInterval)
        /// The candidate drew, and this model can't see pictures (said once).
        case unseen(at: TimeInterval)
        /// The board was emptied after something was drawn.
        case cleared(at: TimeInterval)
    }

    public var reasons: [Reason]
    public var elapsed: TimeInterval
    public var totalDuration: TimeInterval
    public var phase: Phase
    public var phaseElapsed: TimeInterval
    public var phaseBudget: TimeInterval
    public var hintLevelGiven: Int
    public var newTranscript: [TranscriptEntry]
    /// The current code if it changed since the previous run; nil if unchanged.
    public var code: String?
    public var language: CodeLanguage
    /// The interview's starting language, once the candidate has switched the editor away
    /// from it (the system prompt names the starting one); nil otherwise.
    public var startedIn: CodeLanguage?
    public var testRuns: [TestRunRecord]
    /// Seconds since the candidate last spoke, typed or drew, for judging "stuck".
    public var sinceCandidateSpoke: TimeInterval?
    public var sinceCandidateTyped: TimeInterval?
    public var sinceCandidateDrew: TimeInterval?
    /// The whiteboard, if it changed since the previous run told the thinker about it.
    public var board: Board?
    /// Learn: there is no clock to report, only how long the session and its stage have run.
    public var untimed = false
    /// The page's report of what is on the board (`InterviewEngine.cueBoardLine`), for ready lines that mark it.
    public var mentorDrawings: String?
    /// Board tags of the voice's that did not reach the board since the last run, each with why: the thinker writes tags into its
    /// lines too, so it learns the same refusals the voice does, once each.
    public var drawingProblems: [String] = []
    /// What the board did with tags beyond what they asked: a figure replaced, a mark taken off, a tag drawn as its fix.
    public var boardNews: [String] = []
    /// Which names the phases go by, and whether there is code to talk about.
    public var format = SessionFormat.coding
    /// The kind of system design round, for its phase names.
    public var round = DesignRound.hld
    /// The latest quiet check, when no run of theirs is newer. It describes the
    /// code now, so it goes in the live state, never in the log.
    public var quietCheck: QuietCheckNote?
    /// How a failing test's values are written: by the question's signature types.
    public var caseText = CaseText.plain
    /// The lines about the learner's own run (`formats/sheet.json` yours), each with when its code run was: told
    /// once, after the test runs.
    public var yours: [(at: TimeInterval, line: String)] = []
    /// Help: whether the learner has opened the solution.
    public var solutionLine: String?
    /// A Codebase Interview: the new work log lines, once each, and the open phases with their key.
    public var workLines: [(at: TimeInterval, line: String)] = []
    public var codebaseLines: [String] = []
    /// Help in a Codebase room: the notebook carries each bug's place on the hint ladder.
    public var ladder = false
    /// A stepped Socratic lesson: the step it is on, its goal, whether its deciding question was asked and answered, and the
    /// step after it (`InterviewEngine.stepsThinkerLine`).
    public var lessonLine: String?

    public init(
        reasons: [Reason], elapsed: TimeInterval, totalDuration: TimeInterval, phase: Phase, phaseElapsed: TimeInterval,
        phaseBudget: TimeInterval, hintLevelGiven: Int, newTranscript: [TranscriptEntry], code: String?,
        language: CodeLanguage, startedIn: CodeLanguage? = nil, testRuns: [TestRunRecord] = [],
        sinceCandidateSpoke: TimeInterval? = nil, sinceCandidateTyped: TimeInterval? = nil,
        sinceCandidateDrew: TimeInterval? = nil, board: Board? = nil
    ) {
        self.startedIn = startedIn
        self.sinceCandidateDrew = sinceCandidateDrew; self.board = board
        self.reasons = reasons; self.elapsed = elapsed; self.totalDuration = totalDuration; self.phase = phase
        self.phaseElapsed = phaseElapsed; self.phaseBudget = phaseBudget; self.hintLevelGiven = hintLevelGiven
        self.newTranscript = newTranscript; self.code = code; self.language = language; self.testRuns = testRuns
        self.sinceCandidateSpoke = sinceCandidateSpoke; self.sinceCandidateTyped = sinceCandidateTyped
    }

    /// The new transcript lines, test runs and whiteboard change, as lines of the interview log.
    public func logLines() -> [String] {
        let clock = DossierRenderer.clock
        var lines: [String] = []
        for e in newTranscript {
            let who: String
            switch e.speaker {
            case .candidate: who = "Candidate"
            case .interviewer: who = e.interrupted ? "Interviewer (cut off)" : "Interviewer"
            case .event: who = "Event"
            }
            lines.append("[\(clock(e.start))] \(who): \(e.text)")
        }
        for run in testRuns {
            lines.append("[\(clock(run.at))] Test run: \(run.result.summary)")
            // Only tests that ran and failed, and no more than a brief holds: a run that never
            // reached the tests has every test not run, which says nothing about any one of them.
            for c in run.result.testedCases.filter(\.ranAndFailed).prefix(RunBrief.maxFailing) {
                // Cut by type within a budget: a failing large hidden test carries ~20,000 values,
                // and three of them made a 256K-token thinker prompt (found by `opengrind simulate`).
                if let message = c.onlyMessage {
                    lines.append("    \(c.testID)\(c.visible ? "" : " (hidden)"): \(String(message.prefix(800)))")
                    continue
                }
                let r = caseText.render(c)
                lines.append("    \(c.testID)\(c.visible ? "" : " (hidden)"): (\(r.input)) expected \(r.expected), got \(r.got)")
            }
            lines += run.result.debugPrintLines(maxCases: 3, maxCharactersPerCase: 800).map { "    " + $0 }
        }
        for (at, line) in yours { lines.append("[\(clock(at))] \(line)") }
        for (at, line) in workLines { lines.append("[\(clock(at))] \(line)") }
        switch board {
        case .picture(_, let at):
            lines.append("[\(clock(at))] Whiteboard: the picture after this block is the board as it is now; it replaces any earlier picture.")
        case .unseen(let at):
            lines.append("[\(clock(at))] The candidate drew on the whiteboard; you can't see it.")
        case .cleared(let at):
            lines.append("[\(clock(at))] The candidate cleared the whiteboard.")
        case nil:
            break
        }
        return lines
    }

    /// The picture that follows this run's log block, if any.
    var picture: BoardSnapshot? {
        if case .picture(let snapshot, _) = board { snapshot } else { nil }
    }

    /// Clock, phase, why the thinker is running, hints given and how long the candidate has
    /// been quiet: true for this run only.
    public func stateLines() -> [String] {
        let clock = DossierRenderer.clock
        var lines: [String] = []
        if untimed {
            lines.append("Update at \(clock(elapsed)) (no time limit). Stage: \(phase.name(for: format, round: round).lowercased()), "
                + "\(clock(phaseElapsed)) in.")
        } else {
            lines.append("Update at \(clock(elapsed)) (\(clock(max(0, totalDuration - elapsed))) left). "
                + "Phase: \(phase.name(for: format, round: round).lowercased()), \(clock(phaseElapsed)) of its \(clock(phaseBudget)) budget used.")
        }
        lines.append("Why you're running: " + reasons.map(\.rawValue).joined(separator: ", ") + ".")
        // A card or a story has no hint ladder.
        if !format.isTalk {
            lines.append((untimed ? "Hints the mentor has given: " : "Hints the interviewer has given: ") + (hintLevelGiven > 0 ? "up to level \(hintLevelGiven)." : "none."))
        }
        if let solutionLine { lines.append(solutionLine) }
        if let lessonLine { lines.append(lessonLine) }
        var quiet: [String] = []
        if let s = sinceCandidateSpoke { quiet.append("last spoke \(clock(s)) ago") }
        if let t = sinceCandidateTyped { quiet.append("last typed \(clock(t)) ago") }
        if let d = sinceCandidateDrew { quiet.append("last drew on the whiteboard \(clock(d)) ago") }
        if !quiet.isEmpty { lines.append("Candidate " + quiet.joined(separator: ", ") + ".") }
        if let mentorDrawings { lines.append(mentorDrawings) }
        if !drawingProblems.isEmpty {
            lines.append("These board tags did NOT reach the board, so they are not up:")
            lines += drawingProblems.map { "- \($0)" }
            lines.append("A line you write with a tag keeps to the sheet's grammar and its rules: never write a tag the way these were.")
        }
        if !boardNews.isEmpty {
            lines.append("What the board did with tags beyond what they asked:")
            lines += boardNews.map { "- \($0)" }
            lines.append("Write a tag the way the board drew it, and keep in mind what went off.")
        }
        lines += codebaseLines
        return lines
    }
}

/// A quiet check as the thinker is shown it.
public struct QuietCheckNote: Sendable, Hashable {
    public var check: QuietCheck
    /// It ran the code in the editor now; false once they have changed it since.
    public var ofCurrentCode: Bool
    /// The dossier's examples, the tests the candidate can see; every other failing test is
    /// marked hidden.
    public var examples: Set<String>
    public init(check: QuietCheck, ofCurrentCode: Bool, examples: Set<String>) {
        self.check = check; self.ofCurrentCode = ofCurrentCode; self.examples = examples
    }

    /// Its lines in the thinker's live state.
    public func lines() -> [String] {
        let clock = DossierRenderer.clock
        let brief = check.brief
        let which = ofCurrentCode ? "on the current code" : "on code they have changed since"
        var lines = ["Quiet check at \(clock(check.at)), \(which) (the app ran their code on every test, hidden ones too; "
            + "the candidate has not seen this and it is not a run they made): \(brief.tally(in: check.language))."]
        if brief.status == .compileError, let message = brief.message {
            lines.append("  \(RunWording(language: check.language, rejected: brief.rejected).messageLabel): " + String(message.prefix(600)))
        } else if brief.loadError == true, let message = brief.message {
            lines.append("  Error: " + String(message.prefix(600)))
        } else if !brief.failingIDs.isEmpty {
            let hidden = brief.hiddenFailingIDs(examples: examples)
            let named = brief.failingIDs.prefix(12).map { hidden.contains($0) ? "\($0) (hidden)" : $0 }
            lines.append("  Failing: " + named.joined(separator: ", ") + (brief.failingIDs.count > 12 ? ", …" : "") + ".")
            if let smallest = brief.smallestFailure {
                lines.append("  Smallest failing input: (\(smallest.input)) expected \(smallest.expected), got \(smallest.got).")
            }
        }
        if let stages = brief.stages { lines.append("  By stage: \(stages). Stages not open yet are not checked.") }
        if brief.mayBeLoad {
            lines.append("  A quiet run that times out or runs out of memory may have been slowed by the Mac, not the code: "
                + "trust it only if a run of theirs agrees.")
        }
        lines.append("  Treat it as fact. Tell them nothing of it: it may reach them only as a question about an input, "
            + "in testing or when a hint is due.")
        return lines
    }
}

/// What the thinker is sent (amendment of 30 Oct 2026). Every run is a request of
/// its own, not a turn in a conversation:
///
/// 1. the system prompt (role, rules and the full dossier), frozen and cached;
/// 2. one user message, the interview log: a block per run that had something new, only
///    ever appended, with the cache breakpoint on the last block, so each run reads the
///    log so far from the cache and writes only its new block;
/// 3. a `role: "system"` message after it with this run's state: clock and phase, which part
///    of the log is new, the current code and the latest notebook. It comes after the
///    breakpoint and is never cached.
///
/// No reply is replayed. The latest notebook that decoded is the thinker's memory: it goes
/// back as JSON re-encoded from what decoded, without its thinking, and its evidence and
/// clarifications join the log, where later runs see them as already recorded. So a run's
/// prompt grows with the interview, not with the number of runs, and no thinking block is
/// ever sent back.
public struct ThinkerSession: Sendable {
    public let systemPrompt: String
    /// The interview so far, one block per run that had something new, each followed by the
    /// whiteboard's picture when that run brought a new one.
    private var entries: [(text: String, picture: BoardSnapshot?)] = []
    /// The log's text blocks.
    public var log: [String] { entries.map(\.text) }
    /// The latest notebook that decoded. A reply that didn't is never kept.
    public private(set) var notebook: Notebook?

    /// Where each log block's span starts (interview seconds).
    private var logStarts: [TimeInterval] = []
    /// Where the last log block's span ends.
    private var loggedUntil: TimeInterval = 0
    /// The latest code and test run the thinker has been told about.
    private var code: String?
    private var latestRun: TestRunRecord?
    /// The latest notebook's evidence and clarifications, waiting to join the log.
    private var notes: [String] = []
    /// What the latest notebook was written from, and what the request in flight covers.
    private var seen = Seen()
    private var asked: Seen?

    private struct Seen: Sendable {
        var at: TimeInterval = 0
        var logBlocks = 0
        var code: String?
    }

    /// Stands in for the log before anything has happened: a message can't be empty.
    static let emptyLog = "(Nothing has happened yet.)"

    public init(config: InterviewConfig, template: String) throws {
        let speech = config.mode.hearsSpeech
            ? try PromptLibrary.part("thinker-speech-voice", values: [
                "MISHEARINGS": try TalkerPrompt.likelyMishearings(config.dossier), "DICTIONARY": try TalkerPrompt.dictionaryNote(config.speechDictionary),
            ])
            : try PromptLibrary.part("thinker-speech-typed")
        let mode = try PromptLibrary.part(config.mode.hearsSpeech ? "thinker-mode-voice" : "thinker-mode-typed")
        if config.dossier.isTalk {
            systemPrompt = try Self.talkHelp(config, template: template, mode: mode, speech: speech)
            return
        }
        if config.dossier.isCodebaseRound, config.isHelp {
            systemPrompt = try Self.codebaseHelp(config, template: template, mode: mode, speech: speech)
            return
        }
        let roundValues = config.dossier.isDesign ? try config.dossier.designRound.promptValues(learning: config.isLearning) : [:]
        if config.isLearning {
            // The second mentor (learn-thinker.md): the same notebook, read for teaching.
            systemPrompt = try PromptLibrary.render(template, name: PromptName.watcher(config).rawValue, values: roundValues.merging([
                "INTERVIEWER_NAME": config.interviewerName,
                "LANGUAGE": config.language.displayName,
                "MODE": mode,
                "SPEECH": speech,
                "PRIOR_PROBLEMS": try TalkerPrompt.priorProblemsNote(config.priorProblems),
                "BOARD_DRAWING": try TalkerPrompt.boardNote(config),
                "PLAYBOOK_RUNS": try TalkerPrompt.playbookRuns(config),
                "PLAYBOOK_FIGURES": try Self.playbookFigures(config),
                "QUESTIONS_THINKER": try TalkerPrompt.questionsThinkerNote(),
                "DOSSIER": DossierRenderer.render(config.dossier, for: .mentor),
            ].merging(try Self.lessonOrHelp(config)) { $1 }) { $1 })
            return
        }
        systemPrompt = try PromptLibrary.render(template, name: PromptName.watcher(config).rawValue, values: roundValues.merging([
            "INTERVIEWER_NAME": config.interviewerName,
            "DURATION": TalkerPrompt.minutes(config.durationMinutes),
            "LANGUAGE": config.language.displayName,
            "STRICTNESS": try TalkerPrompt.strictnessNote(config.strictness),
            "MODE": mode,
            "SPEECH": speech,
            "BOARD_CHOICE": try Self.boardChoice(config),
            "DOSSIER": DossierRenderer.render(config.dossier, for: .thinker),
        ].merging(try TalkerPrompt.codebaseValues(config)) { $1 }) { $1 })
    }

    /// A design or Build mentor's playbook words on figures (`*-learn-thinker-figures-menu.md` when the question has a menu,
    /// `-own.md` when not); empty for a coding lesson, whose playbook has no such slot.
    static func playbookFigures(_ config: InterviewConfig) throws -> String {
        guard config.dossier.isBuildRound || config.dossier.isDesign else { return "" }
        if TalkerPrompt.helpHoldsMenu(config) { return try PromptLibrary.part("help-thinker-figures-menu") }
        let lesson = config.dossier.isBuildRound ? "build-learn" : "design-learn"
        return try PromptLibrary.part("\(lesson)-thinker-figures-\(TalkerPrompt.hasMenu(config) ? "menu" : "own")")
    }

    /// The interview thinker's board part (round four): with board cues on, what it may put up in the lines it writes
    /// for the interviewer, with the voice's own board part and session sheet (`board-interview-thinker.md`), as a section of its
    /// own between line feeds; with cues off, nothing, so the prompt stays as it was.
    static func boardChoice(_ config: InterviewConfig) throws -> String {
        guard config.usesCues, config.board != nil else { return "" }
        return "\n" + (try PromptLibrary.part("board-interview-thinker", values: ["BOARD": try TalkerPrompt.boardNote(config)])) + "\n"
    }

    /// The second mentor's slots that differ between a lesson and help, as the teacher's do
    /// (`TalkerPrompt.lessonOrHelp`).
    static func lessonOrHelp(_ config: InterviewConfig) throws -> [String: String] {
        guard config.isHelp else {
            let lesson = config.dossier.isBuildRound ? "build-learn" : "learn"
            // A stepped lesson's mentor writes each step's deciding question first (`learn-steps-thinker.md`).
            let steps = PromptName.steps(config) ? " " + (try PromptLibrary.part("learn-steps-thinker")) : ""
            return ["PLAYBOOK_SOLUTION": try PromptLibrary.part("\(lesson)-thinker-solution"), "EVIDENCE_FOR": try PromptLibrary.part("learn-evidence-for"), "JOINED": "",
                    "STEPS": steps]
        }
        return [
            "PLAYBOOK_SOLUTION": try PromptLibrary.part(config.dossier.isDesign ? "design-help-thinker-solution" : "help-thinker-solution"), "EVIDENCE_FOR": try PromptLibrary.part("help-evidence-for"),
            "JOINED": "\n\n" + (try PromptLibrary.part("help-watch", values: ["ATTEMPT": try TalkerPrompt.attemptNote(config)])),
            "STEPS": "",
        ]
    }

    public init(config: InterviewConfig) throws {
        try self.init(config: config, template: PromptLibrary.template(.watcher(config)))
    }

    /// Adds the update's lines (and the latest notebook's notes) to the log and returns this
    /// run's request. Nothing from a previous request is resent except the log, unchanged.
    public mutating func request(
        for update: ThinkerUpdate, model: String, maxTokens: Int, effort: Effort?, thinking: ThinkingMode
    ) -> ChatRequest {
        if let changed = update.code { code = changed }
        if let run = update.testRuns.last { latestRun = run }
        let lines = notes + update.logLines()
        notes = []
        if !lines.isEmpty {
            let clock = DossierRenderer.clock
            entries.append(((["Log from \(clock(loggedUntil)) to \(clock(update.elapsed)):"] + lines).joined(separator: "\n"),
                            update.picture))
            logStarts.append(loggedUntil)
            loggedUntil = update.elapsed
        }
        asked = Seen(at: update.elapsed, logBlocks: entries.count, code: code)

        let content: [ContentBlock] = entries.flatMap { entry in
            [.text(entry.text)] + (entry.picture.map { [.image($0.png, mediaType: "image/png")] } ?? [])
        }
        let logMessage = ChatMessage(
            role: .user, content: content.isEmpty ? [.text(Self.emptyLog)] : content, cacheBreakpoint: true)
        return ChatRequest(
            model: model, system: [SystemBlock(systemPrompt, cache: true)],
            messages: [logMessage, .system(state(for: update))], maxTokens: maxTokens,
            thinking: thinking, effort: effort, jsonSchema: Notebook.schema(for: update.format, round: update.round, ladder: update.ladder), purpose: .thinker)
    }

    /// Decodes the notebook and, only if that succeeds, makes it the thinker's memory: the
    /// next run is shown it, and its evidence and clarifications join the log.
    ///
    /// A reply that can't be read (refused, cut off at the token limit, unreadable) changes
    /// nothing, so the next run is shown the previous notebook and told that everything since
    /// that one is new. Nothing of such a reply is ever sent again: replayed as an assistant
    /// turn, a refusal with no content was a 400 on every later run (amendment).
    ///
    /// - Throws: `StructuredReplyError`: `.refused`, `.cutOff` or `.undecodable`.
    public mutating func record(_ completion: ChatCompletion) throws -> Notebook {
        let notebook = try StructuredReply.decode(Notebook.self, from: completion)
        self.notebook = notebook
        if let asked { seen = asked }
        asked = nil
        notes += Self.noteLines(notebook, writtenAt: seen.at)
        return notebook
    }

    /// Decodes a notebook from reply text, leniently (see `Notebook`), wherever the JSON object
    /// sits in it: a model without structured output wraps it in prose or a code fence.
    public static func decodeNotebook(_ text: String) throws -> Notebook {
        try StructuredReply.decode(Notebook.self, from: text)
    }

    // MARK: - Rendering

    /// This run's state, sent after the cached log.
    func state(for update: ThinkerUpdate) -> String {
        let clock = DossierRenderer.clock
        var lines = update.stateLines()
        lines.append("")
        if notebook == nil {
            lines.append(entries.isEmpty ? "The log is empty so far." : "This is your first notebook: the whole log is new.")
        } else if seen.logBlocks >= entries.count {
            lines.append("Nothing new in the log since your previous notebook (written at \(clock(seen.at))).")
        } else {
            lines.append("New since your previous notebook (written at \(clock(seen.at))): "
                + "the log from \(clock(logStarts[seen.logBlocks])) on.")
        }

        lines.append("")
        if let startedIn = update.startedIn, startedIn != update.language {
            lines.append("Language: \(update.language.displayName) now. The candidate switched the editor from "
                + "\(startedIn.displayName), the language named in your instructions; each language keeps its own draft, "
                + "so code in the log from before a switch is in the language of that time.")
        }
        if update.format == .story {
            // A story's fields stand in for code: read as text, not numbered lines.
            lines.append(code.map(\.trimmed).flatMap { $0.isEmpty ? nil : $0 }.map { "Their story now, field by field:\n" + $0 }
                ?? "Their story: nothing written yet.")
        } else if let code, !code.trimmed.isEmpty, !update.format.isTalk {
            var about: [String] = []
            if notebook != nil {
                about.append(code == seen.code ? "unchanged since your previous notebook" : "changed since your previous notebook")
            }
            if let run = latestRun {
                about.append(run.code == code ? "the code the test run at \(clock(run.at)) ran" : "changed since the test run at \(clock(run.at))")
            }
            lines.append("Current code (\(update.language.displayName)" + (about.isEmpty ? "" : "; " + about.joined(separator: "; ")) + "):")
            lines.append(TalkerTurnState.numberedExcerpt(code, maxLines: 400, maxChars: 24_000))
            if let quiet = update.quietCheck { lines += quiet.lines() }
        } else if update.format == .coding {
            lines.append("Code: the editor is empty.")
        }

        if let notebook {
            lines.append("")
            lines.append("Your previous notebook, written at \(clock(seen.at)). It is all you kept from earlier runs; "
                + "its evidence and clarifications are in the log:")
            lines.append(Self.carriedForward(notebook))
        }
        lines.append("\nWrite the full updated notebook.")
        return lines.joined(separator: "\n")
    }

    /// The notebook as the next run sees it: compact JSON with sorted keys, without the lists
    /// that moved to the log and without the record of lenient repairs.
    static func carriedForward(_ notebook: Notebook) -> String {
        guard let data = try? JSONEncoder().encode(notebook), var object = (try? JSONValue.parse(data))?.objectValue else {
            return notebook.summary
        }
        for key in ["evidence", "newClarifications", "decodingRepairs"] { object[key] = nil }
        return JSONValue.object(object).compactText
    }

    /// A notebook's evidence and clarifications as log lines: at the minute they're about, and
    /// marked as the thinker's own so the next run doesn't record them again.
    static func noteLines(_ notebook: Notebook, writtenAt: TimeInterval) -> [String] {
        let clock = DossierRenderer.clock
        let evidence = notebook.evidence.map { e in
            "[\(clock(e.minute * 60))] Evidence you recorded (\(e.dimension.rawValue), \(e.polarity.rawValue)): "
                + e.observation.trimmed + (e.quote.map(\.trimmed).flatMap { $0.isEmpty ? nil : " Quote: \"\($0)\"" } ?? "")
        }
        let clarifications = notebook.newClarifications.map {
            "[\(clock(writtenAt))] Clarification you recorded: \($0.question.trimmed) Answer: \($0.answer.trimmed)"
        }
        return evidence + clarifications
    }
}
