import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("SQL judge: one query, tables compared")
struct SQLiteJudgeTests {
    static let schema = "CREATE TABLE t (id INTEGER PRIMARY KEY, v TEXT, n REAL);"
    static let rows = "INSERT INTO t VALUES (1, 'b', 2.5), (2, 'a', NULL), (3, 'c', 4);"

    static func table(_ columns: [String], _ rows: [[JSONValue]]) -> JSONValue { SQLiteJudge.json(columns: columns, rows: rows) }

    static func run(_ query: String, columns: [String] = ["v"], expected: [[JSONValue]], ordered: Bool = false,
                    timeout: Duration = .seconds(2)) -> RunResult {
        let task = SQLTask(schema: schema, columns: columns, ordered: ordered)
        let test = TestCase(id: "t1", args: [.string(rows)], expected: table(columns, expected), visible: true)
        return SQLiteJudge(perTestTimeout: timeout).run(code: query, task: task, tests: [test])
    }

    @Test func aRightQueryPasses() {
        let r = Self.run("SELECT v FROM t ORDER BY id;", expected: [[.string("b")], [.string("a")], [.string("c")]])
        #expect(r.status == .passed)
        #expect(r.language == .sql)
        #expect(r.cases.count == 1 && r.cases[0].passed)
    }

    @Test func rowsAreABagUnlessTheStatementFixesTheOrder() {
        let wanted: [[JSONValue]] = [[.string("a")], [.string("b")], [.string("c")]]
        #expect(Self.run("SELECT v FROM t ORDER BY id DESC", expected: wanted).status == .passed)
        let strict = Self.run("SELECT v FROM t ORDER BY id DESC", expected: wanted, ordered: true)
        #expect(strict.status == .failed)
        #expect(strict.cases[0].error?.contains("Row 1") == true)
    }

    @Test func columnNamesMustMatchCaseAside() {
        #expect(Self.run("SELECT v AS V FROM t", expected: [[.string("b")], [.string("a")], [.string("c")]]).status == .passed)
        let wrong = Self.run("SELECT v AS letter FROM t", expected: [[.string("b")], [.string("a")], [.string("c")]])
        #expect(wrong.status == .failed)
        #expect(wrong.cases[0].error?.contains("letter") == true)
    }

    @Test func numbersAreEqualByValueAndNullIsOnlyNull() {
        #expect(Self.run("SELECT 2.0 AS n", columns: ["n"], expected: [[.int(2)]]).status == .passed)
        #expect(Self.run("SELECT 0.1 + 0.2 AS n", columns: ["n"], expected: [[.double(0.3)]]).status == .passed)
        #expect(Self.run("SELECT 0 AS n", columns: ["n"], expected: [[.null]]).status == .failed)
        #expect(Self.run("SELECT NULL AS n", columns: ["n"], expected: [[.null]]).status == .passed)
        #expect(Self.run("SELECT '2' AS n", columns: ["n"], expected: [[.int(2)]]).status == .failed)
    }

    @Test func aWrongRowCountSaysSo() {
        let r = Self.run("SELECT v FROM t WHERE id < 3", expected: [[.string("b")], [.string("a")], [.string("c")]])
        #expect(r.status == .failed)
        #expect(r.cases[0].error == "Your query returned 2 rows; expected 3.")
    }

    @Test func aSyntaxErrorSaysWhere() {
        let r = Self.run("SELECT v\nFORM t", expected: [])
        #expect(r.status == .compileError)
        #expect(r.message?.contains("line 2") == true)
        #expect(!r.cases.isEmpty && r.cases.allSatisfy { $0.status == .notRun } && r.rejected == nil, "every test, none run")
    }

    @Test func onlyOneReadOnlyStatementRuns() {
        #expect(Self.run("SELECT v FROM t; SELECT v FROM t", expected: []).status == .compileError)
        #expect(Self.run("SELECT v FROM t;", expected: [[.string("b")], [.string("a")], [.string("c")]]).status == .passed)
        for sneaky in ["DELETE FROM t", "UPDATE t SET v = 'x'", "DROP TABLE t", "PRAGMA table_info(t)", "ATTACH ':memory:' AS x",
                       "INSERT INTO t VALUES (9, 'z', 1)", "CREATE TABLE u (a)"] {
            let r = Self.run(sneaky, expected: [])
            #expect(r.status == .compileError, "\(sneaky) should be refused")
        }
        #expect(Self.run("SELECT load_extension('x')", expected: []).status != .passed)
        #expect(Self.run("", expected: []).status == .compileError)
        #expect(Self.run("   -- nothing here", expected: []).status == .compileError)
    }

