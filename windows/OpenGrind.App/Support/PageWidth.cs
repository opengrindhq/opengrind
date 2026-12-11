// Ported in part: the columns a width holds, the table widths, rows in as many columns as it holds (long lists draw only the rows near the screen) and blocks of
// different heights in columns. Missing: nothing but what the other pages add as they need it.
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace OpenGrind.App;

/// How many columns a width holds. Pure, so the rule is tested without a window.
public static class PageColumns
{
    public static int Count(double width, double minimum, double spacing, int? maxColumns = null)
    {
        if (!double.IsFinite(width)) return 1;
        var fits = Math.Max(1, (int)((width + spacing) / (minimum + spacing)));
        return maxColumns is { } m ? Math.Min(fits, Math.Max(1, m)) : fits;
    }

    /// Each column's width when `count` of them share `width`.
    public static double ColumnWidth(double width, int count, double spacing) => Math.Max(0, (width - spacing * (count - 1)) / count);
}

/// What a table does with width past what it needs. Short columns (difficulty, last asked, a row's state) keep theirs. A name is short next
/// to a wide window and a row can name only three companies, so no column can fill a wide row, and whichever took the width would be a hole.
/// Up to a point the blank is shared out, most of it to the companies. Past it the questions go side by side.
public static class TableColumns
{
    /// A question side by side with another has at least this: a whole name, a difficulty, companies and a date.
    public const double ColumnMinimum = 720;
    public const double ColumnGap = 32;

    /// How many questions go side by side in a row this wide: always one, across the page's whole width, since 11 Nov.
    public static int Columns(double rowWidth) => 1;

    /// The width of one question's place in a row this wide: all of it.
    public static double Cell(double rowWidth) => rowWidth;

    /// The row width up to which a table's columns are as they always were.
    public const double Comfortable = 1000;
    /// Of the width past that, what the companies take in a table with a column after them. The name takes the rest.
    public const double CompaniesShare = 0.7;
    /// The same in a list, whose rows end in the companies: blank there has nothing after it, so they can take more.
    public const double ListCompaniesShare = 0.85;

    public static double Companies(double baseWidth, double rowWidth) => baseWidth + Math.Max(0, rowWidth - Comfortable) * CompaniesShare;

    /// A list's rows, which have no room to give below a comfortable width.
    public static double ListCompanies(double rowWidth) => 220 + Math.Max(0, rowWidth - Comfortable) * ListCompaniesShare;
}

/// What a `RowGrid` draws between its rows.
public sealed record RowRule
{
    public enum Kind { Between, Below, None }
    public Kind Shape { get; init; }
    public double Inset { get; init; }
    public double? Trailing { get; init; }

    /// A hairline over each row after the first line of them, in by this much, and at its right end by `trailing` if that is given.
    public static RowRule Between(double inset = 14, double? trailing = null) => new() { Shape = Kind.Between, Inset = inset, Trailing = trailing };
    /// A hairline under every row.
    public static readonly RowRule Below = new() { Shape = Kind.Below };
    /// The same, in from each side of the row by `inset`: for rows that reach past the page's column so their hover does.
    public static RowRule BelowIn(double inset) => new() { Shape = Kind.Below, Inset = inset };
    public static readonly RowRule None = new() { Shape = Kind.None };
}

/// Rows in as many columns as the width holds, keeping the look of one list. With a `rowHeight` only the rows near the screen are drawn, so a long
/// list costs what it shows: the rows are of that height, and the page's scroll viewer says which are near. Without one every row is drawn.
public sealed partial class RowGrid : Grid
{
    private readonly int count;
    private readonly Func<int, FrameworkElement> make;
    private readonly RowRule rule;
    private readonly double rowSpacing, minimum, spacing, rowHeight;
    private readonly bool isVirtual;
    private readonly int? maxColumns;
    /// A line down the middle of the gap between columns, for a grid with no gap, whose rows would otherwise read across into the next column's.
    private readonly bool columnRule;
    /// Off, columns line up with those of the grids around it however few rows this one has. On, what there is fills the width.
    private readonly bool fillsWidth;
    // At the top: a list shorter than the view would otherwise sit in its middle.
    private readonly Canvas canvas = new() { VerticalAlignment = VerticalAlignment.Top };
    private readonly Dictionary<int, List<FrameworkElement>> realized = [];
    private ScrollViewer? scroller;
    private int columns;
    private double width;

    public RowGrid(int count, Func<int, FrameworkElement> make, RowRule? rule = null, double rowSpacing = 0, double minimum = Metrics.RowColumnMinimum,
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
            Loaded += (_, _) => Hook();
            Unloaded += (_, _) => Unhook();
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

    /// Where a line starts, counted from the top of the grid.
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
        for (var c = 0; c < columns; c++) ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var line = 0; line < Lines; line++) RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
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

    private FrameworkElement BelowRule()
    {
        var line = Hairline.Make();
        line.Margin = new Thickness(rule.Inset, 0, rule.Inset, 0);
        return line;
    }

    private FrameworkElement Rule()
    {
        var line = Hairline.Make();
        line.Margin = new Thickness(rule.Inset, 0, rule.Trailing ?? rule.Inset, 0);
        return line;
    }

    // Only the rows near the screen

    private void Hook()
    {
        DependencyObject? parent = this;
        while (parent is not null and not ScrollViewer) parent = VisualTreeHelper.GetParent(parent);
        scroller = parent as ScrollViewer;
        if (scroller is null) return;
        scroller.ViewChanged += Moved;
        scroller.SizeChanged += Resized;
        Realize();
    }

