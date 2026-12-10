using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace OpenGrind.App;

public static class PageColumns
{
    public static int Count(double width, double minimum, double spacing, int? maxColumns = null)
    {
        if (!double.IsFinite(width)) return 1;
        var fits = Math.Max(1, (int)((width + spacing) / (minimum + spacing)));
        return maxColumns is { } m ? Math.Min(fits, Math.Max(1, m)) : fits;
    }

    public static double ColumnWidth(double width, int count, double spacing) => Math.Max(0, (width - spacing * (count - 1)) / count);
}

public static class TableColumns
{
    public const double ColumnMinimum = 720;
    public const double ColumnGap = 32;
    public static int Columns(double rowWidth) => 1;
    public static double Cell(double rowWidth) => rowWidth;
    public const double Comfortable = 1000;
    public const double CompaniesShare = 0.7;
    public const double ListCompaniesShare = 0.85;
    public static double Companies(double baseWidth, double rowWidth) => baseWidth + Math.Max(0, rowWidth - Comfortable) * CompaniesShare;
    public static double ListCompanies(double rowWidth) => 220 + Math.Max(0, rowWidth - Comfortable) * ListCompaniesShare;
}

public sealed record RowRule
{
    public enum Kind { Between, Below, None }
    public Kind Shape { get; init; }
    public double Inset { get; init; }
    public double? Trailing { get; init; }

    public static RowRule Between(double inset = 14, double? trailing = null) => new() { Shape = Kind.Between, Inset = inset, Trailing = trailing };
    public static readonly RowRule Below = new() { Shape = Kind.Below };
    public static RowRule BelowIn(double inset) => new() { Shape = Kind.Below, Inset = inset };
    public static readonly RowRule None = new() { Shape = Kind.None };
}

/// Multi-column responsive row grid with optional viewport virtualization (`rowHeight != null`) when hosted inside a `ScrollViewer`.
public sealed class RowGrid : Grid
{
    private readonly int count;
    private readonly Func<int, Control> make;
    private readonly RowRule rule;
    private readonly double rowSpacing, minimum, spacing, rowHeight;
    private readonly bool isVirtual;
    private readonly int? maxColumns;
    private readonly bool columnRule;
    private readonly bool fillsWidth;
    private readonly Canvas canvas = new();
    private readonly Dictionary<int, List<Control>> realized = [];
    private ScrollViewer? scroller;
    private int columns;
    private double width;

    public RowGrid(int count, Func<int, Control> make, RowRule? rule = null, double rowSpacing = 0, double minimum = Metrics.RowColumnMinimum,
        double spacing = Metrics.RowColumnGap, int? maxColumns = null, double? rowHeight = null, bool columnRule = false, bool fillsWidth = false)
    {
        this.columnRule = columnRule;
        this.fillsWidth = fillsWidth;
        this.count = count;
        this.make = make;
        this.rule = rule ?? RowRule.Between(14);
        this.rowSpacing = rowSpacing;
        this.minimum = minimum;
        this.spacing = spacing;
        this.maxColumns = maxColumns;
        this.rowHeight = rowHeight ?? 0;
        isVirtual = rowHeight is not null;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        if (isVirtual)
        {
            Children.Add(canvas);
            AttachedToVisualTree += (_, _) => Hook();
            DetachedFromVisualTree += (_, _) => Unhook();
        }
        SizeChanged += (_, e) =>
        {
            if (Math.Abs(e.NewSize.Width - width) < 0.5 && columns > 0) return;
            width = e.NewSize.Width;
            Build();
        };
    }

    private int Columns
    {
        get
        {
            var fits = PageColumns.Count(width, minimum, spacing, maxColumns);
            return fillsWidth ? Math.Max(1, Math.Min(fits, count)) : fits;
        }
    }

    private double RuleHeight(int line) => rule.Shape switch
    {
        RowRule.Kind.Between => line >= 1 ? 1 : 0,
        RowRule.Kind.Below => 1,
        _ => 0,
    };

