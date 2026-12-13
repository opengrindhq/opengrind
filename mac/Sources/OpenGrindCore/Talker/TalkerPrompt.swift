import Foundation

/// The talker's frozen system prompt and request shape.
///
/// The prompt is rendered once per interview (persona, rules, output rules, control tags,
/// and the dossier) and sent byte-identical on every turn with a cache breakpoint, so each
/// turn after the first pays only for what is new.
public struct TalkerPrompt: Sendable {
    public let systemPrompt: String

    public init(config: InterviewConfig, template: String) throws {
        // A card or a story has help only, with its own template.
        if config.dossier.isTalk {
            systemPrompt = try Self.talkHelp(config, template: template)
            return
        }
        // Help in a Codebase room has its own template too.
        if config.dossier.isCodebaseRound, config.isHelp {
            systemPrompt = try Self.codebaseHelp(config, template: template)
            return
        }
        // A walkthrough has its own template: no stages to move through, no hints and nothing held back. A Socratic lesson on
        // the same outline has its own too, with the same slots and two more.
        if PromptName.walks(config) || PromptName.steps(config) {
            systemPrompt = try Self.walkthrough(config, template: template)
            return
        }
        // A system design round's own words for its phases; the other prompts have no such slot.
        let round = config.dossier.designRound
        let roundValues = config.dossier.isDesign ? try round.promptValues(learning: config.isLearning) : [:]
        if config.isLearning {
            // The teacher's prompt (learn.md): no clock, no time plan, no strictness.
            systemPrompt = try PromptLibrary.render(template, name: PromptName.speaker(config).rawValue, values: roundValues.merging([
                "INTERVIEWER_NAME": config.interviewerName,
                "CANDIDATE": try Self.nameNote(config.candidateName, person: "learner"),
                "LANGUAGE": config.language.displayName,
                "MODE": try Self.modeNote(config.mode, dossier: config.dossier, dictionary: config.speechDictionary, person: "learner"),
                "PRIOR_PROBLEMS": try Self.priorProblemsNote(config.priorProblems),
                "DOSSIER": DossierRenderer.render(config.dossier, for: .teacher),
                "BOARD_DRAWING": try Self.boardNote(config),
                "QUESTIONS": try Self.questionsNote(),
            ].merging(try Self.lessonOrHelp(config)) { $1 }.merging(try Self.figureValues(config)) { $1 }) { $1 })
            return
        }
        let plan = config.timePlan
        let format = config.dossier.format
        let planText = Phase.plannable
            .map { "\($0.name(for: format, round: round)) \(Self.minutes(plan.minutes(for: $0)))" }
            .joined(separator: ", ")
        systemPrompt = try PromptLibrary.render(template, name: PromptName.speaker(config).rawValue, values: roundValues.merging([
            "INTERVIEWER_NAME": config.interviewerName,
            "CANDIDATE": try Self.nameNote(config.candidateName, person: "candidate"),
            "DURATION": Self.minutes(config.durationMinutes),
            "LANGUAGE": config.language.displayName,
            "TIME_PLAN": planText,
            "STRICTNESS": try Self.strictnessNote(config.strictness),
            "MODE": try Self.modeNote(config.mode, dossier: config.dossier, dictionary: config.speechDictionary),
            "DOSSIER": DossierRenderer.render(config.dossier, for: .talker),
            "BOARD_DRAWING": try Self.boardNote(config),
        ].merging(try Self.codebaseValues(config)) { $1 }) { $1 })
    }

