#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
#endif

namespace OpenGrind.App;

/// The timings every loading state shares.
public static class LoadingTiming
{
    /// How long a load runs before its placeholder shows: a fast PC never sees one flash.
    public const double AppearsAfter = 0.3;
    /// One pass of the skeleton's sweep.
    public const double Sweep = 1.4;
    /// One breath of the loading orb.
    public const double Breath = 2.2;

    /// The sweep's place across the skeleton at `time`, -1 (out to the left) to 1 (out to the right), eased in and out.
    public static double SweepPhase(double time)
    {
        var t = time % Sweep / Sweep;
        var eased = t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;
        return eased * 2 - 1;
    }

    /// How far into a breath the orb is at `time`: 0 (breathed out) to 1 (breathed in) and back, eased.
    public static double BreathLevel(double time)
    {
        var t = time % Breath / Breath;
        return 0.5 - 0.5 * Math.Cos(2 * Math.PI * t);
    }
}

#if !OG_PURE
/// What a page or panel shows while what fills it is still being read: grey bars shaped like what is coming, with a soft sweep of the colour
/// theme's accent across them. It shows only after `LoadingTiming.AppearsAfter`, and lays out where the content will, so the content takes its
/// place without a jump. Windows' animation effects off keep the tint and stop the sweep (the Mac's Reduce Motion).
///
/// Each bar is a grey bar with a light of its own laid in it; the lights share one place across the whole skeleton, so they read as one sweep.
public sealed partial class LoadingSkeleton : UserControl
{
    public enum ShapeType
    {
        /// A page's title, its tags, then paragraphs: a question, a story, a post.
        Page,
        /// Paragraphs alone, in a panel under a header that is already there: a statement, a solution, a brief.
        Text,
        /// A page's title, then rows: a list, Companies, the feed, History.
        Rows,
        /// A page's title, then a row of cards and a line of chips: Home, Lists.
        Cards,
        /// A page's title, tabs, then a table's rows: Explore.
        Table,
    }

    private readonly List<(Border Light, LinearGradientBrush Brush, TranslateTransform Shift)> lights = [];
    private readonly Grid root = new();
    private readonly bool moving = Motion.Enabled;
    private readonly DateTime started = DateTime.UtcNow;
    private double band = 160;