    private double Top(int line)
    {
        var rows = rowHeight + rowSpacing;
        return rule.Shape switch
        {
            RowRule.Kind.Between => line * rows + Math.Max(0, line - 1),
            RowRule.Kind.Below => line * (rows + 1),
            _ => line * rows,
        };
    }

    private int Lines => columns == 0 ? 0 : (count + columns - 1) / columns;

    private void Build()
    {
        columns = Columns;
        if (isVirtual)
        {
            foreach (var elements in realized.Values) foreach (var element in elements) canvas.Children.Remove(element);
            realized.Clear();
            canvas.Height = Lines == 0 ? 0 : Top(Lines - 1) + rowHeight + RuleHeight(Lines - 1);
            Realize();
            return;
        }
        Children.Clear();
        RowDefinitions.Clear();
        ColumnDefinitions.Clear();
        RowSpacing = rowSpacing;
        ColumnSpacing = spacing;
        for (var c = 0; c < columns; c++) ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        for (var line = 0; line < Lines; line++) RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (var i = 0; i < count; i++)
        {
            var stack = new StackPanel();
            if (rule.Shape == RowRule.Kind.Between && i >= columns) stack.Children.Add(Rule());
            stack.Children.Add(make(i));
            if (rule.Shape == RowRule.Kind.Below) stack.Children.Add(BelowRule());
            SetRow(stack, i / columns);
            SetColumn(stack, i % columns);
            Children.Add(stack);
        }
        if (columnRule && columns > 1 && Lines > 0)
        {
            for (var c = 1; c < columns; c++)
            {
                var line = Hairline.Make(vertical: true);
                line.HorizontalAlignment = HorizontalAlignment.Left;
                line.IsHitTestVisible = false;
                SetColumn(line, c);
                SetRowSpan(line, Lines);
                Children.Add(line);
            }
        }
    }

    private Control BelowRule()
    {
        var line = Hairline.Make();
        line.Margin = new Thickness(rule.Inset, 0, rule.Inset, 0);
        return line;
    }

    private Control Rule()
    {
        var line = Hairline.Make();
        line.Margin = new Thickness(rule.Inset, 0, rule.Trailing ?? rule.Inset, 0);
        return line;
    }

    private void Hook()
    {
        scroller = this.FindAncestorOfType<ScrollViewer>();
        if (scroller is null) return;
        scroller.ScrollChanged += Moved;
        scroller.SizeChanged += Resized;
        Realize();
    }

    private void Unhook()
    {
        if (scroller is null) return;
        scroller.ScrollChanged -= Moved;
        scroller.SizeChanged -= Resized;
        scroller = null;
    }

    private void Moved(object? sender, ScrollChangedEventArgs e) => Realize();
    private void Resized(object? sender, SizeChangedEventArgs e) => Realize();

