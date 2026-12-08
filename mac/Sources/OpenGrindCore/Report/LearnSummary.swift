import Foundation

/// What a Learn session ends with instead of a report: the
/// pattern, the key insight, the mistakes made and what to try next. A study note, so there is
/// no score and no hire signal anywhere in it.
///
/// Decoded leniently, like the report: a bad mistake or next step is dropped, a near-miss kind is
/// mapped, missing text is left empty. A reply is rejected only when it has neither a key insight
/// nor a pattern, which is all a summary is for. What was repaired is in `decodingRepairs`.
public struct LearnSummary: Codable, Sendable, Hashable {
    /// One or two sentences on how the session went, to the learner.
    public var headline: String
    public var pattern: Pattern
    public var keyInsight: String
    /// The optimal solution in a paragraph: what it keeps, each step, why it's right, its cost.
    public var howItWorks: String
    public var mistakes: [Mistake]
    /// Problems or patterns this one is related to, a sentence each.
    public var connections: [String]
    /// Most useful first.
    public var nextSteps: [NextStep]
    /// The optimal solution in the session's final language; nil when the model couldn't write one.
    public var solutionCode: String?
    /// A walkthrough's steps the session reached, a sentence each with the step's answer; nil for a Socratic lesson.
    public var covered: [String]?
    /// A walkthrough's questions from the learner, with the answers; nil for a Socratic lesson.
    public var questions: [Question]?
    public var decodingRepairs: [DecodingRepair]

    public init(
        headline: String, pattern: Pattern, keyInsight: String, howItWorks: String, mistakes: [Mistake],
        connections: [String], nextSteps: [NextStep], solutionCode: String?, covered: [String]? = nil, questions: [Question]? = nil,
        decodingRepairs: [DecodingRepair] = []
    ) {
        self.headline = headline; self.pattern = pattern; self.keyInsight = keyInsight; self.howItWorks = howItWorks
        self.mistakes = mistakes; self.connections = connections; self.nextSteps = nextSteps
        self.solutionCode = solutionCode; self.covered = covered; self.questions = questions; self.decodingRepairs = decodingRepairs
    }

    /// A question the learner asked in a walkthrough, and the teacher's answer.
    public struct Question: Codable, Sendable, Hashable {
        public var question: String
        public var answer: String
        /// Minutes into the session, when known.
        public var minute: Double?
        public init(question: String, answer: String, minute: Double?) {
            self.question = question; self.answer = answer; self.minute = minute
        }
    }

    /// The pattern's name, nil when the model left it empty (History's row shows it).
    public var patternName: String? { pattern.name.trimmed.isEmpty ? nil : pattern.name.trimmed }

    public struct Pattern: Codable, Sendable, Hashable {
        /// Its usual name: "Running minimum".
        public var name: String
        /// What the pattern is and how to recognise a problem that needs it.
        public var explanation: String
        public init(name: String, explanation: String) { self.name = name; self.explanation = explanation }
    }

    public struct Mistake: Codable, Sendable, Hashable {
        /// What they thought or wrote.
        public var mistake: String
        /// Why it fails (with the counterexample) and what to remember.
        public var lesson: String
        /// Minutes into the session, when known.
        public var minute: Double?
        public init(mistake: String, lesson: String, minute: Double?) {
            self.mistake = mistake; self.lesson = lesson; self.minute = minute
        }
    }

    public struct NextStep: Codable, Sendable, Hashable {
        public enum Kind: String, Codable, Sendable, Hashable, CaseIterable {
            /// Solve this one again in Practice, without help.
            case practise
            /// A mock interview on it.
            case interview
            /// A changed version of this problem.
            case variant
            /// Another problem with the same pattern.
            case related

            /// The word shown to a reader. The raw value is the wire and file spelling and stays as it is.
            public var label: String {
                switch self {
                case .practise: "Practice"
                case .interview: "Interview"
                case .variant: "Variant"
                case .related: "Related"
                }
            }
        }

        public var kind: Kind
        public var text: String
        /// When to do it, in days from now; nil when it doesn't matter.
        public var inDays: Int?
        public init(kind: Kind, text: String, inDays: Int?) { self.kind = kind; self.text = text; self.inDays = inDays }
    }

