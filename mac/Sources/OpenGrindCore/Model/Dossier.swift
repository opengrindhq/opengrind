import Foundation

/// Everything the interviewer knows about one problem, prepared before the interview.
/// The talker and thinker read it from a cached prompt prefix; the runner reads the
/// signature and tests.
public struct ProblemDossier: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var schemaVersion: Int
    public var title: String
    public var difficulty: Difficulty
    public var topics: [String]

    /// What the candidate sees (Markdown). Never contains hints.
    public var statement: String
    public var examples: [Example]
    public var constraints: [String]
    /// Diagrams shown with the statement (after the examples). Optional so dossiers written
    /// before figures existed still load; read them through `statementFigures`.
    public var figures: [StatementFigure]? = nil

    public var signature: Signature
    public var compare: CompareMode

    public var clarifications: [Clarification]
    public var solutionLadder: [SolutionStep]
    public var wrongApproaches: [WrongApproach]
    public var hints: [Hint]
    public var tests: [TestCase]
    public var followUps: [FollowUp]
    public var timePlan: TimePlan
    public var rubric: [RubricItem]
    /// Phrases that would give the key insight away; the output filter blocks them
    /// until the hint ladder has reached the matching level.
    public var neverReveal: [String]
    /// Terms to bias speech recognition toward (identifiers, algorithm names).
    public var vocabulary: [String]
    /// Free-form notes for the interviewer: common pitfalls, what a strong candidate does.
    public var interviewerNotes: String
    /// Where this dossier came from (e.g. "bundled", "generated:claude-opus-5-5 2026-10-29").
    public var provenance: String
    /// What Learn's teacher uses beyond the interview's notes.
    /// Nil in every dossier written before Learn, the bundled five included: the teacher then
    /// works from the solution ladder, the wrong approaches and the hints.
    public var teaching: TeachingNotes? = nil
    /// A system design question: nothing to run, a board instead of an editor.
    /// Nil for every coding problem.
    public var design: DesignNotes? = nil
    /// A SQL question: the answer is one query, run on a dataset per test. Nil for every other problem.
    public var sql: SQLTask? = nil
    /// A low-level design question converted to a blueprint. Nil for every other problem.
    public var build: BuildBlueprint? = nil
    /// A Build Interview or Learn session: the round's format and what the interviewer pushes on. Nil in Practice
    /// and for every other problem.
    public var buildRound: BuildRoundNotes? = nil
    /// Words to use in place of a held-back phrase. Nil for a question written before it.
    public var safeWords: [SafeWord]? = nil
    /// A Fundamentals card or a Behavioural story question, which only help runs on. Nil for every other problem.
    public var talk: TalkNotes? = nil
    /// A Codebase Interview: the format, its phases, the dossier and what the room holds back. Nil in Practice
    /// and for every other problem.
    public var codebaseRound: CodebaseRoundNotes? = nil
    /// The written solution users read from Solution on its page (`solutions/editorial.md`), which a walkthrough's teacher explains
    /// from. Nil for a question without one, SQL's included, and in a dossier saved before it.
    public var editorial: String? = nil

    /// System design with design notes, Build for a Build Interview or Learn round, otherwise coding. A Build
    /// question in Practice stays coding: tests judge it and there is no voice.
    public var format: SessionFormat {
        if let talk { return talk.kind == .card ? .card : .story }
        if codebaseRound != nil { return .codebase }
        return design != nil ? .systemDesign : buildRound != nil ? .build : .coding
    }
    public var isDesign: Bool { design != nil }
    /// Talk only: no code, no tests, no board.
    public var isTalk: Bool { talk != nil }
    /// The kind of system design round; HLD's for anything else, which never reads it.
    public var designRound: DesignRound { DesignRound(trackID: design?.trackID) }
    public var isBuild: Bool { build != nil }

    public init(
        id: String, schemaVersion: Int = 1, title: String, difficulty: Difficulty, topics: [String],
        statement: String, examples: [Example], constraints: [String], signature: Signature,
        compare: CompareMode = .exact, clarifications: [Clarification], solutionLadder: [SolutionStep],
        wrongApproaches: [WrongApproach], hints: [Hint], tests: [TestCase], followUps: [FollowUp],
        timePlan: TimePlan, rubric: [RubricItem], neverReveal: [String], vocabulary: [String],
        interviewerNotes: String, provenance: String
    ) {
        self.id = id; self.schemaVersion = schemaVersion; self.title = title; self.difficulty = difficulty
        self.topics = topics; self.statement = statement; self.examples = examples; self.constraints = constraints
        self.signature = signature; self.compare = compare; self.clarifications = clarifications
        self.solutionLadder = solutionLadder; self.wrongApproaches = wrongApproaches; self.hints = hints
        self.tests = tests; self.followUps = followUps; self.timePlan = timePlan; self.rubric = rubric
        self.neverReveal = neverReveal; self.vocabulary = vocabulary; self.interviewerNotes = interviewerNotes
        self.provenance = provenance
    }
}

