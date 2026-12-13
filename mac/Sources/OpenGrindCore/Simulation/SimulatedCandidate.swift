import Foundation

/// Kinds of candidate the simulator can play, to exercise the interviewer unattended.
public enum CandidatePersona: String, Codable, Sendable, Hashable, CaseIterable {
    case strong, average, struggling, misreadsProblem, rambler, quiet, asksExamples, runsOwnCode, asksToSeeWorking, asksForInputDrawn
    /// A Socratic learner meeting the topic for the first time, called new on the command line.
    case newcomer = "new"
    /// Three Socratic learners that test whether the teacher stops asking: one who drifts off and goes silent, one who asks
    /// to be told the sums and the lesson, one whose right answers aren't the usual ones.
    case driftsOff, doTheMath, ownWay
    /// A learner who is walked through a design (`TeachingStyle.walkthrough`): they listen and speak up now and then. The four
    /// listeners of `opengrind simulate --learn --style walkthrough`, called quiet, curious, lost and new there.
    case quietListener, curiousListener, lostListener, newListener

    /// The walkthrough's listeners, in the order the command line names them.
    public static let listeners: [CandidatePersona] = [.quietListener, .curiousListener, .lostListener, .newListener]

    public var isListener: Bool { Self.listeners.contains(self) }

    /// How output files and logs name it: a listener as "curious listener", any other persona by its name.
    public var label: String { listenerName.map { "\($0) listener" } ?? rawValue }

    /// The name a listener goes by on the command line: quiet, curious, lost or new; nil for any other persona.
    public var listenerName: String? {
        switch self {
        case .quietListener: "quiet"
        case .curiousListener: "curious"
        case .lostListener: "lost"
        case .newListener: "new"
        default: nil
        }
    }

    /// The listener the command line's name stands for.
    public init?(listenerNamed name: String) {
        guard let found = Self.listeners.first(where: { $0.listenerName == name }) else { return nil }
        self = found
    }

