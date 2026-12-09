// Ported whole.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the statement panel reads: the interview room, or a practice attempt.
public interface IStatementSource
{
    ProblemPresentation StatementProblem { get; }
    /// The interviewer has presented the problem (always, in practice).
    bool IsStatementRevealed { get; }
    /// Who presents it, for the waiting line.
    string PresenterName { get; }
    /// The question as Flag sees it now. Null hides Flag.
    QuestionFlagSubject? FlagSubject => null;
    /// The question's one-sentence Overview, shown under the title. Null shows none.
    string? Overview => null;
}

public sealed partial class InterviewModel : IStatementSource
{
    /// A Build round's spec follows the stage open now.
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
    /// Nobody presents the problem in practice: it is there from the start.
    public bool IsStatementRevealed => true;
    public string PresenterName => "Practice";
    public QuestionFlagSubject? FlagSubject =>
        FlagOffer?.InRoom(Presentation.IsIdentityHidden, LastResult?.Result.FirstFailedTest, StartedAt);
}

/// The problem statement, examples and constraints in the left panel, shown once the interviewer has presented the problem
/// (`EngineSnapshot.ProblemRevealed`). Topics and company tags are never shown here: they give the approach away.
public sealed partial class StatementPane : UserControl
{
    private readonly IStatementSource model;
    private readonly AppModel app;
    private readonly RoomLayoutState? layout;
    /// Flag in a room (`RoomFlagging`); null where the room has no Flag.
    private readonly RoomFlagging? flagging;
    private readonly Grid page = new();
    private readonly ContentPresenter tabs = new();
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter foot = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter flag = new() { VerticalAlignment = VerticalAlignment.Center };
    private StatementView? statement;
    private FrameworkElement? solutionPage;
    private bool? showingSolution;
    /// What the page was drawn for in an interview: whether the problem was presented, and a Build round's stage.
    private (bool Revealed, string? Stage)? drawnFor;

    public StatementPane(IStatementSource model, AppModel app, RoomLayoutState? layout, RoomFlagging? flagging = null)
    {
        this.model = model;
        this.app = app;
        this.layout = layout;
        this.flagging = flagging;
        IsTabStop = false;
        if (model is PracticeModel { Codebase: { } codebase } codebasePractice)
        {
            Content = new CodebaseTaskPane(codebasePractice, codebase, app, layout);
            return;
        }
        if (model is PracticeModel { Build: { } build } practice)
        {
            Content = new BuildStatementPane(practice, build, app, layout);
            return;
        }
        if (model is InterviewModel room)
        {
            Draw(room);
            room.PropertyChanged += RoomChanged;
            Unloaded += (_, _) => room.PropertyChanged -= RoomChanged;
        }
        else
        {
            Content = Statement();
        }
        if (model is PracticeModel watched)
        {
            watched.PropertyChanged += Changed;
            Unloaded += (_, _) => watched.PropertyChanged -= Changed;
        }
        if (flagging is not null)
        {
            app.PropertyChanged += FlagsChanged;
            Unloaded += (_, _) => app.PropertyChanged -= FlagsChanged;
        }
    }

    /// The "Solved" mark beside the difficulty, once this attempt has solved the question.
    private readonly ContentControl solvedPill = new() { IsTabStop = false, VerticalAlignment = VerticalAlignment.Center };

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

    /// The interview's page: the waiting line until the interviewer presents the problem, then the problem; a Build round's again as its
    /// stage moves on.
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

    /// "The problem appears here", while the interviewer hasn't presented it yet.
    private FrameworkElement Waiting()
    {
        var tile = new Border
        {
            Width = 44, Height = 44, CornerRadius = new CornerRadius(12), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = Ui.Image("doc.text", 20, Palette.Label3), HorizontalAlignment = HorizontalAlignment.Center,
        };
        var title = Ui.Text("The problem appears here", 14, Palette.Label, FontWeights.SemiBold);
        var line = Ui.Text($"{model.PresenterName} will present it in a moment.", 12.5, Palette.Label2);
        title.HorizontalAlignment = line.HorizontalAlignment = HorizontalAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        line.TextAlignment = TextAlignment.Center;
        var column = Ui.Column(10, tile, title, line);
        column.HorizontalAlignment = HorizontalAlignment.Center;
        column.VerticalAlignment = VerticalAlignment.Center;
        column.Padding = new Thickness(24);
        return column;
    }

