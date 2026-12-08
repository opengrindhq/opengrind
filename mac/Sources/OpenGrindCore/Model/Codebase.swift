import Foundation

/// How a Codebase round runs. The raw values are the words in page JSON, codebase.yaml and attempt.format.
public enum CodebaseFormat: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case inheritedProject = "inherited-project", codeReading = "code-reading", assessment, onYourOwn = "on-your-own"

    public var id: String { rawValue }

    /// The bit of this format in `question.formats` for a Codebase question.
    public var bit: Int {
        switch self {
        case .inheritedProject: 1
        case .codeReading: 2
        case .assessment: 4
        case .onYourOwn: 8
        }
    }

    /// The formats set in `question.formats`, in the usual order; none for no bits.
    public static func formats(bits: Int?) -> [CodebaseFormat] {
        guard let bits else { return [] }
        return allCases.filter { bits & $0.bit != 0 }
    }

    public var title: String {
        switch self {
        case .inheritedProject: "Inherited project"
        case .codeReading: "Code reading"
        case .assessment: "Assessment"
        case .onYourOwn: "On your own"
        }
    }

    /// Every format but On your own has the assistant in the room.
    public var withAI: Bool { self != .onYourOwn }

    /// What the assistant may do in this format; nil when there is none.
    public var assistant: CodebaseAssistantRights? {
        switch self {
        case .inheritedProject: CodebaseAssistantRights(strongOnRequest: true, codeBlockLines: nil)
        case .codeReading: CodebaseAssistantRights(strongOnRequest: false, codeBlockLines: nil)
        case .assessment: CodebaseAssistantRights(strongOnRequest: false, codeBlockLines: 3)
        case .onYourOwn: nil
        }
    }

    /// Whether this format runs `phase`: Assessment runs only fix and build, and an explain phase runs only in Code reading and
    /// On your own.
    public func runs(_ phase: CodebasePhase) -> Bool {
        switch phase.kind {
        case .fix, .build: true
        case .scale, .speedUp: self != .assessment
        case .explain: self == .codeReading || self == .onYourOwn
        }
    }

    /// Assessment ends with Submit, which judges every hidden test, the scale or speed-up phase's included.
    public var submits: Bool { self == .assessment }
}

/// The assistant's rights in a format. It never edits files in any Codebase format.
public struct CodebaseAssistantRights: Sendable, Hashable {
    /// The strong model may be picked; otherwise only the fast one runs.
    public var strongOnRequest: Bool
    /// A reply's code block longer than this is cut, whatever the model wrote; nil for no limit.
    public var codeBlockLines: Int?
    /// The most lines one of the assistant's reads gives back, as a real tool's would.
    public var readLines: Int = 200
}

public enum CodebasePhaseKind: String, Codable, Sendable, Hashable {
    case fix, build, scale, speedUp = "speed-up", explain

    /// An explain phase has no tests, only questions to answer.
    public var hasTests: Bool { self != .explain }

    /// A scale or speed-up phase: its large tests run during the round, as the big data file does in a real one.
    public var runsLargeTests: Bool { self == .scale || self == .speedUp }
}

extension TestCase {
    /// A Codebase large test: one with its own time limit. The room shows it by its number, its verdict and its time.
    public var isLarge: Bool { timeMs != nil }
}

/// One phase, as the top row names it and the task panel shows its brief once it opens.
public struct CodebasePhase: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var kind: CodebasePhaseKind
    public var brief: String
    /// Pacing only, keyed by the format word.
    public var minutes: [String: Double]?
    /// The Java worker stack for this phase's tests, in MB; nil is the harness's own.
    public var stackMb: Int?
    /// An app task's: the ids of this phase's visible tests, which a run of the visible test files reports. Nil for a project.
    public var tests: [String]?

    public init(
        id: String, title: String, kind: CodebasePhaseKind, brief: String, minutes: [String: Double]? = nil, stackMb: Int? = nil,
        tests: [String]? = nil
    ) {
        self.id = id; self.title = title; self.kind = kind; self.brief = brief; self.minutes = minutes; self.stackMb = stackMb
        self.tests = tests
    }
}

