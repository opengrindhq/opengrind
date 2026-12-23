// Ported whole: the hints, Show solution and Ask Sam (help when stuck) under the problem, its question, the solution across the room's
// window and a Build room's Start over.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Under the problem, at the foot of the problem panel: the hints, none shown until asked for and then one at a time, and Show solution.
/// Practice has no panel of its own on the right: what it held is here, beside what it helps with.
public sealed partial class PracticeHelpFooter : UserControl
{
    private readonly PracticeModel model;
    private readonly bool offersHints;
    private readonly bool offersSolution;
    private readonly string line;
    /// Earlier hints opened again; the others are one line each, so the question keeps its room.
    private readonly HashSet<int> opened = [];
    private readonly ContentPresenter actions = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };

    private bool HasHints => offersHints && model.Hints.Count > 0;
    private bool HasSolution => offersSolution && (model.Build is not null || model.Solution is not null);

    public PracticeHelpFooter(PracticeModel model, bool offersHints = true, bool offersSolution = true, string line = "")
    {
        this.model = model;
        this.offersHints = offersHints;
        this.offersSolution = offersSolution;
        this.line = line;
        IsTabStop = false;
        Draw();
        // Show solution's question, opened by the model (a tour asks for it too) and closed when it is answered.
        void Changed(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PracticeModel.AsksBeforeSolution)) Ask();
        }
        Loaded += (_, _) =>
        {
            model.PropertyChanged += Changed;
            Ask();
        };
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            ask?.Hide();
        };
    }

    /// The Show solution buttons drawn: the row is drawn twice as it fits, and the flyout opens from the one on screen.
    private readonly List<OpenGrindButton> solutionButtons = [];
    private Flyout? ask;

    private void Ask()
    {
        if (!model.AsksBeforeSolution)
        {
            ask?.Hide();
            return;
        }
        if (ask is { IsOpen: true }) return;
        if (solutionButtons.LastOrDefault(b => b.IsLoaded && b.XamlRoot is not null) is not { } button) return;
        ask = new Flyout { Content = new SolutionAsk(model), Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.Top };
        ask.Closed += (_, _) => model.AsksBeforeSolution = false;
        ask.ShowAt(button);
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
            // The newest hint in full; earlier ones a line each, opened again with a click.
            var hints = new StackPanel { Spacing = 6, Padding = new Thickness(16, 12, 16, 0) };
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
        // The row as it fits: every button whole, the hint count the first to go.
        var row = new Grid { Height = 54, Padding = new Thickness(20, 0, 20, 0) };
        row.Children.Add(actions);
        row.SizeChanged += (_, e) => Fit(e.NewSize.Width - 40);
        actions.Content = Actions(showsCount: true);
        column.Children.Add(row);
        Content = column;
    }

    private bool? showsCount;

    private void Fit(double width)
    {
        var full = Actions(showsCount: true);
        full.Measure(new Windows.Foundation.Size(double.PositiveInfinity, 54));
        var fits = full.DesiredSize.Width <= width;
        if (showsCount == fits) return;
        showsCount = fits;
        actions.Content = fits ? full : Actions(showsCount: false);
    }

    private FrameworkElement Actions(bool showsCount)
    {
        var row = new Grid { ColumnSpacing = 10, VerticalAlignment = VerticalAlignment.Center };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        // Help when stuck: only when asked for, never offered by a timer or a count.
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
            solution.Click += (_, _) =>
            {
                if (model.SolutionAsksFirst) model.AsksBeforeSolution = true; else model.OpenSolution();
            };
            solution.Help(model.SolutionStage == PracticeModel.SolutionStageType.Shown ? "Open the solution again"
                : "Opens the solution across the window. The attempt is then saved as solution shown.");
            solutionButtons.Add(solution);
            solution.Loaded += (_, _) => Ask();
            solution.Unloaded += (_, _) => solutionButtons.Remove(solution);
            Grid.SetColumn(solution, 4);
            row.Children.Add(solution);
        }
        return row;
    }

    /// An earlier hint, folded to one line under the newest.
    private static FrameworkElement HintLine(int number, PracticeHint hint, Action open)
    {
        var bulb = Ui.Image("lightbulb.fill", 10, Palette.AccentText);
        bulb.VerticalAlignment = VerticalAlignment.Center;
        var label = new SectionLabel($"Hint {number}", Palette.AccentText) { VerticalAlignment = VerticalAlignment.Center };
        var text = Ui.Text("", 12.5, Palette.Label2);
        foreach (var run in InlineMarkdown.Runs(hint.Text)) text.Inlines.Add(run);
        text.MaxLines = 1;
        text.TextTrimming = TextTrimming.CharacterEllipsis;
        text.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 9.5, Palette.Label3);
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 6, Height = 30, Padding = new Thickness(12, 0, 12, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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

    private static FrameworkElement HintCard(int number, PracticeHint hint)
    {
        var bulb = Ui.Image("lightbulb.fill", 10, Palette.AccentText);
        bulb.VerticalAlignment = VerticalAlignment.Center;
        var label = new SectionLabel($"Hint {number}", Palette.AccentText) { VerticalAlignment = VerticalAlignment.Center };
        var time = Ui.Text(Format.Clock(hint.At), 10.5, Palette.Label3, mono: true);
        time.Help($"Shown {Format.Clock(hint.At)} into the attempt");
        var head = new Grid { ColumnSpacing = 6 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(Ui.Row(6, bulb, label));
        Grid.SetColumn(time, 2);
        head.Children.Add(time);
        var text = Ui.Text("", 13, Palette.Label);
        foreach (var run in InlineMarkdown.Runs(hint.Text)) text.Inlines.Add(run);
        text.TextWrapping = TextWrapping.Wrap;
        text.IsTextSelectionEnabled = true;
        text.LineHeight = 13 * 1.19 + 3;
        return new Border
        {
            Padding = new Thickness(12), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10),
            Child = Ui.Column(6, head, text),
        };
    }
}