    /// A walkthrough teacher's prompt (`design-learn-walk.md`, `learn-walk.md`, `build-learn-walk.md`), or a stepped Socratic
    /// one's (`*-learn-steps.md`), which adds how each step goes (`learn-steps-each.md`) and the question test: the lesson's own slots,
    /// its dossier framed for explaining, and its words on figures (`*-walk-figures-*.md`). A DSA or SQL one adds the language, its
    /// kind's part (`learn-walk-kind-dsa.md`, `learn-walk-kind-sql.md`) and the outline built by code, numbered for its step tags;
    /// a Build one the language and its outline.
    static func walkthrough(_ config: InterviewConfig, template: String) throws -> String {
        let design = config.dossier.isDesign
        let lesson = design ? nil : LessonOutline(dossier: config.dossier, board: config.board)
        var values = [
            "INTERVIEWER_NAME": config.interviewerName,
            "CANDIDATE": try Self.nameNote(config.candidateName, person: "learner"),
            "MODE": try Self.modeNote(config.mode, dossier: config.dossier, dictionary: config.speechDictionary, person: "learner"),
            "PRIOR_PROBLEMS": try Self.priorProblemsNote(config.priorProblems),
            "DOSSIER": DossierRenderer.render(config.dossier, for: .walker, lesson: lesson, menu: DossierRenderer.menuFigures(config.board)),
            "BOARD_DRAWING": try Self.boardNote(config),
        ]
        if !design {
            values["LANGUAGE"] = config.language.displayName
        }
        if !design, !config.dossier.isBuildRound {
            values["KIND"] = try PromptLibrary.part(config.dossier.sql != nil ? "learn-walk-kind-sql" : "learn-walk-kind-dsa")
        }
        if PromptName.steps(config) {
            // A written lesson (a story question's) has its own: its steps are taught as written, with an exit check each.
            let written = design && config.dossier.teaching?.isStory == true
            values["EACH_STEP"] = try PromptLibrary.part(written ? "learn-steps-each-story" : "learn-steps-each")
            values["QUESTIONS"] = try questionTest(thinker: false)
        }
        return try PromptLibrary.render(template, name: PromptName.speaker(config).rawValue, values: values
            .merging(try Self.figureValues(config)) { $1 })
    }

    /// The test every Socratic question passes (`socratic-questions.md`, the second mentor's `socratic-questions-thinker.md`),
    /// after a blank line, for a prompt's `{{QUESTIONS}}` or `{{QUESTIONS_THINKER}}` slot; empty where the bundle has no such
    /// part.
    static func questionTest(thinker: Bool) throws -> String {
        let name = thinker ? "socratic-questions-thinker" : "socratic-questions"
        guard Bundle.module.url(forResource: name, withExtension: "md", subdirectory: "Prompts") != nil else { return "" }
        return "\n\n" + (try PromptLibrary.part(name))
    }

    /// A Codebase Interview's slots: the format's part, and the assistant's words where it is in the room. Empty
    /// for every other round, whose templates have no such slots.
    static func codebaseValues(_ config: InterviewConfig) throws -> [String: String] {
        guard let round = config.dossier.codebaseRound else { return [:] }
        let ai = round.withAI
        func part(_ name: String) throws -> String { ai ? try PromptLibrary.part(name) : "" }
        return [
            "ROUND": try PromptLibrary.part("codebase-round-\(round.format.rawValue)"),
            "ASSISTANT_PLACE": try part("codebase-talker-ai-place"), "ASSISTANT_EVENTS": try part("codebase-talker-ai-events"),
            "ASSISTANT_CLOSE": try part("codebase-talker-ai-close"), "ASSISTANT_TRUTH": try part("codebase-talker-ai-truth"),
            "ASSISTANT_LOG": try part("codebase-thinker-ai-log"),
        ]
    }

    public init(config: InterviewConfig) throws {
        try self.init(config: config, template: PromptLibrary.template(.speaker(config)))
    }

    /// The teacher's slots that differ between a lesson and help: a lesson's parts (`learn-*.md`, or a Build
    /// lesson's own `build-learn-*.md` or `design-learn-*.md` where its words differ), or help's (`help-*.md`, a design's own
    /// `design-help-*.md` where they differ) with the attempt it joins. Every lesson's template has these slots.
    static func lessonOrHelp(_ config: InterviewConfig) throws -> [String: String] {
        let design = config.dossier.isDesign
        guard config.isHelp else {
            let lesson = config.dossier.isBuildRound ? "build-learn" : design ? "design-learn" : "learn"
            return [
                "INTRO": try PromptLibrary.part("\(lesson)-intro"), "SOLUTION": try PromptLibrary.part("\(lesson)-solution"),
                "RECAP": "\n- " + (try PromptLibrary.part("\(lesson)-recap")), "WRAP_UP": try PromptLibrary.part("learn-wrap-up"), "JOINED": "",
            ]
        }
        return [
            "INTRO": try PromptLibrary.part("help-intro"), "SOLUTION": try PromptLibrary.part(design ? "design-help-solution" : "help-solution"),
            "RECAP": "", "WRAP_UP": try PromptLibrary.part("help-wrap-up"),
            "JOINED": "\n\n" + (try PromptLibrary.part("help-joined", values: [
                "ATTEMPT": try attemptNote(config), "START": try PromptLibrary.part(design ? "design-help-start" : "help-start"),
                // A design has no run of their own to put up.
                "OWN_RUN": design ? "" : "\n- " + (try PromptLibrary.part("help-own-run")),
            ])),
        ]
    }