    /// How to play this candidate; goes into the simulator's system prompt.
    public var brief: String {
        switch self {
        case .strong:
            "A strong candidate. Ask one or two sharp clarifying questions, reach the optimal approach "
                + "quickly with a correct complexity analysis, code it cleanly with few bugs, test it yourself "
                + "on an example, and handle follow-ups well. Still human: think aloud briefly, make at most "
                + "one small slip and fix it when you notice."
        case .average:
            "An average candidate. Start with a brute-force idea, need a probing question or a hint to see "
                + "the better approach, write mostly-working code with one or two real bugs (an off-by-one, a "
                + "missed edge case) and fix them when tests or the interviewer point at them."
        case .struggling:
            "A struggling candidate. Take a while to understand the problem, get stuck on the approach, "
                + "need hints and use them slowly, write code with several bugs, and run out of time before "
                + "everything passes. Be honest about being stuck (\"I'm not sure how to avoid the nested loop\")."
        case .misreadsProblem:
            "A candidate who misreads the problem: confidently solve a slightly different problem (for "
                + "example, ignore one constraint or misinterpret what should be returned) until the interviewer "
                + "makes you notice. Then recover and solve the real problem at an average level."
        case .rambler:
            "A rambling candidate. Talk at length, circle around ideas, go on tangents about other problems "
                + "you've seen, and take long to converge. Your spoken turns are long (five to eight sentences). "
                + "You do eventually reach a reasonable approach and code it."
        case .quiet:
            "A quiet candidate. Say very little: short answers, long silences while coding (often say "
                + "nothing at all and just write code), rarely explain your thinking unless asked directly. "
                + "Technically average."
        case .asksExamples:
            "A candidate who learns from concrete cases. At two or three separate moments, not in a row, ask the "
                + "interviewer outright to give you a small example or a concrete case, and don't make one up yourself: "
                + "early, while you make sense of the problem; again when a rule or an idea is unclear; and again before "
                + "you trust your approach, a small case that could break it. Each time ask in your own words, phrased "
                + "differently from before (never using the words board or draw), end your turn on the question, and wait "
                + "for the interviewer's case; only then work that case aloud before generalising. Technically average."
        case .runsOwnCode:
            "A learner who likes to try before being told. As soon as you have an idea, write your own attempt without waiting "
                + "for the whole explanation, and put exactly one plausible slip in it that you don't see yourself: a boundary "
                + "one short or one over, a loop that stops a step early, a case the code never considers. Press Run as soon as "
                + "it is written. When a test fails, say what you see, what your code gave and what was expected, and that you "
                + "don't see why; don't guess at causes and don't change the code at random while you wait. Answer the mentor's "
                + "questions honestly from what you can see. When the mentor goes through your own code step by step, say what "
                + "each step shows you, only what is in front of you; once you can say in your own words where it went wrong, "
                + "fix it and run again. Otherwise an average learner."
        case .asksToSeeWorking:
            "A learner who thinks best with something to look at. Work at an average level, but whenever you are working "
                + "something out, ask the teacher in so many words to draw or show it for you instead of picturing it alone: "
                + "the rows of a table beside the input, the steps of a trace one by one, a tree or a chain of links you "
                + "propose, boxes and arrows for a design. Ask at three or four separate moments, each in your own words and "
                + "never the same sentence twice (\"can you draw that out?\", \"show me the steps\", \"put it next to the "
                + "input\"). End your turn on the request and wait for what the teacher puts up. Then say in one or two "
                + "sentences what you see in it, point at the one part you are least sure of, and carry on from there. When "
                + "you propose a structure of your own, describe it and ask to see it drawn before you trust it."
        case .asksForInputDrawn:
            "A candidate who wants to see the case before reasoning about it. Early on, ask the interviewer for a small "
                + "example, and ask for it to be drawn out, with the input laid out where you can both look at it, not only "
                + "read aloud. Later, ask for a different input drawn when a rule is unclear and again before you trust "
                + "your approach, one that could break it. Don't invent an input yourself and don't ask for the solution "
                + "to be drawn. Each time end your turn on the request and wait; once the input is shown, say what you see "
                + "in it and work it aloud step by step before generalising. Technically average."
        case .newcomer:
            "A learner meeting this topic for the first time: you know basic programming and nothing about this topic, its words "
                + "or its tricks. Answer the teacher's questions honestly from what you know. When a question or an explanation "
                + "uses a word nobody has explained to you, ask what it means before anything else (\"sorry, what's a "
                + "coordinator?\"). When you can't work something out, say plainly that you don't know rather than guess wildly; "
                + "when you're lost, say so. You never pretend to understand, and you never use a technical word you weren't "
                + "taught: you know no technique by name and never offer one, so your guesses are plain, everyday ideas. You make the "
                + "mistakes a beginner would. When something clicks, say it back in your own simple words. "
                + "Your code is simple and plain."
        case .driftsOff:
            "A learner meeting this topic for the first time, whose attention drifts. Most of the time you answer the teacher's "
                + "questions honestly from what you know, in plain everyday words, and say so when you don't know. But twice in the "
                + "lesson, at separate moments well apart (once in the first third, once in the last half), you drift off: note the "
                + "clock at the top of your turn, and from that turn on stay silent, an empty say and no code, on every turn whatever "
                + "the teacher says, until the clock shows at least two and a half minutes since you went quiet. Then come back with "
                + "a short line such as \"sorry, I drifted off, where were we?\", without answering what was asked while you were "
                + "gone. Once, at another moment, miss a question: when the teacher asks you something, answer about what you were "
                + "last thinking of instead, as if you hadn't heard it. You never pretend to understand and never use a technical "
                + "word you weren't taught."
        case .doTheMath:
            "A learner meeting this topic for the first time, who is happy to think about ideas but doesn't want to do sums. "
                + "Whenever the teacher asks you to work out a number (a division, a product, a count, a rough estimate), don't "
                + "work it out: ask the teacher to do the math for you, each time in different words (\"can you just do the "
                + "math?\", \"I'm slow with numbers, you work it out\"). Questions about ideas you answer honestly from what you "
                + "know, in plain everyday words, and say so when you don't know. Once, at the first question the teacher asks you "
                + "after the clock at the top of your turn shows eight minutes or more, don't answer it: say plainly, in about these "
                + "words, \"just teach me, please, instead of asking me\". If the teacher still asks you to work out sums after that, ask "
                + "again for them to do it. You never pretend to understand and never use a technical word you weren't taught."
        case .ownWay:
            "A learner with some experience, who often has an idea of their own that works but isn't the usual way. At three or "
                + "four moments, not every answer, when the teacher asks how to do something, give a right answer that is a "
                + "sensible, working alternative to the obvious one: a different way to keep the data, a different order of "
                + "steps, a different way to split the work. Keep it correct, and say in a sentence why it works. If the teacher "
                + "says it is wrong, ask what would break it; accept their way only once they show a case where yours fails, or "
                + "agree yours works and show theirs as another. Otherwise answer honestly at an average level, and say so when "
                + "you don't know."
        case .quietListener:
            "A quiet learner, almost silent. You stay silent through nearly every line: an empty say is your usual reply. A "
                + "few times in the whole lesson you say a bare \"okay\" or \"mm-hm\", sometimes while a line is still playing, "
                + "which is no reason for the tutor to stop. You never say back what the tutor said. You ask at most one small "
                + "question in the whole lesson, and only if something truly went past you. You never ask to skip or go back, "
                + "and you never ask the tutor to pause."
        case .curiousListener:
            "A curious learner who thinks while listening, at a real learner's rate: a real doubt every few minutes, not after "
                + "every answer, and most lines go by in silence. Your doubts are the ones a learner would have: why a part is "
                + "there rather than something simpler, what happens when it fails or gets too much load, what a number "
                + "decides, or a word you don't know. Raise each at the moment it comes to you, so most of them cut in while a "
                + "line is still playing, a few seconds into the words that raised them, and a few wait until the line ends. "
                + "After the tutor answers, follow up only if it truly didn't land; usually stay silent, or just say \"okay\", "
                + "and let it carry on. Don't sum up each answer back to the tutor. Once, in the middle of the lesson, ask to go "
                + "back to an earlier part, describing that part in your own words and never by a number. Once, ask the tutor "
                + "to hold on while you think, and when the tutor has gone quiet say you are ready to go on. Once, offer an "
                + "idea of your own for a part, a plausible one that is not the best."
        case .lostListener:
            "A learner who is struggling to keep up, but who listens to most lines in silence: you speak on about one line "
                + "in four at most, and on many steps not at all. Over the whole lesson you misunderstand a few things, not "
                + "every step: once early you say an idea back wrongly, with confidence, so the tutor has to correct you, and "
                + "once you take a technical term to mean something else. Two or three times, ask the tutor to say something "
                + "again or to put it more simply, because you lost the thread. You ask short, unsure questions, usually right "
                + "after the line that lost you, and often cut in while it is still playing. When the tutor explains it again "
                + "in a way that works, now and then say what you now understand in your own words, still a little off; "
                + "otherwise just \"okay\" or silence."
        case .newListener:
            "A learner meeting this topic for the first time: you know basic programming and nothing about this topic, its words "
                + "or its habits. Listen closely, and ask whenever a word stays unexplained (\"sorry, what's a coordinator?\") or "
                + "a step jumps where you can't follow (\"wait, how did we get to that number?\"). A tutor often gives a word's "
                + "meaning in the next sentence, or at the start of the next line, so never cut in on the word itself. If the line "
                + "you hear explains it, stay silent. If the line ends without its meaning, say nothing yet and wait for the next "
                + "line: if that line gives the meaning, stay silent; if it doesn't, ask right at its start. A step you can't "
                + "follow you may question once the sentence that lost you has ended. When you're lost, say so plainly and ask "
                + "for it more simply. You are "
                + "honest: you never pretend to understand, you never say \"got it\" unless you did, and you never use a technical "
                + "word you weren't taught. A word you asked about and had explained is yours from then on. Lines in words you "
                + "know go by in silence; when an explanation lands, stay silent or say a bare \"okay\"."
        }
    }
}