/// The backend app an app task is a task on. One app serves many tasks.
public struct CodebaseApp: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var summary: String
    public init(id: String, title: String, summary: String) { self.id = id; self.title = title; self.summary = summary }
}

/// A framework an app task comes in, as the start sheet lists it in place of a language.
public struct CodebaseFramework: Codable, Sendable, Hashable, Identifiable {
    /// The framework's word: spring-boot, django or express.
    public var id: String
    /// Its name on the start sheet.
    public var title: String
    /// What the editor, the runner and the assistant treat its code as. Its project is `CodebaseQuestion.start[language]`.
    public var language: CodeLanguage
    /// The visible test files: in the project, which the candidate reads and never changes.
    public var readOnly: [String]
    public init(id: String, title: String, language: CodeLanguage, readOnly: [String]) {
        self.id = id; self.title = title; self.language = language; self.readOnly = readOnly
    }
}

/// An app task's hidden tests: each test's id and phase, and each framework's test files, which a run at Finish or Submit adds
/// to the project.
public struct CodebaseHiddenFiles: Codable, Sendable, Hashable {
    public struct Test: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var phase: String
        public init(id: String, phase: String) { self.id = id; self.phase = phase }
    }
    public var tests: [Test]
    /// Framework word -> relative path -> text.
    public var files: [String: [String: String]]
    public init(tests: [Test], files: [String: [String: String]]) { self.tests = tests; self.files = files }
}

/// A question of an explain phase. Its key is held back (`CodebaseHeldBack.explain`).
public struct CodebaseExplainQuestion: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var phase: String
    public var question: String
    public init(id: String, phase: String, question: String) { self.id = id; self.phase = phase; self.question = question }
}

