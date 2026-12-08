using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// A practice attempt's top: Solved or Not solved with its tests, and four figures that say only what the attempt kept.
/// Twin of mac/Tests/OpenGrindAppTests/PracticeTilesTests.swift.
public class PracticeTilesTests
{
    private static PracticeRunTally Run(int passed, int total, double at, int hidden = 0)
    {
        var cases = Enumerable.Range(0, total)
            .Select(i => new CaseResult($"t{i}", i < passed, i < total - hidden, [], new JSONValue.Null(), new JSONValue.Null())).ToList();
        return new PracticeRunTally(new RunResult(passed == total && total > 0 ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python, cases, wallTimeMs: 30), at);
    }

    private static PracticeOutcome Practice(List<PracticeRunTally> runs, double taken = 1_500, double[]? hints = null, double? solutionAt = null) => new(
        DateTimeOffset.UtcNow, timeTaken: taken, timerUsed: true, targetMinutes: 30, lastRun: runs.LastOrDefault(), lastSubmit: null, runs: runs.Count,
        submits: 0, finalCode: "", hintsRevealed: [.. (hints ?? []).Select((at, i) => new PracticeHint(i + 1, "hint", at))], solutionShown: solutionAt is not null,
        solutionShownAt: solutionAt, continuedFrom: null) { RunLog = runs };

    internal static readonly List<PracticeRunTally> SolvedRuns = [Run(1, 3, 360), Run(2, 3, 660), Run(14, 22, 1_140, hidden: 19), Run(22, 22, 1_500, hidden: 19)];

    [Fact]
    public void TheHeadlineSaysSolvedAndTheTests()
    {
        var solved = Practice(SolvedRuns);
        Assert.Equal("Solved", PracticeTiles.Headline(solved));
        Assert.Equal("22 of 22 tests · examples 3/3 · hidden 19/19", PracticeTiles.TestsLine(solved));
        Assert.Equal("Not solved", PracticeTiles.Headline(Practice([Run(14, 22, 900, hidden: 19)])));
        Assert.Equal("The tests never ran", PracticeTiles.TestsLine(Practice([])));
        // A Codebase project says its tasks, which its judge passed.
        var project = Practice([]);
        project.PhasesPassed = ["fix", "scale"];
        Assert.Equal("2 of 3 tasks passed", PracticeTiles.TestsLine(project, 3));
    }

    [Fact]
    public void TheTimeIsComparedWithTheLastSolve()
    {
        var solved = Practice(SolvedRuns);
        List<PastSolve> past = [new(DateTimeOffset.UnixEpoch, 32 * 60)];
        var quicker = PracticeTiles.Time(solved, past);
        Assert.True(quicker.Label == "Time to solve" && quicker.Value == "25 min");
        Assert.True(quicker.Detail == "▼ 7 min vs last time" && quicker.Tone == PracticeTile.ToneType.Good);
        var slower = PracticeTiles.Time(solved, [new(DateTimeOffset.UnixEpoch, 20 * 60)]);
        Assert.True(slower.Detail == "▲ 5 min vs last time" && slower.Tone == PracticeTile.ToneType.Bad);
        Assert.Equal("first solve", PracticeTiles.Time(solved, []).Detail);
        Assert.Equal("of 30 min", PracticeTiles.Time(solved, [new(DateTimeOffset.UtcNow, null)]).Detail); // a last solve with no time says nothing about it
        // Not solved, or a Build attempt: the time taken, never against the last solve.
        var failed = PracticeTiles.Time(Practice([Run(1, 3, 60)], taken: 1_800), past);
        Assert.True(failed.Label == "Time taken" && failed.Value == "30 min" && failed.Tone == PracticeTile.ToneType.Plain);
        var build = Practice(SolvedRuns);
        build.BuildFormat = BuildFormat.Implementation;
        Assert.Equal("Time taken", PracticeTiles.Time(build, past).Label);
    }