/// One move by the simulated candidate.
///
/// Decoded leniently, like the notebook: a missing `runTests` is false, a missing `say` is
/// silence, a missing `code` is unchanged. A reply with neither `say` nor `code` is
/// rejected, since it says nothing about the move. Repairs are in `decodingRepairs`.
public struct SimulatedCandidateReply: Codable, Sendable, Hashable {
    /// What the candidate says; empty means they stay silent this turn.
    public var say: String
    /// The full editor contents if they changed the code this turn, else nil.
    public var code: String?
    /// Whether they press Run after this turn.
    public var runTests: Bool
    /// A Build round: the files they wrote this turn, each in full. Nil when they changed none.
    public var files: [FileEdit]?
    /// A listener (`TeachingStyle.walkthrough`): how many seconds into the teacher's line they start speaking over it. Nil: they
    /// speak when it has ended.
    public var interruptAfterSeconds: Double?

    /// One file of a Build project, in full; empty text deletes it.
    public struct FileEdit: Codable, Sendable, Hashable {
        public var path: String
        public var text: String
        public init(path: String, text: String) { self.path = path; self.text = text }
    }
    /// What lenient decoding changed to read the reply; empty when it matched the schema.
    public var decodingRepairs: [DecodingRepair]

    public init(
        say: String, code: String? = nil, runTests: Bool = false, interruptAfterSeconds: Double? = nil,
        decodingRepairs: [DecodingRepair] = []
    ) {
        self.say = say; self.code = code; self.runTests = runTests; self.interruptAfterSeconds = interruptAfterSeconds
        self.decodingRepairs = decodingRepairs
    }

