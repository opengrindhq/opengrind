using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.Graphics;
using Windows.UI;

namespace OpenGrind.App;

/// The window's title bar on Windows. The page is laid out under the whole window, as on the
/// Mac, and Windows' own caption buttons sit in the top row's right end in the app's colours, so the maximize button keeps its snap
/// layouts and the buttons their hover, press and inactive looks. What the Mac's title-bar view does by hand Windows does with regions:
/// the top row and the sidebar's empty space are caption (a press drags the window, a double-click maximizes or restores, a right-click
/// opens the system menu), and every button, field and handle in them is pass-through, so it keeps its clicks.
public sealed class WindowChrome
{
    private readonly Window window;
    private readonly FrameworkElement root;
    private readonly Func<IEnumerable<FrameworkElement>> interactive;
    private readonly Func<double> sidebarWidth;
    private bool queued;

    public WindowChrome(Window window, FrameworkElement root, Func<IEnumerable<FrameworkElement>> interactive, Func<double> sidebarWidth)
    {
        this.window = window;
        this.root = root;
        this.interactive = interactive;
        this.sidebarWidth = sidebarWidth;
        window.ExtendsContentIntoTitleBar = true;
        var bar = window.AppWindow.TitleBar;
        // The tall row: 48 high, the nearest of Windows' own heights to the Mac's 52-point toolbar row.
        bar.PreferredHeightOption = TitleBarHeightOption.Tall;
        Paint();
        Palette.Changed += Paint;
        root.SizeChanged += (_, _) => Queue();
        root.LayoutUpdated += (_, _) => Queue();
    }

    /// The caption buttons in the palette's colours: no fill of their own, the label colours for the glyphs, the quiet fills on hover.
    private void Paint()
    {
        var bar = window.AppWindow.TitleBar;
        var clear = Colors.Transparent;
        bar.ButtonBackgroundColor = clear;
        bar.ButtonInactiveBackgroundColor = clear;
        bar.ButtonForegroundColor = Palette.Label2.Color;
        bar.ButtonInactiveForegroundColor = Palette.Label3.Color;
        bar.ButtonHoverForegroundColor = Palette.Label.Color;
        bar.ButtonHoverBackgroundColor = Opaque(Palette.Fill.Color);
        bar.ButtonPressedForegroundColor = Palette.Label.Color;
        bar.ButtonPressedBackgroundColor = Opaque(Palette.FillStrong.Color);
    }

    /// A translucent fill over the base, made opaque: the caption buttons draw over the panel and the base alike.
    private static Color Opaque(Color fill)
    {
        var under = Palette.Panel.Color;
        double a = fill.A / 255.0;
        byte Mix(byte f, byte u) => (byte)Math.Round(f * a + u * (1 - a));
        return Color.FromArgb(255, Mix(fill.R, under.R), Mix(fill.G, under.G), Mix(fill.B, under.B));
    }

    /// Regions change with the layout: worked out once per frame at most.
    private void Queue()
    {
        if (queued) return;
        queued = true;
        root.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () => { queued = false; Update(); });
    }

    private void Update()
    {
        if (root.XamlRoot is not { } xamlRoot || root.ActualWidth <= 0) return;
        var scale = xamlRoot.RasterizationScale;
        CaptionArea.Measured(window.AppWindow.TitleBar.RightInset / scale);
        RectInt32 Px(Rect r) => new((int)Math.Round(r.X * scale), (int)Math.Round(r.Y * scale), (int)Math.Round(r.Width * scale), (int)Math.Round(r.Height * scale));
        var caption = new List<RectInt32> { Px(new Rect(0, 0, root.ActualWidth, Metrics.ToolbarHeight)) };
        var side = sidebarWidth();
        if (side > 0) caption.Add(Px(new Rect(0, Metrics.ToolbarHeight, side, Math.Max(0, root.ActualHeight - Metrics.ToolbarHeight))));
        var through = new List<RectInt32>();
        foreach (var element in interactive())
        {
            if (element.XamlRoot is null || element.Visibility != Visibility.Visible || element.ActualWidth <= 0) continue;
            var box = element.TransformToVisual(root).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));
            through.Add(Px(box));
        }
        var source = InputNonClientPointerSource.GetForWindowId(window.AppWindow.Id);
        source.SetRegionRects(NonClientRegionKind.Caption, [.. caption]);
        source.SetRegionRects(NonClientRegionKind.Passthrough, [.. through]);
    }
}
