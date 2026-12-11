using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SharedTourM5Tests : IDisposable
{
    private readonly string tempDir;

    public SharedTourM5Tests(HeadlessFixture _)
    {
        tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"og-m5-t4-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        SharedTour.ResetSamplesForTest();
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    [Fact]
    public async Task SharedTour_OpensAllM5Stops_HistoryReportsFeedAndShare()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                SharedTour.ResetSamplesForTest();
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var root = new RootView(app);
                var win = HeadlessFixture.Mount(root, width: 1512, height: 945);
                var notes = new List<string>();
                try
                {
                    string[] stops =
                    [
                        "feed",
                        "history",
                        "report:coding",
                        "report:design",
                        "report:learn",
                        "report:codebase-review",
                        "report:progress",
                        "report:assessment-run",
                        "share",
                        "share-step:interview",
                        "share-step:asked",
                        "share-step:list",
                        "share-step:review",
                        "share-done",
                        "share-notices",
                        "share-prompt",
                    ];

                    foreach (var stop in stops)
                    {
                        var opened = await SharedTour.Open(stop, app, notes);
                        Assert.True(opened, $"SharedTour.Open({stop}) returned false");
                        Dispatcher.UIThread.RunJobs();
                        root.UpdateLayout();
                        Assert.Empty(CaptionArea.Overlaps(root));
                    }

                    // Spot-check that the share-notices stop populated visible notices on screen.
                    var prevReduced = Motion.Reduced;
                    Motion.SetReduced(true);
                    try
                    {
                        app.ShareNotices = [];
                        Assert.True(await SharedTour.Open("share-notices", app, notes));
                        Dispatcher.UIThread.RunJobs();
                        root.UpdateLayout();
                        Assert.Equal(2, app.ShareNotices.Count);
                        var noticeStack = Assert.Single(root.GetVisualDescendants().OfType<ShareNoticeStack>());
                        Assert.True(noticeStack.IsVisible);
                        var cards = noticeStack.GetVisualDescendants().OfType<ShareNoticeCard>().ToList();
                        Assert.Equal(2, cards.Count);
                        Assert.All(cards, c => Assert.Equal(1.0, c.Opacity));
                    }
                    finally { Motion.SetReduced(prevReduced); }

                    // Spot-check that report:progress opens ProgressPage inside HistoryStack.
                    Assert.True(await SharedTour.Open("report:progress", app, notes));
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotEmpty(root.GetVisualDescendants().OfType<ProgressPage>());
                }
                finally
                {
                    app.ShareNotices = [];
                    app.ShareDone = null;
                    app.QuestionMatcher = null;
                    win.Close();
                }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }
}
