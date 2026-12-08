using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
#endif

namespace OpenGrind.App;

/// A Codebase attempt's page body: the Interview's verdict on its five steps (a review, and an Interview report written before the
/// verdict was kept, its headline), the scores as a radar beside where to focus, the session as a timeline with the report's moments
/// numbered on it, the skills' rows, and what the tests, the planted bugs and the first minutes say. The Interview's report is written
/// as the page opens if it isn't yet; a With AI practice's review only when asked for.
public sealed partial class CodebaseAttemptReview
#if !OG_PURE
    : UserControl
#endif
{
    /// Words whose full stop doesn't end a sentence ("e.g. hash maps").
    private static readonly HashSet<string> abbreviations = ["e.g", "i.e", "vs", "etc", "approx", "cf", "a.m", "p.m", "mr", "mrs", "ms", "dr", "no"];

    [GeneratedRegex("""[.?!]["”’')]*(?=\s+["“‘(\p{Lu}0-9])""")]
    private static partial Regex SentenceEnd();

    /// The headline's first sentence: the rest of what it says is under the scores.
    /// A sentence ends at a full stop, a question mark or an exclamation mark (and any closing quote or bracket) followed by
    /// space and then a capital, a digit or an opening quote; a full stop after a known abbreviation doesn't end one.
    /// Text with no such end is one sentence.
    public static string FirstSentence(string text)
    {
        var trimmed = text.Trim();
        var from = 0;
        while (SentenceEnd().Match(trimmed, from) is { Success: true } end)
        {
            var before = trimmed[..end.Index];
            var word = before.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?.ToLowerInvariant().Trim('(', '"', '“') ?? "";
            if (trimmed[end.Index] == '.' && abbreviations.Contains(word))
            {
                from = end.Index + end.Length;
                continue;
            }
            return trimmed[..(end.Index + end.Length)];
        }
        return trimmed;
    }

    /// The headline after its first sentence, which the top already says; null when there is nothing more.
    public static string? AfterFirstSentence(string text)
    {
        var trimmed = text.Trim();
        var rest = trimmed[FirstSentence(trimmed).Length..].Trim();
        return rest.Length == 0 ? null : rest;
    }

    public static string RowID(CodebaseDimension dimension) => SkillScoreRows.RowID(RawEnum.Of(dimension));

    /// The skills' rows: each dimension's score, its change since the last report or review on this question, its line over the earlier
    /// ones in this format (`history`, oldest first), and the work log moments behind it with their pins' numbers.
    public static List<SkillScoreRow> SkillRows(CodebaseReport report, bool withAI, List<CodebaseWorkLogLine> log, List<SessionTimeline.Pin> pins,
        EarlierScores? earlier, List<EarlierScores> history)
    {
        var before = history.Skip(Math.Max(0, history.Count - (SkillTrendPoint.Window - 1))).ToList();
        return report.Ordered(withAI).Select(d =>
        {
            var raw = RawEnum.Of(d.Dimension);
            var moments = d.Moments.Select((moment, index) => new SkillMoment(
                pins.FirstOrDefault(p => p.Id == SessionTimeline.PinID(d.Dimension, index))?.Number,
                $"{CodebaseLog.Time(moment.Line, log)}  {CodebaseLog.Describe(moment.Line, log)}", moment.Comment)).ToList();
            int? change = d.Score is { } score && earlier is not null && earlier.Scores.TryGetValue(raw, out var last) ? score - last : null;
            return new SkillScoreRow
            {
                Id = raw, Name = d.Dimension.Title, Score = d.Score, Summary = d.Summary, Moments = moments, Change = change,
                Trend = d.Score is { } s ? [.. before.Where(p => p.Scores.ContainsKey(raw)).Select(p => p.Scores[raw]), s] : [],
            };
        }).ToList();
    }
}