/// A Codebase question as the room and the assistant may read it: the page, never what it holds back.
///
/// `dossier` is what the runner and the session records use: the brief as the statement, the thin class with every method,
/// and every test with its phase as `stage`. A large test's calls may still be packed (`packedTests`); `inflated()` unpacks
/// them, once, before a run that needs them.
public struct CodebaseQuestion: Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var summary: String
    public var difficulty: Difficulty
    public var track: String
    public var topic: String
    /// The brief, shown before the room opens and at the top of its task panel.
    public var statement: String
    public var formats: [CodebaseFormat]
    /// Every phase, in the order they open.
    public var phases: [CodebasePhase]
    /// The project the candidate gets, per language.
    public var start: [CodeLanguage: BuildProject]
    public var explain: [CodebaseExplainQuestion]
    /// Method name -> the phase it arrives in.
    public var methodPhases: [String: String]
    public var dossier: ProblemDossier
    /// The hidden tests weren't given (not downloaded yet): a Run has only the examples, and nothing can count as finished.
    public var testsMissing: Bool
    /// Test id -> its calls and inputs as stored: base64 of raw DEFLATE of their JSON. Empty once inflated.
    public var packedTests: [String: String]
    /// What the texts' markers stand for in each language (`rendered(in:)`); nil for a question that has none.
    public var names: CodebaseNames?
    /// An app task's app; nil for a project.
    public var app: CodebaseApp?
    /// An app task's frameworks, in the order the start sheet lists them in place of languages; empty for a project.
    public var frameworks: [CodebaseFramework]
    /// An app task's hidden test files, once given (the served hidden-tests file); nil until then, and for a project.
    public var hiddenFiles: CodebaseHiddenFiles?

    public init(
        id: String, title: String, summary: String, difficulty: Difficulty, track: String, topic: String, statement: String,
        formats: [CodebaseFormat], phases: [CodebasePhase], start: [CodeLanguage: BuildProject], explain: [CodebaseExplainQuestion],
        methodPhases: [String: String], dossier: ProblemDossier, testsMissing: Bool, packedTests: [String: String] = [:],
        names: CodebaseNames? = nil, app: CodebaseApp? = nil, frameworks: [CodebaseFramework] = [], hiddenFiles: CodebaseHiddenFiles? = nil
    ) {
        self.id = id; self.title = title; self.summary = summary; self.difficulty = difficulty; self.track = track; self.topic = topic
        self.statement = statement; self.formats = formats; self.phases = phases; self.start = start; self.explain = explain
        self.methodPhases = methodPhases; self.dossier = dossier; self.testsMissing = testsMissing; self.packedTests = packedTests
        self.names = names; self.app = app; self.frameworks = frameworks; self.hiddenFiles = hiddenFiles
    }

    /// The languages the project comes in, in the app's usual order.
    public var languages: [CodeLanguage] { CodeLanguage.programming.filter { start[$0] != nil } }

    /// A task on a backend app, run in a framework, rather than a small project.
    public var isApp: Bool { app != nil }

    /// A framework's project: the app with the task's bugs and the visible test files.
    public func start(for framework: String) -> BuildProject? {
        frameworks.first { $0.id == framework }.flatMap { start[$0.language] }
    }

    /// The files of a language's project the candidate can read but not change: an app task's visible test files.
    public func readOnly(in language: CodeLanguage) -> Set<String> {
        Set(frameworks.first { $0.language == language }?.readOnly ?? [])
    }

    /// The phases `format` runs, in order.
    public func phases(for format: CodebaseFormat) -> [CodebasePhase] { phases.filter(format.runs) }

    public func phase(_ id: String) -> CodebasePhase? { phases.first { $0.id == id } }

    /// The explain questions of a phase, in order.
    public func explainQuestions(in phase: String) -> [CodebaseExplainQuestion] { explain.filter { $0.phase == phase } }

    /// The tests of these phases, examples first, each group in phase order.
    public func tests(ofPhases ids: Set<String>, examples: Bool = true, hidden: Bool = true) -> [TestCase] {
        let order = phases.map(\.id).filter(ids.contains)
        func pick(_ visible: Bool) -> [TestCase] {
            order.flatMap { phase in dossier.tests.filter { $0.stage == phase && $0.visible == visible } }
        }
        return (examples ? pick(true) : []) + (hidden ? pick(false) : [])
    }

    /// What a Run judges during the round: the examples of these phases, then the large tests of those that are scale or
    /// speed-up phases. A hidden edge test waits for Finish (or an assessment's Submit), so the room never counts one before.
    public func roundTests(ofPhases ids: Set<String>) -> [TestCase] {
        let large = Set(phases.filter { ids.contains($0.id) && $0.kind.runsLargeTests }.map(\.id))
        return tests(ofPhases: ids, hidden: false) + tests(ofPhases: large, examples: false).filter(\.isLarge)
    }

    /// The dossier a run of these phases' tests uses: the class with only the methods that have arrived by the latest of them
    /// (a harness refuses a method the project doesn't have yet), and these tests.
    public func dossier(forPhases ids: Set<String>, tests: [TestCase]) -> ProblemDossier {
        var narrowed = dossier
        narrowed.tests = tests
        let order = phases.map(\.id)
        guard case .design(var design) = dossier.signature, let last = order.lastIndex(where: ids.contains) else { return narrowed }
        let reached = Set(order[...last])
        design.methods = design.methods.filter { method in methodPhases[method.name].map(reached.contains) ?? true }
        narrowed.signature = .design(design)
        return narrowed
    }

    /// The same question with every packed large test unpacked into its calls and inputs.
    public func inflated() throws -> CodebaseQuestion {
        guard !packedTests.isEmpty else { return self }
        var copy = self
        for index in copy.dossier.tests.indices {
            let test = copy.dossier.tests[index]
            guard let blob = packedTests[test.id] else { continue }
            copy.dossier.tests[index].args = try Self.positional(Self.inflate(blob, test: test.id), signature: dossier.signature)
        }
        copy.packedTests = [:]
        return copy
    }

    public enum InflateError: Error, Sendable, Hashable, LocalizedError {
        case unreadable(test: String)
        public var errorDescription: String? {
            switch self { case .unreadable(let test): "The large test \(test) couldn't be unpacked." }
        }
    }

    /// Raw DEFLATE in base64 to the JSON it holds.
    public static func inflate(_ blob: String, test: String) throws -> JSONValue {
        guard let packed = Data(base64Encoded: blob), let json = try? (packed as NSData).decompressed(using: .zlib) as Data,
              let value = try? JSONValue.parse(json)
        else { throw InflateError.unreadable(test: test) }
        return value
    }

    /// Arguments stored by name (`{calls, inputs}` for a class) in the order the harness takes them.
    public static func positional(_ args: JSONValue, signature: Signature) -> [JSONValue] {
        switch signature {
        case .design: [args["calls"] ?? .array([]), args["inputs"] ?? .array([])]
        case .function(let f): f.params.map { args[$0.name] ?? .null }
        }
    }
}

