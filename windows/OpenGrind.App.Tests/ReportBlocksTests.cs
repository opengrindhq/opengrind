using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The report pages' shared blocks: History's page tokens, the verdict scale's steps, the skill rows and the sparkline's scale. The sessions read
/// here are the report-look tour's synthetic samples, so nothing is a real session.
public class ReportBlocksTests
{
    [Fact]
    public void AHistoryPageTokenRoundTrips()
    {
        var id = Guid.NewGuid();
        Assert.Equal(HistoryPage.Progress, HistoryPage.FromToken("progress"));
        Assert.Equal(id, HistoryPage.FromToken(HistoryPage.RunPage(id).Token)?.Run);
        Assert.Equal(new AssessmentRunRows.Row.Run(id, null, null).Id, HistoryPage.RunPage(id).Token); // the row's id is the page's token
        Assert.Null(HistoryPage.FromToken("run-not-a-uuid"));
        Assert.Null(HistoryPage.FromToken(Guid.NewGuid().ToString().ToUpperInvariant())); // a session's id is no page
        Assert.Equal(("Your progress", "Online assessment"), (HistoryPage.Progress.Title, HistoryPage.RunPage(id).Title));
    }

    [Fact]
    public void HistoryKeepsAPageWhileItHasSomethingToShow()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var ids = ReportLookTour.SaveSamples(store);
        var history = store.History();
        Assert.True(HistoryPage.Keeps(ids.Coding, history));
        Assert.False(HistoryPage.Keeps(Guid.NewGuid().ToString(), history)); // a deleted session goes
        Assert.True(HistoryPage.Keeps("progress", history)); // Your progress has no session of its own
        Assert.False(HistoryPage.Keeps(HistoryPage.RunPage(Guid.NewGuid()).Token, history)); // a run with no part left goes
    }

    [Fact]
    public void HistoryOpensYourProgressAndARunsPage()
    {
        Assert.True(HistoryPage.ShowsProgress && HistoryPage.OpensRunPage);
    }

    [Fact]
    public void TheVerdictScaleHasFiveStepsAndStrongNoHireIsTheFirst()
    {
        Assert.Equal(5, VerdictScale.Names.Length);
        Assert.Equal([0, 0, 1, 2, 3, 4], new[]
        {
            Report.HireSignal.StrongNoHire, Report.HireSignal.NoHire, Report.HireSignal.LeanNoHire, Report.HireSignal.LeanHire, Report.HireSignal.Hire,
            Report.HireSignal.StrongHire,
        }.Select(VerdictScale.Step));
    }

    [Fact]
    public void AScoreFillsItsSegmentsWithinTheBar()
    {
        Assert.Equal(3, SkillScoreRows.Filled(3, 5));
        Assert.Equal((4, 0, 0), (SkillScoreRows.Filled(7, 4), SkillScoreRows.Filled(-1, 5), SkillScoreRows.Filled(null, 5)));
        Assert.Equal("3 out of 4", SkillScoreRows.SpokenScore(3, 4));
    }

    [Fact]
    public void TheChangeSaysUpDownOrNone()
    {
        Assert.Equal("▲ 2", SkillScoreRows.ChangeText(2));
        Assert.Equal("▼ 1", SkillScoreRows.ChangeText(-1));
        Assert.Equal("—", SkillScoreRows.ChangeText(0));
        Assert.Null(SkillScoreRows.ChangeText(null)); // no earlier report: nothing to compare
    }

    [Fact]
    public void SkillRowsCarryTheChangeAndTheLineUpToThisReport()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var ids = ReportLookTour.SaveSamples(store);
        var saved = store.Load(ids.Coding);
        var report = saved.Report!;
        var earlier = EarlierScores.Interview(ids.Coding, saved.Entry.Date, saved.Entry.Problem.Id, store.History(), store);
        Assert.NotNull(earlier);
        Assert.Equal(Report.HireSignal.LeanNoHire, earlier.Overall); // the earlier report's verdict comes with its scores
        var date = saved.Entry.Date;
        var history = new List<SkillTrendPoint>
        {
            new(date.AddDays(-2), new() { [RubricDimension.ProblemSolving] = 2 }),
            new(date.AddDays(-1), new() { [RubricDimension.ProblemSolving] = 3 }),
            new(date, new() { [RubricDimension.ProblemSolving] = 4 }),
            new(date.AddDays(1), new() { [RubricDimension.ProblemSolving] = 1 }),
        };
        var rows = SkillScoreRow.Rows(report, SessionFormat.Coding, DesignRound.Hld, date, earlier, history);
        Assert.Equal(report.Dimensions.Count, rows.Count);
        var first = rows[0];
        Assert.Equal(RawEnum.Of(report.DimensionsInRubricOrder(SessionFormat.Coding)[0].Dimension), first.Id);
        Assert.Equal(first.Score - earlier.Scores[first.Id], first.Change);
        var solving = rows.First(r => r.Id == RawEnum.Of(RubricDimension.ProblemSolving));
        // Earlier points, then this report; a later report and this one's own point are left out.
        Assert.Equal([2, 3, solving.Score!.Value], solving.Trend);
        Assert.Equal("Last 3", SkillScoreRows.TrendHeading(rows));
        Assert.Null(SkillScoreRows.TrendHeading([]));
    }

    [Fact]
    public void AnOldReportsLineReachesBackFromItNotFromToday()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var now = DateTimeOffset.Now;
        // Fifteen made-up coding reports, a day apart, the newest yesterday.
        var ids = Enumerable.Range(0, 15).Select(day => ReportLookTour.Save(store, ReportLookTour.CodingDossier, now.AddDays(day - 15),
            ReportLookTour.CodingReport([2, 3, 3, 2, 3], Report.HireSignal.LeanHire), [], [])).ToList();
        var history = store.History();
        var old = history.First(e => e.Id == ids[4]);
        var newest = SkillTrendPoint.ReportIDs(SessionFormat.Coding, DesignRound.Hld, null, 12, history);
        Assert.Equal(ids.Skip(3).Reverse(), newest); // the newest twelve, newest first
        Assert.DoesNotContain(newest, id => ids.Take(3).Contains(id)); // with no date, an old report's earlier ones fall outside the window
        Assert.Equal(ids.Take(4).Reverse(), SkillTrendPoint.ReportIDs(SessionFormat.Coding, DesignRound.Hld, old.Date, 12, history)); // not itself or newer
        Assert.Equal([ids[3], ids[2]], SkillTrendPoint.ReportIDs(SessionFormat.Coding, DesignRound.Hld, old.Date, 2, history));
    }

    [Fact]
    public void ASparklineSitsOnItsOwnScale()
    {
        Assert.Equal((0.0, 1.0), (SkillTrendPoint.Height(1, 5), SkillTrendPoint.Height(5, 5)));
        Assert.Equal((1.0, 0.5), (SkillTrendPoint.Height(4, 4), SkillTrendPoint.Height(3, 5)));
        Assert.Equal((1.0, 0.0), (SkillTrendPoint.Height(9, 5), SkillTrendPoint.Height(0, 5))); // kept within the line
    }

    [Fact]
    public void PracticePagesExportOnlyTheirFolder()
    {
        Assert.True(new PageExport().IsEmpty);
        Assert.Equal(["Show in File Explorer"], new PageExport(Folder: "/tmp").Items.Select(i => i.Title));
        Assert.Equal(["Export as Markdown…", "Show in File Explorer"], new PageExport(() => { }, "/tmp").Items.Select(i => i.Title));
    }

    [Fact]
    public void PageKindsHaveTheirTags()
    {
        Assert.Equal(["INTERVIEW", "PRACTICE", "LEARN", "ASSESSMENT", "PROGRESS"], Enum.GetValues<PageKind>().Select(k => k.Tag));
    }

    [Fact]
    public void ACodebaseSkillsLineKeepsToOneKindAndScale()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        ReportLookTour.SaveAttemptSamples(store);
        var history = store.History();
        var review = history.First(e => e.Record.CodebaseFormat is not null && e.Practice?.CodebaseInterview != true
            && File.Exists(Path.Combine(e.Directory, "codebase-report.json")));
        var format = review.Record.CodebaseFormat!.Value;
        var onFour = EarlierScores.CodebaseHistory(false, format, 4, history);
        Assert.Equal(2, onFour.Count); // the tour saves two reviews
        Assert.Equal(onFour.Select(p => p.Date).Order(), onFour.Select(p => p.Date)); // oldest first
        Assert.Empty(EarlierScores.CodebaseHistory(false, format, 5, history)); // no review is on 5
        Assert.Single(EarlierScores.CodebaseHistory(false, format, 4, history, window: 1));
        var earlier = EarlierScores.CodebaseHistory(false, format, 4, history, before: onFour[^1].Date);
        Assert.Equal([onFour[0].Date], earlier.Select(p => p.Date)); // only the reviews before it, not itself
    }
}
