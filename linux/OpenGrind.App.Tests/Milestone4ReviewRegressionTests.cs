using System.Reflection;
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
public sealed class Milestone4ReviewRegressionTests : IDisposable
{
    private readonly string tempDir;

    public Milestone4ReviewRegressionTests(HeadlessFixture _)
    {
        tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"og-m4-rev-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static ProblemDossier MakeDossier() => new(
        id: "two-sum",
        title: "Two Sum",
        difficulty: Difficulty.Easy,
        topics: ["arrays/hash"],
        statement: "Solve the problem.",
        examples: [new Example("nums = [2, 7, 11, 15], target = 9", "[0, 1]")],
        constraints: ["2 <= nums.length <= 10^4"],
        signature: new Signature.Function(new FunctionSignature(
            "two_sum",
            [new Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())), new Param("target", new OpenGrind.Core.ValueType.Int())],
            new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
        clarifications: [],
        solutionLadder: [new SolutionStep("s1", "Hash map", "Store seen complements.", "O(n)", "O(n)", true, "One-pass lookup.", "def two_sum(nums, target):\n    return [0, 1]\n", [])],
        wrongApproaches: [],
        hints: [new Hint(1, "stuck", "Track seen numbers in a hash map.")],
        tests: [new TestCase("ex1", [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)], new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]), TestCase.CategoryType.Basic, visible: true)],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test");

    private async Task<(AppModel App, InterviewSession Session, InterviewModel Model)> StartModelAsync(bool startSession = true, TalkKey? talkKey = null)
    {
        var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
        var setup = new InterviewSetup(
            MakeDossier(),
            language: CodeLanguage.Python,
            durationMinutes: 45,
            strictness: Strictness.Standard,
            mode: IOMode.Text,
            isRandom: false,
            interviewerName: "Sam",
            candidateName: null,
            kind: SessionKind.Interview);
        var services = app.LiveServices(setup);
        var session = new InterviewSession(setup, app.Settings, services);
        await session.Prepare();
        if (startSession) await session.Start();
        var initialState = session.State;
        if (talkKey is { } key) initialState = initialState with { TalkKey = key };
        var model = new InterviewModel(session, initialState, app.Settings, isDemo: true, app.Store);
        return (app, session, model);
    }

    private static void SetSnapshot(InterviewModel model, EngineSnapshot snap)
    {
        typeof(InterviewModel).GetProperty(nameof(InterviewModel.Snapshot), BindingFlags.Public | BindingFlags.Instance)!
            .GetSetMethod(nonPublic: true)!
            .Invoke(model, [snap]);
    }

    private static void SetState(InterviewModel model, SessionState state)
    {
        typeof(InterviewModel).GetProperty(nameof(InterviewModel.State), BindingFlags.Public | BindingFlags.Instance)!
            .GetSetMethod(nonPublic: true)!
            .Invoke(model, [state]);
    }

    [Fact]
    public async Task ControlDock_PreservesHoldToTalkControl_AcrossMicrophoneLevelUpdates()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, _, model) = await StartModelAsync(talkKey: TalkKey.RightOption);
                try
                {
                    model.PreviewMode = IOMode.Voice;
                    SetState(model, model.State with { TalkKey = TalkKey.RightOption });
                    SetSnapshot(model, model.Snapshot with { InputLevel = 0.1f });

                    var dock = new ControlDock(model);
                    var win = HeadlessFixture.Mount(dock, width: 900, height: 200);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        SetState(model, model.State with { TalkKey = TalkKey.RightOption });
                        Dispatcher.UIThread.RunJobs();
                        var holdBefore = dock.GetVisualDescendants().OfType<HoldToTalkControl>().Single();
                        var muteBefore = dock.GetVisualDescendants().OfType<PlainButton>().First();

                        SetSnapshot(model, model.Snapshot with { InputLevel = 0.85f });
                        Dispatcher.UIThread.RunJobs();

                        var holdAfter = dock.GetVisualDescendants().OfType<HoldToTalkControl>().Single();
                        var muteAfter = dock.GetVisualDescendants().OfType<PlainButton>().First();

                        Assert.Same(holdBefore, holdAfter);
                        Assert.Same(muteBefore, muteAfter);

                        var bars = dock.GetVisualDescendants().OfType<Rectangle>().Where(r => Math.Abs(r.Width - 3.0) < 0.01).ToList();
                        Assert.Equal(10, bars.Count);
                        Assert.True(bars[5].Height > 4.0, "Expected meter bar 5 to be lit after level increased to 0.85.");
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task ControlDock_CtrlEnterInReplyBox_DoesNotSubmitReply_AndBubblesToRunTests()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, _, model) = await StartModelAsync();
                try
                {
                    var room = new InterviewRoomView(model, app);
                    var win = HeadlessFixture.Mount(room, width: 1280, height: 820);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        var replyBox = room.GetVisualDescendants().OfType<ControlDock>().Single()
                            .GetVisualDescendants().OfType<TextBox>().Single();
                        replyBox.Text = "My unfinished thought";
                        model.Draft = "My unfinished thought";
                        replyBox.Focus();

                        model.CodeSource = () => Task.FromResult<string?>("def two_sum(nums, target):\n    return [0, 1]\n");
                        replyBox.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.Enter,
                            KeyModifiers = KeyModifiers.Control,
                            Source = replyBox,
                        });
                        Dispatcher.UIThread.RunJobs();

                        Assert.Equal("My unfinished thought", model.Draft);
                        Assert.Equal(1, model.RunRequests);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task InterviewRoomView_WindowScopedShortcuts_WorkWithoutChildFocus_AndRespectIsSheetUp()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, _, model) = await StartModelAsync();
                try
                {
                    var room = new InterviewRoomView(model, app);
                    var win = HeadlessFixture.Mount(room, width: 1280, height: 820);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        Assert.False(model.ShowDebugDrawer);

                        win.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.D,
                            KeyModifiers = KeyModifiers.Control | KeyModifiers.Shift,
                            Source = win,
                        });
                        Dispatcher.UIThread.RunJobs();
                        Assert.True(model.ShowDebugDrawer);

                        app.IsSignInPresented = true;
                        Assert.True(app.IsSheetUp);
                        win.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.D,
                            KeyModifiers = KeyModifiers.Control | KeyModifiers.Shift,
                            Source = win,
                        });
                        Dispatcher.UIThread.RunJobs();
                        Assert.True(model.ShowDebugDrawer, "Room shortcuts must not fire while app.IsSheetUp is true.");
                        app.IsSignInPresented = false;
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task ControlDock_ReplyBox_ReEnablesWhenSessionBecomesLive()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, session, model) = await StartModelAsync(startSession: false);
                try
                {
                    Assert.False(model.IsLive);

                    var dock = new ControlDock(model);
                    var win = HeadlessFixture.Mount(dock, width: 900, height: 200);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        var box = dock.GetVisualDescendants().OfType<TextBox>().Single();
                        Assert.False(box.IsEffectivelyEnabled);

                        await session.Start();
                        for (var i = 0; i < 40 && !model.IsLive; i++)
                        {
                            await Task.Delay(10);
                            Dispatcher.UIThread.RunJobs();
                        }
                        Assert.True(model.IsLive);
                        Dispatcher.UIThread.RunJobs();
                        Assert.True(box.IsEffectivelyEnabled, "Reply TextBox should re-enable once the session becomes live.");
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task BuildRoundFileTabs_ClearsRefusedOnEscape_AndCancelsAddWhenReadOnly()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, _, model) = await StartModelAsync();
                try
                {
                    model.BuildFiles = new BuildFiles(
                        new BuildProject(
                            CodeLanguage.Python,
                            new Dictionary<string, string>
                            {
                                ["limiter.py"] = "class Limiter:\n    pass\n",
                                ["helper.py"] = "def helper():\n    return 1\n",
                            },
                            "limiter.py"));
                    var tabs = new BuildRoundFileTabs(model);
                    var win = HeadlessFixture.Mount(tabs, width: 900, height: 80);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        var plus = tabs.GetVisualDescendants().OfType<IconButton>().Single();
                        plus.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Dispatcher.UIThread.RunJobs();

                        var addField = tabs.GetVisualDescendants().OfType<PromptedField>().Single();
                        addField.Box.Text = "";
                        addField.Box.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.Enter,
                            Source = addField.Box,
                        });
                        Dispatcher.UIThread.RunJobs();
                        Assert.Contains(tabs.GetVisualDescendants().OfType<TextBlock>(), t => !string.IsNullOrEmpty(t.Text) && t.Foreground == Palette.Negative);

                        addField.Box.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.Escape,
                            Source = addField.Box,
                        });
                        Dispatcher.UIThread.RunJobs();
                        Assert.DoesNotContain(tabs.GetVisualDescendants().OfType<TextBlock>(), t => !string.IsNullOrEmpty(t.Text) && t.Foreground == Palette.Negative);
                        Assert.Empty(tabs.GetVisualDescendants().OfType<PromptedField>());

                        tabs.GetVisualDescendants().OfType<IconButton>().Single()
                            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Dispatcher.UIThread.RunJobs();
                        Assert.Single(tabs.GetVisualDescendants().OfType<PromptedField>());

                        model.SolutionShown = CodeLanguage.Python;
                        Dispatcher.UIThread.RunJobs();
                        Assert.Empty(tabs.GetVisualDescendants().OfType<PromptedField>());
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task InterviewRoomView_EscapeClosesEndConfirmation_AndConfirmationIs300Dips()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, _, model) = await StartModelAsync();
                try
                {
                    var room = new InterviewRoomView(model, app);
                    var win = HeadlessFixture.Mount(room, width: 1280, height: 820);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        model.IsConfirmingEnd = true;
                        Dispatcher.UIThread.RunJobs();
                        room.UpdateLayout();

                        var confirmation = room.GetVisualDescendants().OfType<EndConfirmation>().Single();
                        Assert.Equal(300, confirmation.Bounds.Width, precision: 1);

                        win.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.Escape,
                            Source = win,
                        });
                        Dispatcher.UIThread.RunJobs();
                        Assert.False(model.IsConfirmingEnd);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task SamOrb_StillDisposesAndRebuildsCleanly_AcrossDetachAndMoodChanges()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var orb = new SamOrb(SamOrb.MoodType.Idle, 36, showsAura: false, animated: false);
            var win = HeadlessFixture.Mount(orb, width: 200, height: 200);
            try
            {
                Dispatcher.UIThread.RunJobs();
                var img = orb.GetVisualDescendants().OfType<Image>().Single();
                var first = img.Source;
                Assert.NotNull(first);

                orb.SetMood(SamOrb.MoodType.Thinking);
                var second = img.Source;
                Assert.NotNull(second);
                Assert.NotSame(first, second);

                win.Content = null;
                Dispatcher.UIThread.RunJobs();
                Assert.Null(img.Source);

                win.Content = orb;
                Dispatcher.UIThread.RunJobs();
                Assert.NotNull(img.Source);
            }
            finally { win.Close(); }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task DebugDrawer_SelectedTabSetter_UpdatesChoiceTrackSelection()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, _, model) = await StartModelAsync();
                try
                {
                    var drawer = new DebugDrawer(model);
                    var win = HeadlessFixture.Mount(drawer, width: 1000, height: 400);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        drawer.SelectedTab = DebugDrawer.Tab.Usage;
                        Dispatcher.UIThread.RunJobs();
                        var track = drawer.GetVisualDescendants().OfType<ChoiceTrack>().Single();
                        Assert.Equal(DebugDrawer.Tab.Usage, track.Selection);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }

    [Fact]
    public async Task InterviewRoomView_AskToLeave_CancelsLeaveWhenSheetHostIsNull()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, _, model) = await StartModelAsync();
                try
                {
                    app.SheetHost = null;
                    app.EnterRoom(model);
                    var room = new InterviewRoomView(model, app);
                    var win = HeadlessFixture.Mount(room, width: 1280, height: 820);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        app.RoomLeave = new RoomLeaveWords("Leave?", "Message", "Leave", "Stay");
                        Dispatcher.UIThread.RunJobs();
                        Assert.Null(app.RoomLeave);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
        });
    }
}