#if !OG_PURE
public sealed partial class CodebaseAttemptReview : UserControl
{
    private readonly AppModel app;
    private readonly string sessionID;
    private readonly SessionDirectory directory;
    private readonly CodebaseAttempt attempt;
    private readonly bool interview;
    /// The format's phases in order, as (id, title), from the question when it could be read.
    private readonly List<(string Id, string Title)> phases;
    /// Tells the page whether a report or review is written, for its header.
    private readonly Action<bool> onReport;
    /// Scrolls the page to a view's id (a dimension's row).
    private readonly Action<string> scrollTo;

    private CodebaseReport? report;
    /// Built once per report (a pass over the whole work log), not on every redraw.
    private SessionTimeline? timeline;
    private bool writing;
    private string? problem;
    private double width;
    /// The last report or review of the same kind on the same question, drawn dashed on the radar.
    private EarlierScores? earlier;
    /// The reports of the same kind and format before this one, on its scale, oldest first: each skill's line.
    private List<EarlierScores> history = [];
    private bool started;
    private (bool Stacked, bool Row, bool Wide, bool Columns)? mode;

    private SkillRadar? radar;
    private SkillScoreRows? skillRows;
    /// The skill picked out on the radar and the rows together.
    private readonly SkillFocus focus = new();
    private readonly StackPanel column = new() { Orientation = Orientation.Vertical };
    private readonly ContentPresenter topHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter timelineHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter bodyHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };

    private bool WithAI => attempt.Format.WithAI;
    /// On your own practice has nothing to review: the tests say it all.
    private bool Reviewed => interview || WithAI;

    public CodebaseAttemptReview(AppModel app, string sessionID, SessionDirectory directory, CodebaseAttempt attempt, bool interview,
        List<(string Id, string Title)> phases, Action<bool> onReport, Action<string> scrollTo)
    {
        this.app = app;
        this.sessionID = sessionID;
        this.directory = directory;
        this.attempt = attempt;
        this.interview = interview;
        this.phases = phases;
        this.scrollTo = scrollTo;
        this.onReport = onReport;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        timelineHost.Margin = new Thickness(0, 28, 0, 0);
        var rule = Hairline.Make();
        rule.Margin = new Thickness(0, 20, 0, 0);
        column.Children.Add(topHost);
        column.Children.Add(timelineHost);
        column.Children.Add(rule);
        column.Children.Add(bodyHost);
        Content = column;
        focus.Changed += () => { if (radar is not null) radar.Focused = focus.Value; };
        SizeChanged += (_, e) =>
        {
            width = e.NewSize.Width;
            if (report is not null && ModeNow() != mode) Render();
        };
        Loaded += (_, _) => Start();
    }

    /// The row of a dimension, for the page to scroll to (`RowID`).
    public FrameworkElement? RowFor(string id) => skillRows?.RowFor(id);

    private async void Start()
    {
        if (started) return;
        started = true;
        report = directory.ReadCodebaseReport();
        onReport(report is not null);
        BuildTimeline();
        Render();
        // An Interview's report is part of it: written as soon as its page opens, as an interview's is at its end.
        if (report is null && interview) Write();
        await LoadEarlier();
    }

    /// The last report on this question and the earlier ones in this format, on this report's scale: again once a report is written.
    private async Task LoadEarlier()
    {
        if (!Reviewed) return;
        try
        {
            earlier = await app.EarlierCodebaseScores(sessionID, interview);
            if (report is { } r && app.History.FirstOrDefault(e => e.Id == sessionID) is { } entry)
                history = await app.CodebaseSkillHistory(interview, attempt.Format, r.MaxScore, before: entry.Date);
            if (report is not null) Render();
        }
        catch (Exception e) { Log.Error($"The earlier scores couldn't be read: {e.Message}"); }
    }

    /// The phases with titles: the question's, else the report's, else the verdict's. Only the first two list every phase the
    /// format runs; the verdict's has only those with tests, so its first isn't known to be where the session began.
    private (List<(string Id, string Title)> Phases, bool FirstIsKnown) KnownPhases()
    {
        if (phases.Count > 0) return (phases, true);
        if (report is not null) return (report.Outcome.Select(o => (o.Id, o.Title)).ToList(), true);
        return ((attempt.Verdict?.Outcomes ?? attempt.LastRun?.Outcomes ?? []).Select(o => (o.Phase, o.Title)).ToList(), false);
    }

    private void BuildTimeline()
    {
        var known = KnownPhases();
        timeline = SessionTimeline.Codebase(attempt.Log, attempt.Seconds, known.Phases, report, WithAI, interview, known.FirstIsKnown);
        Action<SessionTimeline.Pin> show = Show;
        (string Title, Action<SessionTimeline.Pin> Run)? pinAction = report is null ? null : ("Show under its score", show);
        var view = new SessionTimelineView(timeline, null, pinAction, _ => { });
        timelineHost.Content = view;
    }

    /// The report is there, or has changed: the timeline carries its pins, and the page is drawn again.
    private void ReportChanged()
    {
        BuildTimeline();
        onReport(report is not null);
        Render();
        _ = LoadEarlier();
    }

    // MARK: The page

    private (bool Stacked, bool Row, bool Wide, bool Columns) ModeNow()
    {
        var hasRadar = report is not null && Scored(report).Count >= 3;
        var wide = width >= 1300;
        return (!hasRadar || width < SkillRadar.FrameSize(Scored(report!), report!.MaxScore).Width + ScoredTop.FocusBesideRadar, !hasRadar && width >= 700, wide,
            !wide && width >= 900);
    }

    private void Render()
    {
        skillRows = null;
        radar = null;
        mode = ModeNow();
        if (report is { } r)
        {
            topHost.Margin = new Thickness(0, 22, 0, 0);
            topHost.Content = Top(r);
            // The rows, and the facts beside them once the page is wide enough, else under them.
            var scoresColumn = Scores(r);
            scoresColumn.Margin = new Thickness(0, 30, 0, 0);
            var facts = Facts(r, stacked: mode!.Value.Wide);
            facts.Margin = new Thickness(0, mode.Value.Wide ? 30 : 36, 0, 0);
            OneOrTwoColumns.InSecondColumn(facts);
            var body = new OneOrTwoColumns(mode.Value.Wide, 48);
            body.Children.Add(scoresColumn);
            body.Children.Add(facts);
            bodyHost.Content = body;
        }
        else
        {
            topHost.Content = null;
            topHost.Margin = new Thickness(0);
            var bars = new CodebaseOutcomeBars(attempt) { Margin = new Thickness(0, 30, 0, 0) };
            var body = Ui.Column(0, bars);
            if (Reviewed) body.Children.Add(WriteCard());
            bodyHost.Content = body;
        }
    }

    // MARK: The top: the verdict or one line, the radar, and three places to focus

    /// The scores the radar draws: the scored dimensions in the format's order.
    private List<SkillScore> Scored(CodebaseReport report) =>
        report.Ordered(WithAI).Where(d => d.Score is not null).Select(d => new SkillScore(d.Dimension.Id, d.Dimension.Title, d.Score!.Value)).ToList();

    /// The verdict (an Interview's: its word, the headline's first sentence, the five steps) or the headline's first sentence, then the
    /// small radar beside where to focus, all in the first screen, as an interview report's top. Without three scores there is no radar, and
    /// the cards sit in a row.
    private FrameworkElement Top(CodebaseReport report)
    {
        var skills = Scored(report);
        var hasRadar = skills.Count >= 3;
        var stacked = width < SkillRadar.FrameSize(skills, report.MaxScore).Width + ScoredTop.FocusBesideRadar;
        var next = report.NextTime.Take(3).ToList();

        var top = Ui.Column(0);
        if (report.Overall is { } overall)
        {
            top.Children.Add(new SectionLabel("Verdict"));
            var word = ReportText.Display(overall.DisplayName, 34, Palette.Label);
            word.MaxLines = 1;
            word.VerticalAlignment = VerticalAlignment.Bottom;
            var sentence = SummaryText.Wrapped(FirstSentence(report.Headline), 16, Palette.Label);
            sentence.MaxWidth = Metrics.ReadingWidth;
            sentence.VerticalAlignment = VerticalAlignment.Bottom;
            sentence.Margin = new Thickness(0, 0, 0, 5);
            sentence.Help(report.Headline);
            var line = new Grid { ColumnSpacing = 18, Margin = new Thickness(0, 2, 0, 0) };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.Children.Add(word);
            Grid.SetColumn(sentence, 1);
            line.Children.Add(sentence);
            top.Children.Add(line);
            top.Children.Add(new VerdictScale(overall, earlier?.Overall, Math.Min(430, Math.Max(300, width - 200))) { Margin = new Thickness(0, 6, 0, 0) });
        }
        else
        {
            var first = SummaryText.Wrapped(FirstSentence(report.Headline), 19, Palette.Label, FontWeights.SemiBold);
            first.MaxWidth = Metrics.ReadingWidth;
            first.HorizontalAlignment = HorizontalAlignment.Left;
            first.Help(report.Headline);
            first.Margin = new Thickness(0, 6, 0, 0);
            top.Children.Add(new SectionLabel(interview ? "The report" : "The review"));
            top.Children.Add(first);
        }

        FrameworkElement? radarColumn = null;
        if (hasRadar)
        {
            radar = new SkillRadar(skills, id => focus.Set(id), report.MaxScore, earlier?.Scores) { Focused = focus.Value, Margin = new Thickness(0, 6, 0, 0) };
            var stack = Ui.Column(10, radar);
            if (earlier is { } e && SkillRadar.EarlierScores(skills, e.Scores) is not null)
                stack.Children.Add(new EarlierNote(e.Date, interview ? "interview on this question" : "review on this question"));
            stack.VerticalAlignment = VerticalAlignment.Top;
            stack.HorizontalAlignment = HorizontalAlignment.Left;
            radarColumn = stack;
        }

        FrameworkElement? cardsColumn = null;
        if (next.Count > 0)
        {
            // Beside the radar, one under the other; with no radar, in a row once the page is wide enough for three.
            var row = !hasRadar && width >= 700;
            Panel cards = row ? new EqualColumns(next.Count, 12) : new StackPanel { Spacing = 10 };
            for (var i = 0; i < next.Count; i++)
            {
                var card = new NextTimeCard(i + 1, next[i]);
                // One under the other, each only as tall as its words (a card fills its row's height otherwise).
                if (!row) card.VerticalAlignment = VerticalAlignment.Top;
                cards.Children.Add(card);
            }
            var stack = Ui.Column(8);
            if (hasRadar)
            {
                var mark = Ui.Image("scope", 10.5, Palette.AccentText);
                mark.FontWeight = FontWeights.SemiBold;
                mark.VerticalAlignment = VerticalAlignment.Center;
                stack.Children.Add(Ui.Row(6, mark, new SectionLabel("Where to focus")));
            }
            stack.Children.Add(cards);
            if (!hasRadar) stack.MaxWidth = Metrics.ReadingWidth;
            stack.HorizontalAlignment = HorizontalAlignment.Stretch;
            stack.VerticalAlignment = VerticalAlignment.Top;
            cardsColumn = stack;
        }

        FrameworkElement layout;
        if (!hasRadar || stacked)
        {
            var stack = Ui.Column(16);
            if (radarColumn is not null) stack.Children.Add(radarColumn);
            if (cardsColumn is not null) stack.Children.Add(cardsColumn);
            layout = stack;
        }
        else
        {
            var grid = new Grid { ColumnSpacing = 36 };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.Children.Add(radarColumn!);
            if (cardsColumn is not null)
            {
                Grid.SetColumn(cardsColumn, 1);
                grid.Children.Add(cardsColumn);
            }
            layout = grid;
        }
        layout.Margin = new Thickness(0, 18, 0, 0);
        top.Children.Add(layout);
        return top;
    }

    // MARK: Scores

    /// The rest of the headline and the skills' rows, in step with the radar at the top: hover a row to pick it out there.
    private FrameworkElement Scores(CodebaseReport report)
    {
        var column = Ui.Column(10);
        if (AfterFirstSentence(report.Headline) is { } rest)
        {
            var text = SummaryText.Wrapped(rest, 12.5, Palette.Label2, selectable: true);
            text.MaxWidth = Metrics.ReadingWidth;
            text.HorizontalAlignment = HorizontalAlignment.Left;
            column.Children.Add(text);
        }
        skillRows = new SkillScoreRows(SkillRows(report, WithAI, attempt.Log, timeline?.Pins ?? [], earlier, history), report.MaxScore, focused: focus);
        column.Children.Add(skillRows);
        return column;
    }

    /// A picked moment's text, opened under its score.
    private async void Show(SessionTimeline.Pin picked)
    {
        var id = new string([.. picked.Id.TakeWhile(c => c != '#')]);
        if (RawEnum.Parse<CodebaseDimension>(id) is not { } dimension) return;
        skillRows?.Open(RawEnum.Of(dimension));
        await Task.Delay(50);
        scrollTo(RowID(dimension));
    }

    // MARK: Facts: the tests, the bugs, the first minutes, the answers

    private FrameworkElement Facts(CodebaseReport report, bool stacked)
    {
        var bugs = CodebaseBugChip.Chips(report);
        var readFirst = CodebaseWorkLogLine.ReadFirst(attempt.Log);
        var bars = new CodebaseOutcomeBars(attempt);

        var planted = Ui.Column(10, new SectionLabel("Planted bugs"));
        if (bugs.Count == 0)
        {
            planted.Children.Add(SummaryText.Wrapped(
                attempt.Runs is null ? "This attempt was saved before runs were kept, so which bug was fixed when isn't known." : "None in the phases this format runs.",
                12.5, Palette.Label3, selectable: false));
        }
        else
        {
            var flow = new ChipFlow(6);
            foreach (var chip in bugs) flow.Children.Add(new BugChip(chip));
            planted.Children.Add(flow);
        }

        var answers = Ui.Column(16);
        if (readFirst is not null)
        {
            var count = Ui.Text(readFirst.Count.ToString(CultureInfo.InvariantCulture), 22, readFirst.Count == 0 ? Palette.Warning : Palette.Label, FontWeights.Medium, mono: true);
            var unit = Ui.Text(readFirst.Count == 1 ? "file read" : "files read", 12.5, Palette.Label2);
            unit.VerticalAlignment = VerticalAlignment.Bottom;
            unit.Margin = new Thickness(0, 0, 0, 3);
            var block = Ui.Column(8, new SectionLabel("Before the first prompt"), Ui.Row(8, count, unit));
            if (readFirst.Count > 0)
            {
                var files = SummaryText.Wrapped(string.Join(", ", readFirst), 11.5, Palette.Label3, selectable: false);
                Font.Mono(files, 11.5);
                block.Children.Add(files);
            }
            answers.Children.Add(block);
        }
        if (report.Explain.Count > 0)
        {
            var block = Ui.Column(8, new SectionLabel("Your answers"));
            foreach (var e in report.Explain)
            {
                var chip = new VerdictChip(e.Verdict) { Width = 84, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
                var comment = SummaryText.Wrapped(e.Comment, 12, Palette.Label2);
                var line = new Grid { ColumnSpacing = 8 };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(84) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.Children.Add(chip);
                Grid.SetColumn(comment, 1);
                line.Children.Add(comment);
                block.Children.Add(line);
            }
            answers.Children.Add(block);
        }

        if (!stacked && width >= 900)
        {
            var columns = new EqualColumns(3, 28);
            columns.Children.Add(bars);
            columns.Children.Add(planted);
            columns.Children.Add(answers);
            return columns;
        }
        return Ui.Column(28, bars, planted, answers);
    }

    // MARK: Writing

    private FrameworkElement WriteCard()
    {
        var card = Ui.Column(8, new SectionLabel(interview ? "The report" : "The review"));
        card.Margin = new Thickness(0, 30, 0, 0);
        if (writing)
        {
            card.Children.Add(Ui.Row(8, new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 14, Height = 14 },
                Ui.Text(interview ? "Writing the report…" : "Reviewing how you used the assistant…", 13, Palette.Label2)));
            return card;
        }
        if (!interview)
        {
            var note = SummaryText.Wrapped(
                "One call on the report's model looks at how you read the code, directed and checked the assistant, and owned what you kept, and checks your answers against the key.",
                12.5, Palette.Label3, selectable: false);
            note.MaxWidth = Metrics.ReadingWidth;
            note.HorizontalAlignment = HorizontalAlignment.Left;
            card.Children.Add(note);
        }
        var button = new OpenGrindButton(OpenGrindButton.Words(interview ? "Write the report" : "Review how I used the assistant", OpenGrindButton.Kind.Primary),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Regular) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => Write();
        card.Children.Add(button);
        if (problem is not null)
        {
            // A grid so the sentence wraps inside the card; a row would give it infinite width.
            var warning = new Grid { ColumnSpacing = 6 };
            warning.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            warning.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var warningIcon = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative);
            var warningText = SummaryText.Wrapped(problem, 12.5, Palette.Negative);
            Grid.SetColumn(warningText, 1);
            warning.Children.Add(warningIcon);
            warning.Children.Add(warningText);
            card.Children.Add(warning);
        }
        return card;
    }

    private async void Write()
    {
        // One paid call per attempt at a time, however often the page opens.
        if (writing) return;
        if (app.CodebaseReportsWriting.Contains(sessionID))
        {
            writing = true;
            Render();
            // Another page is writing it: wait for it to finish, then read what it kept.
            while (app.CodebaseReportsWriting.Contains(sessionID)) await Task.Delay(500);
            report = directory.ReadCodebaseReport();
            writing = false;
            if (report is not null) ReportChanged(); else Render();
            return;
        }
        writing = true;
        problem = null;
        Render();
        try
        {
            report = await app.WriteCodebaseReport(sessionID, interview ? CodebaseReportKind.Interview : CodebaseReportKind.Review);
        }
        catch (Exception e)
        {
            report = directory.ReadCodebaseReport();
            if (report is null) problem = e.Message;
        }
        writing = false;
        if (report is not null) ReportChanged(); else Render();
    }
}