    public LoadingSkeleton(ShapeType shape, bool inset = true, double delay = LoadingTiming.AppearsAfter)
    {
        IsHitTestVisible = false;
        IsTabStop = false;
        AutomationProperties.SetName(this, "Loading");
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        var bars = Bars(shape);
        bars.Margin = inset ? new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, shape == ShapeType.Cards ? Metrics.PageMargin : 0) : new Thickness(0);
        root.Children.Add(bars);
        Content = root;
        Opacity = delay > 0 ? 0 : 1;
        Motion.Ease(this, TimeSpan.FromMilliseconds(250));
        SizeChanged += (_, e) => band = Math.Max(e.NewSize.Width * 0.45, 160);
        Loaded += async (_, _) =>
        {
            Palette.Changed += Recolor;
            Recolor();
            if (moving) CompositionTarget.Rendering += Step;
            if (delay > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(delay));
                Opacity = 1;
            }
        };
        Unloaded += (_, _) =>
        {
            Palette.Changed -= Recolor;
            CompositionTarget.Rendering -= Step;
        };
    }

    /// The light's colours from the theme on screen: the accent at a low alpha, or with motion off its still tint.
    private void Recolor()
    {
        var light = Palette.WithAlpha(Palette.AccentColor.Color, Palette.IsDark ? 0.24 : 0.16);
        foreach (var (border, brush, _) in lights)
        {
            if (!moving) { border.Background = Palette.AccentTint; continue; }
            brush.GradientStops[0].Color = Palette.WithAlpha(light, 0);
            brush.GradientStops[1].Color = light;
            brush.GradientStops[2].Color = Palette.WithAlpha(light, 0);
        }
    }

    /// Moves every bar's light to the sweep's one place across the skeleton.
    private void Step(object? sender, object e)
    {
        if (ActualWidth <= 0) return;
        var phase = LoadingTiming.SweepPhase((DateTime.UtcNow - started).TotalSeconds);
        var x = (ActualWidth + band) * (phase + 1) / 2 - band;
        foreach (var (border, brush, shift) in lights)
        {
            if (border.ActualWidth <= 0) continue;
            var left = border.TransformToVisual(root).TransformPoint(new Point(0, 0)).X;
            brush.EndPoint = new Point(band, 0);
            shift.X = x - left;
        }
    }

    private Panel Bars(ShapeType shape)
    {
        var column = new StackPanel { Orientation = Orientation.Vertical };
        switch (shape)
        {
            case ShapeType.Page:
                column.Children.Add(TitleBar(0.46));
                column.Children.Add(Spaced(Pills(), 14));
                column.Children.Add(Spaced(Paragraphs(), 30));
                break;
            case ShapeType.Text:
                column.Children.Add(Paragraphs());
                break;
            case ShapeType.Rows:
                column.Children.Add(Bar(26, 150));
                var rows = new StackPanel { Margin = new Thickness(0, 26, 0, 0) };
                for (var i = 0; i < 9; i++) rows.Children.Add(Row(i));
                column.Children.Add(rows);
                break;
            case ShapeType.Cards:
                return Cards();
            case ShapeType.Table:
                column.Children.Add(Bar(26, 130));
                var tabs = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18, Margin = new Thickness(0, 20, 0, 0) };
                foreach (var width in new[] { 64.0, 88, 72, 110, 80 }) tabs.Children.Add(Bar(12, width));
                column.Children.Add(tabs);
                var table = new StackPanel { Margin = new Thickness(0, 26, 0, 0) };
                for (var i = 0; i < 12; i++) table.Children.Add(TableRow(i));
                column.Children.Add(table);
                break;
        }
        return column;
    }

    /// Home's shape: a large tile beside two rows of three, the chips under them, a band and a line. The tiles take the height left.
    private Panel Cards()
    {
        var page = new Grid();
        foreach (var height in new[] { GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto, GridLength.Auto })
            page.RowDefinitions.Add(new RowDefinition { Height = height });
        var tiles = new Grid { ColumnSpacing = 14, RowSpacing = 14, Margin = new Thickness(0, 14, 0, 0), MinHeight = 240 };
        tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.34 * 3 / 0.66, GridUnitType.Star) });
        for (var i = 0; i < 3; i++) tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var i = 0; i < 2; i++) tiles.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var big = Tile();
        Grid.SetRowSpan(big, 2);
        tiles.Children.Add(big);
        for (var row = 0; row < 2; row++)
        {
            for (var col = 1; col < 4; col++)
            {
                var tile = Tile();
                Grid.SetRow(tile, row);
                Grid.SetColumn(tile, col);
                tiles.Children.Add(tile);
            }
        }
        var chips = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 16, 0, 0) };
        foreach (var width in new[] { 56.0, 44, 50, 62, 70, 58 }) chips.Children.Add(Block(26, width, 13));
        var band = Block(78, double.NaN, 12);
        band.Margin = new Thickness(0, 22, 0, 0);
        var parts = new FrameworkElement[] { Bar(26, 110), Spaced(Bar(14, 340), 26), tiles, chips, band, Spaced(Bar(12, 420), 24) };
        for (var i = 0; i < parts.Length; i++)
        {
            Grid.SetRow(parts[i], i);
            page.Children.Add(parts[i]);
        }
        return page;
    }

    /// A card's place, filling its cell.
    private Border Tile()
    {
        var tile = Block(double.NaN, double.NaN, 12);
        tile.VerticalAlignment = VerticalAlignment.Stretch;
        return tile;
    }

    private static FrameworkElement Spaced(FrameworkElement element, double top)
    {
        element.Margin = new Thickness(0, top, 0, 0);
        return element;
    }

    /// A page's title: a share of the width, never past 420.
    private FrameworkElement TitleBar(double share)
    {
        var bar = Bar(24, 0);
        var holder = new Grid { Height = 24 };
        holder.SizeChanged += (_, e) => bar.Width = Math.Min(e.NewSize.Width * share, 420);
        holder.Children.Add(bar);
        return holder;
    }

    private FrameworkElement Pills()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        foreach (var width in new[] { 64.0, 88, 76 }) row.Children.Add(Block(20, width, 10));
        return row;
    }

    /// Lines of text in paragraphs, the last line of each shorter.
    private FrameworkElement Paragraphs()
    {
        var paragraphs = new StackPanel { Spacing = 22 };
        foreach (var lines in new[] { new[] { 1.0, 0.96, 0.92, 0.58 }, [1.0, 0.9, 0.72], [0.98, 0.94, 0.97, 0.4] })
        {
            var paragraph = new StackPanel { Spacing = 10 };
            foreach (var fraction in lines)
            {
                var bar = Bar(11, 0);
                var holder = new Grid { Height = 11 };
                holder.SizeChanged += (_, e) => bar.Width = Math.Min(e.NewSize.Width, Metrics.ReadingWidth) * fraction;
                holder.Children.Add(bar);
                paragraph.Children.Add(holder);
            }
            paragraphs.Children.Add(paragraph);
        }
        return paragraphs;
    }

    /// A list's row: a mark, a title and a line under it, and a short value at the end.
    private FrameworkElement Row(int index)
    {
        var row = new Grid { Height = 56, ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var mark = Block(28, 28, 7);
        mark.VerticalAlignment = VerticalAlignment.Center;
        var lines = new StackPanel { Spacing = 7, VerticalAlignment = VerticalAlignment.Center };
        lines.Children.Add(Bar(11, new[] { 220.0, 180, 250, 200 }[index % 4]));
        lines.Children.Add(Bar(9, new[] { 120.0, 150, 100, 136 }[index % 4]));
        var value = Bar(10, 52);
        value.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(lines, 1);
        Grid.SetColumn(value, 2);
        row.Children.Add(mark);
        row.Children.Add(lines);
        row.Children.Add(value);
        return row;
    }

    /// A table's row: a number, a title, a difficulty and a short value.
    private FrameworkElement TableRow(int index)
    {
        var row = new Grid { Height = 38, ColumnSpacing = 16 };
        foreach (var width in new[] { GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto })
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
        var parts = new FrameworkElement[] { Bar(10, 30), Bar(11, new[] { 260.0, 200, 300, 230, 180 }[index % 5]), new Grid(), Block(18, 54, 9), Bar(10, 64) };
        for (var i = 0; i < parts.Length; i++)
        {
            parts[i].VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(parts[i], i);
            row.Children.Add(parts[i]);
        }
        return row;
    }

    /// One placeholder bar, rounded to half its height so a line of text reads as one.
    private Border Bar(double height, double width) => Block(height, width, height / 2);

    /// A grey shape with its own light in it.
    private Border Block(double height, double width, double radius)
    {
        var shift = new TranslateTransform();
        var brush = new LinearGradientBrush
        {
            MappingMode = BrushMappingMode.Absolute,
            StartPoint = new Point(0, 0),
            EndPoint = new Point(band, 0),
            Transform = shift,
            GradientStops = { new GradientStop { Offset = 0 }, new GradientStop { Offset = 0.5 }, new GradientStop { Offset = 1 } },
        };
        var light = new Border { CornerRadius = new CornerRadius(radius), Background = moving ? brush : Palette.AccentTint };
        lights.Add((light, brush, shift));
        var block = new Border
        {
            Height = double.IsNaN(height) ? double.NaN : height,
            CornerRadius = new CornerRadius(radius),
            Background = Palette.FillStrong,
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = light,
        };
        if (!double.IsNaN(width) && width > 0) block.Width = width;
        if (double.IsNaN(width)) block.HorizontalAlignment = HorizontalAlignment.Stretch;
        return block;
    }
}
#endif
