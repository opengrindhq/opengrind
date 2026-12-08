using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// An online assessment's page as figures: the tests across both parts as a count, each part's card, its timeline marks and what didn't pass.
/// The run read here is the report-look tour's synthetic sample, so nothing is a real session.
public class AssessmentRunDataTests
{
    private static (AssessmentRunData Data, SessionHistoryEntry Part1, SessionHistoryEntry Part2) Sample(TemporaryFolder temp)
    {
        var store = new SessionStore(temp.Path);
        var token = ReportLookTour.SaveRunSamples(store).Single().Id;
        var id = HistoryPage.FromToken(token)?.Run;
        Assert.NotNull(id);
        var parts = store.History().Where(e => e.Record.Run?.Id == id).ToList();
        var part1 = parts.Single(e => e.Record.Run?.Part == 1);
        var part2 = parts.Single(e => e.Record.Run?.Part == 2);
        var directory = new SessionDirectory(part2.Directory);
        return (AssessmentRunData.Make(part1, part2, directory.ReadCodebase(), directory.ReadCodebaseReport() is not null), part1, part2);
    }

    [Fact]
    public void TheTestsAcrossBothPartsAreACount()
    {
        using var temp = new TemporaryFolder();
        var data = Sample(temp).Data;
        Assert.Equal("22 of 30", data.Headline);
        Assert.Equal("tests passed across both parts.", data.Line);
        Assert.Equal(["2 parts", "105 min allowed", "With AI on part 2"], data.Facts);
        Assert.Equal([0.0, 45.0], data.Offsets); // part 2's band starts where part 1's minutes end
    }

    [Fact]
    public void EachPartHasItsTestsTimeAndDetail()
    {
        using var temp = new TemporaryFolder();
        var (data, part1, part2) = Sample(temp);
        var one = data.Parts[0];
        var two = data.Parts[1];
        Assert.Equal((part1.Id, "Coding", new AssessmentRunData.Count(16, 16)), (one.Id, one.Kind, one.Tests));
        Assert.Equal((33, 45), (one.MinutesUsed, one.MinutesAllowed));
        Assert.Equal("Python 3 · examples 3/3 · hidden 13/13", one.Detail);
        Assert.Empty(one.Missed);
        Assert.Equal(3, one.Marks.Count);
        Assert.True(one.Marks[^1].Submit);
        Assert.Single(one.Marks, m => m.Submit);
        Assert.Equal((part2.Id, "App task", new AssessmentRunData.Count(6, 14)), (two.Id, two.Kind, two.Tests));
        Assert.Equal((52, 60), (two.MinutesUsed, two.MinutesAllowed));
        Assert.Equal("Java · examples 4/4 · hidden 2/10 · 1 phase opened · not reviewed yet", two.Detail);
        Assert.Equal(["Add the waiting list: 8 of 14 tests didn't pass."], two.Missed); // per phase, as counts: no test is named
        Assert.Equal([false, false, false, true], two.Marks.Select(m => m.Submit));
        Assert.Equal(52, two.Marks[^1].Minute);
    }

    [Fact]
    public void APartNeverStartedIsSaidAndLeftOutOfTheCount()
    {
        using var temp = new TemporaryFolder();
        var part1 = Sample(temp).Part1;
        var data = AssessmentRunData.Make(part1, null, null, false);
        Assert.Equal("16 of 16", data.Headline);
        Assert.Equal("tests passed in part 1. Part 2 was never started.", data.Line);
        Assert.Equal(("Not started", "Not started"), (data.Parts[1].Title, data.Parts[1].Detail));
        Assert.Equal(["Not started."], data.Parts[1].Missed);
        Assert.Equal(105, data.AllowedMinutes); // a part never reached keeps its minutes
        var none = AssessmentRunData.Make(null, null, null, false);
        Assert.Equal(("No tests judged", "Part 1 was never started. Part 2 was never started."), (none.Headline, none.Line));
    }

    [Fact]
    public void WhatDidntPassCountsExamplesAndHiddenTestsApart()
    {
        Assert.Equal("Didn't pass: 1 of 3 examples, 4 of 13 hidden tests.", AssessmentRunData.MissedLine(new(2, 3), new(9, 13)));
        Assert.Equal("Didn't pass: 1 of 1 hidden test.", AssessmentRunData.MissedLine(new(1, 1), new(0, 1)));
        Assert.Null(AssessmentRunData.MissedLine(new(3, 3), new(13, 13)));
    }
}
