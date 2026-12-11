using System.Text.Json;
using Avalonia.Input;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class EditorBoardControllerTests : IDisposable
{
    private readonly string tempDir;

    public EditorBoardControllerTests()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t1-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static EditorConfiguration SampleEditorConfig() => new(
        "def two_sum(nums, target):\n    pass\n",
        CodeLanguage.Python,
        new EditorSettings())
    {
        AppIsDark = false,
        Accent = ColorTheme.Default.EditorAccent,
    };

    private static BoardConfiguration SampleBoardConfig(string? scene = null) => new()
    {
        Scene = scene,
        AppIsDark = false,
        ColorTheme = ColorTheme.Default,
    };

    [Fact]
    public void EditorController_HandlesReadyChangeCursorRunAndRoomKeyMessages()
    {
        HeadlessFixture.OnUi(() =>
        {
            var controller = new EditorController(SampleEditorConfig());
            try
            {
                var events = new List<EditorController.Event>();
                var keys = new List<(Key Key, KeyModifiers Modifiers)>();
                var readySignals = 0;
                controller.OnEvent = e => events.Add(e);
                controller.RoomKey += (k, m) => keys.Add((k, m));
                controller.ReadyChanged += () => readySignals++;

                controller.HandleBridgeMessage("opengrind", JsonDocument.Parse("""{"type":"ready"}""").RootElement);
                Assert.True(controller.IsReady);
                Assert.True(readySignals >= 1);

                controller.HandleBridgeMessage("opengrind", JsonDocument.Parse("""{"type":"change","code":"x = 1","version":0}""").RootElement);
                controller.HandleBridgeMessage("opengrind", JsonDocument.Parse("""{"type":"cursor","line":3,"column":7}""").RootElement);
                controller.HandleBridgeMessage("opengrind", JsonDocument.Parse("""{"type":"run","code":"x = 1","version":0}""").RootElement);
                controller.HandleBridgeMessage("opengrindRoomKey", JsonDocument.Parse("\"KeyP\"").RootElement);

                Assert.Contains(events, e => e is EditorController.Event.Change { Code: "x = 1" });
                Assert.Contains(events, e => e is EditorController.Event.Cursor { Line: 3, Column: 7 });
                Assert.Contains(events, e => e is EditorController.Event.Run { Code: "x = 1" });
                Assert.Equal(new EditorCaret.At(3, 7), controller.Caret);
                Assert.Contains(keys, k => k.Key == Key.P && k.Modifiers.HasFlag(KeyModifiers.Control));
            }
            finally { controller.TearDown(); }
        });
    }

    [Fact]
    public void EditorController_BuildsDocumentStartScriptWithShimConfigKeysAndMonoFace()
    {
        var config = SampleEditorConfig();
        var script = EditorController.BuildInitScript(config);
        Assert.Contains("window.webkit", script);
        Assert.Contains("window.opengrindConfig", script);
        Assert.Contains("opengrindRoomKey", script);
    }

    [Fact]
    public void BoardController_HandlesReadyChangeSnapshotAndOpenGrindReply()
    {
        HeadlessFixture.OnUi(() =>
        {
            var controller = new BoardController(SampleBoardConfig());
            try
            {
                var snapshots = new List<BoardController.Event.Snapshot>();
                controller.OnEvent = e => { if (e is BoardController.Event.Snapshot s) snapshots.Add(s); };

                controller.Handle(new BoardMessage.Ready());
                Assert.True(controller.IsReady);

                controller.Handle(new BoardMessage.Change("""{"elements":[{"id":"a"}]}""", 1));
                Assert.True(controller.HasDrawn);
                Assert.Equal(1, controller.ElementCount);
                Assert.Equal("""{"elements":[{"id":"a"}]}""", controller.LatestScene);

                var replyTask = controller.RegisterPendingReply("r1");
                controller.HandleBridgeMessage("opengrindReply", JsonDocument.Parse("""{"id":"r1","value":{"ok":true}}""").RootElement);
                Assert.True(replyTask.IsCompletedSuccessfully);
                Assert.True(replyTask.Result?.GetProperty("ok").GetBoolean());

                var pendingBeforeTearDown = controller.RegisterPendingReply("r2");
                controller.TearDown();
                Assert.True(pendingBeforeTearDown.IsCompletedSuccessfully);
                Assert.Null(pendingBeforeTearDown.Result);
            }
            finally { controller.TearDown(); }
        });
    }

    [Fact]
    public void BoardController_ZoomScriptUsesCtrlModifierOnLinux()
    {
        var zoomIn = BoardZoom.ZoomIn.Script(commandKey: false);
        Assert.Contains("ctrlKey: true", zoomIn);
        Assert.Contains("Equal", zoomIn);
    }

    [Fact]
    public void AppModel_EnterPracticeUpdatesCanStartSomethingNewAndSupportsRoomLeave()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            Assert.True(app.CanStartSomethingNew);

            var problem = new ProblemDossier(
                id: "two-sum",
                title: "Two Sum",
                difficulty: Difficulty.Easy,
                topics: ["arrays/hash"],
                statement: "Find two numbers.",
                examples: [new Example("nums = [2,7], target = 9", "[0,1]")],
                constraints: ["2 <= nums.length"],
                signature: new Signature.Function(new FunctionSignature("two_sum", [], new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
                clarifications: [],
                solutionLadder: [],
                wrongApproaches: [],
                hints: [new Hint(1, "stuck", "Use a hash map.")],
                tests: [],
                followUps: [],
                timePlan: TimePlan.Standard45,
                rubric: [],
                neverReveal: [],
                vocabulary: [],
                interviewerNotes: "",
                provenance: "test fixture");

            app.EnterPractice(problem, CodeLanguage.Python, isRandom: false);
            Assert.NotNull(app.Practice);
            Assert.False(app.CanStartSomethingNew);
            Assert.Same(app.Practice, app.LeavableRoom);

            app.LeavePractice();
            Assert.Null(app.Practice);
            Assert.True(app.CanStartSomethingNew);
        });
    }

    [Fact]
    public void SamOrb_MapsInterviewerStateToMoodAndRendersFlatGradientPlaceholder()
    {
        Assert.Equal(SamOrb.MoodType.Hearing, SamOrb.MoodOf(InterviewerState.Listening, candidateSpeaking: true));
        Assert.Equal(SamOrb.MoodType.Speaking, SamOrb.MoodOf(InterviewerState.Speaking, candidateSpeaking: false));
        Assert.Equal(SamOrb.MoodType.Thinking, SamOrb.MoodOf(InterviewerState.Thinking, candidateSpeaking: false));

        HeadlessFixture.OnUi(() =>
        {
            var orb = new SamOrb(SamOrb.MoodType.Thinking, size: 48);
            var window = HeadlessFixture.Mount(orb, width: 120, height: 120);
            try
            {
                orb.SetMood(SamOrb.MoodType.Speaking);
                orb.SetLevel(0.6);
                orb.UpdateLayout();
                Assert.True(orb.Bounds.Width > 0);
            }
            finally { window.Close(); }
        });
    }
}