    public static let schema: JSONValue = Schema.object([
        "headline": Schema.string("One or two sentences to the learner on how the session went."),
        "pattern": Schema.object([
            "name": Schema.string("The pattern's usual name."),
            "explanation": Schema.string("What the pattern is and how to recognise a problem that needs it."),
        ]),
        "keyInsight": Schema.string("The one realisation that makes the problem easy."),
        "howItWorks": Schema.string("The optimal solution in a short paragraph, with its complexity."),
        "mistakes": Schema.array(Schema.object([
            "mistake": Schema.string(),
            "lesson": Schema.string(),
            "minute": Schema.nullable(Schema.number()),
        ])),
        "connections": Schema.array(Schema.string()),
        "nextSteps": Schema.array(Schema.object([
            "kind": Schema.enumeration(NextStep.Kind.allCases.map(\.rawValue)),
            "text": Schema.string(),
            "inDays": Schema.nullable(Schema.integer()),
        ]), "Most useful first."),
        "solutionCode": Schema.nullable(Schema.string("Complete optimal solution in the session's language, using the given signature.")),
    ])

    /// A walkthrough's schema: the lesson's, with what the lesson covered and the learner's questions. A Socratic request keeps
    /// `schema`, byte for byte.
    public static let walkSchema: JSONValue = adding(to: schema, [
        ("covered", Schema.array(Schema.string(), "The steps the session reached, in order, a sentence each with the step's answer.")),
        ("questions", Schema.array(Schema.object([
            "question": Schema.string(),
            "answer": Schema.string(),
            "minute": Schema.nullable(Schema.number()),
        ]), "The learner's questions, in order, with the answers.")),
    ])

    /// An object schema with more required properties, after its own.
    static func adding(to schema: JSONValue, _ extra: [(String, JSONValue)]) -> JSONValue {
        guard case .object(var o) = schema, case .object(var props)? = o["properties"], case .array(var required)? = o["required"]
        else { return schema }
        for (key, value) in extra { props[key] = value; required.append(.string(key)) }
        o["properties"] = .object(props)
        o["required"] = .array(required)
        return .object(o)
    }
}

extension LearnSummary.NextStep.Kind: LenientEnum {
    static let synonyms: [String: Self] = [
        "practice": .practise, "practiceagain": .practise, "practiseagain": .practise, "retry": .practise,
        "solveagain": .practise, "redo": .practise,
        "mockinterview": .interview, "interviewretry": .interview, "mock": .interview,
        "variation": .variant, "followup": .variant,
        "relatedproblem": .related, "similar": .related, "similarproblem": .related,
    ]
}

// MARK: - Lenient decoding

extension LearnSummary {
    private enum CodingKeys: String, CodingKey {
        case headline, pattern, keyInsight, howItWorks, mistakes, connections, nextSteps, solutionCode, covered, questions, decodingRepairs
    }

    /// Reads the summary model's reply or a saved `summary.json`.
    public init(from decoder: any Decoder) throws {
        let log = RepairLog()
        let r = try LenientReader(root: JSONValue(from: decoder), log: log)
        let pattern = r.object("pattern", default: Pattern(name: "", explanation: "")) { p in
            Pattern(name: p.string("name"), explanation: p.string("explanation"))
        }
        let insight = r.string("keyInsight")
        guard !insight.trimmed.isEmpty || !pattern.name.trimmed.isEmpty else {
            throw SchemaMismatch(
                path: "", problem: "no key insight and no pattern (the answer's fields: "
                    + r.fields.keys.sorted().joined(separator: ", ") + ")")
        }
        self.init(
            headline: r.string("headline"), pattern: pattern, keyInsight: insight, howItWorks: r.string("howItWorks"),
            mistakes: r.objects("mistakes") { m in
                Mistake(mistake: try m.requiredString("mistake"), lesson: m.string("lesson"), minute: m.double("minute"))
            },
            connections: r.strings("connections"),
            nextSteps: r.objects("nextSteps") { n in
                NextStep(kind: try n.requiredEnumeration("kind"), text: try n.requiredString("text"), inDays: n.int("inDays"))
            },
            solutionCode: r.optionalString("solutionCode").flatMap { $0.trimmed.isEmpty ? nil : $0 },
            // Only a walkthrough's summary has these; a Socratic one reads them as absent, with nothing repaired.
            covered: r.has("covered") ? r.strings("covered") : nil,
            questions: r.has("questions") ? r.objects("questions") { q in
                Question(question: try q.requiredString("question"), answer: q.string("answer"), minute: q.double("minute"))
            } : nil)
        decodingRepairs = r.savedRepairs() + log.repairs
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(headline, forKey: .headline)
        try c.encode(pattern, forKey: .pattern)
        try c.encode(keyInsight, forKey: .keyInsight)
        try c.encode(howItWorks, forKey: .howItWorks)
        try c.encode(mistakes, forKey: .mistakes)
        try c.encode(connections, forKey: .connections)
        try c.encode(nextSteps, forKey: .nextSteps)
        try c.encodeIfPresent(solutionCode, forKey: .solutionCode)
        try c.encodeIfPresent(covered, forKey: .covered)
        try c.encodeIfPresent(questions, forKey: .questions)
        if !decodingRepairs.isEmpty { try c.encode(decodingRepairs, forKey: .decodingRepairs) }
    }
}

