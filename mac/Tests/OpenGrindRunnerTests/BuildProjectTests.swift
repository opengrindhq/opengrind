import Darwin
import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

// MARK: - A small project in every language

/// A thin class that delegates to a class in another file, which uses a third file.
/// `total` belongs to the second stage, so a project without it is a candidate still on the first.
private enum Shelf {
    static let languages: [CodeLanguage] = [.python, .javascript, .java, .cpp]

    static let stages = [
        BuildStage(id: "basics", title: "Basics", goal: "Add and count."),
        BuildStage(id: "totals", title: "Totals", goal: "Add up the stock."),
        BuildStage(id: "extras", title: "Extras", goal: "A twist."),
    ]

    static let basicsTest = TestCase(
        id: "basics-count", args: [["Store", "add", "add", "count"], [[5], ["a", 7], ["b", 2], []]],
        expected: [nil, nil, nil, 2], visible: true, stage: "basics")
    static let totalsTest = TestCase(
        id: "totals-capped", args: [["Store", "add", "add", "total"], [[5], ["a", 7], ["b", 2], []]],
        expected: [nil, nil, nil, 7], stage: "totals")
    static let extrasTest = TestCase(id: "extras-empty", args: [["Store", "extra"], [[5], []]], expected: [nil, 0], stage: "extras")

    static func dossier() throws -> ProblemDossier {
        let int = try ValueType.parse("int"), void = try ValueType.parse("void"), string = try ValueType.parse("string")
        var dossier = makeDossier("shelf", .design(DesignSignature(
            className: "Store", constructor: [Param(name: "limit", type: int)],
            methods: [
                .init(name: "add", params: [Param(name: "name", type: string), Param(name: "qty", type: int)], returns: void),
                .init(name: "count", params: [], returns: int),
                .init(name: "total", params: [], returns: int),
                .init(name: "extra", params: [], returns: int),
            ])))
        dossier.tests = [basicsTest, totalsTest, extrasTest]
        dossier.examples = [Example(input: "a", output: "b", stage: "basics"), Example(input: "c", output: "d", stage: "totals")]
        dossier.build = BuildBlueprint(
            formats: [.implementation], scenario: BuildScenario(opener: "", brief: ""), requirements: [], stages: stages,
            twists: [BuildTwist(id: "extras", say: "", listenFor: [], stage: "extras")],
            design: BuildDesign(overview: ""),
            methodStages: ["add": "basics", "count": "basics", "total": "totals", "extra": "extras"])
        return dossier
    }

    static func project(_ language: CodeLanguage, withTotal: Bool = true, replacing changes: [String: String] = [:]) -> BuildProject {
        var files: [String: String]
        let entry: String
        switch language {
        case .python:
            entry = "solution.py"
            files = [
                entry: """
                from models.shelf import Shelf

                class Store:
                    def __init__(self, limit):
                        self.shelf = Shelf(limit)
                    def add(self, name, qty):
                        self.shelf.add(name, qty)
                    def count(self):
                        return self.shelf.count()
                \(withTotal ? "    def total(self):\n        return self.shelf.total()" : "")
                """,
                "models/shelf.py": """
                from . import rules
                from .rules import capped

                class Shelf:
                    def __init__(self, limit):
                        self.limit, self.items = limit, {}
                    def add(self, name, qty):
                        self.items[name] = capped(qty, self.limit)
                    def count(self):
                        return len(self.items)
                    def total(self):
                        return sum(self.items.values())
                """,
                "models/rules.py": """
                def capped(qty, limit):
                    return min(qty, limit)
                """,
            ]
        case .javascript:
            entry = "solution.js"
            files = [
                entry: """
                const { Shelf } = require('./models/shelf');

                class Store {
                    constructor(limit) { this.shelf = new Shelf(limit); }
                    add(name, qty) { this.shelf.add(name, qty); }
                    count() { return this.shelf.count(); }
                    \(withTotal ? "total() { return this.shelf.total(); }" : "")
                }
                """,
                "models/shelf.js": """
                const { capped } = require('./rules');

                class Shelf {
                    constructor(limit) { this.limit = limit; this.items = new Map(); }
                    add(name, qty) { this.items.set(name, capped(qty, this.limit)); }
                    count() { return this.items.size; }
                    total() { let sum = 0; for (const qty of this.items.values()) sum += qty; return sum; }
                }
                module.exports = { Shelf };
                """,
                "models/rules.js": """
                function capped(qty, limit) {
                    return Math.min(qty, limit);
                }
                module.exports = { capped };
                """,
            ]
        case .java:
            entry = "Store.java"
            files = [
                entry: """
                class Store {
                    private final Shelf shelf;
                    public Store(int limit) { shelf = new Shelf(limit); }
                    public void add(String name, int qty) { shelf.add(name, qty); }
                    public int count() { return shelf.count(); }
                    \(withTotal ? "public int total() { return shelf.total(); }" : "")
                }
                """,
                "Shelf.java": """
                class Shelf {
                    private final int limit;
                    private final Map<String, Integer> items = new HashMap<>();
                    Shelf(int limit) { this.limit = limit; }
                    void add(String name, int qty) { items.put(name, Rules.capped(qty, limit)); }
                    int count() { return items.size(); }
                    int total() { int sum = 0; for (int qty : items.values()) sum += qty; return sum; }
                }
                """,
                "Rules.java": """
                class Rules {
                    static int capped(int qty, int limit) {
                        return Math.min(qty, limit);
                    }
                }
                """,
            ]
        case .cpp:
            entry = "solution.cpp"
            files = [
                entry: """
                #include "models/shelf.hpp"

                class Store {
                    Shelf shelf;
                public:
                    Store(int limit) : shelf(limit) {}
                    void add(string name, int qty) { shelf.add(name, qty); }
                    int count() { return shelf.count(); }
                    \(withTotal ? "int total() { return shelf.total(); }" : "")
                };
                """,
                "models/shelf.hpp": """
                #pragma once

                class Shelf {
                    int limit;
                    map<string, int> items;
                public:
                    Shelf(int limit);
                    void add(const string& name, int qty);
                    int count() const;
                    int total() const;
                };
                """,
                "models/shelf.cpp": """
                #include "models/shelf.hpp"
                #include "rules.hpp"

                Shelf::Shelf(int limit) : limit(limit) {}
                void Shelf::add(const string& name, int qty) { items[name] = capped(qty, limit); }
                int Shelf::count() const { return (int)items.size(); }
                int Shelf::total() const { int sum = 0; for (auto& item : items) sum += item.second; return sum; }
                """,
                "models/rules.hpp": """
                #pragma once
                int capped(int qty, int limit);
                """,
                "models/rules.cpp": """
                #include "models/rules.hpp"

                int capped(int qty, int limit) {
                    return min(qty, limit);
                }
                """,
            ]
        case .sql:
            preconditionFailure("SQL is not a project")
        }
        files.merge(changes) { _, new in new }
        return BuildProject(language: language, files: files, entry: entry)
    }

