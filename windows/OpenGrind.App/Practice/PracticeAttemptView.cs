using OpenGrind.Core;
using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

#if !OG_PURE
/// A practice attempt in the History list: the title with a Practice tag, the facts, and where an interview row has its signal, how the tests
/// went.
public sealed partial class PracticeHistoryRow : UserControl
{
    /// `isGone`: the question is no longer in the catalog (it was removed or merged away). The attempt stays.
    public PracticeHistoryRow(SessionHistoryEntry entry, bool isGone, Action open, Action delete)
    {
        var title = Ui.Text(entry.Problem.Title, 14, Palette.Label, FontWeights.SemiBold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Help(entry.Problem.Title);
        // A Codebase Interview is kept as an attempt, but was an interview.
        var heading = Ui.Row(8, title, new KindTag(entry.Kind) { VerticalAlignment = VerticalAlignment.Center });
        title.VerticalAlignment = VerticalAlignment.Center;
        if (isGone)
        {
            var gone = Ui.Text("No longer in Explore", 11, Palette.Label3, FontWeights.Medium);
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

        // Unfinished: the row's press resumes it, and the label says so where a finished one shows its tests.
        FrameworkElement tests = entry.Kept is not null
            ? ResumeLabel()
            : new PracticeTestsLabel(entry.Practice) { Width = 120, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        var chevron = Ui.Image("chevron.right", 11, Palette.Label3);
        chevron.FontWeight = FontWeights.SemiBold;
        chevron.Width = 10;
        chevron.VerticalAlignment = VerticalAlignment.Center;

        var line = new Grid { ColumnSpacing = 16 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var slot = RowDeleteButton.Slot();
        Grid.SetColumn(tests, 1);
        Grid.SetColumn(slot, 2);
        Grid.SetColumn(chevron, 3);
        line.Children.Add(left);
        line.Children.Add(tests);
        line.Children.Add(slot);
        line.Children.Add(chevron);
        Content = HistoryRowFace.Make(line, open, delete, entry.OpenLabel);
        IsTabStop = false;
    }

    private static FrameworkElement ResumeLabel()
    {
        var label = Ui.Row(5, Ui.Image("play.fill", 11, Palette.AccentColor), Ui.Text("Resume", 12.5, Palette.AccentColor, FontWeights.Medium));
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

/// "PRACTICE": the tag that tells an attempt from an interview, quiet and neutral (the accent means "act, live, now", and green/amber/red are
/// judgements).
public sealed partial class PracticeTag : UserControl
{
    public PracticeTag()
    {
        Content = new KindTag(SessionKind.Practice);
        IsTabStop = false;
    }
}

/// "LEARN" or "PRACTICE" beside a title in History and on its page: the kind's symbol and name, quiet and neutral. An interview has none: its hire
/// signal already says what it was.
public sealed partial class KindTag : UserControl
{
    public KindTag(SessionKind kind)
    {
        var symbol = Ui.Image(SessionKindTiles.Symbol(kind), 9, Palette.Label2);
        symbol.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text(SessionKindTiles.Title(kind).ToUpperInvariant(), 9.5, Palette.Label2, FontWeights.SemiBold);
        words.CharacterSpacing = Font.Tracking(0.6, 9.5);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 18, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), Background = Palette.Sunken, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = Ui.Row(4, symbol, words),
        };
        IsTabStop = false;
        AutomationProperties.SetName(this, SessionKindTiles.Title(kind));
    }
}

/// "✓ 24/24 passed", "✗ 20/24 passed", "Examples 2/2", "Not run".
internal sealed partial class PracticeTestsLabel : UserControl
{
    public PracticeTestsLabel(PracticeOutcome? practice)
    {
        var row = Ui.Row(6);
        if (practice?.FinalTally is { } final)
        {
            var passed = final.PassedEveryTest;
            row.Children.Add(Ui.Image(passed ? "checkmark.circle.fill" : "xmark.circle.fill", 12.5, passed ? Palette.Positive : Palette.Negative));
            row.Children.Add(Ui.Text($"{final.Passed}/{final.Total} passed", 12.5, Palette.Label, FontWeights.Medium));
        }
        else if (practice?.ExamplesOnlyTally is { } run)
        {
            row.Children.Add(Ui.Image("circle.dashed", 12.5, Palette.Label3));
            row.Children.Add(Ui.Text($"Examples {run.ExamplesPassed}/{run.ExamplesTotal}", 12.5, Palette.Label2, FontWeights.Medium));
        }
        else
        {
            row.Children.Add(Ui.Text("Not run", 12.5, Palette.Label3, FontWeights.Medium));
        }
        foreach (var child in row.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        Content = row;
        IsTabStop = false;
        ToolTipService.SetToolTip(this, practice?.FinalTally is null ? "The hidden tests never ran" : "The last run, hidden tests included");
    }
}
#endif

/// A practice attempt opened from History: Solved or Not solved with four figures, what to do next, the attempt as a timeline, and what
/// changed (the final code, for one file). No report and no "Write report": nobody watched it, and there is nothing to send to a model. A
/// Codebase attempt's page has its review or its Interview's report (`CodebaseAttemptReview`).
public sealed partial class PracticeAttemptView
#if !OG_PURE
    : UserControl
#endif
{
    /// The header's facts: the format, the language, and how the attempt was done, when that is something it had rather than something it
    /// lacked. Every fact is true of the attempt: a With AI attempt says whether its review is written yet.
    public static List<string> Facts(SessionRecord record, PracticeOutcome practice, string language, bool reviewed)
    {
        var parts = record.BuildFormat is { } build ? [build.Title] : new List<string>();
        if (record.CodebaseFormat is { } format) parts.Add(format.WithAI ? $"{format.Title}, With AI" : format.Title);
        parts.Add(language);
        if (record.Run is not null) parts.Add("in an online assessment");
        if (practice.CodebaseInterview == true) parts.Add("with an interviewer");
        else if (record.CodebaseFormat?.WithAI == true) parts.Add(reviewed ? "reviewed" : "not reviewed yet");
        else if (practice.HadHelp) parts.Add("with help");
        return parts;
    }

#if !OG_PURE
    private readonly AppModel app;
    private readonly string sessionID;
    private SessionHistoryEntry? entry;
    private string? loadProblem;
    private byte[]? boardImage;
    private double pageWidth;
    /// The help sessions joined during the attempt, read from their folders.
    private List<SavedSession> helpSessions = [];
    /// A Codebase attempt's `codebase.json`, for the judge's verdict per phase.
    private CodebaseAttempt? codebase;
    /// A Codebase attempt's phases in order, from its question when it could be read.
    private List<(string Id, string Title)> codebasePhases = [];
    /// The files changed against the start, for a project of several files; null for one file, or when the start isn't known.
    private ProjectChanges? changes;
    /// Whether the files have been compared yet: until then the page says nothing about them, rather than flash "only the entry file" for an
    /// attempt that has its start.
    private bool changesLoaded;
    /// A With AI attempt's review has been written (codebase-report.json is in its folder).
    private bool reviewed;
    /// How many hints the question has, once its dossier is read.
    private int? hintsTotal;
    private bool started;

    private readonly Grid root = new();
    private readonly ContentControl headerHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl workHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
    /// Solved or not with the four figures, and Next: rebuilt when the page crosses the widths that arrange them (`OutcomeLayout`).
    private readonly ContentControl outcomeHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
    private (bool Wide, bool WideNext) outcomeLayout;
    private ScrollViewer? scroller;
    private CodebaseAttemptReview? review;
    private bool workTwoColumns;
    private bool notesBeside;

    /// From this width the hints and help sit beside the final code: the code is short lines, and half the page holds it.
    public const double NotesBesideWidth = 880;

    public PracticeAttemptView(AppModel app, string sessionID)
    {
        this.app = app;
        this.sessionID = sessionID;
        IsTabStop = false;
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Content = root;
        Render();
        Loaded += async (_, _) =>
        {
            if (started) return;
            started = true;
            await Load();
        };
    }

    private void Render()
    {
        root.Children.Clear();
        var bar = ActionBar();
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        // The bar is above the page: a scroll view near it would take its clicks.
        Canvas.SetZIndex(bar, 1);
        Canvas.SetZIndex(rule, 1);
        root.Children.Add(bar);
        root.Children.Add(rule);
        FrameworkElement body;
        if (entry is not null && entry.Practice is { } practice) body = Page(entry, practice);
        else if (loadProblem is not null) body = new EmptyDetail("Couldn't open this attempt", "exclamationmark.triangle", loadProblem);
        else body = new LoadingSkeleton(LoadingSkeleton.ShapeType.Page);
        Grid.SetRow(body, 2);
        root.Children.Add(body);
    }

    /// Back; Export, which only shows the attempt's folder (a practice has no write-up to save); and Practice again.
    private FrameworkElement ActionBar()
    {
        var trailing = new List<UIElement>();
        if (entry is { } shown && app.Entry(shown.Problem.Id) is not null)
        {
            // A Codebase Interview is kept as an attempt and repeats as an interview.
            var interview = shown.Kind == SessionKind.Interview;
            trailing.Add(SessionKindButton.Make(
                interview ? SessionKind.Interview : SessionKind.Practice, () => app.PractiseAgain(shown.Problem.Id, shown.Id),
                title: interview ? "Interview again" : "Practice again", symbol: "arrow.clockwise", isPrimary: true)
                .Help("Start this again, with the same choices"));
        }
        return new PageActions(app.BackTitle, app.Back, export: new PageExport(Folder: entry?.Directory), trailing: trailing);
    }

    private FrameworkElement Page(SessionHistoryEntry entry, PracticeOutcome practice)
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
            review = new CodebaseAttemptReview(
                app, sessionID, new SessionDirectory(entry.Directory), attempt, practice.CodebaseInterview == true, codebasePhases,
                onReport: done => { reviewed = done; FillFacts(entry, practice); }, scrollTo: ScrollTo);
            page.Children.Add(review);
        }
        else
        {
            // The attempt as a picture: its runs, hints and help along its time.
            page.Children.Add(new SessionTimelineView(SessionTimeline.Practice(practice, entry.Record.StartedAt, helpSessions), title: "How the attempt went")
                { Margin = new Thickness(0, 26, 0, 0) });
        }

        if (practice.ContinuedFrom is { } interviewID)
        {
            var began = Ui.Row(8, Ui.Image("arrow.triangle.branch", 12.5, Palette.Label3),
                Ui.Text("Began as an interview; continued without the interviewer.", 12.5, Palette.Label2));
            foreach (var child in began.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
            if (app.History.Any(e => e.Id == interviewID))
            {
                var open = new OpenGrindButton(OpenGrindButton.Words("Open the interview", OpenGrindButton.Kind.Ghost), OpenGrindButton.Kind.Ghost);
                open.Click += (_, _) => app.OpenReport(interviewID);
                open.VerticalAlignment = VerticalAlignment.Center;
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
            // The figures beside or under Solved, the Next cards in a row or a column, and the whiteboard beside or under the code.
            if (!interview && OutcomeLayout() != outcomeLayout) FillOutcome(shown, done);
            if ((pageWidth >= Metrics.TwoColumnWidth) != workTwoColumns || (pageWidth >= NotesBesideWidth) != notesBeside) workHost.Content = Work(shown, done);
        };

        scroller = new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(Metrics.PageMargin, 28, Metrics.PageMargin, 56), Child = page },
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Disabled,
        };
        return scroller;
    }

    private void FillFacts(SessionHistoryEntry entry, PracticeOutcome practice)
    {
        var facts = Facts(entry.Record, practice, entry.LanguageLabel, reviewed);
        facts.Add(Format.MinutesUsed(practice.TimeTaken, practice.TargetMinutes));
        headerHost.Content = new ReportHeader(
            entry.Kind == SessionKind.Interview ? PageKind.Interview : PageKind.Practice, entry.Problem.Title, entry.Date,
            difficulty: entry.Problem.Difficulty, facts: facts);
    }

    /// The question's solves before this attempt: what its time is compared with.
    private List<PastSolve> Past(SessionHistoryEntry entry, PracticeOutcome practice) =>
        PracticeTiles.PastSolves(app.History, entry.Problem.Id, entry.Id, practice.EndedAt, app.Progress.Marks.GetValueOrDefault(entry.Problem.Id));

    /// A solved Codebase practice's facts, as its solve card had them: the tasks, the time and the runs, help, the first time through.
    private SolveFacts? ProjectFacts(SessionHistoryEntry entry, PracticeOutcome practice, CodebaseAttempt attempt)
    {
        if (!QuestionStatus.Of(practice).IsSolved) return null;
        var tasks = codebasePhases.Count == 0 ? practice.PhasesPassed?.Count ?? 0 : codebasePhases.Count;
        return SolveMoment.ProjectFacts(tasks, SolveMoment.SolveSeconds(practice) ?? practice.TimeTaken, practice.Runs,
            attempt.Format.WithAI ? null : practice.HadHelp, Past(entry, practice));
    }

    /// Solved or Not solved, the tests under it, then the four figures beside it (under it on a narrow page). A solved Codebase project shows
    /// its solve card's facts in place of the figures.
    /// The widths the top's arrangement depends on: the figures go beside Solved from 1000, the Next cards in a row from 760.
    private (bool Wide, bool WideNext) OutcomeLayout() => (pageWidth >= 1000, pageWidth >= 760);

    /// Solved or not, with its tests, then the four figures; a Codebase project has its solve card's facts instead. Then Next.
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

    private FrameworkElement OutcomeTop(PracticeOutcome practice, List<PracticeTile> tiles, SolveFacts? project, int? tasks)
    {
        var solved = PracticeTiles.Solved(practice);
        var word = ReportText.Display(PracticeTiles.Headline(practice), 34, solved ? Palette.Positive : Palette.Label);
        word.MaxLines = 1;
        var headline = Ui.Column(4, word, ReportText.Wrapped(PracticeTiles.TestsLine(practice, tasks), 13, Palette.Label2));
        if (project is not null)
        {
            var title = Ui.Text(project.Title, 13, Palette.Label, FontWeights.Medium);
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
        FrameworkElement result = headline;
        if (tiles.Count > 0)
        {
            var row = new EqualColumns(tiles.Count, 10) { HorizontalAlignment = HorizontalAlignment.Stretch };
            foreach (var tile in tiles) row.Children.Add(Tile(tile));
            if (outcomeLayout.Wide)
            {
                var grid = new Grid { ColumnSpacing = 28 };
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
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

    /// One figure: its label, the number or word, and the line under it.
    private static FrameworkElement Tile(PracticeTile tile)
    {
        var label = Ui.Text(tile.Label, 11.5, Palette.Label3);
        label.MaxLines = 1;
        var value = tile.IsWords ? Ui.Text(tile.Value, 16, Palette.Label, FontWeights.SemiBold) : Ui.Text(tile.Value, 22, Palette.Label, FontWeights.Medium, mono: true);
        if (!tile.IsWords) value.CharacterSpacing = Font.Tracking(-0.5, 22);
        value.MaxLines = 1;
        value.MinHeight = 28;
        value.VerticalAlignment = VerticalAlignment.Bottom;
        var tint = tile.Tone switch { PracticeTile.ToneType.Good => Palette.Positive, PracticeTile.ToneType.Bad => Palette.Negative, _ => Palette.Label2 };
        var detail = Ui.Text(tile.Detail.Length == 0 ? " " : tile.Detail, 11.5, tint, tile.Tone == PracticeTile.ToneType.Plain ? FontWeights.Normal : FontWeights.SemiBold);
        detail.MaxLines = 1;
        detail.TextTrimming = TextTrimming.CharacterEllipsis;
        if (tile.Detail.Length > 0) detail.Help(tile.Detail);
        return new Border
        {
            Padding = new Thickness(12, 10, 12, 10), HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch,
            CornerRadius = new CornerRadius(10), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = Ui.Column(4, label, value, detail),
        };
    }

    /// What to do next: only what the app does today. Practice again; an interview on it, where the question has one; and the solutions, for
    /// a question with code to compare (a Codebase project's solve card offers none).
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

    /// "Next": the steps as numbered cards in a row (under one another on a narrow page).
    private FrameworkElement? NextStrip(List<(string Title, string Detail, string Symbol, Action Run)> steps)
    {
        if (steps.Count == 0) return null;
        Panel cards = outcomeLayout.WideNext ? new EqualColumns(steps.Count, 12) : new StackPanel { Spacing = 10 };
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var button = new PlainButton
            {
                Content = new NextTimeCard(i + 1, step.Detail, eyebrow: step.Title), HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch,
            };
            AutomationProperties.SetName(button, step.Title);
            button.Click += (_, _) => step.Run();
            cards.Children.Add(button);
        }
        var column = Ui.Column(10, new SectionLabel("Next"), cards);
        column.HorizontalAlignment = HorizontalAlignment.Stretch;
        column.Margin = new Thickness(0, 22, 0, 0);
        return column;
    }

    /// The page to a row of the review (`proxy.scrollTo(id, anchor: .top)`).
    private void ScrollTo(string id)
    {
        if (scroller is null || review?.RowFor(id) is not { } row) return;
        try
        {
            var y = row.TransformToVisual((UIElement)scroller.Content).TransformPoint(new Windows.Foundation.Point(0, 0)).Y;
            scroller.ChangeView(null, Math.Max(0, y - 8), null, disableAnimation: false);
        }
        catch { }
    }

    private static FrameworkElement Titled(string label, UIElement content, double top)
    {
        var column = Ui.Column(12, new SectionLabel(label), content);
        column.Margin = new Thickness(0, top, 0, 0);
        return column;
    }

    /// The hints asked for and the help sessions joined, one under the other; null when there were none.
    private FrameworkElement? Notes(PracticeOutcome practice)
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
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var clock = Ui.Text(Format.Clock(hint.At), 11.5, Palette.Label3, mono: true);
                clock.VerticalAlignment = VerticalAlignment.Top;
                clock.Margin = new Thickness(0, 2, 0, 0);
                var words = ReportText.Wrapped("", 13.5, Palette.Label, lineSpacing: 3);
                foreach (var run in InlineMarkdown.Runs(hint.Text)) words.Inlines.Add(run);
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

    /// What changed, for a project of several files; else the whiteboard and the final code, side by side once there is room for both. The
    /// hints and help go beside the code when it is on its own and there is room, under the rest otherwise.
    private FrameworkElement Work(SessionHistoryEntry entry, PracticeOutcome practice)
    {
        workTwoColumns = pageWidth >= Metrics.TwoColumnWidth;
        notesBeside = pageWidth >= NotesBesideWidth;
        var isProject = entry.Record.BuildFormat is not null || entry.Record.CodebaseFormat is not null;
        var codeColumn = Ui.Column(12, new SectionLabel("Final code"), new CodeBlock(practice.FinalCode, RawEnum.Of(entry.Language)));
        if (changesLoaded && isProject)
        {
            var note = ReportText.Wrapped("This attempt was saved before its starting files were kept, so only the entry file is shown.", 12.5, Palette.Label3);
            codeColumn.Children.Add(note);
        }
        codeColumn.Margin = new Thickness(0, 28, 0, 0);
        var notes = Notes(practice);
        if (!changesLoaded && isProject)
        {
            // A project's files are still being compared.
            return notes ?? new Grid();
        }
        if (changes is { } diff)
        {
            var column = Ui.Column(0, new WhatYouChanged(diff, RawEnum.Of(entry.Language), entry.Record.CodebaseFormat?.WithAI == true) { Margin = new Thickness(0, 28, 0, 0) });
            if (boardImage is { } picture) column.Children.Add(Titled("Whiteboard", new BoardPicture(picture), 28));
            if (notes is not null) column.Children.Add(notes);
            return column;
        }
        if (boardImage is { } board)
        {
            var columns = new OneOrTwoColumns(workTwoColumns, 32);
            columns.Children.Add(Titled("Whiteboard", new BoardPicture(board), 28));
            columns.Children.Add(OneOrTwoColumns.InSecondColumn(codeColumn));
            return notes is null ? columns : Ui.Column(0, columns, notes);
        }
        if (notes is null) return codeColumn;
        var sides = new OneOrTwoColumns(notesBeside, 32);
        sides.Children.Add(codeColumn);
        sides.Children.Add(OneOrTwoColumns.InSecondColumn(notes));
        return sides;
    }

    /// A project's files against its start. A Codebase attempt saved before the start was kept takes it from its question; the assistant's
    /// pastes are matched in each file.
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
        // Compared off the window's thread: a long file's diff is real work.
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
#endif
}

/// "Help": each help session of the attempt, when it was and what was said, oldest first. A help session has no History row of
/// its own; this is where it is read. Each conversation is folded under its one line, which says how long it was; the timeline above already shows
/// when.
public sealed partial class PracticeHelpSessions
#if !OG_PURE
    : UserControl
#endif
{
#if !OG_PURE
    public PracticeHelpSessions(List<SavedSession> sessions, string interviewerName)
    {
        IsTabStop = false;
        var column = Ui.Column(12, new SectionLabel("Help"));
        for (var index = 0; index < sessions.Count; index++)
        {
            var session = sessions[index];
            var (chevron, turn) = ReportText.Chevron(9.5, Palette.Label3);
            var heading = Ui.Row(8, chevron, Ui.Text(Heading(index, sessions.Count, session), 12.5, Palette.Label2, FontWeights.Medium));
            chevron.VerticalAlignment = VerticalAlignment.Center;
            var button = new PlainButton { Content = heading, HorizontalAlignment = HorizontalAlignment.Left };
            AutomationProperties.SetHelpText(button, "Shows the conversation");
            var name = session.Entry.Record.InterviewerName.Length == 0 ? interviewerName : session.Entry.Record.InterviewerName;
            var lines = Ui.Column(2);
            foreach (var line in session.Transcript) lines.Children.Add(new TranscriptLine(line, name));
            var conversation = new Border
            {
                Padding = new Thickness(12), HorizontalAlignment = HorizontalAlignment.Stretch, CornerRadius = new CornerRadius(12), Background = Palette.Raised,
                BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = lines, Visibility = Visibility.Collapsed,
            };
            button.Click += (_, _) =>
            {
                var open = conversation.Visibility == Visibility.Collapsed;
                conversation.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
                turn.Angle = open ? 90 : 0;
                AutomationProperties.SetHelpText(button, open ? "Hides the conversation" : "Shows the conversation");
            };
            column.Children.Add(Ui.Column(8, button, conversation));
        }
        Content = column;
    }
#endif

    /// A help session's line: which, when, how long, by voice or text, and how many lines were said.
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
public sealed partial class CodebaseVerdictSection
#if !OG_PURE
    : UserControl
#endif
{
    /// What the section says, line by line: also what a test reads to check that no hidden test is named.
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

#if !OG_PURE
    public CodebaseVerdictSection(CodebaseAttempt attempt)
    {
        IsTabStop = false;
        var column = Ui.Column(10, new SectionLabel(attempt.Format.Submits ? "At Submit" : "At Finish"));
        foreach (var line in Lines(attempt)) column.Children.Add(Ui.Text(line, 13, Palette.Label));
        Content = column;
    }
#endif
}

/// The final tests in words, for the line under Solved or Not solved.
public static class PracticeFacts
{
    /// Examples and hidden tests apart; a question with no hidden tests doesn't show "hidden 0/0".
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
