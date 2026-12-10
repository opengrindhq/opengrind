using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace OpenGrind.App;

/// Windows' caption buttons (minimize, maximize, close) sit over the page at the right end of the window's top row, where the Mac has nothing.
/// What a page puts at the right of that row keeps clear of them. A room's top row reserves the room itself (`RoomTopRow`); a library page's
/// top-right controls are kept clear with `KeepClear`, which moves an element left by as much as it would reach under the buttons. With the
/// sidebar shown the panel's top is in that row; with it hidden the panel starts below it, so the same element needs nothing.
/// The tour lists every element still under the buttons (`Overlaps`) and draws the buttons into its pictures (`RootView.ShowCaptionButtons`).
public static class CaptionArea
{
    /// The three buttons of the tall title bar, 46 DIPs each: what Windows reports (`AppWindowTitleBar.RightInset`) once the window is up.
    public static double ButtonsWidth { get; private set; } = 3 * 46;
    /// The tall title bar's height.
    public const double Height = 48;
    /// What a control keeps between itself and minimize.
    public const double Gap = 12;

    /// Windows' own measure of the buttons, in DIPs (`WindowChrome`). A change moves every kept-clear element again on the next layout.
    public static void Measured(double width)
    {
        if (width <= 0 || Math.Abs(width - ButtonsWidth) < 0.5) return;
        Log.Notice($"Caption buttons: {width:0.#} DIPs wide");
        ButtonsWidth = width;
    }

    /// The buttons' place in a window `width` wide, in its content's coordinates.
    public static Rect Area(double width) => new(Math.Max(0, width - ButtonsWidth), 0, ButtonsWidth, Height);

    /// Moves `element` left by as much as its right end would otherwise reach under the caption buttons, and back when it wouldn't (the sidebar
    /// hidden, the page scrolled, the window resized). It works by the element's right margin, so it fits an element at the right of its row: in
    /// an auto column, aligned right, or stretched across the row.
    public static void KeepClear(FrameworkElement element)
    {
        var baseRight = element.Margin.Right;
        double extra = 0;
        void Update(object? sender, object e)
        {
            if (element.XamlRoot?.Content is not FrameworkElement root || element.Visibility != Visibility.Visible || element.ActualWidth <= 0) return;
            Rect box;
            try { box = element.TransformToVisual(root).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight)); }
            catch (ArgumentException) { return; }
            // Where its right end would be with no extra margin, and how far past the buttons' left edge (less the gap) that is.
            var natural = box.Right + extra;
            var wanted = box.Bottom > 0 && box.Top < Height ? Math.Max(0, natural - (root.ActualWidth - ButtonsWidth - Gap)) : 0;
            // Never more than the buttons and the gap: an element whose row can't give it the room (a card's actions in a narrow panel) stays
            // where it is however much margin it gets, and adding more on every layout pass ran away into WinUI's layout cycle and the app's crash.
            wanted = Math.Min(Math.Ceiling(wanted), Math.Ceiling(ButtonsWidth + Gap));
            if (Math.Abs(wanted - extra) < 0.5) return;
            extra = wanted;
            var m = element.Margin;
            element.Margin = new Thickness(m.Left, m.Top, baseRight + extra, m.Bottom);
        }
        var watching = false;
        void Watch(bool on)
        {
            if (on == watching) return;
            watching = on;
            if (on) element.LayoutUpdated += Update;
            else element.LayoutUpdated -= Update;
            // A page whose layout has settled by the time it is loaded raises no more LayoutUpdated: it is placed once now.
            if (on) element.DispatcherQueue?.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () => Update(null, EventArgs.Empty));
        }
        element.Loaded += (_, _) => Watch(true);
        element.Unloaded += (_, _) => Watch(false);
        if (element.IsLoaded) Watch(true);
    }

    /// What can be seen or pressed under the caption buttons in `root`: buttons, fields and text. The tour writes these per stop
    /// (`caption-check.txt`), so a page that puts something there is found without looking at every picture.
    public static List<string> Overlaps(FrameworkElement root)
    {
        var area = Area(root.ActualWidth);
        var found = new List<string>();
        // `seen`: the part of the window the element's scrolling ancestors show; what they have scrolled out of view isn't under the buttons.
        void Walk(DependencyObject node, Rect seen)
        {
            if (node is UIElement { Visibility: not Visibility.Visible } or UIElement { Opacity: 0 }) return;
            // The tour's stand-in for the buttons themselves.
            if (node is FrameworkElement { Tag: StandInTag }) return;
            if (node is FrameworkElement element && element.ActualWidth > 0 && element.ActualHeight > 0)
            {
                Rect box;
                try { box = element.TransformToVisual(root).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight)); }
                catch (ArgumentException) { return; }
                if (element is ScrollViewer) seen = Intersect(seen, box);
                if (seen.IsEmpty || seen.Width < 1 || seen.Height < 1) return;
                var overlap = Intersect(Intersect(box, area), seen);
                // Leaves only: a button's own words are the button.
                if (Describe(element) is { } what && !overlap.IsEmpty && overlap.Width >= 1 && overlap.Height >= 1)
                {
                    found.Add($"{what} at {box.X:0},{box.Y:0} {box.Width:0}x{box.Height:0}");
                    return;
                }
            }
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++) Walk(VisualTreeHelper.GetChild(node, i), seen);
        }
        Walk(root, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
        return found;
    }

    private static string? Describe(FrameworkElement element) => element switch
    {
        ButtonBase b => $"{b.GetType().Name} \"{Microsoft.UI.Xaml.Automation.AutomationProperties.GetName(b)}\"",
        TextBox t => $"TextBox \"{t.PlaceholderText}\"",
        TextBlock { Text.Length: > 0 } t when t.Text.Trim().Length > 0 => $"Text \"{Shorten(t.Text)}\"",
        _ => null,
    };

    private static string Shorten(string text) => text.Length <= 40 ? text : text[..40] + "…";

    private static Rect Intersect(Rect a, Rect b)
    {
        var x = Math.Max(a.X, b.X);
        var y = Math.Max(a.Y, b.Y);
        var right = Math.Min(a.X + a.Width, b.X + b.Width);
        var bottom = Math.Min(a.Y + a.Height, b.Y + b.Height);
        return right > x && bottom > y ? new Rect(x, y, right - x, bottom - y) : Rect.Empty;
    }

    private const string StandInTag = "caption-stand-in";

    /// The three buttons as Windows draws them in the app's colours (`WindowChrome.Paint`), for the tour's pictures, which XAML draws without
    /// Windows' own.
    public static FrameworkElement StandIn()
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false, Tag = StandInTag,
        };
        foreach (var glyph in new[] { "", "", "" })
        {
            var mark = new TextBlock
            {
                Text = glyph, FontFamily = Typefaces.Icons, FontSize = 10, Foreground = Palette.Label2,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            };
            row.Children.Add(new Grid { Width = ButtonsWidth / 3, Height = Height, Children = { mark } });
        }
        return row;
    }
}
