using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;

namespace OpenGrind.App;

/// What the Asked at chart draws from the numbers, kept apart from the views so it can be tested.
public static class AskedAtMonths
{
    /// How far into the shade scale a month's count falls, 0...1, against the busiest month of any company on the page. A logarithm, so a
    /// single report still shows and a busy month does not flatten the rest.
    public static double Shade(int count, int peak)
    {
        if (count <= 0) return 0;
        if (peak <= 1) return 1;
        return Math.Min(1, Math.Log(1 + Math.Min(count, peak)) / Math.Log(1 + peak));
    }

    /// A bar's height: the busiest month fills `tallest`; any month with a report is at least `floor` high.
    public static double BarHeight(int count, int peak, double tallest, double floor = 2)
    {
        if (count <= 0 || peak <= 0) return 0;
        return Math.Max(floor, tallest * count / peak);
    }

    /// The width of the month marks for `count` months in a row that has `available` to give: twelve months or fewer keep the board's
    /// 24 pt cells; a longer run shares a wider strip, so All stays one strip however far back it goes.
    public static double GridWidth(int count, double available)
    {
        if (count <= 12) return count * 24 + Math.Max(0, count - 1) * 4;
        // At least room for 2 pt marks with a 1 pt gap, so ten years of months still fit their column.
        return Math.Max(Math.Min(Math.Max(332, available * 0.3), 520), count * 3 - 1);
    }

    /// The strip's width for `count` months of `cell` points with `gap` between.
    public static double StripWidth(int count, double cell, double gap) => count * cell + Math.Max(0, count - 1) * gap;

    /// The gap between marks, and each mark's width, for `count` months in `width`.
    public static (double Cell, double Gap) Cells(int count, double width)
    {
        if (count <= 0) return (24, 4);
        double gap = count <= 12 ? 4 : count <= 30 ? 3 : 1;
        var cell = (width - (count - 1) * gap) / count;
        // Under 2 pt the mark keeps its exact width rather than rounding up, so the strip never runs past `width` into the columns beside it.
        if (cell < 2) return (Math.Max(0.5, cell), gap);
        return (Math.Min(24, Math.Floor(cell)), gap);
    }
}

public static partial class MonthName
{
    /// What sits under a month on the chart's axis: its name when the calendar names it at this `stride`, and its year at the first month
    /// and at every January. The first month's year is left out when a January follows too closely for both to be read.
    public sealed record AxisMark(string Name, string? Year);

    public static List<AxisMark> Axis(List<string> months, double cell, double gap)
    {
        var stride = LabelStride(months.Count, months.Count * (cell + gap), AxisRoom);
        var pitch = Math.Max(1, cell + gap);
        var firstJanuary = months.FindIndex(m => m.EndsWith("-01", StringComparison.Ordinal));
        return [.. months.Select((month, index) =>
        {
            var parts = month.Split('-').Select(p => int.TryParse(p, out var n) ? (int?)n : null).OfType<int>().ToList();
            var number = parts.Count >= 2 ? parts[1] : 1;
            var name = (number - 1) % stride == 0 ? Short(month) : "";
            string? year = null;
            if (number == 1) year = parts.Count > 0 ? parts[0].ToString(System.Globalization.CultureInfo.InvariantCulture) : null;
            else if (index == 0 && (firstJanuary < 0 || firstJanuary * pitch >= 26)) year = parts.Count > 0 ? parts[0].ToString(System.Globalization.CultureInfo.InvariantCulture) : null;
            return new AxisMark(name, year);
        })];
    }

    /// The room a name needs on this axis: "May" in 10 pt mono and a little air.
    public const double AxisRoom = 22;

    /// The words for a month's mark on hover: "Oct 2026: 3 times", and "so far" for a month that is not over.
    public static string Help(string month, int count, bool current)
    {
        var times = count == 0 ? "not asked" : count == 1 ? "1 time" : $"{count} times";
        return $"{Title(month)}: {times}" + (current ? ", still counting" : "");
    }
}

/// The "All companies" row's months as bars: the busiest month's count above it, the current month dashed because it is still being counted.
public sealed partial class AskedAtBars : Grid
{
    public const double Tallest = 52;
    public const double BarsHeight = 70;

