import Foundation
import OpenGrindCore
import OpenGrindDossier

/// A SQL answer as the results panel draws it: the person's table or the expected one, marked where the two part.
struct ResultTable: Equatable {
    struct Cell: Equatable {
        var text: String
        var isNull: Bool
        var isNumber: Bool
        var differs: Bool
    }

    enum RowMark: Equatable {
        case same, differs
        /// Only in the person's table.
        case extra
        /// Only in the expected one.
        case missing
    }

    struct Row: Equatable {
        var cells: [Cell]
        var mark: RowMark
    }

    var columns: [String]
    var columnDiffers: [Bool]
    var rows: [Row]
}

/// Both tables of a SQL example, side by side.
struct TableComparison: Equatable {
    var expected: ResultTable
    /// Nil when the query returned no table (it failed).
    var actual: ResultTable?
}

/// Lines up the person's table with the expected one as the judge compares them (`SQLiteJudge.difference`): names case
/// aside, rows in order when the question fixes it and as a bag when not, 2 the same as 2.0, NULL only NULL. Rows that match
/// pair first; the rest pair in order, cell by cell; what is left over is extra or missing.
enum TableDiff {
    /// `{"columns": …, "rows": …}`, or nil for any other value.
    static func table(_ value: JSONValue) -> (columns: [String], rows: [[JSONValue]])? {
        guard case .object(let fields) = value, case .array(let names)? = fields["columns"], case .array(let rows)? = fields["rows"] else { return nil }
        let columns = names.map { $0.stringValue ?? CatalogQuestion.render($0) }
        return (columns, rows.map { if case .array(let cells) = $0 { cells } else { [$0] } })
    }

    static func compare(expected: JSONValue, actual: JSONValue?, ordered: Bool) -> TableComparison? {
        guard let wanted = table(expected) else { return nil }
        guard let actual, let got = table(actual) else {
            return TableComparison(expected: plain(wanted), actual: nil)
        }
        var wantedMarks = [ResultTable.RowMark](repeating: .missing, count: wanted.rows.count)
        var gotMarks = [ResultTable.RowMark](repeating: .extra, count: got.rows.count)
        var wantedCells = wanted.rows.map { [Bool](repeating: false, count: $0.count) }
        var gotCells = got.rows.map { [Bool](repeating: false, count: $0.count) }
        var pairs: [(Int, Int)] = []
        if ordered {
            pairs = (0..<min(wanted.rows.count, got.rows.count)).map { ($0, $0) }
        } else {
            var used = Set<Int>()
            var leftOver: [Int] = []
            for (index, row) in got.rows.enumerated() {
                if let match = wanted.rows.indices.first(where: { !used.contains($0) && keys(wanted.rows[$0]) == keys(row) }) {
                    used.insert(match)
                    wantedMarks[match] = .same
                    gotMarks[index] = .same
                } else {
                    leftOver.append(index)
                }
            }
            let unmatched = wanted.rows.indices.filter { !used.contains($0) }
            pairs = zip(unmatched, leftOver).map { ($0, $1) }
        }
        for (w, g) in pairs {
            let a = wanted.rows[w], b = got.rows[g]
            for column in 0..<max(a.count, b.count) {
                let differs = column >= a.count || column >= b.count || key(a[column]) != key(b[column])
                if column < a.count { wantedCells[w][column] = differs }
                if column < b.count { gotCells[g][column] = differs }
            }
            let mark: ResultTable.RowMark = keys(a) == keys(b) ? .same : .differs
            wantedMarks[w] = mark
            gotMarks[g] = mark
        }
        let names = (0..<max(wanted.columns.count, got.columns.count)).map { index in
            index >= wanted.columns.count || index >= got.columns.count || wanted.columns[index].lowercased() != got.columns[index].lowercased()
        }
        func build(_ source: (columns: [String], rows: [[JSONValue]]), marks: [ResultTable.RowMark], cells: [[Bool]]) -> ResultTable {
            ResultTable(columns: source.columns, columnDiffers: Array(names.prefix(source.columns.count)),
                        rows: source.rows.enumerated().map { index, row in
                            ResultTable.Row(cells: row.enumerated().map { column, value in cell(value, differs: cells[index][column]) }, mark: marks[index])
                        })
        }
        return TableComparison(expected: build(wanted, marks: wantedMarks, cells: wantedCells), actual: build(got, marks: gotMarks, cells: gotCells))
    }