    private void Realize()
    {
        if (!isVirtual || columns == 0 || Lines == 0) return;
        double viewTop = 0, viewBottom = 1200;
        if (scroller is not null && this.IsAttachedToVisualTree())
        {
            var top = this.TranslatePoint(new Point(0, 0), scroller)?.Y ?? 0;
            viewTop = -top;
            viewBottom = -top + Math.Max(scroller.Viewport.Height, 400);
        }
        var pitch = rowHeight + rowSpacing + (rule.Shape == RowRule.Kind.None ? 0 : 1);
        const int buffer = 4;
        var first = Math.Max(0, (int)Math.Floor(viewTop / pitch) - buffer);
        var last = Math.Min(Lines - 1, (int)Math.Ceiling(viewBottom / pitch) + buffer);
        foreach (var line in realized.Keys.ToList())
        {
            if (line >= first && line <= last) continue;
            foreach (var element in realized[line]) canvas.Children.Remove(element);
            realized.Remove(line);
        }
        var column = PageColumns.ColumnWidth(width, columns, spacing);
        for (var line = first; line <= last; line++)
        {
            if (realized.ContainsKey(line)) continue;
            var elements = new List<Control>();
            var y = Top(line);
            for (var c = 0; c < columns; c++)
            {
                var i = line * columns + c;
                if (i >= count) break;
                var x = c * (column + spacing);
                var rowTop = y;
                if (rule.Shape == RowRule.Kind.Between && line >= 1)
                {
                    var hairline = Rule();
                    hairline.Width = Math.Max(0, column - rule.Inset - (rule.Trailing ?? rule.Inset));
                    hairline.Margin = new Thickness(0);
                    Canvas.SetLeft(hairline, x + rule.Inset);
                    Canvas.SetTop(hairline, y);
                    canvas.Children.Add(hairline);
                    elements.Add(hairline);
                    rowTop += 1;
                }
                var row = make(i);
                row.Width = column;
                row.Height = rowHeight;
                Canvas.SetLeft(row, x);
                Canvas.SetTop(row, rowTop);
                canvas.Children.Add(row);
                elements.Add(row);
                if (rule.Shape == RowRule.Kind.Below)
                {
                    var hairline = Hairline.Make();
                    hairline.Width = Math.Max(0, column - 2 * rule.Inset);
                    Canvas.SetLeft(hairline, x + rule.Inset);
                    Canvas.SetTop(hairline, rowTop + rowHeight);
                    canvas.Children.Add(hairline);
                    elements.Add(hairline);
                }
            }
            realized[line] = elements;
        }
    }
}

public sealed class EqualColumns : Panel
{
    private readonly int count;
    private readonly double spacing;

    public EqualColumns(int count, double spacing)
    {
        this.count = Math.Max(1, count);
        this.spacing = spacing;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : 0;
        var column = PageColumns.ColumnWidth(width, count, spacing);
        double height = 0;
        foreach (var child in Children)
        {
            child.Measure(new Size(column, double.PositiveInfinity));
            height = Math.Max(height, child.DesiredSize.Height);
        }
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var column = PageColumns.ColumnWidth(finalSize.Width, count, spacing);
        var index = 0;
        foreach (var child in Children) child.Arrange(new Rect(index++ * (column + spacing), 0, column, finalSize.Height));
        return finalSize;
    }
}

public sealed class PageMasonry : Panel
{
    public static readonly AttachedProperty<bool> KeepsWithPreviousProperty =
        AvaloniaProperty.RegisterAttached<PageMasonry, Control, bool>("KeepsWithPrevious");

    public static T KeepsWithPrevious<T>(T element, bool keeps = true) where T : Control
    {
        element.SetValue(KeepsWithPreviousProperty, keeps);
        return element;
    }

    private static bool Keeps(Control element) => element.GetValue(KeepsWithPreviousProperty);

    private readonly double minimum, spacing, columnMaximum;
    private readonly int? maxColumns;

    public PageMasonry(double minimum, double spacing = 26, int? maxColumns = null, double? columnMaximum = null)
    {
        this.minimum = minimum;
        this.spacing = spacing;
        this.maxColumns = maxColumns;
        this.columnMaximum = columnMaximum ?? double.PositiveInfinity;
    }

