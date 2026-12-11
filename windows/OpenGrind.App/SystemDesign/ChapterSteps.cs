// Ported in part: every piece but Ask Sam in the question's foot (AskTeacherButton comes with help when stuck, in the rooms).
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// One step of a solution read a step at a time: a system design chapter's phase, or a part of a Build chapter.
/// `Detail` is what the full window's list says under the title: "3 hints", "O(n) time · best", "0–5 min".
public sealed record ChapterStep(int Number, string Title, string Help, string? Detail = null)
{
    public int Id => Number;
}

public static class ChapterStepsExtensions
{
    extension(SystemDesignChapterHTML chapter)
    {
        /// The five phases, as the step bar names them.
        public List<ChapterStep> ReaderSteps => [.. chapter.Steps.Select(s => new ChapterStep(s.StepNumber, s.Title, $"{s.Title} · {s.Minutes}", s.Minutes))];
    }
}

/// The question (or brief) and the solution as two tabs over a practice room's reading panel, with the way to close the solution.
public sealed partial class ChapterTabs : Grid
{
    public ChapterTabs(string first, bool readsSolution, Action<bool> select, Action hide)
    {
        Height = 40;
        Padding = new Thickness(20, 0, 20, 0);
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var tabs = Ui.Row(18, Tab(first, !readsSolution, () => select(false)), Tab("Solution", readsSolution, () => select(true)));
        tabs.VerticalAlignment = VerticalAlignment.Center;
        Children.Add(tabs);
        var close = new OpenGrindButton(OpenGrindButton.Words("Hide solution", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        close.Click += (_, _) => hide();
        SetColumn(close, 2);
        Children.Add(close);
    }

    private static PlainButton Tab(string title, bool on, Action action)
    {
        var words = Ui.Text(title, 12.5, on ? Palette.Label : Palette.Label3, on ? FontWeights.SemiBold : FontWeights.Medium);
        var line = new Border { Height = 2, Background = on ? Palette.AccentColor : null, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, -6) };
        var face = new Grid { Padding = new Thickness(0, 4, 0, 4) };
        face.Children.Add(words);
        face.Children.Add(line);
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, title);
        return button;
    }
}

/// A solution read a step at a time, as every solution in the app is read: the step bar, one step's page or all of them,
/// and the step before and after at the foot. A room and a question's page differ only in what sits around it.
public sealed partial class SolutionReader : Grid
{
    private readonly List<ChapterStep> steps;
    private readonly Func<int?, string> page;
    private readonly double inset;
    private readonly bool arrowKeys;
    private readonly ChapterStepBar bar;
    private readonly ContentPresenter footer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly SystemDesignPageView view;
    private int step;
    private bool showsAll;

    /// Told when the step or the switch between one and all changes, so the page keeps its place.
    public event Action<int, bool>? PlaceChanged;

    public SolutionReader(List<ChapterStep> steps, int step, bool showsAll, Func<int?, string> page, Action<ExpandedFigure> expand, double inset = 20,
        bool arrowKeys = false, UIElement? controls = null, UIElement? accessory = null)
    {
        this.steps = steps;
        this.page = page;
        this.inset = inset;
        this.arrowKeys = arrowKeys;
        this.step = step;
        this.showsAll = showsAll;
        // Made once: `controls` and `accessory` can be in one bar only, and a step button that is clicked keeps the keyboard's focus.
        bar = new ChapterStepBar(steps, Shown, showsAll, number => Go(number, false), () => Go(Shown, !this.showsAll), inset, controls, accessory);
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Children.Add(bar);
        var rule = Hairline.Make();
        SetRow(rule, 1);
        Children.Add(rule);
        view = new SystemDesignPageView(page(showsAll ? null : Shown), onExpand: expand);
        SetRow(view, 2);
        Children.Add(view);
        SetRow(footer, 3);
        Children.Add(footer);
        Build();
    }

    /// A step that a switch of format or language took away reads as the first.
    private int Shown => steps.Any(s => s.Number == step) ? step : steps.FirstOrDefault()?.Number ?? 1;

    private void Go(int to, bool all)
    {
        (step, showsAll) = (to, all);
        view.Show(page(showsAll ? null : Shown));
        Build();
        PlaceChanged?.Invoke(step, showsAll);
    }

    private void Build()
    {
        bar.Show(Shown, showsAll);
        footer.Content = showsAll ? null : new ChapterStepFooter(steps, Shown, number => Go(number, false), inset, arrowKeys);
    }
}

/// The steps as numbers, what the current one is called, and the switch between one and all. `controls` sit before Show all (a code
/// language's switch); `accessory` after it, at the end of the row (the switch to and from the whole window). Made once for its reader and
/// told each new place (`Show`): an element can be in one bar only.
public sealed partial class ChapterStepBar : Grid
{
    private readonly List<ChapterStep> steps;
    private readonly List<(int Number, Border Face, TextBlock Digit)> numbers = [];
    private readonly TextBlock title;
    private readonly TextBlock allWords;