/// The dossier's teaching fields, for Learn. Every field reads as empty when missing, so a
/// partly written block still decodes. The older analogies, step-by-step pictures and practice
/// variants are not read: the board can't draw the pictures, and a lesson replaces them.
public struct TeachingNotes: Codable, Sendable, Hashable {
    /// The path to the key insight as a teacher tells it: the brute force a learner would
    /// write, why it is slow (the wasted work), and the realisation that removes the waste.
    public var intuition: String
    /// Concepts to have first ("what a heap's top is", "prefix sums").
    public var prerequisites: [String]
    /// The order a design lesson takes, a step for each question the design answers. Empty for a
    /// question written before it.
    public var lesson: [LessonStep]
    /// A written lesson's recap (a story question's `lesson.yaml`), said in order at the end. Nil for a dossier's lesson.
    public var recap: [StoryBeat]? = nil
    /// The words a written lesson teaches, each in its step, and the ones an interviewer holds back (`terms.yaml`). Nil for a
    /// dossier's lesson.
    public var terms: [StoryTerm]? = nil

    public init(intuition: String, prerequisites: [String] = [], lesson: [LessonStep] = [], recap: [StoryBeat]? = nil,
                terms: [StoryTerm]? = nil) {
        self.intuition = intuition; self.prerequisites = prerequisites; self.lesson = lesson; self.recap = recap; self.terms = terms
    }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        intuition = try c.decodeIfPresent(String.self, forKey: .intuition) ?? ""
        prerequisites = try c.decodeIfPresent([String].self, forKey: .prerequisites) ?? []
        lesson = try c.decodeIfPresent([LessonStep].self, forKey: .lesson) ?? []
        recap = try c.decodeIfPresent([StoryBeat].self, forKey: .recap)
        terms = try c.decodeIfPresent([StoryTerm].self, forKey: .terms)
    }

    public var isEmpty: Bool { intuition.trimmed.isEmpty && prerequisites.isEmpty && lesson.isEmpty }

    /// A written lesson: every step is a story's, written to be taught as it stands (`StoryStep`), not a goal to unpack.
    public var isStory: Bool { !lesson.isEmpty && lesson.allSatisfy { $0.story != nil } }

    /// One step of a lesson: the question that opens it, what the learner can say or do before the lesson moves on (an
    /// exit test, not a script), and the figures that go up in it, by id or id:group, as their groups' roles allow.
    public struct LessonStep: Codable, Sendable, Hashable {
        public var ask: String
        public var goal: String
        public var figures: [String]?
        /// The step as a story question's lesson writes it. Nil in a dossier's lesson.
        public var story: StoryStep?
        public init(ask: String, goal: String, figures: [String]? = nil, story: StoryStep? = nil) {
            self.ask = ask; self.goal = goal; self.figures = figures; self.story = story
        }
    }
}

/// One step of a written lesson (a story question's `lesson.yaml`, its numbers filled in): the step as its writer means it to be
/// taught. The teacher frames it, asks its question, takes the answer by what the step expects, says its beats in order with
/// their board moves and notes, and checks its exit. Figures are named as the board's menu names them (`id` or `id:group`).
public struct StoryStep: Codable, Sendable, Hashable {
    /// The outline's step id, and the step's title as the page heads it.
    public var id: String
    public var title: String
    /// The problem this step solves, said before its question.
    public var frame: String
    /// What a right answer says, in a few words each.
    public var right: [String]
    /// The wrong answers the writer expects, each with what breaks it and the figure that shows it.
    public var wrong: [StoryWrongAnswer]
    /// The one hint for a learner who is stuck.
    public var hint: String
    public var beats: [StoryBeat]
    /// The check-yourself question the step ends on. Nil when the page has none for it.
    public var exit: String?
    /// The word this step teaches, if any.
    public var term: StoryTerm?
    /// The growing map's stage beside this step (`diagram:<group>`); nil before the map has a stage.
    public var map: String?
    /// A Build question's stage this step teaches (`BuildStage.id`): the room's spec shows the stages up to it. Nil when the step takes none.
    public var stage: String?