    /// What happened in the attempt before help joined, for both of help's prompts (`help-attempt.md`). The slots hold the
    /// attempt's own facts, line by line.
    static func attemptNote(_ config: InterviewConfig) throws -> String {
        let seed = config.help ?? HelpSeed(code: "")
        let clock = DossierRenderer.clock
        var code: [String] = []
        if let last = seed.runs.last { code.append(last.code == seed.code ? "The code now is what their last run ran." : "They have changed the code since their last run.") }
        let others = seed.drafts.filter { !$0.code.trimmed.isEmpty && $0.language != config.language }.map(\.language.displayName)
        if !others.isEmpty { code.append("They also have a draft in \(others.joined(separator: ", ")).") }
        code += buildAttemptLines(seed.build, blueprint: config.dossier.build)
        code += designAttemptLines(seed.drawn)
        if let checkpoints = seed.checkpoints, !checkpoints.isEmpty {
            code.append(try PromptLibrary.part("design-help-checkpoints", values: [
                "CHECKPOINTS": checkpoints.enumerated().map { "\($0.offset + 1). \($0.element)" }.joined(separator: "\n"),
            ]))
        }
        let runs = seed.runs.map { record -> String in
            let prints = record.result.debugPrintLines(maxCases: 1, maxCharactersPerCase: 300).map { "  " + $0 }
            return (["- at \(clock(record.at)), \(record.result.language.displayName): \(record.result.summary)"] + prints).joined(separator: "\n")
        }
        let hints = seed.hints.map { "level \($0.level) at \(clock($0.at))" }
        func list(_ lines: [String]) -> String { lines.isEmpty ? "none" : lines.joined(separator: "\n") }
        return try PromptLibrary.part("help-attempt", values: [
            "OPEN": clock(seed.openSeconds), "CODE": code.isEmpty ? "" : " " + code.joined(separator: " "),
            // A design has no runs to list.
            "RUNS_SECTION": config.dossier.isDesign ? "" : "\n\n" + (try PromptLibrary.part("help-runs", values: ["RUNS": list(runs)])),
            "HINTS": hints.isEmpty ? "none" : hints.joined(separator: ", "),
            "SOLUTION": seed.solutionShownAt.map { "shown at \(clock($0))" } ?? "not shown",
            "BEFORE": try beforeNote(config, seed: seed),
        ])
    }

    /// Earlier help on the question and how they met it before (`help-before.md`), for every kind of help.
    static func beforeNote(_ config: InterviewConfig, seed: HelpSeed) throws -> String {
        let earlier = seed.earlier.suffix(3).flatMap { help -> [String] in
            help.transcript.suffix(40).compactMap { entry -> String? in
                let text = entry.text.trimmed
                guard !text.isEmpty else { return nil }
                switch entry.speaker {
                case .interviewer: return "- \(config.interviewerName): \(text)"
                case .candidate: return "- Learner: \(text)"
                case .event: return "- \(text)"
                }
            } + ["- (help turned off)"]
        }
        let day = Date.FormatStyle(date: .abbreviated, time: .omitted)
        let past = seed.past.map { a in
            "- " + ([a.how, a.outcome].compactMap { $0 }.joined(separator: ", ") + (a.date.map { " (\($0.formatted(day)))" } ?? ""))
        }
        func list(_ lines: [String]) -> String { lines.isEmpty ? "none" : lines.joined(separator: "\n") }
        return try PromptLibrary.part("help-before", values: ["EARLIER": list(earlier), "PAST": list(past)])
    }

    /// A Build attempt's format and stages, for the attempt note: what help can't read off the project.
    static func buildAttemptLines(_ attempt: HelpSeed.BuildAttempt?, blueprint: BuildBlueprint?) -> [String] {
        guard let attempt, let blueprint else { return [] }
        var lines: [String] = []
        switch attempt.format {
        case .classic:
            let drawn = attempt.drawnOut.map { "\"\($0)\"" }.joined(separator: ", ")
            lines.append("They were practising the classic round: they talk and sketch the design, and tests don't decide it.")
            lines.append("Of what an interviewer tells only when asked, they have drawn out " + (drawn.isEmpty ? "nothing yet." : drawn + "."))
        case .machineCoding:
            lines.append("They were practising machine coding, with every requirement on their screen at once; with you it goes on stage by stage from the stage open.")
        case .implementation:
            break
        }
        let skipped = attempt.skipped.compactMap { id in blueprint.stages.first { $0.id == id } }.map { BuildSpec.label($0, in: blueprint) }
        if !skipped.isEmpty { lines.append("They skipped \(skipped.joined(separator: "; ")): a skipped stage doesn't hold the next one shut.") }
        return lines
    }

