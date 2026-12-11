using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the statement panel reads: the interview room, or a practice attempt.
public interface IStatementSource
{
    ProblemPresentation StatementProblem { get; }
    bool IsStatementRevealed { get; }
    string PresenterName { get; }
    QuestionFlagSubject? FlagSubject => null;
    string? Overview => null;
}

public sealed partial class InterviewModel : IStatementSource
{
    public ProblemPresentation StatementProblem
    {
        get
        {
            if (Setup.Problem.BuildRound is not { } round) return State.Problem;
            var problem = State.Problem with { };
            var stage = Snapshot.BuildStage ?? Setup.Problem.Build?.Stages.FirstOrDefault()?.Id;
            problem.Statement = BuildSpec.Markdown(Setup.Problem, round.Format, stage, Setup.Language);
            problem.Examples = BuildSpec.Examples(Setup.Problem, round.Format, stage);
            return problem;
        }
    }
    public bool IsStatementRevealed => Snapshot.ProblemRevealed;
    public string PresenterName => Setup.InterviewerName;
    public QuestionFlagSubject? FlagSubject =>
        FlagOffer?.InRoom(State.Problem.IsIdentityHidden, Snapshot.LatestRun?.FirstFailedTest, OpenedAt);
}

public sealed partial class PracticeModel : IStatementSource
{
    public ProblemPresentation StatementProblem => Presentation;
    public bool IsStatementRevealed => true;
    public string PresenterName => "Practice";
    public QuestionFlagSubject? FlagSubject =>
        FlagOffer?.InRoom(Presentation.IsIdentityHidden, LastResult?.Result.FirstFailedTest, StartedAt);
}

/// The problem statement, examples and constraints in the left panel, with Read toggle, Flag icon, Question/Solution tabs, and hints footer.
public sealed class StatementPane : UserControl
{
    /// Plugged in by BuildStatementPane (Task 4) and CodebaseTaskPane (Task 5) once ported.
    internal static Func<PracticeModel, BuildRoom, AppModel, RoomLayoutState?, Control>? BuildPaneFactory;
    internal static Func<PracticeModel, CodebaseRoom, AppModel, RoomLayoutState?, Control>? CodebasePaneFactory;

    private readonly IStatementSource model;
    private readonly AppModel app;
    private readonly RoomLayoutState? layout;
    private readonly RoomFlagging? flagging;
    private readonly Grid page = new();
    private readonly ContentPresenter tabs = new();
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter foot = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter flag = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentControl solvedPill = new() { Focusable = false, VerticalAlignment = VerticalAlignment.Center };
    private StatementView? statement;
    private Control? solutionPage;
    private bool? showingSolution;
    private (bool Revealed, string? Stage)? drawnFor;

    public StatementPane(IStatementSource model, AppModel app, RoomLayoutState? layout, RoomFlagging? flagging = null)
    {
        this.model = model;
        this.app = app;
        this.layout = layout;
        this.flagging = flagging;
        Focusable = false;

        if (model is PracticeModel { Codebase: { } codebase } codebasePractice && CodebasePaneFactory is not null)
        {
            Content = CodebasePaneFactory(codebasePractice, codebase, app, layout);
            return;
        }
        if (model is PracticeModel { Build: { } build } buildPractice && BuildPaneFactory is not null)
        {
            Content = BuildPaneFactory(buildPractice, build, app, layout);
            return;
        }

        if (model is InterviewModel room)
        {
            Draw(room);
            AttachedToVisualTree += (_, _) => { room.PropertyChanged -= RoomChanged; room.PropertyChanged += RoomChanged; };
            DetachedFromVisualTree += (_, _) => room.PropertyChanged -= RoomChanged;
        }
        else
        {
            Content = Statement();
        }
        if (model is PracticeModel watched)
        {
            AttachedToVisualTree += (_, _) => { watched.PropertyChanged -= Changed; watched.PropertyChanged += Changed; };
            DetachedFromVisualTree += (_, _) => watched.PropertyChanged -= Changed;
        }
        if (flagging is not null)
        {
            AttachedToVisualTree += (_, _) => { app.PropertyChanged -= FlagsChanged; app.PropertyChanged += FlagsChanged; };
            DetachedFromVisualTree += (_, _) => app.PropertyChanged -= FlagsChanged;
        }
    }