    /// The narrowed dossier and project of a candidate who has reached only the first stage.
    static func firstStage(_ language: CodeLanguage) throws -> (ProblemDossier, BuildProject) {
        (try dossier().forBuildStage(through: "basics"), project(language, withTotal: false))
    }

    /// The file holding the deepest helper, and the line inside `capped`.
    static func rulesFile(_ language: CodeLanguage) -> String {
        switch language {
        case .python: "models/rules.py"
        case .javascript: "models/rules.js"
        case .java: "Rules.java"
        default: "models/rules.cpp"
        }
    }
}

// MARK: - Running a project

@Suite("A project of several files")
struct BuildProjectRunTests {
    @Test(arguments: Shelf.languages)
    func thinClassDelegatesAcrossFiles(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let result = await sharedRunner.run(project: Shelf.project(language), dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.cases.count == 2)
    }

    @Test(arguments: Shelf.languages)
    func aMethodNotYetReachedIsNotAsked(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let (dossier, project) = try Shelf.firstStage(language)
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.cases.map(\.testID) == ["basics-count"])
    }

    @Test(arguments: Shelf.languages)
    func oneStagesTestsCanRunAlone(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let only = dossier.tests.filter { $0.stage == "totals" }
        let result = await sharedRunner.run(project: Shelf.project(language), dossier: dossier, tests: only)
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.cases.map(\.testID) == ["totals-capped"])
    }

    @Test(arguments: Shelf.languages)
    func aBadProjectIsRefusedBeforeAnythingRuns(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        var project = Shelf.project(language)
        let reserved = switch language {
        case .python: "harness.py"
        case .javascript: "harness.js"
        case .java: "OpenGrindHarness.java"
        default: "main.cpp"
        }
        project.files[reserved] = ""
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .compileError)
        #expect(result.message?.contains("used by the runner") == true, "\(result.debugText)")
        #expect(result.cases.count == dossier.tests.count && result.cases.allSatisfy { $0.status == .notRun })
        #expect(result.rejected == .project, "a rule of the app's, not the language's")
    }

    @Test func aHeaderNamedLikeASystemOneDoesNotReplaceIt() async throws {
        try await requireInstalled(.cpp)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let project = Shelf.project(.cpp, replacing: ["models/cmath.h": "#error this header must not be picked up", "math.h": "#error nor this one"])
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func javaOwnListNodeReplacesTheHarnesssInAnyFile() async throws {
        try await requireInstalled(.java)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let project = Shelf.project(.java, replacing: ["ListNode.java": "class ListNode { int val; ListNode next; ListNode() {} ListNode(int val) { this.val = val; } }"])
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func javaPackageLineIsReportedBeforeCompiling() async throws {
        try await requireInstalled(.java)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let project = Shelf.project(.java, replacing: ["Rules.java": "// a comment\npackage garage;\nclass Rules { static int capped(int a, int b) { return a; } }"])
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .compileError)
        #expect(result.message == "Rules.java: Java files must not declare a package", "\(result.debugText)")
    }

    @Test func pythonDataclassWithPostponedAnnotationsLoads() async throws {
        try await requireInstalled(.python)
        let (dossier, _) = try Shelf.firstStage(.python)
        let code = """
        from __future__ import annotations
        from dataclasses import dataclass

        @dataclass
        class Item:
            name: str
            qty: int

        class Store:
            def __init__(self, limit):
                self.items = []
            def add(self, name, qty):
                self.items.append(Item(name, qty))
            def count(self):
                return len(self.items)
        """
        let project = BuildProject(language: .python, files: ["solution.py": code], entry: "solution.py")
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func pythonImportingTheEntryDoesNotRunItAgain() async throws {
        try await requireInstalled(.python)
        let (dossier, _) = try Shelf.firstStage(.python)
        let project = BuildProject(language: .python, files: [
            "solution.py": """
            import helper

            LOADS = []
            LOADS.append(1)

            class Store:
                def __init__(self, limit):
                    pass
                def add(self, name, qty):
                    pass
                def count(self):
                    return helper.times_loaded() + 1
            """,
            "helper.py": """
            def times_loaded():
                import solution
                return len(solution.LOADS)
            """,
        ], entry: "solution.py")
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func javaScriptEntryMayKeepItsModuleExportsHabit() async throws {
        try await requireInstalled(.javascript)
        var (dossier, project) = try Shelf.firstStage(.javascript)
        project.files["solution.js"]! += "\nmodule.exports = { Store };\n"
        dossier.tests = dossier.tests.filter { $0.stage == "basics" }
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func thePrecompiledRuntimeStillLoadsWithAProject() async throws {
        try await requireInstalled(.cpp)
        let cache = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-test-project-cache-\(UUID().uuidString)", isDirectory: true)
        defer { try? FileManager.default.removeItem(at: cache) }
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(5), totalTimeout: .seconds(30), cacheDirectory: cache))
        #expect(await runner.warmUp(.cpp))
        func cachedFiles() -> [String] {
            let found = FileManager.default.enumerator(atPath: cache.path)?.compactMap { $0 as? String } ?? []
            return found.filter { $0.hasSuffix(".pch") }
        }
        let before = cachedFiles()
        #expect(!before.isEmpty)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let result = await runner.run(project: Shelf.project(.cpp), dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(result.debugText)")
        // A compile the cache was blamed for deletes the entry, so a surviving file means -iquote didn't upset the PCH.
        #expect(cachedFiles() == before)
    }
}

// MARK: - Errors name the right file

@Suite("Errors in a project name the file")
struct BuildProjectErrorTests {
    @Test(arguments: Shelf.languages)
    func compileErrorInAnotherFile(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let file = Shelf.rulesFile(language)
        let broken: String
        let line: Int
        switch language {
        case .python: (broken, line) = ("def capped(qty, limit):\n    return min(qty,, limit)\n", 2)
        case .javascript: (broken, line) = ("function capped(qty, limit) {\n    return Math.min(qty,, limit);\n}\nmodule.exports = { capped };\n", 2)
        case .java: (broken, line) = ("class Rules {\n    static int capped(int qty, int limit) {\n        return missingThing;\n    }\n}\n", 3)
        default: (broken, line) = ("#include \"models/rules.hpp\"\n\nint capped(int qty, int limit) {\n    return missingThing;\n}\n", 4)
        }
        let result = await sharedRunner.run(project: Shelf.project(language, replacing: [file: broken]), dossier: dossier, tests: dossier.tests)
        #expect(result.status == .compileError, "\(result.debugText)")
        #expect(result.message?.hasPrefix("\(file) line \(line):") == true, "\(result.debugText)")
    }

    @Test func clangErrorInAHeaderNamesTheHeader() async throws {
        try await requireInstalled(.cpp)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let project = Shelf.project(.cpp, replacing: ["models/rules.hpp": "#pragma once\nint capped(int qty, int limit)\nint broken;\n"])
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .compileError, "\(result.debugText)")
        #expect(result.message?.hasPrefix("models/rules.hpp line 2:") == true, "\(result.debugText)")
    }

    @Test(arguments: Shelf.languages)
    func aFailureInAnotherFileNamesItAndItsLine(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let file = Shelf.rulesFile(language)
        let failing: String
        let line: Int
        switch language {
        case .python: (failing, line) = ("def capped(qty, limit):\n\n    raise ValueError('no')\n", 3)
        case .javascript: (failing, line) = ("function capped(qty, limit) {\n\n    throw new Error('no');\n}\nmodule.exports = { capped };\n", 3)
        case .java: (failing, line) = ("class Rules {\n    static int capped(int qty, int limit) {\n\n        throw new IllegalStateException(\"no\");\n    }\n}\n", 4)
        default: (failing, line) = ("#include \"models/rules.hpp\"\n\nint capped(int qty, int limit) {\n\n    return INT_MAX + qty;\n}\n", 5)
        }
        let result = await sharedRunner.run(project: Shelf.project(language, replacing: [file: failing]), dossier: dossier, tests: dossier.tests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        let error = result.cases.first?.error ?? ""
        #expect(error.contains("(\(file) line \(line))"), "\(result.debugText)")
    }

    @Test(arguments: Shelf.languages)
    func aFailureInTheEntryKeepsThePlainLine(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let (dossier, base) = try Shelf.firstStage(language)
        let throwing: String
        switch language {
        case .python: throwing = "class Store:\n    def __init__(self, limit):\n        pass\n    def add(self, name, qty):\n        raise ValueError('no')\n    def count(self):\n        return 0\n"
        case .javascript: throwing = "class Store {\n    constructor(limit) {}\n    add(name, qty) {\n\n        throw new Error('no');\n    }\n    count() { return 0; }\n}\n"
        case .java: throwing = "class Store {\n    public Store(int limit) {}\n    public void add(String name, int qty) {\n\n        throw new IllegalStateException(\"no\");\n    }\n    public int count() { return 0; }\n}\n"
        default: throwing = "class Store {\npublic:\n    Store(int limit) {}\n    void add(string name, int qty) {\n        int big = INT_MAX;\n        big += qty;\n    }\n    int count() { return 0; }\n};\n"
        }
        let expected = switch language {
        case .python: "(line 5)"
        case .cpp: "(line 6)"
        default: "(line 5)"
        }
        var project = base
        project.files[project.entry] = throwing
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.cases.first?.error?.contains(expected) == true, "\(result.debugText)")
    }

    @Test func runawayRecursionInAnotherFileIsReportedInTime() async throws {
        try await requireInstalled(.python)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let project = Shelf.project(.python, replacing: ["models/rules.py": "def capped(qty, limit):\n    return capped(qty + 1, limit)\n"])
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.cases.first?.error?.contains("RecursionError") == true, "\(result.debugText)")
        #expect(result.cases.first?.error?.contains("(models/rules.py line 2)") == true, "\(result.debugText)")
    }

    @Test func pythonFileThatFailsToImportIsNamedNotTheImportLine() async throws {
        try await requireInstalled(.python)
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        let project = Shelf.project(.python, replacing: ["models/rules.py": "\n\nraise ValueError('at import')\n"])
        let result = await sharedRunner.run(project: project, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.message?.contains("(models/rules.py line 3)") == true, "\(result.debugText)")
    }

    @Test func diagnosticsNameProjectFiles() {
        let files: Set<String> = ["solution.cpp", "models/spot.cpp", "models/spot.hpp", "shared.hpp"]
        let clang = """
        models/spot.cpp:3:9: error: use of undeclared identifier 'x'
        ./models/spot.hpp:7:1: error: unknown type name 'Foo'
        models/../shared.hpp:2:1: error: expected ';'
        """
        #expect(CompileDiagnostics.clang(clang, sourceFile: "solution.cpp", projectFiles: files) == """
            models/spot.cpp line 3: error: use of undeclared identifier 'x'
            models/spot.hpp line 7: error: unknown type name 'Foo'
            shared.hpp line 2: error: expected ';'
            """)
        let javac = "Spot.java:4: error: cannot find symbol\n        size++;\n        ^\n  symbol:   variable size\n1 error\n"
        #expect(CompileDiagnostics.javac(javac, sourceFile: "Lot.java", projectFiles: ["Lot.java", "Spot.java"]).hasPrefix("Spot.java line 4: error: cannot find symbol"))
        let (message, _) = CrashDiagnostics.explain(
            .signaled(SIGABRT), language: .cpp, captured: "", stderr: "",
            sanitizerLog: "./models/spot.cpp:12:9: runtime error: signed integer overflow", sourceFile: "solution.cpp", projectFiles: files)
        #expect(message == "Runtime error: signed integer overflow (models/spot.cpp line 12)")
    }
}

// MARK: - One file behaves as it always has

@Suite("A run of one file is unchanged", .serialized)
struct SingleFileUnchangedTests {
    /// spec.json as written before projects existed, and the run directory it left, per language.
    static let stored: [String: (spec: String, files: [String])] = [
        "python-fn": (#"{"outputLimit":8192,"sourceFile":"solution.py","signature":{"kind":"function","function":{"name":"two_sum","params":[{"type":"list<int>","name":"nums"},{"type":"int","name":"target"}],"returns":"list<int>"}},"entry":"two_sum","tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"methodNames":{}}"#,
                      ["harness.py", "results.jsonl", "solution.py", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "python-class": (#"{"signature":{"design":{"constructor":[{"name":"start","type":"int"}],"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}]},"kind":"design"},"entry":"Counter","methodNames":{"add_one":"add_one"},"outputLimit":8192,"tests":[[["Counter","add_one"],[[1],[2]]]],"sourceFile":"solution.py"}"#,
                         ["harness.py", "results.jsonl", "solution.py", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "javascript-fn": (#"{"sourceFile":"solution.js","entry":"twoSum","signature":{"kind":"function","function":{"params":[{"name":"nums","type":"list<int>"},{"name":"target","type":"int"}],"returns":"list<int>","name":"two_sum"}},"tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"outputLimit":8192,"methodNames":{}}"#,
                          ["harness.js", "results.jsonl", "solution.js", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "javascript-class": (#"{"sourceFile":"solution.js","entry":"Counter","signature":{"design":{"constructor":[{"name":"start","type":"int"}],"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}]},"kind":"design"},"tests":[[["Counter","add_one"],[[1],[2]]]],"outputLimit":8192,"methodNames":{"add_one":"addOne"}}"#,
                             ["harness.js", "results.jsonl", "solution.js", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "java-fn": (#"{"sourceFile":"Solution.java","entry":"twoSum","signature":{"kind":"function","function":{"params":[{"name":"nums","type":"list<int>"},{"name":"target","type":"int"}],"returns":"list<int>","name":"two_sum"}},"tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"outputLimit":8192,"methodNames":{}}"#,
                    ["ListNode.java", "OpenGrindHarness.java", "Solution.java", "TreeNode.java", "classes", "compile.log", "results.jsonl", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "java-class": (#"{"outputLimit":8192,"methodNames":{"add_one":"addOne"},"entry":"Counter","tests":[[["Counter","add_one"],[[1],[2]]]],"sourceFile":"Counter.java","signature":{"design":{"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}],"constructor":[{"name":"start","type":"int"}]},"kind":"design"}}"#,
                       ["Counter.java", "ListNode.java", "OpenGrindHarness.java", "TreeNode.java", "classes", "compile.log", "results.jsonl", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "cpp-fn": (#"{"outputLimit":8192,"methodNames":{},"entry":"twoSum","tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"sourceFile":"solution.cpp","signature":{"kind":"function","function":{"name":"two_sum","params":[{"name":"nums","type":"list<int>"},{"name":"target","type":"int"}],"returns":"list<int>"}}}"#,
                   ["case_out.txt", "compile.log", "main.cpp", "results.jsonl", "solution", "solution.cpp", "spec.json", "stderr-1.log", "stdout-1.log"]),
        "cpp-class": (#"{"outputLimit":8192,"methodNames":{"add_one":"addOne"},"entry":"Counter","tests":[[["Counter","add_one"],[[1],[2]]]],"sourceFile":"solution.cpp","signature":{"design":{"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}],"constructor":[{"name":"start","type":"int"}]},"kind":"design"}}"#,
                      ["compile.log", "main.cpp", "solution.cpp", "spec.json"]),
    ]

    private func canonical(_ text: String) throws -> String {
        let value = try JSONSerialization.jsonObject(with: Data(text.utf8))
        return String(decoding: try JSONSerialization.data(withJSONObject: value, options: [.sortedKeys]), as: UTF8.self)
    }

    @Test(arguments: Shelf.languages)
    func theSpecAndRunDirectoryMatchTheStoredCopy(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let counter = makeDossier("d", .design(DesignSignature(
            className: "Counter", constructor: [Param(name: "start", type: try ValueType.parse("int"))],
            methods: [.init(name: "add_one", params: [Param(name: "by", type: try ValueType.parse("int"))], returns: try ValueType.parse("int"))])))
        let counterTests = [TestCase(id: "d1", args: [["Counter", "add_one"], [[1], [2]]], expected: [nil, 3])]
        for (name, dossier, tests) in [("fn", twoSum, twoSumTests), ("class", counter, counterTests)] {
            let directory = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-test-single-\(UUID().uuidString)", isDirectory: true)
            try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
            defer { try? FileManager.default.removeItem(at: directory) }
            let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(5), totalTimeout: .seconds(30), workDirectory: directory, keepWorkDirectories: true))
            _ = await runner.run(code: TwoSumCode.correct(language), language: language, dossier: dossier, tests: tests)
            let runs = try FileManager.default.contentsOfDirectory(at: directory, includingPropertiesForKeys: nil)
            let run = try #require(runs.first)
            let spec = try String(contentsOf: run.appendingPathComponent("spec.json"), encoding: .utf8)
            let stored = try #require(Self.stored["\(language.rawValue)-\(name)"])
            #expect(try canonical(spec) == canonical(stored.spec))
            #expect(!spec.contains("\"files\""))
            #expect(try FileManager.default.contentsOfDirectory(atPath: run.path).sorted() == stored.files)
        }
    }

    @Test func oneFileCompilesWithTheSameCommand() throws {
        let toolchain = Toolchain(language: .cpp, version: "test", executable: "/usr/bin/clang++")
        let one = CppAdapter(toolchain: toolchain, project: BuildProject(language: .cpp, files: ["solution.cpp": ""], entry: "solution.cpp"), cachedRuntime: nil)
        let workspace = Workspace(path: "/nonexistent")
        #expect(one.compileCommand(in: workspace)?.arguments == CppAdapter.flags(sysroot: nil) + ["-include", "opengrind_runtime.hpp", "-o", "solution", "main.cpp", "opengrind_runtime.cpp"])
        let two = CppAdapter(toolchain: toolchain, project: BuildProject(language: .cpp, files: ["solution.cpp": "", "b.cpp": "", "a/c.cpp": "", "a/d.hpp": ""], entry: "solution.cpp"), cachedRuntime: nil)
        #expect(two.compileCommand(in: workspace)?.arguments == CppAdapter.flags(sysroot: nil) + ["-iquote", ".", "-include", "opengrind_runtime.hpp", "-o", "solution", "main.cpp", "a/c.cpp", "b.cpp", "opengrind_runtime.cpp"])
    }

    @Test func oneFileIsNotHeldToTheProjectRules() async throws {
        try await requireInstalled(.python)
        // Over a project's per-file limit, and fine on this path.
        let padding = "# " + String(repeating: "x", count: BuildProject.maxFileBytes) + "\n"
        let result = await sharedRunner.run(code: padding + TwoSumCode.correct(.python), language: .python, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
    }
}

// MARK: - The path rules

@Suite("Project path rules")
struct BuildProjectRuleTests {
    private func problem(_ language: CodeLanguage, _ extra: [String: String], entry: String? = nil) -> String? {
        var project = Shelf.project(language)
        if let entry { project.entry = entry }
        project.files.merge(extra) { _, new in new }
        return project.problem()
    }

    @Test(arguments: Shelf.languages)
    func aGoodProjectHasNoProblem(_ language: CodeLanguage) {
        #expect(Shelf.project(language).problem() == nil)
    }

    @Test func badPaths() {
        let bad: [(String, String)] = [
            ("/etc/passwd.py", "can't start with /"),
            ("../up.py", ". or .."),
            ("a/../../up.py", ". or .."),
            ("./here.py", ". or .."),
            ("a//b.py", "a name is"),
            ("a/", "a name is"),
            ("a\\b.py", "a name is"),
            ("a\0b.py", "a name is"),
            ("a\nb.py", "a name is"),
            (".hidden.py", "a name is"),
            ("with space.py", "a name is"),
            ("é.py", "a name is"),
            (String(repeating: "a", count: 65) + ".py", "a name is"),
            ("a/b/c/d/e.py", "levels of folders"),
            ("notes.txt", "not a Python 3 file"),
            ("my-module.py", "importable"),
            ("two.dots.py", "importable"),
            ("9lives.py", "importable"),
            ("my-pkg/a.py", "importable"),
            ("harness.py", "used by the runner"),
            ("Harness.py", "used by the runner"),
            ("sub/solution.py", "only the entry file"),
            ("json.py", "standard library"),
            ("Json.py", "standard library"),
            ("collections/mine.py", "standard library"),
        ]
        for (path, expected) in bad {
            let found = problem(.python, [path: ""])
            #expect(found?.contains(expected) == true, "\(path.debugDescription) gave \(found ?? "nil")")
        }
    }

    @Test func reservedNames() {
        let cases: [(CodeLanguage, String)] = [
            (.javascript, "harness.js"), (.javascript, "stdout-1.js"), (.javascript, "stderr-x.js"), (.javascript, "ubsan.1.js"),
            (.javascript, "classes/a.js"), (.cpp, "main.cpp"), (.cpp, "opengrind_runtime.cpp"), (.cpp, "opengrind_runtime.hpp"),
            (.cpp, "opengrind_hardening.hpp"), (.cpp, "opengrind_kinds.hpp"), (.java, "OpenGrindHarness.java"), (.java, "opengrindharness.java"),
        ]
        for (language, path) in cases {
            let found = problem(language, [path: ""])
            #expect(found?.contains("used by the runner") == true, "\(path) gave \(found ?? "nil")")
        }
    }

    @Test func wholeProjectRules() {
        #expect(problem(.python, ["Other.py": "", "other.py": ""]) == "two files differ only in capital letters")
        #expect(problem(.cpp, ["a.h": "", "a.h/b.h": ""])?.contains("cannot also be a folder") == true)
        #expect(problem(.java, ["sub/Thing.java": ""])?.contains("directly in the folder") == true)
        #expect(problem(.python, ["big.py": String(repeating: "x", count: BuildProject.maxFileBytes + 1)])?.contains("larger than 256 KB") == true)
        #expect(problem(.python, ["nul.py": "a\0b"])?.contains("NUL") == true)
        #expect(problem(.python, [:], entry: "missing.py")?.contains("entry file") == true)

        var many: [String: String] = [:]
        for i in 0..<BuildProject.maxFiles { many["f\(i).py"] = "" }
        #expect(problem(.python, many) == "a project has at most 20 files")

        var large: [String: String] = [:]
        for i in 0..<5 { large["f\(i).py"] = String(repeating: "x", count: BuildProject.maxFileBytes) }
        #expect(problem(.python, large) == "a project is at most 1 MB")

        var units: [String: String] = [:]
        for i in 0..<BuildProject.maxCppFiles { units["u\(i).cpp"] = "" }
        #expect(problem(.cpp, units) == "a project has at most 8 .cpp files")
    }

    @Test func javaContentRules() {
        #expect(problem(.java, ["A.java": "package p;\nclass A {}"]) == "A.java: Java files must not declare a package")
        #expect(problem(.java, ["A.java": "/* package p; */\nclass A { String s = \"package q;\"; }"]) == nil)
        #expect(problem(.java, ["A.java": "class OpenGrindHarness {}"])?.contains("used by the runner") == true)
        #expect(problem(.java, ["ListNode.java": "class ListNode {}"]) == nil)
    }

    @Test func newFiles() {
        let project = Shelf.project(.python)
        #expect(BuildProject.problem(forNewFile: "extra.py", in: project) == nil)
        #expect(BuildProject.problem(forNewFile: "models/rules.py", in: project) == "models/rules.py already exists")
        #expect(BuildProject.problem(forNewFile: "../x.py", in: project)?.contains(". or ..") == true)
    }

    @Test func entryFileNames() throws {
        let design = Signature.design(DesignSignature(className: "ParkingLot", constructor: [], methods: []))
        #expect(BuildProject.entryFile(for: .python, signature: design) == "solution.py")
        #expect(BuildProject.entryFile(for: .javascript, signature: design) == "solution.js")
        #expect(BuildProject.entryFile(for: .cpp, signature: design) == "solution.cpp")
        #expect(BuildProject.entryFile(for: .java, signature: design) == "ParkingLot.java")
        #expect(BuildProject.entryFile(for: .java, signature: twoSum.signature) == "Solution.java")
    }

    @Test func theWorkspaceRefusesToLeaveItself() throws {
        let root = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-test-ws-\(UUID().uuidString)", isDirectory: true)
        defer { try? FileManager.default.removeItem(at: root) }
        let workspace = try Workspace.create(in: root)
        let outside = root.appendingPathComponent("outside", isDirectory: true)
        try FileManager.default.createDirectory(at: outside, withIntermediateDirectories: true)
        for name in ["../escaped.py", "/tmp/escaped.py", "a/../../escaped.py", "", "a//b.py", "./a.py"] {
            #expect(throws: Workspace.Failure.self, "\(name)") { try workspace.write(name, "x") }
        }
        try workspace.write("deep/er/file.py", "x")
        #expect(workspace.read("deep/er/file.py") == "x")
        // Writing the same project twice must work: the C++ cache fallback does.
        try workspace.write("deep/er/file.py", "y")
        #expect(workspace.read("deep/er/file.py") == "y")

        try FileManager.default.createSymbolicLink(atPath: workspace.file("link"), withDestinationPath: outside.path)
        #expect(throws: Workspace.Failure.self) { try workspace.write("link/escaped.py", "x") }
        #expect(!FileManager.default.fileExists(atPath: outside.appendingPathComponent("escaped.py").path))

        let project = BuildProject(language: .python, files: ["solution.py": ""], entry: "solution.py")
        #expect(throws: Workspace.Failure.self) { try workspace.write(projectFile: "harness.py", "x", of: project) }
    }
}

// MARK: - Stages

@Suite("Build stages")
struct BuildStageTests {
    private func methods(_ dossier: ProblemDossier) -> [String] {
        guard case .design(let design) = dossier.signature else { return [] }
        return design.methods.map(\.name)
    }

    @Test func narrowingKeepsTheStageAndEverythingBefore() throws {
        let dossier = try Shelf.dossier()
        let first = dossier.forBuildStage(through: "basics")
        #expect(methods(first) == ["add", "count"])
        #expect(first.tests.map(\.id) == ["basics-count"])
        #expect(first.examples.map(\.input) == ["a"])

        let second = dossier.forBuildStage(through: "totals")
        #expect(methods(second) == ["add", "count", "total"])
        #expect(second.tests.map(\.id) == ["basics-count", "totals-capped"])
        #expect(second.examples.map(\.input) == ["a", "c"])

        let last = dossier.forBuildStage(through: "extras")
        #expect(methods(last) == ["add", "count", "total", "extra"])
        #expect(last.tests.count == 3)
    }

    @Test func nilMeansEveryMainStageAndNoTwist() throws {
        let dossier = try Shelf.dossier()
        let main = dossier.forBuildStage(through: nil)
        #expect(methods(main) == ["add", "count", "total"])
        #expect(main.tests.map(\.id) == ["basics-count", "totals-capped"])
    }

    @Test func aDossierWithoutABlueprintIsLeftAlone() {
        #expect(twoSum.forBuildStage(through: "basics") == twoSum)
    }

    @Test func talliesFollowTheBlueprintsOrder() throws {
        let dossier = try Shelf.dossier().forBuildStage(through: "totals")
        func result(_ id: String, _ passed: Bool) -> CaseResult {
            CaseResult(testID: id, passed: passed, visible: false, args: [], expected: nil, actual: nil)
        }
        let run = RunResult(status: .failed, language: .python, cases: [result("totals-capped", false), result("basics-count", true), result("unknown", true)], wallTimeMs: 0)
        #expect(run.stageTallies(in: dossier) == [BuildStageTally(stage: "basics", passed: 1, total: 1), BuildStageTally(stage: "totals", passed: 0, total: 1)])
    }

    @Test func unknownFormatsAreDroppedWhenRead() throws {
        let json = #"{"formats":["classic","pair-programming","implementation"],"scenario":{"opener":"o","brief":"b"},"requirements":[],"stages":[],"twists":[],"design":{"overview":"","classes":[],"flows":[],"choices":[]},"methodStages":{}}"#
        let blueprint = try JSONDecoder().decode(BuildBlueprint.self, from: Data(json.utf8))
        #expect(blueprint.formats == [.classic, .implementation])
    }

    @Test func formatBitsMatchTheCatalog() {
        #expect(BuildFormat.formats(bits: 7) == [.classic, .machineCoding, .implementation])
        #expect(BuildFormat.formats(bits: 5) == [.classic, .implementation])
        #expect(BuildFormat.formats(bits: nil).isEmpty)
        #expect(!BuildFormat.classic.testsJudge)
        #expect(BuildFormat.implementation.testsJudge)
    }
}

// MARK: - The converted questions' reference solutions

/// One converted question, read from its folder in the catalog: the tests and the code are the real files.
private struct Pilot: Sendable, CustomTestStringConvertible {
    let id: String
    var testDescription: String { id }

    static let all = ["lld-parking-lot", "lld-lru-cache", "lld-splitwise", "lld-bank-system", "lld-rate-limiter"].map(Pilot.init(id:))

    private var folder: URL {
        URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
            .appendingPathComponent("catalog/questions/system-design/lld/\(id)", isDirectory: true)
    }

    private struct RawTest: Decodable {
        struct Args: Decodable { var calls: [JSONValue]; var inputs: [JSONValue] }
        var id: String
        var args: Args
        var expected: JSONValue
    }

    func tests(of stage: String, in file: String, visible: Bool) throws -> [TestCase] {
        let url = folder.appendingPathComponent("tests/\(stage)/\(file).json")
        return try JSONDecoder().decode([RawTest].self, from: Data(contentsOf: url)).map {
            TestCase(id: $0.id, args: [.array($0.args.calls), .array($0.args.inputs)], expected: $0.expected, visible: visible, stage: stage)
        }
    }

    /// The parts of build.yaml a run needs. The app reads the built page instead; a test can't depend on the build step.
    func dossier() throws -> ProblemDossier {
        let text = try String(contentsOf: folder.appendingPathComponent("build.yaml"), encoding: .utf8)
        var section = "", className = ""
        var constructor: [Param] = [], methods: [DesignSignature.Method] = []
        var methodStages: [String: String] = [:], stageIDs: [String] = [], twists: [BuildTwist] = []
        var name = "", params: [Param] = [], returns = "", inConstructor = false

        func field(_ line: String, _ key: String) -> String? {
            let trimmed = line.trimmingCharacters(in: .whitespaces)
            guard trimmed.hasPrefix("\(key):") else { return nil }
            return String(trimmed.dropFirst(key.count + 1)).trimmingCharacters(in: CharacterSet.whitespaces.union(CharacterSet(charactersIn: "\"'")))
        }
        func param(_ line: String) throws -> Param? {
            guard let match = line.firstMatch(of: /\{\s*name:\s*(\w+),\s*type:\s*"?([^},"]+?)"?\s*\}/) else { return nil }
            return Param(name: String(match.1), type: try ValueType.parse(String(match.2)))
        }

        for line in text.components(separatedBy: "\n") {
            if let first = line.first, first != " ", first != "#", let colon = line.firstIndex(of: ":") {
                section = String(line[..<colon])
                continue
            }
            switch section {
            case "signature":
                if line.hasPrefix("  name:") {
                    className = field(line, "name") ?? ""
                } else if line.hasPrefix("  constructor:") {
                    inConstructor = true
                } else if line.hasPrefix("  methods:") {
                    inConstructor = false
                } else if inConstructor, let parsed = try param(line) {
                    constructor.append(parsed)
                } else if line.hasPrefix("    - name:") {
                    name = field(String(line.dropFirst(6)), "name") ?? ""
                    params = []
                } else if let parsed = try param(line) {
                    params.append(parsed)
                } else if let value = field(line, "returns") {
                    returns = value
                } else if let stage = field(line, "stage") {
                    methods.append(.init(name: name, params: params, returns: try ValueType.parse(returns)))
                    methodStages[name] = stage
                }
            case "stages":
                if line.hasPrefix("  - id:") { stageIDs.append(field(String(line.dropFirst(4)), "id") ?? "") }
            case "twists":
                if line.hasPrefix("  - id:") {
                    twists.append(BuildTwist(id: field(String(line.dropFirst(4)), "id") ?? "", say: "", listenFor: []))
                } else if let stage = field(line, "stage"), !twists.isEmpty {
                    twists[twists.count - 1].stage = stage
                }
            default:
                break
            }
        }

        var dossier = makeDossier(id, .design(DesignSignature(className: className, constructor: constructor, methods: methods)))
        dossier.tests = try stageIDs.flatMap { stage in
            try tests(of: stage, in: "examples", visible: true) + tests(of: stage, in: "hidden", visible: false)
        }
        dossier.build = BuildBlueprint(
            formats: [], scenario: BuildScenario(opener: "", brief: ""), requirements: [],
            stages: stageIDs.map { BuildStage(id: $0, title: $0, goal: "") }, twists: twists,
            design: BuildDesign(overview: ""), methodStages: methodStages)
        return dossier
    }

    func project(_ language: CodeLanguage, signature: Signature) throws -> BuildProject {
        let root = folder.appendingPathComponent("solutions/\(language == .python ? "python" : "java")", isDirectory: true).standardizedFileURL
        var files: [String: String] = [:]
        for url in FileManager.default.enumerator(at: root, includingPropertiesForKeys: nil)?.compactMap({ $0 as? URL }) ?? [] {
            guard url.hasDirectoryPath == false else { continue }
            let path = String(url.standardizedFileURL.path.dropFirst(root.path.count + 1))
            files[path] = try String(contentsOf: url, encoding: .utf8)
        }
        return BuildProject(language: language, files: files, entry: BuildProject.entryFile(for: language, signature: signature))
    }
}

@Suite("Converted questions run per stage", .serialized)
struct PilotReferenceTests {
    private func check(_ pilot: Pilot, _ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = try pilot.dossier()
        let build = try #require(dossier.build)
        #expect(!build.stages.isEmpty)
        #expect(dossier.tests.count >= build.stages.count * 5)
        let project = try pilot.project(language, signature: dossier.signature)
        #expect(project.problem() == nil, "\(project.problem() ?? "")")

        for stage in build.stages {
            let narrowed = dossier.forBuildStage(through: stage.id)
            let own = narrowed.tests.filter { $0.stage == stage.id }
            #expect(!own.isEmpty)
            let alone = await sharedRunner.run(project: project, dossier: narrowed, tests: own)
            #expect(alone.status == .passed, "\(stage.id) alone: \(alone.debugText)")
            #expect(alone.cases.count == own.count)

            let cumulative = await sharedRunner.run(project: project, dossier: narrowed, tests: narrowed.tests)
            #expect(cumulative.status == .passed, "through \(stage.id): \(cumulative.debugText)")
            let tallies = cumulative.stageTallies(in: narrowed)
            #expect(tallies.map(\.stage) == Array(build.stageIDs(through: stage.id)))
            #expect(tallies.allSatisfy { $0.passed == $0.total && $0.total > 0 })
        }

        let main = dossier.forBuildStage(through: nil)
        #expect(main.tests.allSatisfy { test in build.mainStages.contains { $0.id == test.stage } })
        let full = await sharedRunner.run(project: project, dossier: main, tests: main.tests)
        #expect(full.status == .passed, "main stages: \(full.debugText)")
    }

    @Test(arguments: Pilot.all)
    fileprivate func pythonReference(_ pilot: Pilot) async throws {
        try await check(pilot, .python)
    }

    @Test(arguments: Pilot.all)
    fileprivate func javaReference(_ pilot: Pilot) async throws {
        try await check(pilot, .java)
    }
}
