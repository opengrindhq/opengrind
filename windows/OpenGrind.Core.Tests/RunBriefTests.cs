namespace OpenGrind.Core.Tests;

public class RunBriefTests
{
    private static List<JSONValue> Ints(params long[] values) => values.Select(v => (JSONValue)v).ToList();

    static CaseResult Failing(string id, List<JSONValue> args, bool visible = false, string? error = null) =>
        new(id, passed: false, visible: visible, args: args, expected: true, actual: error is null ? false : null, error: error);

    [Fact]
    public void SmallestFailingInputComesFirst()
    {
        var result = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
        [
            Failing("big", [Ints(1, 2, 3, 4, 5, 6), 1]),
            new CaseResult("ok", passed: true, visible: true, args: [Ints(1), 0], expected: true, actual: true),
            Failing("small-a", [Ints(1, 1), 0]),
            Failing("small-b", [Ints(2, 2), 0]),
        ], wallTimeMs: 10);
        var brief = new RunBrief(result, Fixtures.Dossier);
        Assert.Equal(["small-a", "small-b", "big"], brief.Failing.Select(f => f.TestID));
        Assert.Equal("nums = [1, 1], k = 0", brief.SmallestFailure?.Input);
        Assert.Equal("false", brief.SmallestFailure?.Got);
        Assert.True(brief.PassingIDs.SequenceEqual(["ok"]) && brief.Passed == 1 && brief.Total == 4);
        Assert.Equal("1 of 4 passed", brief.Tally(CodeLanguage.Python));
    }

    /// `Failing` keeps only the smallest ten: a hidden test past them is still marked hidden, in the
    /// thinker's state as well as the fact sheet.
    [Fact]
    public void HiddenFailuresPastTheSmallestTenAreStillHidden()
    {
        var examples = Enumerable.Range(1, 10).Select(i => Failing($"e{i}", args: [i], visible: true)).ToList();
        var large = Enumerable.Range(1, 4).Select(i => Failing($"h-large-{i}", args: [new JSONValue.Array(Enumerable.Repeat((JSONValue)7, 50).ToList())])).ToList();
        var result = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python, [.. examples, .. large], wallTimeMs: 10);
        var brief = new RunBrief(result, Fixtures.Dossier);
        Assert.True(brief.Failing.Count == 10 && !brief.Failing.Any(f => f.TestID.StartsWith("h-", StringComparison.Ordinal)));
        var hidden = brief.HiddenFailingIDs(examples.Select(e => e.TestID).ToHashSet());
        Assert.True(hidden.SetEquals(large.Select(l => l.TestID)));
        var note = new QuietCheckNote(
            new QuietCheck(at: 60, language: CodeLanguage.Python, stage: null, brief: brief), ofCurrentCode: true,
            examples: examples.Select(e => e.TestID).ToHashSet());
        var failingLine = note.Lines().First(l => l.StartsWith("  Failing:", StringComparison.Ordinal));
        Assert.Contains("h-large-1 (hidden), h-large-2 (hidden)", failingLine);
        Assert.True(failingLine.Contains("e10,", StringComparison.Ordinal) && !failingLine.Contains("e10 (hidden)", StringComparison.Ordinal));
    }

    [Fact]
    public void NotRunCasesAreNeitherPassingNorFailing()
    {
        var result = new RunResult(RunResult.StatusType.Timeout, CodeLanguage.Python,
        [
            new CaseResult("a", passed: true, visible: true, args: [1], expected: 1, actual: 1),
            Failing("b", [2], error: "Timed out after 2 s"),
            // Not run by its outcome; its words are never read.
            new CaseResult("c", passed: false, visible: false, args: [3], expected: 3, actual: null,
                           error: "skipped after test 2", outcome: CaseResult.OutcomeType.NotRun),
        ], wallTimeMs: 2100);
        var brief = new RunBrief(result, Fixtures.Dossier);
        Assert.Equal(["a"], brief.PassingIDs);
        Assert.Equal(["b"], brief.FailingIDs);
        Assert.Equal(["c"], brief.NotRunIDs);
        Assert.True(brief.MayBeLoad && brief.Coarse == RunBrief.CoarseType.Unknown);
        Assert.Contains("possibly because the Mac was busy", brief.Tally(CodeLanguage.Python));
    }

    [Fact]
    public void CompileErrorKeepsTheMessageCut()
    {
        var message = new string('x', 5_000);
        var brief = new RunBrief(new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Java, [], message: message, wallTimeMs: 300),
                                 Fixtures.Dossier);
        Assert.Equal(RunBrief.MaxMessage, brief.Message?.Length);
        Assert.True(!brief.SaysWhichTestsPass && brief.Coarse == RunBrief.CoarseType.DoesNotRun);
        Assert.Equal("it did not compile", brief.Tally(CodeLanguage.Java));
    }

    [Fact]
    public void ALoadErrorSaysNothingAboutAnyTest()
    {
        const string error = "NameError: name 'sean' is not defined";
        var result = new RunResult(RunResult.StatusType.RuntimeError, CodeLanguage.Python,
            [Failing("a", [1], error: error), Failing("b", [2], error: error)], message: error, wallTimeMs: 40);
        var brief = new RunBrief(result, Fixtures.Dossier);
        Assert.True(brief.LoadError == true && !brief.SaysWhichTestsPass && brief.Coarse == RunBrief.CoarseType.DoesNotRun);
        // One crash among answers is not a load error.
        var mixed = new RunResult(RunResult.StatusType.RuntimeError, CodeLanguage.Python,
            [Failing("a", [1], error: error), Failing("b", [2])], message: null, wallTimeMs: 40);
        Assert.Null(new RunBrief(mixed, Fixtures.Dossier).LoadError);
    }

    [Fact]
    public void AHugeHiddenInputIsAbbreviated()
    {
        var huge = new JSONValue.Array(Enumerable.Range(0, 20_000).Select(i => (JSONValue)i).ToList());
        var brief = new RunBrief(new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python, [Failing("large", [huge, 1])], wallTimeMs: 900),
                                 Fixtures.Dossier);
        var failure = Assert.Single(brief.Failing);
        Assert.True(Characters.Count(failure.Input) < 460);
        Assert.True(failure.Input.StartsWith("nums = 20000 items: [0, 1,", StringComparison.Ordinal) && failure.Input.Contains("19999]"), failure.Input);
        Assert.EndsWith("(full input: test large)", failure.Input);
        Assert.Equal(20_001, failure.Size);
    }

    [Fact]
    public void TheRoomShowsTheFirstFailingExampleElseTheFirstHiddenFailure()
    {
        var result = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
            [Failing("h1", [1]), Failing("e2", [2], visible: true), Failing("h3", [3])], wallTimeMs: 10);
        Assert.Equal("e2", result.ShownFailure?.TestID);
        var hiddenOnly = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python, [Failing("h1", [1]), Failing("h3", [3])], wallTimeMs: 10);
        Assert.Equal("h1", hiddenOnly.ShownFailure?.TestID);
    }
}