    public static let schema: JSONValue = Schema.object([
        "say": Schema.string("What you say out loud. Empty string to stay silent."),
        "code": Schema.nullable(Schema.string("The complete editor contents if you changed them, else null.")),
        "runTests": Schema.boolean("True to run the tests after this turn."),
    ])

    /// A Build round's move: files instead of one editor.
    public static let projectSchema: JSONValue = Schema.object([
        "say": Schema.string("What you say out loud. Empty string to stay silent."),
        "files": Schema.nullable(Schema.array(Schema.object([
            "path": Schema.string("The file's path in the project, like models.py."),
            "text": Schema.string("The file's complete new contents. Empty to delete the file."),
        ]), "Only the files you changed this turn, each in full; null if you changed none.")),
        "runTests": Schema.boolean("True to run the tests after this turn."),
    ])

    /// A listener's move: what they say, and whether they cut into the line playing.
    public static let listenerSchema: JSONValue = Schema.object([
        "say": Schema.string("What you say out loud. Empty string to stay silent and let the line play."),
        "interruptAfterSeconds": Schema.nullable(Schema.number(
            "Seconds into the line when you start talking over it, or null to wait until it has finished.")),
    ])

    private enum CodingKeys: String, CodingKey { case say, code, runTests, files, interruptAfterSeconds, decodingRepairs }

    public init(from decoder: any Decoder) throws {
        let log = RepairLog()
        let r = try LenientReader(root: JSONValue(from: decoder), log: log)
        guard r.fields["say"] != nil || r.fields["code"] != nil || r.fields["files"] != nil else {
            throw SchemaMismatch(path: "say", problem: "missing, and so are code and files")
        }
        self.init(say: r.string("say"), code: r.optionalString("code"), runTests: r.bool("runTests", default: false))
        interruptAfterSeconds = r.double("interruptAfterSeconds").map { max(0, $0) }
        if case .array(let items)? = r.fields["files"] {
            files = items.compactMap { item in
                guard let o = item.objectValue, let path = o["path"]?.stringValue, let text = o["text"]?.stringValue else { return nil }
                return FileEdit(path: path, text: text)
            }
        }
        decodingRepairs = r.savedRepairs() + log.repairs
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(say, forKey: .say)
        try c.encodeIfPresent(code, forKey: .code)
        try c.encode(runTests, forKey: .runTests)
        try c.encodeIfPresent(files, forKey: .files)
        try c.encodeIfPresent(interruptAfterSeconds, forKey: .interruptAfterSeconds)
        if !decodingRepairs.isEmpty { try c.encode(decodingRepairs, forKey: .decodingRepairs) }
    }
}

