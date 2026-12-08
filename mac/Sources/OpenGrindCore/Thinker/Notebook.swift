import Foundation

/// The thinker's view of the interview, rewritten in full on every run
///. The engine reads its flags for cut-ins and
/// hints; the talker reads a rendered summary and the playbook; the report reads the
/// accumulated evidence.
///
/// `evidence` and `newClarifications` hold only what the thinker hasn't recorded before (it
/// sees its earlier ones in the interview log), so it doesn't re-emit a growing list every
/// run; the engine accumulates them.
///
/// Decoding is lenient (`LenientReader`): a reply from a model without constrained decoding
/// loses only the parts it got wrong, never the whole notebook. Only a reply without a
/// `summary` string is rejected. What was repaired is in `decodingRepairs`.
public struct Notebook: Codable, Sendable, Hashable {
    /// One or two sentences on what is going on right now.
    public var summary: String
    public var understanding: Understanding
    public var approach: ApproachAssessment
    public var codeReview: CodeReview
    public var flags: Flags
    public var cutIn: CutInAdvice
    public var hint: HintAdvice
    public var playbook: [PlaybookLine]
    public var phaseAdvice: PhaseAdvice
    public var newClarifications: [NewClarification]
    public var evidence: [EvidenceNote]
    /// Help in a Codebase room: how far up each planted bug's hint ladder the mentor may go now. Empty in every
    /// other session, whose schema doesn't have it.
    public var ladder: [LadderStep] = []
    /// What lenient decoding changed to read the thinker's reply: values mapped, fields
    /// defaulted, list items dropped. Empty for a reply that matched the schema. Saved with
    /// the notebook (so the session log's `notebook` lines carry it) only when not empty.
    public var decodingRepairs: [DecodingRepair]

    public init(
        summary: String, understanding: Understanding, approach: ApproachAssessment, codeReview: CodeReview,
        flags: Flags, cutIn: CutInAdvice, hint: HintAdvice, playbook: [PlaybookLine], phaseAdvice: PhaseAdvice,
        newClarifications: [NewClarification], evidence: [EvidenceNote], decodingRepairs: [DecodingRepair] = []
    ) {
        self.summary = summary; self.understanding = understanding; self.approach = approach
        self.codeReview = codeReview; self.flags = flags; self.cutIn = cutIn; self.hint = hint
        self.playbook = playbook; self.phaseAdvice = phaseAdvice; self.newClarifications = newClarifications
        self.evidence = evidence; self.decodingRepairs = decodingRepairs
    }

    public struct Understanding: Codable, Sendable, Hashable {
        public enum Level: String, Codable, Sendable, Hashable, CaseIterable { case unknown, understood, partial, misunderstood }
        public var level: Level
        public var evidence: String
        public init(level: Level, evidence: String) { self.level = level; self.evidence = evidence }
    }

    public struct ApproachAssessment: Codable, Sendable, Hashable {
        public enum Correctness: String, Codable, Sendable, Hashable, CaseIterable { case none, correct, incorrect, unclear }
        /// A dossier solution id, a wrong-approach id, "novel", or "none".
        public var current: String
        /// The approach in the candidate's own words.
        public var description: String
        public var correctness: Correctness
        public var timeComplexity: String?
        public var spaceComplexity: String?
        public var concerns: [String]
        public init(
            current: String, description: String, correctness: Correctness, timeComplexity: String? = nil,
            spaceComplexity: String? = nil, concerns: [String] = []
        ) {
            self.current = current; self.description = description; self.correctness = correctness
            self.timeComplexity = timeComplexity; self.spaceComplexity = spaceComplexity; self.concerns = concerns
        }
    }

    public struct CodeReview: Codable, Sendable, Hashable {
        public enum Status: String, Codable, Sendable, Hashable, CaseIterable { case notStarted, inProgress, believedComplete }
        public var status: Status
        public var bugs: [Bug]
        public var missingEdgeCases: [String]
        public init(status: Status, bugs: [Bug] = [], missingEdgeCases: [String] = []) {
            self.status = status; self.bugs = bugs; self.missingEdgeCases = missingEdgeCases
        }
    }

    public struct Bug: Codable, Sendable, Hashable {
        public enum Severity: String, Codable, Sendable, Hashable, CaseIterable { case minor, major, critical }
        public var severity: Severity
        public var line: Int?
        public var description: String
        /// An input that would expose it, phrased so it can be said aloud.
        public var exposedBy: String?
        public init(severity: Severity, line: Int?, description: String, exposedBy: String?) {
            self.severity = severity; self.line = line; self.description = description; self.exposedBy = exposedBy
        }
    }

