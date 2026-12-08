using System.Text;
using OpenGrind.Core;

namespace OpenGrind.App;

/// A SQL question's parts of the statement page: its schema and examples as real tables, and SQL in the editor's colours.
/// The page runs no script, so the colours are worked out here and "Show as SQL" is a plain `details`.
public static class SQLStatementHTML
{
    // Schema

    public static string Schema(List<SQLSchemaTable> tables, string definitions)
    {
        var out_ = new StringBuilder("<h3>Tables</h3>");
        foreach (var table in tables)
        {
            out_.Append($"<div class=\"sql-table wide\"><div class=\"sql-name\">{MarkdownHTML.Escape(table.Name)}</div>").Append(Columns(table)).Append("</div>");
        }
        var code = definitions.Trim();
        out_.Append($"<details class=\"definitions\"><summary>Show as SQL</summary><pre><code class=\"language-sql\">{Highlighted(code)}</code></pre></details>");
        return out_.ToString();
    }

    /// Column and type always; constraints and notes only when some column has them.
    private static string Columns(SQLSchemaTable table)
    {
        var constraints = table.Columns.Any(c => c.Constraints is not null);
        var notes = table.Columns.Any(c => c.Note is not null);
        var out_ = new StringBuilder("<div class=\"table\"><table><thead><tr><th>Column</th><th>Type</th>");
        if (constraints) out_.Append("<th>Constraints</th>");
        if (notes) out_.Append("<th>Notes</th>");
        out_.Append("</tr></thead><tbody>");
        foreach (var column in table.Columns)
        {
            out_.Append($"<tr><td>{MarkdownHTML.Escape(column.Name)}</td><td class=\"tok-t\">{MarkdownHTML.Escape(column.Type)}</td>");
            if (constraints) out_.Append($"<td class=\"dim\">{MarkdownHTML.Escape(column.Constraints ?? "")}</td>");
            if (notes) out_.Append($"<td class=\"text\">{MarkdownHTML.Escape(column.Note ?? "")}</td>");
            out_.Append("</tr>");
        }
        return out_.Append("</tbody></table></div>").ToString();
    }

    // Examples

    public static string Example(List<SQLRows> tables, SQLRows result, string? explanation, int number)
    {
        var out_ = new StringBuilder($"<section class=\"example\"><h6 class=\"eyebrow\">Example {number}</h6><div class=\"io-head\">Input</div><div class=\"sql-tables\">");
        foreach (var table in tables) out_.Append(Rows(table, ""));
        out_.Append("</div><div class=\"io-head\">Output</div>").Append(Rows(result, " result"));
        if (explanation?.Trim() is { Length: > 0 } text) out_.Append($"<div class=\"explanation\">{MarkdownHTML.Render(text)}</div>");
        return out_.Append("</section>").ToString();
    }