    public init(id: String, title: String, frame: String, right: [String], wrong: [StoryWrongAnswer] = [], hint: String,
                beats: [StoryBeat], exit: String? = nil, term: StoryTerm? = nil, map: String? = nil, stage: String? = nil) {
        self.id = id; self.title = title; self.frame = frame; self.right = right; self.wrong = wrong; self.hint = hint
        self.beats = beats; self.exit = exit; self.term = term; self.map = map; self.stage = stage
    }
}

/// A wrong answer a written lesson expects: what the learner says, why it breaks, and the figure that shows it breaking.
public struct StoryWrongAnswer: Codable, Sendable, Hashable {
    public var says: String
    public var breaks: String
    public var shows: String?
    public init(says: String, breaks: String, shows: String? = nil) { self.says = says; self.breaks = breaks; self.shows = shows }
}

/// One beat of a written lesson: a stretch to say, the board move that goes with it, and the note it writes.
public struct StoryBeat: Codable, Sendable, Hashable {
    public var say: String
    public var board: String?
    public var note: String?
    public init(say: String, board: String? = nil, note: String? = nil) { self.say = say; self.board = board; self.note = note }
}

/// A word a story question teaches: its standard name, its meaning in a few words, the step that teaches it, and for one the
/// interviewer holds back, what to say instead.
public struct StoryTerm: Codable, Sendable, Hashable {
    public var name: String
    public var plain: String
    /// The outline step id (or scope, numbers, a deep dive's id) that teaches it.
    public var step: String
    public var also: [String]?
    public var heldBack: Bool?
    public var sayInstead: String?
    public init(name: String, plain: String, step: String, also: [String]? = nil, heldBack: Bool? = nil, sayInstead: String? = nil) {
        self.name = name; self.plain = plain; self.step = step; self.also = also; self.heldBack = heldBack; self.sayInstead = sayInstead
    }
}

/// Words for a held-back phrase that name the thing without giving it away, for when the talk has to name
/// it before the learner has found it.
public struct SafeWord: Codable, Sendable, Hashable {
    /// A phrase of `neverReveal`.
    public var phrase: String
    /// What to say instead.
    public var say: String
    private enum CodingKeys: String, CodingKey { case phrase = "for", say }
    public init(phrase: String, say: String) { self.phrase = phrase; self.say = say }
}

/// What a SQL dossier has that a coding one doesn't. Its tests carry the dataset's `INSERT`
/// statements as their one argument and the expected table, `{"columns": [...], "rows": [[...]]}`, as the answer.
public struct SQLTask: Codable, Sendable, Hashable {
    /// The `CREATE TABLE` statements the candidate sees; run before every dataset.
    public var schema: String
    /// The result's columns in order. A candidate's names must match them, case aside.
    public var columns: [String]
    /// The statement fixes the row order, so rows must come in it. Otherwise they are compared as a bag.
    public var ordered: Bool
    /// Relative tolerance for numbers.
    public var tolerance: Double
    /// The tables' columns, for the statement to draw; nil from a build before it worked them out.
    public var tables: [SQLSchemaTable]?

    public init(schema: String, columns: [String], ordered: Bool, tolerance: Double = 1e-9, tables: [SQLSchemaTable]? = nil) {
        self.schema = schema; self.columns = columns; self.ordered = ordered; self.tolerance = tolerance; self.tables = tables
    }
}

extension SQLTask {
    /// The statement's section on the tables: the definitions in full, as prompts read them. The statement page draws it as tables.
    public static func tablesBlock(schema: String) -> String {
        "## Tables\n\n```sql\n\(schema.trimmingCharacters(in: .whitespacesAndNewlines))\n```"
    }
}

/// One table of a SQL question's schema, as the build reads it from the engine.
public struct SQLSchemaTable: Codable, Sendable, Hashable {
    public struct Column: Codable, Sendable, Hashable {
        public var name: String
        public var type: String
        /// What the schema declares, in its words: PRIMARY KEY, NOT NULL…
        public var constraints: String?
        /// The schema's own comment on the column.
        public var note: String?
        public init(name: String, type: String, constraints: String? = nil, note: String? = nil) {
            self.name = name; self.type = type; self.constraints = constraints; self.note = note
        }
    }
    public var name: String
    public var columns: [Column]
    public init(name: String, columns: [Column]) {
        self.name = name; self.columns = columns
    }
}