    /// What a system design page had on its board when help was asked for, for the attempt note: the board
    /// itself is the teacher's to see as a picture, so this says only whether there was a drawing to see.
    static func designAttemptLines(_ drawn: Bool?) -> [String] {
        guard let drawn else { return [] }
        return [drawn ? "They had drawn on the board already: it is in front of you." : "They had not drawn anything yet."]
    }

    /// When a Socratic teacher asks and when it tells (`socratic-questions.md`), for the teacher's prompt of a Socratic lesson and
    /// of every kind of help; its second mentor's words on the same test (`socratic-questions-thinker.md`).
    static func questionsNote() throws -> String { try PromptLibrary.part("socratic-questions") }
    static func questionsThinkerNote() throws -> String { try PromptLibrary.part("socratic-questions-thinker") }

    /// The person's name, or that it isn't known (`name-known.md`, `name-unknown.md`).
    static func nameNote(_ name: String?, person: String) throws -> String {
        guard let name else { return try PromptLibrary.part("name-unknown", values: ["PERSON": person]) }
        return try PromptLibrary.part("name-known", values: ["PERSON": person, "NAME": name])
    }

    /// The learner's earlier problems, for both of Learn's prompts: one line each, newest
    /// first, with how they met it, so the teacher can say "the same idea as the stock problem".
    static func priorProblemsNote(_ problems: [PriorProblem]) throws -> String {
        guard !problems.isEmpty else { return try PromptLibrary.part("prior-problems-none") }
        return problems.map { p in
            let topics = p.topics.isEmpty ? "" : " (\(p.topics.joined(separator: ", ")))"
            let how = p.how.isEmpty ? "" : ": " + p.how.joined(separator: ", ")
            return "- \(p.title)\(topics)\(how)"
        }.joined(separator: "\n")
    }

    /// A talker request: frozen cached system prompt plus the prepared conversation.
    public func request(
        messages: [ChatMessage], model: String, maxTokens: Int, effort: Effort?, thinking: ThinkingMode
    ) -> ChatRequest {
        ChatRequest(
            model: model, system: [SystemBlock(systemPrompt, cache: true)], messages: messages,
            maxTokens: maxTokens, thinking: thinking, effort: effort, purpose: .talker)
    }

    static func minutes(_ m: Double) -> String {
        m.rounded() == m ? "\(Int(m)) min" : String(format: "%.1f min", m)
    }

    /// The interviewer's manner at this strictness (`strictness-<level>.md`).
    static func strictnessNote(_ s: Strictness) throws -> String {
        try PromptLibrary.part("strictness-\(s.rawValue)")
    }

    /// Whether the question's board has figures on the menu: a lesson's prompts teach show and add of them only then, and
    /// otherwise drawing under names of the teacher's own (the session sheet's own line).
    public static func hasMenu(_ config: InterviewConfig) -> Bool {
        guard config.usesCues, let board = config.board else { return false }
        return !(board.facts["figures"]?.arrayValue ?? []).isEmpty
    }

    /// A help session with a menu whose solution was not shown at the start: its sheet lists only the figures' example groups.
    static func helpHoldsMenu(_ config: InterviewConfig) -> Bool {
        config.isHelp && !CueRights.solutionShown(config) && hasMenu(config)
    }

