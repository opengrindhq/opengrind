using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.VisualTree;

namespace OpenGrind.App;

/// Linux client-side decorations (CSD) matching the Signal window layout on macOS and Windows:
/// - Floating desktops (GNOME, KDE, XFCE, COSMIC, Cinnamon, MATE, etc.): extends content into the title bar with
///   custom right-aligned Minimize / Maximize / Close buttons (`138 × 48` inside the 52 px top row), drag-to-move on
///   empty top-bar / sidebar areas, and double-click to maximize/restore.
/// - Tiling window managers (`sway`, `Hyprland`, `i3`, `bspwm`, `awesome`, `dwm`, `qtile`, `river`, `niri`, `xmonad`,
///   `herbstluftwm`) or `OPENGRIND_NO_CSD=1`: automatically hides CSD caption buttons (`CaptionArea.ButtonsWidth = 0`)
///   so the compositor manages frames cleanly.
public sealed class WindowChrome
{
    private static readonly HashSet<string> TilingWindowManagers = new(StringComparer.OrdinalIgnoreCase)
    {
        "sway", "hyprland", "i3", "bspwm", "awesome", "dwm", "qtile", "river", "niri", "xmonad", "herbstluftwm",
    };

    private readonly Window window;
    private readonly Control root;
    private readonly Func<IEnumerable<Control>> interactive;
    private readonly Func<double> sidebarWidth;
    private readonly TextBlock? maxGlyph;

    public bool UsesCsd { get; }
    public Control? CaptionButtons { get; }

