import Foundation
import OpenGrindCore

/// A Codebase question's page (`q/<id>.json` with `domain: codebase`) read into what the room runs on, and its
/// held-back file (`t/<held_hash>`) read on its own. `formats/page.schema.json` says what each part is for.
///
/// The page never carries what the room holds back once it is published. A catalog folder built locally still has it under
/// `heldBack`; `question(page:hiddenTests:)` ignores it, so nothing that reads a question can reach it by accident, and only
/// `heldBack(inQuestionFile:)` reads it there.
public enum CodebasePage {
    public enum Failure: Error, Sendable, Hashable, LocalizedError {
        case notCodebase(id: String)
        case noProject(id: String)
        public var errorDescription: String? {
            switch self {
            case .notCodebase(let id): "\"\(id)\" isn't a Codebase question."
            case .noProject(let id): "\"\(id)\" has no starting project in a language this app runs."
            }
        }
    }

    private struct Page: Decodable {
        var id: String
        var title: String
        var summary: String?
        var difficulty: Difficulty
        var track: String?
        var topic: String?
        var domain: String
        var statement: String?
        var formats: [String]
        var signature: CatalogSignature
        var compare: CatalogQuestion.Compare?
        var codebase: Body
        var tests: Tests

        struct Body: Decodable {
            var phases: [CodebasePhase]
            var start: [String: Start]
            var explain: [CodebaseExplainQuestion]?
            var names: CodebaseNames?
        }

        struct Start: Decodable {
            var entry: String
            var files: [String: String]
        }

        struct Tests: Decodable {
            var examples: [Test]
            var hidden: [Test]?
        }
    }

    private struct Test: Decodable {
        var id: String
        var args: JSONValue
        var expected: JSONValue
        var explain: String?
        var covers: [String]?
        var note: String?
        var phase: String
        var timeMs: TestTimeLimit?
    }

    /// An app task's page: no thin class, the start per framework, and its tests named by id.
    private struct AppPage: Decodable {
        var id: String
        var title: String
        var summary: String?
        var difficulty: Difficulty
        var track: String?
        var topic: String?
        var domain: String
        var statement: String?
        var formats: [String]
        var app: CodebaseApp
        var stacks: [String]
        var codebase: Body
        var tests: Tests

        struct Body: Decodable {
            var phases: [CodebasePhase]
            var start: [String: Start]
        }

        struct Start: Decodable {
            var language: String
            var title: String
            var entry: String
            var files: [String: String]
            var readOnly: [String]
        }

        struct Tests: Decodable {
            var examples: [CodebaseHiddenFiles.Test]
            var hidden: CodebaseHiddenFiles?
        }
    }

    /// Whether a page is an app task's, without reading the rest of it.
    public static func isApp(_ page: Data) -> Bool {
        struct Probe: Decodable { var app: CodebaseApp? }
        return (try? JSONDecoder().decode(Probe.self, from: page))?.app != nil
    }

    /// The question from its page. `hiddenTests` is the served hidden-tests file; without it, hidden tests on the page itself
    /// (a locally built catalog) are used, and with neither the question reads with its examples only (`testsMissing`).
    public static func question(page: Data, hiddenTests: Data? = nil) throws -> CodebaseQuestion {
        if isApp(page) { return try appQuestion(page: page, hiddenTests: hiddenTests) }
        let decoded = try JSONValue.decode(Page.self, from: page)
        guard decoded.domain == "codebase" else { throw Failure.notCodebase(id: decoded.id) }
        let hidden: [Test]? = try hiddenTests.map { try JSONValue.decode([Test].self, from: $0) } ?? decoded.tests.hidden
        let signature = try CatalogQuestion.runnerSignature(decoded.signature)
        let phases = decoded.codebase.phases
        let stack = Dictionary(phases.map { ($0.id, $0.stackMb) }, uniquingKeysWith: { first, _ in first })

        var packed: [String: String] = [:]
        func runnerTest(_ test: Test, visible: Bool) throws -> TestCase {
            var args: [JSONValue] = []
            if case .object(let fields) = test.args, fields.count == 2, case .string(let blob)? = fields["deflate"], fields["bytes"] != nil {
                packed[test.id] = blob
            } else {
                args = CodebaseQuestion.positional(test.args, signature: signature)
            }
            let covers = Set(test.covers ?? [])
            let category: TestCase.Category = test.timeMs != nil || covers.contains("max-size") ? .large
                : covers.isSubset(of: ["typical", "random"]) ? .basic : .edge
            return TestCase(
                id: test.id, args: args, expected: try CatalogQuestion.unpacked(test.expected), category: visible ? .basic : category,
                visible: visible, note: visible ? test.explain : test.note, stage: test.phase, timeMs: test.timeMs,
                stackMb: stack[test.phase] ?? nil)
        }
        let tests = try decoded.tests.examples.map { try runnerTest($0, visible: true) } + (hidden ?? []).map { try runnerTest($0, visible: false) }

        var start: [CodeLanguage: BuildProject] = [:]
        for (word, project) in decoded.codebase.start {
            guard let language = CodeLanguage(rawValue: word), language != .sql else { continue }
            start[language] = BuildProject(language: language, files: project.files, entry: project.entry)
        }
        guard !start.isEmpty else { throw Failure.noProject(id: decoded.id) }

        let statement = decoded.statement ?? ""
        let examples = decoded.tests.examples.map { test in
            Example(input: CatalogQuestion.render(test.args), output: CatalogQuestion.render(test.expected), explanation: test.explain, stage: test.phase)
        }
        let dossier = ProblemDossier(
            id: decoded.id, schemaVersion: 2, title: decoded.title, difficulty: decoded.difficulty, topics: [],
            statement: statement, examples: examples, constraints: [], signature: signature,
            compare: CatalogQuestion.compareMode(decoded.compare), clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [],
            tests: tests, followUps: [], timePlan: .standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "",
            provenance: "catalog")
        let methodPhases = Dictionary((decoded.signature.methods ?? []).compactMap { m in m.phase.map { (m.name, $0) } }, uniquingKeysWith: { first, _ in first })
        return CodebaseQuestion(
            id: decoded.id, title: decoded.title, summary: decoded.summary ?? "", difficulty: decoded.difficulty,
            track: decoded.track ?? "", topic: decoded.topic ?? "", statement: statement,
            formats: decoded.formats.compactMap(CodebaseFormat.init(rawValue:)), phases: phases, start: start,
            explain: decoded.codebase.explain ?? [], methodPhases: methodPhases, dossier: dossier, testsMissing: hidden == nil,
            packedTests: packed, names: decoded.codebase.names)
    }

