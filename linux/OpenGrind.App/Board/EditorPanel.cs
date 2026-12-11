using Avalonia.Threading;

namespace OpenGrind.App;

/// The editor panel's state for one session (UI controls `EditorPanelBody`, `PaneDivider`, `EditorTabRow`, `RunButton`
/// are added in Task 2).
public sealed class EditorPanelState : Observable
{
    private PanelPane shown = PanelPane.Code;
    public PanelPane Shown { get => shown; set => Set(ref shown, value); }
    public bool BoardOnly { get; set; }
    private PanelPane? dragging;
    public PanelPane? Dragging { get => dragging; set => Set(ref dragging, value); }
    private bool dropSwaps;
    public bool DropSwaps { get => dropSwaps; set => Set(ref dropSwaps, value); }
    private bool boardVisible;
    public bool BoardVisible { get => boardVisible; set => Set(ref boardVisible, value); }
    private bool boardNews;
    public bool BoardNews { get => boardNews; set => Set(ref boardNews, value); }
    private bool boardNewsWaits;
    public bool BoardNewsWaits { get => boardNewsWaits; set => Set(ref boardNewsWaits, value); }
    private bool backToCode;
    public bool BackToCode { get => backToCode; set => Set(ref backToCode, value); }

    public void InterviewerDrew()
    {
        if (!BoardVisible) BoardNews = true;
    }

    public void ShowBoardForDrawing()
    {
        Shown = PanelPane.Board;
        BoardNews = false;
        BoardNewsWaits = false;
        BackToCode = true;
    }

    public void SetBoardVisible(bool visible)
    {
        BoardVisible = visible;
        if (visible)
        {
            BoardNews = false;
            BoardNewsWaits = false;
        }
        else
        {
            BackToCode = false;
        }
    }
}

public interface IEditorPanelHost
{
    EditorController Editor { get; }
    BoardController Board { get; }
    EditorPanelState Panel { get; }
}

public static class EditorPanelHostExtensions
{
    public static async void ShowPane(this IEditorPanelHost host, PanelPane pane)
    {
        if (host.Panel.BoardOnly) pane = PanelPane.Board;
        host.Panel.Shown = pane;
        await Task.Delay(30);
        Dispatcher.UIThread.Post(() =>
        {
            if (pane == PanelPane.Code) host.Editor.Focus();
            else host.Board.Focus();
        });
    }

    public static void ShowNextPane(this IEditorPanelHost host) => host.ShowPane(PanelArrangement.Next(host.Panel.Shown));
    public static void ShowPreviousPane(this IEditorPanelHost host) => host.ShowPane(PanelArrangement.Previous(host.Panel.Shown));
    public static PanelLayout LayoutSetting => EditorPanelCommands.LayoutSetting;
}

public static class EditorPanelCommands
{
    public static event Action? Changed;

    private static LocalDefaults? Defaults => AppModel.Current?.Defaults;

    private static void Store(string key, string value)
    {
        Defaults?.Set(key, value);
        Changed?.Invoke();
    }

    public static PanelLayout LayoutSetting => ChosenLayout ?? PanelLayout.Tabs;

    public static PanelLayout? ChosenLayout => PanelLayoutExtensions.FromRawValue(Defaults?.Get(EditorPanelDefaults.LayoutKey));

    public static void SetLayout(PanelLayout layout) => Store(EditorPanelDefaults.LayoutKey, layout.RawValue);

    public static void CycleLayout() => SetLayout(LayoutSetting.Next);

    public static bool BoardFirst(PanelLayout layout)
    {
        var fallback = layout == PanelLayout.Stacked ? EditorPanelDefaults.StackedBoardFirstDefault : EditorPanelDefaults.SideBoardFirstDefault;
        return Defaults?.Get(EditorPanelDefaults.BoardFirstKey(layout)) is { } text ? text == "true" : fallback;
    }

    public static void SetBoardFirst(PanelLayout layout, bool first) => Store(EditorPanelDefaults.BoardFirstKey(layout), first ? "true" : "false");

    public static void SwapSides(PanelLayout layout)
    {
        if (layout == PanelLayout.Tabs) return;
        SetBoardFirst(layout, !BoardFirst(layout));
    }

    public static double SplitOf(PanelLayout layout) =>
        double.TryParse(Defaults?.Get(EditorPanelDefaults.SplitKey(layout)), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var share)
            ? share : EditorPanelDefaults.SplitDefault;

    public static void SetSplit(PanelLayout layout, double share) =>
        Store(EditorPanelDefaults.SplitKey(layout), share.ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static PanelArrangement.Placement PlaceOf(PanelLayout layout, PanelPane shown, double width, double height) =>
        PanelArrangement.Place(layout, shown, BoardFirst(layout), SplitOf(layout), new PanelSize(width, height));
}
