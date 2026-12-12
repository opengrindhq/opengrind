using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// A SQL answer as the results panel draws it: the person's table or the expected one, marked where the two part.
public sealed partial record ResultTable(List<string> Columns, List<bool> ColumnDiffers, List<ResultTable.Row> Rows)
{
    public sealed record Cell(string Text, bool IsNull, bool IsNumber, bool Differs);

    public enum RowMark
    {
        Same, Differs,
        /// Only in the person's table.
        Extra,
        /// Only in the expected one.
        Missing,
    }

    public sealed record Row(List<Cell> Cells, RowMark Mark);
}

/// Both tables of a SQL example, side by side.
/// `Actual` is null when the query returned no table (it failed).
public sealed record TableComparison(ResultTable Expected, ResultTable? Actual);

/// Lines up the person's table with the expected one as the judge compares them (`SQLiteJudge.Difference`): names case aside, rows in order when
/// the question fixes it and as a bag when not, 2 the same as 2.0, NULL only NULL. Rows that match pair first; the rest pair in order, cell by cell;
/// what is left over is extra or missing.
public static class TableDiff
{
    /// `{"columns": …, "rows": …}`, or null for any other value.
    public static (List<string> Columns, List<List<JSONValue>> Rows)? Table(JSONValue value)
    {
        if (value is not JSONValue.Object { Value: var fields } || fields.GetValueOrDefault("columns") is not JSONValue.Array names
            || fields.GetValueOrDefault("rows") is not JSONValue.Array rows) return null;
        var columns = names.Value.Select(n => n.StringValue ?? CatalogQuestion.Render(n)).ToList();
        return (columns, rows.Value.Select(r => r is JSONValue.Array cells ? cells.Value : [r]).ToList());
    }

    public static TableComparison? Compare(JSONValue expected, JSONValue? actual, bool ordered)
    {
        if (Table(expected) is not { } wanted) return null;
        if (actual is null || Table(actual) is not { } got) return new TableComparison(Plain(wanted), null);
        var wantedMarks = Enumerable.Repeat(ResultTable.RowMark.Missing, wanted.Rows.Count).ToList();
        var gotMarks = Enumerable.Repeat(ResultTable.RowMark.Extra, got.Rows.Count).ToList();
        var wantedCells = wanted.Rows.Select(r => new bool[r.Count]).ToList();
        var gotCells = got.Rows.Select(r => new bool[r.Count]).ToList();
        List<(int, int)> pairs;
        if (ordered)
        {
            pairs = [.. Enumerable.Range(0, Math.Min(wanted.Rows.Count, got.Rows.Count)).Select(i => (i, i))];
        }
        else
        {
            var used = new HashSet<int>();
            var leftOver = new List<int>();
            for (var index = 0; index < got.Rows.Count; index++)
            {
                var row = Keys(got.Rows[index]);
                var match = Enumerable.Range(0, wanted.Rows.Count).Where(j => !used.Contains(j) && Keys(wanted.Rows[j]).SequenceEqual(row)).Select(j => (int?)j).FirstOrDefault();
                if (match is { } m)
                {
                    used.Add(m);
                    wantedMarks[m] = ResultTable.RowMark.Same;
                    gotMarks[index] = ResultTable.RowMark.Same;
                }
                else
                {
                    leftOver.Add(index);
                }
            }
            var unmatched = Enumerable.Range(0, wanted.Rows.Count).Where(j => !used.Contains(j)).ToList();
            pairs = [.. unmatched.Zip(leftOver, (w, g) => (w, g))];
        }
        foreach (var (w, g) in pairs)
        {
            var a = wanted.Rows[w];
            var b = got.Rows[g];
            for (var column = 0; column < Math.Max(a.Count, b.Count); column++)
            {
                var differs = column >= a.Count || column >= b.Count || Key(a[column]) != Key(b[column]);
                if (column < a.Count) wantedCells[w][column] = differs;
                if (column < b.Count) gotCells[g][column] = differs;
            }
            var mark = Keys(a).SequenceEqual(Keys(b)) ? ResultTable.RowMark.Same : ResultTable.RowMark.Differs;
            wantedMarks[w] = mark;
            gotMarks[g] = mark;
        }
        var names = Enumerable.Range(0, Math.Max(wanted.Columns.Count, got.Columns.Count)).Select(index =>
            index >= wanted.Columns.Count || index >= got.Columns.Count
            || !string.Equals(wanted.Columns[index].ToLowerInvariant(), got.Columns[index].ToLowerInvariant(), StringComparison.Ordinal)).ToList();
        ResultTable Build((List<string> Columns, List<List<JSONValue>> Rows) source, List<ResultTable.RowMark> marks, List<bool[]> cells) =>
            new(source.Columns, [.. names.Take(source.Columns.Count)],
                [.. source.Rows.Select((row, index) => new ResultTable.Row([.. row.Select((value, column) => Cell(value, cells[index][column]))], marks[index]))]);
        return new TableComparison(Build(wanted, wantedMarks, wantedCells), Build(got, gotMarks, gotCells));
    }

