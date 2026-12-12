using OpenGrind.Core;

namespace OpenGrind.App.Tests;

public class RunDetailTests
{
    [Fact]
    public void TextDiffersByCharacter()
    {
        var comparison = ValueComparison.Compare(new JSONValue.String("abcde"), new JSONValue.String("abXde"));
        Assert.Equal("\"abcde\"", string.Concat(comparison.Expected.Select(p => p.Text)));
        Assert.Equal(["c"], comparison.Expected.Where(p => p.Differs).Select(p => p.Text));
        Assert.Equal(["X"], comparison.Got.Where(p => p.Differs).Select(p => p.Text));
        var longer = ValueComparison.Characters("aa", "aaa");
        Assert.Equal([new ValueComparison.Part("aa")], longer.Expected);
        Assert.Equal(["a"], longer.Got.Where(p => p.Differs).Select(p => p.Text));
    }

    private static JSONValue Table(string[] columns, params JSONValue[][] rows) => new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["columns"] = new JSONValue.Array([.. columns.Select(c => (JSONValue)new JSONValue.String(c))]),
        ["rows"] = new JSONValue.Array([.. rows.Select(r => (JSONValue)new JSONValue.Array([.. r]))]),
    });

    private static JSONValue I(long v) => new JSONValue.Int(v);

    [Fact]
    public void TablesInAnyOrderMatchAsABag()
    {
        var expected = Table(["id", "name"], [I(1), new JSONValue.String("a")], [I(2), new JSONValue.Null()]);
        var actual = Table(["ID", "name"], [I(2), new JSONValue.Null()], [new JSONValue.Double(1), new JSONValue.String("a")]);
        var comparison = TableDiff.Compare(expected, actual, ordered: false)!;
        Assert.Equal([ResultTable.RowMark.Same, ResultTable.RowMark.Same], comparison.Expected.Rows.Select(r => r.Mark));
        Assert.Equal([ResultTable.RowMark.Same, ResultTable.RowMark.Same], comparison.Actual!.Rows.Select(r => r.Mark));
        Assert.Equal([false, false], comparison.Actual.ColumnDiffers);
        Assert.Equal(new ResultTable.Cell("NULL", true, false, false), comparison.Expected.Rows[1].Cells[1]);
        Assert.True(comparison.Expected.Rows[0].Cells[0].IsNumber);
    }

    [Fact]
    public void TablesMarkDifferingCellsAndExtraOrMissingRows()
    {
        var expected = Table(["id", "total"], [I(1), I(10)], [I(2), I(20)]);
        var actual = Table(["id", "sum"], [I(1), I(10)], [I(2), I(25)], [I(3), I(30)]);
        var comparison = TableDiff.Compare(expected, actual, ordered: false)!;
        Assert.Equal([false, true], comparison.Actual!.ColumnDiffers);
        Assert.Equal([ResultTable.RowMark.Same, ResultTable.RowMark.Differs], comparison.Expected.Rows.Select(r => r.Mark));
        Assert.Equal([ResultTable.RowMark.Same, ResultTable.RowMark.Differs, ResultTable.RowMark.Extra], comparison.Actual.Rows.Select(r => r.Mark));
        Assert.Equal([false, true], comparison.Actual.Rows[1].Cells.Select(c => c.Differs));
        var fewer = TableDiff.Compare(expected, Table(["id", "total"], [I(2), I(20)]), ordered: false)!;
        Assert.Equal([ResultTable.RowMark.Missing, ResultTable.RowMark.Same], fewer.Expected.Rows.Select(r => r.Mark));
    }

    [Fact]
    public void OrderedTablesPairByPosition()
    {
        var expected = Table(["n"], [I(1)], [I(2)]);
        var actual = Table(["n"], [I(2)], [I(1)]);
        Assert.Equal([ResultTable.RowMark.Differs, ResultTable.RowMark.Differs], TableDiff.Compare(expected, actual, ordered: true)!.Actual!.Rows.Select(r => r.Mark));
        Assert.Equal([ResultTable.RowMark.Same, ResultTable.RowMark.Same], TableDiff.Compare(expected, actual, ordered: false)!.Actual!.Rows.Select(r => r.Mark));
    }

    [Fact]
    public void AFailedQueryShowsTheExpectedTableAlone()
    {
        var comparison = TableDiff.Compare(Table(["n"], [I(1)]), null, ordered: false)!;
        Assert.Null(comparison.Actual);
        Assert.Single(comparison.Expected.Rows);
        Assert.Null(TableDiff.Compare(I(1), null, ordered: false));
    }

    [Fact]
    public void ErrorLinesFindTheLinesTheRunnerNames()
    {
        var message = "Line 3: expected ':'\nRuntime error: boom (line 12)\nmodels/spot.cpp line 7: no member";
        var links = ErrorLines.Links(message);
        Assert.Equal([3, 12, 7], links.Select(l => l.Line));
        Assert.Equal([null, null, "models/spot.cpp"], links.Select(l => l.Path));
        Assert.Equal(["Line 3", "line 12", "models/spot.cpp line 7"], links.Select(l => message.Substring(l.Start, l.Length)));
        Assert.Empty(ErrorLines.Links("deadline 4 passed"));
    }

    [Fact]
    public void PanelHeightStaysWithinTheRoom()
    {
        Assert.Equal(220, ResultsPanelLayout.Clamp(220, available: 800));
        Assert.Equal(800 - ResultsPanelLayout.EditorLeast, ResultsPanelLayout.Clamp(900, available: 800));
        Assert.Equal(ResultsPanelLayout.Least, ResultsPanelLayout.Clamp(10, available: 800));
    }

    [Fact]
    public void PanelHeightLeavesTheCodeItsShareAfterTheChrome()
    {
        // The handle and header come off first, then what the code keeps.
        Assert.Equal(800 - 45 - ResultsPanelLayout.EditorLeast, ResultsPanelLayout.Clamp(900, available: 800, chrome: 45));
        Assert.Equal(220, ResultsPanelLayout.Clamp(220, available: 500, chrome: 45));
        // A small window: the default shrinks to fit, then the floor gives way before the code does.
        Assert.Equal(400 - 45 - ResultsPanelLayout.EditorLeast, ResultsPanelLayout.Clamp(ResultsPanelLayout.Standard, available: 400, chrome: 45));
        Assert.Equal(260 - 45 - ResultsPanelLayout.EditorLeast, ResultsPanelLayout.Clamp(220, available: 260, chrome: 45));
        Assert.Equal(0, ResultsPanelLayout.Clamp(220, available: 200, chrome: 45));
        // The board stacked above the code: both panes keep their least heights and the divider.
        var boardAbove = ResultsPanelLayout.Kept(boardAbove: true);
        Assert.Equal(2 * ResultsPanelLayout.EditorLeast + 8, boardAbove);
        Assert.Equal(800 - 45 - boardAbove, ResultsPanelLayout.Clamp(900, available: 800, chrome: 45, kept: boardAbove));
    }

    [Fact]
    public void InputsListOneArgumentPerLine()
    {
        var summary = new RunSummary(RunFixtures.Run([("ex1", false, true)], RunResult.StatusType.Failed));
        Assert.Single(summary.ExampleInputs);
        Assert.Equal(summary.ExampleInputs[0], summary.FailureInputLines);
        Assert.Equal(string.Join(", ", summary.ExampleInputs[0]), summary.FailureInput);
    }

    [Fact]
    public void RunSummaryNamesItsVerdict()
    {
        var failed = new RunSummary(RunFixtures.Run([("ex1", true, true), ("ex2", false, true), ("h1", true, false)], RunResult.StatusType.Failed));
        Assert.Equal("Wrong answer", failed.Verdict);
        Assert.Equal("2 of 3 tests", failed.Counts);
        var passed = new RunSummary(RunFixtures.Run([("ex1", true, true)], RunResult.StatusType.Passed));
        Assert.Equal("Accepted", passed.Verdict);
        Assert.Equal("1 of 1 test", passed.Counts);
        Assert.Equal("Runtime error", new RunSummary(RunFixtures.Run([], RunResult.StatusType.RuntimeError)).Verdict);
        Assert.Equal("Time limit exceeded", new RunSummary(RunFixtures.Run([], RunResult.StatusType.Timeout)).Verdict);
        // A run that reached no test has no count.
        Assert.Null(new RunSummary(RunFixtures.Run([], RunResult.StatusType.CompileError)).Counts);
        var raised = new CaseResult("ex1", false, true, [I(1)], I(1), null, error: "boom", outcome: CaseResult.OutcomeType.Error);
        Assert.Equal("Runtime error", RunSummary.VerdictOf(raised));
    }

    [Fact]
    public void ARunSaysWhetherEveryTestPassedAndWhatRemains()
    {
        var all = new RunSummary(RunFixtures.Run([("ex1", true, true), ("ex2", true, true), ("h1", true, false)], RunResult.StatusType.Passed));
        Assert.True(all.AllPassed);
        Assert.Equal("All 3 tests passed", all.PassedLine);
        Assert.Null(all.RemainLine);
        Assert.Equal("3/3", all.TabCount);
        Assert.Equal("The test passed", new RunSummary(RunFixtures.Run([("ex1", true, true)], RunResult.StatusType.Passed)).PassedLine);
        var some = new RunSummary(RunFixtures.Run([("ex1", true, true), ("ex2", false, true), ("h1", true, false), ("h2", false, false)], RunResult.StatusType.Failed));
        Assert.False(some.AllPassed);
        Assert.Null(some.PassedLine);
        Assert.Equal("2 of 4 passed", some.PassedOfTotal);
        Assert.Equal("2 remain", some.RemainLine);
        Assert.Equal("2/4", some.TabCount);
        Assert.Equal("1 remains", RunSummary.RemainWords(1));
        Assert.Null(RunSummary.RemainWords(0));
        var broken = new RunSummary(RunFixtures.Run([], RunResult.StatusType.CompileError));
        Assert.False(broken.AllPassed);
        Assert.Null(broken.PassedOfTotal);
        Assert.Null(broken.TabCount); // a run that reached no test has no count
    }

    [Fact]
    public void AnInterviewCountsHiddenFailuresAndShowsNone()
    {
        Assert.Equal("3 hidden tests", ResultsTabs.HiddenChipTitle(3, table: false, shows: false));
        Assert.Equal("1 hidden dataset", ResultsTabs.HiddenChipTitle(1, table: true, shows: false));
        Assert.Equal("Hidden test 1 of 3", ResultsTabs.HiddenChipTitle(3, table: false, shows: true));
        Assert.Equal("Hidden test", ResultsTabs.HiddenChipTitle(1, table: false, shows: true));
        var kept = ResultsTabs.HiddenKept(2, table: false, interviewer: "Sam");
        Assert.StartsWith("2 hidden tests fail. In an interview, hidden tests are counted but never shown", kept);
        Assert.EndsWith("talk it through with Sam.", kept);
        Assert.StartsWith("1 hidden dataset fails.", ResultsTabs.HiddenKept(1, table: true, interviewer: "Sam"));
        Assert.Equal("Every test passed, the hidden ones too. Sam has seen this run.", ResultsTabs.PassedNote(4, "Sam has seen this run."));
        Assert.Equal("Every test passed.", ResultsTabs.PassedNote(0, null));
    }

    [Fact]
    public void CaseFieldsAreNamedAfterTheSignature()
    {
        var signature = new Signature.Function(new FunctionSignature("two_sum",
            [new Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())), new Param("target", new OpenGrind.Core.ValueType.Int())],
            new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())));
        var fields = RunSummary.InputFields([new JSONValue.Array([I(5), I(-2)]), I(9)], signature);
        Assert.Equal([new CaseField("nums", "[5,-2]"), new CaseField("target", "9")], fields);
        // A signature that doesn't line up names nothing.
        Assert.Equal([new CaseField(null, "1")], RunSummary.InputFields([I(1)], signature));
    }

    [Fact]
    public void AfterARunTheFirstFailingCaseIsSelected()
    {
        var failed = new RunSummary(RunFixtures.Run([("ex1", true, true), ("ex2", false, true), ("h1", false, false)], RunResult.StatusType.Failed));
        Assert.Equal(new CaseKey.Example(1), ResultsTabs.Selection(failed, [], new CaseKey.Example(0)));
        var hiddenOnly = new RunSummary(RunFixtures.Run([("ex1", true, true), ("h1", false, false)], RunResult.StatusType.Failed));
        Assert.Equal(new CaseKey.Custom("custom-1"), ResultsTabs.Selection(hiddenOnly, [("custom-1", true)], null));
        Assert.Equal(new CaseKey.Hidden(), ResultsTabs.Selection(hiddenOnly, [], null));
        var passed = new RunSummary(RunFixtures.Run([("ex1", true, true), ("ex2", true, true)], RunResult.StatusType.Passed));
        Assert.Equal(new CaseKey.Custom("custom-1"), ResultsTabs.Selection(passed, [("custom-1", false)], new CaseKey.Custom("custom-1")));
        Assert.Equal(new CaseKey.Example(0), ResultsTabs.Selection(passed, [], new CaseKey.Custom("gone")));
    }

    [Fact]
    public void ATableNoteSaysHowRowsCompareAndWhatIsTinted()
    {
        var expected = Table(["name"], [new JSONValue.String("Ruth")], [new JSONValue.String("Lena")]);
        var actual = Table(["name"], [new JSONValue.String("Ines")], [new JSONValue.String("Ruth")], [new JSONValue.String("Lena")]);
        var comparison = TableDiff.Compare(expected, actual, ordered: false)!;
        Assert.Equal("Rows can come in any order. The tinted row is only in your output.", ResultsTabs.TableNote(comparison, ordered: false));
        Assert.Equal("Your query returned 3 rows; expected 2. Rows can come in any order. The tinted row is only in your output.",
            ResultsTabs.TableNote(comparison, ordered: false, judge: "Your query returned 3 rows; expected 2."));
        var same = TableDiff.Compare(expected, expected, ordered: true)!;
        Assert.Equal("Rows must come in the order the question asks for.", ResultsTabs.TableNote(same, ordered: true));
    }
}