    private (List<Rect> Frames, double Height) Place(double width)
    {
        var blocks = Children.ToList();
        var turns = blocks.Count(block => !Keeps(block));
        var columns = Math.Max(1, Math.Min(turns, PageColumns.Count(width, minimum, spacing, maxColumns)));
        var column = Math.Min(PageColumns.ColumnWidth(width, columns, spacing), columnMaximum);
        var heights = new double[columns];
        var frames = new List<Rect>();
        var placed = 0;
        int? last = null;
        foreach (var block in blocks)
        {
            block.Measure(new Size(column, double.PositiveInfinity));
            var height = block.DesiredSize.Height;
            if (height <= 0 || !block.IsVisible) { frames.Add(new Rect(0, 0, 0, 0)); continue; }
            var turn = Keeps(block) && last is { } previous ? previous : placed++ % columns;
            last = turn;
            var y = heights[turn] > 0 ? heights[turn] + spacing : 0;
            frames.Add(new Rect(turn * (column + spacing), y, column, height));
            heights[turn] = y + height;
        }
        return (frames, heights.Length > 0 ? heights.Max() : 0);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : minimum;
        return new Size(width, Place(width).Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (frames, _) = Place(finalSize.Width);
        for (var i = 0; i < Children.Count; i++) Children[i].Arrange(frames[i]);
        return finalSize;
    }
}

public sealed class AdaptiveGrid : Panel
{
    private readonly double minimum, spacing, rowSpacing;

    public AdaptiveGrid(double minimum, double spacing, double rowSpacing)
    {
        this.minimum = minimum;
        this.spacing = spacing;
        this.rowSpacing = rowSpacing;
    }

    private (int Columns, double Column) Shape(double width)
    {
        var columns = PageColumns.Count(width, minimum, spacing);
        return (columns, PageColumns.ColumnWidth(width, columns, spacing));
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : minimum;
        var (columns, column) = Shape(width);
        double height = 0, line = 0;
        var i = 0;
        foreach (var child in Children)
        {
            child.Measure(new Size(column, double.PositiveInfinity));
            line = Math.Max(line, child.DesiredSize.Height);
            if (++i % columns == 0) { height += line + rowSpacing; line = 0; }
        }
        if (line > 0) height += line + rowSpacing;
        return new Size(width, Math.Max(0, height - rowSpacing));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (columns, column) = Shape(finalSize.Width);
        double y = 0, line = 0;
        var i = 0;
        foreach (var child in Children)
        {
            child.Arrange(new Rect(i % columns * (column + spacing), y, column, child.DesiredSize.Height));
            line = Math.Max(line, child.DesiredSize.Height);
            if (++i % columns == 0) { y += line + rowSpacing; line = 0; }
        }
        return finalSize;
    }
}

public sealed class OneOrTwoColumns : Panel
{
    private readonly bool isTwoColumns;
    private readonly double gap, spacing;

    public OneOrTwoColumns(bool isTwoColumns, double gap, double spacing = 0)
    {
        this.isTwoColumns = isTwoColumns;
        this.gap = gap;
        this.spacing = spacing;
    }

    public static readonly AttachedProperty<bool> InSecondColumnProperty =
        AvaloniaProperty.RegisterAttached<OneOrTwoColumns, Control, bool>("InSecondColumn");

    public static T InSecondColumn<T>(T element) where T : Control
    {
        element.SetValue(InSecondColumnProperty, true);
        return element;
    }

    private (List<Rect> Frames, double Height) Place(double width)
    {
        var column = isTwoColumns ? PageColumns.ColumnWidth(width, 2, gap) : width;
        var heights = new double[2];
        var frames = new List<Rect>();
        foreach (var child in Children)
        {
            child.Measure(new Size(column, double.PositiveInfinity));
            var height = child.DesiredSize.Height;
            if (height <= 0 || !child.IsVisible) { frames.Add(new Rect(0, 0, 0, 0)); continue; }
            var side = isTwoColumns && child.GetValue(InSecondColumnProperty) ? 1 : 0;
            var y = heights[side] > 0 ? heights[side] + spacing : 0;
            frames.Add(new Rect(side * (column + gap), y, column, height));
            heights[side] = y + height;
        }
        return (frames, heights.Max());
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : Metrics.ReadingWidth;
        return new Size(width, Place(width).Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (frames, _) = Place(finalSize.Width);
        for (var i = 0; i < Children.Count; i++) Children[i].Arrange(frames[i]);
        return finalSize;
    }
}
