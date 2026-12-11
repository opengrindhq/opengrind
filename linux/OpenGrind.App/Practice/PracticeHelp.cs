using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Under the problem, at the foot of the problem panel: progressive hints, Ask Sam, and Show solution.
public sealed class PracticeHelpFooter : UserControl
{
    private readonly PracticeModel model;
    private readonly bool offersHints;
    private readonly bool offersSolution;
    private readonly string line;
    private readonly HashSet<int> opened = [];
    private readonly ContentPresenter actions = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private bool? showsCount;

    private bool HasHints => offersHints && model.Hints.Count > 0;
    private bool HasSolution => offersSolution && (model.Build is not null || model.Solution is not null);

    public PracticeHelpFooter(PracticeModel model, bool offersHints = true, bool offersSolution = true, string line = "")
    {
        this.model = model;
        this.offersHints = offersHints;
        this.offersSolution = offersSolution;
        this.line = line;
        Focusable = false;
        Draw();
    }

    private void Draw()
    {
        if (!HasHints && !HasSolution)
        {
            Content = null;
            return;
        }
        var column = new StackPanel();
        column.Children.Add(Hairline.Make());
        if (HasHints && model.HintsShown.Count > 0)
        {
            var hints = new StackPanel { Spacing = 6, Margin = new Thickness(16, 12, 16, 0) };
            var last = model.HintsShown.Count - 1;
            for (var index = 0; index < model.HintsShown.Count; index++)
            {
                var hint = model.HintsShown[index];
                var i = index;
                if (index == last || opened.Contains(index))
                {
                    var card = HintCard(index + 1, hint);
                    if (index != last) card.Tapped += (_, _) => { opened.Remove(i); Draw(); };
                    hints.Children.Add(card);
                }
                else hints.Children.Add(HintLine(index + 1, hint, () => { opened.Add(i); Draw(); }));
            }
            column.Children.Add(new ScrollViewer { Content = hints, MaxHeight = 260, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        }
        var row = new Border { Height = 54, Padding = new Thickness(20, 0, 20, 0), Child = actions };
        row.SizeChanged += (_, e) => Fit(e.NewSize.Width - 40);
        actions.Content = Actions(showsCount: true);
        column.Children.Add(row);
        Content = column;
    }

    private void Fit(double width)
    {
        var full = Actions(showsCount: true);
        full.Measure(new Size(double.PositiveInfinity, 54));
        var fits = full.DesiredSize.Width <= width;
        if (showsCount == fits) return;
        showsCount = fits;
        actions.Content = fits ? full : Actions(showsCount: false);
    }

    private Control Actions(bool showsCount)
    {
        var row = new Grid { ColumnSpacing = 10, VerticalAlignment = VerticalAlignment.Center };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        if (HasHints)
        {
            if (model.NextHint is not null)
            {
                var show = new OpenGrindButton(OpenGrindButton.Label("lightbulb", model.HintsShown.Count == 0 ? "Show a hint" : $"Show hint {model.HintsShown.Count + 1}",
                    OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium) { IsEnabled = !model.IsFinished };
                show.Click += (_, _) => model.RevealNextHint();
                row.Children.Add(show);
            }
            if (showsCount || model.NextHint is null)
            {
                var count = Ui.Text(model.NextHint is null ? "Every hint shown" : $"{model.HintsShown.Count} of {Format.Count(model.Hints.Count, "hint")}", 12, Palette.Label3);
                count.MaxLines = 1;
                count.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(count, 1);
                row.Children.Add(count);
            }
        }
        else
        {
            var words = Ui.Text(line, 12.5, Palette.Label2);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumnSpan(words, 3);
            row.Children.Add(words);
        }
        if (AppModel.Current is { } app && app.OffersHelp(model))
        {
            var ask = new AskTeacherButton(() => app.AskForHelp(model));
            Grid.SetColumn(ask, 3);
            row.Children.Add(ask);
        }
        if (HasSolution)
        {
            var solution = new OpenGrindButton(OpenGrindButton.Words("Show solution", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium) { IsEnabled = !(model.IsFinished && model.SolutionStage != PracticeModel.SolutionStageType.Shown) };
            solution.Click += (_, _) => model.OpenSolution();
            solution.Help(model.SolutionStage == PracticeModel.SolutionStageType.Shown ? "Open the solution again"
                : "Opens the solution here. The attempt is then saved as solution shown.");
            Grid.SetColumn(solution, 4);
            row.Children.Add(solution);
        }
        return row;
    }

    private static Control HintLine(int number, PracticeHint hint, Action open)
    {
        var bulb = Ui.Image("lightbulb.fill", 10, Palette.AccentText);
        bulb.VerticalAlignment = VerticalAlignment.Center;
        var label = new SectionLabel($"Hint {number}", Palette.AccentText) { VerticalAlignment = VerticalAlignment.Center };
        var text = Ui.Text("", 12.5, Palette.Label2);
        text.Inlines ??= new InlineCollection();
        foreach (var run in InlineMarkdown.Runs(hint.Text)) text.Inlines.Add(run);
        text.MaxLines = 1;
        text.TextTrimming = TextTrimming.CharacterEllipsis;
        text.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 9.5, Palette.Label3);
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 6, Height = 30, Margin = new Thickness(12, 0, 12, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(bulb);
        Grid.SetColumn(label, 1);
        row.Children.Add(label);
        Grid.SetColumn(text, 2);
        row.Children.Add(text);
        Grid.SetColumn(chevron, 3);
        row.Children.Add(chevron);
        var face = new Border { Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Child = row };
        var button = new PlainButton { Content = face };
        button.Click += (_, _) => open();
        button.Help($"Show hint {number} again");
        AutomationProperties.SetName(button, $"Hint {number}: {hint.Text}");
        return button;
    }

    private static Control HintCard(int number, PracticeHint hint)
    {
        var bulb = Ui.Image("lightbulb.fill", 10, Palette.AccentText);
        bulb.VerticalAlignment = VerticalAlignment.Center;
        var label = new SectionLabel($"Hint {number}", Palette.AccentText) { VerticalAlignment = VerticalAlignment.Center };
        var time = Ui.Text(Format.Clock(hint.At), 10.5, Palette.Label3, mono: true);
        time.Help($"Shown {Format.Clock(hint.At)} into the attempt");
        var head = new Grid { ColumnSpacing = 6 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.Children.Add(Ui.Row(6, bulb, label));
        Grid.SetColumn(time, 2);
        head.Children.Add(time);
        var text = new SelectableTextBlock
        {
            FontSize = 13,
            Foreground = Palette.Label,
            FontFamily = Typefaces.Ui(13),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 13 * 1.19 + 3,
        };
        text.Inlines ??= new InlineCollection();
        foreach (var run in InlineMarkdown.Runs(hint.Text)) text.Inlines.Add(run);
        return new Border
        {
            Padding = new Thickness(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Child = Ui.Column(6, head, text),
        };
    }
}

/// A DSA or SQL solution, read in the problem panel's Solution tab.
public sealed class PracticeSolutionPage : UserControl
{
    public PracticeSolutionPage(PracticeModel model, AppModel app)
    {
        Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Margin = new Thickness(20, 18, 20, 0) };
        Focusable = false;
        _ = Load(model, app);
    }

    private async Task Load(PracticeModel model, AppModel app)
    {
        CatalogQuestion? question = null;
        try { question = await app.LoadCatalogQuestion(model.Problem.Id, fetch: false); } catch { }
        var solution = new ApproachSolution(question, model.Problem);
        if (solution.IsEmpty)
        {
            Content = new EmptyNote("doc.text", "No solution yet", "This problem has no written solution.")
            {
                Margin = new Thickness(0, 42, 0, 0),
                VerticalAlignment = VerticalAlignment.Top,
            };
            return;
        }
        Content = new ApproachSolutionView(solution, OpenGrind.Core.RawEnum.Of(model.Language));
    }
}

/// A Build room's Start over button with confirmation sheet.
public sealed class BuildStartOverButton : UserControl
{
    public BuildStartOverButton(PracticeModel model)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words("Start over", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { IsEnabled = !model.IsFinished };
        button.Help("Begin this format again in this language. Its draft goes.");
        button.Click += async (_, _) =>
        {
            if (this.FindAncestorOfType<RootView>() is not { } root) return;
            var confirmed = false;
            var dialog = new SheetDialog(root.SheetLayer);
            var title = Ui.Text("Start over?", 16, Palette.Label, FontWeight.SemiBold);
            var body = Ui.Text("This format begins again in this language, and its draft goes.", 13, Palette.Label2);
            body.TextWrapping = TextWrapping.Wrap;
            var cancel = new OpenGrindButton(OpenGrindButton.Words("Keep going"));
            cancel.Click += (_, _) => dialog.Hide();
            var confirm = new OpenGrindButton(OpenGrindButton.Words("Start over", OpenGrindButton.Kind.Danger), OpenGrindButton.Kind.Danger);
            confirm.Click += (_, _) => { confirmed = true; dialog.Hide(); };
            var actions = Ui.Row(8, cancel, confirm);
            actions.HorizontalAlignment = HorizontalAlignment.Right;
            var card = new Border
            {
                Width = 380,
                Padding = new Thickness(20),
                CornerRadius = new CornerRadius(12),
                Background = Palette.Panel,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                Child = Ui.Column(14, title, body, actions),
            };
            dialog.Present(card);
            await dialog.ShowAsync();
            if (confirmed) await model.StartOverBuild();
        };
        Content = button;
        Focusable = false;
    }
}