    private static func plain(_ source: (columns: [String], rows: [[JSONValue]])) -> ResultTable {
        ResultTable(columns: source.columns, columnDiffers: source.columns.map { _ in false },
                    rows: source.rows.map { ResultTable.Row(cells: $0.map { cell($0, differs: false) }, mark: .same) })
    }

    static func cell(_ value: JSONValue, differs: Bool) -> ResultTable.Cell {
        switch value {
        case .null: ResultTable.Cell(text: "NULL", isNull: true, isNumber: false, differs: differs)
        case .int, .double: ResultTable.Cell(text: CatalogQuestion.render(value), isNull: false, isNumber: true, differs: differs)
        case .string(let text): ResultTable.Cell(text: text, isNull: false, isNumber: false, differs: differs)
        default: ResultTable.Cell(text: CatalogQuestion.render(value), isNull: false, isNumber: false, differs: differs)
        }
    }

    private static func keys(_ row: [JSONValue]) -> [String] { row.map(key) }

    /// A text form in which values the judge counts as equal look equal.
    private static func key(_ value: JSONValue) -> String {
        switch value {
        case .null: return "n"
        case .int(let i): return "d" + String(i)
        case .double(let d): return "d" + (d == d.rounded() && abs(d) < 9_007_199_254_740_992 ? String(Int64(d)) : String(format: "%.12g", d))
        case .string(let s): return "s" + s
        case .bool(let b): return b ? "d1" : "d0"
        case .array, .object: return "s" + value.compactText
        }
    }
}

/// "Line 3" in an error, as a link that moves the caret there: the runner's own words (`CompileDiagnostics`), "Line 3: …",
/// "(line 3)" and "models/spot.cpp line 3".
struct ErrorLineLink: Equatable {
    /// Where the words are, in UTF-16 units.
    var start: Int
    var length: Int
    /// Nil for the entry file, or the code's one document.
    var path: String?
    var line: Int
}

enum ErrorLines {
    static let pattern = try! NSRegularExpression(
        pattern: #"(?:^|[\s(])((?:([\w./-]+\.(?:py|java|js|cpp|hpp|h)) )?[Ll]ine (\d+))"#, options: .anchorsMatchLines)

    static func links(in text: String) -> [ErrorLineLink] {
        pattern.matches(in: text, range: NSRange(text.startIndex..., in: text)).compactMap { match in
            guard let lineRange = Range(match.range(at: 3), in: text), let line = Int(text[lineRange]) else { return nil }
            let path = Range(match.range(at: 2), in: text).map { String(text[$0]) }
            let whole = match.range(at: 1)
            return ErrorLineLink(start: whole.location, length: whole.length, path: path, line: line)
        }
    }
}

/// One input of a case, as the results panel's box shows it: "nums" over "[5, -2, 8, 1]".
struct CaseField: Equatable {
    var name: String?
    var value: String
}

/// One of the question's examples on the results panel's Tests tab, before any run: its fields, or a SQL example's tables.
struct TestCaseInput: Equatable {
    var fields: [CaseField]
    var tables: [SQLRows] = []

    /// The examples a room's Tests tab lists: every visible test's input, named after the signature; a SQL question's example tables.
    static func examples(of dossier: ProblemDossier) -> [TestCaseInput] {
        if dossier.sql != nil {
            return dossier.examples.compactMap { example in example.inputTables.map { TestCaseInput(fields: [], tables: $0) } }
        }
        return dossier.tests.filter(\.visible).map { TestCaseInput(fields: RunSummary.inputFields(of: $0.args, signature: dossier.signature)) }
    }
}

/// The results panel's two tabs: the cases to run, and the last run.
enum ResultsTab: Equatable {
    case tests, result, debug
}

/// A case the panel can select: an example by position, one of the person's own tests, or the first failing hidden test.
enum CaseKey: Hashable {
    case example(Int)
    case custom(String)
    case hidden
}

enum ResultsTabs {
    /// The case to show after a run: the first that failed, examples first, then the person's own, then the hidden one; else the one
    /// the person had selected, while it is still there; else the first.
    static func selection(after summary: RunSummary, custom: [(id: String, failed: Bool)], kept: CaseKey?) -> CaseKey? {
        if let index = summary.visible.firstIndex(where: { !$0.passed }) { return .example(index) }
        if let failed = custom.first(where: \.failed) { return .custom(failed.id) }
        if summary.hiddenPassed < summary.hiddenTotal { return .hidden }
        if let kept, exists(kept, in: summary, custom: custom) { return kept }
        return summary.visible.isEmpty ? custom.first.map { .custom($0.id) } : .example(0)
    }

