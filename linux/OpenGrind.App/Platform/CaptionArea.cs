using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace OpenGrind.App;

/// Reserves the top-right caption button strip (`138 × 48` on floating desktops, `0` on tiling WMs) so page actions
/// never land under Minimize/Maximize/Close, and provides `Overlaps(root)` for automated tour and unit-test verification.
public static class CaptionArea
{
    public const double DefaultButtonsWidth = 3 * 46;
    public static double ButtonsWidth { get; private set; } = DefaultButtonsWidth;
    public const double Height = 48;
    public const double Gap = 12;

    /// Tag placed on the real CSD caption strip and the tour's stand-in so `Overlaps` ignores the caption buttons themselves.
    public const string CaptionChromeTag = "caption-chrome";
    private const string StandInTag = "caption-stand-in";

    /// Updates the reserved caption-button width (`0` on tiling WMs, `138` on floating desktops).
    public static void Measured(double width)
    {
        var clamped = Math.Max(0, width);
        if (Math.Abs(clamped - ButtonsWidth) < 0.5) return;
        Log.Notice($"Caption buttons: {clamped:0.#} px wide");
        ButtonsWidth = clamped;
    }

    /// The reserved caption-button rectangle in `root` coordinates (empty when `ButtonsWidth <= 0`, e.g. tiling WMs).
    public static Rect Area(double width) =>
        ButtonsWidth <= 0 ? default : new Rect(Math.Max(0, width - ButtonsWidth), 0, ButtonsWidth, Height);

    /// Shifts `element` left via right margin whenever its right edge would enter `Area(root.Bounds.Width)` + `Gap`.
    public static void KeepClear(Control element)
    {
        var baseRight = element.Margin.Right;
        double extra = 0;
        double lastRootWidth = -1;
        var adjustments = 0;

        void Update(object? sender, EventArgs e)
        {
            if (TopLevel.GetTopLevel(element)?.Content is not Control root || !element.IsVisible || element.Bounds.Width <= 0) return;
            var rootWidth = root.Bounds.Width;
            if (Math.Abs(rootWidth - lastRootWidth) >= 1.0)
            {
                lastRootWidth = rootWidth;
                adjustments = 0;
            }
            else if (adjustments >= 4)
            {
                return;
            }
            var origin = element.TranslatePoint(new Point(0, 0), root);
            if (origin is not { } p) return;
            var box = new Rect(p.X, p.Y, element.Bounds.Width, element.Bounds.Height);
            var natural = box.Right + extra;
            var wanted = ButtonsWidth > 0 && box.Bottom > 0 && box.Top < Height
                ? Math.Max(0, natural - (rootWidth - ButtonsWidth - Gap))
                : 0;
            wanted = Math.Min(Math.Ceiling(wanted), Math.Ceiling(ButtonsWidth + Gap));
            if (Math.Abs(wanted - extra) < 1.5) return;
            extra = wanted;
            adjustments++;
            var m = element.Margin;
            element.Margin = new Thickness(m.Left, m.Top, baseRight + extra, m.Bottom);
        }

        var watching = false;
        void Watch(bool on)
        {
            if (on == watching) return;
            watching = on;
            if (on)
            {
                element.LayoutUpdated += Update;
                Dispatcher.UIThread.Post(() => Update(null, EventArgs.Empty), DispatcherPriority.Background);
            }
            else
            {
                element.LayoutUpdated -= Update;
            }
        }

        element.AttachedToVisualTree += (_, _) => Watch(true);
        element.DetachedFromVisualTree += (_, _) => Watch(false);
        if (element.IsAttachedToVisualTree()) Watch(true);
    }

    /// Returns every visible interactive control or text leaf inside `root` whose clipped bounds intersect `Area(root.Bounds.Width)`.
    public static List<string> Overlaps(Control root)
    {
        var area = Area(root.Bounds.Width);
        if (area.Width <= 0 || area.Height <= 0) return [];
        var found = new List<string>();

        void Walk(Visual node, Rect seen)
        {
            if (!node.IsVisible || node.Opacity <= 0) return;
            if (node is Control { Tag: StandInTag or CaptionChromeTag }) return;
            if (node is Control element && element.Bounds.Width > 0 && element.Bounds.Height > 0)
            {
                if (element.TranslatePoint(new Point(0, 0), root) is not { } p) return;
                var box = new Rect(p.X, p.Y, element.Bounds.Width, element.Bounds.Height);
                if (element is ScrollViewer) seen = seen.Intersect(box);
                if (seen.Width < 1 || seen.Height < 1) return;
                var overlap = box.Intersect(area).Intersect(seen);
                if (Describe(element) is { } what && overlap.Width >= 1 && overlap.Height >= 1)
                {
                    found.Add($"{what} at {box.X:0},{box.Y:0} {box.Width:0}x{box.Height:0}");
                    return;
                }
            }
            foreach (var child in node.GetVisualChildren()) Walk(child, seen);
        }

        Walk(root, new Rect(0, 0, root.Bounds.Width, root.Bounds.Height));
        return found;
    }

    private static string? Describe(Control element) => element switch
    {
        Button b => $"{b.GetType().Name} \"{AutomationProperties.GetName(b)}\"",
        TextBox t => $"TextBox \"{t.Watermark}\"",
        TextBlock { Text.Length: > 0 } t when t.Text.Trim().Length > 0 => $"Text \"{Shorten(t.Text)}\"",
        _ => null,
    };

    private static string Shorten(string text) => text.Length <= 40 ? text : text[..40] + "…";

    /// Non-interactive visual stand-in for the 3 top-right caption buttons during tour snapshots.
    public static Control StandIn()
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
            Tag = StandInTag,
        };
        if (ButtonsWidth <= 0) return row;
        foreach (var symbol in new[] { "window.minimize", "window.maximize", "window.close" })
        {
            var mark = Ui.Image(symbol, 10, Palette.Label2);
            row.Children.Add(new Grid { Width = ButtonsWidth / 3, Height = Height, Children = { mark } });
        }
        return row;
    }
}
