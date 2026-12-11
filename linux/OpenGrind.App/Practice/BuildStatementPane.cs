using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The statement panel of a Build room, built from the blueprint for the format chosen. statement.md stays on the question's page.
public sealed class BuildStatementPane : UserControl
{
    private readonly PracticeModel model;
    private readonly BuildRoom build;
    private readonly AppModel app;
    private readonly RoomLayoutState? layout;
    private readonly ContentPresenter head = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private string? shownStage;
    private bool? shownSolution;

    public BuildStatementPane(PracticeModel model, BuildRoom build, AppModel app, RoomLayoutState? layout)
    {
        this.model = model;
        this.build = build;
        this.app = app;
        this.layout = layout;
        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        page.Children.Add(head);
        Grid.SetRow(body, 1);
        page.Children.Add(body);
        Content = page;
        Focusable = false;
        AttachedToVisualTree += (_, _) =>
        {
            build.PropertyChanged -= Changed;
            build.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            if (layout is not null)
            {
                layout.PropertyChanged -= LayoutChanged;
                layout.PropertyChanged += LayoutChanged;
            }
            Draw(force: true);
            SolutionOpenChanged();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            build.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
            if (layout is not null) layout.PropertyChanged -= LayoutChanged;
        };
        Draw(force: true);
        SolutionOpenChanged();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(BuildRoom.SolutionOpen)) SolutionOpenChanged();
        if (e.PropertyName is nameof(BuildRoom.Progress) or nameof(BuildRoom.SolutionOpen) or nameof(BuildRoom.ReadsSolution) or nameof(BuildRoom.Revealed))
            Draw(force: e.PropertyName != nameof(BuildRoom.Progress) || build.Progress.Stage != shownStage);
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PracticeModel.HintsShown) or nameof(PracticeModel.SolutionStage) or nameof(PracticeModel.IsFinished) or nameof(PracticeModel.Drafts))
            Draw(force: true);
        if (e.PropertyName == nameof(PracticeModel.Solved)) head.Content = Head();
    }

    private void LayoutChanged(object? sender, PropertyChangedEventArgs e) => head.Content = Head();

    private void SolutionOpenChanged()
    {
        if (layout is null) return;
        if (build.SolutionOpen)
        {
            layout.Reading = true;
            layout.Alone = true;
        }
        else
        {
            layout.Alone = false;
            if (layout.Reading) layout.Reading = false;
        }
    }

    private void Draw(bool force)
    {
        head.Content = Head();
        var solution = build.SolutionOpen && build.ReadsSolution;
        if (!force && shownSolution == solution) return;
        shownSolution = solution;
        shownStage = build.Progress.Stage;

        var column = new Grid();
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        if (build.SolutionOpen)
            column.Children.Add(Ui.Column(0, new ChapterTabs("Brief", build.ReadsSolution, reads => build.ReadsSolution = reads, model.HideSolution), Hairline.Make()));

        Control main;
        if (solution)
        {
            main = SolutionPage();
        }
        else
        {
            var brief = new Grid();
            brief.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            brief.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            brief.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            if (build.Format == BuildFormat.Implementation)
            {
                var rail = StageRail();
                rail.Margin = new Thickness(20, 0, 20, 10);
                brief.Children.Add(rail);
            }
            Control text = build.Format == BuildFormat.Classic ? ClassicBrief() : new StatementView(build.Statement(model.Language), StatementHTML.Style.Pane);
            Grid.SetRow(text, 1);
            brief.Children.Add(text);
            if (build.Format != BuildFormat.Classic && Foot() is { } foot)
            {
                Grid.SetRow(foot, 2);
                brief.Children.Add(foot);
            }
            main = brief;
            var help = new PracticeHelpFooter(model, offersHints: build.Format != BuildFormat.Classic, offersSolution: !build.SolutionOpen,
                line: build.Format == BuildFormat.Classic ? "Design it first, then compare." : "Write it first, then compare.");
            Grid.SetRow(help, 2);
            column.Children.Add(help);
        }
        Grid.SetRow(main, 1);
        column.Children.Add(main);
        body.Content = column;
    }

    private Control Head()
    {
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var lead = Ui.Row(8, Ui.Text(build.Format.Title, 12, Palette.Label3, FontWeight.Medium), new DifficultyPill(model.Problem.Difficulty));
        if (model.ShowsSolved) lead.Children.Add(new SolvedPill());
        lead.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(lead);
        var tail = Ui.Row(8);
        tail.VerticalAlignment = VerticalAlignment.Center;
        if (layout is not null && build.SolutionOpen)
        {
            var toggle = new OpenGrindButton(OpenGrindButton.Words(layout.Alone ? "Show code" : "Hide code", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            toggle.Click += (_, _) => layout.Alone = !layout.Alone;
            toggle.Help(layout.Alone ? "Show the code beside the solution" : "Read the solution across the whole room");
            tail.Children.Add(toggle);
        }
        if (layout is { Alone: false }) tail.Children.Add(new ReadToggle(layout));
        Grid.SetColumn(tail, 2);
        row.Children.Add(tail);
        return new Border { Padding = new Thickness(20, 14, 20, 10), Child = row };
    }

    private Control? Foot()
    {
        var stubs = build.NewMethodStubs(model.Language);
        if (stubs is null && !build.Progress.CanSkip) return null;
        var row = new Grid { Height = 44 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        if (stubs is not null)
        {
            var words = OpenGrindButton.Label("doc.on.doc", "Copy new methods", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            var copy = new OpenGrindButton(words, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            copy.Click += async (_, _) =>
            {
                try
                {
                    if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
                        await clipboard.SetTextAsync(stubs);
                    copy.Content = OpenGrindButton.Label("checkmark", "Copied", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                }
                catch (Exception ex) { Log.Error($"Copy stubs failed: {ex.Message}"); }
            };
            row.Children.Add(copy);
        }
        if (build.Progress.CanSkip)
        {
            var skip = new OpenGrindButton(OpenGrindButton.Words("Skip this stage", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost,
                OpenGrindButton.Size.Small)
            {
                IsEnabled = !model.IsFinished,
                VerticalAlignment = VerticalAlignment.Center,
            };
            skip.Click += (_, _) => model.SkipStage();
            skip.Help("Opens the next stage. This attempt then can't count as solved.");
            Grid.SetColumn(skip, 2);
            row.Children.Add(skip);
        }
        return Ui.Column(0, Hairline.Make(), new Border { Padding = new Thickness(14, 0, 14, 0), Child = row });
    }

    private Control StageRail()
    {
        var stages = build.Blueprint.Stages;
        var current = build.Progress.CurrentIndex ?? 0;
        var marks = new Grid { ColumnSpacing = 4 };
        for (var index = 0; index < stages.Count; index++)
        {
            marks.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var stage = stages[index];
            var fill = index == current ? Palette.AccentColor : index > current ? Palette.Fill : build.Progress.Skipped.Contains(stage.Id) ? Palette.Glyph3 : Palette.Positive;
            var bar = new Rectangle { Height = 3, RadiusX = 1.5, RadiusY = 1.5, Fill = fill };
            Grid.SetColumn(bar, index);
            marks.Children.Add(bar);
        }
        var column = Ui.Column(6, marks);
        if (build.Progress.CurrentStage is { } now)
        {
            var title = Ui.Text(now.Title, 12, Palette.Label, FontWeight.Medium);
            title.MaxLines = 1;
            title.TextTrimming = TextTrimming.CharacterEllipsis;
            column.Children.Add(Ui.Row(5, Ui.Text($"Stage {current + 1} of {stages.Count}", 11, Palette.Label3, FontWeight.Medium, mono: true), title));
        }
        return column;
    }

    private Control ClassicBrief()
    {
        var list = new StackPanel { Spacing = 14 };
        var opener = new SelectableTextBlock { Text = build.Blueprint.Scenario.Opener, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(opener, 19, FontWeight.Bold);
        list.Children.Add(opener);
        foreach (var requirement in build.Told)
        {
            var text = new SelectableTextBlock { Text = requirement.Text, Foreground = Palette.Label2, TextWrapping = TextWrapping.Wrap };
            Font.Ui(text, 13);
            list.Children.Add(text);
        }
        foreach (var item in build.Reveals.Take(build.Revealed)) list.Children.Add(RevealCard(item));

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.Children.Add(new ScrollViewer { Content = new Border { Padding = new Thickness(20, 6, 20, 20), Child = list } });

        var foot = new Grid { Height = 44 };
        if (build.Reveals.Skip(build.Revealed).FirstOrDefault() is { } next)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(next.Answer is null ? "Next twist" : "Next requirement", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                IsEnabled = !model.IsFinished,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
            };
            button.Click += (_, _) => model.RevealNext();
            foot.Children.Add(button);
        }
        else
        {
            var done = Ui.Text("That's everything an interviewer would add.", 12, Palette.Label3);
            done.VerticalAlignment = VerticalAlignment.Center;
            foot.Children.Add(done);
        }
        var bottom = Ui.Column(0, Hairline.Make(), new Border { Padding = new Thickness(14, 0, 14, 0), Child = foot });
        Grid.SetRow(bottom, 1);
        grid.Children.Add(bottom);
        return grid;
    }

    private static Control RevealCard(BuildRoom.Reveal item)
    {
        var column = Ui.Column(6);
        var line = new SelectableTextBlock { Text = item.Line, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Ui(line, 13, FontWeight.Medium);
        column.Children.Add(line);
        if (item.Answer is { } answer)
        {
            var text = new SelectableTextBlock { Text = answer, Foreground = Palette.Label2, TextWrapping = TextWrapping.Wrap };
            Font.Ui(text, 13);
            column.Children.Add(text);
        }
        if (item.ListenFor.Count > 0)
        {
            var points = Ui.Column(3, new SectionLabel("A strong answer touches"));
            foreach (var point in item.ListenFor)
            {
                var text = Ui.Text(point, 12, Palette.Label3);
                text.TextWrapping = TextWrapping.Wrap;
                points.Children.Add(text);
            }
            points.Margin = new Thickness(0, 2, 0, 0);
            column.Children.Add(points);
        }
        return new Border
        {
            Padding = new Thickness(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Child = column,
        };
    }

    private Control SolutionPage()
    {
        if (!build.HasSolution) return NoSolutionYet.Make();
        var steps = build.SolutionSteps(model.Language).Select(s => new ChapterStep(s.Number, s.Title, s.Title)).ToList();
        Control? note = BuildSolution.LacksNote(RawEnum.Of(model.Language), build.Solution(model.Language).Language) is { } words
            ? Ui.Text(words, 12, Palette.Label3) : null;
        var reader = new SolutionReader(steps, build.SolutionStep, build.ShowsAllSteps, step => build.SolutionPage(model.Language, step),
            figure => build.ExpandedFigure = figure, controls: note);
        reader.PlaceChanged += (step, all) =>
        {
            build.SolutionStep = step;
            build.ShowsAllSteps = all;
        };
        return reader;
    }
}
