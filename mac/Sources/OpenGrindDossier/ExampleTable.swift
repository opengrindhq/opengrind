import OpenGrindCore

/// How an example shows a value that is a table (a list of lists): a row to a line with the columns
/// lined up, instead of one long line that wraps in the middle of a row. Short tables stay on one line.
enum ExampleTable {
    struct Table: Equatable {
        var rows: [String]
        /// Whether the rows sit inside `[` and `]` (a board of characters does not).
        var bracketed: Bool
    }

    /// A one-line form longer than this many characters is laid out as a table.
    static let wideLine = 40

    /// The rows of `value` as lines of text, or nil when it should stay on one line.
    /// A board of single characters reads as a board (`1 . 4`); any other table keeps its brackets
    /// and right-aligns each column.
    static func table(_ value: JSONValue) -> Table? {
        guard case .array(let rows) = value, rows.count >= 2,
              CatalogQuestion.render(value).count > wideLine else { return nil }
        var lists: [[JSONValue]] = []
        for row in rows {
            guard case .array(let cells) = row else { return nil }
            lists.append(cells)
        }
        let width = lists[0].count
        let rectangular = lists.allSatisfy { $0.count == width }
        if rectangular, width > 0, let board = boardLines(lists) { return Table(rows: board, bracketed: false) }

        let texts = lists.map { $0.map(CatalogQuestion.render) }
        // Lining columns up only makes sense when every row has the same length and holds plain values.
        let plain = rectangular && lists.allSatisfy { $0.allSatisfy(isPlain) }
        var widths = [Int](repeating: 0, count: width)
        if plain { for row in texts { for (i, cell) in row.enumerated() { widths[i] = max(widths[i], cell.count) } } }
        let rowsText = texts.enumerated().map { index, row -> String in
            let cells = row.enumerated().map { i, cell in
                plain ? String(repeating: " ", count: widths[i] - cell.count) + cell : cell
            }
            return "[" + cells.joined(separator: ", ") + "]" + (index == texts.count - 1 ? "" : ",")
        }
        return Table(rows: rowsText, bracketed: true)
    }

    /// `name = <value>` for one argument: one line, or the name followed by its rows.
    static func labelled(_ name: String, _ text: String, table: Table?) -> String {
        guard let table else { return "\(name) = \(text)" }
        let body = table.rows.map { "  " + $0 }.joined(separator: "\n")
        return table.bracketed ? "\(name) = [\n\(body)\n]" : "\(name) =\n\(body)"
    }

    /// A value alone (an expected output), with its brackets when it has them.
    static func unlabelled(_ table: Table) -> String {
        table.bracketed ? "[\n" + table.rows.map { "  " + $0 }.joined(separator: "\n") + "\n]" : table.rows.joined(separator: "\n")
    }

    private static func isPlain(_ value: JSONValue) -> Bool {
        switch value {
        case .array, .object: false
        default: true
        }
    }

    /// Rows of single characters with nothing awkward to escape: `5 3 . . 7`.
    private static func boardLines(_ lists: [[JSONValue]]) -> [String]? {
        var out: [String] = []
        for row in lists {
            var chars: [String] = []
            for cell in row {
                guard case .string(let s) = cell, s.count == 1, s != "\"", s != "\\", s != " " else { return nil }
                chars.append(s)
            }
            out.append(chars.joined(separator: " "))
        }
        return out
    }
}
