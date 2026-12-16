using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The tiles under a question's title: which a question shows, in which order, and what each says.
public sealed class StartTileTests
{
    [Fact]
    public void TheyAreInOneOrderAndAMissingOneIsLeftOut()
    {
        Assert.Equal([StartTile.Practice, StartTile.Solution, StartTile.Learn, StartTile.Interview], StartTile.Shown(SessionKind.AllCases, true));
        Assert.Equal([StartTile.Practice, StartTile.Solution], StartTile.Shown([SessionKind.Practice], true));
        Assert.Equal([StartTile.Practice, StartTile.Solution, StartTile.Interview], StartTile.Shown([SessionKind.Practice, SessionKind.Interview], true));
        Assert.Equal([StartTile.Practice], StartTile.Shown([SessionKind.Practice], false));
        Assert.Equal([StartTile.Practice], StartTile.Shown([], false));
    }

    [Fact]
    public void EachSaysWhatItIsInAFewWords()
    {
        var facts = new StartTileFacts { Interviewer = "Maya", HintsFirst = true };
        Assert.Equal(["Practice", "Solution", "Learn", "Interview"], StartTile.AllCases.Select(t => t.Title()));
        Assert.Equal(["Just you and the tests", "Step by step, hints first", "Maya teaches, at your pace", "Maya asks, then reports"],
            StartTile.AllCases.Select(t => t.Detail(facts)));
        Assert.Equal("Just you and the board", StartTile.Practice.Detail(new StartTileFacts { Design = true }));
        Assert.Equal("On your own, or with AI", StartTile.Practice.Detail(new StartTileFacts { OffersAI = true }));
        Assert.Equal("Step by step", StartTile.Solution.Detail(new StartTileFacts()));
    }

    [Fact]
    public void TheSolutionContinuesWhereItWasLeft()
    {
        Assert.Equal("Continue at step 3", StartTile.Solution.Detail(new StartTileFacts { HintsFirst = true, ResumesAt = "3" }));
        Assert.Equal("Continue where you stopped", StartTile.Solution.Detail(new StartTileFacts { ResumesAt = "" }));
    }

    [Fact]
    public void OnlyTheOnesAnAIRunsCarryItsMark()
    {
        Assert.Equal([StartTile.Learn, StartTile.Interview], StartTile.AllCases.Where(t => t.HasAI(new StartTileFacts())));
        Assert.Equal([StartTile.Practice, StartTile.Learn, StartTile.Interview], StartTile.AllCases.Where(t => t.HasAI(new StartTileFacts { OffersAI = true })));
        Assert.Equal("Learn, with AI", StartTile.Spoken("Learn", true));
        Assert.Equal("Solution", StartTile.Spoken("Solution", false));
        Assert.Contains("Maya", StartTile.Learn.AIHelp(new StartTileFacts { Interviewer = "Maya" }));
    }

    [Fact]
    public void TheSolutionStartsNoSession() =>
        Assert.Equal([SessionKind.Practice, null, SessionKind.Learn, SessionKind.Interview], StartTile.AllCases.Select(t => t.Kind()));

    /// The page draws its strip again as a room opens or closes over it, whichever room it is, and as Practice opens its room.
    [Fact]
    public void WhatRedrawsTheTiles()
    {
        Assert.True(StartTile.MayHaveChanged("CanStartSomethingNew"));
        Assert.True(StartTile.MayHaveChanged("PracticeOpening"));
        Assert.False(StartTile.MayHaveChanged("Appearance"));
        Assert.False(StartTile.MayHaveChanged(null));
    }
}
