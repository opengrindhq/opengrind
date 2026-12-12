// Ported in part: the suites of mac/Tests/OpenGrindAppTests/BoardTests.swift that need only the board's own files (the page's messages and
// starting state, the controller's events, the panel's layout rules, the switch policy and the panel's state) and the two tests of "The
// interviewer draws" that use only the demo's scripts. Not ported: "Board in practice and the room" and the rest of "The interviewer draws",
// which need a practice or interview room (`PracticeModel`, `InterviewModel`), whose windows are the app's.
using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.App;
using OpenGrind.Core;

namespace OpenGrind.App.Tests;

public class BoardMessageTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3];
    private static string PngBase64 => Convert.ToBase64String(Png);

    private static BoardMessage? Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return BoardMessage.Of(document.RootElement);
    }

    private static string Snapshot(string extra = "", int width = 100, int height = 50, string count = "3") =>
        $$"""{"type":"snapshot","png":"{{PngBase64}}","width":{{width}},"height":{{height}},"elementCount":{{count}}{{extra}}}""";

    [Fact]
    public void ParsesEveryMessageTheBoardSends()
    {
        Assert.IsType<BoardMessage.Ready>(Parse("""{"type":"ready"}"""));
        Assert.IsType<BoardMessage.Activity>(Parse("""{"type":"activity"}"""));
        var change = Assert.IsType<BoardMessage.Change>(Parse("""{"type":"change","scene":"{\"type\":\"excalidraw\"}","elementCount":3}"""));
        Assert.Equal("{\"type\":\"excalidraw\"}", change.Scene);
        Assert.Equal(3, change.ElementCount);
        var snapshot = Assert.IsType<BoardMessage.Snapshot>(Parse($$"""{"type":"snapshot","png":"{{PngBase64}}","width":496,"height":336,"elementCount":1}"""));
        Assert.Equal(Png, snapshot.Picture.Png);
        Assert.Equal((496, 336, 1), (snapshot.Picture.Width, snapshot.Picture.Height, snapshot.Picture.ElementCount));
        var error = Assert.IsType<BoardMessage.Error>(Parse("""{"type":"error","message":"boom","source":"snapshot","line":0}"""));
        Assert.Equal(("boom", "snapshot", 0), (error.Message, error.Source, error.Line));
    }

    /// The page says whose change a picture shows; a page that doesn't say means the candidate's.
    [Fact]
    public void APictureSaysWhetherTheCandidateDrewIt()
    {
        Assert.True(Assert.IsType<BoardMessage.Snapshot>(Parse(Snapshot())).Picture.ByCandidate);
        Assert.False(Assert.IsType<BoardMessage.Snapshot>(Parse(Snapshot(""","byCandidate":false"""))).Picture.ByCandidate);
    }

    /// The page counts the marks that aren't the interviewer's; a page from before it did leaves it unsaid.
    [Fact]
    public void APictureSaysHowManyMarksAreTheCandidates()
    {
        int? Candidate(string extra) => Assert.IsType<BoardMessage.Snapshot>(Parse(Snapshot(extra))).Picture.CandidateElements;
        Assert.Null(Candidate(""));
        Assert.Equal(0, Candidate(""","candidateElements":0"""));
        Assert.Equal(2, Candidate(""","candidateElements":2"""));
        // More of theirs than there are marks is no count.
        Assert.Null(Candidate(""","candidateElements":4"""));
        Assert.Null(Candidate(""","candidateElements":-1"""));
    }

    [Fact]
    public void AClearedBoardsPictureHasNoElements()
    {
        var message = Parse($$"""{"type":"snapshot","png":"{{PngBase64}}","width":320,"height":180,"elementCount":0}""");
        Assert.True(Assert.IsType<BoardMessage.Snapshot>(message).Picture.IsEmpty);
    }

    [Fact]
    public void RejectsMalformedMessagesRatherThanGuessing()
    {
        Assert.NotNull(Parse(Snapshot()));
        Assert.Null(Parse("""{"type":"snapshot","png":"not base64!","width":100,"height":50,"elementCount":1}"""));
        Assert.Null(Parse("""{"type":"snapshot","png":"","width":100,"height":50,"elementCount":1}"""));
        // The models are promised at most 1200 on the long edge.
        Assert.Null(Parse(Snapshot(width: 1201)));
        Assert.Null(Parse(Snapshot(height: 0)));
        Assert.Null(Parse($$"""{"type":"snapshot","png":"{{PngBase64}}","width":100,"height":50}"""));
        Assert.Null(Parse("""{"type":"change","scene":"{}"}"""));
        Assert.Null(Parse("""{"type":"draw"}"""));
        Assert.Null(Parse("\"ready\""));
    }

    [Fact]
    public void TheStartingStateIsInjectedAsJSON()
    {
        var configuration = new BoardConfiguration { Scene = "{\"elements\":[]}", AppIsDark = true, BottomInset = 84, Hint = BoardHint.Interview("Sam") };
        var source = configuration.UserScriptSource;
        const string prefix = "window.opengrindConfig = ";
        Assert.StartsWith(prefix, source);
        var json = source[prefix.Length..^1];
        var obj = JsonNode.Parse(json)!.AsObject();
        Assert.Equal("dark", (string?)obj["theme"]);
        Assert.Equal("{\"elements\":[]}", (string?)obj["scene"]);
        Assert.Equal(84, (double?)obj["bottomInset"]);
        Assert.Contains("Sam sees the board", (string?)obj["hint"]!["detail"]);
        Assert.DoesNotContain("\"scene\"", new BoardConfiguration().UserScriptSource);
        var still = JsonNode.Parse((configuration with { ReduceMotion = true }).UserScriptSource[prefix.Length..^1])!.AsObject();
        Assert.True((bool?)still["reduceMotion"], "the app's Reduce animations reaches the board");
        // The accent goes in for both appearances.
        Assert.NotNull(obj["accent"]!["light"]!["accent"]);
        Assert.NotNull(obj["accent"]!["dark"]!["stroke"]);
    }

    [Fact]
    public void TheDemoSceneIsAValidScene()
    {
        var obj = JsonNode.Parse(DemoBoard.Scene)!.AsObject();
        Assert.Equal("excalidraw", (string?)obj["type"]);
        var elements = obj["elements"]!.AsArray();
        Assert.True(elements.Count > 20);
        Assert.Equal(elements.Count, elements.Select(e => (string?)e!["id"]).Distinct().Count());
    }
}

