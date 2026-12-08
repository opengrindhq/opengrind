using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// How an example shows a value that is a table (a list of lists): a row to a line with the columns lined up, instead of one long
/// line that wraps in the middle of a row. Short tables stay on one line.
internal static class ExampleTable
{
    internal sealed record Table(List<string> Rows, bool Bracketed)
    {
        public List<string> Rows { get; set; } = Rows;
        /// Whether the rows sit inside `[` and `]` (a board of characters does not).
        public bool Bracketed { get; set; } = Bracketed;
    }

    /// A one-line form longer than this many characters is laid out as a table.
    internal const int WideLine = 40;

    /// The rows of `value` as lines of text, or null when it should stay on one line. A board of single characters reads as a board
    /// (`1 . 4`); any other table keeps its brackets and right-aligns each column.
    internal static Table? TableOf(JSONValue value)
    {
        if (value is not JSONValue.Array { Value: var rows } || rows.Count < 2 || Characters.Count(CatalogQuestion.Render(value)) <= WideLine) return null;
        var lists = new List<List<JSONValue>>();
        foreach (var row in rows)
        {
            if (row is not JSONValue.Array { Value: var cells }) return null;
            lists.Add(cells);
        }
        var width = lists[0].Count;
        var rectangular = lists.All(l => l.Count == width);
        if (rectangular && width > 0 && BoardLines(lists) is { } board) return new Table(board, false);

        var texts = lists.Select(l => l.Select(CatalogQuestion.Render).ToList()).ToList();
        // Lining columns up only makes sense when every row has the same length and holds plain values.
        var plain = rectangular && lists.All(l => l.All(IsPlain));
        var widths = new int[width];
        if (plain)
        {
            foreach (var row in texts)
                for (var i = 0; i < row.Count; i++) widths[i] = Math.Max(widths[i], Characters.Count(row[i]));
        }
        var rowsText = texts.Select((row, index) =>
        {
            var cells = row.Select((cell, i) => plain ? new string(' ', widths[i] - Characters.Count(cell)) + cell : cell);
            return "[" + string.Join(", ", cells) + "]" + (index == texts.Count - 1 ? "" : ",");
        }).ToList();
        return new Table(rowsText, true);
    }

    /// `name = <value>` for one argument: one line, or the name followed by its rows.
    internal static string Labelled(string name, string text, Table? table)
    {
        if (table is null) return $"{name} = {text}";
        var body = string.Join("\n", table.Rows.Select(r => "  " + r));
        return table.Bracketed ? $"{name} = [\n{body}\n]" : $"{name} =\n{body}";
    }

    /// A value alone (an expected output), with its brackets when it has them.
    internal static string Unlabelled(Table table) =>
        table.Bracketed ? "[\n" + string.Join("\n", table.Rows.Select(r => "  " + r)) + "\n]" : string.Join("\n", table.Rows);

    private static bool IsPlain(JSONValue value) => value is not (JSONValue.Array or JSONValue.Object);

    /// Rows of single characters with nothing awkward to escape: `5 3 . . 7`.
    private static List<string>? BoardLines(List<List<JSONValue>> lists)
    {
        var output = new List<string>();
        foreach (var row in lists)
        {
            var chars = new List<string>();
            foreach (var cell in row)
            {
                if (cell is not JSONValue.String { Value: var s } || Characters.Count(s) != 1 || s == "\"" || s == "\\" || s == " ") return null;
                chars.Add(s);
            }
            output.Add(string.Join(" ", chars));
        }
        return output;
    }
}