/// Show solution's question, the first time in an attempt: the solution opens on the question first, and the attempt is then saved as solution
/// shown. A hint left to show is offered instead.
public sealed partial class SolutionAsk : UserControl
{
    public SolutionAsk(PracticeModel model)
    {
        var title = Ui.Text("Open the solution?", 14, Palette.Label, FontWeights.SemiBold);
        var line = Ui.Text("It opens on the question first. This attempt is then saved as solution shown. Your code stays as it is.", 12.5, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        var buttons = Ui.Row(8);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        buttons.Margin = new Thickness(0, 8, 0, 0);
        if (model.NextHint is not null)
        {
            var hint = new OpenGrindButton(OpenGrindButton.Words("Show a hint instead", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            hint.Click += (_, _) =>
            {
                model.AsksBeforeSolution = false;
                model.RevealNextHint();
            };
            buttons.Children.Add(hint);
        }
        var open = new OpenGrindButton(OpenGrindButton.Words("Open solution", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
        open.Click += (_, _) => model.OpenSolution();
        open.KeyboardAccelerators.Add(new Microsoft.UI.Xaml.Input.KeyboardAccelerator { Key = Windows.System.VirtualKey.Enter });
        buttons.Children.Add(open);
        Content = new StackPanel { Spacing = 6, Width = 320, Children = { title, line, buttons } };
        IsTabStop = false;
    }

    /// The question on screen, for the tour's picture of it: drawn through its own content, as the account's popover is.
    public static FrameworkElement? Shown(AppModel app) =>
        app.Practice is { AsksBeforeSolution: true } && app.XamlRoot is { } root
            ? Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(root).Select(p => p.Child).OfType<FlyoutPresenter>().Select(f => f.Content)
                .OfType<SolutionAsk>().Select(a => a.Content).OfType<FrameworkElement>().FirstOrDefault(e => e.ActualWidth > 0 && e.ActualHeight > 0)
            : null;
}

/// A room's solution across the whole room window. A DSA or SQL one reads the question first, then the hints, the approaches, the code and
/// the mistakes, as a question's page reads it; a Build room's reads its story or its chapter. The room waits underneath as it was; Back or Esc goes back
/// to the code.
public sealed partial class PracticeSolutionWindow : UserControl
{
    public PracticeSolutionWindow(PracticeModel model, AppModel app)
    {
        Content = new Grid { Background = Palette.Base };
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
        _ = Load(model, app);
    }

    private async Task Load(PracticeModel model, AppModel app)
    {
        CatalogQuestion? question = null;
        try { question = await app.LoadCatalogQuestion(model.Problem.Id, fetch: false); } catch { }
        if (model.Build is { } build)
        {
            // A Build room's story or chapter, in the room's format and code language.
            Content = new FullSolutionWindow(app, new PageSolution(model.Problem.Title, HomeFile.Shared.NameOfCategory("build"),
                new PageSolution.Kind.BuildRoom(build, model.Language, question?.BuildStory), build.SolutionPlace) { Back = "Back to your code" }, model.HideSolution);
            return;
        }
        var problem = model.StatementProblem;
        var title = problem.IsIdentityHidden ? "Today's problem" : problem.Title;
        var statement = new StatementContent(title, problem.Statement, problem.Examples, problem.Figures, problem.Constraints, problem.Sql);
        var kind = new PageSolution.Kind.Approaches(new ApproachSolution(question, model.Problem), statement, [.. model.Hints.Select(h => h.Text)]);
        var solution = new PageSolution(title, HomeFile.Shared.NameOfCategory(model.Problem.Sql is null ? "dsa" : "sql"), kind, model.SolutionPlace) { Back = "Back to your code" };
        Content = new FullSolutionWindow(app, solution, model.HideSolution);
    }
}

/// A Build room begun again, in the code panel's top row since it is the code that goes. It asks first. Back leaves with the draft kept;
/// nothing here touches another format or language.
public sealed partial class BuildStartOverButton : UserControl
{
    public BuildStartOverButton(PracticeModel model)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words("Start over", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost,
            OpenGrindButton.Size.Small) { IsEnabled = !model.IsFinished };
        button.Help("Begin this format again in this language. Its draft goes.");
        button.Click += async (_, _) =>
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot, Title = "Start over?", Content = "This format begins again in this language, and its draft goes.",
                PrimaryButtonText = "Start over", CloseButtonText = "Keep going", DefaultButton = ContentDialogButton.Close,
                RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
            };
            try { if (await dialog.ShowAsync() == ContentDialogResult.Primary) await model.StartOverBuild(); } catch { }
        };
        Content = button;
        IsTabStop = false;
    }
}