/// What a Codebase room holds back (`t/<held_hash>`): loaded only by the code that needs it, never by the room's views before
/// Finish nor by the assistant.
public struct CodebaseHeldBack: Codable, Sendable, Hashable {
    public struct Bug: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        /// How users describe it, when they do.
        public var reported: String?
        public var what: String
        /// Every test it breaks, examples and hidden.
        public var tests: [String]
        /// The words the interviewer's voice keeps back until it is found.
        public var neverReveal: [String]
        public var phase: String
        public init(id: String, reported: String?, what: String, tests: [String], neverReveal: [String], phase: String) {
            self.id = id; self.reported = reported; self.what = what; self.tests = tests; self.neverReveal = neverReveal; self.phase = phase
        }
    }

    public struct ExplainKey: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var phase: String
        public var key: String
    }

    public struct Reference: Codable, Sendable, Hashable {
        /// Language word -> the entry file's text.
        public var code: [String: String]
        /// Language word -> relative path -> text.
        public var files: [String: [String: String]]
        public init(code: [String: String], files: [String: [String: String]]) { self.code = code; self.files = files }
    }

    /// A naive version in `wrong/`, without its code: what it does and the tests that catch it.
    public struct Wrong: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var idea: String
        /// Language word -> its tests; "" holds the list for every language.
        public var caughtBy: [String: [String]]

        public init(id: String, idea: String, caughtBy: [String: [String]]) { self.id = id; self.idea = idea; self.caughtBy = caughtBy }

        private enum Keys: String, CodingKey { case id, idea, caughtBy }
        public init(from decoder: any Decoder) throws {
            let c = try decoder.container(keyedBy: Keys.self)
            id = try c.decode(String.self, forKey: .id)
            idea = try c.decodeIfPresent(String.self, forKey: .idea) ?? ""
            if let all = try? c.decode([String].self, forKey: .caughtBy) {
                caughtBy = ["": all]
            } else {
                caughtBy = try c.decodeIfPresent([String: [String]].self, forKey: .caughtBy) ?? [:]
            }
        }
        public func encode(to encoder: any Encoder) throws {
            var c = encoder.container(keyedBy: Keys.self)
            try c.encode(id, forKey: .id)
            try c.encode(idea, forKey: .idea)
            if caughtBy.keys.count == 1, let all = caughtBy[""] { try c.encode(all, forKey: .caughtBy) } else { try c.encode(caughtBy, forKey: .caughtBy) }
        }

        /// The tests that catch it in `language`.
        public func tests(in language: CodeLanguage) -> [String] { caughtBy[""] ?? caughtBy[language.rawValue] ?? [] }
    }

    public var bugs: [Bug]
    public var explain: [ExplainKey]
    public var reference: Reference
    /// Format word -> its parts in order: orient, one per phase the format runs, traps.
    public var chapter: BuildChapter?
    /// For the interviewer (catalog/schema/codebase-dossier.schema.json); read through `interviewDossier`.
    public var dossier: JSONValue?
    /// The naive versions; nil in a file built before they were carried.
    public var wrong: [Wrong]?
    /// What the markers in these texts stand for (`rendered(in:names:)`), as the page has it.
    public var names: CodebaseNames?

    public init(
        bugs: [Bug], explain: [ExplainKey], reference: Reference, chapter: BuildChapter? = nil, dossier: JSONValue? = nil, wrong: [Wrong]? = nil,
        names: CodebaseNames? = nil
    ) {
        self.bugs = bugs; self.explain = explain; self.reference = reference; self.chapter = chapter; self.dossier = dossier; self.wrong = wrong
        self.names = names
    }

    public func key(for question: String) -> String? { explain.first { $0.id == question }?.key }
}