    @Test func aQueryThatNeverEndsIsStopped() {
        let forever = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r) SELECT count(*) AS c FROM r"
        let r = Self.run(forever, columns: ["c"], expected: [[.int(1)]], timeout: .milliseconds(300))
        #expect(r.status == .timeout)
    }

    /// One result per test: a timeout is that test's, the tests after it are not run, and the total
    /// is every test, not the ones reached.
    @Test func aTimeoutGivesEveryTestAResult() {
        let forever = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r) SELECT count(*) AS c FROM r"
        let task = SQLTask(schema: Self.schema, columns: ["c"], ordered: false)
        let tests = (1...4).map { TestCase(id: "t\($0)", args: [.string(Self.rows)], expected: Self.table(["c"], [[.int(1)]])) }
        let r = SQLiteJudge(perTestTimeout: .milliseconds(200)).run(code: forever, task: task, tests: tests)
        #expect(r.status == .timeout)
        #expect(r.cases.map(\.testID) == ["t1", "t2", "t3", "t4"])
        #expect(r.cases.map(\.status) == [.timeout, .notRun, .notRun, .notRun])
        #expect(RunBrief(r, in: twoSum).total == 4)
    }

    @Test func aRejectedOrEmptyQueryRunsNoTest() {
        let tests = (1...3).map { TestCase(id: "t\($0)", args: [.string(Self.rows)], expected: Self.table(["v"], [])) }
        let task = SQLTask(schema: Self.schema, columns: ["v"], ordered: false)
        for query in ["SELECT v\nFORM t", "", "UPDATE t SET v = 'x'"] {
            let r = SQLiteJudge().run(code: query, task: task, tests: tests)
            #expect(r.status == .compileError, "\(query)")
            #expect(r.cases.count == 3 && r.cases.allSatisfy { $0.status == .notRun }, "\(query)")
        }
        #expect(SQLiteJudge().run(code: "  ", task: task, tests: tests).rejected == .empty, "nothing to run, in any language's words")
    }

    @Test func aSQLQuestionAskedInAnotherLanguageRunsNoTest() async {
        var dossier = twoSum
        dossier.sql = SQLTask(schema: Self.schema, columns: ["v"], ordered: false)
        let runner = LocalCodeRunner(configuration: .forTests(), toolchains: [])
        let r = await runner.run(code: "x = 1", language: .python, dossier: dossier, tests: twoSumTests)
        #expect(r.status == .unavailable && r.cases.count == twoSumTests.count && r.cases.allSatisfy { $0.status == .notRun })
        let missing = await runner.run(code: "x = 1", language: .python, dossier: twoSum, tests: twoSumTests)
        #expect(missing.status == .unavailable && missing.cases.count == twoSumTests.count && missing.testedCases.isEmpty)
    }

    /// An interview's quiet check is cancelled when the candidate runs their own code.
    @Test func cancellingASQLRunStopsIt() async throws {
        let forever = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r) SELECT count(*) AS c FROM r"
        var dossier = twoSum
        dossier.sql = SQLTask(schema: Self.schema, columns: ["c"], ordered: false)
        let tests = (1...3).map { TestCase(id: "t\($0)", args: [.string(Self.rows)], expected: Self.table(["c"], [[.int(1)]]), visible: true) }
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(600), totalTimeout: .seconds(1200)), toolchains: [])
        let started = ContinuousClock.now
        let task = Task { await runner.run(code: forever, language: .sql, dossier: dossier, tests: tests) }
        try await Task.sleep(for: .milliseconds(200))  // waits: lets the query start before the cancel; a cancel before it starts ends the same way
        task.cancel()
        let result = await task.value
        #expect(ContinuousClock.now - started < .seconds(60), "stopped by the cancel, not by its 600 s limit")
        #expect(result.status == .internalError && result.message == "cancelled")
    }

    @Test func aHugeResultIsCut() {
        let many = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r WHERE i < 50000) SELECT i FROM r"
        let r = Self.run(many, columns: ["i"], expected: [])
        #expect(r.status == .runtimeError)
        #expect(r.cases[0].error?.contains("10000") == true)
    }

    @Test func aBrokenDatasetIsNotTheCandidatesMistake() {
        let task = SQLTask(schema: Self.schema, columns: ["v"], ordered: false)
        let test = TestCase(id: "bad", args: [.string("INSERT INTO nowhere VALUES (1)")], expected: Self.table(["v"], []))
        let r = SQLiteJudge().run(code: "SELECT v FROM t", task: task, tests: [test])
        #expect(r.status == .internalError)
    }

    @Test func theStarterNamesTheColumns() {
        let ordered = StarterCode.sql(SQLTask(schema: "", columns: ["a", "b"], ordered: true))
        #expect(ordered.contains("a, b") && ordered.contains("in the order the statement gives") && ordered.hasSuffix("SELECT "))
        #expect(StarterCode.sql(SQLTask(schema: "", columns: ["a"], ordered: false)).contains("in any row order"))
    }
}

