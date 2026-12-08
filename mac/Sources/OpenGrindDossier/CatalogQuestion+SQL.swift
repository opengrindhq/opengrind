import Foundation
import OpenGrindCore

/// A SQL question as the rooms run it. The conversion is the DSA one's counterpart: the same dossier, with a
/// `sql` task for the judge, a statement that shows the tables, and examples that show them as tables.
extension CatalogQuestion {
    func sqlDossier(_ task: SQLPart) throws -> ProblemDossier {
        guard isPlayable, let tests, let solutions, let statement else { throw CatalogConversionError.notPlayable(id: id) }

        func dataset(_ test: Test) throws -> JSONValue {
            guard case .string = test.args else { throw CatalogConversionError.missingArgument(test: test.id, parameter: "dataset") }
            return test.args
        }
        var runnerTests: [TestCase] = []
        for test in tests.examples {
            runnerTests.append(TestCase(id: test.id, args: [try dataset(test)], expected: test.expected, category: .basic, visible: true, note: test.explain))
        }
        for test in tests.hidden {
            runnerTests.append(TestCase(id: test.id, args: [try dataset(test)], expected: test.expected, category: .edge, visible: false, note: test.note))
        }
        let examples = tests.examples.map { test in
            Example(input: Self.tablesText(test.tables ?? []), output: Self.resultText(test.expected), explanation: test.explain,
                    inputTables: test.tables, outputTable: Self.resultRows(test.expected))
        }
        let ladder = solutions.approaches.map { approach in
            var step = SolutionStep(
                id: approach.id, name: approach.name, idea: approach.idea, timeComplexity: "", spaceComplexity: "", optimal: approach.optimal,
                keyInsight: approach.keyInsight ?? "", referencePython: approach.code["sql"], commonBugs: approach.commonBugs ?? [])
            step.referenceCode = Self.referenceCode(approach)
            return step
        }
        let wrong = (solutions.wrongApproaches ?? []).map { w in
            WrongApproach(id: w.id, idea: w.idea, whyWrong: w.whyWrong, counterexample: w.say, probe: w.probe)
        }
        var dossier = ProblemDossier(
            id: id, schemaVersion: 2, title: title, difficulty: difficulty, topics: topics.all.map(Self.topicWords),
            statement: Self.withTables(statement, schema: task.schema), examples: examples, constraints: [],
            signature: .function(FunctionSignature(name: "query", params: [], returns: .void)), compare: .exact,
            clarifications: interview?.clarifications ?? [], solutionLadder: ladder, wrongApproaches: wrong, hints: hints ?? [],
            tests: runnerTests, followUps: interview?.followUps ?? [], timePlan: interview?.timePlan ?? .standard45,
            rubric: interview?.rubric ?? [], neverReveal: neverReveal ?? [], vocabulary: interview?.vocabulary ?? [],
            interviewerNotes: interview?.interviewerNotes ?? "", provenance: Self.provenanceLine(provenance))
        dossier.sql = SQLTask(schema: task.schema, columns: task.columns, ordered: task.ordered, tolerance: task.tolerance ?? 1e-9, tables: task.tables)
        dossier.editorial = Self.editorialText(editorial)
        if let learn, !learn.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty {
            dossier.teaching = Self.teaching(from: learn)
        }
        return dossier
    }

    /// The statement with the tables' definitions, placed before "## Output" so the reader meets the tables, then the answer's shape.
    static func withTables(_ statement: String, schema: String) -> String {
        let block = SQLTask.tablesBlock(schema: schema)
        let text = statement.trimmingCharacters(in: .whitespacesAndNewlines)
        guard let output = text.range(of: "## Output") else { return text + "\n\n" + block }
        return String(text[..<output.lowerBound]).trimmingCharacters(in: .whitespacesAndNewlines) + "\n\n" + block + "\n\n" + String(text[output.lowerBound...])
    }

    /// Each table of an example: its name, then its rows lined up.
    static func tablesText(_ tables: [SQLTable]) -> String {
        tables.map { "\($0.name ?? "")\n" + tableText(columns: $0.columns, rows: $0.rows) }.joined(separator: "\n\n")
    }

    /// An expected result `{"columns": …, "rows": …}` lined up the same way.
    static func resultText(_ expected: JSONValue) -> String {
        resultRows(expected).map { tableText(columns: $0.columns, rows: $0.rows) } ?? ""
    }

    static func resultRows(_ expected: JSONValue) -> SQLRows? {
        guard case .object(let table) = expected, case .array(let names)? = table["columns"], case .array(let rows)? = table["rows"] else { return nil }
        return SQLRows(columns: names.compactMap { if case .string(let s) = $0 { s } else { nil } },
                       rows: rows.compactMap { if case .array(let r) = $0 { r } else { nil } })
    }

    /// Columns padded to their widest cell, numbers on the right, NULL spelled out; a table with no rows says so.
    static func tableText(columns: [String], rows: [[JSONValue]]) -> String {
        let text = rows.map { $0.map(SQLRows.text) }
        let widths = columns.indices.map { i in max(columns[i].count, text.map { i < $0.count ? $0[i].count : 0 }.max() ?? 0) }
        func line(_ cells: [String], right: [Bool]) -> String {
            cells.enumerated().map { i, c in
                let pad = String(repeating: " ", count: max(0, widths[i] - c.count))
                return right[i] ? pad + c : c + pad
            }.joined(separator: " | ").replacingOccurrences(of: "\\s+$", with: "", options: .regularExpression)
        }
        let numeric = columns.indices.map { SQLRows(columns: columns, rows: rows).isNumeric(column: $0) }
        var out = [line(columns, right: Array(repeating: false, count: columns.count)),
                   widths.map { String(repeating: "-", count: $0) }.joined(separator: "-+-")]
        out += text.map { line($0, right: numeric) }
        if rows.isEmpty { out.append("(no rows)") }
        return out.joined(separator: "\n")
    }
}
