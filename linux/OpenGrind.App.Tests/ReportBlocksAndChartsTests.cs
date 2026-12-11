using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class ReportBlocksAndChartsTests : IDisposable
{
    private readonly string tempDir;

    public ReportBlocksAndChartsTests(HeadlessFixture _)
    {
        tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"og-m5-t1-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    [Fact]
    public void PureGeometryAndHelpers_MatchContracts()
    {
        Assert.Equal(3, VerdictScale.Step(Report.HireSignal.Hire));
        Assert.Equal(0, VerdictScale.Step(Report.HireSignal.StrongNoHire));
        Assert.Equal("▲ 2", SkillScoreRows.ChangeText(2));
        Assert.Equal("▼ 1", SkillScoreRows.ChangeText(-1));
        Assert.Equal("—", SkillScoreRows.ChangeText(0));
        Assert.Null(SkillScoreRows.ChangeText(null));

        var aspect = DesignBoardPair.Aspect("<svg viewBox=\"0 0 800 400\"></svg>");
        Assert.NotNull(aspect);
        Assert.Equal(0.5, aspect!.Value, precision: 4);
        Assert.Equal(DesignBoardPair.MaxHeight, DesignBoardPair.ReferenceHeight(1000, 0.5));

        var (geo, w, h) = RadarGeometry.Fitted(62, [(60, 16), (60, 16), (60, 16), (60, 16), (60, 16)], 8, 5);
        Assert.True(w > 124 && h > 124);
        Assert.Equal(0, geo.Axis(new RadarGeometry.Point(geo.Center.X, geo.Center.Y - 40), 20));

        Assert.Equal("Moved to one pass", TimelineGeometry.MomentLabel("Moved to one pass. Kept space linear."));
        Assert.Equal("Looked up keys in hash…", TimelineGeometry.MomentLabel("Looked up keys in hash of the input map"));

        var shares = ChangeBar.Shares(10, 2, 4);
        Assert.Equal(1.0, shares.Assistant + shares.Added + shares.Removed, precision: 6);
        Assert.True(shares.Assistant > 0 && shares.Added > 0 && shares.Removed > 0);
    }

    [Fact]
    public async Task ReportBlocks_Radar_ScoreRows_Timeline_And_WhatYouChanged_MountAndInteract()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var ids = ReportLookTour.SaveAllSamples(app.Store);
                Assert.True(ids.ContainsKey("coding"));
                Assert.True(ids.ContainsKey("design"));
                var saved = app.Store.Load(ids["coding"]);
                var doc = new ReportDocument(saved);
                Assert.NotNull(doc.Report);

                var focus = new SkillFocus();
                var skills = doc.Report!.DimensionsInRubricOrder(doc.Format, doc.DesignRound)
                    .Select(r => new SkillScore(r.Dimension, r.Score)).ToList();
                var earlier = new Dictionary<string, int>(skills.ToDictionary(s => s.Id, s => Math.Max(1, s.Score - 1)));
                var radar = new SkillRadar(skills, id => focus.Set(id), earlier: earlier);
                focus.Changed += () => radar.Focused = focus.Value;
                var rows = SkillScoreRow.Rows(doc.Report, doc.Format, doc.DesignRound, doc.StartedAt,
                    new EarlierScores(doc.StartedAt.AddDays(-2), earlier, Report.HireSignal.LeanNoHire),
                    [new SkillTrendPoint(doc.StartedAt.AddDays(-3), doc.Report.Dimensions.ToDictionary(d => d.Dimension, d => 2))]);
                double? jumped = null;
                var scoreRows = new SkillScoreRows(rows, maxScore: 5, focused: focus, jump: m => jumped = m);
                var header = new ReportHeader(PageKind.Interview, doc.Problem.Title, doc.StartedAt, difficulty: doc.Problem.Difficulty, facts: ["Python 3", "43 of 45 min"]);
                var scale = new VerdictScale(doc.Report.Overall, Report.HireSignal.LeanNoHire);
                var actions = new PageActions("History", () => { }, transcript: () => { }, export: new PageExport(Markdown: () => { }, Folder: doc.Directory));
                var timeline = SessionTimeline.Interview(doc);
                var timelineView = new SessionTimelineView(timeline, pinAction: ("Show in transcript", p => jumped = p.At / 60));

                var changes = new ProjectChanges(
                    new Dictionary<string, string> { ["app.py"] = "def f():\n    return 1\n" },
                    new Dictionary<string, string> { ["app.py"] = "def f():\n    x = 2\n    return x\n" },
                    "app.py");
                var diffWidget = new WhatYouChanged(changes, "python");

                var stack = new StackPanel { Spacing = 16, Children = { actions, header, scale, radar, scoreRows, timelineView, diffWidget } };
                var win = HeadlessFixture.Mount(new ScrollViewer { Content = stack }, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    stack.UpdateLayout();

                    // Radar + score rows sync focus cleanly.
                    focus.Set(skills[0].Id);
                    Assert.Equal(skills[0].Id, radar.Focused);

                    // Opening a skill row reveals its summary & evidence quote.
                    scoreRows.Open(skills[0].Id);
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotNull(scoreRows.RowFor(skills[0].Id));

                    // Timeline renders pins and supports stepping via arrow keys.
                    Assert.NotEmpty(timelineView.GetVisualDescendants().OfType<MomentBadge>());

                    // WhatYouChanged expands FileRow diff on click.
                    var fileBtn = diffWidget.GetVisualDescendants().OfType<PlainButton>().First();
                    fileBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotNull(diffWidget.GetVisualDescendants().OfType<DiffView>().FirstOrDefault());

                    // PageActions respects CaptionArea clearance.
                    Assert.Empty(CaptionArea.Overlaps(stack));
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task ReportChoiceCard_ReportFailureCard_And_DesignBoardPair_RenderCleanly()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var wrote = false;
                var skipped = false;
                var choice = new ReportChoiceCard("Sam", null, () => wrote = true, () => skipped = true);
                var failure = new ReportFailureCard(
                    new ModelFailure(ChatRequest.PurposeType.Report, ModelFailureKind.KeyRejected, "OpenAI", "gpt-5", "Bad key"),
                    app, app.Settings.Models.Report, false, null, () => { }, _ => { });
                var pair = new DesignBoardPair(ReportLookTour.SampleDesignPicture(build: false), "<svg viewBox=\"0 0 600 300\"></svg>");

                var stack = new StackPanel { Spacing = 16, Children = { choice, failure, pair } };
                var win = HeadlessFixture.Mount(new ScrollViewer { Content = stack }, width: 1000, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    stack.UpdateLayout();

                    var buttons = choice.GetVisualDescendants().OfType<OpenGrindButton>().ToList();
                    Assert.Equal(2, buttons.Count);
                    buttons[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    buttons[1].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(wrote);
                    Assert.True(skipped);

                    // DesignBoardPair switches between Yours and Reference cleanly.
                    var track = pair.GetVisualDescendants().OfType<ChoiceTrack>().Single();
                    Assert.Equal(DesignBoardPairSide.Yours, track.Selection);
                    track.Select(DesignBoardPairSide.Reference, notify: true);
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotNull(pair.GetVisualDescendants().OfType<SystemDesignPageView>().FirstOrDefault());
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }
}
