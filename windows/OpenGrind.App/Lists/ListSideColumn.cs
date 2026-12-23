using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;

namespace OpenGrind.App;

/// Beside an open list's questions: how many are done, and every question as a square, topic by topic. A topic scrolls the list to its
/// questions, and the one on screen is lit. It stays where it is while the questions scroll.
public sealed partial class ListSideColumn : UserControl
{
    /// How far a topic's light reaches past its words.
    public const double Overhang = 10;
    private readonly AppModel app;
    private readonly Action<string> go;
    private readonly StackPanel column = new();
    private readonly ScrollViewer scroller;
    private readonly Dictionary<string, TopicLine> lines = [];
    private string? current;

    /// `go` scrolls the list to a topic. `passWheel` scrolls it by the wheel, for a turn this column has no use for.
    public ListSideColumn(AppModel app, Action<string> go, Action<int> passWheel)
    {
        this.app = app;
        this.go = go;
        IsTabStop = false;
        VerticalAlignment = VerticalAlignment.Top;
        scroller = new ScrollViewer
        {
            Content = column, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        Content = scroller;
        AddHandler(PointerWheelChangedEvent, new PointerEventHandler((_, e) =>
        {
            if (scroller.ScrollableHeight > 0) return;
            passWheel(e.GetCurrentPoint(this).Properties.MouseWheelDelta);
            e.Handled = true;
        }), handledEventsToo: true);
    }

    /// `tiers` is a list with Stretch questions' count of each. `sections` are the tab's, whatever the filters hide; `open` those with a row on the page.
    /// `showsDifficulty`: stories and cards have none to explain.
    public void Show(int done, int total, string? tiers, List<ListOutline.Section> sections, HashSet<string> open, bool showsDifficulty, ListPageLayout layout)
    {
        column.Children.Clear();
        lines.Clear();
        var number = Ui.Text($"{done:N0}", 30, Palette.Label, FontWeights.Bold);
        number.CharacterSpacing = -35;
        number.LineHeight = 34;
        number.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        var rest = Ui.Text($"of {total:N0} done", 14, Palette.Label2);
        rest.VerticalAlignment = VerticalAlignment.Bottom;
        // On the number's baseline.
        rest.Margin = new Thickness(0, 0, 0, 4);
        foreach (var text in new[] { number, rest }) Typography.SetNumeralAlignment(text, FontNumeralAlignment.Tabular);
        var sum = Ui.Row(7, number, rest);
        sum.Margin = new Thickness(Overhang, 6, 0, tiers is null ? 16 : 4);
        AutomationProperties.SetName(sum, $"{done} of {total} done");
        column.Children.Add(sum);
        if (tiers is not null)
        {
            var apart = Ui.Text(tiers, 11, Palette.Label3, mono: true);
            apart.Margin = new Thickness(Overhang, 0, 0, 16);
            column.Children.Add(apart);
        }
        if (sections.Any(s => s.Title is not null))
        {
            foreach (var section in sections)
            {
                if (section.Title is not { } title) continue;
                var line = new TopicLine(title, [.. section.Rows.Select(r => app.SquareMark(r.Id))], layout.TopicName, () => go(title)) { IsEnabled = open.Contains(title) };
                lines[title] = line;
                column.Children.Add(line);
            }
        }
        else
        {
            var marks = sections.SelectMany(s => s.Rows).Select(r => app.SquareMark(r.Id)).ToList();
            column.Children.Add(new ListSquares(marks, new SquareGrid(15, 5))
            {
                MaxWidth = marks.Count <= 60 ? 200 : 300, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(Overhang, 0, Overhang, 0),
            });
        }
        column.Children.Add(Key(showsDifficulty));
        Light(current);
    }

    /// The topic whose questions are on screen.
    public void Light(string? title)
    {
        if (current != title && title is not null && lines.TryGetValue(title, out var now) && scroller.ScrollableHeight > 0) now.StartBringIntoView();
        current = title;
        foreach (var (name, line) in lines) line.IsCurrent = name == title;
    }

    private static StackPanel Key(bool showsDifficulty)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 15, Margin = new Thickness(Overhang, 18, 0, 0) };
        foreach (var (word, ink) in new[] { ("Easy", Palette.SquareEasy), ("Medium", Palette.SquareMedium), ("Hard", Palette.SquareHard), ("Done", Palette.Positive) })
        {
            if (!showsDifficulty && word != "Done") continue;
            var square = new Rectangle { Width = 9, Height = 9, RadiusX = 2.5, RadiusY = 2.5, Fill = ink, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(Ui.Row(6, square, Ui.Text(word, 12, Palette.Label3)));
        }
        return row;
    }

    private sealed partial class TopicLine : PlainButton
    {
        private readonly TextBlock words;
        private readonly Border face;
        private bool isCurrent, hovering;

        public TopicLine(string title, List<SquareMark> marks, double nameWidth, Action go)
        {
            words = Ui.Text(title, 13, Palette.Label2, FontWeights.Medium);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            var row = new Grid { ColumnSpacing = 12 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(nameWidth) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var squares = new ListSquares(marks) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(squares, 1);
            row.Children.Add(words);
            row.Children.Add(squares);
            face = new Border { MinHeight = 28, Padding = new Thickness(Overhang, 5, Overhang, 5), CornerRadius = new CornerRadius(8), Child = row };
            Content = face;
            Click += (_, _) => go();
            Hover.Track(this, (h, _) => { hovering = h; Paint(); });
            AutomationProperties.SetName(this, $"{title}, {ListDetailView.SectionCount(marks.Count(m => m.IsDone), marks.Count)}");
            Paint();
        }

        public bool IsCurrent
        {
            set { isCurrent = value; Paint(); }
        }

        private void Paint()
        {
            face.Background = isCurrent || (hovering && IsEnabled) ? Palette.Raised : null;
            words.Foreground = isCurrent ? Palette.Label : Palette.Label2;
            AutomationProperties.SetItemStatus(this, isCurrent ? "On screen" : "");
        }
    }
}
