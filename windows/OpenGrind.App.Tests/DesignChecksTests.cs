using OpenGrind.App;
using OpenGrind.Dossier;

namespace OpenGrind.App.Tests;

/// A story question's checkpoints at Finish.
public class DesignChecksTests
{
    private readonly List<SystemDesignStory.PracticeType.Checkpoint> checkpoints =
    [
        new("burst", "A sudden burst of views.", "Counts stay right.",
            ["memory"], ["Where do the views wait?", "Add them up in memory first."]),
        new("late", "A view arrives late.", "It lands in its own minute."),
    ];

    /// ticking counts the cases that pass, and ticking again takes one back
    [Fact]
    public void Ticks()
    {
        var checks = new DesignChecks();
        Assert.Equal("Tick each case your board handles", checks.Summary(checkpoints));
        checks.Toggle("burst");
        Assert.Equal("1 of 2 pass", checks.Summary(checkpoints));
        checks.Toggle("late");
        Assert.Equal("2 of 2 pass", checks.Summary(checkpoints));
        checks.Toggle("burst");
        Assert.Equal("1 of 2 pass", checks.Summary(checkpoints));
    }

    /// hints open one at a time, gentlest first, and stop at the last
    [Fact]
    public void Hints()
    {
        var checks = new DesignChecks();
        var burst = checkpoints[0];
        Assert.Empty(checks.Hints(burst));
        Assert.True(checks.HasMoreHints(burst));
        checks.NextHint(burst);
        Assert.Equal(["Where do the views wait?"], checks.Hints(burst));
        checks.NextHint(burst);
        checks.NextHint(burst);
        Assert.Equal(burst.Hints, checks.Hints(burst));
        Assert.False(checks.HasMoreHints(burst));
        Assert.False(checks.HasMoreHints(checkpoints[1]));
    }

    /// Sam is asked to check each case against what passing looks like
    [Fact]
    public void HelpLines()
    {
        Assert.Equal(
            ["A sudden burst of views. Passes when: Counts stay right.", "A view arrives late. Passes when: It lands in its own minute."],
            DesignChecks.HelpLines(checkpoints));
    }
}