    public WindowChrome(Window window, Control root, Func<IEnumerable<Control>> interactive, Func<double> sidebarWidth, bool? forceCsd = null)
    {
        this.window = window;
        this.root = root;
        this.interactive = interactive;
        this.sidebarWidth = sidebarWidth;

        UsesCsd = forceCsd ?? ShouldUseCsdFromEnvironment();
        if (!UsesCsd)
        {
            CaptionArea.Measured(0);
            return;
        }

        window.ExtendClientAreaToDecorationsHint = true;
        window.ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome;
        window.ExtendClientAreaTitleBarHeightHint = -1;
        CaptionArea.Measured(CaptionArea.DefaultButtonsWidth);

        (CaptionButtons, maxGlyph) = BuildCaptionButtons();
        window.PropertyChanged += (_, e) =>
        {
            if (e.Property == Window.WindowStateProperty && maxGlyph is not null)
                maxGlyph.Text = Symbols.Glyph(window.WindowState == WindowState.Maximized ? "window.restore" : "window.maximize");
        };

        root.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, RoutingStrategies.Bubble);
        root.AddHandler(InputElement.PointerMovedEvent, OnPointerMoved, RoutingStrategies.Bubble);
        root.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Bubble);
    }

    private PointerPressedEventArgs? pendingDrag;
    private Point pendingDragStart;
    private const double DragThreshold = 4.0;

    public static bool ShouldUseCsdFromEnvironment() => ShouldUseCsd(
        Environment.GetEnvironmentVariable("XDG_CURRENT_DESKTOP"),
        Environment.GetEnvironmentVariable("DESKTOP_SESSION"),
        Environment.GetEnvironmentVariable("OPENGRIND_NO_CSD"),
        Environment.GetEnvironmentVariable("SWAYSOCK"),
        Environment.GetEnvironmentVariable("HYPRLAND_INSTANCE_SIGNATURE"),
        Environment.GetEnvironmentVariable("I3SOCK"));

    /// Pure testable tiling-WM and `OPENGRIND_NO_CSD` check.
    public static bool ShouldUseCsd(
        string? xdgCurrentDesktop,
        string? desktopSession,
        string? opengrindNoCsd,
        string? swaySock,
        string? hyprlandSig,
        string? i3Sock)
    {
        if (string.Equals(opengrindNoCsd?.Trim(), "1", StringComparison.Ordinal)
            || string.Equals(opengrindNoCsd?.Trim(), "true", StringComparison.OrdinalIgnoreCase))
            return false;
        if (!string.IsNullOrWhiteSpace(swaySock) || !string.IsNullOrWhiteSpace(hyprlandSig) || !string.IsNullOrWhiteSpace(i3Sock))
            return false;
        if (MatchesTiling(xdgCurrentDesktop) || MatchesTiling(desktopSession))
            return false;
        return true;
    }

    private static bool MatchesTiling(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        foreach (var part in value.Split([':', ',', ';', ' ', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            if (TilingWindowManagers.Contains(part)) return true;
        return false;
    }

    private (Control Strip, TextBlock MaxGlyph) BuildCaptionButtons()
    {
        var minBtn = MakeCaptionButton("window.minimize", "Minimize", isClose: false, () => window.WindowState = WindowState.Minimized, out _);
        var maxBtn = MakeCaptionButton("window.maximize", "Maximize", isClose: false, ToggleMaximize, out var glyph);
        var closeBtn = MakeCaptionButton("window.close", "Close", isClose: true, () => window.Close(), out _);

        var strip = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Tag = CaptionArea.CaptionChromeTag,
            Children = { minBtn, maxBtn, closeBtn },
        };
        return (strip, glyph);
    }

    private PlainButton MakeCaptionButton(string symbol, string label, bool isClose, Action action, out TextBlock glyph)
    {
        var icon = Ui.Image(symbol, 10, Palette.Label2);
        glyph = icon;
        var box = new Border
        {
            Width = 46,
            Height = CaptionArea.Height,
            Background = Brushes.Transparent,
            Child = icon,
        };
        var button = new PlainButton
        {
            Width = 46,
            Height = CaptionArea.Height,
            Content = box,
            Tag = CaptionArea.CaptionChromeTag,
            Focusable = false,
            Cursor = new Cursor(StandardCursorType.Arrow),
        };
        AutomationProperties.SetName(button, label);
        button.Help(label);
        button.Click += (_, _) => action();

        var closeHover = new SolidColorBrush(Color.FromRgb(0xC4, 0x2B, 0x1C));
        var closePressed = new SolidColorBrush(Color.FromRgb(0xB2, 0x25, 0x18));
        Hover.Track(button, (hovering, pressed) =>
        {
            if (isClose)
            {
                box.Background = pressed ? closePressed : hovering ? closeHover : Brushes.Transparent;
                icon.Foreground = hovering || pressed ? Brushes.White : Palette.Label2;
            }
            else
            {
                box.Background = pressed ? Palette.FillStrong : hovering ? Palette.Fill : Brushes.Transparent;
                icon.Foreground = hovering || pressed ? Palette.Label : Palette.Label2;
            }
        });
        return button;
    }

    private void ToggleMaximize() =>
        window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    internal bool IsInDragRegion(Point position, object? source)
    {
        if (source is Visual visual && IsInsideInteractive(visual)) return false;
        if (position.Y < Metrics.ToolbarHeight) return true;
        var side = sidebarWidth();
        return side > 0 && position.X < side;
    }

    internal bool IsInsideInteractive(Visual source)
    {
        var controls = new HashSet<Visual>(interactive());
        foreach (var top in TopRow.Alive()) controls.Add(top);
        Visual? cursor = source;
        while (cursor is not null)
        {
            if (controls.Contains(cursor)
                || cursor is Button or ToggleButton or TextBox or ScrollBar or Slider or SelectingItemsControl or SelectableTextBlock or NumericUpDown)
                return true;
            cursor = cursor.GetVisualParent();
        }
        return false;
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        pendingDrag = null;
        if (e.Handled || !e.GetCurrentPoint(root).Properties.IsLeftButtonPressed) return;
        var pos = e.GetPosition(root);
        if (!IsInDragRegion(pos, e.Source)) return;
        if (e.ClickCount >= 2 && pos.Y < Metrics.ToolbarHeight)
        {
            ToggleMaximize();
            e.Handled = true;
            return;
        }
        pendingDrag = e;
        pendingDragStart = pos;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (pendingDrag is not { } press) return;
        if (!e.GetCurrentPoint(root).Properties.IsLeftButtonPressed)
        {
            pendingDrag = null;
            return;
        }
        var delta = e.GetPosition(root) - pendingDragStart;
        if (Math.Abs(delta.X) < DragThreshold && Math.Abs(delta.Y) < DragThreshold) return;
        pendingDrag = null;
        try { window.BeginMoveDrag(press); } catch { }
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e) => pendingDrag = null;
}
