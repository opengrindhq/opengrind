using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// A report's pictures: the tests of mac/Tests/OpenGrindAppTests/ReportPicturesAppTests.swift that need no saved sessions. The ones that
/// read the report-look tour's samples from disk (an interview's timeline, a Codebase attempt's changes and timeline, the earlier outline found in History)
/// come with that tour on Windows.
public class ReportPicturesAppTests
{
    [Fact]
    public void TheRadarsEarlierOutlineNeedsEverySkill()
    {
        var skills = new List<SkillScore> { new("a", "A", 3), new("b", "B", 2), new("c", "C", 4) };
        Assert.Equal([2, 2, 3], SkillRadar.EarlierScores(skills, new Dictionary<string, int> { ["a"] = 2, ["b"] = 2, ["c"] = 3 }));
        Assert.Null(SkillRadar.EarlierScores(skills, new Dictionary<string, int> { ["a"] = 2, ["b"] = 2 })); // a missing skill would draw a zero that wasn't given
        Assert.Null(SkillRadar.EarlierScores(skills, null));
    }

    [Fact]
    public void ASkillIsNamedLikeItsRubricDimension()
    {
        var skill = new SkillScore(RubricDimension.Complexity, 4);
        Assert.Equal(("complexity", "Complexity analysis", 4), (skill.Id, skill.Name, skill.Score));
    }

    [Fact]
    public void ATestChipsFootIsItsPassShare()
    {
        Assert.Equal(14.0 / 22, TestLabels.Share(new SessionLanes.Run(0, 14, 22, clean: false, label: null)));
        Assert.Null(TestLabels.Share(new SessionLanes.Run(0, 0, 0, clean: false, label: "didn't compile")));
    }

    [Fact]
    public void AFilesChangeBarIsSplitInProportion()
    {
        Assert.Equal((0.25, 0.25, 0.5), ChangeBar.Shares(10, 10, 5));
        Assert.Equal(0.06, ChangeBar.Shares(1_000, 1, 0).Removed); // one removed line still shows
        Assert.Equal((0.0, 1.0, 0.0), ChangeBar.Shares(4, 0, 0));
        Assert.Equal((0.0, 0.0, 0.0), ChangeBar.Shares(0, 0, 0));
    }

    private static PracticeOutcome Outcome(bool timerUsed) => new(
        DateTimeOffset.UtcNow, timeTaken: 600, timerUsed, targetMinutes: 30, lastRun: null, lastSubmit: null, runs: 0, submits: 0, finalCode: "",
        hintsRevealed: [], solutionShown: false, solutionShownAt: null, continuedFrom: null);

    [Fact]
    public void ARunThatNeverReachedItsTestsSaysSo()
    {
        var compileError = new PracticeRunTally(new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], 1), 30);
        var practice = Outcome(timerUsed: false);
        practice.LastRun = compileError;
        practice.Runs = 1;
        practice.RunLog = [compileError];
        var chip = SessionTimeline.Practice(practice, DateTimeOffset.UtcNow, []).Lanes[0].Marks[0];
        Assert.True(chip.Label == "didn't compile" && chip.Tone == SessionTimeline.Tone.Fail); // not a 0/0
        Assert.Equal("didn't compile", TestLabels.Text(new SessionLanes.Run(0, 0, 0, clean: false, label: chip.Label)));
    }

    [Fact]
    public void APracticeAttemptsLineHasTheTargetOnlyWhenTheTimerRan()
    {
        Assert.StartsWith("10:00 of 30 min", SessionTimeline.Practice(Outcome(timerUsed: true), DateTimeOffset.UtcNow, []).Summary);
        Assert.StartsWith("10:00 ·", SessionTimeline.Practice(Outcome(timerUsed: false), DateTimeOffset.UtcNow, []).Summary);
    }

    [Fact]
    public void APracticeTimelineShowsEveryRunAndTheHint()
    {
        var practice = Outcome(timerUsed: false);
        practice.RunLog = [new PracticeRunTally(new RunResult(RunResult.StatusType.Passed, CodeLanguage.Python, [], 1), 60)];
        practice.HintsRevealed = [new PracticeHint(1, "Think about a set", 120)];
        var timeline = SessionTimeline.Practice(practice, DateTimeOffset.UtcNow, []);
        Assert.Equal(["runs", "hints"], timeline.Lanes.Select(l => l.Id));
        Assert.True(timeline.Lanes[0].Title == "Runs" && timeline.Lanes[0].Marks.Count == 1);
        Assert.True(timeline.Bands.Count == 0 && timeline.Pins.Count == 0);

        // An attempt saved before every run was kept shows only its last.
        practice.RunLog = null;
        practice.LastRun = new PracticeRunTally(new RunResult(RunResult.StatusType.Passed, CodeLanguage.Python, [], 1), 60);
        var last = SessionTimeline.Practice(practice, DateTimeOffset.UtcNow, []);
        Assert.True(last.Lanes[0].Title == "Last run" && last.Lanes[0].Marks.Count == 1);
    }

    [Fact]
    public void CodeIsColouredAsTheEditorColoursIt()
    {
        var text = CodeColours.Attributed("def f(x):\n    return x < 2 and \"a&b\"", "python");
        Assert.Equal("def f(x):\n    return x < 2 and \"a&b\"", string.Concat(text.Select(r => r.Text))); // entities come back as the characters they stand for
        Assert.Contains(text, r => r.Kind is not null);
        var lines = CodeColours.Lines(["x = 1  \"\"\"a doc", "still the doc", "\"\"\""], "python");
        Assert.True(lines.Count == 3 && lines[1].All(r => r.Kind is not null)); // a docstring's middle line is coloured as one
        Assert.Equal("x <- y", string.Concat(CodeColours.Attributed("x <- y", "r").Select(r => r.Text))); // a language it doesn't know stays plain
    }
}
