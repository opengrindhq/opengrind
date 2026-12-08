using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// A run gives one result per test it was given, and every total comes from those tests: never from however many cases a runner
/// returned, and never from the words of an error.
public class RunCoverageTests
{
    private static List<JSONValue> Ints(params long[] values) => values.Select(v => (JSONValue)v).ToList();

    static List<TestCase> Tests =>
    [
        new TestCase("t1", [Ints(1, 5, 3), 2], true, visible: true),
        new TestCase("t2", [Ints(4, 4), 0], true),
        new TestCase("t3", [Ints(1), 0], false),
    ];

    static CaseResult Ok(string id) =>
        new(id, passed: true, visible: id == "t1", args: [], expected: true, actual: true, outcome: CaseResult.OutcomeType.Passed);

    [Fact]
    public void CoveringFillsGaps()
    {
        var returned = new RunResult(RunResult.StatusType.Timeout, CodeLanguage.Python, [Ok("t2"), Ok("t1"), Ok("other")], wallTimeMs: 9);
        var covered = returned.Covering(Tests);
        Assert.Equal(["t1", "t2", "t3"], covered.Cases.Select(c => c.TestID));
        Assert.Equal([CaseResult.OutcomeType.Passed, CaseResult.OutcomeType.Passed, CaseResult.OutcomeType.NotRun], covered.Cases.Select(c => c.Status));
        Assert.Equal(Tests[2].Args, covered.Cases[2].Args);
        Assert.Equal(Tests[2].Expected, covered.Cases[2].Expected);
        Assert.Equal(1, covered.NotRunCount);
        Assert.Equivalent(covered, covered.Covering(Tests), strict: true);
    }

    [Fact]
    public void TotalsComeFromTheTests()
    {
        var fewer = new RunResult(RunResult.StatusType.Timeout, CodeLanguage.Sql, [Ok("t1")], wallTimeMs: 2000);
        var brief = new RunBrief(fewer, Fixtures.Dossier, tests: Tests);
        Assert.True(brief.Total == 3 && brief.Passed == 1 && brief.FailingIDs.Count == 0);
        Assert.Equal(["t2", "t3"], brief.NotRunIDs);

        var compile = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Java, [], message: "error: ';' expected", wallTimeMs: 300);
        var none = new RunBrief(compile, Fixtures.Dossier, tests: Tests);
        Assert.True(none.Total == 3 && none.NotRunIDs.Count == 3 && none.FailingIDs.Count == 0 && none.Failing.Count == 0);
        Assert.False(none.SaysWhichTestsPass);
    }

    [Fact]
    public void NotRunIsAnOutcomeNotWords()
    {
        var worded = new CaseResult("t2", passed: false, visible: false, args: [], expected: true, actual: null,
                                    error: "Not run: something the code itself printed", outcome: CaseResult.OutcomeType.Error);
        var run = new RunResult(RunResult.StatusType.RuntimeError, CodeLanguage.Python, [Ok("t1"), worded], wallTimeMs: 5);
        var brief = new RunBrief(run, Fixtures.Dossier, tests: Tests);
        Assert.Equal(["t2"], brief.FailingIDs);
        Assert.Equal(["t3"], brief.NotRunIDs);
    }

    [Fact]
    public void OldCasesDecode()
    {
        const string old = """
        [{"testID":"a","passed":true,"visible":true,"args":[],"expected":1,"actual":1,"stdout":"","timeMs":0},
         {"testID":"b","passed":false,"visible":false,"args":[],"expected":1,"actual":2,"stdout":"","timeMs":0},
         {"testID":"c","passed":false,"visible":false,"args":[],"expected":1,"stdout":"","error":"Not run: stopped after test 2 (timeout)","timeMs":0}]
        """;
        var cases = JsonSerializer.Deserialize(old, CoreJson.Default.ListCaseResult)!;
        Assert.Equal([CaseResult.OutcomeType.Passed, CaseResult.OutcomeType.Wrong, CaseResult.OutcomeType.NotRun], cases.Select(c => c.Status));
        Assert.True(cases[0].Outcome is null && cases[1].Outcome is null, "only the marker is mapped");
        // A new case keeps its outcome through a save, and its words never change it.
        var saved = JsonSerializer.Serialize(Ok("t1"), CoreJson.Default.CaseResult);
        Assert.Equal(CaseResult.OutcomeType.Passed, JsonSerializer.Deserialize(saved, CoreJson.Default.CaseResult)!.Outcome);
    }

    [Fact]
    public void SummaryNamesNoSkippedTestAsFailing()
    {
        var crashed = new CaseResult("t2", passed: false, visible: false, args: [Ints(4, 4), 0], expected: true, actual: null,
                                     error: "IndexError", outcome: CaseResult.OutcomeType.Error);
        var run = new RunResult(RunResult.StatusType.RuntimeError, CodeLanguage.Python, [Ok("t1"), crashed], wallTimeMs: 5).Covering(Tests);
        Assert.StartsWith("1/3 tests passed, 1 not run; failing: t2 (expected true got IndexError)", run.Summary);
        Assert.DoesNotContain("t3", run.Summary);
    }

    [Fact]
    public void TestedCasesAreEmptyWhenNothingRan()
    {
        foreach (var status in new[] { RunResult.StatusType.CompileError, RunResult.StatusType.Unavailable, RunResult.StatusType.InternalError })
        {
            var run = new RunResult(status, CodeLanguage.Python, [], wallTimeMs: 1).Covering(Tests);
            Assert.True(run.Cases.Count == 3 && run.TestedCases.Count == 0 && !status.RanTests);
            Assert.Null(run.ShownFailure);
        }
        Assert.True(RunResult.StatusType.Timeout.RanTests && RunResult.StatusType.RuntimeError.RanTests);
    }

    /// The thinker's log lists no skipped test, and none at all for a run that never reached the tests.
    [Fact]
    public void ThinkerLogSkipsNotRun()
    {
        var tests = Enumerable.Range(1, 40).Select(i => new TestCase($"h{i}", [new JSONValue.Array([i]), 0], true)).ToList();
        var compile = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], message: "SyntaxError", wallTimeMs: 3).Covering(tests);
        var update = new ThinkerUpdate(
            [ThinkerUpdate.Reason.TestRun], elapsed: 60, totalDuration: 2700, phase: Phase.Coding, phaseElapsed: 10, phaseBudget: 600,
            hintLevelGiven: 0, newTranscript: [], code: null, language: CodeLanguage.Python,
            testRuns: [new TestRunRecord(at: 60, code: "x", result: compile)]);
        Assert.True(update.LogLines().Count == 1, string.Join("\n", update.LogLines()));
        var wrong = Enumerable.Range(1, 40).Select(i =>
            new CaseResult($"h{i}", passed: false, visible: false, args: [new JSONValue.Array([i]), 0], expected: true, actual: false,
                           outcome: CaseResult.OutcomeType.Wrong)).ToList();
        update.TestRuns = [new TestRunRecord(at: 60, code: "x", result: new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python, wrong, wallTimeMs: 3))];
        Assert.Equal(1 + RunBrief.MaxFailing, update.LogLines().Count);
    }
}
