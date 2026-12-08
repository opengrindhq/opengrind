import Foundation
import OpenGrindCore
import OpenGrindRunner
import Testing
@testable import OpenGrindDossier

/// A SQL question from the catalog, to a dossier, to a verdict. The built questions are the ones the
/// verifier checked (`jobs/build/build.py <dir> --only=sql`; the directory in `OPENGRIND_SQL_DIST`, else `dist/`).
@Suite("SQL questions in the app's library", .enabled(if: SQLDist.available))
struct SQLDossierTests {
    @Test(arguments: SQLDist.ids) func aQuestionBecomesADossierTheRunnerJudges(id: String) async throws {
        let library = ProblemLibrary(catalogDirectories: [SQLDist.directory])
        let question = try library.catalogQuestion(id: id)
        #expect(question.isPlayable)
        let dossier = try library.load(id: id)
        let task = try #require(dossier.sql)
        #expect(dossier.tests.count == (question.tests?.examples.count ?? 0) + (question.tests?.hidden.count ?? 0))
        #expect(dossier.tests.filter(\.visible).count == question.tests?.examples.count)
        #expect(!task.columns.isEmpty && task.schema.contains("CREATE TABLE"))

        // The statement shows the tables before it says what to return, and the examples show them as tables.
        let statement = dossier.statement
        let tables = try #require(statement.range(of: "## Tables"))
        let output = try #require(statement.range(of: "## Output"))
        #expect(tables.lowerBound < output.lowerBound)
        let example = try #require(dossier.examples.first)
        #expect(example.input.contains("-+-") && example.output.contains(task.columns[0]))

        // The reference solution passes every dataset, in the language SQL.
        let reference = try #require(question.solutions?.approaches.first { $0.optimal }?.code["sql"])
        let runner = LocalCodeRunner(configuration: .forTests())
        let result = await runner.run(code: reference, language: .sql, dossier: dossier, tests: dossier.tests)
        #expect(result.status == .passed, "\(id): \(result.summary) \(result.message ?? "")")
        // And a Python answer to a SQL question is refused, as is SQL for a DSA question.
        let python = await runner.run(code: "x = 1", language: .python, dossier: dossier, tests: dossier.tests)
        #expect(python.status == .unavailable)
        #expect(LocalCodeRunner.starterCode(for: dossier, language: .python) == "")
        #expect(LocalCodeRunner.starterCode(for: dossier, language: .sql).hasSuffix("SELECT "))
    }

    @Test func theListingJoinsDSAAndSQLAndNamesTheTopics() throws {
        let library = ProblemLibrary(catalogDirectories: [SQLDist.directory])
        let index = try #require(library.catalogIndex())
        let sql = index.questions.filter { $0.domain == "sql" }
        #expect(sql.count == SQLDist.ids.count)
        #expect(sql.allSatisfy { $0.id.hasPrefix("sql-") })
        #expect(library.list().problems.contains { $0.id == SQLDist.ids[0] })
        let topics = try JSONDecoder().decode(CatalogTopics.self, from: Data(contentsOf: SQLDist.directory.appending(path: "topics.json")))
        #expect(topics.name(of: "window-functions/ranking") == "Ranking and ties")
        #expect(topics.groupName(of: "joins/outer") == "Joins")
    }

    @Test func tablesLineUp() {
        let text = CatalogQuestion.tableText(columns: ["id", "name", "score"], rows: [[.int(1), .string("Ada"), .double(2.5)], [.int(10), .string("Bo"), .null]])
        #expect(text == "id | name | score\n---+------+------\n 1 | Ada  |   2.5\n10 | Bo   |  NULL")
        #expect(CatalogQuestion.tableText(columns: ["a"], rows: []).hasSuffix("(no rows)"))
    }
}

enum SQLDist {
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
}

/// The statement's tables come from the build (`schema_tables`, `example_tables`), so they have to reach the dossier whole.
@Suite("SQL tables reach the statement", .enabled(if: SQLDist.available))
struct SQLStatementDataTests {
    @Test(arguments: SQLDist.ids) func theSchemaAndExamplesArriveAsTables(id: String) throws {
        let library = ProblemLibrary(catalogDirectories: [SQLDist.directory])
        let dossier = try library.load(id: id)
        let task = try #require(dossier.sql)
        let tables = try #require(task.tables)
        #expect(!tables.isEmpty)
        for table in tables {
            #expect(!table.columns.isEmpty && task.schema.contains(table.name))
            for column in table.columns { #expect(task.schema.contains(column.name) && !column.type.isEmpty) }
        }
        // The block the page replaces is in the statement, or the page would show the definitions and no tables.
        #expect(dossier.statement.contains(SQLTask.tablesBlock(schema: task.schema)))
        let example = try #require(dossier.examples.first)
        let shown = try #require(example.inputTables)
        #expect(Set(shown.compactMap(\.name)) == Set(tables.map(\.name)))
        #expect(example.outputTable?.columns == task.columns)
        for row in shown.flatMap(\.rows) + (example.outputTable?.rows ?? []) { #expect(!row.isEmpty) }
    }

    @Test func valuesReadAsTheyShould() {
        #expect(SQLRows.text(.null) == "NULL" && SQLRows.text(.double(2)) == "2.0" && SQLRows.text(.double(2.5)) == "2.5" && SQLRows.text(.int(2)) == "2")
        let rows = SQLRows(columns: ["a", "b", "c"], rows: [[.int(1), .string("x"), .null], [.null, .string("y"), .null]])
        #expect(rows.isNumeric(column: 0) && !rows.isNumeric(column: 1) && rows.isNumeric(column: 2))
        #expect(!SQLRows(columns: ["a"], rows: []).isNumeric(column: 0))
    }
}