/// One of the next time points, numbered as the report ranks them; a Learn summary's next steps too, with the kind of step
/// above its words and its button under them.
public sealed partial class NextTimeCard : UserControl
{
    public NextTimeCard(int number, string text, string? eyebrow = null, UIElement? footer = null)
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        var digit = Ui.Text(number.ToString(CultureInfo.InvariantCulture), 12, Palette.AccentText, FontWeights.Bold);
        digit.HorizontalAlignment = HorizontalAlignment.Center;
        digit.VerticalAlignment = VerticalAlignment.Center;
        var badge = new Border
        {
            Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, Child = digit, VerticalAlignment = VerticalAlignment.Top,
        };
        var words = Ui.Column(6);
        if (eyebrow is not null)
        {
            var title = Ui.Text(eyebrow, 12, Palette.Label, FontWeights.SemiBold);
            title.MinHeight = 22;
            title.VerticalAlignment = VerticalAlignment.Center;
            words.Children.Add(title);
        }
        words.Children.Add(SummaryText.Wrapped(text, 13, eyebrow is null ? Palette.Label : Palette.Label2, lineSpacing: 3));
        if (footer is not null) words.Children.Add(footer);
        var grid = new Grid { ColumnSpacing = 11, Padding = new Thickness(14, 12, 14, 12) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(badge);
        Grid.SetColumn(words, 1);
        grid.Children.Add(words);
        Content = new Border
        {
            CornerRadius = new CornerRadius(10), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = grid,
            HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch,
        };
    }
}

