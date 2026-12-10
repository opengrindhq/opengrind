using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Dossier;

namespace OpenGrind.App;

public sealed record ChapterStep(int Number, string Title, string Help)
{
    public int Id => Number;
}

public static class ChapterStepsExtensions
{
    extension(SystemDesignChapterHTML chapter)
    {
        public List<ChapterStep> ReaderSteps => [.. chapter.Steps.Select(s => new ChapterStep(s.StepNumber, s.Title, $"{s.Title} · {s.Minutes}"))];
    }
}

public sealed class ChapterTabs : Grid
{
    public ChapterTabs(string first, bool readsSolution, Action<bool> select, Action hide)
    {
        Height = 40;
        Margin = new Thickness(20, 0, 20, 0);
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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
        var words = Ui.Text(title, 12.5, on ? Palette.Label : Palette.Label3, on ? FontWeight.SemiBold : FontWeight.Medium);
        var line = new Border { Height = 2, Background = on ? Palette.AccentColor : Brushes.Transparent, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, -6) };
        var face = new Grid { Margin = new Thickness(0, 4, 0, 4) };
        face.Children.Add(words);
        face.Children.Add(line);
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, title);
        return button;
    }
}

public sealed class SolutionReader : Grid
{
    private readonly List<ChapterStep> steps;
    private readonly Func<int?, string> page;
    private readonly double inset;
    private readonly bool arrowKeys;
    private readonly Control? controls;
    private readonly Control? accessory;
    private readonly ContentControl bar = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl footer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly SystemDesignPageView view;
    private int step;
    private bool showsAll;

    public event Action<int, bool>? PlaceChanged;

    public SolutionReader(List<ChapterStep> steps, int step, bool showsAll, Func<int?, string> page, Action<ExpandedFigure> expand, double inset = 20,
        bool arrowKeys = false, Control? controls = null, Control? accessory = null)
    {
        this.steps = steps;
        this.page = page;
        this.inset = inset;
        this.arrowKeys = arrowKeys;
        this.controls = controls;
        this.accessory = accessory;
        this.step = step;
        this.showsAll = showsAll;
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Children.Add(bar);
        var rule = Hairline.Make();
        SetRow(rule, 1);
        Children.Add(rule);
        view = new SystemDesignPageView(page(showsAll ? null : Shown), onExpand: expand);
        SetRow(view, 2);
        Children.Add(view);
        SetRow(footer, 3);
        Children.Add(footer);
        if (arrowKeys)
        {
            KeyDown += (_, e) =>
            {
                if (showsAll || e.KeyModifiers != KeyModifiers.None) return;
                if (e.Key == Key.Left && steps.FirstOrDefault(s => s.Number == Shown - 1) is { } prev) { Go(prev.Number, false); e.Handled = true; }
                else if (e.Key == Key.Right && steps.FirstOrDefault(s => s.Number == Shown + 1) is { } next) { Go(next.Number, false); e.Handled = true; }
            };
        }
        Build();
    }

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
        bar.Content = new ChapterStepBar(steps, Shown, showsAll, number => Go(number, false), () => Go(Shown, !showsAll), inset, controls, accessory);
        footer.Content = showsAll ? null : new ChapterStepFooter(steps, Shown, number => Go(number, false), inset, arrowKeys);
    }
}