    private void ShowSolved() => solvedPill.Content = model is PracticeModel { ShowsSolved: true } ? new SolvedPill() : null;

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.Solved)) ShowSolved();
        if (e.PropertyName is nameof(PracticeModel.SolutionOpen) or nameof(PracticeModel.ReadsSolution)) ShowBody();
        else if (e.PropertyName is nameof(PracticeModel.HintsShown) or nameof(PracticeModel.SolutionStage) or nameof(PracticeModel.IsFinished)) ShowFoot();
    }

    private void RoomChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not InterviewModel room) return;
        if (e.PropertyName is nameof(InterviewModel.Snapshot) or nameof(InterviewModel.State)) Draw(room);
        if (e.PropertyName == nameof(InterviewModel.Snapshot)) ShowFlag();
    }

    private void FlagsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is { } name && name.Contains("Flag", StringComparison.Ordinal)) ShowFlag();
    }

    private void Draw(InterviewModel room)
    {
        var key = (room.IsStatementRevealed, room.Setup.Problem.IsBuildRound ? room.Snapshot.BuildStage : null);
        if (drawnFor == key) return;
        drawnFor = key;
        if (!key.IsStatementRevealed)
        {
            Content = Waiting();
            return;
        }
        statement = null;
        showingSolution = null;
        body.Content = null;
        page.Children.Clear();
        page.RowDefinitions.Clear();
        Content = Statement();
        RoomFade.In(page, 400);
    }

    private Control Waiting()
    {
        var tile = new Border
        {
            Width = 44,
            Height = 44,
            CornerRadius = new CornerRadius(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Image("doc.text", 20, Palette.Label3),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var title = Ui.Text("The problem appears here", 14, Palette.Label, FontWeight.SemiBold);
        var line = Ui.Text($"{model.PresenterName} will present it in a moment.", 12.5, Palette.Label2);
        title.HorizontalAlignment = line.HorizontalAlignment = HorizontalAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        line.TextAlignment = TextAlignment.Center;
        var column = Ui.Column(10, tile, title, line);
        column.HorizontalAlignment = HorizontalAlignment.Center;
        column.VerticalAlignment = VerticalAlignment.Center;
        column.Margin = new Thickness(24);
        return column;
    }

    private void ShowFlag()
    {
        if (flagging is not { } f || model.FlagSubject is not { } subject)
        {
            flag.Content = null;
            return;
        }
        flag.Content = new QuestionFlagRoomIcon(f.State(subject), () => f.Open(subject));
    }

    private Control Statement()
    {
        var problem = model.StatementProblem;
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        TextBlock? randomLabel = problem.IsIdentityHidden ? Ui.Text("Random interview", 12, Palette.Label3, FontWeight.Medium) : null;
        var head = new Grid { ColumnSpacing = 8 };
        var headPad = new Border { Padding = new Thickness(20, 14, 20, 10), Child = head };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var lead = Ui.Row(8);
        if (randomLabel is not null) lead.Children.Add(randomLabel);
        lead.Children.Add(new DifficultyPill(problem.Difficulty));
        if (model is PracticeModel)
        {
            lead.Children.Add(solvedPill);
            ShowSolved();
        }
        lead.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(lead);
        if (flag.Parent is Panel old) old.Children.Remove(flag);
        Grid.SetColumn(flag, 2);
        head.Children.Add(flag);
        ShowFlag();
        if (layout is not null)
        {
            var read = new ReadToggle(layout);
            Grid.SetColumn(read, 3);
            head.Children.Add(read);
        }
        page.Children.Add(headPad);
        Grid.SetRow(tabs, 1);
        page.Children.Add(tabs);
        Grid.SetRow(body, 2);
        page.Children.Add(body);
        Grid.SetRow(foot, 3);
        page.Children.Add(foot);
        ShowBody();
        ShowFoot();
        return page;
    }

    private void ShowBody()
    {
        var practice = model as PracticeModel;
        tabs.Content = practice is { SolutionOpen: true }
            ? Ui.Column(0, new ChapterTabs("Question", practice.ReadsSolution, reads => practice.ReadsSolution = reads, practice.HideSolution), Hairline.Make())
            : null;
        var solution = practice is { SolutionOpen: true, ReadsSolution: true };
        if (layout is not null && practice is not null)
        {
            if (practice.SolutionOpen && !layout.Reading && showingSolution is null or false && solution) layout.Reading = true;
            else if (!practice.SolutionOpen && layout.Reading && showingSolution == true) layout.Reading = false;
        }
        if (showingSolution == solution && body.Content is not null) { ShowFoot(); return; }
        showingSolution = solution;
        if (solution && practice is not null)
        {
            solutionPage ??= new PracticeSolutionPage(practice, app);
            body.Content = solutionPage;
        }
        else
        {
            var problem = model.StatementProblem;
            statement ??= new StatementView(new StatementContent(problem.IsIdentityHidden ? "Today's problem" : problem.Title, problem.Statement, problem.Examples,
                problem.Figures, problem.Constraints, problem.Sql, model.Overview), StatementHTML.Style.Pane);
            body.Content = statement;
        }
        ShowFoot();
    }

    private void ShowFoot()
    {
        foot.Content = model is PracticeModel practice && practice.Assessment is null && !(practice.SolutionOpen && practice.ReadsSolution)
            ? new PracticeHelpFooter(practice, offersSolution: !practice.SolutionOpen, line: "Solve it first, then compare.")
            : null;
    }
}

/// "Read": widens the statement while reading it, then gives the editor its width back.
public sealed class ReadToggle : UserControl
{
    private readonly RoomLayoutState layout;
    private readonly Border face = new() { Height = 22, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1) };
    private readonly TextBlock glyph;
    private readonly TextBlock words;
    private bool hovering;

    public ReadToggle(RoomLayoutState layout)
    {
        this.layout = layout;
        glyph = Ui.Image("book", 10.5, Palette.Label2);
        glyph.FontWeight = FontWeight.SemiBold;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        words = Ui.Text("Read", 11.5, Palette.Label2, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        face.Child = Ui.Row(5, glyph, words);
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => layout.Reading = !layout.Reading;
        Hover.Track(button, (h, _) => { hovering = h; Paint(); });
        AttachedToVisualTree += (_, _) => { layout.PropertyChanged -= LayoutChanged; layout.PropertyChanged += LayoutChanged; Paint(); };
        DetachedFromVisualTree += (_, _) => layout.PropertyChanged -= LayoutChanged;
        Content = button;
        Focusable = false;
        Paint();
    }

    private void LayoutChanged(object? sender, PropertyChangedEventArgs e) => Paint();

    private void Paint()
    {
        var reading = layout.Reading;
        glyph.Text = Symbols.Glyph(reading ? "arrow.down.right.and.arrow.up.left" : "book");
        words.Text = reading ? "Done reading" : "Read";
        var ink = reading ? Palette.AccentText : hovering ? Palette.Label : Palette.Label2;
        glyph.Foreground = ink;
        words.Foreground = ink;
        face.Background = reading ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised;
        face.BorderBrush = reading ? Brushes.Transparent : Palette.Line;
        this.Help(reading ? "Give the editor its width back" : "Widen the problem while you read it");
        AutomationProperties.SetName(this, reading ? "Done reading" : "Read the problem wide");
    }
}