/// A planted bug and how it ended, in the colour that says it: green fixed, violet fixed with the assistant, red not fixed, grey
/// when nothing judged it.
public sealed partial class BugChip : UserControl
{
    public BugChip(CodebaseBugChip chip)
    {
        IsTabStop = false;
        var (symbol, tint, fill, words) = chip.State switch
        {
            CodebaseBugChip.StateType.ByYou => ("checkmark", Palette.Positive, Palette.PositiveFill, "fixed by you"),
            CodebaseBugChip.StateType.WithAssistant => ("sparkles", Palette.Violet, Palette.VioletFill, "fixed with the assistant"),
            CodebaseBugChip.StateType.ByFinish => ("checkmark", Palette.Positive, Palette.PositiveFill, "fixed by Finish"),
            CodebaseBugChip.StateType.NotFixed => ("xmark", Palette.Negative, Palette.NegativeFill, "not fixed"),
            _ => ("minus", Palette.Label3, Palette.Fill, "not checked"),
        };
        var icon = Ui.Image(symbol, 10, tint);
        icon.FontWeight = FontWeights.Bold;
        var label = Ui.Text(chip.Label, 12, Palette.Label, FontWeights.Medium);
        label.MaxLines = 1;
        label.TextTrimming = TextTrimming.CharacterEllipsis;
        var row = Ui.Row(6, icon, label, Ui.Text(words, 11.5, tint));
        row.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Height = 26, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(13), Background = fill, Child = row };
        if (Help(chip.State) is { Length: > 0 } help) ToolTipService.SetToolTip(this, help);
        AutomationProperties.SetName(this, $"{chip.Label}, {words}");
    }
}

