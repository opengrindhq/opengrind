using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class CodebaseRoomUiTests : IDisposable
{
    private readonly string tempDir;

    public CodebaseRoomUiTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t5-{Guid.NewGuid():N}");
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

    private static CodebaseQuestion SampleQuestion()
    {
        var sig = new DesignSignature(
            "Ledger",
            [],
            [
                new DesignSignature.Method("balance", [new Param("account", new OpenGrind.Core.ValueType.String())], new OpenGrind.Core.ValueType.Int()),
                new DesignSignature.Method("transfer", [new Param("from", new OpenGrind.Core.ValueType.String()), new Param("to", new OpenGrind.Core.ValueType.String()), new Param("amount", new OpenGrind.Core.ValueType.Int())], new OpenGrind.Core.ValueType.Bool()),
            ]);
        var dossier = new ProblemDossier(
            id: "cb-ledger",
            title: "Payment Ledger",
            difficulty: Difficulty.Medium,
            topics: ["codebase"],
            statement: "Inspect and fix the payment ledger service.",
            examples: [new Example("transfer('a','b',10)", "true")],
            constraints: [],
            signature: new Signature.Design(sig),
            clarifications: [],
            solutionLadder: [],
            wrongApproaches: [],
            hints: [],
            tests:
            [
                new TestCase("ex1", [new JSONValue.String("a")], new JSONValue.Int(100), TestCase.CategoryType.Basic, visible: true) { Stage = "p2" },
            ],
            followUps: [],
            timePlan: TimePlan.Standard45,
            rubric: [],
            neverReveal: [],
            vocabulary: [],
            interviewerNotes: "",
            provenance: "test");

        var start = new BuildProject(
            CodeLanguage.Python,
            new Dictionary<string, string>
            {
                ["ledger.py"] = "class Ledger:\n    def balance(self, account):\n        return 0\n\n    def transfer(self, src, dst, amount):\n        return False\n",
                ["store.py"] = "class Store:\n    def get(self, key):\n        return None\n",
            },
            "ledger.py");

        return new CodebaseQuestion(
            id: "cb-ledger",
            title: "Payment Ledger",
            summary: "Explain and fix a double-entry payment ledger.",
            difficulty: Difficulty.Medium,
            track: "codebase",
            topic: "backend",
            statement: "You inherited a small ledger service in `ledger.py` and `store.py`.",
            formats: [CodebaseFormat.InheritedProject, CodebaseFormat.CodeReading, CodebaseFormat.OnYourOwn, CodebaseFormat.Assessment],
            phases:
            [
                new CodebasePhase("p1", "Understand the code", CodebasePhaseKind.Explain, "Read `ledger.py` and explain how balances are tracked.", new Dictionary<string, double> { ["code-reading"] = 10 }),
                new CodebasePhase("p2", "Fix transfers", CodebasePhaseKind.Fix, "Ensure `transfer` debits and credits atomically.", new Dictionary<string, double> { ["code-reading"] = 20 }),
            ],
            start: new Dictionary<CodeLanguage, BuildProject> { [CodeLanguage.Python] = start },
            explain:
            [
                new CodebaseExplainQuestion("q1", "p1", "Where are account balances stored?"),
                new CodebaseExplainQuestion("q2", "p1", "Why can transfer lose funds on failure?"),
            ],
            methodPhases: new Dictionary<string, string> { ["balance"] = "p1", ["transfer"] = "p2" },
            dossier: dossier,
            testsMissing: false);
    }

    private sealed class FakeChatModel : IChatModel
    {
        public string ProviderName => "fake";
        public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
        {
            const string reply = "Look at `ledger.py` for the balances dictionary.";
            yield return new ChatEvent.TextDelta(reply);
            yield return new ChatEvent.Completed(new ChatCompletion(reply, ChatCompletion.StopReasonType.EndTurn, new Usage(10, 10), 0.05, request.Model));
            await Task.CompletedTask;
        }
    }

    private static CodebaseAssistantModels FakeAssistant() =>
        new(new CodebaseAssistantModels.Choice(new FakeChatModel(), "fake-fast"));

    private static IEnumerable<TextBlock> AllText(Control root) => root.GetVisualDescendants().OfType<TextBlock>();
    private static IEnumerable<Button> AllButtons(Control root) => root.GetVisualDescendants().OfType<Button>();

    [Fact]
    public void CodebasePracticeRoom_WithAI_RendersKickoffPhaseStepsTaskPaneAssistantAndNoCaptionOverlap()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            var prevCaption = CaptionArea.ButtonsWidth;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                CaptionArea.Measured(138);
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var question = SampleQuestion();
                var session = new CodebaseSession(question, CodebaseFormat.CodeReading, CodeLanguage.Python, app.Runner, assistant: FakeAssistant());
                var model = new PracticeModel(question.Dossier, CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, codebase: session);
                model.Codebase!.ShowsKickoff = true;

                var screen = new PracticeScreen(model, app);
                var win = HeadlessFixture.Mount(screen, width: 1512, height: 945);
                try
                {
                    ForceLayout(win, screen, 1512, 945);

                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebasePhaseSteps>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseTaskPane>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseSidePanel>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseAssistantPanel>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseKickoffView>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text == "Two steps. Each one opens the next.");
                    Assert.Empty(CaptionArea.Overlaps(screen));

                    // Dismiss kickoff
                    var startBtn = AllButtons(screen).First(b => AllText(b).Any(t => t.Text == "Start step 1"));
                    startBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    ForceLayout(win, screen, 1512, 945);
                    Assert.False(model.Codebase!.ShowsKickoff);

                    // Switch task tab to Questions and submit explain answers -> opens Step 2 & shows CodebaseStepNotice
                    model.Codebase.ChooseTab(CodebaseTaskTab.Questions);
                    ForceLayout(win, screen, 1512, 945);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseExplainAnswers>().FirstOrDefault());
                    model.Codebase.SetDraft("q1", "In ledger.py balances dictionary.");
                    model.Codebase.SetDraft("q2", "Transfer returns False without debiting.");
                    model.SubmitExplainAnswers();
                    ForceLayout(win, screen, 1512, 945);

                    Assert.Equal(2, model.Codebase.Session.Progress.OpenCount);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseStepNotice>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text == CodebaseStepNotice.Title(2, question.Phases[1]));

                    // Trigger @ mention picker in assistant
                    model.Codebase.Prompt = "@led";
                    ForceLayout(win, screen, 1512, 945);
                    Assert.Contains(AllText(screen), t => t.Text == "Attach a file");

                    // Narrow window check
                    ForceLayout(win, screen, 1100, 700);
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
    }

    [Fact]
    public void CodebasePracticeRoom_TestsViewSelectionRowAndOutputRender()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var question = SampleQuestion();
                var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, app.Runner);
                var model = new PracticeModel(question.Dossier, CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, codebase: session);
                model.Codebase!.ShowsKickoff = false;

                var screen = new PracticeScreen(model, app);
                var win = HeadlessFixture.Mount(screen, width: 1280, height: 800);
                try
                {
                    ForceLayout(win, screen, 1280, 800);

                    // Selection row appears when lines are selected
                    model.Codebase.Selection = new CodebaseLines("ledger.py", 2, 4);
                    ForceLayout(win, screen, 1280, 800);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseSelectionRow>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text?.Contains("ledger.py") == true);

                    // Tests view covers editor when opened
                    model.ShowCodebaseTests(true);
                    ForceLayout(win, screen, 1280, 800);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<CodebaseTestsView>().FirstOrDefault());

                    // Output strip pure + visual smoke
                    var resultsRoom = new ResultsRoom(() => 600, () => 120, []);
                    var output = new CodebaseOutput(model, model.Codebase, app.Defaults, resultsRoom);
                    Assert.NotNull(output);
                    Assert.Equal("Output (2 lines)", CodebaseOutput.OutputLabel("a\nb"));
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public Task ProjectFinder_SearchPanelChangesPanelAndQuickOpenPaletteWork() =>
        HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var question = SampleQuestion();
                var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, app.Runner);
                var model = new PracticeModel(question.Dossier, CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, codebase: session);

                var pane = new BuildCodePane(model, null, app, model.Codebase);
                var win = HeadlessFixture.Mount(pane, width: 960, height: 700);
                try
                {
                    ForceLayout(win, pane, 960, 700);

                    // Switch to Search column & execute search
                    model.Finder.Query = "transfer";
                    model.Finder.Column = ProjectFinder.ColumnType.Search;
                    await model.SearchProject();
                    ForceLayout(win, pane, 960, 700);
                    Assert.NotNull(pane.GetVisualDescendants().OfType<ProjectSearchPanel>().FirstOrDefault());
                    Assert.Contains(AllText(pane), t => t.Text == "ledger.py");

                    // Modify a file and switch to Changes column
                    model.CreateFile("utils.py", null);
                    model.Finder.Column = ProjectFinder.ColumnType.Changes;
                    ForceLayout(win, pane, 960, 700);
                    Assert.NotNull(pane.GetVisualDescendants().OfType<ProjectChangesPanel>().FirstOrDefault());
                    Assert.Contains(AllText(pane), t => t.Text == "utils.py");

                    // Quick open palette
                    model.ShowQuickOpen();
                    ForceLayout(win, pane, 960, 700);
                    Assert.NotNull(pane.GetVisualDescendants().OfType<QuickOpenPalette>().FirstOrDefault());
                    Assert.Contains(AllText(pane), t => t.Text == "store.py");
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });

    [Fact]
    public void CodebaseSideChrome_StripAndMiniTileRenderCleanly()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var question = SampleQuestion();
                var session = new CodebaseSession(question, CodebaseFormat.InheritedProject, CodeLanguage.Python, app.Runner, assistant: FakeAssistant());
                var model = new PracticeModel(question.Dossier, CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, codebase: session);

                var strip = new CodebaseSideStrip(model, model.Codebase!, app, () => { });
                var tile = new MiniAssistantTile(model, model.Codebase!, () => { });
                var host = Ui.Column(8, tile, strip);
                var win = HeadlessFixture.Mount(host, width: 320, height: 600);
                try
                {
                    ForceLayout(win, host, 320, 600);
                    Assert.Contains(AllText(tile), t => t.Text == "Assistant");
                    Assert.Contains(AllText(strip), t => t.Text == "Ready");
                    Assert.Contains("not runs or test results", CodebaseAssistantPanel.SightLine(null));
                    Assert.Contains("can't edit them", CodebaseAssistantPanel.RightsLine(CodebaseFormat.InheritedProject));
                    Assert.Equal("You ran the tests · 3 of 3 passed", new TranscriptEvent("[ran the tests: 3/3 passed]").Text);
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }
}
