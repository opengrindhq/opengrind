using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class Milestone3ReviewRegressionTests : IDisposable
{
    private readonly string tempDir;

    public Milestone3ReviewRegressionTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-rev-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static void ForceLayout(Window window, Control root, double width = 1360, double height = 860)
    {
        window.Width = width;
        window.Height = height;
        Dispatcher.UIThread.RunJobs();
        root.UpdateLayout();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static ProblemDossier SimpleDossier(string id = "two-sum") => new(
        id: id,
        title: "Two Sum",
        difficulty: Difficulty.Easy,
        topics: ["arrays/hash"],
        statement: "Return two indices.",
        examples: [new Example("nums=[2,7], target=9", "[0,1]")],
        constraints: [],
        signature: new Signature.Function(new FunctionSignature(
            "two_sum",
            [new Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())), new Param("target", new OpenGrind.Core.ValueType.Int())],
            new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
        clarifications: [],
        solutionLadder: [],
        wrongApproaches: [],
        hints: [],
        tests: [new TestCase("ex1", [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)], new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]), TestCase.CategoryType.Basic, visible: true)],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test");

    [Fact]
    public void RootView_OpenReportForFreshlySavedPractice_MountsPracticeAttemptViewBeforeHistoryReloads()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var now = DateTimeOffset.UtcNow;
                var record = new SessionRecord(
                    sessionID: Guid.NewGuid(),
                    startedAt: now.AddMinutes(-5),
                    problem: new SessionProblem("two-sum", "Two Sum", Difficulty.Easy),
                    isRandom: false,
                    language: CodeLanguage.Python,
                    durationMinutes: 30,
                    strictness: Strictness.Standard,
                    mode: IOMode.Text,
                    interviewerName: "Sam",
                    candidateName: null,
                    settings: app.Settings,
                    voiceUsed: null)
                {
                    Kind = SessionKind.Practice,
                };
                var runResult = new RunResult(
                    RunResult.StatusType.Passed,
                    CodeLanguage.Python,
                    [new CaseResult("ex1", true, true, [new JSONValue.Int(1)], new JSONValue.Int(1), new JSONValue.Int(1))],
                    wallTimeMs: 12);
                var outcome = new PracticeOutcome(
                    endedAt: now,
                    timeTaken: 60,
                    timerUsed: false,
                    targetMinutes: 30,
                    lastRun: new PracticeRunTally(runResult, 55),
                    lastSubmit: null,
                    runs: 1,
                    submits: 0,
                    finalCode: "def two_sum(nums, target):\n    return [0, 1]\n",
                    hintsRevealed: [],
                    solutionShown: false,
                    solutionShownAt: null,
                    continuedFrom: null);
                var saved = app.Store.SavePractice(record, outcome);
                var sessionId = Path.GetFileName(saved.Url);

                // Deliberately do NOT reload app.History yet (reproducing FinishPractice -> ShowAfterRoom race).
                Assert.DoesNotContain(app.History, e => e.Id == sessionId);

                var root = new RootView(app);
                var win = HeadlessFixture.Mount(root, width: 1360, height: 860);
                try
                {
                    app.OpenReport(sessionId);
                    ForceLayout(win, root);
                    Assert.NotNull(root.GetVisualDescendants().OfType<PracticeAttemptView>().FirstOrDefault());
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void WebPage_EditorMonoFaceScript_UsesArrayBufferNotDataUrlAndCoversVimPanel()
    {
        var light = WebPage.EditorMonoFaceScript(dark: false);
        var dark = WebPage.EditorMonoFaceScript(dark: true);
        Assert.NotEmpty(light);
        Assert.NotEmpty(dark);
        Assert.DoesNotContain("url(data:", light);
        Assert.DoesNotContain("url(data:", dark);
        Assert.Contains("bytes.buffer", light);
        Assert.Contains(".cm-vim-panel", light);
        Assert.Contains("340", dark);
        Assert.Contains("400", light);
    }

    [Fact]
    public async Task BoardController_ConcurrentWhenReadyRacingReadyAndTearDown_NeverDeadlocks()
    {
        var prevBrowser = WebPage.UseEmbeddedBrowser;
        try
        {
            WebPage.UseEmbeddedBrowser = false;
            var ct = TestContext.Current.CancellationToken;
            for (var round = 0; round < 30; round++)
            {
                var board = new BoardController(new BoardConfiguration());
                var waiters = Enumerable.Range(0, 8).Select(_ => Task.Run(board.WhenReady, ct)).ToArray();
                if (round % 2 == 0)
                {
                    using var doc = JsonDocument.Parse("{\"type\":\"ready\"}");
                    board.HandleBridgeMessage("opengrind", doc.RootElement);
                }
                else
                {
                    board.TearDown();
                }
                var all = Task.WhenAll(waiters);
                var completed = await Task.WhenAny(all, Task.Delay(TimeSpan.FromSeconds(2), ct));
                Assert.Same(all, completed);
                board.TearDown();
            }
        }
        finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
    }

    [Fact]
    public void PracticeScreen_CtrlEnterInExplainTextBoxSubmitsExplainNotRun_AndSheetBlocksShortcuts()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var sig = new DesignSignature("Ledger", [], [new DesignSignature.Method("balance", [], new OpenGrind.Core.ValueType.Int())]);
                var dossier = SimpleDossier("cb-keys") with { Signature = new Signature.Design(sig) };
                var start = new BuildProject(CodeLanguage.Python, new Dictionary<string, string> { ["ledger.py"] = "class Ledger:\n    def balance(self): return 0\n" }, "ledger.py");
                var q = new CodebaseQuestion(
                    "cb-keys", "Ledger", "Summary", Difficulty.Medium, "codebase", "backend", "Inspect.",
                    [CodebaseFormat.OnYourOwn],
                    [
                        new CodebasePhase("p1", "Understand", CodebasePhaseKind.Explain, "Explain balance."),
                        new CodebasePhase("p2", "Fix", CodebasePhaseKind.Fix, "Fix balance."),
                    ],
                    new Dictionary<CodeLanguage, BuildProject> { [CodeLanguage.Python] = start },
                    [new CodebaseExplainQuestion("q1", "p1", "Where is balance?")],
                    new Dictionary<string, string> { ["balance"] = "p1" }, dossier, testsMissing: false);
                var session = new CodebaseSession(q, CodebaseFormat.OnYourOwn, CodeLanguage.Python, app.Runner);
                var model = new PracticeModel(q.Dossier, CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, codebase: session);
                model.Codebase!.ShowsKickoff = false;
                model.Codebase.ChooseTab(CodebaseTaskTab.Questions);
                model.Codebase.SetDraft("q1", "In ledger.py.");

                var screen = new PracticeScreen(model, app);
                var win = HeadlessFixture.Mount(screen, width: 1360, height: 860);
                try
                {
                    ForceLayout(win, screen);
                    var explainBox = screen.GetVisualDescendants().OfType<CodebaseExplainAnswers>().First()
                        .GetVisualDescendants().OfType<TextBox>().First();
                    var runsBefore = model.Runs;
                    explainBox.RaiseEvent(new KeyEventArgs
                    {
                        RoutedEvent = InputElement.KeyDownEvent,
                        Key = Key.Enter,
                        KeyModifiers = KeyModifiers.Control,
                        Source = explainBox,
                    });
                    ForceLayout(win, screen);

                    // Ctrl+Enter inside explain TextBox must submit explain (opening step 2) instead of triggering PracticeScreen.Run().
                    Assert.Equal(runsBefore, model.Runs);
                    Assert.Equal(2, model.Codebase.Session.Progress.OpenCount);

                    // While a modal sheet is up (IsSheetUp == true), room shortcuts like Ctrl+2 must not fire.
                    var panelBefore = model.Panel.Shown;
                    app.IsKeySheetPresented = true;
                    Assert.True(app.IsSheetUp);
                    screen.RaiseEvent(new KeyEventArgs
                    {
                        RoutedEvent = InputElement.KeyDownEvent,
                        Key = Key.D2,
                        KeyModifiers = KeyModifiers.Control,
                        Source = screen,
                    });
                    Assert.Equal(panelBefore, model.Panel.Shown);
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void RootView_UpdateStatusChange_DoesNotRecreateMountedPracticeScreen()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var root = new RootView(app);
                var win = HeadlessFixture.Mount(root, width: 1360, height: 860);
                try
                {
                    var model = new PracticeModel(SimpleDossier(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store);
                    app.ShowPractice(model);
                    ForceLayout(win, root);
                    var first = root.GetVisualDescendants().OfType<PracticeScreen>().FirstOrDefault();
                    Assert.NotNull(first);

                    // Background update status change while in room must not tear down or recreate the mounted PracticeScreen.
                    app.UpdateStatus = new SyncClient.UpdateStatus.Available("9.9.9", "New release");
                    ForceLayout(win, root);
                    var second = root.GetVisualDescendants().OfType<PracticeScreen>().FirstOrDefault();
                    Assert.Same(first, second);
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void BuildFileTab_CloseButtonClick_DoesNotBubbleTappedToReopenClosedTab()
    {
        HeadlessFixture.OnUi(() =>
        {
            var selected = 0;
            var closed = 0;
            var tab = BuildFileTab.Make("a.py", selected: false, canClose: true,
                select: () => selected++, close: () => closed++);
            var win = HeadlessFixture.Mount(tab, width: 220, height: 48);
            try
            {
                ForceLayout(win, tab, 220, 48);
                var closeBtn = tab.GetVisualDescendants().OfType<Button>().First();
                var pointer = new Avalonia.Input.Pointer(1, PointerType.Mouse, true);
                var pointerArgs = new PointerReleasedEventArgs(
                    closeBtn,
                    pointer,
                    win,
                    new Avalonia.Point(4, 4),
                    0,
                    new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
                    KeyModifiers.None,
                    MouseButton.Left);
                closeBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                closeBtn.RaiseEvent(new TappedEventArgs(InputElement.TappedEvent, pointerArgs));
                Assert.Equal(1, closed);
                Assert.Equal(0, selected);
            }
            finally { win.Close(); }
        });
    }

    [Fact]
    public void PracticeScreen_DetachAndReattach_StillRespondsToModelUpdates()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var model = new PracticeModel(SimpleDossier(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store);
                var screen = new PracticeScreen(model, app);
                var host = new ContentControl { Content = screen };
                var win = HeadlessFixture.Mount(host, width: 1360, height: 860);
                try
                {
                    ForceLayout(win, host);
                    host.Content = null;
                    ForceLayout(win, host);
                    host.Content = screen;
                    ForceLayout(win, host);

                    // After detach + reattach, Ctrl+2 shortcut must still switch panes.
                    Assert.Equal(PanelPane.Code, model.Panel.Shown);
                    screen.RaiseEvent(new KeyEventArgs
                    {
                        RoutedEvent = InputElement.KeyDownEvent,
                        Key = Key.D2,
                        KeyModifiers = KeyModifiers.Control,
                        Source = screen,
                    });
                    Assert.Equal(PanelPane.Board, model.Panel.Shown);
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void HelpStartSheet_UpdatesReadinessWhenApiKeyStatusChanges()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                app.ChoosePlan(false);
                var entry = app.Entry("two-sum")!;
                var practice = new PracticeModel(SimpleDossier(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store);
                var setup = new SetupModel(app, entry, isRandom: false, help: practice) { Mode = IOMode.Text };
                var sheet = new HelpStartSheet(setup, app);
                var win = HeadlessFixture.Mount(sheet, width: 720, height: 600);
                try
                {
                    ForceLayout(win, sheet, 720, 600);
                    var beforeTexts = sheet.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                    Assert.Contains("Before you start", beforeTexts);

                    var account = app.Settings.Models.Teacher.Provider.KeyAccount;
                    Assert.NotNull(account);
                    app.Keys.SetKey("sk-test-local-key", account.Value);
                    app.KeyController(account.Value).Refresh();
                    ForceLayout(win, sheet, 720, 600);

                    var afterTexts = sheet.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                    Assert.DoesNotContain("Before you start", afterTexts);
                    Assert.Contains("Start help", afterTexts);
                }
                finally
                {
                    _ = setup.Discard();
                    win.Close();
                }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }
}
