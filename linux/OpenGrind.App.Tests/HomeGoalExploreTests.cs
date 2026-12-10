using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class HomeGoalExploreTests : IDisposable
{
    private readonly string tempDir;

    public HomeGoalExploreTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-linux-hge-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { Directory.Delete(tempDir, recursive: true); } catch { }
    }

    // ── HomeArt engine & clock ────────────────────────────────────────────────

    [Fact]
    public void HomeArtEngine_ParsesAllSevenScenesAndEvaluatesFrames()
    {
        foreach (var kind in HomeArtKinds.All)
        {
            var scene = HomeArtScene.Of(kind);
            Assert.True(scene.ViewBox.Width > 0 && scene.ViewBox.Height > 0, $"Invalid viewBox for {kind}");
            Assert.NotEmpty(scene.Nodes);
            var nodes = scene.All.ToList();
            Assert.Contains(nodes, n => n.Outline is { Length: > 0 });

            foreach (var node in nodes)
            {
                var still = HomeArtFrame.Still(node.Style);
                var atZero = HomeArtFrame.At(0, node);
                var atMid = HomeArtFrame.At(4, node);
                Assert.InRange(still.Opacity, 0, 1);
                Assert.InRange(atZero.Opacity, 0, 1);
                Assert.InRange(atMid.Opacity, 0, 1);
                Assert.True(double.IsFinite(atMid.Translate.X) && double.IsFinite(atMid.Translate.Y));
                Assert.True(double.IsFinite(atMid.ScaleY) && atMid.ScaleY >= 0);
            }
        }
    }

    [Fact]
    public void HomeArtClock_RespectsVisibilityActiveReduceMotionAndStill()
    {
        var savedStill = HomeArtClock.Still;
        try
        {
            HomeArtClock.Still = false;
            Assert.True(HomeArtClock.Runs(visible: true, active: true, reduceMotion: false));
            Assert.False(HomeArtClock.Runs(visible: false, active: true, reduceMotion: false));
            Assert.False(HomeArtClock.Runs(visible: true, active: false, reduceMotion: false));
            Assert.False(HomeArtClock.Runs(visible: true, active: true, reduceMotion: true));
            Assert.False(HomeArtClock.ShowsStill(reduceMotion: false));
            Assert.True(HomeArtClock.ShowsStill(reduceMotion: true));

            HomeArtClock.Still = true;
            Assert.False(HomeArtClock.Runs(visible: true, active: true, reduceMotion: false));
            Assert.True(HomeArtClock.ShowsStill(reduceMotion: false));
        }
        finally
        {
            HomeArtClock.Still = savedStill;
        }
    }

    [Fact]
    public void HomeArtView_MountsAndRendersAllSevenKindsInLightAndDark()
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedStill = HomeArtClock.Still;
            HomeArtClock.Still = true;
            try
            {
                var clock = new HomeArtClock();
                var panel = new StackPanel();
                foreach (var kind in HomeArtKinds.All)
                    panel.Children.Add(new HomeArt(kind, clock) { Width = 240, Height = 140 });

                var window = HeadlessFixture.Mount(panel, width: 600, height: 1100);
                try
                {
                    Palette.Apply(false);
                    panel.UpdateLayout();
                    Palette.Apply(true);
                    panel.UpdateLayout();
                    Assert.Equal(HomeArtKinds.All.Length, panel.Children.Count);
                }
                finally { window.Close(); }
            }
            finally
            {
                HomeArtClock.Still = savedStill;
                Palette.Apply(false);
            }
        });
    }

    // ── HomeScreen ────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void HomeScreen_LayoutsCleanlyAtDesktopAndMinSizeWithZeroCaptionOverlaps(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            var savedStill = HomeArtClock.Still;
            CaptionArea.Measured(138);
            HomeArtClock.Still = true;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var home = root.GetVisualDescendants().OfType<HomeScreen>().FirstOrDefault();
                    Assert.NotNull(home);
                    var tiles = home.GetVisualDescendants().OfType<StarterTile>().ToList();
                    Assert.Equal(7, tiles.Count);
                    Assert.NotEmpty(home.GetVisualDescendants().OfType<CompanyBand>());
                    Assert.Empty(CaptionArea.Overlaps(root));
                }
                finally { window.Close(); }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
                HomeArtClock.Still = savedStill;
            }
        });
    }

    // ── GoalPage ──────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void GoalPage_RendersWithListAndWithoutListWithZeroCaptionOverlaps(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                // Multi-kind custom list so GoalHeading renders KindTiles
                var mixId = app.CreateList("Acme Loop");
                app.AddToMyList(mixId, "two-sum");
                app.AddToMyList(mixId, "design-url-shortener");
                app.AddToMyList(mixId, "card-page-fault");
                app.UpdateProgress(p => p with
                {
                    Goal = new LocalProgress.GoalType("Acme Loop", DateTimeOffset.Now.AddDays(14), "acme", List: mixId),
                });
                app.GoToGoal();

                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var page = root.GetVisualDescendants().OfType<GoalPage>().FirstOrDefault();
                    Assert.NotNull(page);
                    Assert.NotEmpty(page.GetVisualDescendants().OfType<GoalHeading>());
                    Assert.True(page.GetVisualDescendants().OfType<KindTile>().Count() >= 3);
                    Assert.Empty(CaptionArea.Overlaps(root));
                }
                finally { window.Close(); }

                // Missing list fallback renders "Choose a list for this goal" cleanly
                var missingGoal = new LocalProgress.GoalType("Orphan Goal", null, null, List: "deleted-list-id");
                app.UpdateProgress(p => p with { Goal = missingGoal });
                var orphan = new GoalPage(app, missingGoal);
                var w2 = HeadlessFixture.Mount(orphan, width: width, height: height);
                try
                {
                    orphan.UpdateLayout();
                    Assert.Contains(orphan.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Choose a list for this goal");
                    Assert.Empty(CaptionArea.Overlaps(orphan));
                }
                finally { w2.Close(); }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
            }
        });
    }

    // ── ExploreScreen & ExploreTable ──────────────────────────────────────────

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void ExploreScreen_LayoutsWithZeroOverlapsAndRespondsToCategorySearchDifficultyAndSort(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                app.Show(AppModel.Section.Explore);

                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var explore = root.GetVisualDescendants().OfType<ExploreScreen>().FirstOrDefault();
                    Assert.NotNull(explore);
                    var model = app.ExploreScreenModel();
                    Assert.Equal("dsa", model.Category);
                    Assert.Equal(6, model.Count);
                    Assert.NotEmpty(explore.GetVisualDescendants().OfType<ExploreRowView>());
                    Assert.Empty(CaptionArea.Overlaps(root));

                    // Difficulty filter narrows list
                    model.Level = 1;
                    root.UpdateLayout();
                    Assert.Equal(2, model.Count);

                    // Search narrows list further
                    model.Level = null;
                    model.Search = "LRU";
                    root.UpdateLayout();
                    Assert.Equal(1, model.Count);
                    Assert.Equal("LRU Cache", model.Table.Row(0)?.Title);

                    // Clear search & sort by Title ascending then descending
                    model.Search = "";
                    model.Sort(ExploreModel.ColumnType.Title);
                    Assert.Equal(ExploreModel.ColumnType.Title, model.Column);
                    Assert.False(model.Reversed);
                    var firstAsc = model.Table.Row(0)?.Title;
                    Assert.Equal("LRU Cache", firstAsc);

                    model.Sort(ExploreModel.ColumnType.Title);
                    Assert.True(model.Reversed);
                    var firstDesc = model.Table.Row(0)?.Title;
                    Assert.Equal("Word Ladder", firstDesc);

                    // Switching to System Design shows the SubjectColumn
                    model.Category = "system-design";
                    Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    window.UpdateLayout();
                    Assert.True(model.UsesSubjectColumn);
                    var subjects = explore.GetVisualDescendants().OfType<SubjectColumn>().FirstOrDefault();
                    Assert.NotNull(subjects);
                    Assert.True(subjects.IsVisible);
                    Assert.Empty(CaptionArea.Overlaps(root));

                    // Right-click menu builds real items for a row
                    var firstRow = model.Table.Row(0);
                    Assert.NotNull(firstRow);
                    var menu = model.MenuFor(firstRow);
                    Assert.NotNull(menu);
                    Assert.NotEmpty(menu.Items);
                }
                finally { window.Close(); }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
            }
        });
    }
}