    static func exists(_ key: CaseKey, in summary: RunSummary, custom: [(id: String, failed: Bool)]) -> Bool {
        switch key {
        case .example(let index): summary.visible.indices.contains(index)
        case .custom(let id): custom.contains { $0.id == id }
        case .hidden: summary.hiddenPassed < summary.hiddenTotal
        }
    }

    /// The failing hidden tests' chip: "Hidden test", "Hidden test 1 of 3" where the first one's input shows, "3 hidden tests" in an
    /// interview, which shows none. A SQL question's are datasets.
    static func hiddenChipTitle(failing: Int, table: Bool, shows: Bool) -> String {
        let noun = table ? "dataset" : "test"
        guard shows else { return Format.count(failing, "hidden \(noun)") }
        return failing > 1 ? "Hidden \(noun) 1 of \(failing)" : "Hidden \(noun)"
    }

    /// What an interview says in place of a failing hidden test's input: a real interviewer counts them and shows none.
    static func hiddenKept(failing: Int, table: Bool, interviewer: String) -> String {
        let noun = table ? "dataset" : "test"
        let count = failing == 1 ? "1 hidden \(noun) fails." : "\(failing.formatted()) hidden \(noun)s fail."
        return "\(count) In an interview, hidden tests are counted but never shown, as in a real one. "
            + "Find the case yourself, or talk it through with \(interviewer)."
    }

    /// The all-passed card's line: the hidden tests passed too, when there were any, then what the room adds.
    static func passedNote(hidden: Int, after: String?) -> String {
        let lead = hidden > 0 ? "Every test passed, the hidden ones too." : "Every test passed."
        return after.map { "\(lead) \($0)" } ?? lead
    }

    /// The line beside a SQL answer's two tables: the judge's own sentence, when it has one, how rows are compared, and what a tint means.
    static func tableNote(_ comparison: TableComparison, ordered: Bool, judge: String? = nil) -> String {
        var words = judge.map { [$0.trimmingCharacters(in: .whitespacesAndNewlines)] } ?? []
        words.append(ordered ? "Rows must come in the order the question asks for." : "Rows can come in any order.")
        let extra = comparison.actual?.rows.filter { $0.mark == .extra }.count ?? 0
        let missing = comparison.expected.rows.filter { $0.mark == .missing }.count
        if extra == 1 { words.append("The tinted row is only in your output.") }
        if extra > 1 { words.append("The tinted rows are only in your output.") }
        if missing == 1 { words.append("The tinted expected row is missing from yours.") }
        if missing > 1 { words.append("The tinted expected rows are missing from yours.") }
        return words.joined(separator: " ")
    }
}

/// The results panel's height: what the person dragged it to, kept in the defaults, within what the room leaves.
enum ResultsPanelLayout {
    static let standard: Double = 260
    /// The panel's body never gets smaller than a couple of rows, while there is room for them.
    static let least: Double = 72
    /// What the code keeps above the panel: a few lines.
    static let editorLeast: Double = 180
    /// A project's file tabs and their hairline, when they sit over the code inside the area the panel shares.
    static let fileTabsRow: Double = 35

    /// What the area above the panel keeps: the code's few lines or, with the board stacked above the code, both panes' least
    /// heights and the divider between them, since the code is only the lower pane.
    static func kept(boardAbove: Bool) -> Double {
        boardAbove ? Double(PanelArrangement.paneMinHeight * 2 + PanelArrangement.dividerThickness) : editorLeast
    }

    /// The panel body's height. `available` is the height the code's area and the whole panel share; the panel's own `chrome`
    /// (its handle and header) and what the area above keeps come off it first. `height` is held to `least` while there is room
    /// for that, and to nothing when there isn't: the code never gives up its share, a small window included.
    static func clamp(_ height: Double, available: Double, chrome: Double = 0, kept: Double = editorLeast) -> Double {
        max(0, min(max(height, least), available - chrome - kept))
    }
}