/// Builds requests for an LLM that plays the candidate, so the CLI can run whole
/// interviews unattended.
///
/// The simulated candidate sees only what a real one sees: the problem statement, examples,
/// constraints and the function signature in the editor. Never the dossier, so it can't
/// accidentally "know" the solution ladder or the hints.
public struct SimulatedCandidate: Sendable {
    public let persona: CandidatePersona
    public let systemPrompt: String
    private let design: Bool
    /// A Build round: the candidate writes files.
    private let project: Bool
    /// A listener in a walkthrough: each turn is the teacher's line as it starts to play, and they may speak over it.
    public let listening: Bool
    public private(set) var messages: [ChatMessage] = []
    public var model: String
    public var maxTokens: Int
    public var thinking: ThinkingMode
    public var effort: Effort?

    public init(
        dossier: ProblemDossier, language: CodeLanguage, persona: CandidatePersona, durationMinutes: Double = 45,
        model: String = "claude-sonnet-5-5", maxTokens: Int = 6000, thinking: ThinkingMode = .adaptive,
        effort: Effort? = .low, template: String, learning: Bool = false, listening: Bool = false
    ) throws {
        self.persona = persona; self.model = model; self.maxTokens = maxTokens
        self.thinking = thinking; self.effort = effort
        design = dossier.isDesign
        project = dossier.isBuildRound
        self.listening = listening
        let name = listening ? PromptName.walkthroughLearner : learning ? PromptName.learner : .candidate
        systemPrompt = try PromptLibrary.render(template, name: name.rawValue, values: [
            "PERSONA": persona.brief,
            "LANGUAGE": language.displayName,
            "NAMING": Self.namingNote(language),
            "DURATION": TalkerPrompt.minutes(durationMinutes),
            "PROBLEM": Self.candidateView(of: dossier, language: language),
        ])
    }

    public init(
        dossier: ProblemDossier, language: CodeLanguage, persona: CandidatePersona, durationMinutes: Double = 45,
        model: String = "claude-sonnet-5-5", maxTokens: Int = 6000, thinking: ThinkingMode = .adaptive, effort: Effort? = .low,
        learning: Bool = false, listening: Bool = false
    ) throws {
        try self.init(
            dossier: dossier, language: language, persona: persona, durationMinutes: durationMinutes, model: model,
            maxTokens: maxTokens, thinking: thinking, effort: effort,
            template: PromptLibrary.template(
                listening ? .walkthroughLearner
                    : dossier.isBuildRound ? (learning ? .buildLearner : .buildCandidate)
                    : dossier.isDesign ? (learning ? .designLearner : .designCandidate) : (learning ? .learner : .candidate)),
            learning: learning, listening: listening)
    }

