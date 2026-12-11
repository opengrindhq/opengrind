using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A practice attempt in the History list: the title with a Practice tag, the facts, and how the tests went.
public sealed class PracticeHistoryRow : UserControl
{
    public PracticeHistoryRow(SessionHistoryEntry entry, bool isGone, Action open, Action delete)
    {
        var title = Ui.Text(entry.Problem.Title, 14, Palette.Label, FontWeight.SemiBold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Help(entry.Problem.Title);
        title.VerticalAlignment = VerticalAlignment.Center;

        var heading = Ui.Row(8, title, new KindTag(entry.Kind) { VerticalAlignment = VerticalAlignment.Center });
        if (isGone)
        {
            var gone = Ui.Text("No longer in Explore", 11, Palette.Label3, FontWeight.Medium);
            gone.VerticalAlignment = VerticalAlignment.Center;
            heading.Children.Add(gone);
        }
        if (entry.Record.IsRandom)
        {
            var dice = Ui.Image("dice", 12, Palette.Label2);
            dice.VerticalAlignment = VerticalAlignment.Center;
            dice.Help("Random problem");
            AutomationProperties.SetName(dice, "Random problem");
            heading.Children.Add(dice);
        }
        var facts = Ui.Text(Details(entry), 12, Palette.Label3);
        facts.MaxLines = 1;
        facts.TextTrimming = TextTrimming.CharacterEllipsis;
        facts.Help(Format.DateTime(entry.Date));
        var left = Ui.Column(4, heading, facts);
        left.VerticalAlignment = VerticalAlignment.Center;

        Control tests = entry.Kept is not null
            ? ResumeLabel()
            : new PracticeTestsLabel(entry.Practice) { Width = 120, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        var trash = new IconButton("trash", "Delete attempt", delete, size: 24, iconSize: 11.5) { Opacity = 0, VerticalAlignment = VerticalAlignment.Center };
        var chevron = Ui.Image("chevron.right", 11, Palette.Label3);
        chevron.FontWeight = FontWeight.SemiBold;
        chevron.Width = 10;
        chevron.VerticalAlignment = VerticalAlignment.Center;

        var line = new Grid { ColumnSpacing = 16 };
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(tests, 1);
        Grid.SetColumn(trash, 2);
        Grid.SetColumn(chevron, 3);
        line.Children.Add(left);
        line.Children.Add(tests);
        line.Children.Add(trash);
        line.Children.Add(chevron);

        var face = new Border { Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(10), Child = line };
        var button = new PlainButton
        {
            Content = face,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
        };
        Hover.Track(button, (hovering, _) =>
        {
            RowBackground.Paint(face, false, hovering);
            trash.Opacity = hovering ? 1 : 0;
        });
        button.Click += (_, _) => open();
        AutomationProperties.SetName(button, entry.OpenLabel);
        Content = button;
        Focusable = false;
    }

    private static Control ResumeLabel()
    {
        var label = Ui.Row(5, Ui.Image("play.fill", 11, Palette.AccentColor), Ui.Text("Resume", 12.5, Palette.AccentColor, FontWeight.Medium));
        label.Width = 120;
        label.HorizontalAlignment = HorizontalAlignment.Left;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.Help("Resume practice where you left it");
        return label;
    }

    private static string Details(SessionHistoryEntry entry)
    {
        var parts = new List<string> { Ago.Day(entry.Date) };
        if (entry.Kept is { } kept)
        {
            parts.Add($"Unfinished, step {Math.Min(kept.Step, kept.Steps)} of {kept.Steps}");
            parts.Add($"{Format.Duration(kept.Seconds)} in");
        }
        if (entry.Practice is { } practice)
        {
            parts.Add(Format.MinutesUsed(practice.TimeTaken, practice.TargetMinutes));
            if (practice.HintsRevealed.Count > 0) parts.Add($"{practice.HintsRevealed.Count} hint{(practice.HintsRevealed.Count == 1 ? "" : "s")}");
            if (practice.SolutionShown) parts.Add("solution shown");
            if (practice.HadHelp) parts.Add("with help");
        }
        if (entry.Record.BuildFormat is { } build) parts.Add(build.Title);
        if (entry.Record.CodebaseFormat is { } codebase) parts.Add(codebase.WithAI ? $"{codebase.Title}, With AI" : codebase.Title);
        parts.Add(entry.LanguageLabel);
        return string.Join(" · ", parts);
    }
}

/// "PRACTICE": the tag that tells an attempt from an interview, quiet and neutral.
public sealed class PracticeTag : UserControl
{
    public PracticeTag()
    {
        Content = new KindTag(SessionKind.Practice);
        Focusable = false;
    }
}

/// "✓ 24/24 passed", "✗ 20/24 passed", "Examples 2/2", "Not run".
internal sealed class PracticeTestsLabel : UserControl
{
    public PracticeTestsLabel(PracticeOutcome? practice)
    {
        var row = Ui.Row(6);
        if (practice?.FinalTally is { } final)
        {
            var passed = final.PassedEveryTest;
            row.Children.Add(Ui.Image(passed ? "checkmark.circle.fill" : "xmark.circle.fill", 12.5, passed ? Palette.Positive : Palette.Negative));
            row.Children.Add(Ui.Text($"{final.Passed}/{final.Total} passed", 12.5, Palette.Label, FontWeight.Medium));
        }
        else if (practice?.ExamplesOnlyTally is { } run)
        {
            row.Children.Add(Ui.Image("circle.dashed", 12.5, Palette.Label3));
            row.Children.Add(Ui.Text($"Examples {run.ExamplesPassed}/{run.ExamplesTotal}", 12.5, Palette.Label2, FontWeight.Medium));
        }
        else
        {
            row.Children.Add(Ui.Text("Not run", 12.5, Palette.Label3, FontWeight.Medium));
        }
        foreach (var child in row.Children) child.VerticalAlignment = VerticalAlignment.Center;
        Content = row;
        Focusable = false;
        this.Help(practice?.FinalTally is null ? "The hidden tests never ran" : "The last run, hidden tests included");
    }
}

/// A practice attempt opened from History or Question Attempts: Solved or Not solved with four figures, what to do next,
/// hints and help, and the final code (or project changes). M5 plugs in timeline, diff, and Codebase review blocks.
public sealed class PracticeAttemptView : UserControl
{
    /// Plugged in by M5 Report/History views for rich timeline, project diff, and Codebase AI review.
    internal static Func<PracticeOutcome, DateTimeOffset, List<SavedSession>, Control>? MakeTimeline { get; set; }
    internal static Func<ProjectChanges, string, bool, Control>? MakeWhatYouChanged { get; set; }
    internal static Func<AppModel, string, SessionDirectory, CodebaseAttempt, bool, List<(string Id, string Title)>, Action<bool>, Control>? MakeCodebaseReview { get; set; }

    public static List<string> Facts(SessionRecord record, PracticeOutcome practice, string language, bool reviewed)
    {
        var parts = record.BuildFormat is { } build ? new List<string> { build.Title } : [];
        if (record.CodebaseFormat is { } format) parts.Add(format.WithAI ? $"{format.Title}, With AI" : format.Title);
        parts.Add(language);
        if (record.Run is not null) parts.Add("in an online assessment");
        if (practice.CodebaseInterview == true) parts.Add("with an interviewer");
        else if (record.CodebaseFormat?.WithAI == true) parts.Add(reviewed ? "reviewed" : "not reviewed yet");
        else if (practice.HadHelp) parts.Add("with help");
        return parts;
    }

    private readonly AppModel app;
    private readonly string sessionID;
    private SessionHistoryEntry? entry;
    private string? loadProblem;
    private byte[]? boardImage;
    private double pageWidth;
    private List<SavedSession> helpSessions = [];
    private CodebaseAttempt? codebase;
    private List<(string Id, string Title)> codebasePhases = [];
    private ProjectChanges? changes;
    private bool changesLoaded;
    private bool reviewed;
    private int? hintsTotal;
    private bool started;

    private readonly Grid root = new();
    private readonly ContentControl headerHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl workHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl outcomeHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
    private (bool Wide, bool WideNext) outcomeLayout;
    private bool workTwoColumns;
    private bool notesBeside;

    public const double NotesBesideWidth = 880;

    public PracticeAttemptView(AppModel app, string sessionID)
    {
        this.app = app;
        this.sessionID = sessionID;
        Focusable = false;
        root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        root.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        Content = root;
        Render();
        AttachedToVisualTree += async (_, _) =>
        {
            if (started) return;
            started = true;
            try { await Load(); }
            catch (Exception ex) { Log.Error($"Practice attempt load failed: {ex.Message}"); }
        };
    }

    private void Render()
    {
        root.Children.Clear();
        var bar = ActionBar();
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        bar.ZIndex = 1;
        rule.ZIndex = 1;
        root.Children.Add(bar);
        root.Children.Add(rule);
        Control body;
        if (entry is not null && entry.Practice is { } practice) body = Page(entry, practice);
        else if (loadProblem is not null) body = new EmptyDetail("Couldn't open this attempt", "exclamationmark.triangle", loadProblem);
        else body = new LoadingSkeleton(LoadingSkeleton.ShapeType.Page);
        Grid.SetRow(body, 2);
        root.Children.Add(body);
    }

    private Control ActionBar()
    {
        Control? actions = null;
        if (entry is { } shown && app.Entry(shown.Problem.Id) is not null)
        {
            var interview = shown.Kind == SessionKind.Interview;
            var btn = SessionKindButton.Make(
                interview ? SessionKind.Interview : SessionKind.Practice, () => app.PractiseAgain(shown.Problem.Id, shown.Id),
                title: interview ? "Interview again" : "Practice again", symbol: "arrow.clockwise", isPrimary: true);
            btn.Help("Start this again, with the same choices");
            TopRow.Register(btn);
            actions = btn;
        }
        return new PageHeader(app, actions: actions);
    }

    private Control Page(SessionHistoryEntry entry, PracticeOutcome practice)
    {
        var page = new StackPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        var interview = entry.Kind == SessionKind.Interview;
        FillFacts(entry, practice);
        page.Children.Add(headerHost);

        if (!interview)
        {
            FillOutcome(entry, practice);
            page.Children.Add(outcomeHost);
        }

        if (codebase is { } attempt)
        {
            if (MakeCodebaseReview is not null)
            {
                page.Children.Add(MakeCodebaseReview(app, sessionID, new SessionDirectory(entry.Directory), attempt,
                    practice.CodebaseInterview == true, codebasePhases, done => { reviewed = done; FillFacts(entry, practice); }));
            }
            else
            {
                page.Children.Add(new CodebaseVerdictSection(attempt) { Margin = new Thickness(0, 24, 0, 0) });
            }
        }
        else if (MakeTimeline is not null)
        {
            var timeline = MakeTimeline(practice, entry.Record.StartedAt, helpSessions);
            timeline.Margin = new Thickness(0, 26, 0, 0);
            page.Children.Add(timeline);
        }

        if (practice.ContinuedFrom is { } interviewID)
        {
            var began = Ui.Row(8, Ui.Image("arrow.triangle.branch", 12.5, Palette.Label3),
                Ui.Text("Began as an interview; continued without the interviewer.", 12.5, Palette.Label2));
            foreach (var child in began.Children) child.VerticalAlignment = VerticalAlignment.Center;
            if (app.History.Any(e => e.Id == interviewID))
            {
                var open = new OpenGrindButton(OpenGrindButton.Words("Open the interview", OpenGrindButton.Kind.Ghost), OpenGrindButton.Kind.Ghost)
                {
                    VerticalAlignment = VerticalAlignment.Center,
                };
                open.Click += (_, _) => app.OpenReport(interviewID);
                began.Children.Add(open);
            }
            began.Margin = new Thickness(0, 18, 0, 0);
            page.Children.Add(began);
        }

        workHost.Content = Work(entry, practice);
        page.Children.Add(workHost);
        page.SizeChanged += (_, e) =>
        {
            pageWidth = e.NewSize.Width;
            if (this.entry is not { } shown || shown.Practice is not { } done) return;
            if (!interview && OutcomeLayout() != outcomeLayout) FillOutcome(shown, done);
            if ((pageWidth >= Metrics.TwoColumnWidth) != workTwoColumns || (pageWidth >= NotesBesideWidth) != notesBeside) workHost.Content = Work(shown, done);
        };

        return new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(Metrics.PageMargin, 28, Metrics.PageMargin, 56), Child = page },
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
    }

    private void FillFacts(SessionHistoryEntry entry, PracticeOutcome practice)
    {
        var facts = Facts(entry.Record, practice, entry.LanguageLabel, reviewed);
        facts.Add(Format.MinutesUsed(practice.TimeTaken, practice.TargetMinutes));

        var tags = Ui.Row(8, new KindTag(entry.Kind), new DifficultyPill(entry.Problem.Difficulty),
            Ui.Text(Format.DateTime(entry.Date), 12, Palette.Label3));
        foreach (var child in tags.Children) child.VerticalAlignment = VerticalAlignment.Center;

        var title = new TextBlock { Text = entry.Problem.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(title, 28, FontWeight.Bold);
        var meta = Ui.Text(string.Join(" · ", facts), 12.5, Palette.Label2);
        meta.TextWrapping = TextWrapping.Wrap;

        headerHost.Content = Ui.Column(8, tags, title, meta);
    }

    private List<PastSolve> Past(SessionHistoryEntry entry, PracticeOutcome practice) =>
        PracticeTiles.PastSolves(app.History, entry.Problem.Id, entry.Id, practice.EndedAt, app.Progress.Marks.GetValueOrDefault(entry.Problem.Id));

    private SolveFacts? ProjectFacts(SessionHistoryEntry entry, PracticeOutcome practice, CodebaseAttempt attempt)
    {
        if (!QuestionStatus.Of(practice).IsSolved) return null;
        var tasks = codebasePhases.Count == 0 ? practice.PhasesPassed?.Count ?? 0 : codebasePhases.Count;
        return SolveMoment.ProjectFacts(tasks, SolveMoment.SolveSeconds(practice) ?? practice.TimeTaken, practice.Runs,
            attempt.Format.WithAI ? null : practice.HadHelp, Past(entry, practice));
    }

    private (bool Wide, bool WideNext) OutcomeLayout() => (pageWidth >= 1000, pageWidth >= 760);

    private void FillOutcome(SessionHistoryEntry entry, PracticeOutcome practice)
    {
        outcomeLayout = OutcomeLayout();
        var column = new StackPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        var tiles = codebase is null ? PracticeTiles.Tiles(practice, Past(entry, practice), hintsTotal) : [];
        column.Children.Add(OutcomeTop(practice, tiles, codebase is { } project ? ProjectFacts(entry, practice, project) : null,
            codebase is null ? null : codebasePhases.Count));
        if (NextStrip(NextSteps(entry)) is { } next) column.Children.Add(next);
        outcomeHost.Content = column;
    }

    private Control OutcomeTop(PracticeOutcome practice, List<PracticeTile> tiles, SolveFacts? project, int? tasks)
    {
        var solved = PracticeTiles.Solved(practice);
        var word = new TextBlock { Text = PracticeTiles.Headline(practice), Foreground = solved ? Palette.Positive : Palette.Label, MaxLines = 1 };
        Font.Display(word, 34, FontWeight.Bold);
        var testsLine = Ui.Text(PracticeTiles.TestsLine(practice, tasks), 13, Palette.Label2);
        testsLine.TextWrapping = TextWrapping.Wrap;
        var headline = Ui.Column(4, word, testsLine);
        if (project is not null)
        {
            var title = Ui.Text(project.Title, 13, Palette.Label, FontWeight.Medium);
            title.Margin = new Thickness(0, 6, 0, 0);
            headline.Children.Add(title);
            var chips = new ChipFlow(6);
            foreach (var fact in project.Facts)
            {
                var tint = fact.Stands ? Palette.Positive : Palette.Label2;
                chips.Children.Add(Ui.Row(5, Ui.Image(SolveCardView.Symbol(fact.Mark), 10, tint), Ui.Text(fact.Text, 12, tint)));
            }
            headline.Children.Add(chips);
        }
        headline.VerticalAlignment = VerticalAlignment.Bottom;
        Control result = headline;
        if (tiles.Count > 0)
        {
            var row = new EqualColumns(tiles.Count, 10) { HorizontalAlignment = HorizontalAlignment.Stretch };
            foreach (var tile in tiles) row.Children.Add(Tile(tile));
            if (outcomeLayout.Wide)
            {
                var grid = new Grid { ColumnSpacing = 28 };
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                row.VerticalAlignment = VerticalAlignment.Bottom;
                grid.Children.Add(headline);
                Grid.SetColumn(row, 1);
                grid.Children.Add(row);
                result = grid;
            }
            else
            {
                result = Ui.Column(18, headline, row);
            }
        }
        result.Margin = new Thickness(0, 20, 0, 0);
        return result;
    }

    private static Control Tile(PracticeTile tile)
    {
        var label = Ui.Text(tile.Label, 11.5, Palette.Label3);
        label.MaxLines = 1;
        var value = tile.IsWords ? Ui.Text(tile.Value, 16, Palette.Label, FontWeight.SemiBold) : Ui.Text(tile.Value, 22, Palette.Label, FontWeight.Medium, mono: true);
        if (!tile.IsWords) value.LetterSpacing = Font.Tracking(-0.5, 22);
        value.MaxLines = 1;
        value.MinHeight = 28;
        value.VerticalAlignment = VerticalAlignment.Bottom;
        var tint = tile.Tone switch { PracticeTile.ToneType.Good => Palette.Positive, PracticeTile.ToneType.Bad => Palette.Negative, _ => Palette.Label2 };
        var detail = Ui.Text(tile.Detail.Length == 0 ? " " : tile.Detail, 11.5, tint, tile.Tone == PracticeTile.ToneType.Plain ? FontWeight.Normal : FontWeight.SemiBold);
        detail.MaxLines = 1;
        detail.TextTrimming = TextTrimming.CharacterEllipsis;
        if (tile.Detail.Length > 0) detail.Help(tile.Detail);
        return new Border
        {
            Padding = new Thickness(12, 10, 12, 10),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            CornerRadius = new CornerRadius(10),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Column(4, label, value, detail),
        };
    }

    private List<(string Title, string Detail, string Symbol, Action Run)> NextSteps(SessionHistoryEntry entry)
    {
        if (app.Entry(entry.Problem.Id) is not { } catalog || entry.Record.Run is not null) return [];
        var id = entry.Problem.Id;
        var steps = new List<(string, string, string, Action)>
        {
            ("Practice again", "From the start, with the same choices.", "arrow.clockwise", () => app.PractiseAgain(id, entry.Id)),
        };
        if (catalog.Supports(SessionKind.Interview))
            steps.Add(("Interview on it", "Say it out loud, with an interviewer.", SessionKindTiles.Symbol(SessionKind.Interview), () => app.InterviewOn(id)));
        if (entry.Record.CodebaseFormat is null)
        {
            steps.Add(("Compare with the solution", "Open the question on its solutions.", "book", () =>
            {
                app.OpenQuestion(id);
                app.SetMemo("tab", QuestionTabRequest.RawValue(QuestionTabRequest.Tab.Solutions));
            }));
        }
        return steps;
    }

    private Control? NextStrip(List<(string Title, string Detail, string Symbol, Action Run)> steps)
    {
        if (steps.Count == 0) return null;
        Panel cards = outcomeLayout.WideNext ? new EqualColumns(steps.Count, 12) : new StackPanel { Spacing = 10 };
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var eyebrow = new SectionLabel(step.Title);
            var detail = Ui.Text(step.Detail, 13, Palette.Label2);
            detail.TextWrapping = TextWrapping.Wrap;
            var face = new Border
            {
                Padding = new Thickness(14, 12, 14, 12),
                CornerRadius = new CornerRadius(10),
                Background = Palette.Raised,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                Child = Ui.Column(4, eyebrow, detail),
            };
            var button = new PlainButton
            {
                Content = face,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch,
            };
            Hover.Track(button, (hovering, _) => face.BorderBrush = hovering ? Palette.Line2 : Palette.Line);
            AutomationProperties.SetName(button, step.Title);
            button.Click += (_, _) => step.Run();
            cards.Children.Add(button);
        }
        var column = Ui.Column(10, new SectionLabel("Next"), cards);
        column.HorizontalAlignment = HorizontalAlignment.Stretch;
        column.Margin = new Thickness(0, 22, 0, 0);
        return column;
    }

    private static Control Titled(string label, Control content, double top)
    {
        var column = Ui.Column(12, new SectionLabel(label), content);
        column.Margin = new Thickness(0, top, 0, 0);
        return column;
    }

    private Control? Notes(PracticeOutcome practice)
    {
        if (practice.HintsRevealed.Count == 0 && helpSessions.Count == 0) return null;
        var notes = Ui.Column(26);
        if (practice.HintsRevealed.Count > 0)
        {
            var hints = Ui.Column(10, new SectionLabel("Hints you asked for"));
            for (var index = 0; index < practice.HintsRevealed.Count; index++)
            {
                var hint = practice.HintsRevealed[index];
                var line = new Grid { ColumnSpacing = 12 };
                line.ColumnDefinitions.Add(new ColumnDefinition(48, GridUnitType.Pixel));
                line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                var clock = Ui.Text(Format.Clock(hint.At), 11.5, Palette.Label3, mono: true);
                clock.VerticalAlignment = VerticalAlignment.Top;
                clock.Margin = new Thickness(0, 2, 0, 0);
                var words = new TextBlock { Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, LineHeight = 20 };
                Font.Ui(words, 13.5);
                foreach (var run in InlineMarkdown.Runs(hint.Text)) words.Inlines?.Add(run);
                Grid.SetColumn(words, 1);
                line.Children.Add(clock);
                line.Children.Add(words);
                AutomationProperties.SetName(line, $"Hint {index + 1} at {Format.Clock(hint.At)}: {hint.Text}");
                hints.Children.Add(line);
            }
            notes.Children.Add(hints);
        }
        if (helpSessions.Count > 0) notes.Children.Add(new PracticeHelpSessions(helpSessions, app.Settings.Interview.InterviewerName));
        notes.MaxWidth = Metrics.ReadingWidth;
        notes.HorizontalAlignment = HorizontalAlignment.Left;
        notes.Margin = new Thickness(0, 28, 0, 0);
        return notes;
    }

    private Control Work(SessionHistoryEntry entry, PracticeOutcome practice)
    {
        workTwoColumns = pageWidth >= Metrics.TwoColumnWidth;
        notesBeside = pageWidth >= NotesBesideWidth;
        var isProject = entry.Record.BuildFormat is not null || entry.Record.CodebaseFormat is not null;
        var codeColumn = Ui.Column(12, new SectionLabel("Final code"), CodeView(practice.FinalCode));
        if (changesLoaded && isProject)
        {
            var note = Ui.Text("This attempt was saved before its starting files were kept, so only the entry file is shown.", 12.5, Palette.Label3);
            note.TextWrapping = TextWrapping.Wrap;
            codeColumn.Children.Add(note);
        }
        codeColumn.Margin = new Thickness(0, 28, 0, 0);
        var notes = Notes(practice);
        if (!changesLoaded && isProject) return notes ?? new Grid();
        if (changes is { } diff && MakeWhatYouChanged is not null)
        {
            var diffView = MakeWhatYouChanged(diff, RawEnum.Of(entry.Language), entry.Record.CodebaseFormat?.WithAI == true);
            diffView.Margin = new Thickness(0, 28, 0, 0);
            var column = Ui.Column(0, diffView);
            if (boardImage is { } picture) column.Children.Add(Titled("Whiteboard", BoardPreview(picture), 28));
            if (notes is not null) column.Children.Add(notes);
            return column;
        }
        if (boardImage is { } board)
        {
            var columns = new OneOrTwoColumns(workTwoColumns, 32);
            columns.Children.Add(Titled("Whiteboard", BoardPreview(board), 28));
            columns.Children.Add(OneOrTwoColumns.InSecondColumn(codeColumn));
            return notes is null ? columns : Ui.Column(0, columns, notes);
        }
        if (notes is null) return codeColumn;
        var sides = new OneOrTwoColumns(notesBeside, 32);
        sides.Children.Add(codeColumn);
        sides.Children.Add(OneOrTwoColumns.InSecondColumn(notes));
        return sides;
    }

    private static Control CodeView(string code)
    {
        var box = new SelectableTextBlock { Text = code, Foreground = Palette.Label, TextWrapping = TextWrapping.NoWrap };
        Font.Mono(box, 12.5);
        return new Border
        {
            Padding = new Thickness(14, 12, 14, 12),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = new ScrollViewer
            {
                Content = box,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            },
        };
    }

    private static Control BoardPreview(byte[] png)
    {
        try
        {
            using var stream = new MemoryStream(png);
            var image = new Image { Source = new Bitmap(stream), Stretch = Stretch.Uniform, MaxHeight = 420 };
            return new Border
            {
                Padding = new Thickness(8),
                CornerRadius = new CornerRadius(10),
                Background = Palette.Raised,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                Child = image,
            };
        }
        catch
        {
            return Ui.Text("Whiteboard snapshot unavailable.", 12, Palette.Label3);
        }
    }

    private async Task<ProjectChanges?> Changes(SavedSession saved)
    {
        if (saved.Entry.Record.BuildFormat is null && saved.Entry.Record.CodebaseFormat is null) return null;
        var directory = saved.Directory;
        var attempt = codebase;
        Dictionary<string, string>? questionStart = null;
        if (attempt is not null)
        {
            try
            {
                var question = await app.LoadCodebaseQuestion(attempt.Question);
                codebasePhases = question.PhasesFor(attempt.Format).Select(p => (p.Id, p.Title)).ToList();
                questionStart = question.Start.TryGetValue(attempt.Language, out var project) ? project.Files : null;
            }
            catch { }
        }
        return await Task.Run(() => ProjectChanges.Attempt(directory.ReadStartFiles(), directory.ReadProjectFiles(), attempt, questionStart));
    }

    private async Task Load()
    {
        var store = app.Store;
        var id = sessionID;
        try
        {
            var saved = await Task.Run(() => store.Load(id));
            if (saved.Entry.Practice is null) loadProblem = "The attempt's practice.json is missing or unreadable.";
            entry = saved.Entry;
            boardImage = await Task.Run(() =>
            {
                try { return File.ReadAllBytes(saved.Directory.BoardImageURL); }
                catch { return null; }
            });
            if (saved.Entry.Record.CodebaseFormat is not null) codebase = await Task.Run(() => saved.Directory.ReadCodebase());
            changes = await Changes(saved);
            changesLoaded = true;
            if (saved.Entry.Record.CodebaseFormat is null && app.Entry(saved.Entry.Problem.Id) is not null)
            {
                try { hintsTotal = (await app.LoadDossier(saved.Entry.Problem.Id, fetch: false)).Hints.Count; }
                catch { }
            }
            var ids = saved.Entry.Practice?.HelpSessions ?? [];
            helpSessions = await Task.Run(() =>
            {
                var found = new List<SavedSession>();
                foreach (var help in ids)
                {
                    try { found.Add(store.Load(help)); }
                    catch { }
                }
                return found;
            });
        }
        catch (Exception error)
        {
            loadProblem = error.Message;
        }
        Render();
    }
}

/// "Help": each help session of the attempt, when it was and what was said, oldest first.
public sealed class PracticeHelpSessions : UserControl
{
    public PracticeHelpSessions(List<SavedSession> sessions, string interviewerName)
    {
        Focusable = false;
        var column = Ui.Column(12, new SectionLabel("Help"));
        for (var index = 0; index < sessions.Count; index++)
        {
            var session = sessions[index];
            var chevron = Ui.Image("chevron.right", 9.5, Palette.Label3);
            chevron.VerticalAlignment = VerticalAlignment.Center;
            var heading = Ui.Row(8, chevron, Ui.Text(Heading(index, sessions.Count, session), 12.5, Palette.Label2, FontWeight.Medium));
            var button = new PlainButton { Content = heading, HorizontalAlignment = HorizontalAlignment.Left };
            var name = session.Entry.Record.InterviewerName.Length == 0 ? interviewerName : session.Entry.Record.InterviewerName;
            var lines = Ui.Column(6);
            foreach (var line in session.Transcript)
            {
                var speaker = line.Speaker == Speaker.Candidate ? "You" : name;
                var row = Ui.Column(2, Ui.Text(speaker, 11, Palette.Label3, FontWeight.SemiBold), Ui.Text(line.Text, 13, Palette.Label));
                if (row.Children[1] is TextBlock body) body.TextWrapping = TextWrapping.Wrap;
                lines.Children.Add(row);
            }
            var conversation = new Border
            {
                Padding = new Thickness(12),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                CornerRadius = new CornerRadius(12),
                Background = Palette.Raised,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                Child = lines,
                IsVisible = false,
            };
            button.Click += (_, _) =>
            {
                conversation.IsVisible = !conversation.IsVisible;
                chevron.Text = Symbols.Glyph(conversation.IsVisible ? "chevron.down" : "chevron.right");
            };
            column.Children.Add(Ui.Column(8, button, conversation));
        }
        Content = column;
    }

