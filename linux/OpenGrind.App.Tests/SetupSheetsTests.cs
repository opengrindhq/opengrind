using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SetupSheetsTests : IDisposable
{
    private readonly string tempDir;

    public SetupSheetsTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t3-{Guid.NewGuid():N}");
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

    [Fact]
    public void StartSheet_RendersQuestionOptions_SwitchesSessionKinds_AndCancelsCleanly()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var entry = app.Entry("two-sum")!;
            app.ShowStartSheet(entry, SessionKind.Practice);
            Assert.NotNull(app.Setup);
            var sheet = new StartSheet(app.Setup!, app);
            var window = HeadlessFixture.Mount(sheet, width: StartSheet.SheetWidth, height: 760);
            try
            {
                ForceLayout(window, sheet, StartSheet.SheetWidth, 760);
                var practiceTexts = sheet.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Two Sum", practiceTexts);
                Assert.Contains("Language", practiceTexts);
                Assert.DoesNotContain("Length", practiceTexts);

                app.Setup!.Kind = SessionKind.Interview;
                ForceLayout(window, sheet, StartSheet.SheetWidth, 760);
                var interviewTexts = sheet.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Length", interviewTexts);
                Assert.Contains("Interviewer", interviewTexts);
                Assert.Contains("Talk", interviewTexts);

                sheet.Cancel();
                Assert.Null(app.Setup);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void StartSheet_OpensDossierInspectorInPlace_AndReturnsOnCancel()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var entry = app.Entry("two-sum")!;
            app.ShowStartSheet(entry, SessionKind.Interview);
            var setup = app.Setup!;
            var sheet = new StartSheet(setup, app);
            var window = HeadlessFixture.Mount(sheet, width: 820, height: 740);
            try
            {
                ForceLayout(window, sheet, 820, 740);
                var dossier = new ProblemDossier(
                    id: "two-sum",
                    title: "Two Sum",
                    difficulty: Difficulty.Easy,
                    topics: ["arrays/hash"],
                    statement: "Return indices of the two numbers.",
                    examples: [new Example("nums = [2,7], target = 9", "[0,1]")],
                    constraints: ["2 <= nums.length"],
                    signature: new Signature.Function(new FunctionSignature("two_sum", [], new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
                    clarifications: [new Clarification("Always one answer?", "Yes.", true)],
                    solutionLadder: [new SolutionStep("s1", "Hash map", "Store seen values.", "O(n)", "O(n)", true, "Complement lookup.", "def two_sum(): pass", [])],
                    wrongApproaches: [],
                    hints: [new Hint(1, "stuck", "Use a dictionary.")],
                    tests: [],
                    followUps: [],
                    timePlan: TimePlan.Standard45,
                    rubric: [],
                    neverReveal: ["hash map"],
                    vocabulary: ["complement"],
                    interviewerNotes: "Check edge cases.",
                    provenance: "test fixture");

                setup.InspectedDossier = dossier;
                ForceLayout(window, sheet, 820, 740);
                Assert.NotNull(sheet.GetVisualDescendants().OfType<DossierInspector>().FirstOrDefault());
                var texts = sheet.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Hash map", texts);
                Assert.Contains("Optimal", texts);

                sheet.Cancel();
                ForceLayout(window, sheet, 820, 740);
                Assert.Null(setup.InspectedDossier);
                Assert.Null(sheet.GetVisualDescendants().OfType<DossierInspector>().FirstOrDefault());
                Assert.NotNull(app.Setup);
            }
            finally
            {
                app.CloseStartSheet();
                window.Close();
            }
        });
    }

    [Fact]
    public void StartSheet_FormatsCodebaseAndBuildDescriptions_AndTestValuePreview()
    {
        Assert.Contains("Fix, build, then scale", StartSheet.About(CodebaseFormat.InheritedProject));
        Assert.Contains("stage by stage", StartSheet.About(BuildFormat.Implementation));
        Assert.Equal("5 min", DossierInspector.Minutes(5));
        Assert.Equal("2.5 min", DossierInspector.Minutes(2.5));

        var bigArray = new JSONValue.Array(Enumerable.Range(1, 20).Select(i => (JSONValue)new JSONValue.Int(i)).ToList());
        var preview = TestValuePreview.Text(bigArray);
        Assert.Contains("20 values", preview);
    }

    [Fact]
    public void PlanStartRows_And_HelpStartSheet_RenderCleanly()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var choice = new PlanOrKeyStartChoice(app);
            var usedUp = new PlanUsedUpStartLine(app);
            var entry = app.Entry("two-sum")!;
            var helpModel = new SetupModel(app, entry, isRandom: false, kind: SessionKind.Help);
            var helpSheet = new HelpStartSheet(helpModel, app);
            var stack = Ui.Column(12, choice, usedUp, helpSheet);
            var window = HeadlessFixture.Mount(stack, width: 700, height: 900);
            try
            {
                ForceLayout(window, stack, 700, 900);
                var texts = stack.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Use the OpenGrind plan", texts);
                Assert.Contains("Get help", texts);
                Assert.Contains("How to talk", texts);
            }
            finally
            {
                helpModel.Discard();
                window.Close();
            }
        });
    }

    [Fact]
    public void RootView_PresentsAndDismissesStartSheetInSheetLayer()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1200, height: 800);
            try
            {
                ForceLayout(window, root, 1200, 800);
                Assert.Null(root.StartSheetContent);

                var entry = app.Entry("two-sum")!;
                app.ShowStartSheet(entry, SessionKind.Practice);
                ForceLayout(window, root, 1200, 800);
                Assert.IsType<StartSheet>(root.StartSheetContent);

                app.CloseStartSheet();
                ForceLayout(window, root, 1200, 800);
                Assert.Null(root.StartSheetContent);
            }
            finally { window.Close(); }
        });
    }
}