public class BoardControllerTests
{
    [Fact]
    public void APictureGoesOutWithTheSceneItDraws()
    {
        var board = new BoardController(new BoardConfiguration());
        var events = new List<BoardController.Event>();
        board.OnEvent = events.Add;
        Assert.False(board.HasDrawn);
        board.Handle(new BoardMessage.Activity());
        board.Handle(new BoardMessage.Change("scene-1", 2));
        var snapshot = new BoardSnapshot([1], 10, 10, 2);
        board.Handle(new BoardMessage.Snapshot(snapshot));
        Assert.Equal(2, events.Count);
        Assert.IsType<BoardController.Event.Activity>(events[0]);
        var picture = Assert.IsType<BoardController.Event.Snapshot>(events[1]);
        Assert.Same(snapshot, picture.Picture);
        Assert.Equal("scene-1", picture.Scene);
        Assert.True(board.HasDrawn && ReferenceEquals(board.LastSnapshot, snapshot) && board.ElementCount == 2);
        // A change alone is the app's copy of the scene, not an event for the session.
        board.Handle(new BoardMessage.Change("scene-2", 3));
        Assert.True(events.Count == 2 && board.LatestScene == "scene-2");
        board.TearDown();
    }

    [Fact]
    public void AStartingSceneIsKnownButIsntDrawing()
    {
        var board = new BoardController(new BoardConfiguration { Scene = DemoBoard.Scene });
        Assert.Equal(DemoBoard.Scene, board.LatestScene);
        Assert.False(board.HasDrawn);
        board.TearDown();
    }

    /// Calls made before the page said ready wait for it, and run in order once it does.
    [Fact]
    public async Task ACallWaitsForThePageAndAnswersNothingWithoutOne()
    {
        var board = new BoardController(new BoardConfiguration());
        Assert.False(board.IsReady);
        Assert.Equal("not ready", await board.PageState());
        Assert.Null(await board.CurrentSnapshot());
        board.Load("{\"elements\":[]}");
        Assert.Equal("{\"elements\":[]}", board.LatestScene);
        Assert.False(board.HasDrawn, "a loaded scene isn't drawing");
        board.Adopt("{\"elements\":[{}]}");
        Assert.True(board.HasDrawn, "a drawing handed over is the board's own work");
        board.TearDown();
    }