    /// Numbers on the right, NULL set apart from text that happens to say NULL; a table with no rows says so.
    public static string Rows(SQLRows table, string kind)
    {
        var out_ = new StringBuilder($"<div class=\"sql-table{kind}\">");
        if (table.Name is { } name) out_.Append($"<div class=\"sql-name\">{MarkdownHTML.Escape(name)}</div>");
        var numeric = Enumerable.Range(0, table.Columns.Count).Select(table.IsNumeric).ToList();
        out_.Append("<div class=\"table\"><table><thead><tr>");
        for (var c = 0; c < table.Columns.Count; c++)
        {
            out_.Append($"<th{(numeric[c] ? " class=\"right\"" : "")}>{MarkdownHTML.Escape(table.Columns[c])}</th>");
        }
        out_.Append("</tr></thead><tbody>");
        if (table.Rows.Count == 0) out_.Append($"<tr><td class=\"none\" colspan=\"{table.Columns.Count}\">no rows</td></tr>");
        foreach (var row in table.Rows)
        {
            out_.Append("<tr>");
            for (var c = 0; c < row.Count; c++)
            {
                var value = row[c];
                var classes = string.Join(" ", new[] { c < numeric.Count && numeric[c] ? "right" : null, value is JSONValue.Null ? "null" : null }.OfType<string>());
                out_.Append($"<td{(classes.Length == 0 ? "" : $" class=\"{classes}\"")}>{MarkdownHTML.Escape(SQLRows.Text(value))}</td>");
            }
            out_.Append("</tr>");
        }
        return out_.Append("</tbody></table></div></div>").ToString();
    }

    // SQL in colour

    private static readonly HashSet<string> keywords =
    [
        "SELECT", "FROM", "WHERE", "GROUP", "BY", "ORDER", "HAVING", "LIMIT", "OFFSET", "DISTINCT", "AS", "ON", "USING", "JOIN", "INNER", "LEFT", "RIGHT",
        "FULL", "OUTER", "CROSS", "UNION", "ALL", "EXCEPT", "INTERSECT", "WITH", "RECURSIVE", "CASE", "WHEN", "THEN", "ELSE", "END", "AND", "OR", "NOT",
        "IN", "IS", "NULL", "LIKE", "GLOB", "BETWEEN", "EXISTS", "ASC", "DESC", "NULLS", "FIRST", "LAST", "OVER", "PARTITION", "ROWS", "RANGE", "GROUPS",
        "UNBOUNDED", "PRECEDING", "FOLLOWING", "CURRENT", "ROW", "FILTER", "WINDOW", "CAST", "CREATE", "TABLE", "PRIMARY", "KEY", "FOREIGN", "REFERENCES",
        "UNIQUE", "CHECK", "DEFAULT", "CONSTRAINT", "AUTOINCREMENT", "INSERT", "INTO", "VALUES", "TRUE", "FALSE",
    ];
    private static readonly HashSet<string> types = ["INTEGER", "INT", "TEXT", "REAL", "NUMERIC", "BLOB", "BOOLEAN", "DATE", "DATETIME", "VARCHAR", "FLOAT", "DOUBLE"];

    /// SQL as escaped HTML with its keywords, types, strings, numbers and comments marked. Words in double quotes are names, and stay plain.
    public static string Highlighted(string code)
    {
        var out_ = new StringBuilder();
        void Span(string kind, string text) => out_.Append($"<span class=\"tok-{kind}\">{MarkdownHTML.Escape(text)}</span>");
        var at = 0;
        while (at < code.Length)
        {
            var first = code[at];
            var rest = code.AsSpan(at);
            if (rest.StartsWith("--"))
            {
                var end = code.IndexOf('\n', at);
                if (end < 0) end = code.Length;
                Span("c", code[at..end]);
                at = end;
            }
            else if (first is '\'' or '"')
            {
                var end = at + 1;
                while (end < code.Length)
                {
                    if (code[end] == first)
                    {
                        // A doubled quote stays inside the string.
                        if (end + 1 >= code.Length || code[end + 1] != first) break;
                        end += 2;
                    }
                    else
                    {
                        end++;
                    }
                }
                var stop = end < code.Length ? end + 1 : code.Length;
                if (first == '\'') Span("s", code[at..stop]); else out_.Append(MarkdownHTML.Escape(code[at..stop]));
                at = stop;
            }
            else if (char.IsDigit(first))
            {
                var end = at;
                while (end < code.Length && (char.IsDigit(code[end]) || code[end] == '.')) end++;
                Span("n", code[at..end]);
                at = end;
            }
            else if (char.IsLetter(first) || first == '_')
            {
                var end = at;
                while (end < code.Length && (char.IsLetterOrDigit(code[end]) || code[end] == '_')) end++;
                var word = code[at..end];
                var upper = word.ToUpperInvariant();
                if (keywords.Contains(upper)) Span("k", word);
                else if (types.Contains(upper)) Span("t", word);
                else out_.Append(MarkdownHTML.Escape(word));
                at = end;
            }
            else
            {
                out_.Append(MarkdownHTML.Escape(first.ToString()));
                at++;
            }
        }
        return out_.ToString();
    }
}