    /// A lesson's words on figures, from the question's facts (`*-figures-menu-*.md` with a menu, `*-figures-own-*.md` without):
    /// the teacher's rule for when to put a figure up, and its examples.
    static func figureValues(_ config: InterviewConfig) throws -> [String: String] {
        // A stepped Socratic lesson shows its figures as a walkthrough does, a step's own in that step.
        let lesson = PromptName.walks(config) || PromptName.steps(config) ? (config.dossier.isDesign ? "design-learn-walk" : config.dossier.isBuildRound ? "build-learn-walk" : "learn-walk")
            : config.dossier.isBuildRound ? "build-learn" : config.dossier.isDesign ? "design-learn" : "learn"
        // Help before the solution shows only a figure's example groups (formats/cues.json reading.help).
        if helpHoldsMenu(config) {
            return [
                "FIGURES_RULE": try PromptLibrary.part("help-figures-menu-rule"),
                "FIGURES_EXAMPLES": try PromptLibrary.part("\(lesson)-figures-own-examples"),
            ]
        }
        let kind = hasMenu(config) ? "menu" : "own"
        return [
            "FIGURES_RULE": try PromptLibrary.part("\(lesson)-figures-\(kind)-rule"),
            "FIGURES_EXAMPLES": try PromptLibrary.part("\(lesson)-figures-\(kind)-examples"),
        ]
    }

    /// The board part of a session's prompts: the cue grammar of its room with the session sheet filled in. A
    /// question with no board data gets `board-off.md`: the session draws nothing. The voice and a lesson's watcher take the same text.
    public static func boardNote(_ config: InterviewConfig) throws -> String {
        guard config.usesCues, let board = config.board else { return try PromptLibrary.part("board-off") }
        return try cuesNote(facts: SheetFacts(json: board.facts), room: CueRights.sheetRoom(config), policy: config.drawingPolicy,
                            records: CueRights.records(config), walks: CueRights.walks(config))
    }

    /// The cue grammar of a room with the session sheet of a drawing policy. The policy reaches the sheet only through
    /// `CueRights`, the cue reader's own mapping (R16), so the sheet never lists a verb the reader would hold or refuse.
    public static func cuesNote(facts: SheetFacts, room: BoardRoom, policy: BoardDrawingPolicy, records: Bool = false,
                                walks: Bool = false) throws -> String {
        try cuesPart(cuesSheet(facts: facts, room: room, policy: policy, records: records, walks: walks))
    }

    /// The session sheet of a drawing policy: the verbs `CueRights` gives the room and the question, and in an interview the
    /// moments it may show something (`CueRights.when`). `records` is the record flag (`CueRights.records`), `walks` the walk
    /// flag (`CueRights.walks`), which changes the sheet's words and never its verbs.
    public static func cuesSheet(facts: SheetFacts, room: BoardRoom, policy: BoardDrawingPolicy, records: Bool = false,
                                 walks: Bool = false) -> SessionSheet {
        let verbs = CueRights.verbs(room: room, has: facts.has, policy: policy, records: records)
        return SessionSheet(facts: facts, room: room, verbs: verbs, when: CueRights.when(room: room), records: records, walks: walks)
    }

    /// Whether a session's sheet lists runs: board cues on, and the sheet of its room lists run.
    public static func listsRuns(_ config: InterviewConfig) -> Bool { listedVerbs(config).contains("run") }

    /// What a help session's board opens once the solution is shown (`formats/sheet.json` session.opened): the lesson's sheet
    /// against the help room's, said in one line made by code. Telling it in the turn state keeps the cached system prompt as it
    /// is, which a new sheet would not, and costs one short line only once the solution is shown.
    public static func openedLine(_ config: InterviewConfig) -> String? {
        guard config.usesCues, let board = config.board else { return nil }
        let facts = SheetFacts(json: board.facts)
        let records = CueRights.records(config)
        let help = cuesSheet(facts: facts, room: .help, policy: config.drawingPolicy, records: records).listedVerbs
        let lesson = cuesSheet(facts: facts, room: .lesson, policy: config.drawingPolicy, records: records).listedVerbs
        return SessionSheet.openedLine(facts: facts, newly: lesson.filter { !help.contains($0) }, lessonVerbs: lesson)
    }

    /// The verbs a session's sheet lists; none with board cues off.
    static func listedVerbs(_ config: InterviewConfig) -> [String] {
        guard config.usesCues, let board = config.board else { return [] }
        let room = CueRights.sheetRoom(config)
        return cuesSheet(facts: SheetFacts(json: board.facts), room: room, policy: config.drawingPolicy, records: CueRights.records(config))
            .listedVerbs
    }

