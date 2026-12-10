using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class LibraryDetailScreensTests : IDisposable
{
    private readonly string tempDir;

    public LibraryDetailScreensTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-linux-lib7-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { Directory.Delete(tempDir, recursive: true); } catch { }
    }

    // ── ListsView & ListDetailView ────────────────────────────────────────────

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void ListsView_And_ListDetailView_RenderAndNavigateWithZeroCaptionOverlaps(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                app.Show(AppModel.Section.Lists);

                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var listsView = root.GetVisualDescendants().OfType<ListsView>().FirstOrDefault();
                    Assert.NotNull(listsView);
                    Assert.NotEmpty(listsView.GetVisualDescendants().OfType<ListCard>());
                    Assert.Empty(CaptionArea.Overlaps(root));

                    // Open Blind 75 -> renders ListDetailView with sections & rows
                    app.Open(new AppModel.Route.List("blind-75"));
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var detail = root.GetVisualDescendants().OfType<ListDetailView>().FirstOrDefault();
                    Assert.NotNull(detail);
                    Assert.NotEmpty(detail.GetVisualDescendants().OfType<ListSectionRow>());
                    Assert.NotEmpty(detail.GetVisualDescendants().OfType<ListItemRow>());
                    Assert.Empty(CaptionArea.Overlaps(root));
                }
                finally { window.Close(); }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
            }
        });
    }

    [Fact]
    public void ListDetailView_EmbeddedInsideGoalPageShowsGoalHeadingAndRows()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            app.UpdateProgress(p => p with
            {
                Goal = new LocalProgress.GoalType("Blind 75", DateTimeOffset.Now.AddDays(10), null, List: "blind-75"),
            });
            app.GoToGoal();

            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1512, height: 945);
            try
            {
                Dispatcher.UIThread.RunJobs();
                root.UpdateLayout();
                Assert.NotEmpty(root.GetVisualDescendants().OfType<GoalPage>());
                Assert.NotEmpty(root.GetVisualDescendants().OfType<ListDetailView>());
                Assert.NotEmpty(root.GetVisualDescendants().OfType<ListItemRow>());
            }
            finally { window.Close(); }
        });
    }

    // ── CompaniesView & CompanyScreen ─────────────────────────────────────────

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void CompaniesView_And_CompanyScreen_RenderAllTabsWithZeroCaptionOverlaps(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                app.Show(AppModel.Section.Companies);

                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var companies = root.GetVisualDescendants().OfType<CompaniesView>().FirstOrDefault();
                    Assert.NotNull(companies);
                    Assert.NotEmpty(companies.GetVisualDescendants().OfType<CompanyRow>());
                    Assert.Empty(CaptionArea.Overlaps(root));

                    // Open Acme -> CompanyScreen renders header, tabs, and Questions tab
                    app.OpenCompany("acme", tab: "Questions");
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var company = root.GetVisualDescendants().OfType<CompanyScreen>().FirstOrDefault();
                    Assert.NotNull(company);
                    Assert.NotEmpty(company.GetVisualDescendants().OfType<CompanyQuestionRow>());
                    Assert.Empty(CaptionArea.Overlaps(root));
                }
                finally { window.Close(); }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
            }
        });
    }

    // ── QuestionView ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void QuestionView_RendersHeaderTabsSidePanelAndSwitchesTabsWithZeroOverlaps(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                app.OpenQuestion("two-sum");

                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    window.UpdateLayout();

                    var qview = root.GetVisualDescendants().OfType<QuestionView>().FirstOrDefault();
                    Assert.NotNull(qview);
                    Assert.NotEmpty(qview.GetVisualDescendants().OfType<QuestionHeader>());
                    Assert.NotEmpty(qview.GetVisualDescendants().OfType<QuestionTabBar>());
                    Assert.NotEmpty(qview.GetVisualDescendants().OfType<QuestionSidePanel>());
                    Assert.Empty(CaptionArea.Overlaps(root));

                    // Switch to Asked at and Attempts tabs via tour request
                    QuestionTabRequest.Shared.TabValue = QuestionTabRequest.Tab.AskedAt;
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    Assert.NotEmpty(qview.GetVisualDescendants().OfType<QuestionAskedAtTab>());

                    QuestionTabRequest.Shared.TabValue = QuestionTabRequest.Tab.Attempts;
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    Assert.NotEmpty(qview.GetVisualDescendants().OfType<QuestionAttemptsTab>());

                    QuestionTabRequest.Shared.TabValue = QuestionTabRequest.Tab.Solutions;
                    Dispatcher.UIThread.RunJobs();
                    root.UpdateLayout();
                    Assert.NotEmpty(qview.GetVisualDescendants().OfType<QuestionSolutionsTab>());
                    Assert.Empty(CaptionArea.Overlaps(root));
                }
                finally
                {
                    QuestionTabRequest.Shared.TabValue = null;
                    window.Close();
                }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
            }
        });
    }

    // ── SearchBox (Ctrl+K) ────────────────────────────────────────────────────

    [Fact]
    public void SearchBox_OpensOverRootViewFiltersHitsAndOpensSelection()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1512, height: 945);
            try
            {
                app.OpenSearch();
                Dispatcher.UIThread.RunJobs();
                root.UpdateLayout();

                var box = root.GetVisualDescendants().OfType<SearchBox>().FirstOrDefault();
                Assert.NotNull(box);
                Assert.NotNull(app.SearchBox);

                var hitsReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                void OnSearchChanged(object? _, System.ComponentModel.PropertyChangedEventArgs e)
                {
                    if (e.PropertyName == nameof(SearchBoxModel.Groups) && app.SearchBox!.Groups.Count > 0)
                        hitsReady.TrySetResult();
                }
                app.SearchBox!.PropertyChanged += OnSearchChanged;
                try
                {
                    app.SearchBox.Text = "Two Sum";
                    if (app.SearchBox.Groups.Count == 0)
                    {
                        var frame = new DispatcherFrame();
                        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                        using var reg = cts.Token.Register(() => Dispatcher.UIThread.Post(() => frame.Continue = false));
                        _ = hitsReady.Task.ContinueWith(_ => Dispatcher.UIThread.Post(() => frame.Continue = false), TaskScheduler.Default);
                        Dispatcher.UIThread.PushFrame(frame);
                    }
                }
                finally { app.SearchBox.PropertyChanged -= OnSearchChanged; }
                Dispatcher.UIThread.RunJobs();
                root.UpdateLayout();
                var rows = box.GetVisualDescendants().OfType<SearchRow>().ToList();
                Assert.NotEmpty(rows);
                Assert.Contains(rows, r => r.Hit.Title == "Two Sum");

                app.CloseSearch();
                Dispatcher.UIThread.RunJobs();
                root.UpdateLayout();
                Assert.Null(root.GetVisualDescendants().OfType<SearchBox>().FirstOrDefault());
            }
            finally { window.Close(); }
        });
    }

    // ── Pure AskedAtMonths & ApproachSolution helpers ─────────────────────────

    [Fact]
    public void AskedAtMonths_And_ApproachSolution_ComputeExpectedValues()
    {
        Assert.Equal(0, AskedAtMonths.Shade(0, 10));
        Assert.Equal(1, AskedAtMonths.Shade(10, 10));
        Assert.InRange(AskedAtMonths.Shade(2, 10), 0.1, 0.9);
        Assert.Equal(52, AskedAtMonths.BarHeight(10, 10, 52));
        Assert.Equal(0, AskedAtMonths.BarHeight(0, 10, 52));

        var (lead, parts) = ApproachSolution.Split("Intro\n\n## Brute\nIdea 1\n\n## Optimal\nIdea 2", 2);
        Assert.Equal("Intro", lead);
        Assert.NotNull(parts);
        Assert.Equal(2, parts.Count);
        Assert.Equal("Idea 1", parts[0]);
        Assert.Equal("Idea 2", parts[1]);
    }
}
