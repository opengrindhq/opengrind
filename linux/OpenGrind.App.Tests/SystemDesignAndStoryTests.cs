using System.Text;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SystemDesignAndStoryTests : IDisposable
{
    private readonly string tempDir;

    public SystemDesignAndStoryTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t6-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static void ForceLayout(Window window, Control root, double width, double height)
    {
        window.Width = width;
        window.Height = height;
        Dispatcher.UIThread.RunJobs();
        root.UpdateLayout();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitUntil(Func<bool> condition, int maxMs = 4000)
    {
        var deadline = Environment.TickCount64 + maxMs;
        while (!condition() && Environment.TickCount64 < deadline)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
        Dispatcher.UIThread.RunJobs();
    }

    private static AppModel CreateRichCatalogApp(string dir)
    {
        const string designJson = """
            {
              "id": "design-url-shortener",
              "title": "Design a URL Shortener",
              "track": "hld-core",
              "category": "hld-core/cache",
              "difficulty": "medium",
              "statement": "Design a scalable URL shortener service supporting 100M daily active users.",
              "solution": { "present": true },
              "chapter": {
                "steps": [
                  { "step": 1, "title": "Requirements & API", "minutes": "5 min", "html": "<p>Define POST /shorten and GET /:code.</p>" },
                  { "step": 2, "title": "Storage & Hashing", "minutes": "10 min", "html": "<p>Use base62 IDs backed by sharded storage and Redis cache.</p>" }
                ]
              }
            }
            """;

        const string storyJson = """
            {
              "id": "tell-me-conflict",
              "title": "Disagreement With a Teammate",
              "statement": "Tell me about a time you disagreed with a teammate on a technical decision.",
              "themes": ["conflict", "leadership"],
              "followUps": [{ "ask": "What would you do differently?", "listenFor": "Reflection and ownership" }],
              "rubric": [{ "skill": "Collaboration", "strong": "Listens first and aligns on data", "weak": "Escalates without context" }],
              "difficulty": "medium"
            }
            """;

        return TestCatalog.CreateAppWithCatalog(dir, db =>
        {
            db.Execute("UPDATE question_page SET page = ? WHERE rid = 7",
                new SQLValue.Blob(Encoding.UTF8.GetBytes(designJson)));
            db.Execute("UPDATE question_page SET page = ? WHERE rid = 14",
                new SQLValue.Blob(Encoding.UTF8.GetBytes(storyJson)));
        });
    }

    private static IEnumerable<TextBlock> AllText(Control root) => root.GetVisualDescendants().OfType<TextBlock>();
    private static IEnumerable<Button> AllButtons(Control root) => root.GetVisualDescendants().OfType<Button>();
    private static IEnumerable<TextBox> AllTextBoxes(Control root) => root.GetVisualDescendants().OfType<TextBox>();

    [Fact]
    public Task SystemDesignQuestionView_RendersHeaderTabsSolutionRevealAndSidePanel() =>
        HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = CreateRichCatalogApp(tempDir);
                await app.SystemDesign.Load(app.Repo);

                var view = new SystemDesignQuestionView(app, "design-url-shortener");
                var win = HeadlessFixture.Mount(view, width: 1360, height: 860);
                try
                {
                    await WaitUntil(() => view.GetVisualDescendants().OfType<SystemDesignPageView>().Any());
                    ForceLayout(win, view, 1360, 860);

                    Assert.NotNull(view.GetVisualDescendants().OfType<SystemDesignQuestionHeader>().FirstOrDefault());
                    Assert.NotNull(view.GetVisualDescendants().OfType<QuestionTabBar>().FirstOrDefault());
                    Assert.NotNull(view.GetVisualDescendants().OfType<QuestionSidePanel>().FirstOrDefault());
                    Assert.Contains(AllText(view), t => t.Text == "Design a URL Shortener");
                    Assert.Contains(AllText(view), t => t.Text == "Solutions");

                    // Switch to Solutions tab -> hidden first, then click Show solution
                    var solTab = AllButtons(view).First(b => AllText(b).Any(t => t.Text == "Solutions"));
                    solTab.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    ForceLayout(win, view, 1360, 860);
                    Assert.Contains(AllText(view), t => t.Text == "The solution is hidden");

                    var showBtn = AllButtons(view).First(b => AllText(b).Any(t => t.Text == "Show solution"));
                    showBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    ForceLayout(win, view, 1360, 860);
                    Assert.NotNull(view.GetVisualDescendants().OfType<PageSolutionReader>().FirstOrDefault());
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });

    [Fact]
    public Task SystemDesignScreen_MountsInRootViewTogglesSolutionFinishesWithNoCaptionOverlap() =>
        HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            var prevCaption = CaptionArea.ButtonsWidth;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                CaptionArea.Measured(138);
                var app = CreateRichCatalogApp(tempDir);
                await app.SystemDesign.Load(app.Repo);

                var root = new RootView(app);
                var win = HeadlessFixture.Mount(root, width: 1512, height: 945);
                try
                {
                    // Route to SystemDesignQuestionView inside LibraryScreen first
                    app.OpenQuestion("design-url-shortener");
                    ForceLayout(win, root, 1512, 945);
                    Assert.NotNull(root.GetVisualDescendants().OfType<SystemDesignQuestionView>().FirstOrDefault());

                    // Open System Design Practice room -> RootView mounts SystemDesignScreen
                    app.OpenSystemDesign("design-url-shortener");
                    var model = Assert.IsType<SystemDesignPractice>(app.SystemDesignPractice);
                    await WaitUntil(() => model.Content is SystemDesignPractice.ContentType.Ready);
                    ForceLayout(win, root, 1512, 945);

                    var screen = root.GetVisualDescendants().OfType<SystemDesignScreen>().FirstOrDefault();
                    Assert.NotNull(screen);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<SystemDesignLeftPanel>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<BoardWebView>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text == "Finish practice");
                    Assert.Contains(AllText(screen), t => t.Text == "Draw it first, then compare.");
                    Assert.Empty(CaptionArea.Overlaps(screen));

                    // Open solution -> ChapterTabs + SolutionReader + Hide board button
                    model.SolutionOpen = true;
                    model.Page = SystemDesignPractice.PageType.Solution;
                    ForceLayout(win, root, 1512, 945);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<ChapterTabs>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<SolutionReader>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text == "Hide board");

                    // Finish practice -> Finished button + SolveCardView
                    await app.FinishSystemDesign();
                    ForceLayout(win, root, 1512, 945);
                    Assert.Contains(AllText(screen), t => t.Text == "Finished");
                    Assert.NotNull(screen.GetVisualDescendants().OfType<SolveCardView>().FirstOrDefault());

                    // Narrow window check
                    ForceLayout(win, root, 1100, 700);
                    Assert.Empty(CaptionArea.Overlaps(screen));
                }
                finally { win.Close(); }
            }
            finally
            {
                WebPage.UseEmbeddedBrowser = prevBrowser;
                CaptionArea.Measured(prevCaption);
            }
        });

    [Fact]
    public Task StoryPage_MountsInRootViewSavesNewStoryShowsWrittenCardAndGuide() =>
        HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = CreateRichCatalogApp(tempDir);
                var root = new RootView(app);
                var win = HeadlessFixture.Mount(root, width: 1360, height: 860);
                try
                {
                    app.OpenQuestion("tell-me-conflict");
                    await WaitUntil(() => app.Rooms.Story?.Id == "tell-me-conflict");
                    ForceLayout(win, root, 1360, 860);

                    var page = root.GetVisualDescendants().OfType<StoryPage>().FirstOrDefault();
                    Assert.NotNull(page);
                    Assert.Contains(AllText(page), t => t.Text == "Disagreement With a Teammate");
                    Assert.Contains(AllText(page), t => t.Text == "What was happening");
                    Assert.Contains(AllText(page), t => t.Text == "What you did");
                    Assert.Contains(AllText(page), t => t.Text == "What came of it");
                    Assert.NotNull(page.GetVisualDescendants().OfType<AskTeacherButton>().FirstOrDefault());
                    Assert.Contains(AllText(page), t => t.Text == "Follow-ups and what a strong answer shows");

                    // Fill out the new story fields and click Save story
                    var boxes = AllTextBoxes(page).ToList();
                    Assert.True(boxes.Count >= 4);
                    boxes[0].Text = "API schema migration";
                    boxes[1].Text = "Our team needed to cut v1 latency before peak traffic.";
                    boxes[2].Text = "I benchmarked both designs and ran a 30-minute walkthrough.";
                    boxes[3].Text = "We aligned on v2 and cut p99 latency by 40 percent.";
                    ForceLayout(win, root, 1360, 860);

                    var saveBtn = AllButtons(page).First(b => AllText(b).Any(t => t.Text == "Save story"));
                    Assert.True(saveBtn.IsEnabled);
                    saveBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await WaitUntil(() => app.Rooms.Attached.Count == 1);
                    ForceLayout(win, root, 1360, 860);

                    Assert.Single(app.Rooms.Attached);
                    Assert.Equal("API schema migration", app.Rooms.Attached[0].Title);
                    Assert.NotNull(page.GetVisualDescendants().OfType<StoryWrittenCard>().FirstOrDefault());
                    Assert.Contains(AllText(page), t => t.Text == "Save changes");
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });

    [Fact]
    public void SystemDesignPageWords_StoryHelpers_AndTalkHelpModels_Work()
    {
        Assert.Null(SystemDesignPageWords.Note(hasRooms: true, hasSolution: true));
        Assert.Contains("no Learn or Interview", SystemDesignPageWords.Note(hasRooms: false, hasSolution: true)!);
        Assert.Contains("no written solution", SystemDesignPageWords.Note(hasRooms: true, hasSolution: false)!);

        Assert.Equal("This can't be undone.", StoryDeleteWords.Message(1));
        Assert.Contains("3 questions", StoryDeleteWords.Message(3));
        Assert.Equal(StoryField.Title, StoryFields.FirstEmpty("", "s", "a", "r"));
        Assert.Equal(StoryField.Action, StoryFields.FirstEmpty("t", "s", "", "r"));
        Assert.Null(StoryFields.FirstEmpty("t", "s", "a", "r"));

        var app = CreateRichCatalogApp(tempDir);
        var card = new OpenGrind.Session.Card("card-page-fault", "Page fault", "What happens on a page fault?", "Hardware traps to OS.", ["TLB miss", "Page table walk"], "os", Difficulty.Medium);
        var cardHelp = new CardHelp(card, revealed: false, app);
        Assert.False(cardHelp.IsRevealed);
        cardHelp.Reveal();
        Assert.True(cardHelp.IsRevealed);
        Assert.True(app.TakeCardRevealedInHelp("card-page-fault", exists: true));
        Assert.False(app.TakeCardRevealedInHelp("card-page-fault", exists: true));
    }
}
