using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// A SQL question as the rooms run it. The conversion is the DSA one's counterpart: the same dossier, with a `sql`
/// task for the judge, a statement that shows the tables, and examples that show them as tables.
public sealed partial record CatalogQuestion
{
    internal ProblemDossier SqlDossier(SQLPart task)
    {
        if (!IsPlayable || Tests is not { } tests || Solutions is not { } solutions || Statement is not { } statement)
            throw new CatalogConversionError.NotPlayable(Id);

        static JSONValue Dataset(Test test) =>
            test.Args is JSONValue.String ? test.Args : throw new CatalogConversionError.MissingArgument(test.Id, "dataset");
        var runnerTests = new List<TestCase>();
        foreach (var test in tests.Examples)
        {
            runnerTests.Add(new TestCase(test.Id, [Dataset(test)], test.Expected, TestCase.CategoryType.Basic, visible: true, note: test.Explain));
        }
        foreach (var test in tests.Hidden)
        {
            runnerTests.Add(new TestCase(test.Id, [Dataset(test)], test.Expected, TestCase.CategoryType.Edge, visible: false, note: test.Note));
        }
        var examples = tests.Examples.Select(test => new Example(
            TablesText(test.Tables ?? []), ResultText(test.Expected), explanation: test.Explain,
            inputTables: test.Tables, outputTable: ResultRows(test.Expected))).ToList();
        var ladder = solutions.Approaches.Select(approach => new SolutionStep(
            approach.Id, approach.Name, approach.Idea, "", "", approach.Optimal,
            approach.KeyInsight ?? "", referencePython: approach.Code.GetValueOrDefault("sql"), commonBugs: approach.CommonBugs ?? [])
        {
            ReferenceCode = ReferenceCode(approach),
        }).ToList();
        var wrong = (solutions.WrongApproaches ?? []).Select(w => new WrongApproach(w.Id, w.Idea, w.WhyWrong, w.Say, w.Probe)).ToList();
        var dossier = new ProblemDossier(
            Id, Title, Difficulty, Topics.All.Select(TopicWords).ToList(),
            WithTables(statement, task.Schema), examples, [],
            new Signature.Function(new FunctionSignature("query", [], new Core.ValueType.Void())),
            Interview?.Clarifications ?? [], ladder, wrong, Hints ?? [],
            runnerTests, Interview?.FollowUps ?? [], Interview?.TimePlan ?? TimePlan.Standard45,
            Interview?.Rubric ?? [], NeverReveal ?? [], Interview?.Vocabulary ?? [],
            Interview?.InterviewerNotes ?? "", ProvenanceLine(Provenance), schemaVersion: 2, compare: new Core.CompareMode.Exact());
        dossier.Sql = new SQLTask(task.Schema, task.Columns, task.Ordered, task.Tolerance ?? 1e-9, task.Tables);
        dossier.Editorial = EditorialText(Editorial);
        if (Learn is { } learn && learn.Trim().Length > 0)
        {
            dossier.Teaching = Teaching(learn);
        }
        return dossier;
    }

    /// The statement with the tables' definitions, placed before "## Output" so the reader meets the tables, then the answer's shape.
    internal static string WithTables(string statement, string schema)
    {
        var block = SQLTask.TablesBlock(schema);
        var text = statement.Trim();
        var output = text.IndexOf("## Output", StringComparison.Ordinal);
        if (output < 0) return text + "\n\n" + block;
        return text[..output].Trim() + "\n\n" + block + "\n\n" + text[output..];
    }

    /// Each table of an example: its name, then its rows lined up.
    internal static string TablesText(List<SQLRows> tables) =>
        string.Join("\n\n", tables.Select(t => $"{t.Name ?? ""}\n" + TableText(t.Columns, t.Rows)));

    /// An expected result `{"columns": …, "rows": …}` lined up the same way.
    internal static string ResultText(JSONValue expected) => ResultRows(expected) is { } rows ? TableText(rows.Columns, rows.Rows) : "";

    internal static SQLRows? ResultRows(JSONValue expected)
    {
        if (expected is not JSONValue.Object { Value: var table } || table.GetValueOrDefault("columns") is not JSONValue.Array { Value: var names }
            || table.GetValueOrDefault("rows") is not JSONValue.Array { Value: var rows })
            return null;
        return new SQLRows(
            names.Select(n => n.StringValue).OfType<string>().ToList(),
            rows.Select(r => r.ArrayValue).OfType<List<JSONValue>>().ToList());
    }

    /// Columns padded to their widest cell, numbers on the right, NULL spelled out; a table with no rows says so.
    internal static string TableText(List<string> columns, List<List<JSONValue>> rows)
    {
        var text = rows.Select(r => r.Select(SQLRows.Text).ToList()).ToList();
        var widths = columns.Select((c, i) => Math.Max(Characters.Count(c), text.Select(t => i < t.Count ? Characters.Count(t[i]) : 0).DefaultIfEmpty(0).Max())).ToList();
        string Line(List<string> cells, List<bool> right) => TrailingSpace().Replace(string.Join(" | ", cells.Select((c, i) =>
        {
            var pad = new string(' ', Math.Max(0, widths[i] - Characters.Count(c)));
            return right[i] ? pad + c : c + pad;
        })), "");
        var table = new SQLRows(columns, rows);
        var numeric = columns.Select((_, i) => table.IsNumeric(i)).ToList();
        var output = new List<string>
        {
            Line(columns, [.. Enumerable.Repeat(false, columns.Count)]),
            string.Join("-+-", widths.Select(w => new string('-', w))),
        };
        output.AddRange(text.Select(t => Line(t, numeric)));
        if (rows.Count == 0) output.Add("(no rows)");
        return string.Join("\n", output);
    }

    [GeneratedRegex(@"\s+$")]
    private static partial Regex TrailingSpace();
}