    public ChapterStepBar(List<ChapterStep> steps, int step, bool showsAll, Action<int> choose, Action toggleAll, double inset = 20,
        UIElement? controls = null, UIElement? accessory = null)
    {
        this.steps = steps;
        Height = 46;
        Padding = new Thickness(inset, 0, inset, 0);
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var row = Ui.Row(6);
        row.VerticalAlignment = VerticalAlignment.Center;
        foreach (var item in steps)
        {
            var digit = Ui.Text(item.Number.ToString(System.Globalization.CultureInfo.InvariantCulture), 12, Palette.Label2, FontWeights.SemiBold, mono: true);
            digit.HorizontalAlignment = HorizontalAlignment.Center;
            digit.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border { Width = 28, Height = 26, CornerRadius = new CornerRadius(7), Child = digit };
            var button = new PlainButton { Content = face, Width = 28, Height = 26 };
            var number = item.Number;
            button.Click += (_, _) => choose(number);
            button.Help(item.Help);
            AutomationProperties.SetName(button, $"Step {item.Number}, {item.Title}");
            row.Children.Add(button);
            numbers.Add((number, face, digit));
        }
        title = Ui.Text("", 12.5, Palette.Label, FontWeights.SemiBold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Margin = new Thickness(8, 0, 0, 0);
        title.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(title);
        Children.Add(row);
        var end = Ui.Row(6);
        end.VerticalAlignment = VerticalAlignment.Center;
        if (controls is not null) end.Children.Add(Ui.Row(10, controls));
        allWords = OpenGrindButton.Words("Show all", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        var all = new OpenGrindButton(allWords, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        all.Click += (_, _) => toggleAll();
        end.Children.Add(all);
        if (accessory is not null) end.Children.Add(accessory);
        SetColumn(end, 1);
        Children.Add(end);
        Show(step, showsAll);
    }

    /// The step lit, its name beside the numbers, and the switch's words, for a new place.
    public void Show(int step, bool showsAll)
    {
        foreach (var (number, face, digit) in numbers)
        {
            var on = !showsAll && step == number;
            digit.Foreground = on ? Palette.OnAccent : Palette.Label2;
            face.Background = on ? Palette.AccentColor : Palette.Raised;
            face.BorderBrush = on ? null : Palette.Line;
            face.BorderThickness = new Thickness(on ? 0 : 1);
        }
        var current = showsAll ? null : steps.FirstOrDefault(s => s.Number == step);
        title.Text = current?.Title ?? "";
        title.Visibility = current is null ? Visibility.Collapsed : Visibility.Visible;
        allWords.Text = showsAll ? "One at a time" : "Show all";
    }
}

/// The step before and the step after, at the foot of the page.
public sealed partial class ChapterStepFooter : StackPanel
{
    public ChapterStepFooter(List<ChapterStep> steps, int step, Action<int> choose, double inset = 20, bool arrowKeys = false)
    {
        var previous = steps.FirstOrDefault(s => s.Number == step - 1);
        var next = steps.FirstOrDefault(s => s.Number == step + 1);
        Children.Add(Hairline.Make());
        var row = new Grid { Height = 46, Padding = new Thickness(inset, 0, inset, 0) };
        if (previous is not null)
        {
            var chevron = Ui.Image("chevron.left", 10, Palette.Label2);
            chevron.FontWeight = FontWeights.Bold;
            var words = OpenGrindButton.Words(previous.Title, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            var back = new OpenGrindButton(Ui.Row(5, chevron, words), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center,
            };
            back.Click += (_, _) => choose(previous.Number);
            back.Help(arrowKeys ? $"{previous.Title} (←)" : previous.Title);
            if (arrowKeys) back.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Left });
            row.Children.Add(back);
        }
        if (next is not null)
        {
            var chevron = Ui.Image("chevron.right", 10, Palette.Label);
            chevron.FontWeight = FontWeights.Bold;
            var words = OpenGrindButton.Words(next.Title, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            var forward = new OpenGrindButton(Ui.Row(5, words, chevron), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
            };
            forward.Click += (_, _) => choose(next.Number);
            forward.Help(arrowKeys ? $"{next.Title} (→)" : next.Title);
            if (arrowKeys) forward.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Right });
            row.Children.Add(forward);
        }
        Children.Add(row);
    }
}

/// The foot of the question: "Draw it first, then compare." with Show solution. Ask Sam isn't on Windows yet. With nothing to show there
/// is no foot.
public sealed partial class ChapterShowSolutionFooter : StackPanel
{
    public ChapterShowSolutionFooter(string line, Action? show, bool disabled = false)
    {
        Children.Add(Hairline.Make());
        var row = new Grid { Height = 54, Padding = new Thickness(20, 0, 20, 0) };
        var words = Ui.Text(line, 12.5, Palette.Label2);
        words.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(words);
        if (show is not null)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words("Show solution", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium)
            {
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, IsEnabled = !disabled,
            };
            button.Click += (_, _) => show();
            row.Children.Add(button);
        }
        Children.Add(row);
    }
}