    /// Confidence 0...1 for each situation the engine may act on.
    public struct Flags: Codable, Sendable, Hashable {
        public var misunderstanding: Double
        public var wrongApproach: Double
        public var stuck: Double
        public var rambling: Double
        public var offTrack: Double
        public init(misunderstanding: Double = 0, wrongApproach: Double = 0, stuck: Double = 0, rambling: Double = 0, offTrack: Double = 0) {
            self.misunderstanding = misunderstanding; self.wrongApproach = wrongApproach; self.stuck = stuck
            self.rambling = rambling; self.offTrack = offTrack
        }
    }

    public struct CutInAdvice: Codable, Sendable, Hashable {
        public var should: Bool
        public var reason: CutInReason
        public var confidence: Double
        /// The question to ask after "Sorry, let me stop you there."
        public var line: String?
        public init(should: Bool, reason: CutInReason, confidence: Double, line: String?) {
            self.should = should; self.reason = reason; self.confidence = confidence; self.line = line
        }
        public static let none = CutInAdvice(should: false, reason: .none, confidence: 0, line: nil)
    }

    public struct HintAdvice: Codable, Sendable, Hashable {
        /// The highest hint level the interviewer has given so far, as far as the thinker can tell.
        public var levelGiven: Int
        public var due: Bool
        public var nextLevel: Int?
        /// The hint worded for this candidate, in their terms.
        public var wording: String?
        public init(levelGiven: Int, due: Bool, nextLevel: Int?, wording: String?) {
            self.levelGiven = levelGiven; self.due = due; self.nextLevel = nextLevel; self.wording = wording
        }
    }

    /// One bug's place on help's hint ladder in a Codebase room: step 1 points at the evidence, 2 at the part of the code, 3 says
    /// what goes wrong there. The engine takes a step only one at a time (`InterviewEngine.takeLadder`).
    public struct LadderStep: Codable, Sendable, Hashable {
        public var bug: String
        public var step: Int
        public init(bug: String, step: Int) { self.bug = bug; self.step = step }
    }

    /// "If the candidate does X, say Y."
    public struct PlaybookLine: Codable, Sendable, Hashable {
        public var condition: String
        public var say: String
        public init(condition: String, say: String) { self.condition = condition; self.say = say }
        private enum CodingKeys: String, CodingKey { case condition = "if", say }
    }

    public struct PhaseAdvice: Codable, Sendable, Hashable {
        public var moveTo: Phase?
        public var reason: String
        public init(moveTo: Phase?, reason: String) { self.moveTo = moveTo; self.reason = reason }
    }

    public struct NewClarification: Codable, Sendable, Hashable {
        public var question: String
        public var answer: String
        public init(question: String, answer: String) { self.question = question; self.answer = answer }
    }

    /// One observation for the report, tied to a rubric dimension and a moment.
    public struct EvidenceNote: Codable, Sendable, Hashable {
        public enum Polarity: String, Codable, Sendable, Hashable, CaseIterable { case positive, negative, neutral }
        /// Minutes since the interview started.
        public var minute: Double
        public var dimension: RubricDimension
        public var polarity: Polarity
        public var observation: String
        /// The candidate's words, verbatim, when there is a quotable moment.
        public var quote: String?
        public init(minute: Double, dimension: RubricDimension, polarity: Polarity, observation: String, quote: String? = nil) {
            self.minute = minute; self.dimension = dimension; self.polarity = polarity
            self.observation = observation; self.quote = quote
        }
    }

    /// A notebook before the thinker has run.
    public static let blank = Notebook(
        summary: "", understanding: Understanding(level: .unknown, evidence: ""),
        approach: ApproachAssessment(current: "none", description: "", correctness: .none),
        codeReview: CodeReview(status: .notStarted), flags: Flags(), cutIn: .none,
        hint: HintAdvice(levelGiven: 0, due: false, nextLevel: nil, wording: nil), playbook: [],
        phaseAdvice: PhaseAdvice(moveTo: nil, reason: ""), newClarifications: [], evidence: [])
}

// MARK: - Lenient decoding

extension Notebook {
    private enum CodingKeys: String, CodingKey {
        case summary, understanding, approach, codeReview, flags, cutIn, hint, playbook, phaseAdvice
        case newClarifications, evidence, ladder, decodingRepairs
    }