    private static ResultTable Plain((List<string> Columns, List<List<JSONValue>> Rows) source) =>
        new(source.Columns, [.. source.Columns.Select(_ => false)],
            [.. source.Rows.Select(row => new ResultTable.Row([.. row.Select(v => Cell(v, false))], ResultTable.RowMark.Same))]);

    public static ResultTable.Cell Cell(JSONValue value, bool differs) => value switch
    {
        JSONValue.Null => new ResultTable.Cell("NULL", true, false, differs),
        JSONValue.Int or JSONValue.Double => new ResultTable.Cell(CatalogQuestion.Render(value), false, true, differs),
        JSONValue.String s => new ResultTable.Cell(s.Value, false, false, differs),
        _ => new ResultTable.Cell(CatalogQuestion.Render(value), false, false, differs),
    };

    private static List<string> Keys(List<JSONValue> row) => [.. row.Select(Key)];

    /// A text form in which values the judge counts as equal look equal.
    private static string Key(JSONValue value) => value switch
    {
        JSONValue.Null => "n",
        JSONValue.Int i => "d" + i.Value.ToString(CultureInfo.InvariantCulture),
        JSONValue.Double { Value: var d } => "d" + (d == Math.Round(d) && Math.Abs(d) < 9_007_199_254_740_992
            ? ((long)d).ToString(CultureInfo.InvariantCulture) : d.ToString("G12", CultureInfo.InvariantCulture)),
        JSONValue.String s => "s" + s.Value,
        JSONValue.Bool b => b.Value ? "d1" : "d0",
        _ => "s" + value.CompactText,
    };
}

/// "Line 3" in an error, as a link that moves the caret there: the runner's own words (`CompileDiagnostics`), "Line 3: …", "(line 3)" and
/// "models/spot.cpp line 3". `Start` and `Length` are in UTF-16 units; `Path` is null for the entry file, or the code's one document.
public sealed record ErrorLineLink(int Start, int Length, string? Path, int Line);

public static partial class ErrorLines
{
    [GeneratedRegex(@"(?:^|[\s(])((?:([\w./-]+\.(?:py|java|js|cpp|hpp|h)) )?[Ll]ine (\d+))", RegexOptions.Multiline)]
    private static partial Regex Pattern();

    public static List<ErrorLineLink> Links(string text) =>
        [.. Pattern().Matches(text).Where(m => int.TryParse(m.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture, out _))
            .Select(m => new ErrorLineLink(m.Groups[1].Index, m.Groups[1].Length, m.Groups[2].Success ? m.Groups[2].Value : null,
                int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture)))];
}

/// One input of a case, as the results panel's box shows it: "nums" over "[5, -2, 8, 1]".
public sealed record CaseField(string? Name, string Value);

/// One of the question's examples on the results panel's Tests tab, before any run: its fields, or a SQL example's tables.
public sealed record TestCaseInput(List<CaseField> Fields)
{
    public List<SQLRows> Tables { get; init; } = [];

    /// The examples a room's Tests tab lists: every visible test's input, named after the signature; a SQL question's example tables.
    public static List<TestCaseInput> Examples(ProblemDossier dossier)
    {
        if (dossier.Sql is not null)
            return [.. dossier.Examples.Where(e => e.InputTables is not null).Select(e => new TestCaseInput([]) { Tables = e.InputTables! })];
        return [.. dossier.Tests.Where(t => t.Visible).Select(t => new TestCaseInput(RunSummary.InputFields(t.Args, dossier.Signature)))];
    }
}

/// The results panel's two tabs: the cases to run, and the last run.
public enum ResultsTab { Tests, Result, Debug }

/// A case the panel can select: an example by position, one of the person's own tests, or the first failing hidden test.
public abstract record CaseKey
{
    private CaseKey() { }
    public sealed record Example(int Index) : CaseKey;
    public sealed record Custom(string Id) : CaseKey;
    public sealed record Hidden : CaseKey;
}