/// Builds the summary request (`learn-summary.md`) and decodes the answer. The session is
/// rendered exactly as for a report (`ReportGenerator.renderSession`), so the summary sees the
/// same facts; only the instructions and the schema differ. It runs on the report's model and
/// settings: one long call after the session, where depth matters and latency doesn't.
public struct LearnSummaryGenerator: Sendable {
    public var model: String
    public var maxTokens: Int
    public var effort: Effort
    public var thinking: ThinkingMode
    public let systemTemplate: String
    private let designTemplate: String?
    private let buildTemplate: String?
    private let designWalkTemplate: String?
    private let walkTemplate: String?
    private let buildWalkTemplate: String?
    /// A stepped Socratic lesson's (`*-learn-steps-summary.md`): the walkthrough's schema, with what the learner answered.
    private let designStepsTemplate: String?
    private let stepsTemplate: String?
    private let buildStepsTemplate: String?

    public init(
        model: String = "claude-opus-5-5", maxTokens: Int = ReportGenerator.defaultMaxTokens, effort: Effort = .high,
        thinking: ThinkingMode = .adaptive, template: String
    ) {
        self.model = model; self.maxTokens = maxTokens; self.effort = effort; self.thinking = thinking
        self.systemTemplate = template
        self.designTemplate = nil
        self.buildTemplate = nil
        self.designWalkTemplate = nil
        self.walkTemplate = nil
        self.buildWalkTemplate = nil
        self.designStepsTemplate = nil
        self.stepsTemplate = nil
        self.buildStepsTemplate = nil
    }

    public init(
        model: String = "claude-opus-5-5", maxTokens: Int = ReportGenerator.defaultMaxTokens, effort: Effort = .high,
        thinking: ThinkingMode = .adaptive
    ) throws {
        self.model = model; self.maxTokens = maxTokens; self.effort = effort; self.thinking = thinking
        self.systemTemplate = try PromptLibrary.template(.learnSummary)
        self.designTemplate = try PromptLibrary.template(.designLearnSummary)
        self.buildTemplate = try PromptLibrary.template(.buildLearnSummary)
        self.designWalkTemplate = try PromptLibrary.template(.designLearnWalkSummary)
        self.walkTemplate = try PromptLibrary.template(.learnWalkSummary)
        self.buildWalkTemplate = try PromptLibrary.template(.buildLearnWalkSummary)
        self.designStepsTemplate = try PromptLibrary.template(.designLearnStepsSummary)
        self.stepsTemplate = try PromptLibrary.template(.learnStepsSummary)
        self.buildStepsTemplate = try PromptLibrary.template(.buildLearnStepsSummary)
    }

    /// The report generator's settings, for the summary (it uses the report's role).
    public init(_ report: ReportGenerator) throws {
        try self.init(model: report.model, maxTokens: report.maxTokens, effort: report.effort, thinking: report.thinking)
    }

    public func request(for input: ReportInput, images: Bool = true) throws -> ChatRequest {
        let design = input.config.dossier.isDesign
        // A walkthrough's own prompt and schema (`design-learn-walk-summary.md`, `learn-walk-summary.md`,
        // `build-learn-walk-summary.md`, `walkSchema`); every other lesson's are unchanged. A DSA, SQL or Build one's notes add
        // the outline the teacher took.
        // A stepped Socratic lesson's own prompts, with the walkthrough's schema: its steps are the summary page's strip, as a
        // walkthrough's are, and `covered` says what each step settled.
        let build = input.config.dossier.isBuildRound
        let walkingTemplate = PromptName.steps(input.config)
            ? (design ? designStepsTemplate : build ? buildStepsTemplate : stepsTemplate)
            : (design ? designWalkTemplate : build ? buildWalkTemplate : walkTemplate)
        let walks = (PromptName.walks(input.config) || PromptName.steps(input.config)) && walkingTemplate != nil
        let template = walks ? (walkingTemplate ?? systemTemplate)
            : design ? (designTemplate ?? systemTemplate)
            : build ? (buildTemplate ?? systemTemplate) : systemTemplate
        let lesson = walks && !design ? LessonOutline(dossier: input.config.dossier, board: input.config.board) : nil
        let system = try PromptLibrary.render(template, name: PromptName.learnSummary.rawValue, values: [
            "LANGUAGE": input.finalLanguage.displayName,
            "DOSSIER": DossierRenderer.render(input.config.dossier, for: .mentor, lesson: lesson),
            "NOTES": try Self.notesPart(input.lessonNotes),
        ])
        let picture = images ? input.board.flatMap { $0.png.isEmpty ? nil : $0.png } : nil
        var text = ReportGenerator.renderSession(input, picture: picture != nil, closing: nil)
        // The learner's history, for "connections"; the report has no use for it.
        if !input.config.priorProblems.isEmpty {
            text += (design ? "\n\n## Systems they've done before\n" : "\n\n## Problems they've done before\n") + (try TalkerPrompt.priorProblemsNote(input.config.priorProblems))
        }
        text += "\n\nWrite the summary."
        var content: [ContentBlock] = [.text(text)]
        if let picture { content.append(.image(picture, mediaType: "image/png")) }
        return ChatRequest(
            model: model, system: [SystemBlock(system, cache: false)], messages: [ChatMessage(role: .user, content: content)],
            maxTokens: maxTokens, thinking: thinking, effort: effort, jsonSchema: walks ? LearnSummary.walkSchema : LearnSummary.schema,
            purpose: .report)
    }