    /// Reads a thinker reply or a saved notebook. Every default is the value that makes the
    /// engine do nothing: flags at 0, no cut-in, hint level 0 (the engine keeps the highest
    /// level it has seen), no phase advice.
    public init(from decoder: any Decoder) throws {
        let log = RepairLog()
        let r = try LenientReader(root: JSONValue(from: decoder), log: log)
        let blank = Notebook.blank
        self.init(
            summary: try r.requiredString("summary"),
            understanding: r.object("understanding", default: blank.understanding) { u in
                Understanding(level: u.enumeration("level", default: .unknown), evidence: u.string("evidence"))
            },
            approach: r.object("approach", default: blank.approach) { a in
                ApproachAssessment(
                    current: a.string("current", default: "none"), description: a.string("description"),
                    correctness: a.enumeration("correctness", default: .unclear),
                    timeComplexity: a.optionalString("timeComplexity"), spaceComplexity: a.optionalString("spaceComplexity"),
                    concerns: a.strings("concerns"))
            },
            codeReview: r.object("codeReview", default: blank.codeReview) { c in
                CodeReview(
                    status: c.enumeration("status", default: .notStarted),
                    bugs: c.objects("bugs") { b in
                        Bug(severity: b.enumeration("severity", default: .major), line: b.int("line"),
                            description: try b.requiredString("description"), exposedBy: b.optionalString("exposedBy"))
                    },
                    missingEdgeCases: c.strings("missingEdgeCases"))
            },
            flags: r.object("flags", default: Flags()) { f in
                Flags(misunderstanding: f.confidence("misunderstanding"), wrongApproach: f.confidence("wrongApproach"),
                      stuck: f.confidence("stuck"), rambling: f.confidence("rambling"), offTrack: f.confidence("offTrack"))
            },
            cutIn: r.object("cutIn", default: .none) { c in
                CutInAdvice(should: c.bool("should", default: false), reason: c.enumeration("reason", default: .none),
                            confidence: c.confidence("confidence"), line: c.optionalString("line"))
            },
            hint: r.object("hint", default: blank.hint) { h in
                HintAdvice(levelGiven: max(0, h.int("levelGiven", default: 0)), due: h.bool("due", default: false),
                           nextLevel: h.int("nextLevel"), wording: h.optionalString("wording"))
            },
            playbook: r.objects("playbook") { p in
                // "condition" is the Swift name; a model that has seen it may use it instead of "if".
                let condition = p.has("condition") && !p.has("if") ? "condition" : "if"
                return PlaybookLine(condition: try p.requiredString(condition), say: try p.requiredString("say"))
            },
            phaseAdvice: r.object("phaseAdvice", default: blank.phaseAdvice) { p in
                PhaseAdvice(moveTo: p.optionalEnumeration("moveTo", allowed: Self.advisablePhases), reason: p.string("reason"))
            },
            newClarifications: r.objects("newClarifications") { c in
                NewClarification(question: try c.requiredString("question"), answer: try c.requiredString("answer"))
            },
            evidence: r.objects("evidence") { e in
                // A note without its moment or dimension would mislead the report; drop it.
                guard let minute = e.double("minute") else { throw SchemaMismatch(path: e.at("minute"), problem: "missing") }
                return EvidenceNote(
                    minute: minute, dimension: try e.requiredEnumeration("dimension"),
                    polarity: e.enumeration("polarity", default: .neutral), observation: try e.requiredString("observation"),
                    quote: e.optionalString("quote"))
            })
        // Only help in a Codebase room asks for it, so its absence is no repair.
        if r.has("ladder") { ladder = r.objects("ladder") { l in
            guard let step = l.int("step") else { throw SchemaMismatch(path: l.at("step"), problem: "missing") }
            return LadderStep(bug: try l.requiredString("bug"), step: step)
        } }
        decodingRepairs = r.savedRepairs() + log.repairs
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(summary, forKey: .summary)
        try c.encode(understanding, forKey: .understanding)
        try c.encode(approach, forKey: .approach)
        try c.encode(codeReview, forKey: .codeReview)
        try c.encode(flags, forKey: .flags)
        try c.encode(cutIn, forKey: .cutIn)
        try c.encode(hint, forKey: .hint)
        try c.encode(playbook, forKey: .playbook)
        try c.encode(phaseAdvice, forKey: .phaseAdvice)
        try c.encode(newClarifications, forKey: .newClarifications)
        try c.encode(evidence, forKey: .evidence)
        if !ladder.isEmpty { try c.encode(ladder, forKey: .ladder) }
        if !decodingRepairs.isEmpty { try c.encode(decodingRepairs, forKey: .decodingRepairs) }
    }

    /// The phases `phaseAdvice.moveTo` may name (the schema's enum).
    static let advisablePhases: [Phase] = [.clarify, .approach, .coding, .testing, .followUps, .wrapUp]
}

/// Why the engine may interrupt the candidate.
public enum CutInReason: String, Codable, Sendable, Hashable, CaseIterable {
    case none, misunderstanding, wrongApproach, rambling, timeLimit
}

extension Notebook {
    /// The structured-output schema for a coding session's thinker.
    public static let schema: JSONValue = schema(for: .coding)