    public static string Heading(int index, int count, SavedSession session)
    {
        var parts = new List<string>();
        if (count > 1) parts.Add($"Help {index + 1}");
        parts.Add(Format.DateTime(session.Entry.Date));
        if (session.Entry.Duration is { } elapsed) parts.Add(Format.Duration(elapsed));
        parts.Add(Format.Mode(session.Entry.Record.Mode));
        var lines = session.Transcript.Count;
        if (lines > 0) parts.Add($"{lines} line{(lines == 1 ? "" : "s")}");
        return string.Join(" · ", parts);
    }
}

/// A Codebase attempt's verdict at Finish, or an assessment's Submit: a line per phase with its examples, hidden tests and large
/// tests as counts. No test is named: a hidden test's id names the edge it checks.
public sealed class CodebaseVerdictSection : UserControl
{
    public static List<string> Lines(CodebaseAttempt attempt)
    {
        if ((attempt.Format.Submits ? attempt.Submission : attempt.Verdict) is not { } judged)
            return [attempt.Format.Submits ? "Not submitted, so nothing was judged." : "Not judged: the hidden tests weren't on this PC, or no phase had tests."];
        if (!judged.Status.RanTests) return ["The project didn't run, so every test counts as failed."];
        return (judged.Outcomes ?? []).Select(o =>
        {
            var parts = new List<string>();
            if (o.Examples.Total > 0) parts.Add($"examples {o.Examples.Passed} of {o.Examples.Total}");
            if (o.Hidden.Total > 0) parts.Add($"hidden tests {o.Hidden.Passed} of {o.Hidden.Total}");
            if (o.Large.Total > 0) parts.Add($"large tests {o.Large.Passed} of {o.Large.Total}");
            return $"{o.Title}: {(o.Passed ? "passed" : "not passed")} · " + string.Join(" · ", parts);
        }).ToList();
    }

    public CodebaseVerdictSection(CodebaseAttempt attempt)
    {
        Focusable = false;
        var column = Ui.Column(10, new SectionLabel(attempt.Format.Submits ? "At Submit" : "At Finish"));
        foreach (var line in Lines(attempt)) column.Children.Add(Ui.Text(line, 13, Palette.Label));
        Content = column;
    }
}

/// The final tests in words, for the line under Solved or Not solved.
public static class PracticeFacts
{
    public static string TestsDetail(PracticeOutcome practice)
    {
        if (practice.FinalTally is { } final)
        {
            return $"examples {final.ExamplesPassed}/{final.ExamplesTotal}"
                + (final.HiddenTotal > 0 ? $" · hidden {final.HiddenPassed}/{final.HiddenTotal}" : "");
        }
        if (practice.ExamplesOnlyTally is not null) return "examples only · hidden tests never ran";
        return "never run";
    }
}