    private void Unhook()
    {
        if (scroller is null) return;
        scroller.ViewChanged -= Moved;
        scroller.SizeChanged -= Resized;
        scroller = null;
    }

    private void Moved(object? sender, ScrollViewerViewChangedEventArgs e) => Realize();
    private void Resized(object sender, SizeChangedEventArgs e) => Realize();

    private void Realize()
    {
        if (!isVirtual || columns == 0 || Lines == 0) return;
        double viewTop = 0, viewBottom = 1200;
        if (scroller is not null && IsLoaded)
        {
            var top = TransformToVisual(scroller).TransformPoint(new Point(0, 0)).Y;
            viewTop = -top;
            viewBottom = -top + Math.Max(scroller.ViewportHeight, 400);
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
            var elements = new List<FrameworkElement>();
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

/// Views side by side, each an equal share of the width whatever it holds, so `count` places line up from one row to the next however few are filled.
public sealed partial class EqualColumns : Panel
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

/// Blocks of different heights in as many columns as the width holds, each in the next column in turn, so blocks keep their order across and
/// down and one that grows sends no other to a different column. Works its columns out from the width it is offered, so there is nothing to
/// measure first and nothing moves after the first frame. A block marked `KeepsWithPrevious` goes under the one before it, in its column, and takes
/// no turn: blocks that are read as one stay in one column.
public sealed partial class PageMasonry : Panel
{
    public static readonly DependencyProperty KeepsWithPreviousProperty =
        DependencyProperty.RegisterAttached("KeepsWithPrevious", typeof(bool), typeof(PageMasonry), new PropertyMetadata(false));

    /// In a `PageMasonry`: under the block before it, in the same column, taking no turn.
    public static T KeepsWithPrevious<T>(T element, bool keeps = true) where T : DependencyObject
    {
        element.SetValue(KeepsWithPreviousProperty, keeps);
        return element;
    }

    private static bool Keeps(DependencyObject element) => (bool)element.GetValue(KeepsWithPreviousProperty);

    private readonly double minimum, spacing, columnMaximum;
    private readonly int? maxColumns;

    public PageMasonry(double minimum, double spacing = 26, int? maxColumns = null, double? columnMaximum = null)
    {
        this.minimum = minimum;
        this.spacing = spacing;
        this.maxColumns = maxColumns;
        this.columnMaximum = columnMaximum ?? double.PositiveInfinity;
    }

    private (List<Rect> Frames, double Height) Place(double width, bool measure)
    {
        var blocks = Children.Cast<FrameworkElement>().ToList();
        // Never more columns than blocks that take a turn, so what there is fills the width.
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
            // Something with nothing to show doesn't take a place or a gap.
            if (height <= 0 || block.Visibility == Visibility.Collapsed) { frames.Add(new Rect(0, 0, 0, 0)); continue; }
            int turn;
            if (Keeps(block) && last is { } previous) turn = previous;
            else turn = placed++ % columns;
            last = turn;
            var y = heights[turn] > 0 ? heights[turn] + spacing : 0;
            frames.Add(new Rect(turn * (column + spacing), y, column, height));
            heights[turn] = y + height;
        }
        return (frames, heights.Max());
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : minimum;
        var (_, height) = Place(width, true);
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (frames, _) = Place(finalSize.Width, false);
        var blocks = Children.Cast<FrameworkElement>().ToList();
        for (var i = 0; i < blocks.Count; i++) blocks[i].Arrange(frames[i]);
        return finalSize;
    }
}

/// Equal columns as many as a minimum width holds, the way SwiftUI's `GridItem(.adaptive(minimum:))` lays them out: each as wide as the
/// width left over, shared out.
public sealed partial class AdaptiveGrid : Panel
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

/// Views one under the other, or in two columns with those marked `InSecondColumn()` on the right. The same views either way, so
/// crossing the width keeps what they hold: the caret in a field, a row left open, what they have loaded.
public sealed partial class OneOrTwoColumns : Panel
{
    private readonly bool isTwoColumns;
    private readonly double gap, spacing;

    public OneOrTwoColumns(bool isTwoColumns, double gap, double spacing = 0)
    {
        this.isTwoColumns = isTwoColumns;
        this.gap = gap;
        this.spacing = spacing;
    }

    public static readonly DependencyProperty InSecondColumnProperty =
        DependencyProperty.RegisterAttached("InSecondColumn", typeof(bool), typeof(OneOrTwoColumns), new PropertyMetadata(false));

    /// In a `OneOrTwoColumns`: on the right when there are two.
    public static T InSecondColumn<T>(T element) where T : DependencyObject
    {
        element.SetValue(InSecondColumnProperty, true);
        return element;
    }

    private (List<Rect> Frames, double Height) Place(double width)
    {
        var column = isTwoColumns ? PageColumns.ColumnWidth(width, 2, gap) : width;
        var heights = new double[2];
        var frames = new List<Rect>();
        foreach (var child in Children.Cast<FrameworkElement>())
        {
            child.Measure(new Size(column, double.PositiveInfinity));
            var height = child.DesiredSize.Height;
            // Something with nothing to show doesn't take a gap.
            if (height <= 0 || child.Visibility == Visibility.Collapsed) { frames.Add(new Rect(0, 0, 0, 0)); continue; }
            var side = isTwoColumns && (bool)child.GetValue(InSecondColumnProperty) ? 1 : 0;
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
        var children = Children.Cast<FrameworkElement>().ToList();
        for (var i = 0; i < children.Count; i++) children[i].Arrange(frames[i]);
        return finalSize;
    }
}