    [Fact]
    public async Task TheBoardTakesTheKeyboardOnceThePageIsReady()
    {
        var board = new BoardController(new BoardConfiguration());
        var focusing = board.FocusWhenReady();
        await Task.Delay(100, TestContext.Current.CancellationToken);
        Assert.False(focusing.IsCompleted, "nothing is asked of a page that isn't ready");
        board.Handle(new BoardMessage.Ready());
        await focusing.WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
        board.TearDown();
    }

    /// A room whose board nobody showed closes with calls still waiting for its page (the open, a reply heard): they are let go, not left suspended.
    [Fact]
    public async Task ACallWaitingForAPageThatNeverStartedIsLetGoWhenTheRoomCloses()
    {
        var board = new BoardController(new BoardConfiguration());
        board.Apply(appIsDark: true);
        board.SetBottomInset(40);
        var waiting = board.EngineCall(new BoardRequest.OpType.ReportCase(), startsPage: false);
        await Task.Delay(100, TestContext.Current.CancellationToken);
        Assert.False(waiting.IsCompleted, "no page, so no answer yet");
        board.TearDown();
        Assert.Null(await waiting.WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken));
        Assert.Null(await board.EngineCall(new BoardRequest.OpType.ReportCase()).WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void BoardZoomSendsThePagesOwnKeys()
    {
        var zooms = Enum.GetValues<BoardZoom>();
        Assert.Equal(["=", "-", "0"], zooms.Select(z => z.Key().Key));
        Assert.Equal(["Equal", "Minus", "Digit0"], zooms.Select(z => z.Key().Code));
        foreach (var zoom in zooms)
        {
            var mac = zoom.Script(commandKey: true);
            Assert.True(mac.Contains("'keydown'") && mac.Contains("metaKey: true") && !mac.Contains("ctrlKey"));
            Assert.True(mac.Contains($"key: '{zoom.Key().Key}'") && mac.Contains($"code: '{zoom.Key().Code}'"));
            var windows = zoom.Script(commandKey: false);
            Assert.True(windows.Contains("ctrlKey: true") && !windows.Contains("metaKey"));
        }
    }

    /// The bundle both apps load is one copy, in `shared/web/board`.
    [Fact]
    public void TheBundledPageIsThere()
    {
        var folder = System.IO.Path.GetFullPath(System.IO.Path.Combine(Where(), "../../shared/web/board"));
        Assert.True(File.Exists(System.IO.Path.Combine(folder, "index.html")));
        foreach (var file in new[] { "board.js", "board.css", "fonts/Excalifont" })
            Assert.True(File.Exists(System.IO.Path.Combine(folder, file)) || Directory.Exists(System.IO.Path.Combine(folder, file)), $"{file} ships next to the page");
    }

    private static string Where([System.Runtime.CompilerServices.CallerFilePath] string path = "") => System.IO.Path.GetDirectoryName(path)!;
}

public class EditorPanelLayoutTests
{
    private static readonly PanelSize Panel = new(1000, 800);

    [Fact]
    public void SideBySideFallsBackToStackedWhenNarrowWithoutLosingTheSetting()
    {
        Assert.True(PanelArrangement.Next(PanelPane.Code) == PanelPane.Board && PanelArrangement.Next(PanelPane.Board) == PanelPane.Code);
        Assert.True(PanelArrangement.Previous(PanelPane.Code) == PanelPane.Board && PanelArrangement.Previous(PanelPane.Board) == PanelPane.Code);
        Assert.Equal(PanelLayout.SideBySide, PanelArrangement.Effective(PanelLayout.SideBySide, 1000));
        Assert.Equal(PanelLayout.SideBySide, PanelArrangement.Effective(PanelLayout.SideBySide, 900));
        Assert.Equal(PanelLayout.Stacked, PanelArrangement.Effective(PanelLayout.SideBySide, 899));
        // The 1512 pt window with both side panels: the editor column is 744.
        Assert.Equal(PanelLayout.Stacked, PanelArrangement.Effective(PanelLayout.SideBySide, 744));
        Assert.Equal(PanelLayout.Stacked, PanelArrangement.Effective(PanelLayout.Stacked, 300));
        Assert.Equal(PanelLayout.Tabs, PanelArrangement.Effective(PanelLayout.Tabs, 300));
    }