/// An explain answer's verdict against the key.
internal sealed partial class VerdictChip : UserControl
{
    public VerdictChip(CodebaseReport.ExplainCheck.VerdictType verdict)
    {
        IsTabStop = false;
        var (tint, fill) = verdict switch
        {
            CodebaseReport.ExplainCheck.VerdictType.Right => (Palette.Positive, Palette.PositiveFill),
            CodebaseReport.ExplainCheck.VerdictType.Partly => (Palette.Warning, Palette.WarningFill),
            _ => (Palette.Negative, Palette.NegativeFill),
        };
        var raw = RawEnum.Of(verdict);
        var text = Ui.Text(char.ToUpperInvariant(raw[0]) + raw[1..], 11.5, tint, FontWeights.SemiBold);
        text.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Height = 22, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(11), Background = fill, Child = text, HorizontalAlignment = HorizontalAlignment.Left };
    }
}

/// Each phase's tests at Finish (an assessment: its Submit) as a bar: the share that passed, with the count beside it. No test
/// is named: a hidden test's id names the edge it checks.
public sealed partial class CodebaseOutcomeBars : UserControl
{
    public CodebaseOutcomeBars(CodebaseAttempt attempt)
    {
        IsTabStop = false;
        var column = Ui.Column(10, new SectionLabel(attempt.Format.Submits ? "At Submit" : "At Finish"));
        var judged = attempt.Format.Submits ? attempt.Submission : attempt.Verdict;
        var lines = CodebaseVerdictSection.Lines(attempt);
        if (judged is { } run && run.Status.RanTests && run.Outcomes is { Count: > 0 } outcomes)
        {
            foreach (var o in outcomes)
            {
                var passed = o.Examples.Passed + o.Hidden.Passed + o.Large.Passed;
                var total = o.Examples.Total + o.Hidden.Total + o.Large.Total;
                var tint = o.Passed ? Palette.Positive : Palette.Negative;
                var title = Ui.Text(o.Title, 13, Palette.Label, FontWeights.Medium);
                title.MaxLines = 1;
                title.TextTrimming = TextTrimming.CharacterEllipsis;
                var head = new Grid { ColumnSpacing = 8 };
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var mark = Ui.Image(o.Passed ? "checkmark.circle.fill" : "xmark.circle.fill", 12, tint);
                head.Children.Add(mark);
                Grid.SetColumn(title, 1);
                head.Children.Add(title);
                var count = Ui.Text($"{passed}/{total}", 12, tint, FontWeights.SemiBold, mono: true);
                Grid.SetColumn(count, 2);
                head.Children.Add(count);

                var item = Ui.Column(5, head);
                if (o.Failed is { IsEmpty: false } failed) item.Children.Add(Ui.Text(failed.Text, 11.5, Palette.Label3));
                var bar = new Grid { Height = 5 };
                bar.Children.Add(new Border { CornerRadius = new CornerRadius(2.5), Background = Palette.FillStrong });
                if (total > 0 && passed > 0)
                {
                    bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(passed, GridUnitType.Star) });
                    bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(total - passed, GridUnitType.Star) });
                    bar.Children.Add(new Border { CornerRadius = new CornerRadius(2.5), Background = tint });
                }
                item.Children.Add(bar);
                if (lines.FirstOrDefault(l => l.StartsWith(o.Title, StringComparison.Ordinal)) is { } help) item.Help(help);
                column.Children.Add(item);
            }
        }
        else
        {
            foreach (var line in lines) column.Children.Add(SummaryText.Wrapped(line, 12.5, Palette.Label2, selectable: false));
        }
        Content = column;
    }
}
#endif