    /// The learn thinker's line on walking with runs (`board-runs-thinker.md`), for its playbook's `{{PLAYBOOK_RUNS}}` slot: only
    /// when the sheet lists runs, so a question without runs keeps the prompt it had. A session that records the
    /// learner's runs adds the line on theirs (`board-runs-yours-thinker.md`).
    public static func playbookRuns(_ config: InterviewConfig) throws -> String {
        guard listsRuns(config) else { return "" }
        let tries = listedVerbs(config).contains("try") ? " " + (try PromptLibrary.part("board-runs-yours-thinker-try")) : ""
        let yours = CueRights.records(config) ? " " + (try PromptLibrary.part("board-runs-yours-thinker")) + tries : ""
        return " " + (try PromptLibrary.part("board-runs-thinker")) + yours
    }

    /// The cue grammar of the sheet's room (`cues-lesson.md`, `cues-interview.md`) with the sheet in its `{{SHEET}}` slot.
    public static func cuesPart(_ sheet: SessionSheet) throws -> String {
        var text = sheet.text
        while text.hasSuffix("\n") { text.removeLast() }
        guard sheet.room != .interview else { return try PromptLibrary.part("cues-interview", values: ["SHEET": text]) }
        // How to walk a run comes only with a sheet that lists runs (it drops run and step when the facts hold none), so a
        // question without runs pays nothing for it.
        // A sheet of a session that records the learner's runs adds the rules for theirs.
        // Trying their values comes only with a sheet that lists try (a help room's lists none).
        let tries = sheet.listedVerbs.contains("try") ? "\n" + (try PromptLibrary.part("board-runs-yours-try")) : ""
        let yours = sheet.records ? "\n" + (try PromptLibrary.part("board-runs-yours")) + tries : ""
        let runs = sheet.listedVerbs.contains("run") ? "\n\n" + (try PromptLibrary.part("board-runs")) + yours : ""
        // A walkthrough's own words on choosing what to show: the teacher poses and answers, so nothing waits on the learner.
        return try PromptLibrary.part(sheet.walks ? "cues-lesson-walk" : "cues-lesson", values: ["SHEET": text, "RUNS": runs])
    }

    /// The words a near-miss in this session most likely means, for both prompts' speech notes
    /// (`speech-mishearings.md`): the question's own `vocabulary` and the complexities its
    /// solutions state, from the dossier, so no prompt carries one kind of question's words. Empty
    /// when the question has none. It follows a sentence, so it starts with the space between them.
    static func likelyMishearings(_ dossier: ProblemDossier) throws -> String {
        let terms = questionTerms(dossier)
        guard !terms.isEmpty else { return "" }
        return " " + (try PromptLibrary.part("speech-mishearings", values: [
            "TERMS": terms.map { "\"\($0)\"" }.joined(separator: ", "),
        ]))
    }

    /// The question's vocabulary, then each complexity its solutions state, once each.
    static func questionTerms(_ dossier: ProblemDossier) -> [String] {
        let raw = dossier.vocabulary + dossier.solutionLadder.flatMap { [$0.timeComplexity, $0.spaceComplexity] }
        var seen = Set<String>()
        return raw.map { $0.trimmingCharacters(in: .whitespacesAndNewlines) }
            .filter { !$0.isEmpty && seen.insert($0.lowercased()).inserted }
    }

    /// The candidate's own words from Settings → Voice, for both prompts' speech notes; empty
    /// when there are none. It follows a sentence, so it starts with the space between them.
    static func dictionaryNote(_ dictionary: [String]) throws -> String {
        guard !dictionary.isEmpty else { return "" }
        return " " + (try PromptLibrary.part("speech-dictionary", values: [
            "WORDS": dictionary.map { "\"\($0)\"" }.joined(separator: ", "),
        ]))
    }

    static func modeNote(_ mode: IOMode, dossier: ProblemDossier, dictionary: [String] = [], person: String = "candidate") throws -> String {
        switch mode {
        case .voice:
            try PromptLibrary.part("mode-voice", values: [
                "PERSON": person, "MISHEARINGS": try likelyMishearings(dossier), "DICTIONARY": try dictionaryNote(dictionary),
            ])
        case .voiceInTextOut:
            try PromptLibrary.part("mode-voice-text-out", values: [
                "PERSON": person, "MISHEARINGS": try likelyMishearings(dossier), "DICTIONARY": try dictionaryNote(dictionary),
            ])
        case .textInVoiceOut: try PromptLibrary.part("mode-typed-voice-out", values: ["PERSON": person])
        case .text: try PromptLibrary.part("mode-text", values: ["PERSON": person])
        }
    }
}
