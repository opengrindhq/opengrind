using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// How many questions a list has, inside a ring that fills as you do them.
public sealed partial class ListRing : Grid
{
    public static SolidColorBrush Track => Palette.RingTrack;

    public ListRing(int done, int total)
    {
        Width = Height = 34;
        // A little done still shows as a little.
        Add(this, 34, 2.6, Track, done > 0 ? Math.Max(0.04, HomeProgress.Fraction(done, total)) : 0);
        var text = total.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var number = Ui.Text(text, text.Length > 3 ? 9 : 11, Palette.Label2, FontWeights.SemiBold);
        number.CharacterSpacing = Font.Tracking(-0.2, 11);
        Microsoft.UI.Xaml.Documents.Typography.SetNumeralAlignment(number, FontNumeralAlignment.Tabular);
        number.HorizontalAlignment = HorizontalAlignment.Center;
        number.VerticalAlignment = VerticalAlignment.Center;
        Children.Add(number);
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    /// A ring in a box `size` wide whose line runs 2 points inside it, and the green arc of `value` over it, from the top.
    public static void Add(Grid box, double size, double line, Brush track, double value)
    {
        // An ellipse draws its line inside its frame, SwiftUI's stroke is centred on the circle: the frame is half a line wider all round.
        var radius = size / 2 - 2;
        var frame = 2 * radius + line;
        box.Children.Add(new Ellipse { Width = frame, Height = frame, Stroke = track, StrokeThickness = line });
        value = Math.Min(1, value);
        if (value <= 0) return;
        if (value >= 0.9999)
        {
            box.Children.Add(new Ellipse { Width = frame, Height = frame, Stroke = Palette.Positive, StrokeThickness = line });
            return;
        }
        var c = size / 2;
        var angle = 2 * Math.PI * value;
        var figure = new PathFigure { StartPoint = new Windows.Foundation.Point(c, c - radius) };
        figure.Segments.Add(new ArcSegment
        {
            Point = new Windows.Foundation.Point(c + radius * Math.Sin(angle), c - radius * Math.Cos(angle)), Size = new Windows.Foundation.Size(radius, radius),
            IsLargeArc = value > 0.5, SweepDirection = SweepDirection.Clockwise,
        });
        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);
        box.Children.Add(new Microsoft.UI.Xaml.Shapes.Path
        {
            Data = geometry, Stroke = Palette.Positive, StrokeThickness = line, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
        });
    }
}

/// A catalog list as one line: its ring, its name and its few words, or how much is done. The whole line opens it. `inset` is how far its
/// hover band reaches past its words, `gap` the room between the ring and the name.
public sealed partial class ListRingRow : PlainButton
{
    /// `marks`: the goal's flag or a pin after the name, where a page doesn't say it another way.
    public ListRingRow(AppModel app, ListView list, double inset = 10, double gap = 13, bool marks = false)
    {
        var (solved, total) = app.CatalogProgress(list);
        var name = app.ShortName(list);
        var line = solved > 0 ? $"{solved:N0} of {total:N0} done" : HomeFile.Shared.Lists.GetValueOrDefault(list.Id)?.Line ?? Format.Count(total, "question");
        var title = Ui.Text(name, 14, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.17, 14);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        var top = new Grid { ColumnSpacing = 6 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var symbol = !marks ? null : app.Progress.Goal?.List == list.Id ? "flag.fill" : app.IsPinnedList(list.Id) ? "pin.fill" : null;
        if (symbol is null)
        {
            Grid.SetColumnSpan(title, 2);
        }
        else
        {
            // After the name, which gives up its end first.
            var mark = Ui.Image(symbol, 10.5, Palette.Label3);
            mark.HorizontalAlignment = HorizontalAlignment.Left;
            Grid.SetColumn(mark, 1);
            top.Children.Add(mark);
            top.SizeChanged += (_, e) => title.MaxWidth = Math.Max(0, e.NewSize.Width - 20);
        }
        top.Children.Add(title);
        var small = Ui.Text(line, 12.5, Palette.Label2);
        Microsoft.UI.Xaml.Documents.Typography.SetNumeralAlignment(small, FontNumeralAlignment.Tabular);
        small.MaxLines = 1;
        small.TextTrimming = TextTrimming.CharacterEllipsis;
        title.LineHeight = 19;
        small.LineHeight = 17;
        title.LineStackingStrategy = small.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        var words = Ui.Column(1, top, small);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = gap };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(words, 1);
        row.Children.Add(new ListRing(solved, total));
        row.Children.Add(words);
        var face = new Border { Height = 51, Padding = new Thickness(inset, 0, inset, 0), CornerRadius = new CornerRadius(10), Child = row };
        Content = face;
        Click += (_, _) => app.Open(new AppModel.Route.List(list.Id));
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised : null);
        ToolTipService.SetToolTip(title, name);
        AutomationProperties.SetName(this, $"{name}, {Format.Count(total, "question")}. {line}");
    }
}