/// Rows of a table: what an example puts in one, or the result it should give.
public struct SQLRows: Codable, Sendable, Hashable {
    public var name: String?
    public var columns: [String]
    public var rows: [[JSONValue]]
    public init(name: String? = nil, columns: [String], rows: [[JSONValue]]) {
        self.name = name; self.columns = columns; self.rows = rows
    }

    /// A value as a table shows it: NULL spelled out, a whole real with its point, so 2.0 doesn't read as the integer 2.
    public static func text(_ value: JSONValue) -> String {
        switch value {
        case .null: "NULL"
        case .string(let s): s
        case .int(let i): String(i)
        case .double(let d): d == d.rounded() && abs(d) < 1e15 ? String(format: "%.1f", d) : String(d)
        case .bool(let b): b ? "1" : "0"
        case .array, .object: value.compactText
        }
    }

    public static func isNumber(_ value: JSONValue) -> Bool {
        switch value {
        case .int, .double: true
        default: false
        }
    }

    /// Whether a column reads as numbers, for lining it up on the right: every value is one, or NULL.
    public func isNumeric(column: Int) -> Bool {
        !rows.isEmpty && rows.allSatisfy { column < $0.count && (Self.isNumber($0[column]) || $0[column] == .null) }
    }
}

/// What a system design dossier has that a coding one doesn't.
public struct DesignNotes: Codable, Sendable, Hashable {
    /// The level as the question states it ("expert"): `Difficulty` has only three.
    public var level: String
    /// The track's name ("High-level design").
    public var track: String
    /// The whole reference design as plain text, for the second interviewer and the report. The
    /// voices never see it: a design in their context gets read out.
    public var referenceDesign: String
    /// The numbers to answer scale questions with, so the interviewer gives one set of them.
    public var scale: [String]
    /// What to push on in the deep dive, in order of how much each one tells.
    public var deepDives: [FollowUp]
    /// The track's id in the catalog ("hld", "ml"), which picks the kind of round. Nil in a session saved before.
    public var trackID: String? = nil

    public init(level: String, track: String, referenceDesign: String = "", scale: [String] = [], deepDives: [FollowUp] = [],
                trackID: String? = nil) {
        self.level = level; self.track = track; self.referenceDesign = referenceDesign; self.scale = scale; self.deepDives = deepDives
        self.trackID = trackID
    }
}

public enum Difficulty: String, Codable, Sendable, Hashable, CaseIterable {
    case easy, medium, hard
}

public struct Example: Codable, Sendable, Hashable {
    public var input: String
    public var output: String
    public var explanation: String?
    /// A SQL question's example, for the statement to draw as tables; `input` and `output` are the same as text, for prompts.
    public var inputTables: [SQLRows]?
    public var outputTable: SQLRows?
    /// A Build question's example: the stage it belongs to.
    public var stage: String? = nil
    public init(
        input: String, output: String, explanation: String? = nil, inputTables: [SQLRows]? = nil, outputTable: SQLRows? = nil,
        stage: String? = nil
    ) {
        self.input = input; self.output = output; self.explanation = explanation
        self.inputTables = inputTables; self.outputTable = outputTable; self.stage = stage
    }
}

/// How the candidate's code is called. `function` covers most problems; `design`
/// covers "implement this class" problems (LRU cache etc.), driven by an op list.
public enum Signature: Codable, Sendable, Hashable {
    case function(FunctionSignature)
    case design(DesignSignature)

    private enum CodingKeys: String, CodingKey { case kind, function, design }
    public init(from decoder: Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        switch try c.decode(String.self, forKey: .kind) {
        case "function": self = .function(try c.decode(FunctionSignature.self, forKey: .function))
        case "design": self = .design(try c.decode(DesignSignature.self, forKey: .design))
        case let other:
            throw DecodingError.dataCorruptedError(forKey: .kind, in: c, debugDescription: "Unknown signature kind \(other)")
        }
    }
    public func encode(to encoder: Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        switch self {
        case .function(let f): try c.encode("function", forKey: .kind); try c.encode(f, forKey: .function)
        case .design(let d): try c.encode("design", forKey: .kind); try c.encode(d, forKey: .design)
        }
    }
}