    [Fact]
    public void RunsToGreenCountTheRunsAndSayTheFirst()
    {
        var tile = PracticeTiles.Runs(Practice(SolvedRuns));
        Assert.True(tile.Label == "Runs to green" && tile.Value == "4" && tile.Detail == "first 1/3 at 6 min");
        Assert.Equal("green on the first run", PracticeTiles.Runs(Practice([Run(3, 3, 200)])).Detail);
        var never = PracticeTiles.Runs(Practice([Run(1, 3, 60), Run(2, 3, 120)]));
        Assert.True(never.Label == "Runs" && never.Value == "2" && never.Detail == "best 2/3");
        var compileError = PracticeTiles.Runs(Practice([Run(0, 0, 60), .. SolvedRuns]));
        Assert.True(compileError.Label == "Runs to green" && compileError.Detail == "first run didn't compile");
        Assert.Equal("never compiled", PracticeTiles.Runs(Practice([Run(0, 0, 60)])).Detail);
        // Green, then broken: Not solved, so its runs aren't "to green".
        var broke = PracticeTiles.Runs(Practice([.. SolvedRuns, Run(20, 22, 1_600, hidden: 19)]));
        Assert.True(broke.Label == "Runs" && broke.Value == "5");
        var old = Practice([]);
        old.RunLog = null;
        old.Runs = 3;
        Assert.Equal("their times weren't kept", PracticeTiles.Runs(old).Detail);
        // A Build attempt says its stages passed, and its best run when it kept no stage.
        var build = Practice([Run(2, 6, 900), Run(6, 6, 1_700)]);
        build.BuildFormat = BuildFormat.Implementation;
        build.StagesPassed = [];
        Assert.Equal("best 6/6", PracticeTiles.Runs(build).Detail);
        build.StagesPassed = ["one", "two"];
        Assert.Equal("2 stages passed", PracticeTiles.Runs(build).Detail);
    }

    [Fact]
    public void HintsSayOfHowManyOnlyWhenKnown()
    {
        var one = Practice(SolvedRuns, hints: [840]);
        Assert.Equal(new PracticeTile("Hints", "1", "of 3 · at 14 min"), PracticeTiles.Hints(one, 3));
        Assert.Equal("at 14 min", PracticeTiles.Hints(one, null).Detail);
        Assert.Equal("none asked", PracticeTiles.Hints(Practice(SolvedRuns), null).Detail);
        Assert.Equal("of 2", PracticeTiles.Hints(Practice(SolvedRuns), 2).Detail);
    }

    [Fact]
    public void TheSolutionSaysWhenItWasOpened()
    {
        var own = PracticeTiles.Solution(Practice(SolvedRuns));
        Assert.True(own.Value == "Not opened" && own.Detail == "solved on your own" && own.IsWords);
        Assert.Equal("", PracticeTiles.Solution(Practice(SolvedRuns, hints: [60])).Detail); // a hint was help
        var opened = PracticeTiles.Solution(Practice(SolvedRuns, solutionAt: 1_200));
        Assert.True(opened.Value == "Opened" && opened.Detail == "at 20 min");
    }

    [Fact]
    public void LastTimeIsASolveBeforeThisAttemptOnly()
    {
        var now = DateTimeOffset.UtcNow;
        List<SessionHistoryEntry> history = [Entry("earlier", now.AddDays(-1), 1_800), Entry("later", now.AddDays(1), 600), Entry("this", now, 1_500)];
        var past = PracticeTiles.PastSolves(history, "q", "this", now, null);
        Assert.Equal([1_800.0], past.Select(p => p.Seconds ?? 0));
    }

    private static SessionHistoryEntry Entry(string id, DateTimeOffset ended, double solvedAt)
    {
        var record = new SessionRecord(
            Guid.NewGuid(), ended.AddSeconds(-solvedAt - 60), new SessionProblem("q", "Q", Difficulty.Easy), isRandom: false, CodeLanguage.Python,
            durationMinutes: 30, Strictness.Standard, IOMode.Text, "Sam", candidateName: null, new OpenGrindSettings(), voiceUsed: null) { Kind = SessionKind.Practice };
        List<PracticeRunTally> runs = [Run(1, 3, 60), Run(22, 22, solvedAt, hidden: 19)];
        var practice = new PracticeOutcome(
            ended, timeTaken: solvedAt + 60, timerUsed: true, targetMinutes: 30, lastRun: runs[^1], lastSubmit: null, runs: runs.Count, submits: 0, finalCode: "",
            hintsRevealed: [], solutionShown: false, solutionShownAt: null, continuedFrom: null) { RunLog = runs };
        return new SessionHistoryEntry(id, $"/tmp/{id}", record, null, practice);
    }
}
