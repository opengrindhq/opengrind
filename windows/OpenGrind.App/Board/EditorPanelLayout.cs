namespace OpenGrind.App;

/// How the editor panel shows the code and the whiteboard (docs/mac/ui.md § The whiteboard).
public enum PanelLayout
{
    /// One at a time, picked from the tab row. The default.
    Tabs,
    /// One above the other.
    Stacked,
    /// Next to each other, when the panel is wide enough.
    SideBySide,
}

public static class PanelLayoutExtensions
{
    extension(PanelLayout layout)
    {
        public string Title => layout switch { PanelLayout.Tabs => "Tabs", PanelLayout.Stacked => "Stacked", _ => "Side by side" };

        public string SystemImage => layout switch
        {
            PanelLayout.Tabs => "rectangle.topthird.inset.filled",
            PanelLayout.Stacked => "rectangle.split.1x2",
            _ => "rectangle.split.2x1",
        };

        /// The raw value it is remembered as: `tabs`, `stacked`, `sideBySide`.
        public string RawValue => layout switch { PanelLayout.Tabs => "tabs", PanelLayout.Stacked => "stacked", _ => "sideBySide" };

        /// The one after this, for Ctrl+\.
        public PanelLayout Next => (PanelLayout)(((int)layout + 1) % Enum.GetValues<PanelLayout>().Length);
    }

    /// `PanelLayout(rawValue:)`.
    public static PanelLayout? FromRawValue(string? raw) => raw switch
    {
        "tabs" => PanelLayout.Tabs,
        "stacked" => PanelLayout.Stacked,
        "sideBySide" => PanelLayout.SideBySide,
        _ => null,
    };
}

/// The two things the editor panel holds.
public enum PanelPane { Code, Board }

public static class PanelPaneExtensions
{
    extension(PanelPane pane)
    {
        public string Title => pane == PanelPane.Code ? "Code" : "Board";
        public string Shortcut => pane == PanelPane.Code ? "Ctrl+1" : "Ctrl+2";
    }
}

/// The editor panel's layout choices, remembered between sessions (shared by the interview room and practice). The snapshot tour sets them and
/// puts them back, as it does the column widths.
public static class EditorPanelDefaults
{
    public const string LayoutKey = "editorPanel.layout";
    /// Stacked: the board above the code (the default), or below it.
    public const string StackedBoardFirstKey = "editorPanel.stackedBoardFirst";
    /// Side by side: the board on the left, or on the right (the default).
    public const string SideBoardFirstKey = "editorPanel.sideBoardFirst";
    /// The first pane's share of the panel (top or left), per split layout.
    public const string StackedSplitKey = "editorPanel.stackedSplit";
    public const string SideSplitKey = "editorPanel.sideSplit";

    public static readonly string[] AllKeys = [LayoutKey, StackedBoardFirstKey, SideBoardFirstKey, StackedSplitKey, SideSplitKey];

    public const bool StackedBoardFirstDefault = true;
    public const bool SideBoardFirstDefault = false;
    public const double SplitDefault = 0.5;

    public static string BoardFirstKey(PanelLayout layout) => layout == PanelLayout.Stacked ? StackedBoardFirstKey : SideBoardFirstKey;

    public static string SplitKey(PanelLayout layout) => layout == PanelLayout.Stacked ? StackedSplitKey : SideSplitKey;
}

/// A rectangle in the panel's own coordinates, in points (`CGRect`).
public readonly record struct PanelRect(double X, double Y, double Width, double Height)
{
    public double MinX => X;
    public double MinY => Y;
    public double MaxX => X + Width;
    public double MaxY => Y + Height;
    public double MidX => X + Width / 2;
    public double MidY => Y + Height / 2;
}

/// A size in points (`CGSize`).
public readonly record struct PanelSize(double Width, double Height);

/// The corners of a panel a web view reaches.
[Flags]
public enum PanelCorners
{
    None = 0,
    TopLeading = 1,
    TopTrailing = 2,
    BottomLeading = 4,
    BottomTrailing = 8,
    All = TopLeading | TopTrailing | BottomLeading | BottomTrailing,
}

/// Where the code and the board go in the panel, as rules: which layout a width allows, the panes' frames, what a divider drag may set. Pure, so
/// it is tested without a window.
///
/// The minimums were measured (docs/mac/modules/board.md § Minimum sizes): Excalidraw's tool bar fits from 380 pt with the compact tool bar and
/// needs about 620 for its full one; the editor at 15 pt shows about 41 columns of code in 440.
public static class PanelArrangement
{
    /// Side by side only from this panel width; narrower, it is drawn stacked, and the setting is kept for when there is room again. With both
    /// side panels shown in the 1512 pt window the panel is 744 wide, so side by side needs a side panel hidden (or a wider window).
    public const double SideBySideMinWidth = 900;
    /// The code pane in a split: about 41 columns of code at 15 pt.
    public const double CodeMinWidth = 440;
    /// The board pane: its compact tool bar with room to draw beside the properties panel.
    public const double BoardMinWidth = 420;
    /// Either pane, stacked: the board's tool bar and a few lines of drawing; six lines of code.
    public const double PaneMinHeight = 180;
    /// The interview's dock (52) with its 16 pt margin and a little air: the board's zoom and undo buttons sit above it.
    public const double DockInset = 84;
    /// The divider between the panes: its hairline and the grip's hit area.
    public const double DividerThickness = 8;