public struct FunctionSignature: Codable, Sendable, Hashable {
    /// Function name in snake_case; harnesses convert to camelCase for Java/JavaScript.
    public var name: String
    public var params: [Param]
    public var returns: ValueType
    /// For "modify in place" problems: index of the argument whose value after the call is the answer
    /// (counting parameters that aren't passed).
    public var inPlaceArgument: Int?
    /// The function returns one node of an argument; the answer is where it is, `"root[3]"`.
    public var returnsNode: Bool?
    /// The returned structure must be made of new nodes, none of the arguments' (a deep copy).
    public var returnsCopy: Bool?
    public init(name: String, params: [Param], returns: ValueType, inPlaceArgument: Int? = nil,
                returnsNode: Bool? = nil, returnsCopy: Bool? = nil) {
        self.name = name; self.params = params; self.returns = returns; self.inPlaceArgument = inPlaceArgument
        self.returnsNode = returnsNode; self.returnsCopy = returnsCopy
    }

    /// The parameters the function itself takes.
    public var passedParams: [Param] { params.filter(\.isPassed) }
}

public struct DesignSignature: Codable, Sendable, Hashable {
    public var className: String
    public var constructor: [Param]
    public var methods: [Method]
    public struct Method: Codable, Sendable, Hashable {
        public var name: String
        public var params: [Param]
        public var returns: ValueType
        public init(name: String, params: [Param], returns: ValueType) {
            self.name = name; self.params = params; self.returns = returns
        }
    }
    public init(className: String, constructor: [Param], methods: [Method]) {
        self.className = className; self.constructor = constructor; self.methods = methods
    }
}

public struct Param: Codable, Sendable, Hashable {
    public var name: String
    public var type: ValueType
    /// False for a value the harness builds but doesn't pass: the list a given node belongs to, or the
    /// bad version behind a provided `isBadVersion`.
    public var passed: Bool?
    /// The most calls the code may make to this API or provided global.
    public var maxCalls: Int?
    public init(name: String, type: ValueType, passed: Bool? = nil, maxCalls: Int? = nil) {
        self.name = name; self.type = type; self.passed = passed; self.maxCalls = maxCalls
    }

    public var isPassed: Bool { passed != false }
}

/// Type grammar shared by every language harness. Encoded as a string:
/// `int`, `long`, `double`, `bool`, `string`, `char`, `void`, `list<T>`, `ListNode`, `TreeNode`, or a kind's
/// name (`graph`, `nested`, `mountain` …).
/// `ListNode` is serialized as a JSON array of values; `TreeNode` as a level-order array with nulls.
public indirect enum ValueType: Sendable, Hashable, Codable, CustomStringConvertible {
    case int, long, double, bool, string, char, void
    case list(ValueType)
    case listNode
    case treeNode
    case kind(Kind)

    /// Structures, APIs and provided globals every harness builds (their JSON is in
    /// docs/catalog-format.md).
    public enum Kind: String, CaseIterable, Sendable, Hashable {
        case graph, narytree, randomlist, nexttree, multilevel, dlist, treelist, quadtree, nested, employee
        case mountain, master, formula, iterator
        case matrix, pages, reader, sea, gridmaster, robot, readbuf
        case badversion, guessgame, rand7, read4

        /// The class candidates use. The node kinds are all `Node`, as interviews call them; only one is
        /// defined for a question.
        public var className: String {
            switch self {
            case .graph, .narytree, .randomlist, .nexttree, .multilevel, .dlist, .treelist, .quadtree: "Node"
            case .nested: "NestedInteger"
            case .employee: "Employee"
            case .mountain: "MountainArray"
            case .master: "Master"
            case .formula: "CustomFunction"
            case .iterator: "Iterator"
            case .matrix: "BinaryMatrix"
            case .pages: "HtmlParser"
            case .reader: "ArrayReader"
            case .sea: "Sea"
            case .gridmaster: "GridMaster"
            case .robot: "Robot"
            case .readbuf: "char[]"
            case .badversion: "VersionControl"
            case .guessgame: "GuessGame"
            case .rand7: "Rand7"
            case .read4: "Reader4"
            }
        }

        /// Not a value the code receives: a function the harness provides for the test (Java: a class
        /// the solution extends).
        public var isGlobal: Bool { self == .badversion || self == .guessgame || self == .rand7 || self == .read4 }
    }

    public var description: String {
        switch self {
        case .int: "int"
        case .long: "long"
        case .double: "double"
        case .bool: "bool"
        case .string: "string"
        case .char: "char"
        case .void: "void"
        case .list(let t): "list<\(t.description)>"
        case .listNode: "ListNode"
        case .treeNode: "TreeNode"
        case .kind(let k): k.rawValue
        }
    }

    public static func parse(_ text: String) throws -> ValueType {
        let t = text.trimmingCharacters(in: .whitespaces)
        switch t {
        case "int": return .int
        case "long": return .long
        case "double", "float": return .double
        case "bool", "boolean": return .bool
        case "string", "str": return .string
        case "char": return .char
        case "void", "none": return .void
        case "ListNode": return .listNode
        case "TreeNode": return .treeNode
        default:
            if let kind = Kind(rawValue: t) { return .kind(kind) }
            if t.hasPrefix("list<"), t.hasSuffix(">") {
                return .list(try parse(String(t.dropFirst(5).dropLast())))
            }
            throw ValueTypeError.unknown(t)
        }
    }

    public init(from decoder: Decoder) throws {
        self = try ValueType.parse(try decoder.singleValueContainer().decode(String.self))
    }
    public func encode(to encoder: Encoder) throws {
        var c = encoder.singleValueContainer()
        try c.encode(description)
    }
}