/// The catalog's SQL questions, through the judge. The built questions (`jobs/build/build.py <dir> --only=sql`; the
/// directory in `OPENGRIND_SQL_DIST`, else `dist/`) hold the verifier's tables, so the Swift judge and the Python
/// verifier have to agree: each reference and each other approach passes every dataset, each wrong approach fails the
/// dataset that names it.
@Suite("SQL catalog questions", .enabled(if: SQLCatalog.available))
struct SQLCatalogTests {
    @Test(arguments: SQLCatalog.ids) func everyApproachBehavesAsTheVerifierSays(id: String) throws {
        let question = try SQLCatalog.load(id)
        let task = SQLTask(schema: question.sql.schema, columns: question.sql.columns, ordered: question.sql.ordered,
                           tolerance: question.sql.tolerance ?? 1e-9)
        let all = (question.tests.examples + question.tests.hidden).map {
            TestCase(id: $0.id, args: [.string($0.args)], expected: $0.expected, visible: question.tests.examples.contains($0))
        }
        let judge = SQLiteJudge()
        for approach in question.solutions.approaches {
            let r = judge.run(code: approach.sql, task: task, tests: all)
            #expect(r.status == .passed, "\(id) / \(approach.id): \(r.summary) \(r.message ?? "")")
        }
        for wrong in question.solutions.wrongApproaches {
            guard let counter = all.first(where: { $0.id == wrong.counterexample }) else {
                Issue.record("\(id) / \(wrong.id): no dataset \(wrong.counterexample)")
                continue
            }
            let r = judge.run(code: wrong.sql, task: task, tests: [counter])
            #expect(r.status == .failed, "\(id) / \(wrong.id) should get \(wrong.counterexample) wrong, but: \(r.summary)")
        }
    }
}

enum SQLCatalog {
    struct Question: Decodable {
        var sql: Task
        var tests: Tests
        var solutions: Solutions
        struct Task: Decodable { var schema: String; var columns: [String]; var ordered: Bool; var tolerance: Double? }
        struct Tests: Decodable { var examples: [Dataset]; var hidden: [Dataset] }
        struct Dataset: Decodable, Equatable { var id: String; var args: String; var expected: JSONValue }
        struct Solutions: Decodable { var approaches: [Approach]; var wrongApproaches: [Wrong] }
        struct Approach: Decodable { var id: String; var code: [String: String]; var sql: String { code["sql"] ?? "" } }
        struct Wrong: Decodable { var id: String; var counterexample: String; var code: String; var sql: String { code } }
    }

    static var directory: URL {
        if let path = ProcessInfo.processInfo.environment["OPENGRIND_SQL_DIST"] { return URL(fileURLWithPath: path) }
        return URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
            .deletingLastPathComponent().appending(path: "dist")
    }

    static var ids: [String] {
        let files = (try? FileManager.default.contentsOfDirectory(atPath: directory.appending(path: "q").path)) ?? []
        return files.filter { $0.hasPrefix("sql-") && $0.hasSuffix(".json") }.map { String($0.dropLast(5)) }.sorted()
    }

    static var available: Bool { TestInputs.need(!ids.isEmpty, "the SQL questions built into dist/", run: "jobs/build/build.py") }

    static func load(_ id: String) throws -> Question {
        try JSONDecoder().decode(Question.self, from: Data(contentsOf: directory.appending(path: "q/\(id).json")))
    }
}