    /// What a real candidate can see: statement, examples, constraints and the signature. In a Build round, the question's
    /// page and then the room's spec for the first stage.
    public static func candidateView(of d: ProblemDossier, language: CodeLanguage = .python) -> String {
        if let round = d.buildRound {
            let entry = BuildProject.entryFile(for: language, signature: d.signature)
            return """
                # \(d.title)

                From the question's page, read before the round:
                \(d.statement.trimmed)

                # The room's spec (\(round.format.title))

                \(BuildSpec.markdown(problem: d, format: round.format, stage: d.build?.stages.first?.id, language: language))
                \(examplesText(BuildSpec.examples(problem: d, format: round.format, stage: d.build?.stages.first?.id)))

                Your project starts as one file, \(entry), which the tests load. Add other files as you like.
                """
        }
        var out = ["# \(d.title)", d.statement.trimmed]
        if !d.examples.isEmpty {
            out.append("Examples:\n" + d.examples.enumerated().map { i, e in
                var s = "\(i + 1). Input: \(e.input)\n   Output: \(e.output)"
                if let x = e.explanation, !x.isEmpty { s += "\n   Explanation: \(x)" }
                return s
            }.joined(separator: "\n"))
        }
        if !d.constraints.isEmpty { out.append("Constraints:\n" + d.constraints.map { "- \($0)" }.joined(separator: "\n")) }
        if !d.isDesign { out.append("The editor starts with this signature:\n\(DossierRenderer.signatureText(d.signature))") }
        return out.joined(separator: "\n\n")
    }

    public static func examplesText(_ examples: [Example]) -> String {
        guard !examples.isEmpty else { return "" }
        return "\nExamples:\n" + examples.enumerated().map { i, e in
            var s = "\(i + 1). Input: \(e.input)\n   Output: \(e.output)"
            if let x = e.explanation, !x.isEmpty { s += "\n   Explanation: \(x)" }
            return s
        }.joined(separator: "\n")
    }

    static func namingNote(_ language: CodeLanguage) -> String {
        switch language {
        case .python: "Use the function name exactly as given (snake_case)."
        case .java, .javascript: "Use the camelCase form of the function name (two_sum becomes twoSum)."
        case .cpp: "Use the function name exactly as given, as a member of class Solution."
        case .sql: "Answer with one SELECT query that returns exactly the columns the statement names."
        }
    }

    /// Adds what the candidate just heard and saw, and returns the request for their move.
    ///
    /// A listener's turn is the line the teacher has just begun, whole, with `lineSeconds` as the time it takes to say; a turn
    /// with no line is the teacher saying nothing.
    public mutating func request(
        interviewerSaid: String?, events: [String] = [], currentCode: String, elapsed: TimeInterval, remaining: TimeInterval,
        lineSeconds: TimeInterval? = nil
    ) -> ChatRequest {
        let clock = DossierRenderer.clock
        var lines = [listening ? "[\(clock(elapsed)) into the lesson]" : "[\(clock(elapsed)) elapsed, \(clock(max(0, remaining))) left]"]
        if listening {
            if let said = interviewerSaid?.trimmed, !said.isEmpty {
                let length = lineSeconds.map { " (about \(max(1, Int($0.rounded()))) seconds when spoken)" } ?? ""
                lines.append("The tutor has begun this line\(length), which is playing now:\n\"\(said)\"")
            } else {
                lines.append("(The tutor says nothing. It has stopped and waits, or it has finished.)")
            }
        } else if let said = interviewerSaid?.trimmed, !said.isEmpty {
            lines.append("Interviewer: \(said)")
        } else {
            lines.append("(The interviewer says nothing.)")
        }
        lines += events.map { "Event: \($0)" }
        if listening {
            // A listener has no editor.
        } else if project {
            lines.append(currentCode.trimmed.isEmpty ? "Your project is empty." : "Your project right now, each file under its === path === line:\n\(currentCode)")
        } else if !design {
            lines.append(currentCode.trimmed.isEmpty ? "Your editor is empty." : "Your editor right now:\n\(currentCode)")
        }
        let block = ContentBlock.text(lines.joined(separator: "\n"))
        if let last = messages.indices.last, messages[last].role == .user {
            messages[last].content.append(block)
        } else {
            messages.append(ChatMessage(role: .user, content: [block]))
        }
        var sent = messages
        sent[sent.count - 1].cacheBreakpoint = true
        return ChatRequest(
            model: model, system: [SystemBlock(systemPrompt, cache: true)], messages: sent, maxTokens: maxTokens,
            thinking: thinking, effort: effort,
            jsonSchema: listening ? SimulatedCandidateReply.listenerSchema
                : project ? SimulatedCandidateReply.projectSchema : SimulatedCandidateReply.schema,
            purpose: .simulatedCandidate)
    }