    /// The board's notes column for the summary's prompt (`learn-summary-notes.md`), each step's lines under its number and
    /// title; empty when no note went up.
    static func notesPart(_ notes: [LessonNotes]?) throws -> String {
        guard let notes, !notes.isEmpty else { return "" }
        let lines = notes.map { group in
            let heading = group.step.map { "Step \($0)" + (group.title.map { ": \($0)" } ?? "") + "\n" } ?? ""
            return heading + group.lines.map { "- " + $0.replacingOccurrences(of: "\n", with: " / ") }.joined(separator: "\n")
        }.joined(separator: "\n\n")
        return "\n" + (try PromptLibrary.part("learn-summary-notes", values: ["LINES": lines]))
    }

    /// - Throws: `StructuredReplyError`: `.refused`, `.cutOff` or `.undecodable`.
    public func parse(_ completion: ChatCompletion) throws -> LearnSummary {
        try StructuredReply.decode(LearnSummary.self, from: completion)
    }

    public func generate(_ input: ReportInput, using chatModel: any ChatModel) async throws -> (summary: LearnSummary, completion: ChatCompletion) {
        let completion = try await chatModel.complete(try request(for: input))
        return (try parse(completion), completion)
    }
}

extension LearnSummary {
    /// The summary as Markdown sections (no title): the app's "Export as Markdown" and the CLI's
    /// `summary.md` put their own heading and facts above it. `fence` is the code block's language.
    public func markdown(fence: String) -> String {
        var out: [String] = []
        if !pattern.name.isEmpty { out += ["## The pattern: \(pattern.name)", ""] }
        if !pattern.explanation.isEmpty { out += [pattern.explanation, ""] }
        if !headline.isEmpty { out += [headline, ""] }
        if !keyInsight.isEmpty { out += ["## Key insight", "", keyInsight, ""] }
        if !howItWorks.isEmpty { out += ["## How it works", "", howItWorks, ""] }
        if let covered, !covered.isEmpty {
            out += ["## What the lesson covered", ""] + covered.enumerated().map { "\($0.offset + 1). \($0.element)" } + [""]
        }
        if let questions, !questions.isEmpty {
            out += ["## Your questions", ""]
            for q in questions {
                let at = q.minute.map { "[\(DossierRenderer.clock($0 * 60))] " } ?? ""
                out.append("- \(at)**\(q.question)** \(q.answer)".trimmed)
            }
            out.append("")
        }
        if !mistakes.isEmpty {
            out += ["## Along the way", ""]
            for m in mistakes {
                let at = m.minute.map { "[\(DossierRenderer.clock($0 * 60))] " } ?? ""
                out.append("- \(at)**\(m.mistake)** \(m.lesson)".trimmed)
            }
            out.append("")
        }
        if !nextSteps.isEmpty {
            out += ["## What next", ""]
            for step in nextSteps {
                let when = step.inDays.map { $0 <= 0 ? " (today)" : $0 == 1 ? " (tomorrow)" : " (in \($0) days)" } ?? ""
                out.append("- \(step.kind.label)\(when): \(step.text)")
            }
            out.append("")
        }
        if !connections.isEmpty {
            out += ["## Connects to", ""] + connections.map { "- \($0)" } + [""]
        }
        if let solutionCode {
            out += ["## The solution", "", "```\(fence)", solutionCode.trimmingCharacters(in: .newlines), "```", ""]
        }
        while out.last == "" { out.removeLast() }
        return out.joined(separator: "\n")
    }
}
