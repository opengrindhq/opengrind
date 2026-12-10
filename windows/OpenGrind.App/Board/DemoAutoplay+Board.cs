using Microsoft.Web.WebView2.Core;
using OpenGrind.Core;
using Windows.Storage.Streams;

namespace OpenGrind.App;

public static partial class DemoAutoplay
{
    /// The whiteboard in the tour: the Board tab with the side panels shown, then with both side panels hidden the Board tab, stacked and side by
    /// side, then side by side asked for with the side panels back (too narrow, so drawn stacked), and the board through a live appearance switch.
    /// Every layout choice is put back afterwards: the defaults are kept in a file the next launch reads. (The side panels are the interview
    /// room's: a practice room has the problem only, which a tour of it leaves as it is.)
    public static async Task BoardTour(IEditorPanelHost host, AppModel app, string name, string? sideKey)
    {
        var defaults = app.Defaults;
        var keys = EditorPanelDefaults.AllKeys.Concat([RoomDefaults.ShowStatementKey]).Concat(sideKey is null ? [] : [sideKey]).ToList();
        var saved = keys.Select(key => (Key: key, Value: defaults.Get(key))).ToList();
        void Layout(PanelLayout layout) => EditorPanelCommands.SetLayout(layout);
        void SidePanels(bool shown)
        {
            if (InterviewRoomView.Shown?.TryGetTarget(out var room) == true) room.SetSidePanels(shown);
        }

        Layout(PanelLayout.Tabs);
        SidePanels(true);
        host.ShowPane(PanelPane.Board);
        await Pause(1.5);
        Step($"{name}: board tab; page {await host.Board.PageState()}");
        await Snap($"{name}-board");
        await FlipAppearance(app, null, $"{name}-board");
        Step($"{name}: board page after the switches: {await host.Board.PageState()}");

        SidePanels(false);
        await Pause(1);
        await Snap($"{name}-board-wide");
        Layout(PanelLayout.Stacked);
        Step($"{name}: stacked");
        await Pause(1);
        await Snap($"{name}-board-stacked");
        await SavePage(host.Board, $"{name}-board-stacked-page");
        Layout(PanelLayout.SideBySide);
        Step($"{name}: side by side");
        await Pause(1);
        await Snap($"{name}-board-side-by-side");
        host.ShowPane(PanelPane.Code);
        await Pause(0.5);
        SidePanels(true);
        Step($"{name}: side by side asked for in a narrow panel (drawn stacked)");
        await Pause(1.2);
        await Snap($"{name}-board-narrow-fallback");

        foreach (var (key, value) in saved) defaults.Set(key, value);
        // The layout setting is read where it is drawn: told once, so every panel reads what was put back.
        EditorPanelCommands.SetLayout(PanelLayoutExtensions.FromRawValue(saved.First(s => s.Key == EditorPanelDefaults.LayoutKey).Value) ?? PanelLayout.Tabs);
        host.ShowPane(PanelPane.Code);
        Step($"{name}: layout put back");
        await Pause(1);
    }

    /// The scripted interviewer has put cues on the board while the code tab was shown and the candidate wasn't typing: the board
    /// shown at once, what it draws beside the sample and "Back to code Ctrl+1" at its foot. Then, standing in for a candidate typing and a second
    /// drawing (a one-line note, performed by the page as the engine would send it), the stronger mention and the board shown at their pause; then
    /// back to the code. What the board holds is read from the page's own report.
    public static async Task InterviewerDrawingTour(InterviewModel room)
    {
        await Pause(1);
        Step($"the interviewer drew {string.Join(" ", room.Snapshot.BoardDrawings.Select(d => d.Drawing.Tag))}; "
            + $"shown {room.Panel.Shown.Title}, back to code {room.Panel.BackToCode}, news {room.Panel.BoardNews}");
        await Snap("room-interviewer-drew");
        var report = (await room.Board.EngineCall(new BoardRequest.OpType.ReportCase()))?.Report;
        Step($"the board holds: {report?.Text.Replace("\n", " ") ?? "no report"}");
        await SavePage(room.Board, "room-interviewer-drew-page");

        room.ShowPane(PanelPane.Code);
        await Pause(0.5);
        Step($"back to code; hint {room.Panel.BackToCode}");
        if (await room.Editor.CurrentCode() is { } code) room.HandleEditorEvent(new EditorController.Event.Change(code));
        // The second drawing goes through the page as a cue would; its seq is far above the engine's own.
        if (room.Setup.Board is { } board
            && CueReader.Read("BOARD note \"drawn while you type\"", new CueNow(
                CueRights.Room(room.Setup.Purpose), CueRights.Has(board.Facts), ClientInfo.Current.Verbs)).Tag is { } tag)
        {
            var response = await room.Board.EngineCall(new BoardRequest.OpType.CueCase(1_000, tag));
            Step($"a second drawing: {(response?.Results is { } results ? string.Join("; ", results.Select(r => r.Ok ? r.Did ?? "done" : r.Failure ?? "refused")) : "no answer")}");
        }
        room.Panel.InterviewerDrew();
        room.ConsiderShowingBoard();
        Step($"drawn again while typing: shown {room.Panel.Shown.Title}, waits {room.Panel.BoardNewsWaits}, mention: {room.DrawingMention ?? "none"}");
        await Snap("room-interviewer-drew-typing");
        await WaitFor("the pause", () => room.Panel.Shown == PanelPane.Board, BoardSwitchPolicy.Pause + 3);
        Step($"after the pause: shown {room.Panel.Shown.Title}, back to code {room.Panel.BackToCode}");
        await Snap("room-interviewer-drew-pause");
        room.ShowPane(PanelPane.Code);
        await Pause(0.5);
    }

    /// The board's page on its own, from the web view's snapshot, to tell what the page draws from what the window picture composites over it.
    public static async Task SavePage(BoardController board, string name)
    {
        if (Snapshots is not { } directory || board.WebView?.CoreWebView2 is not { } core) return;
        try
        {
            using var stream = new InMemoryRandomAccessStream();
            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, stream);
            stream.Seek(0);
            var bytes = new byte[stream.Size];
            using (var reader = new DataReader(stream))
            {
                await reader.LoadAsync((uint)stream.Size);
                reader.ReadBytes(bytes);
            }
            await File.WriteAllBytesAsync(System.IO.Path.Combine(directory, $"{name}.png"), bytes);
            Step($"saved {name}.png ({board.WebView?.ActualWidth:0} × {board.WebView?.ActualHeight:0})");
        }
        catch (Exception e)
        {
            Log.Error($"Autoplay: {name} couldn't be saved: {e.Message}");
        }
    }
}