    /// The layout in force: the one the person chose, else tabs. Never having chosen one, a lesson's code step shows the code and the board side
    /// by side when the panel is wide enough, so the teacher's drawings stay in view beside the code; the step over, it is tabs again. A choice
    /// made in the code step is a choice like any other, and kept.
    public static PanelLayout InForce(PanelLayout? chosen, bool codeStep, double width)
    {
        if (chosen is { } layout) return layout;
        return codeStep && width >= SideBySideMinWidth ? PanelLayout.SideBySide : PanelLayout.Tabs;
    }

    /// The layout drawn for `layout` in a panel `width` wide.
    public static PanelLayout Effective(PanelLayout layout, double width) =>
        layout == PanelLayout.SideBySide && width < SideBySideMinWidth ? PanelLayout.Stacked : layout;

    public sealed record Placement(PanelRect Code, PanelRect Board, bool CodeVisible, bool BoardVisible, PanelRect? Divider, bool BoardAtBottom);

    /// The panel's bottom corners a pane meets, in a body `size` big. None when something (`reachesBottom` false) sits between the body and the
    /// panel's edge.
    public static PanelCorners Corners(PanelRect pane, PanelSize size, bool reachesBottom)
    {
        if (!reachesBottom || pane.MaxY < size.Height - 0.5) return PanelCorners.None;
        var corners = PanelCorners.None;
        if (pane.MinX <= 0.5) corners |= PanelCorners.BottomLeading;
        if (pane.MaxX >= size.Width - 0.5) corners |= PanelCorners.BottomTrailing;
        return corners;
    }

    /// The panes' frames for an effective layout. In tabs both fill the panel and only `shown` is visible; a split shows both, `boardFirst` saying
    /// which is on top or on the left.
    public static Placement Place(PanelLayout layout, PanelPane shown, bool boardFirst, double split, PanelSize size)
    {
        var all = new PanelRect(0, 0, size.Width, size.Height);
        switch (layout)
        {
            case PanelLayout.Tabs:
                return new Placement(all, all, shown == PanelPane.Code, shown == PanelPane.Board, null, true);
            default:
            {
                var vertical = layout == PanelLayout.Stacked;
                var length = vertical ? size.Height : size.Width;
                var (firstMin, secondMin) = Minimums(layout, boardFirst);
                var first = FirstLength(split, length, firstMin, secondMin);
                var second = Math.Max(0, length - first - DividerThickness);
                PanelRect firstRect, dividerRect, secondRect;
                if (vertical)
                {
                    firstRect = new PanelRect(0, 0, size.Width, first);
                    dividerRect = new PanelRect(0, first, size.Width, DividerThickness);
                    secondRect = new PanelRect(0, first + DividerThickness, size.Width, second);
                }
                else
                {
                    firstRect = new PanelRect(0, 0, first, size.Height);
                    dividerRect = new PanelRect(first, 0, DividerThickness, size.Height);
                    secondRect = new PanelRect(first + DividerThickness, 0, second, size.Height);
                }
                return new Placement(boardFirst ? secondRect : firstRect, boardFirst ? firstRect : secondRect, true, true, dividerRect, !vertical || !boardFirst);
            }
        }
    }

    /// The minimum lengths of the first and second pane along the split.
    public static (double First, double Second) Minimums(PanelLayout layout, bool boardFirst)
    {
        if (layout != PanelLayout.SideBySide) return (PaneMinHeight, PaneMinHeight);
        return boardFirst ? (BoardMinWidth, CodeMinWidth) : (CodeMinWidth, BoardMinWidth);
    }

    /// The first pane's length for a split share, kept within both panes' minimums; when the panel is too short for both, it is shared in
    /// proportion to them.
    public static double FirstLength(double split, double length, double firstMin, double secondMin)
    {
        var available = Math.Max(0, length - DividerThickness);
        if (available < firstMin + secondMin) return Math.Round(available * firstMin / Math.Max(1, firstMin + secondMin), MidpointRounding.AwayFromZero);
        var wanted = Math.Min(Math.Max(split, 0), 1) * available;
        return Math.Round(Math.Min(Math.Max(wanted, firstMin), available - secondMin), MidpointRounding.AwayFromZero);
    }

    /// The share a divider dragged to put the first pane at `first` stores.
    public static double Split(double first, double length, double firstMin, double secondMin)
    {
        var available = Math.Max(1, length - DividerThickness);
        var clamped = FirstLength(first / available, length, firstMin, secondMin);
        return clamped / available;
    }

    /// The pane after `pane` (Ctrl+Tab, Ctrl+Shift+]).
    public static PanelPane Next(PanelPane after) => Step(after, 1);

    /// The pane before `pane` (Ctrl+Shift+Tab, Ctrl+Shift+[).
    public static PanelPane Previous(PanelPane before) => Step(before, -1);

    private static PanelPane Step(PanelPane from, int offset)
    {
        var count = Enum.GetValues<PanelPane>().Length;
        return (PanelPane)(((int)from + offset + count) % count);
    }
}

/// The panel's coordinate space, for judging which half a dragged tab is over.
public static class EditorPanelSpace
{
    /// The panel's size, as last laid out.
    public static PanelSize Size { get; set; } = new(0, 0);

    /// Whether a tab dragged to `point` (panel coordinates; the body starts under the tab row, so halves are judged over the whole panel) is over
    /// the half its pane isn't in.
    public static bool CrossesToOtherHalf(PanelPane pane, (double X, double Y) point, PanelLayout layout, bool boardFirst, PanelSize size)
    {
        var inFirstHalf = layout == PanelLayout.Stacked ? point.Y < size.Height / 2 : point.X < size.Width / 2;
        var paneIsFirst = (pane == PanelPane.Board) == boardFirst;
        return inFirstHalf != paneIsFirst;
    }
}
