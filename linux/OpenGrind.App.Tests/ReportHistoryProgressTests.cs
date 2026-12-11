using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class ReportHistoryProgressTests : IDisposable
{
    private readonly string tempDir;

    public ReportHistoryProgressTests(HeadlessFixture _)
    {
        tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"og-m5-t2-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    [Fact]
    public async Task HistoryStack_ShowsList_Filters_AndDrillsIntoReport_Practice_Progress_AndAssessmentRun()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var ids = ReportLookTour.SaveAllSamples(app.Store);
                app.ReloadHistory();
                await PumpUntil(() => app.History.Count >= 10);

                var stack = new HistoryStack(app);
                var win = HeadlessFixture.Mount(stack, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    stack.UpdateLayout();

                    // 1. Default view is HistoryListPage with rows, assessment run row, and zero caption overlaps.
                    Assert.IsType<HistoryListPage>(stack.Content);
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<HistoryRow>());
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<AssessmentRunHistoryRow>());
                    Assert.Empty(CaptionArea.Overlaps(stack));

                    // Filter via ChoiceTrack to Learn only.
                    var track = stack.GetVisualDescendants().OfType<ChoiceTrack>().First();
                    track.Select(HistoryFilter.Learn, notify: true);
                    Dispatcher.UIThread.RunJobs();
                    var learnRows = stack.GetVisualDescendants().OfType<HistoryRow>().ToList();
                    Assert.NotEmpty(learnRows);
                    Assert.Equal("learn", app.Memo("filter"));

                    // 2. Drill into Coding Interview Report.
                    app.OpenReport(ids["coding"]);
                    await PumpUntil(() => stack.GetVisualDescendants().OfType<ReportView>().Any());
                    stack.UpdateLayout();
                    Assert.IsType<HistoryDetailView>(stack.Content);
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<SkillRadar>());
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<SkillScoreRows>());
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<SessionTimelineView>());
                    Assert.Empty(CaptionArea.Overlaps(stack));

                    // 3. Drill into Design Interview Report (shows DesignBoardPair).
                    app.OpenReport(ids["design"]);
                    await PumpUntil(() => stack.GetVisualDescendants().OfType<DesignBoardPair>().Any());
                    stack.UpdateLayout();
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<DesignBoardPair>());
                    Assert.Empty(CaptionArea.Overlaps(stack));

                    // 4. Drill into Codebase Review Practice Attempt (shows CodebaseAttemptReview & WhatYouChanged).
                    app.OpenReport(ids["codebase-review"]);
                    await PumpUntil(() =>
                        stack.GetVisualDescendants().OfType<CodebaseAttemptReview>().Any()
                        && stack.GetVisualDescendants().OfType<WhatYouChanged>().Any());
                    stack.UpdateLayout();
                    Assert.IsType<PracticeAttemptView>(stack.Content);
                    Assert.Empty(CaptionArea.Overlaps(stack));

                    // 5. Open ProgressPage.
                    app.OpenHistoryPage(HistoryPage.Progress);
                    await PumpUntil(() => stack.GetVisualDescendants().OfType<SkillRadar>().Any());
                    stack.UpdateLayout();
                    Assert.IsType<ProgressPage>(stack.Content);
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<SkillRadar>());
                    Assert.NotEmpty(stack.GetVisualDescendants().OfType<Sparkline>());
                    Assert.Empty(CaptionArea.Overlaps(stack));

                    // 6. Open AssessmentRunPage.
                    app.OpenHistoryPage(HistoryPage.FromToken(ids["assessment-run"])!);
                    await PumpUntil(() => stack.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text?.StartsWith("Part 1") == true));
                    stack.UpdateLayout();
                    Assert.IsType<AssessmentRunPage>(stack.Content);
                    Assert.Contains(stack.GetVisualDescendants().OfType<TextBlock>(), t => t.Text?.StartsWith("Part 1") == true);
                    Assert.Contains(stack.GetVisualDescendants().OfType<TextBlock>(), t => t.Text?.StartsWith("Part 2") == true);
                    Assert.Empty(CaptionArea.Overlaps(stack));
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task ReportView_LearnSummary_RendersBoardsFoldedTextAndTranscriptSheet()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var ids = ReportLookTour.SaveAllSamples(app.Store);
                var saved = app.Store.Load(ids["learn"]);
                var doc = new ReportDocument(saved);
                Assert.True(doc.IsLearn);
                Assert.NotNull(doc.Summary);

                var host = new Grid();
                app.SheetHost = host;
                var view = new ReportView(doc, new ReportActions(BackTitle: "History", Back: () => { }));
                host.Children.Add(view);

                var win = HeadlessFixture.Mount(host, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    host.UpdateLayout();

                    Assert.NotEmpty(view.GetVisualDescendants().OfType<LearnSummaryTop>());
                    Assert.NotEmpty(view.GetVisualDescendants().OfType<LearnStepBoards>());
                    Assert.NotEmpty(view.GetVisualDescendants().OfType<LearnSummaryBlocks>());
                    Assert.NotEmpty(view.GetVisualDescendants().OfType<FoldedText>());
                    Assert.Empty(CaptionArea.Overlaps(view));

                    // Clicking Transcript opens TranscriptSheet in SheetHost.
                    var transcriptButton = view.GetVisualDescendants()
                        .OfType<OpenGrindButton>()
                        .First(b => b.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "Transcript"));
                    transcriptButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotEmpty(host.GetVisualDescendants().OfType<TranscriptSheet>());
                }
                finally
                {
                    app.SheetHost = null;
                    win.Close();
                }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task FinishedInterviewView_TransitionsFromWaitingToFullReport()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var problem = ReportLookTour.CodingDossier;
                var setup = new InterviewSetup(
                    problem,
                    language: CodeLanguage.Python,
                    durationMinutes: 30,
                    strictness: Strictness.Standard,
                    mode: IOMode.Text,
                    isRandom: false,
                    interviewerName: "Sam",
                    candidateName: null,
                    kind: SessionKind.Interview);
                var services = app.LiveServices(setup);
                var session = new InterviewSession(setup, app.Settings, services);
                await session.Prepare();
                await session.Start();
                var model = new InterviewModel(session, session.State, app.Settings, isDemo: true, app.Store);
                var finished = new FinishedInterviewView(model, app);
                var win = HeadlessFixture.Mount(finished, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    finished.UpdateLayout();

                    // Before Result arrives, FinishedInterviewView displays SamOrb waiting state.
                    Assert.NotEmpty(finished.GetVisualDescendants().OfType<SamOrb>());

                    await PumpUntil(() => model.Snapshot.Transcript.Any(t => t.Speaker == Speaker.Interviewer));
                    model.Draft = "I will use a hash map to track complements in O(n) time.";
                    model.Send();
                    await PumpUntil(() => model.Snapshot.Transcript.Count(t => t.Speaker == Speaker.Interviewer) >= 2);
                    model.End();

                    await PumpUntil(() => model.Result is not null && finished.GetVisualDescendants().OfType<ReportView>().Any(), maxIterations: 240);
                    finished.UpdateLayout();

                    Assert.NotEmpty(finished.GetVisualDescendants().OfType<ReportView>());
                    Assert.Empty(CaptionArea.Overlaps(finished));
                }
                finally
                {
                    model.Close();
                    win.Close();
                }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    private static async Task PumpUntil(Func<bool> predicate, int maxIterations = 120)
    {
        for (var i = 0; i < maxIterations; i++)
        {
            Dispatcher.UIThread.RunJobs();
            if (predicate()) return;
            await Task.Delay(25);
        }
        Dispatcher.UIThread.RunJobs();
    }
}