    [Fact]
    public void TheRememberedLayoutSurvivesANarrowPanel()
    {
        var raw = PanelLayout.SideBySide.RawValue;
        var stored = PanelLayoutExtensions.FromRawValue(raw)!.Value;
        Assert.Equal(PanelLayout.SideBySide, stored);
        Assert.Equal(PanelLayout.Stacked, PanelArrangement.Effective(stored, 700));
        // Drawing it stacked doesn't change what was chosen, and it comes back once there's room.
        Assert.Equal(PanelLayout.SideBySide, PanelLayoutExtensions.FromRawValue(raw));
        Assert.Equal(PanelLayout.SideBySide, PanelArrangement.Effective(stored, 1100));
        Assert.Null(PanelLayoutExtensions.FromRawValue("diagonal"));
        Assert.All(Enum.GetValues<PanelLayout>(), l => Assert.Equal(l, PanelLayoutExtensions.FromRawValue(l.RawValue)));
    }

    [Fact]
    public void ALessonsCodeStepIsSideBySideUnlessALayoutWasChosen()
    {
        Assert.Equal(PanelLayout.Tabs, PanelArrangement.InForce(null, false, 1000));   // never chosen: tabs
        Assert.Equal(PanelLayout.SideBySide, PanelArrangement.InForce(null, true, 1000));   // the code step, wide enough
        Assert.Equal(PanelLayout.SideBySide, PanelArrangement.InForce(null, true, 900));
        Assert.Equal(PanelLayout.Tabs, PanelArrangement.InForce(null, true, 899));   // too narrow: the code alone, not stacked
        Assert.All(Enum.GetValues<PanelLayout>(), chosen => Assert.Equal(chosen, PanelArrangement.InForce(chosen, true, 1000)));   // a choice is kept
    }

    [Fact]
    public void LayoutsCycleInOrder()
    {
        Assert.Equal(PanelLayout.Stacked, PanelLayout.Tabs.Next);
        Assert.Equal(PanelLayout.SideBySide, PanelLayout.Stacked.Next);
        Assert.Equal(PanelLayout.Tabs, PanelLayout.SideBySide.Next);
    }

    [Fact]
    public void TabsShowOnePaneAndKeepTheOtherInPlace()
    {
        var code = PanelArrangement.Place(PanelLayout.Tabs, PanelPane.Code, false, 0.5, Panel);
        // Alone in the panel, a pane meets both corners; a strip under it has them.
        Assert.Equal(PanelCorners.BottomLeading | PanelCorners.BottomTrailing, PanelArrangement.Corners(code.Code, Panel, true));
        Assert.Equal(PanelCorners.None, PanelArrangement.Corners(code.Code, Panel, false));
        Assert.True(code.CodeVisible && !code.BoardVisible);
        // The hidden page keeps the panel's size, so showing it relayouts nothing.
        Assert.Equal(code.Board, code.Code);
        Assert.Null(code.Divider);
        var board = PanelArrangement.Place(PanelLayout.Tabs, PanelPane.Board, false, 0.5, Panel);
        Assert.True(!board.CodeVisible && board.BoardVisible && board.BoardAtBottom);
    }

    [Fact]
    public void StackedPutsTheBoardAboveByDefault()
    {
        var placement = PanelArrangement.Place(PanelLayout.Stacked, PanelPane.Code, EditorPanelDefaults.StackedBoardFirstDefault, 0.5, Panel);
        var upper = placement.Code.MinY < placement.Board.MinY ? placement.Code : placement.Board;
        var lower = placement.Code.MinY < placement.Board.MinY ? placement.Board : placement.Code;
        Assert.Equal(PanelCorners.None, PanelArrangement.Corners(upper, Panel, true));
        Assert.Equal(PanelCorners.BottomLeading | PanelCorners.BottomTrailing, PanelArrangement.Corners(lower, Panel, true));
        var wide = new PanelSize(1200, 700);
        var side = PanelArrangement.Place(PanelLayout.SideBySide, PanelPane.Code, false, 0.5, wide);
        var left = side.Code.MinX < side.Board.MinX ? side.Code : side.Board;
        var right = side.Code.MinX < side.Board.MinX ? side.Board : side.Code;
        Assert.Equal(PanelCorners.BottomLeading, PanelArrangement.Corners(left, wide, true));
        Assert.Equal(PanelCorners.BottomTrailing, PanelArrangement.Corners(right, wide, true));
        Assert.True(placement.CodeVisible && placement.BoardVisible);
        Assert.True(placement.Board.MinY == 0 && placement.Board.Height == 396);
        Assert.Equal(new PanelRect(0, 396, 1000, 8), placement.Divider);
        Assert.True(placement.Code.MinY == 404 && placement.Code.MaxY == 800);
        // The dock floats over the code, not the board.
        Assert.False(placement.BoardAtBottom);
        var swapped = PanelArrangement.Place(PanelLayout.Stacked, PanelPane.Code, false, 0.5, Panel);
        Assert.True(swapped.Code.MinY == 0 && swapped.BoardAtBottom);
    }