public enum ValueTypeError: Error, Equatable { case unknown(String) }

/// How a returned value is checked against the expected value.
public enum CompareMode: Codable, Sendable, Hashable {
    case exact
    /// Top-level list order does not matter.
    case unorderedList
    /// List of lists where neither level's order matters (e.g. grouping problems).
    case unorderedNested
    /// Numbers compared with an absolute tolerance.
    case float(tolerance: Double)
    /// A Python function `check(args, expected, actual) -> bool` decides.
    case custom(pythonChecker: String)

    private enum CodingKeys: String, CodingKey { case mode, tolerance, pythonChecker }
    public init(from decoder: Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        switch try c.decode(String.self, forKey: .mode) {
        case "exact": self = .exact
        case "unorderedList": self = .unorderedList
        case "unorderedNested": self = .unorderedNested
        case "float": self = .float(tolerance: try c.decodeIfPresent(Double.self, forKey: .tolerance) ?? 1e-6)
        case "custom": self = .custom(pythonChecker: try c.decode(String.self, forKey: .pythonChecker))
        case let other:
            throw DecodingError.dataCorruptedError(forKey: .mode, in: c, debugDescription: "Unknown compare mode \(other)")
        }
    }
    public func encode(to encoder: Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        switch self {
        case .exact: try c.encode("exact", forKey: .mode)
        case .unorderedList: try c.encode("unorderedList", forKey: .mode)
        case .unorderedNested: try c.encode("unorderedNested", forKey: .mode)
        case .float(let t): try c.encode("float", forKey: .mode); try c.encode(t, forKey: .tolerance)
        case .custom(let p): try c.encode("custom", forKey: .mode); try c.encode(p, forKey: .pythonChecker)
        }
    }
}

public struct Clarification: Codable, Sendable, Hashable {
    /// The kind of question a candidate might ask ("Can the array be empty?").
    public var question: String
    /// What the interviewer answers.
    public var answer: String
    /// True if the interviewer should state this without being asked (it is in the statement's spirit).
    public var volunteer: Bool
    /// Example groups that may go up with the answer, by id or id:group.
    public var figures: [String]? = nil
    public init(question: String, answer: String, volunteer: Bool = false, figures: [String]? = nil) {
        self.question = question; self.answer = answer; self.volunteer = volunteer; self.figures = figures
    }
}

public struct SolutionStep: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var name: String
    public var idea: String
    public var timeComplexity: String
    public var spaceComplexity: String
    public var optimal: Bool
    public var keyInsight: String
    /// Reference implementation in Python using the dossier signature. Verified by the runner.
    /// The reference code: Python for a DSA question, the query for a SQL one (the name predates SQL).
    public var referencePython: String?
    public var commonBugs: [String]
    /// The reference code in every language the catalog has it in, by `CodeLanguage` raw value (`python`, `cpp`, `java`,
    /// `javascript`, `sql`): an optimal DSA approach has all four. Nil in a dossier saved before it; read it through `code(in:)`.
    public var referenceCode: [String: String]? = nil
    public init(
        id: String, name: String, idea: String, timeComplexity: String, spaceComplexity: String, optimal: Bool,
        keyInsight: String, referencePython: String? = nil, commonBugs: [String] = []
    ) {
        self.id = id; self.name = name; self.idea = idea; self.timeComplexity = timeComplexity
        self.spaceComplexity = spaceComplexity; self.optimal = optimal; self.keyInsight = keyInsight
        self.referencePython = referencePython; self.commonBugs = commonBugs
    }

    /// The reference code in a language: `referenceCode`'s, else `referencePython` for Python, or for SQL on a SQL question,
    /// whose `referencePython` holds the query.
    public func code(in language: CodeLanguage) -> String? {
        if let code = referenceCode?[language.rawValue], !code.trimmed.isEmpty { return code }
        guard language == .python || language == .sql, let code = referencePython, !code.trimmed.isEmpty else { return nil }
        return code
    }
}