    public AskedAtBars(List<string> months, Dictionary<string, int> counts, double cell, double gap)
    {
        Height = BarsHeight;
        var peak = Math.Max(1, months.Select(m => counts.GetValueOrDefault(m)).DefaultIfEmpty(1).Max());
        var current = months.LastOrDefault();
        var canvas = new Canvas { Width = AskedAtMonths.StripWidth(months.Count, cell, gap), Height = BarsHeight, HorizontalAlignment = HorizontalAlignment.Left };
        var radius = cell >= 10 ? 4 : 1.5;
        for (var i = 0; i < months.Count; i++)
        {
            var month = months[i];
            var count = counts.GetValueOrDefault(month);
            var x = i * (cell + gap);
            var height = AskedAtMonths.BarHeight(count, peak, Tallest);
            if (month == current)
            {
                // Still counting: an outline, as tall as what is in so far.
                var h = Math.Max(5, height);
                var outline = new Rectangle { Width = cell, Height = h, Stroke = Palette.Label3, StrokeThickness = 1, StrokeDashArray = [3, 2], RadiusX = radius, RadiusY = radius };
                Canvas.SetLeft(outline, x);
                Canvas.SetTop(outline, BarsHeight - h);
                canvas.Children.Add(outline);
            }
            else if (count > 0)
            {
                var bar = new Border { Width = cell, Height = height, Background = Palette.AccentColor, CornerRadius = new CornerRadius(radius, radius, 0, 0) };
                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, BarsHeight - height);
                canvas.Children.Add(bar);
                // Only the tallest bar is numbered; the rest are read against it.
                if (count == peak)
                {
                    var number = Ui.Text(count.ToString(System.Globalization.CultureInfo.InvariantCulture), 11, Palette.Label2, mono: true);
                    number.Width = Math.Max(cell, 30);
                    number.TextAlignment = TextAlignment.Center;
                    Canvas.SetLeft(number, x + cell / 2 - number.Width / 2);
                    Canvas.SetTop(number, BarsHeight - height - 15);
                    canvas.Children.Add(number);
                }
            }
        }
        Children.Add(canvas);
        var line = new Rectangle { Height = 1, Fill = Palette.Line2, VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Left, Width = canvas.Width };
        Children.Add(line);
        MonthHelp.Attach(this, months, counts, cell, gap);
        AutomationProperties.SetName(this, "Times asked by month");
        AutomationProperties.SetHelpText(this, string.Join(", ", months.Select(m => $"{MonthName.Title(m)}: {counts.GetValueOrDefault(m)}")));
    }
}

/// A company's months as marks, darker for fewer and lighter for more, the count in each when it fits. The current month is dashed: it is
/// still being counted. A company with no split by month says so.
public sealed partial class AskedAtMarks : Grid
{
    public const double MarksHeight = 24;