    [Fact]
    public void SideBySidePutsTheCodeOnTheLeftByDefault()
    {
        var placement = PanelArrangement.Place(PanelLayout.SideBySide, PanelPane.Board, EditorPanelDefaults.SideBoardFirstDefault, 0.5, Panel);
        Assert.True(placement.Code.MinX == 0 && placement.Code.Width == 496);
        Assert.True(placement.Board.MinX == 504 && placement.Board.MaxX == 1000);
        Assert.True(placement.BoardAtBottom);
    }

    [Fact]
    public void DividerDragsStopAtEachPanesMinimum()
    {
        // Side by side, code on the left: the code keeps 440, the board 420.
        var (codeMin, boardMin) = PanelArrangement.Minimums(PanelLayout.SideBySide, false);
        Assert.True(codeMin == PanelArrangement.CodeMinWidth && boardMin == PanelArrangement.BoardMinWidth);
        Assert.Equal(440, PanelArrangement.FirstLength(0.1, 1000, codeMin, boardMin));
        Assert.Equal(1000 - 8 - 420, PanelArrangement.FirstLength(0.9, 1000, codeMin, boardMin));
        var split = PanelArrangement.Split(300, 1000, codeMin, boardMin);
        Assert.Equal(440, PanelArrangement.FirstLength(split, 1000, codeMin, boardMin));
        // Stacked, both panes keep 180.
        Assert.Equal(180, PanelArrangement.FirstLength(0.05, 800, 180, 180));
        // Too short for both: shared in proportion, never negative.
        Assert.Equal(100, PanelArrangement.FirstLength(0.5, 208, 180, 180));
    }