public struct WrongApproach: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var idea: String
    public var whyWrong: String
    /// A concrete input that breaks it, phrased so the interviewer can say it aloud.
    public var counterexample: String
    /// A question that lets the candidate discover the flaw themselves.
    public var probe: String
    /// The wrong idea's code in Python, which fails its counterexample: what a try on its run records. Nil in a
    /// dossier saved before, and for a question whose wrong ideas are no Python.
    public var referencePython: String?
    /// The figures that show the case breaking it, by id or id:group.
    public var figures: [String]? = nil
    /// The id of the test it fails, one of `tests`: the counterexample's input and its right answer. Nil in a dossier saved
    /// before, and for a SQL question.
    public var test: String? = nil
    public init(id: String, idea: String, whyWrong: String, counterexample: String, probe: String, referencePython: String? = nil,
                test: String? = nil) {
        self.id = id; self.idea = idea; self.whyWrong = whyWrong; self.counterexample = counterexample; self.probe = probe
        self.referencePython = referencePython; self.test = test
    }
}

extension ProblemDossier {
    /// The dossier as a finished session keeps it (`report-input.json`): without each wrong idea's Python, which only a try in
    /// the live session reads, and without the editorial and the reference code by language, which only a walkthrough's teacher
    /// and its room read. History, the report and its retry never read them.
    public var savedForHistory: ProblemDossier {
        var out = self
        for i in out.wrongApproaches.indices { out.wrongApproaches[i].referencePython = nil }
        for i in out.solutionLadder.indices { out.solutionLadder[i].referenceCode = nil }
        out.editorial = nil
        return out
    }
}

public struct Hint: Codable, Sendable, Hashable {
    /// 1 = gentlest nudge. Higher levels give more away.
    public var level: Int
    public var text: String
    /// When this hint is appropriate, as a situation ("has the brute force and doesn't see how to
    /// beat it"), never minutes: how long to wait belongs to the interviewer's style.
    public var when: String
    public init(level: Int, text: String, when: String) { self.level = level; self.text = text; self.when = when }
}

public struct TestCase: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    /// Positional arguments for `.function`; for `.design`, `[ops, opArgs]` as in the usual op-list format.
    public var args: [JSONValue]
    public var expected: JSONValue
    public var category: Category
    /// Visible tests are the statement examples; hidden ones are only reported as pass/fail counts.
    public var visible: Bool
    public var note: String?
    /// A Build question's test: the stage it belongs to.
    public var stage: String? = nil
    /// A Codebase large test's own limit, timed as the harness times a test: the calls only. Nil for every
    /// other test, which gets the runner's usual limit.
    public var timeMs: TestTimeLimit? = nil
    /// The Java worker stack this test runs on, in MB: a Codebase phase's `stackMb`. Nil is the harness's own stack.
    public var stackMb: Int? = nil
    public enum Category: String, Codable, Sendable, Hashable { case basic, edge, large }
    public init(
        id: String, args: [JSONValue], expected: JSONValue, category: Category = .basic, visible: Bool = false,
        note: String? = nil, stage: String? = nil, timeMs: TestTimeLimit? = nil, stackMb: Int? = nil
    ) {
        self.id = id; self.args = args; self.expected = expected; self.category = category
        self.visible = visible; self.note = note; self.stage = stage; self.timeMs = timeMs; self.stackMb = stackMb
    }
}

/// A test's own time limit: one for every language, or one per language (`{"python": 9000, "java": 3000}`).
public enum TestTimeLimit: Codable, Sendable, Hashable {
    case all(Int)
    case perLanguage([String: Int])

    /// The limit in `language`; nil when a per-language limit names none for it.
    public func milliseconds(for language: CodeLanguage) -> Int? {
        switch self {
        case .all(let ms): ms
        case .perLanguage(let byLanguage): byLanguage[language.rawValue]
        }
    }

    public init(from decoder: any Decoder) throws {
        let container = try decoder.singleValueContainer()
        if let ms = try? container.decode(Int.self) { self = .all(ms) } else { self = .perLanguage(try container.decode([String: Int].self)) }
    }