    /// The structured-output schema for the thinker's reply. A system design session, a card and a story have no code to
    /// review, and their evidence is tied to their own dimensions.
    public static func schema(for format: SessionFormat, round: DesignRound = .hld, ladder: Bool = false) -> JSONValue {
        guard case .object(var fields) = fullSchema else { return fullSchema }
        // Help in a Codebase room: the hint ladder of each planted bug.
        if ladder, case .object(var properties)? = fields["properties"] {
            properties["ladder"] = Schema.array(Schema.object([
                "bug": Schema.string("A planted bug's id."),
                "step": Schema.integer("1, 2 or 3: the highest step the mentor may give now."),
            ]), "Every bug the mentor has started up the ladder for.")
            fields["properties"] = .object(properties)
            if case .array(let required)? = fields["required"] { fields["required"] = .array(required + [.string("ladder")]) }
        }
        guard format != .coding, case .object(var properties)? = fields["properties"] else { return fullSchema }
        // A Build round has code to review; only its evidence's dimensions differ.
        let noCode = format == .systemDesign || format.isTalk
        if noCode { properties["codeReview"] = nil }
        if case .object(var evidence)? = properties["evidence"], case .object(var item)? = evidence["items"],
           case .object(var inner)? = item["properties"] {
            inner["dimension"] = Schema.enumeration(RubricDimension.dimensions(for: format, round: round).map(\.rawValue))
            item["properties"] = .object(inner)
            evidence["items"] = .object(item)
            properties["evidence"] = .object(evidence)
        }
        fields["properties"] = .object(properties)
        if noCode, case .array(let required)? = fields["required"] {
            fields["required"] = .array(required.filter { $0 != .string("codeReview") })
        }
        return .object(fields)
    }

    private static let fullSchema: JSONValue = {
        let phases = advisablePhases.map(\.rawValue)
        let confidence = Schema.number("Confidence from 0 to 1.")
        return Schema.object([
            "summary": Schema.string("One or two sentences: what is happening right now and what matters next."),
            "understanding": Schema.object([
                "level": Schema.enumeration(Understanding.Level.allCases.map(\.rawValue)),
                "evidence": Schema.string("What the candidate said or did that shows it."),
            ]),
            "approach": Schema.object([
                "current": Schema.string("A solutionLadder id, a wrongApproaches id, \"novel\", or \"none\"."),
                "description": Schema.string("The approach in the candidate's own words."),
                "correctness": Schema.enumeration(ApproachAssessment.Correctness.allCases.map(\.rawValue)),
                "timeComplexity": Schema.nullable(Schema.string()),
                "spaceComplexity": Schema.nullable(Schema.string()),
                "concerns": Schema.array(Schema.string()),
            ]),
            "codeReview": Schema.object([
                "status": Schema.enumeration(CodeReview.Status.allCases.map(\.rawValue)),
                "bugs": Schema.array(Schema.object([
                    "severity": Schema.enumeration(Bug.Severity.allCases.map(\.rawValue)),
                    "line": Schema.nullable(Schema.integer("1-based line in the current code.")),
                    "description": Schema.string(),
                    "exposedBy": Schema.nullable(Schema.string("An input that exposes it, sayable aloud.")),
                ])),
                "missingEdgeCases": Schema.array(Schema.string()),
            ]),
            "flags": Schema.object([
                "misunderstanding": confidence, "wrongApproach": confidence, "stuck": confidence,
                "rambling": confidence, "offTrack": confidence,
            ]),
            "cutIn": Schema.object([
                "should": Schema.boolean(),
                "reason": Schema.enumeration(CutInReason.allCases.map(\.rawValue)),
                "confidence": confidence,
                "line": Schema.nullable(Schema.string("The question to ask after the interviewer stops them.")),
            ]),
            "hint": Schema.object([
                "levelGiven": Schema.integer("Highest hint level given so far; 0 if none."),
                "due": Schema.boolean(),
                "nextLevel": Schema.nullable(Schema.integer()),
                "wording": Schema.nullable(Schema.string("The next hint in the candidate's terms, as a question if possible.")),
            ]),
            "playbook": Schema.array(Schema.object([
                "if": Schema.string("A likely next move by the candidate."),
                "say": Schema.string("The exact short spoken reply."),
            ]), "Three to five lines."),
            "phaseAdvice": Schema.object([
                "moveTo": Schema.nullable(Schema.enumeration(phases)),
                "reason": Schema.string(),
            ]),
            "newClarifications": Schema.array(Schema.object([
                "question": Schema.string(), "answer": Schema.string(),
            ]), "Only answers the interviewer gave that neither the problem notes nor the clarifications you recorded earlier cover."),
            "evidence": Schema.array(Schema.object([
                "minute": Schema.number("Minutes since the start."),
                "dimension": Schema.enumeration(RubricDimension.dimensions(for: .coding).map(\.rawValue)),
                "polarity": Schema.enumeration(EvidenceNote.Polarity.allCases.map(\.rawValue)),
                "observation": Schema.string(),
                "quote": Schema.nullable(Schema.string("The candidate's exact words, if quotable.")),
            ]), "Only observations not already in the log as evidence you recorded."),
        ])
    }()
}