    /// Flag beside Read, where the room offers it for this question.
    private void ShowFlag()
    {
        if (flagging is not { } f || model.FlagSubject is not { } subject)
        {
            flag.Content = null;
            return;
        }
        flag.Content = new QuestionFlagRoomIcon(f.State(subject), () => f.Open(subject));
    }

    private FrameworkElement Statement()
    {
        var problem = model.StatementProblem;
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        TextBlock? randomLabel = problem.IsIdentityHidden ? Ui.Text("Random interview", 12, Palette.Label3, FontWeights.Medium) : null;
        var head = new Grid { Padding = new Thickness(20, 14, 20, 10), ColumnSpacing = 8 };
        // At the reading size the head lines up with the page's wider margin, and its words grow with it.
        head.Loaded += (_, _) =>
        {
            if (!StatementView.ReadsAround(head)) return;
            head.Padding = new Thickness(26, 14, 26, 10);
            if (randomLabel is not null) randomLabel.FontSize = 13;
        };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        page.Children.Add(head);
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
        // Practice's solution opens here, as a Build or system design room's does: two tabs, the panel wide.
        tabs.Content = practice is { SolutionOpen: true }
            ? Ui.Column(0, new ChapterTabs("Question", practice.ReadsSolution, reads => practice.ReadsSolution = reads, practice.HideSolution), Hairline.Make())
            : null;
        var solution = practice is { SolutionOpen: true, ReadsSolution: true };
        // The solution reads at the reading width; hidden, the panel goes back.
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
            // Title, statement, examples, figures and constraints: one page that scrolls itself (StatementView).
            statement ??= new StatementView(new StatementContent(problem.IsIdentityHidden ? "Today's problem" : problem.Title, problem.Statement, problem.Examples,
                problem.Figures, problem.Constraints, problem.Sql, model.Overview), StatementHTML.Style.Pane);
            body.Content = statement;
        }
        ShowFoot();
    }

    private void ShowFoot()
    {
        // The hints and Show solution, under the question. An online assessment's part 1 has neither: the real round gives no help.
        foot.Content = model is PracticeModel practice && practice.Assessment is null && !(practice.SolutionOpen && practice.ReadsSolution)
            ? new PracticeHelpFooter(practice, offersSolution: !practice.SolutionOpen, line: "Solve it first, then compare.")
            : null;
    }
}

/// "Read": widens the statement while reading it, then gives the editor its width back.
public sealed partial class ReadToggle : UserControl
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
        glyph.FontWeight = FontWeights.SemiBold;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        words = Ui.Text("Read", 11.5, Palette.Label2, FontWeights.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        face.Child = Ui.Row(5, glyph, words);
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => layout.Reading = !layout.Reading;
        Hover.Track(button, (h, _) => { hovering = h; Paint(); });
        layout.PropertyChanged += (_, _) => Paint();
        Content = button;
        IsTabStop = false;
        Paint();
    }

    private void Paint()
    {
        var reading = layout.Reading;
        glyph.Text = Symbols.Glyph(reading ? "arrow.down.right.and.arrow.up.left" : "book");
        words.Text = reading ? "Done reading" : "Read";
        var ink = reading ? Palette.AccentText : hovering ? Palette.Label : Palette.Label2;
        glyph.Foreground = ink;
        words.Foreground = ink;
        face.Background = reading ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised;
        face.BorderBrush = reading ? new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) : Palette.Line;
        ToolTipService.SetToolTip(this, reading ? "Give the editor its width back" : "Widen the problem while you read it");
        AutomationProperties.SetName(this, reading ? "Done reading" : "Read the problem wide");
    }
}