    [Fact]
    public void ATabDraggedIntoTheOtherHalfSwaps()
    {
        var size = new PanelSize(1200, 800);
        // Side by side, code left (board second): the board's tab dragged to the left half swaps.
        Assert.True(EditorPanelSpace.CrossesToOtherHalf(PanelPane.Board, (200, 300), PanelLayout.SideBySide, false, size));
        Assert.False(EditorPanelSpace.CrossesToOtherHalf(PanelPane.Board, (900, 300), PanelLayout.SideBySide, false, size));
        Assert.True(EditorPanelSpace.CrossesToOtherHalf(PanelPane.Code, (900, 30), PanelLayout.SideBySide, false, size));
        // Stacked, board on top: the code's tab dragged up stays; the board's dragged down swaps.
        Assert.False(EditorPanelSpace.CrossesToOtherHalf(PanelPane.Code, (100, 600), PanelLayout.Stacked, true, size));
        Assert.True(EditorPanelSpace.CrossesToOtherHalf(PanelPane.Board, (100, 600), PanelLayout.Stacked, true, size));
    }
}

/// When the board is shown for the interviewer's drawing.
public class BoardSwitchPolicyTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 10, 0, 0, TimeSpan.Zero);

    private static BoardSwitchPolicy.Decision Decide(bool onScreen = false, bool codeStep = false, double? editedAgo = null, bool starter = false) =>
        BoardSwitchPolicy.Decide(onScreen, codeStep, editedAgo is { } ago ? Now.AddSeconds(-ago) : null, starter, Now);

    [Fact]
    public void TheCodeStepOnlyMentionsIt()
    {
        // The learner reads the code: no switch, and no wait for a pause either; side by side, the board is in view.
        Assert.IsType<BoardSwitchPolicy.Decision.Mention>(Decide(codeStep: true, starter: true));
        Assert.IsType<BoardSwitchPolicy.Decision.Mention>(Decide(codeStep: true, editedAgo: 60));
        Assert.IsType<BoardSwitchPolicy.Decision.Mention>(Decide(codeStep: true, editedAgo: 1));
        Assert.IsType<BoardSwitchPolicy.Decision.Stay>(Decide(onScreen: true, codeStep: true));
    }

    [Fact]
    public void ABoardOnScreenNeedsNothing()
    {
        Assert.IsType<BoardSwitchPolicy.Decision.Stay>(Decide(onScreen: true, editedAgo: 1));
        Assert.IsType<BoardSwitchPolicy.Decision.Stay>(Decide(onScreen: true));
    }

    [Fact]
    public void AnInterviewShowsItWhenTheCandidateIsntTyping()
    {
        // Nothing typed yet, only the starter code, a pause, and long after.
        Assert.IsType<BoardSwitchPolicy.Decision.ShowBoard>(Decide());
        Assert.IsType<BoardSwitchPolicy.Decision.ShowBoard>(Decide(editedAgo: 1, starter: true));
        Assert.IsType<BoardSwitchPolicy.Decision.ShowBoard>(Decide(editedAgo: BoardSwitchPolicy.Pause));
        Assert.IsType<BoardSwitchPolicy.Decision.ShowBoard>(Decide(editedAgo: 60));
    }

    [Fact]
    public void WhileTypingItWaitsForThePause()
    {
        Assert.Equal(new BoardSwitchPolicy.Decision.WaitUntil(Now.AddSeconds(BoardSwitchPolicy.Pause - 1)), Decide(editedAgo: 1));
        Assert.Equal(new BoardSwitchPolicy.Decision.WaitUntil(Now.AddSeconds(BoardSwitchPolicy.Pause)), Decide(editedAgo: 0));
    }

    [Fact]
    public void TheNumbers()
    {
        Assert.True(BoardSwitchPolicy.Pause == 4 && BoardSwitchPolicy.BackToCodeFor == 10);
    }

    [Fact]
    public void TheStateAroundIt()
    {
        var panel = new EditorPanelState();
        panel.InterviewerDrew();
        panel.BoardNewsWaits = true;
        panel.ShowBoardForDrawing();
        Assert.True(panel.Shown == PanelPane.Board && panel.BackToCode && !panel.BoardNews && !panel.BoardNewsWaits);
        panel.SetBoardVisible(true);
        // The hint stays while the board is shown.
        Assert.True(panel.BackToCode);
        panel.SetBoardVisible(false);
        Assert.False(panel.BackToCode);
    }
}

public class InterviewerDrawingRoomTests
{
    /// With board data the scripts carry the sheet's own worked lines, and only those; with none they are the plain lines.
    [Fact]
    public void TheDemoScriptsWriteCuesFromTheSheetOnly()
    {
        var cues = new DemoCues(
            lines: new Dictionary<string, string> { ["put"] = "put nums = 1 2", ["point"] = "point nums:0", ["show"] = "show b", ["note"] = "note \"x\"" },
            figures: ["a", "b", "c"]);
        var interviewer = DemoInterview.InterviewerScript(cues);
        Assert.Contains(interviewer, line => line.Contains("[BOARD put nums = 1 2] ") && line.Contains("[BOARD point nums:0] "));
        var teacher = string.Join(" ", DemoInterview.DesignTeacherScript(cues));
        Assert.True(teacher.Contains("[BOARD show b]") && teacher.Contains("[BOARD show a]") && teacher.Contains("[BOARD show c]"));
        Assert.True(cues.Show(1) == "show a" && cues.Show(2) == "show c" && cues.Show(3) is null);
        Assert.True(cues.Tag(null, null) == "" && cues.Line("run", "see") is null);
        Assert.Equal(DemoInterview.TalkerLines, DemoInterview.InterviewerScript(DemoCues.None));
        Assert.Equal(DemoInterview.DesignTeacherLines, DemoInterview.DesignTeacherScript(DemoCues.None));
    }

    /// The demo has no board data, so its scripts write no tags.
    [Fact]
    public void TheDemoScriptsWriteNoTags()
    {
        var lines = DemoInterview.TalkerLines.Concat(DemoInterview.TeacherLines).Concat(DemoInterview.DesignInterviewerLines)
            .Concat(DemoInterview.DesignTeacherLines).ToList();
        Assert.DoesNotContain(lines, line => line.Contains("[BOARD"));
        Assert.False(DemoInterview.EngineSettings.PhaseGuards.Enabled);
    }
}