    public AskedAtMarks(List<string> months, Dictionary<string, int>? split, int peak, double cell, double gap)
    {
        if (split is null)
        {
            var words = Ui.Text("Not by month", 11.5, Palette.Label3);
            words.MaxLines = 1;
            words.VerticalAlignment = VerticalAlignment.Center;
            Height = MarksHeight;
            Children.Add(words);
            ToolTipService.SetToolTip(this, "This company's times are not split by month");
            AutomationProperties.SetName(this, "No split by month");
            return;
        }
        // One drawing for the whole strip: a canvas of plain shapes, not a control per month.
        var canvas = new Canvas { Width = AskedAtMonths.StripWidth(months.Count, cell, gap), Height = MarksHeight, HorizontalAlignment = HorizontalAlignment.Left };
        var radius = cell >= 10 ? 4 : 1.5;
        for (var i = 0; i < months.Count; i++)
        {
            var month = months[i];
            var count = split.GetValueOrDefault(month);
            var isCurrent = month == months[^1];
            var x = i * (cell + gap);
            var level = AskedAtMonths.Shade(count, peak);
            if (count > 0)
            {
                var mark = new Rectangle { Width = cell, Height = MarksHeight, RadiusX = radius, RadiusY = radius, Fill = Palette.Faded(Palette.AccentColor, Math.Round(0.2 + 0.8 * level, 2)) };
                Canvas.SetLeft(mark, x);
                canvas.Children.Add(mark);
                if (cell >= 17)
                {
                    var number = Ui.Text(count.ToString(System.Globalization.CultureInfo.InvariantCulture), 11, level > 0.6 ? Palette.OnAccent : Palette.Label,
                        level > 0.6 ? FontWeights.Medium : FontWeights.Normal, mono: true);
                    number.Width = cell;
                    number.TextAlignment = TextAlignment.Center;
                    Canvas.SetLeft(number, x);
                    Canvas.SetTop(number, (MarksHeight - 13) / 2);
                    canvas.Children.Add(number);
                }
            }
            else if (!isCurrent)
            {
                var empty = new Rectangle { Width = cell, Height = MarksHeight, RadiusX = radius, RadiusY = radius, Fill = Palette.Raised2 };
                Canvas.SetLeft(empty, x);
                canvas.Children.Add(empty);
            }
            if (isCurrent)
            {
                var outline = new Rectangle { Width = cell, Height = MarksHeight, RadiusX = radius, RadiusY = radius, Stroke = Palette.Label3, StrokeThickness = 1, StrokeDashArray = [3, 2] };
                Canvas.SetLeft(outline, x);
                canvas.Children.Add(outline);
            }
        }
        Children.Add(canvas);
        MonthHelp.Attach(this, months, split, cell, gap);
        AutomationProperties.SetName(this, "Times asked by month");
        AutomationProperties.SetHelpText(this, string.Join(", ", months.Where(m => split.GetValueOrDefault(m) > 0).Select(m => $"{MonthName.Title(m)}: {split[m]}")));
    }
}

/// The month names, then the years, under the marks and bars they line up with.
public sealed partial class AskedAtAxis : StackPanel
{
    public AskedAtAxis(List<string> months, double cell, double gap)
    {
        var marks = MonthName.Axis(months, cell, gap);
        Children.Add(Row([.. marks.Select(m => m.Name)], Palette.Label3, centred: true, cell, gap));
        Children.Add(Row([.. marks.Select(m => m.Year ?? "")], Palette.Label2, centred: false, cell, gap));
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }

    private static Canvas Row(List<string> texts, SolidColorBrush color, bool centred, double cell, double gap)
    {
        // Drawn over a cell of its own width, so a name never widens its column.
        var canvas = new Canvas { Height = 14, Width = AskedAtMonths.StripWidth(texts.Count, cell, gap), HorizontalAlignment = HorizontalAlignment.Left };
        for (var i = 0; i < texts.Count; i++)
        {
            if (texts[i].Length == 0) continue;
            var text = Ui.Text(texts[i], 10, color, mono: true);
            text.MaxLines = 1;
            text.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            var x = i * (cell + gap) + (centred ? (cell - text.DesiredSize.Width) / 2 : 0);
            Canvas.SetLeft(text, x);
            canvas.Children.Add(text);
        }
        return canvas;
    }
}

/// One tooltip for a whole strip of months: the month under the pointer gets it, and only while the pointer is over the strip.
public static class MonthHelp
{
    public static void Attach(FrameworkElement strip, List<string> months, Dictionary<string, int> counts, double cell, double gap)
    {
        var tip = new ToolTip();
        ToolTipService.SetToolTip(strip, tip);
        int? hovered = null;
        strip.PointerMoved += (_, e) =>
        {
            var x = e.GetCurrentPoint(strip).Position.X;
            var pitch = Math.Max(1, cell + gap);
            var index = (int)Math.Floor(x / pitch);
            // The gap after a mark belongs to no month.
            var onMark = x - index * pitch <= cell;
            int? next = onMark && index >= 0 && index < months.Count ? index : null;
            if (next == hovered) return;
            hovered = next;
            if (next is { } i)
            {
                tip.Content = MonthName.Help(months[i], counts.GetValueOrDefault(months[i]), months[i] == months[^1]);
                tip.IsEnabled = true;
            }
            else
            {
                tip.IsOpen = false;
                tip.IsEnabled = false;
            }
        };
        strip.PointerExited += (_, _) => hovered = null;
    }
}