/// A planted bug's chip: the words its hover says.
public sealed partial class BugChip
#if !OG_PURE
    : UserControl
#endif
{
    public static string Help(CodebaseBugChip.StateType state) => state switch
    {
        CodebaseBugChip.StateType.ByFinish => "Its tests passed at Finish; the hidden ones ran only then, so when it was fixed isn't known.",
        CodebaseBugChip.StateType.NotFixed => "Its tests didn't all pass at Finish.",
        CodebaseBugChip.StateType.NotChecked => "Nothing judged its tests: Finish didn't run them, or they weren't on this PC.",
        _ => "",
    };
}

/// A work log line in a few words, and its time.
public static class CodebaseLog
{
    public static string Time(int id, List<CodebaseWorkLogLine> log) =>
        log.FirstOrDefault(l => l.Id == id) is { } line ? Format.Clock(line.At / 1000.0) : "";

    public static string Describe(int id, List<CodebaseWorkLogLine> log)
    {
        if (log.FirstOrDefault(l => l.Id == id) is not { } line) return "";
        switch (line.Action)
        {
            case CodebaseAction.Open a: return $"Opened {a.File}";
            case CodebaseAction.Say a:
                var info = new StringInfo(a.Text);
                var text = info.LengthInTextElements > 120 ? info.SubstringByTextElements(0, 120) + "…" : a.Text;
                return (a.Who == CodebaseAction.Speaker.Candidate ? "You: " : "Interviewer: ") + $"\"{text}\"";
            case CodebaseAction.Prompt a: return $"A prompt of {a.Words} words";
            case CodebaseAction.Reply a: return $"A reply of {a.Lines} lines";
            case CodebaseAction.Copy a: return $"Copied {a.Lines} lines";
            case CodebaseAction.Paste a: return $"Pasted {a.Lines} lines into {a.File}" + (a.Reply is null ? "" : " from the assistant");
            case CodebaseAction.Edit a: return $"Edited {a.File} (+{a.Added} −{a.Removed})";
            case CodebaseAction.Rename a: return $"Renamed {a.File} to {a.To}";
            case CodebaseAction.Run a: return $"Ran the tests: {a.Passed} of {a.Of}";
            case CodebaseAction.PhaseOpened a: return $"Opened the next phase ({a.Phase})";
            case CodebaseAction.ModelSwitched a: return $"Switched to the {RawEnum.Of(a.To)} model";
            case CodebaseAction.Lookup a:
            {
                var said = CodebaseLookup.Compact(a.Tool, a.Target, a.Results);
                return char.ToUpperInvariant(said[0]) + said[1..];
            }
            case CodebaseAction.Attach a:
            {
                var said = CodebaseAttached.Compact(a.What, a.Target, a.Lines);
                return char.ToUpperInvariant(said[0]) + said[1..];
            }
            default: return "";
        }
    }
}
