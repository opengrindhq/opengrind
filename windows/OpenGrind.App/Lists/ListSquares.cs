using System.Globalization;
using System.Text;
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.Foundation;
#endif

namespace OpenGrind.App;

/// One question of a list as a small square: how hard it is, in the accent's three strengths, or green once it is done.
public readonly record struct SquareMark(SquareMark.StrengthType Strength, bool IsDone)
{
    public enum StrengthType { Easy, Medium, Hard }
}

/// A square as it is drawn. In a very long list one stands for several questions, and its green covers the share of them that is done.
public readonly record struct ListSquare(SquareMark.StrengthType Strength, double Done);

/// Where a list's squares go. Pure, so the lines are tested without a window. Past `MaxLines` lines a square stands for more than one
/// question; null lets them run on.
public sealed record SquareGrid(double Size = 9, double Gap = 3, int? MaxLines = null)
{
    /// How many squares fit side by side.
    public int PerLine(double width) => Math.Max(1, (int)((width + Gap) / (Size + Gap)));

    /// How many questions one square stands for.
    public int QuestionsPerSquare(int count, double width)
    {
        if (MaxLines is not { } most) return 1;
        var room = PerLine(width) * most;
        return Math.Max(1, (count + room - 1) / room);
    }

    public int Lines(int count, double width)
    {
        var share = QuestionsPerSquare(count, width);
        var squares = (count + share - 1) / share;
        var line = PerLine(width);
        return (squares + line - 1) / line;
    }

    public double Height(int count, double width)
    {
        var lines = Lines(count, width);
        return lines == 0 ? 0 : lines * (Size + Gap) - Gap;
    }

    public double Radius => Size < 11 ? 2.5 : Size < 15 ? 3.5 : 4;

    /// The squares to draw at this width. One that stands for several has the strength most of them have, the harder on a tie.
    public List<ListSquare> Squares(IReadOnlyList<SquareMark> marks, double width)
    {
        var share = QuestionsPerSquare(marks.Count, width);
        if (share == 1) return [.. marks.Select(m => new ListSquare(m.Strength, m.IsDone ? 1 : 0))];
        return [.. marks.Chunk(share).Select(part =>
        {
            var strengths = Enum.GetValues<SquareMark.StrengthType>();
            var most = strengths.Max(s => part.Count(m => m.Strength == s));
            return new ListSquare(strengths.Last(s => part.Count(m => m.Strength == s) == most), (double)part.Count(m => m.IsDone) / part.Length);
        })];
    }
}

#if !OG_PURE
/// A list's questions as squares, in the list's order. One shape for each colour, however many questions there are. As wide as it is
/// offered and as tall as the squares need at that width.
public sealed partial class ListSquares : Panel
{
    private readonly IReadOnlyList<SquareMark> marks;
    private readonly SquareGrid grid;
    private readonly Microsoft.UI.Xaml.Shapes.Path[] shapes;
    private int drawnFor = -1;

    public ListSquares(IReadOnlyList<SquareMark> marks, SquareGrid? grid = null)
    {
        this.marks = marks;
        this.grid = grid ?? new SquareGrid();
        shapes = [.. new[] { Palette.SquareEasy, Palette.SquareMedium, Palette.SquareHard, Palette.Positive }.Select(ink => new Microsoft.UI.Xaml.Shapes.Path { Fill = ink })];
        foreach (var shape in shapes) Children.Add(shape);
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : 200;
        if (grid.PerLine(width) != drawnFor)
        {
            drawnFor = grid.PerLine(width);
            Draw(width);
        }
        foreach (var shape in shapes) shape.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return new Size(width, grid.Height(marks.Count, width));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var shape in shapes) shape.Arrange(new Rect(0, 0, shape.DesiredSize.Width, shape.DesiredSize.Height));
        return finalSize;
    }

    private void Draw(double width)
    {
        var step = grid.Size + grid.Gap;
        var text = shapes.Select(_ => new StringBuilder()).ToArray();
        var index = 0;
        foreach (var square in grid.Squares(marks, width))
        {
            var (x, y) = (index % drawnFor * step, index / drawnFor * step);
            index++;
            if (square.Done < 1) Add(text[(int)square.Strength], x, y, grid.Size);
            if (square.Done > 0) Add(text[^1], x, y, grid.Size * square.Done);
        }
        for (var i = 0; i < shapes.Length; i++)
            shapes[i].Data = text[i].Length == 0 ? null : (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), text[i].ToString());
    }

    /// The left `width` of a square: its right corners are square when it isn't whole.
    private void Add(StringBuilder text, double x, double y, double width)
    {
        var r = Math.Min(grid.Radius, width);
        var end = width < grid.Size ? 0 : r;
        var (right, bottom) = (x + width, y + grid.Size);
        text.Append(CultureInfo.InvariantCulture,
            $"M{x + r},{y}L{right - end},{y}A{end},{end} 0 0 1 {right},{y + end}L{right},{bottom - end}A{end},{end} 0 0 1 {right - end},{bottom}L{x + r},{bottom}A{r},{r} 0 0 1 {x},{bottom - r}L{x},{y + r}A{r},{r} 0 0 1 {x + r},{y}Z");
    }
}

public sealed partial class AppModel
{
    /// A question's square. A story and a card have no difficulty, so theirs is the lightest.
    public SquareMark SquareMark(string id)
    {
        var shows = WorkKindOf(id) is { } kind && ListDetailView.RowShowsDifficulty(kind);
        var strength = (shows ? RowDifficulty(id) : null) switch
        {
            Difficulty.Medium => OpenGrind.App.SquareMark.StrengthType.Medium,
            Difficulty.Hard => OpenGrind.App.SquareMark.StrengthType.Hard,
            _ => OpenGrind.App.SquareMark.StrengthType.Easy,
        };
        return new SquareMark(strength, IsDone(id));
    }

    /// A list's squares in its page's order, a question listed twice once.
    public List<SquareMark> Squares(ListView list) => [.. Placements(list).Select(p => p.Item.Id).Distinct().Select(SquareMark)];
}
#endif
