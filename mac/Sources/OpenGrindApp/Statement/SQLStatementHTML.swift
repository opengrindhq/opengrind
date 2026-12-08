import Foundation
import OpenGrindCore

/// A SQL question's parts of the statement page: its schema and examples as real tables, and SQL in the
/// editor's colours. The page runs no script, so the colours are worked out here and "Show as SQL" is a plain `details`.
enum SQLStatementHTML {
    // MARK: - Schema

    static func schema(_ tables: [SQLSchemaTable], definitions: String) -> String {
        var out = "<h3>Tables</h3>"
        for table in tables {
            out += "<div class=\"sql-table wide\"><div class=\"sql-name\">\(MarkdownHTML.escape(table.name))</div>" + columns(table) + "</div>"
        }
        let code = definitions.trimmingCharacters(in: .whitespacesAndNewlines)
        out += "<details class=\"definitions\"><summary>Show as SQL</summary><pre><code class=\"language-sql\">\(highlighted(code))</code></pre></details>"
        return out
    }

    /// Column and type always; constraints and notes only when some column has them.
    private static func columns(_ table: SQLSchemaTable) -> String {
        let constraints = table.columns.contains { $0.constraints != nil }
        let notes = table.columns.contains { $0.note != nil }
        var out = "<div class=\"table\"><table><thead><tr><th>Column</th><th>Type</th>"
        if constraints { out += "<th>Constraints</th>" }
        if notes { out += "<th>Notes</th>" }
        out += "</tr></thead><tbody>"
        for column in table.columns {
            out += "<tr><td>\(MarkdownHTML.escape(column.name))</td><td class=\"tok-t\">\(MarkdownHTML.escape(column.type))</td>"
            if constraints { out += "<td class=\"dim\">\(MarkdownHTML.escape(column.constraints ?? ""))</td>" }
            if notes { out += "<td class=\"text\">\(MarkdownHTML.escape(column.note ?? ""))</td>" }
            out += "</tr>"
        }
        return out + "</tbody></table></div>"
    }

    // MARK: - Examples

    static func example(tables: [SQLRows], result: SQLRows, explanation: String?, number: Int) -> String {
        var out = "<section class=\"example\"><h6 class=\"eyebrow\">Example \(number)</h6><div class=\"io-head\">Input</div><div class=\"sql-tables\">"
        for table in tables { out += rows(table, kind: "") }
        out += "</div><div class=\"io-head\">Output</div>" + rows(result, kind: " result")
        if let explanation = explanation?.trimmingCharacters(in: .whitespacesAndNewlines), !explanation.isEmpty {
            out += "<div class=\"explanation\">\(MarkdownHTML.render(explanation))</div>"
        }
        return out + "</section>"
    }

    /// Numbers on the right, NULL set apart from text that happens to say NULL; a table with no rows says so.
    static func rows(_ table: SQLRows, kind: String) -> String {
        var out = "<div class=\"sql-table\(kind)\">"
        if let name = table.name { out += "<div class=\"sql-name\">\(MarkdownHTML.escape(name))</div>" }
        let numeric = table.columns.indices.map { table.isNumeric(column: $0) }
        out += "<div class=\"table\"><table><thead><tr>"
        for (c, column) in table.columns.enumerated() {
            out += "<th\(numeric[c] ? " class=\"right\"" : "")>\(MarkdownHTML.escape(column))</th>"
        }
        out += "</tr></thead><tbody>"
        if table.rows.isEmpty {
            out += "<tr><td class=\"none\" colspan=\"\(table.columns.count)\">no rows</td></tr>"
        }
        for row in table.rows {
            out += "<tr>"
            for (c, value) in row.enumerated() {
                let classes = [c < numeric.count && numeric[c] ? "right" : nil, value == .null ? "null" : nil].compactMap { $0 }.joined(separator: " ")
                out += "<td\(classes.isEmpty ? "" : " class=\"\(classes)\"")>\(MarkdownHTML.escape(SQLRows.text(value)))</td>"
            }
            out += "</tr>"
        }
        return out + "</tbody></table></div></div>"
    }

    // MARK: - SQL in colour

    private static let keywords: Set<String> = [
        "SELECT", "FROM", "WHERE", "GROUP", "BY", "ORDER", "HAVING", "LIMIT", "OFFSET", "DISTINCT", "AS", "ON", "USING", "JOIN", "INNER", "LEFT", "RIGHT",
        "FULL", "OUTER", "CROSS", "UNION", "ALL", "EXCEPT", "INTERSECT", "WITH", "RECURSIVE", "CASE", "WHEN", "THEN", "ELSE", "END", "AND", "OR", "NOT",
        "IN", "IS", "NULL", "LIKE", "GLOB", "BETWEEN", "EXISTS", "ASC", "DESC", "NULLS", "FIRST", "LAST", "OVER", "PARTITION", "ROWS", "RANGE", "GROUPS",
        "UNBOUNDED", "PRECEDING", "FOLLOWING", "CURRENT", "ROW", "FILTER", "WINDOW", "CAST", "CREATE", "TABLE", "PRIMARY", "KEY", "FOREIGN", "REFERENCES",
        "UNIQUE", "CHECK", "DEFAULT", "CONSTRAINT", "AUTOINCREMENT", "INSERT", "INTO", "VALUES", "TRUE", "FALSE",
    ]
    private static let types: Set<String> = ["INTEGER", "INT", "TEXT", "REAL", "NUMERIC", "BLOB", "BOOLEAN", "DATE", "DATETIME", "VARCHAR", "FLOAT", "DOUBLE"]

    /// SQL as escaped HTML with its keywords, types, strings, numbers and comments marked. Words in double quotes are
    /// names, and stay plain.
    static func highlighted(_ code: String) -> String {
        var out = ""
        var rest = Substring(code)
        func span(_ kind: String, _ text: Substring) { out += "<span class=\"tok-\(kind)\">\(MarkdownHTML.escape(String(text)))</span>" }
        while let first = rest.first {
            if rest.hasPrefix("--") {
                let end = rest.firstIndex(of: "\n") ?? rest.endIndex
                span("c", rest[..<end])
                rest = rest[end...]
            } else if first == "'" || first == "\"" {
                var end = rest.index(after: rest.startIndex)
                while end < rest.endIndex {
                    if rest[end] == first {
                        let next = rest.index(after: end)
                        // A doubled quote stays inside the string.
                        guard next < rest.endIndex, rest[next] == first else { break }
                        end = rest.index(after: next)
                    } else {
                        end = rest.index(after: end)
                    }
                }
                let stop = end < rest.endIndex ? rest.index(after: end) : rest.endIndex
                if first == "'" { span("s", rest[..<stop]) } else { out += MarkdownHTML.escape(String(rest[..<stop])) }
                rest = rest[stop...]
            } else if first.isNumber {
                let end = rest.firstIndex { !($0.isNumber || $0 == ".") } ?? rest.endIndex
                span("n", rest[..<end])
                rest = rest[end...]
            } else if first.isLetter || first == "_" {
                let end = rest.firstIndex { !($0.isLetter || $0.isNumber || $0 == "_") } ?? rest.endIndex
                let word = rest[..<end]
                let upper = word.uppercased()
                if keywords.contains(upper) { span("k", word) } else if types.contains(upper) { span("t", word) } else { out += MarkdownHTML.escape(String(word)) }
                rest = rest[end...]
            } else {
                out += MarkdownHTML.escape(String(first))
                rest = rest.dropFirst()
            }
        }
        return out
    }
}