public sealed class ChapterStepBar : Grid
{
    public ChapterStepBar(List<ChapterStep> steps, int step, bool showsAll, Action<int> choose, Action toggleAll, double inset = 20,
        Control? controls = null, Control? accessory = null)
    {
        Height = 46;
        Margin = new Thickness(inset, 0, inset, 0);
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var numbers = Ui.Row(6);
        numbers.VerticalAlignment = VerticalAlignment.Center;
        foreach (var item in steps)
        {
            var on = !showsAll && step == item.Number;
            var digit = Ui.Text(item.Number.ToString(CultureInfo.InvariantCulture), 12, on ? Palette.OnAccent : Palette.Label2, FontWeight.SemiBold, mono: true);
            digit.HorizontalAlignment = HorizontalAlignment.Center;
            digit.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border
            {
                Width = 28,
                Height = 26,
                CornerRadius = new CornerRadius(7),
                Child = digit,
                Background = on ? Palette.AccentColor : Palette.Raised,
                BorderBrush = on ? null : Palette.Line,
                BorderThickness = new Thickness(on ? 0 : 1),
            };
            var button = new PlainButton { Content = face, Width = 28, Height = 26 };
            var number = item.Number;
            button.Click += (_, _) => choose(number);
            button.Help(item.Help);
            AutomationProperties.SetName(button, $"Step {item.Number}, {item.Title}");
            numbers.Children.Add(button);
        }
        if (!showsAll && steps.FirstOrDefault(s => s.Number == step) is { } current)
        {
            var title = Ui.Text(current.Title, 12.5, Palette.Label, FontWeight.SemiBold);
            title.MaxLines = 1;
            title.TextTrimming = TextTrimming.CharacterEllipsis;
            title.Margin = new Thickness(8, 0, 0, 0);
            title.VerticalAlignment = VerticalAlignment.Center;
            numbers.Children.Add(title);
        }
        Children.Add(numbers);
        var end = Ui.Row(6);
        end.VerticalAlignment = VerticalAlignment.Center;
        if (controls is not null)
        {
            if (controls.Parent is Panel old) old.Children.Remove(controls);
            end.Children.Add(Ui.Row(10, controls));
        }
        var all = new OpenGrindButton(OpenGrindButton.Words(showsAll ? "One at a time" : "Show all", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        all.Click += (_, _) => toggleAll();
        end.Children.Add(all);
        if (accessory is not null)
        {
            if (accessory.Parent is Panel old) old.Children.Remove(accessory);
            end.Children.Add(accessory);
        }
        SetColumn(end, 1);
        Children.Add(end);
    }
}

public sealed class ChapterStepFooter : StackPanel
{
    public ChapterStepFooter(List<ChapterStep> steps, int step, Action<int> choose, double inset = 20, bool arrowKeys = false)
    {
        var previous = steps.FirstOrDefault(s => s.Number == step - 1);
        var next = steps.FirstOrDefault(s => s.Number == step + 1);
        Children.Add(Hairline.Make());
        var row = new Grid { Height = 46, Margin = new Thickness(inset, 0, inset, 0) };
        if (previous is not null)
        {
            var chevron = Ui.Image("chevron.left", 10, Palette.Label2);
            chevron.FontWeight = FontWeight.Bold;
            var words = OpenGrindButton.Words(previous.Title, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            var back = new OpenGrindButton(Ui.Row(5, chevron, words), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
            };
            back.Click += (_, _) => choose(previous.Number);
            back.Help(arrowKeys ? $"{previous.Title} (←)" : previous.Title);
            row.Children.Add(back);
        }
        if (next is not null)
        {
            var chevron = Ui.Image("chevron.right", 10, Palette.Label);
            chevron.FontWeight = FontWeight.Bold;
            var words = OpenGrindButton.Words(next.Title, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            var forward = new OpenGrindButton(Ui.Row(5, words, chevron), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
            };
            forward.Click += (_, _) => choose(next.Number);
            forward.Help(arrowKeys ? $"{next.Title} (→)" : next.Title);
            row.Children.Add(forward);
        }
        Children.Add(row);
    }
}

public sealed class ChapterShowSolutionFooter : StackPanel
{
    public ChapterShowSolutionFooter(string line, Action? show, bool disabled = false)
    {
        Children.Add(Hairline.Make());
        var row = new Grid { Height = 54, Margin = new Thickness(20, 0, 20, 0) };
        var words = Ui.Text(line, 12.5, Palette.Label2);
        words.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(words);
        if (show is not null)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words("Show solution", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium)
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                IsEnabled = !disabled,
            };
            button.Click += (_, _) => show();
            row.Children.Add(button);
        }
        Children.Add(row);
    }
}