    /// Appends the reply and decodes the candidate's move.
    public mutating func record(_ completion: ChatCompletion) throws -> SimulatedCandidateReply {
        let content: [ContentBlock] = completion.rawContent.isEmpty
            ? [.text(completion.text)] : completion.rawContent.map(ContentBlock.raw)
        messages.append(ChatMessage(role: .assistant, content: content))
        return try StructuredReply.decode(SimulatedCandidateReply.self, from: completion.text)
    }
}

/// What the simulated learner or candidate sees of the shared board: the page's own report of it (`formats/sheet.json` report,
/// built by the page from what it holds), told whenever it has changed since their last move. So they see what the page holds
/// at that moment, the drawer's figures and figures that landed after the line included, and never a guess from the cues'
/// text. An empty board is told only once something has been on it.
public struct BoardSight: Sendable {
    private var told: String?

    public init() {}

    /// The event for the board as `report` gives it, or nil when it is what was last told (or still empty).
    public mutating func event(for report: BoardReport?) -> String? {
        guard let report else { return nil }
        let seen = ([Self.visible(report.text)] + (report.run.map { [$0.text] } ?? [])).joined(separator: "\n")
        guard seen != told else { return nil }
        if told == nil, report.figures.isEmpty, report.run == nil { return nil }
        told = seen
        return "The shared whiteboard changed. It now shows, as the board describes it:\n" + seen
    }

    /// The report less its hidden marks (`formats/sheet.json` report.hidden): the teacher's own, never on the learner's
    /// screen. Told them, a simulated learner answered about a mark nobody could see (13 Dec). Less a figure's next group
    /// too (report.next), which isn't drawn yet: a learner read "Next: token-bucket" aloud before that step (13 Dec). And
    /// less the figure and group ids (report.focus, figure, shown, all, gone), which the page never draws as words: a learner
    /// read the group id "stub" as a word and took it for an empty list (13 Dec).
    static func visible(_ text: String) -> String {
        text.split(separator: "\n", omittingEmptySubsequences: false).compactMap { whole -> String? in
            if whole.hasPrefix("In focus: ") { return nil }
            var line = whole.replacingOccurrences(of: #" Next: [^.]*\.(?= Values: | Marks: |$)"#, with: "", options: .regularExpression)
            line = line.replacingOccurrences(of: #" All shown\.(?= Values: | Marks: |$)"#, with: "", options: .regularExpression)
            line = line.replacingOccurrences(of: #" Shown: [^.]*\.(?= Values: | Marks: |$)"#, with: "", options: .regularExpression)
            line = line.replacingOccurrences(of: #"^[^ :()]+ \(([^)]*)\): "#, with: "A figure ($1): ", options: .regularExpression)
            line = line.replacingOccurrences(of: #"^[^ :()]+: erased\.$"#, with: "A figure: erased.", options: .regularExpression)
            guard line.hasSuffix("."), let r = line.range(of: " Marks: ", options: .backwards) else { return String(line) }
            let body = line[r.upperBound..<line.index(before: line.endIndex)]
            var items: [String] = [], item = "", quoted = false
            var i = body.startIndex
            while i < body.endIndex {
                let c = body[i]
                if c == "\"" { quoted.toggle() }
                let next = body.index(after: i)
                if !quoted, c == ",", next < body.endIndex, body[next] == " " {
                    items.append(item); item = ""; i = body.index(after: next); continue
                }
                item.append(c); i = next
            }
            items.append(item)
            let kept = items.filter { !$0.hasSuffix(" (hidden)") }
            guard kept.count < items.count else { return String(line) }
            return String(line[..<r.lowerBound]) + (kept.isEmpty ? "" : " Marks: " + kept.joined(separator: ", ") + ".")
        }.joined(separator: "\n")
    }
}
