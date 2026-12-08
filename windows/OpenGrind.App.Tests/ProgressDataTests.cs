using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// Your progress's figures: which tab a report is on, the radar's earlier report, the weakest and most improved skills and the verdicts. The
/// sessions read here are the report-look tour's synthetic samples, so nothing is a real session.
public class ProgressDataTests
{
    private static ProgressReport Sample(double days, List<int> scores, Core.Report.HireSignal? overall = Core.Report.HireSignal.LeanNoHire)
    {
        var ids = ProgressTrack.Coding.Skills.Select(s => s.Id).ToList();
        return new ProgressReport($"r{days:0.0}", DateTimeOffset.FromUnixTimeSeconds(1_000_000_000).AddDays(days),
            ids.Zip(scores).ToDictionary(p => p.First, p => p.Second), overall);
    }

    [Fact]
    public void TheTourSamplesMakeACodingAndASystemDesignTab()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        ReportLookTour.SaveSamples(store);
        Assert.Equal([HistoryPage.ProgressToken], ReportLookTour.SaveProgressSamples(store).Select(p => p.Id));
        var tabs = ProgressData.Load(store.History(), store);
        Assert.Equal([ProgressTrack.Coding, ProgressTrack.SystemDesign], tabs.Select(t => t.Track));
        var coding = tabs[0];
        Assert.Equal(7, coding.Reports.Count); // four from the reports' tour, three weeks back from Your progress's
        Assert.Equal(coding.Reports.Select(r => r.Date).Order(), coding.Reports.Select(r => r.Date)); // oldest first
        Assert.StartsWith("7 interviews · ", coding.Summary);
        // The latest is an hour old, so the one four weeks back is a little under 28 days older: the oldest stands in.
        Assert.Equal(coding.Reports[0].Id, coding.Compared?.Id);
        Assert.Equal(new ProgressData.WeakestSkill(new ProgressSkill("testing", "Testing"), 2, 3), coding.Weakest);
        Assert.Equal("Flat for 3 reports.", coding.WeakestNote);
        Assert.Equal(("Coding", 2, 5), (coding.MostImproved?.Skill.Name, coding.MostImproved?.From, coding.MostImproved?.To));
        Assert.Equal(7, coding.Verdicts.Count);
        Assert.Equal("Last: Lean hire.", coding.VerdictNote);
        Assert.Equal((5, 5), (coding.Radar.Count, coding.Lines.Count));
    }

    [Fact]
    public void ATrackIsTheReportsFormatRoundAndLanguage()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var ids = ReportLookTour.SaveSamples(store);
        var history = store.History();
        Assert.Equal(ProgressTrack.Coding, ProgressTrackWords.Of(history.First(e => e.Id == ids.Coding)));
        Assert.Equal(ProgressTrack.SystemDesign, ProgressTrackWords.Of(history.First(e => e.Id == ids.Design)));
        var practice = ReportLookTour.SaveAttemptSamples(store).First(s => s.Name == "practice").Id;
        Assert.Null(ProgressTrackWords.Of(store.History().First(e => e.Id == practice))); // a practice has no report
        Assert.Equal(Enum.GetValues<CodebaseDimension>().Length, ProgressTrack.Codebase.Skills.Count);
    }

    [Fact]
    public void ACodebaseReportShowsOnlyOnFive()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var id = ReportLookTour.SaveAttemptSamples(store).First(s => s.Name == "codebase").Id;
        var history = store.History();
        var onFive = new SessionDirectory(history.First(e => e.Id == id).Directory).ReadCodebaseReport()?.MaxScore == 5;
        Assert.Equal(onFive, ProgressData.Load(history, store).Any(t => t.Track == ProgressTrack.Codebase));
    }

    [Fact]
    public void TheRadarComparesWithTheLatestReportFourWeeksOlder()
    {
        List<ProgressReport> reports = [Sample(0, [1, 1, 1, 1, 1]), Sample(10, [2, 2, 2, 2, 2]), Sample(20, [3, 3, 3, 3, 3]), Sample(50, [4, 4, 4, 4, 4])];
        Assert.Equal("r20.0", new ProgressData(ProgressTrack.Coding, reports).Compared?.Id); // the newest one 28 days or more before the latest
        Assert.Equal("r0.0", new ProgressData(ProgressTrack.Coding, reports.Take(3).ToList()).Compared?.Id); // none that old: the oldest
        Assert.Null(new ProgressData(ProgressTrack.Coding, [reports[0]]).Compared); // one report: nothing to compare
    }

    [Fact]
    public void MostImprovedIsTheLargestRiseAndNoneWhenNothingRose()
    {
        var rose = new ProgressData(ProgressTrack.Coding, [Sample(0, [2, 2, 3, 3, 3]), Sample(30, [3, 4, 3, 2, 3])]);
        Assert.Equal(new ProgressData.Improved(new ProgressSkill("coding", "Coding"), 2, 4, rose.Reports[0].Date), rose.MostImproved);
        var flat = new ProgressData(ProgressTrack.Coding, [Sample(0, [3, 3, 3, 3, 3]), Sample(30, [3, 2, 3, 3, 3])]);
        Assert.Null(flat.MostImproved);
        Assert.Equal(("coding", 1), (flat.Weakest?.Skill.Id, flat.Weakest?.FlatFor));
        Assert.Null(flat.WeakestNote);
    }

    [Fact]
    public void TheVerdictsAreTheLastTenAndSayWhenTheyAgree()
    {
        var reports = Enumerable.Range(0, 12).Select(i => Sample(i, [3, 3, 3, 3, 3], i >= 10 ? Core.Report.HireSignal.Hire : Core.Report.HireSignal.LeanNoHire)).ToList();
        var data = new ProgressData(ProgressTrack.Coding, reports);
        Assert.Equal(10, data.Verdicts.Count);
        Assert.Equal("r2.0", data.Verdicts[0].Id);
        Assert.Equal("Hire in the last 2.", data.VerdictNote);
        Assert.Equal("Last: No hire.", new ProgressData(ProgressTrack.Coding, [Sample(0, [3, 3, 3, 3, 3], Core.Report.HireSignal.StrongNoHire)]).VerdictNote);
    }

    [Fact]
    public void ASkillNeedsTwoReportsForALine()
    {
        var second = Sample(5, [3, 3, 3, 3, 3]);
        second.Scores.Remove("testing");
        var data = new ProgressData(ProgressTrack.Coding, [Sample(0, [2, 2, 2, 2, 2]), second]);
        Assert.Equal(["problemSolving", "coding", "complexity", "communication"], data.Lines.Select(l => l.Skill.Id));
        Assert.Equal([2, 3], data.Lines[0].Values);
    }
}