public static class ResultsTabs
{
    /// The case to show after a run: the first that failed, examples first, then the person's own, then the hidden one; else the one
    /// the person had selected, while it is still there; else the first.
    public static CaseKey? Selection(RunSummary summary, List<(string Id, bool Failed)> custom, CaseKey? kept)
    {
        var index = summary.Visible.FindIndex(c => !c.Passed);
        if (index >= 0) return new CaseKey.Example(index);
        foreach (var test in custom) if (test.Failed) return new CaseKey.Custom(test.Id);
        if (summary.HiddenPassed < summary.HiddenTotal) return new CaseKey.Hidden();
        if (kept is not null && Exists(kept, summary, custom)) return kept;
        if (summary.Visible.Count > 0) return new CaseKey.Example(0);
        return custom.Count > 0 ? new CaseKey.Custom(custom[0].Id) : null;
    }

    public static bool Exists(CaseKey key, RunSummary summary, List<(string Id, bool Failed)> custom) => key switch
    {
        CaseKey.Example example => example.Index >= 0 && example.Index < summary.Visible.Count,
        CaseKey.Custom own => custom.Any(c => c.Id == own.Id),
        _ => summary.HiddenPassed < summary.HiddenTotal,
    };

    /// The failing hidden tests' chip: "Hidden test", "Hidden test 1 of 3" where the first one's input shows, "3 hidden tests" in an interview,
    /// which shows none. A SQL question's are datasets.
    public static string HiddenChipTitle(int failing, bool table, bool shows)
    {
        var noun = table ? "dataset" : "test";
        if (!shows) return Format.Count(failing, $"hidden {noun}");
        return failing > 1 ? $"Hidden {noun} 1 of {failing}" : $"Hidden {noun}";
    }

    /// What an interview says in place of a failing hidden test's input: a real interviewer counts them and shows none.
    public static string HiddenKept(int failing, bool table, string interviewer)
    {
        var noun = table ? "dataset" : "test";
        var count = failing == 1 ? $"1 hidden {noun} fails." : $"{failing.ToString("N0", System.Globalization.CultureInfo.InvariantCulture)} hidden {noun}s fail.";
        return $"{count} In an interview, hidden tests are counted but never shown, as in a real one. "
            + $"Find the case yourself, or talk it through with {interviewer}.";
    }

    /// The all-passed card's line: the hidden tests passed too, when there were any, then what the room adds.
    public static string PassedNote(int hidden, string? after)
    {
        var lead = hidden > 0 ? "Every test passed, the hidden ones too." : "Every test passed.";
        return after is null ? lead : $"{lead} {after}";
    }

    /// The line beside a SQL answer's two tables: the judge's own sentence, when it has one, how rows are compared, and what a tint means.
    public static string TableNote(TableComparison comparison, bool ordered, string? judge = null)
    {
        var words = judge is null ? new List<string>() : [judge.Trim()];
        words.Add(ordered ? "Rows must come in the order the question asks for." : "Rows can come in any order.");
        var extra = comparison.Actual?.Rows.Count(r => r.Mark == ResultTable.RowMark.Extra) ?? 0;
        var missing = comparison.Expected.Rows.Count(r => r.Mark == ResultTable.RowMark.Missing);
        if (extra == 1) words.Add("The tinted row is only in your output.");
        if (extra > 1) words.Add("The tinted rows are only in your output.");
        if (missing == 1) words.Add("The tinted expected row is missing from yours.");
        if (missing > 1) words.Add("The tinted expected rows are missing from yours.");
        return string.Join(" ", words);
    }
}

/// The results panel's height: what the person dragged it to, kept in the defaults, within what the room leaves.
public static class ResultsPanelLayout
{
    public const double Standard = 260;
    /// The panel's body never gets smaller than a couple of rows, while there is room for them.
    public const double Least = 72;
    /// What the code keeps above the panel: a few lines.
    public const double EditorLeast = 180;
    /// A project's file tabs and their hairline, when they sit over the code inside the area the panel shares.
    public const double FileTabsRow = 35;

    /// What the area above the panel keeps: the code's few lines or, with the board stacked above the code, both panes' least
    /// heights and the divider between them, since the code is only the lower pane.
    public static double Kept(bool boardAbove) =>
        boardAbove ? PanelArrangement.PaneMinHeight * 2 + PanelArrangement.DividerThickness : EditorLeast;

    /// The panel body's height. `available` is the height the code's area and the whole panel share; the panel's own `chrome`
    /// (its handle and header) and what the area above keeps come off it first. `height` is held to `Least` while there is room
    /// for that, and to nothing when there isn't: the code never gives up its share, a small window included.
    public static double Clamp(double height, double available, double chrome = 0, double kept = EditorLeast) =>
        Math.Max(0, Math.Min(Math.Max(height, Least), available - chrome - kept));
}