    public func encode(to encoder: any Encoder) throws {
        var container = encoder.singleValueContainer()
        switch self {
        case .all(let ms): try container.encode(ms)
        case .perLanguage(let byLanguage): try container.encode(byLanguage)
        }
    }
}

public struct FollowUp: Codable, Sendable, Hashable {
    public var question: String
    public var goodAnswer: String
    /// The figures that go up with it, by id or id:group, as their groups' roles allow.
    public var figures: [String]? = nil
    /// A deep dive's second push: what to ask when the first answer stays at the surface.
    public var push: String? = nil
    public init(question: String, goodAnswer: String, figures: [String]? = nil, push: String? = nil) {
        self.question = question; self.goodAnswer = goodAnswer; self.figures = figures; self.push = push
    }
}

/// Minutes per phase for a reference 45-minute interview; scaled to the configured length.
public struct TimePlan: Codable, Sendable, Hashable {
    public var intro: Double
    public var clarify: Double
    public var approach: Double
    public var coding: Double
    public var testing: Double
    public var followUps: Double
    public var wrapUp: Double
    public init(intro: Double, clarify: Double, approach: Double, coding: Double, testing: Double, followUps: Double, wrapUp: Double) {
        self.intro = intro; self.clarify = clarify; self.approach = approach; self.coding = coding
        self.testing = testing; self.followUps = followUps; self.wrapUp = wrapUp
    }
    public static let standard45 = TimePlan(intro: 2, clarify: 4, approach: 9, coding: 18, testing: 6, followUps: 4, wrapUp: 2)
    public var total: Double { intro + clarify + approach + coding + testing + followUps + wrapUp }

    public func minutes(for phase: Phase) -> Double {
        switch phase {
        case .intro: intro
        case .clarify: clarify
        case .approach: approach
        case .coding: coding
        case .testing: testing
        case .followUps: followUps
        case .wrapUp: wrapUp
        case .notStarted, .ended: 0
        }
    }

    /// The same proportions stretched or squeezed to `totalMinutes`.
    public func scaled(to totalMinutes: Double) -> TimePlan {
        let f = totalMinutes / max(total, 1)
        return TimePlan(intro: intro * f, clarify: clarify * f, approach: approach * f, coding: coding * f,
                        testing: testing * f, followUps: followUps * f, wrapUp: wrapUp * f)
    }
}

public struct RubricItem: Codable, Sendable, Hashable {
    public var dimension: RubricDimension
    public var strong: String
    public var weak: String
    public init(dimension: RubricDimension, strong: String, weak: String) {
        self.dimension = dimension; self.strong = strong; self.weak = weak
    }
}

public enum RubricDimension: String, Codable, Sendable, Hashable, CaseIterable {
    case problemSolving, coding, communication, testing, complexity
    // System design; communication is shared.
    case requirements, estimation, architecture, deepDive, tradeoffs
    // Build; testing and communication are shared.
    case modelling, extensibility, correctness, codeQuality
    // An ML system design round; communication is shared.
    case framing, dataAndFeatures, modelChoice, evaluation, servingAndMonitoring

    /// What a session of this format is judged on, in the order every screen shows them. A system design
    /// session's depend on its kind of round.
    public static func dimensions(for format: SessionFormat, round: DesignRound = .hld) -> [RubricDimension] {
        switch format {
        case .coding: [.problemSolving, .coding, .testing, .complexity, .communication]
        case .systemDesign: round.dimensions
        case .build: [.modelling, .extensibility, .correctness, .codeQuality, .testing, .communication]
        // Help on a card or a story writes no report; its notes say whether what was said is right and well told.
        case .card: [.correctness, .communication]
        case .story: [.communication]
        // A Codebase Interview is judged on its own six dimensions (`CodebaseDimension`), not these.
        case .codebase: [.problemSolving, .communication]
        }
    }
}

/// What kind of interview a dossier is for: code that runs against tests, a system drawn on a
/// board and talked through, or classes designed and built. The engine, voices and report are shared.
public enum SessionFormat: String, Codable, Sendable, Hashable, CaseIterable {
    case coding, systemDesign, build
    /// A Fundamentals card and a Behavioural story question: talk only, and only in help.
    case card, story
    /// A Codebase Interview: a project someone else wrote, its phases opened by passing runs, with or without the
    /// assistant in the room.
    case codebase

    public var isTalk: Bool { self == .card || self == .story }
    /// The candidate's code is a project of files, written as one text (`BuildProjectText`).
    public var isProject: Bool { self == .build || self == .codebase }
}
