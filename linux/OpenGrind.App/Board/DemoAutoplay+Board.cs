using OpenGrind.Core;

namespace OpenGrind.App;

public static partial class DemoAutoplay
{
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
        EditorPanelCommands.SetLayout(PanelLayoutExtensions.FromRawValue(saved.First(s => s.Key == EditorPanelDefaults.LayoutKey).Value) ?? PanelLayout.Tabs);
        host.ShowPane(PanelPane.Code);
        Step($"{name}: layout put back");
        await Pause(1);
    }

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

    public static async Task SavePage(BoardController board, string name)
    {
        if (Snapshots is not { } directory) return;
        try
        {
            var path = Path.Combine(directory, $"{name}.png");
            if (await board.CurrentSnapshot() is { Png.Length: > 0 } snap)
            {
                await File.WriteAllBytesAsync(path, snap.Png);
                Step($"saved {name}.png ({snap.Png.Length} bytes)");
            }
            else if (board.WebView is { } view && view.Bounds.Width > 0 && view.Bounds.Height > 0)
            {
                await WindowSnapshot.Save(view, path, (int)Math.Ceiling(view.Bounds.Width), (int)Math.Ceiling(view.Bounds.Height));
                Step($"saved {name}.png ({view.Bounds.Width:0} × {view.Bounds.Height:0})");
            }
        }
        catch (Exception e)
        {
            Log.Error($"Autoplay: {name} couldn't be saved: {e.Message}");
        }
    }
}
