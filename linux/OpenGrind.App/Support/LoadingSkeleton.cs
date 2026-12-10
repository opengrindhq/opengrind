using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace OpenGrind.App;

public static class LoadingTiming
{
    public const double AppearsAfter = 0.3;
    public const double Sweep = 1.4;
    public const double Breath = 2.2;

    public static double SweepPhase(double time)
    {
        var t = time % Sweep / Sweep;
        var eased = t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;
        return eased * 2 - 1;
    }

    public static double BreathLevel(double time)
    {
        var t = time % Breath / Breath;
        return 0.5 - 0.5 * Math.Cos(2 * Math.PI * t);
    }
}

public sealed class LoadingSkeleton : UserControl
{
    public enum ShapeType { Page, Text, Rows, Cards, Table }

    private readonly List<(Border Light, LinearGradientBrush Brush, TranslateTransform Shift)> lights = [];
    private readonly Grid root = new();
    private readonly bool moving = Motion.Enabled;
    private readonly DateTime started = DateTime.UtcNow;
    private DispatcherTimer? timer;
    private double band = 160;

    public LoadingSkeleton(ShapeType shape, bool inset = true, double delay = LoadingTiming.AppearsAfter)
    {
        IsHitTestVisible = false;
        Focusable = false;
        AutomationProperties.SetName(this, "Loading");
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        var bars = Bars(shape);
        bars.Margin = inset
            ? new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, shape == ShapeType.Cards ? Metrics.PageMargin : 0)
            : new Thickness(0);
        root.Children.Add(bars);
        Content = root;
        Opacity = delay > 0 ? 0 : 1;
        Motion.Ease(this, TimeSpan.FromMilliseconds(250));
        SizeChanged += (_, e) => band = Math.Max(e.NewSize.Width * 0.45, 160);
        IDisposable? revealTimer = null;
        AttachedToVisualTree += (_, _) =>
        {
            Palette.Changed += Recolor;
            Recolor();
            if (moving)
            {
                timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
                timer.Tick += (_, _) => Step();
                timer.Start();
            }
            if (delay > 0)
            {
                revealTimer?.Dispose();
                revealTimer = DispatcherTimer.RunOnce(() => Opacity = 1, TimeSpan.FromSeconds(delay));
            }
        };
        DetachedFromVisualTree += (_, _) =>
        {
            Palette.Changed -= Recolor;
            revealTimer?.Dispose();
            revealTimer = null;
            timer?.Stop();
            timer = null;
        };
    }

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

    private void Step()
    {
        if (Bounds.Width <= 0) return;
        var phase = LoadingTiming.SweepPhase((DateTime.UtcNow - started).TotalSeconds);
        var x = (Bounds.Width + band) * (phase + 1) / 2 - band;
        foreach (var (border, brush, shift) in lights)
        {
            if (border.Bounds.Width <= 0) continue;
            var left = border.TranslatePoint(new Point(0, 0), root)?.X ?? 0;
            brush.EndPoint = new RelativePoint(band, 0, RelativeUnit.Absolute);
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

    private Panel Cards()
    {
        var page = new Grid();
        foreach (var height in new[] { GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto, GridLength.Auto })
            page.RowDefinitions.Add(new RowDefinition { Height = height });
        var tiles = new Grid { ColumnSpacing = 14, RowSpacing = 14, Margin = new Thickness(0, 14, 0, 0), MinHeight = 240 };
        tiles.ColumnDefinitions.Add(new ColumnDefinition(0.34 * 3 / 0.66, GridUnitType.Star));
        for (var i = 0; i < 3; i++) tiles.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        for (var i = 0; i < 2; i++) tiles.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        var big = Tile();
        Grid.SetRowSpan(big, 2);
        tiles.Children.Add(big);
        for (var row = 0; row < 2; row++)
            for (var col = 1; col < 4; col++)
            {
                var tile = Tile();
                Grid.SetRow(tile, row);
                Grid.SetColumn(tile, col);
                tiles.Children.Add(tile);
            }
        var chips = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 16, 0, 0) };
        foreach (var width in new[] { 56.0, 44, 50, 62, 70, 58 }) chips.Children.Add(Block(26, width, 13));
        var bandBlock = Block(78, double.NaN, 12);
        bandBlock.Margin = new Thickness(0, 22, 0, 0);
        var parts = new Control[] { Bar(26, 110), Spaced(Bar(14, 340), 26), tiles, chips, bandBlock, Spaced(Bar(12, 420), 24) };
        for (var i = 0; i < parts.Length; i++)
        {
            Grid.SetRow(parts[i], i);
            page.Children.Add(parts[i]);
        }
        return page;
    }

    private Border Tile()
    {
        var tile = Block(double.NaN, double.NaN, 12);
        tile.VerticalAlignment = VerticalAlignment.Stretch;
        return tile;
    }

    private static Control Spaced(Control element, double top)
    {
        element.Margin = new Thickness(0, top, 0, 0);
        return element;
    }

    private Control TitleBar(double share)
    {
        var bar = Bar(24, 0);
        var holder = new Grid { Height = 24, Children = { bar } };
        holder.SizeChanged += (_, e) => bar.Width = Math.Min(e.NewSize.Width * share, 420);
        return holder;
    }

    private Control Pills()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        foreach (var width in new[] { 64.0, 88, 76 }) row.Children.Add(Block(20, width, 10));
        return row;
    }

    private Control Paragraphs()
    {
        var paragraphs = new StackPanel { Spacing = 22 };
        foreach (var lines in new[] { new[] { 1.0, 0.96, 0.92, 0.58 }, [1.0, 0.9, 0.72], [0.98, 0.94, 0.97, 0.4] })
        {
            var paragraph = new StackPanel { Spacing = 10 };
            foreach (var fraction in lines)
            {
                var bar = Bar(11, 0);
                var holder = new Grid { Height = 11, Children = { bar } };
                holder.SizeChanged += (_, e) => bar.Width = Math.Min(e.NewSize.Width, Metrics.ReadingWidth) * fraction;
                paragraph.Children.Add(holder);
            }
            paragraphs.Children.Add(paragraph);
        }
        return paragraphs;
    }

    private Control Row(int index)
    {
        var row = new Grid { Height = 56, ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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

    private Control TableRow(int index)
    {
        var row = new Grid { Height = 38, ColumnSpacing = 16 };
        foreach (var width in new[] { GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto })
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
        var parts = new Control[] { Bar(10, 30), Bar(11, new[] { 260.0, 200, 300, 230, 180 }[index % 5]), new Grid(), Block(18, 54, 9), Bar(10, 64) };
        for (var i = 0; i < parts.Length; i++)
        {
            parts[i].VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(parts[i], i);
            row.Children.Add(parts[i]);
        }
        return row;
    }

    private Border Bar(double height, double width) => Block(height, width, height / 2);

    private Border Block(double height, double width, double radius)
    {
        var shift = new TranslateTransform();
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Absolute),
            EndPoint = new RelativePoint(band, 0, RelativeUnit.Absolute),
            Transform = shift,
            GradientStops = { new GradientStop { Offset = 0 }, new GradientStop { Offset = 0.5 }, new GradientStop { Offset = 1 } },
        };
        var light = new Border { CornerRadius = new CornerRadius(radius), Background = moving ? brush : Palette.AccentTint };
        lights.Add((light, brush, shift));
        var block = new Border
        {
            Height = height,
            CornerRadius = new CornerRadius(radius),
            Background = Palette.FillStrong,
            HorizontalAlignment = HorizontalAlignment.Left,
            ClipToBounds = true,
            Child = light,
        };
        if (!double.IsNaN(width) && width > 0) block.Width = width;
        if (double.IsNaN(width)) block.HorizontalAlignment = HorizontalAlignment.Stretch;
        return block;
    }
}