    /// An app task from its page. Its tests run as the framework's test files, so each test here is an id and a phase with no
    /// calls: the visible ones from the page, the hidden ones from the hidden-tests file, which also holds their files.
    private static func appQuestion(page: Data, hiddenTests: Data?) throws -> CodebaseQuestion {
        let decoded = try JSONValue.decode(AppPage.self, from: page)
        guard decoded.domain == "codebase" else { throw Failure.notCodebase(id: decoded.id) }
        let hidden: CodebaseHiddenFiles? = try hiddenTests.map { try JSONValue.decode(CodebaseHiddenFiles.self, from: $0) } ?? decoded.tests.hidden
        var start: [CodeLanguage: BuildProject] = [:]
        var frameworks: [CodebaseFramework] = []
        for stack in decoded.stacks {
            // One framework per language: the room keys projects by language.
            guard let project = decoded.codebase.start[stack], let language = CodeLanguage(rawValue: project.language), language != .sql,
                  start[language] == nil
            else { continue }
            start[language] = BuildProject(language: language, files: project.files, entry: project.entry, rules: .app)
            frameworks.append(CodebaseFramework(id: stack, title: project.title, language: language, readOnly: project.readOnly))
        }
        guard !start.isEmpty else { throw Failure.noProject(id: decoded.id) }
        func runnerTest(_ test: CodebaseHiddenFiles.Test, visible: Bool) -> TestCase {
            TestCase(id: test.id, args: [], expected: .null, category: .basic, visible: visible, stage: test.phase)
        }
        let tests = decoded.tests.examples.map { runnerTest($0, visible: true) } + (hidden?.tests ?? []).map { runnerTest($0, visible: false) }
        let statement = decoded.statement ?? ""
        let dossier = ProblemDossier(
            id: decoded.id, schemaVersion: 2, title: decoded.title, difficulty: decoded.difficulty, topics: [],
            statement: statement, examples: [], constraints: [], signature: .design(DesignSignature(className: "", constructor: [], methods: [])),
            compare: .exact, clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [],
            tests: tests, followUps: [], timePlan: .standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "",
            provenance: "catalog")
        return CodebaseQuestion(
            id: decoded.id, title: decoded.title, summary: decoded.summary ?? "", difficulty: decoded.difficulty,
            track: decoded.track ?? "", topic: decoded.topic ?? "", statement: statement,
            formats: decoded.formats.compactMap(CodebaseFormat.init(rawValue:)), phases: decoded.codebase.phases, start: start,
            explain: [], methodPhases: [:], dossier: dossier, testsMissing: hidden == nil, app: decoded.app, frameworks: frameworks,
            hiddenFiles: hidden)
    }

    /// The held-back file as the Publisher serves it.
    public static func heldBack(_ data: Data) throws -> CodebaseHeldBack {
        try JSONValue.decode(CodebaseHeldBack.self, from: data)
    }

    /// The held-back part of a locally built question file, which still has it; nil when it has none (a published page).
    public static func heldBack(inQuestionFile data: Data) throws -> CodebaseHeldBack? {
        struct File: Decodable { var heldBack: CodebaseHeldBack? }
        return try JSONValue.decode(File.self, from: data).heldBack
    }

    /// Whether a page is a Codebase question's, without reading the rest of it.
    public static func isCodebase(_ page: Data) -> Bool {
        struct Probe: Decodable { var domain: String? }
        return (try? JSONDecoder().decode(Probe.self, from: page))?.domain == "codebase"
    }
}

extension ProblemLibrary {
    /// A Codebase question from a catalog folder.
    public func codebaseQuestion(id: String) throws -> CodebaseQuestion {
        try CodebasePage.question(page: codebaseFile(id: id))
    }

    /// What a Codebase question holds back, from a locally built catalog folder. Only the code that needs it calls this.
    public func codebaseHeldBack(id: String) throws -> CodebaseHeldBack? {
        try CodebasePage.heldBack(inQuestionFile: codebaseFile(id: id))
    }

    private func codebaseFile(id: String) throws -> Data {
        guard DossierInvariants.isSlug(id) else { throw ProblemLibraryError.invalidID(id) }
        guard let file = catalogFile(id: id) else {
            throw isListed(id: id) ? ProblemLibraryError.notDownloaded(id: id) : ProblemLibraryError.notFound(id: id)
        }
        return try Data(contentsOf: file)
    }
}
