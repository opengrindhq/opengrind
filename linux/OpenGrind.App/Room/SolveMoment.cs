using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed record SolvedAt(int Run, double At);

public static class SolveMomentExtensions
{
    extension(CodebaseSession session)
    {
        public bool IsJudgedDone
        {
            get
            {
                var tested = session.Progress.Phases.Where(p => p.Kind.HasTests).Select(p => p.Id).ToList();
                var passed = session.PhasesPassed.ToHashSet();
                return session.Progress.IsComplete && tested.Count > 0 && tested.All(passed.Contains);
            }
        }
    }
}

public sealed record PastSolve(DateTimeOffset Date, double? Seconds);

public sealed record SolveFacts(string Title, List<SolveFacts.Fact> Facts)
{
    public enum Mark { Clean, Helped, First, Faster }

    public sealed record Fact(Mark Mark, string Text)
    {
        public bool Stands => Mark is SolveFacts.Mark.First or SolveFacts.Mark.Faster;
    }
}

public sealed record SolveListProgress(string Name, int Done, int Total, string Word)
{
    public string Line => $"{Done} of {Total} {Word}";
    public double Fraction => Total == 0 ? 0 : Math.Min(1, (double)Done / Total);
}

public sealed record SolveCard(
    string Headline, SolveFacts Facts, SolveListProgress? Progress, string? Topic, string? Next, bool Compares, string Quiet, bool QuietGoesBack,
    string? QuietHelp = null, string CompareHelp = "Open the solution beside your code");

public static class SolveMoment
{
    public static string Ordinal(int n)
    {
        var tens = n % 100;
        if (tens is >= 11 and <= 13) return $"{n}th";
        return (n % 10) switch { 1 => $"{n}st", 2 => $"{n}nd", 3 => $"{n}rd", _ => $"{n}th" };
    }

    public static SolveFacts Facts(int run, double seconds, int hints, bool solutionShown, bool helped, List<PastSolve> past)
    {
        var facts = new List<SolveFacts.Fact>
        {
            hints == 0 ? new(SolveFacts.Mark.Clean, "No hints") : new(SolveFacts.Mark.Helped, Format.Count(hints, "hint")),
            solutionShown ? new(SolveFacts.Mark.Helped, "Solution opened") : new(SolveFacts.Mark.Clean, "Without the solution"),
        };
        if (helped) facts.Add(new(SolveFacts.Mark.Helped, "With Sam's help"));
        if (Comparison(seconds, past, "First time solving this") is { } line) facts.Add(line);
        var title = run > 0 ? $"Solved on your {Ordinal(run)} run · {Format.Duration(seconds)}" : $"Solved in {Format.Duration(seconds)}";
        return new SolveFacts(title, facts);
    }

    public static SolveFacts ProjectFacts(int tasks, double seconds, int runs, bool? helped, List<PastSolve> past)
    {
        var facts = new List<SolveFacts.Fact>();
        if (helped is { } h) facts.Add(h ? new(SolveFacts.Mark.Helped, "With Sam's help") : new(SolveFacts.Mark.Clean, "No help asked"));
        if (Comparison(seconds, past, "First time through this project") is { } line) facts.Add(line);
        var title = (tasks > 1 ? $"All {tasks} tasks done" : "Task done") + $" in {Format.Duration(seconds)}";
        if (runs > 0) title += $" · {Format.Count(runs, "run")}";
        return new SolveFacts(title, facts);
    }

    public static SolveFacts.Fact? Comparison(double seconds, List<PastSolve> past, string first)
    {
        if (past.Count == 0) return new(SolveFacts.Mark.First, first);
        var last = past.MaxBy(p => p.Date)!;
        if (last.Seconds is not { } before || seconds >= before) return null;
        string then = Format.Duration(before), now = Format.Duration(seconds);
        if (then == now) return null;
        return new(SolveFacts.Mark.Faster, $"Faster than your last solve ({then} → {now})");
    }

    public static double? Delta(double seconds, List<PastSolve> past)
    {
        if (past.Count == 0 || past.MaxBy(p => p.Date)!.Seconds is not { } before) return null;
        return seconds - before;
    }

    public static List<PastSolve> PastSolves(List<SessionHistoryEntry> history, string id, string? excluding, LocalProgress.Mark? mark)
    {
        var solves = history
            .Where(e => e.Problem.Id == id && e.Id != excluding && e.IsComplete && !e.IsHelp && QuestionStatus.Of(e).IsSolved)
            .Select(e => new PastSolve(e.Practice?.EndedAt ?? e.Outcome?.EndedAt ?? e.Date, e.Practice is { } p ? SolveSeconds(p) : null))
            .ToList();
        if (mark is not null && mark.Status.IsSolved) solves.Add(new PastSolve(mark.At, null));
        return solves;
    }

    public static double? SolveSeconds(PracticeOutcome practice)
    {
        if (practice.BuildFormat is not null) return null;
        if (practice.RunLog?.FirstOrDefault(r => r.PassedEveryTest) is { } first) return first.At;
        return practice.TimeTaken > 0 ? practice.TimeTaken : null;
    }

    public static bool HelpedBefore(double solveAt, double? firstHelpAt) => firstHelpAt is { } at && at <= solveAt;

    public static bool Animates(bool card, bool solveCelebrated, int celebratedRun, int runs) => card ? !solveCelebrated : celebratedRun < runs;

    public static SolveListProgress? ListProgress(string name, WorkTally tally)
    {
        if (tally.Total <= 0) return null;
        var solvable = tally.Kinds.All(k => k.Kind is not WorkKind.Behavioural and not WorkKind.Fundamentals);
        return new SolveListProgress(name, tally.Done, tally.Total, solvable ? "solved" : "done");
    }

    public static string? TopicLine(IEnumerable<string> names)
    {
        var shown = names.Where(n => n.Length > 0).Take(2).ToList();
        return shown.Count == 0 ? null : string.Join(" · ", shown);
    }

    public static CardSetEnd CardSetEndOf(IReadOnlyList<string> ids, IReadOnlyDictionary<string, CardMark> marks, CardPass pass, string? name, string? next)
    {
        var count = CardSetCount.Of(ids, marks);
        if (!count.IsComplete) return new CardSetEnd.Partly(count);
        return new CardSetEnd.Done(new SetDone(name, count, pass.SecondLooks(ids, marks), pass.FirstTime(ids), next));
    }

    public static int Words(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    public static StoryWritten StoryWrittenOf(string question, string title, string situation, string action, string result, int stories, int uses)
    {
        (string Name, string Text)[] named = [(StoryPartWords.Situation.Label, situation), (StoryPartWords.Action.Label, action), (StoryPartWords.Result.Label, result)];
        var parts = named.Where(p => Words(p.Text) > 0).Select(p => new StoryWritten.Part(p.Name, Words(p.Text))).ToList();
        return new StoryWritten(question, title, parts, stories, uses);
    }

    public static StoryPlace? StoryPlaceOf(QuestionDeck deck, string id)
    {
        if (deck.Ids.Count <= 1 || deck.Title is not { } list || deck.Counter(id) is not { } counter) return null;
        return new StoryPlace(counter.Place, counter.Count, list, deck.After(id));
    }

    public static SolveFacts DesignFacts(DesignFinish finish) => new(
        $"{Format.Duration(finish.Seconds)} on the board",
        [finish.SolutionOpened ? new(SolveFacts.Mark.Helped, "Solution opened") : new(SolveFacts.Mark.Clean, "Without the solution")]);
}

public sealed record StageDone(int Passed, int Total, string Next, int NextNumber)
{
    public string Headline => $"Stage {Passed} of {Total} done";
}

public sealed record CardSetCount(int Known, int Total)
{
    public static CardSetCount Of(IEnumerable<string> ids, IReadOnlyDictionary<string, CardMark> marks)
    {
        var cards = ids.ToHashSet();
        return new CardSetCount(cards.Count(id => marks.TryGetValue(id, out var mark) && mark == CardMark.Knew), cards.Count);
    }

    public string Line => $"{Known} of {Total} known in this set";
    public double Fraction => Total == 0 ? 0 : Math.Min(1, (double)Known / Total);
    public bool IsComplete => Total > 0 && Known == Total;
}

public sealed class CardPass
{
    private readonly Dictionary<string, CardMark> firstMarks = [];
    public IReadOnlyDictionary<string, CardMark> FirstMarks => firstMarks;

    public void Note(CardMark mark, string id) => firstMarks.TryAdd(id, mark);

    public int SecondLooks(IEnumerable<string> ids, IReadOnlyDictionary<string, CardMark> marks) =>
        ids.ToHashSet().Count(id => marks.TryGetValue(id, out var now) && now == CardMark.Knew && firstMarks.TryGetValue(id, out var first) && first != CardMark.Knew);

    public int FirstTime(IEnumerable<string> ids) => ids.ToHashSet().Count(id => firstMarks.TryGetValue(id, out var first) && first == CardMark.Knew);
}

public sealed record SetDone(string? Name, CardSetCount Count, int SecondLooks, int FirstTime, string? Next)
{
    public string Headline => "Set done";
    public string Known => $"{Count.Known} of {Count.Total} known";

    public List<string> Facts
    {
        get
        {
            var lines = new List<string>();
            if (SecondLooks > 0) lines.Add($"{SecondLooks} needed a second look");
            if (FirstTime > 0) lines.Add($"{FirstTime} knew it first time");
            return lines;
        }
    }
}

public abstract record CardSetEnd
{
    public sealed record Done(SetDone Card) : CardSetEnd;
    public sealed record Partly(CardSetCount Count) : CardSetEnd;
}

public sealed record StoryWritten(string QuestionID, string Title, List<StoryWritten.Part> Parts, int Stories, int Uses)
{
    public sealed record Part(string Name, int Words);

    public string Headline => "Story written";
    public string Saved => Title.Length == 0 ? "Your story is saved for this question." : $"\u201C{Title}\u201D is saved for this question.";
    public string StoriesLine => Format.Count(Stories, "story written", "stories written");
    public string UsesLine => $"Used on {Format.Count(Uses, "question")}";
}

public sealed record StoryPlace(int Place, int Count, string List, string? Next)
{
    public string Line => $"Question {Place} of {Count} in {List}";
}

public sealed record DesignFinish(double Seconds, bool SolutionOpened);

public sealed record SolveSlot(
    SolveCard? Card, StageDone? Stage, bool Animates, bool IsOpening, Action Drawn, Action GoNext, Action Compare, Action Quiet, Action Read);

/// The tick in a circle that draws itself once: the ring fills, then the tick.
public sealed class DrawnCheck : UserControl
{
    public DrawnCheck(bool animates, double size = 22)
    {
        var ring = new Ellipse { Width = size, Height = size, Stroke = Palette.Positive, StrokeThickness = 1.8 };
        var inset = size * 0.28;
        var tick = new Polyline
        {
            Stroke = Palette.Positive,
            StrokeThickness = 1.8,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            Points =
            [
                new Point(inset, size / 2 + size * 0.02),
                new Point(inset + (size - 2 * inset) * 0.38, size - inset - size * 0.04),
                new Point(size - inset, inset + size * 0.04),
            ],
        };
        var face = new Grid { Width = size, Height = size };
        face.Children.Add(ring);
        face.Children.Add(tick);
        Content = face;
        Focusable = false;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
        if (animates)
        {
            Motion.AppearOnce(ring, TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(500), rise: 0, fromScale: 0.6f);
            Motion.AppearOnce(tick, TimeSpan.FromMilliseconds(500), TimeSpan.FromMilliseconds(350), rise: 0, fromScale: 0.4f);
        }
    }
}

/// "Accepted" in green beside the drawn check, then "19 of 19 tests · 58 ms".
public sealed class SolveHeadline : UserControl
{
    public SolveHeadline(string word, string? quiet, bool animates)
    {
        var check = new DrawnCheck(animates) { VerticalAlignment = VerticalAlignment.Center };
        var big = Ui.Text(word, 19, Palette.Positive, FontWeight.SemiBold);
        big.LetterSpacing = -0.3;
        big.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(10, check, big);
        if (quiet is not null)
        {
            var counts = Ui.Text(quiet, 12.5, Palette.Label3);
            counts.MaxLines = 1;
            counts.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(counts);
        }
        Content = row;
        Focusable = false;
        AutomationProperties.SetName(this, quiet is null ? word : $"{word}, {quiet}");
    }
}

/// The card under the headline: facts on the left, next steps on the right.
public sealed class SolveCardView : UserControl
{
    private readonly SolveCard card;
    private readonly bool isOpening;
    private readonly Action goNext, compare, quiet;
    private readonly Grid body = new();
    private bool? wide;

    public SolveCardView(SolveCard card, bool animates, bool isOpening, Action goNext, Action compare, Action quiet)
    {
        this.card = card;
        this.isOpening = isOpening;
        this.goNext = goNext;
        this.compare = compare;
        this.quiet = quiet;
        Content = MomentCard.Wrap(body, new Thickness(18, 14, 16, 14));
        SizeChanged += (_, e) => Lay(e.NewSize.Width >= 640);
        Lay(true);
        Focusable = false;
        if (animates) MomentCard.Rise(this);
    }

    private void Lay(bool isWide)
    {
        if (wide == isWide) return;
        wide = isWide;
        body.Children.Clear();
        body.ColumnDefinitions.Clear();
        body.RowDefinitions.Clear();
        if (isWide)
        {
            body.ColumnSpacing = 20;
            body.RowSpacing = 0;
            body.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            body.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1)));
            body.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(330)));
            var facts = Facts();
            facts.VerticalAlignment = VerticalAlignment.Center;
            body.Children.Add(facts);
            var line = new Border { Background = Palette.Line, Margin = new Thickness(0, -2, 0, -2) };
            Grid.SetColumn(line, 1);
            body.Children.Add(line);
            var actions = Actions();
            actions.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(actions, 2);
            body.Children.Add(actions);
        }
        else
        {
            body.ColumnSpacing = 0;
            body.RowSpacing = 14;
            body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            body.Children.Add(Facts());
            var actions = Actions();
            Grid.SetRow(actions, 1);
            body.Children.Add(actions);
        }
    }

    private Control Facts()
    {
        var title = Ui.Text(card.Facts.Title, 14, Palette.Label, FontWeight.SemiBold);
        title.MaxLines = 2;
        title.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(9, title);
        var flow = new ChipFlow(10);
        foreach (var fact in card.Facts.Facts)
        {
            var icon = Ui.Image(Symbol(fact.Mark), 10.5, fact.Mark == SolveFacts.Mark.Helped ? Palette.Label3 : Palette.Positive);
            icon.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text(fact.Text, 12.5, fact.Stands ? Palette.Positive : Palette.Label2, fact.Stands ? FontWeight.SemiBold : FontWeight.Normal);
            words.VerticalAlignment = VerticalAlignment.Center;
            var item = Ui.Row(6, icon, words);
            item.Margin = new Thickness(0, 0, 6, 0);
            flow.Children.Add(item);
        }
        column.Children.Add(flow);
        if (card.Progress is not null || card.Topic is not null)
        {
            var row = new ChipFlow(10) { Margin = new Thickness(0, 3, 0, 0) };
            if (card.Progress is { } progress) row.Children.Add(Progress(progress));
            if (card.Topic is { } topic) row.Children.Add(Topic(topic));
            column.Children.Add(row);
        }
        return column;
    }

    private static Control Progress(SolveListProgress progress)
    {
        var name = Ui.Text(progress.Name, 12.5, Palette.Label, FontWeight.SemiBold);
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        var track = new Grid { Width = 120, Height = 4, VerticalAlignment = VerticalAlignment.Center };
        track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.FillStrong });
        track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.Positive, HorizontalAlignment = HorizontalAlignment.Left, Width = Math.Max(3, 120 * progress.Fraction) });
        var line = Ui.Text(progress.Line, 12.5, Palette.Label2);
        line.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(10, name, track, line);
        row.Margin = new Thickness(0, 0, 10, 0);
        AutomationProperties.SetName(row, $"{progress.Name}: {progress.Line}");
        return row;
    }

    private static Control Topic(string topic)
    {
        var label = Ui.Text("Topic", 12, Palette.Label3, FontWeight.Medium);
        var words = Ui.Text(topic, 12, Palette.Label, FontWeight.Medium);
        words.MaxLines = 1;
        var row = Ui.Row(6, label, words);
        row.VerticalAlignment = VerticalAlignment.Center;
        return new Border
        {
            Height = 22,
            Padding = new Thickness(9, 0, 9, 0),
            CornerRadius = new CornerRadius(11),
            Background = Palette.Raised2,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = row,
            VerticalAlignment = VerticalAlignment.Center,
        };
    }

    private Control Actions()
    {
        var column = Ui.Column(8);
        if (card.Next is { } next)
        {
            var words = OpenGrindButton.Words(next, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium);
            Control accessory = isOpening
                ? Ui.Spinner(12)
                : new KeyHint(KeyHint.Windows("⌘→"), KeyHint.StyleKind.OnAccent);
            var face = new Grid { ColumnSpacing = 10, HorizontalAlignment = HorizontalAlignment.Stretch };
            face.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            face.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            face.Children.Add(words);
            Grid.SetColumn(accessory, 1);
            face.Children.Add(accessory);
            var go = new OpenGrindButton(face, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
            {
                IsEnabled = !isOpening,
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            go.Click += (_, _) => goNext();
            go.Help($"{next} (Ctrl+→)");
            column.Children.Add(go);
            var two = new Grid { ColumnSpacing = 8 };
            var buttons = new List<Control>();
            if (card.Compares) buttons.Add(CompareButton(primary: false));
            buttons.Add(QuietButton(primary: false));
            foreach (var (button, index) in buttons.Select((b, i) => (b, i)))
            {
                var last = index == buttons.Count - 1;
                two.ColumnDefinitions.Add(new ColumnDefinition(last ? new GridLength(1, GridUnitType.Star) : GridLength.Auto));
                Grid.SetColumn(button, index);
                two.Children.Add(button);
            }
            column.Children.Add(two);
        }
        else if (card.Compares)
        {
            column.Children.Add(CompareButton(primary: true));
            column.Children.Add(QuietButton(primary: false));
        }
        else
        {
            column.Children.Add(QuietButton(primary: true));
        }
        return column;
    }

    private Control CompareButton(bool primary)
    {
        var kind = primary ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var size = primary ? OpenGrindButton.Size.Medium : OpenGrindButton.Size.Regular;
        var button = new OpenGrindButton(OpenGrindButton.Words("Compare with the solution", kind, size), kind, size) { HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => compare();
        button.Help(card.CompareHelp);
        return button;
    }

    private Control QuietButton(bool primary)
    {
        var kind = primary ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var size = primary ? OpenGrindButton.Size.Medium : OpenGrindButton.Size.Regular;
        Control label = card.QuietGoesBack ? OpenGrindButton.Words(card.Quiet, kind, size) : OpenGrindButton.Label("flag.checkered", card.Quiet, kind, size);
        var button = new OpenGrindButton(label, kind, size) { HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => quiet();
        button.Help(card.QuietHelp ?? (card.QuietGoesBack ? "This attempt is saved to History" : "Finish and save this attempt to History"));
        return button;
    }

    public static string Symbol(SolveFacts.Mark mark) => mark switch
    {
        SolveFacts.Mark.Clean => "checkmark",
        SolveFacts.Mark.Helped => "lightbulb",
        SolveFacts.Mark.First => "star.fill",
        _ => "bolt",
    };
}

/// A Build stage passed with more to come: the headline, stage track, next stage, and Read button.
public sealed class StageDoneView : UserControl
{
    public StageDoneView(StageDone stage, string? quiet, bool animates, Action read)
    {
        var track = Ui.Row(4);
        for (var number = 1; number <= Math.Max(1, stage.Total); number++)
        {
            var fill = number <= stage.Passed ? Palette.Positive : number == stage.NextNumber ? Palette.AccentColor : Palette.FillStrong;
            track.Children.Add(new Rectangle { Width = 34, Height = 4, RadiusX = 2, RadiusY = 2, Fill = fill });
        }
        track.VerticalAlignment = VerticalAlignment.Center;
        var words = new TextBlock { TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, FontSize = 12.5, FontFamily = Typefaces.Ui(12.5) };
        words.Inlines ??= new InlineCollection();
        words.Inlines.Add(new Run { Text = stage.Next, FontWeight = FontWeight.SemiBold, Foreground = Palette.Label });
        words.Inlines.Add(new Run
        {
            Text = $" is open. Its brief is in the left column, and Run now checks stages 1 {(stage.NextNumber == 2 ? "and" : "to")} {stage.NextNumber}.",
            Foreground = Palette.Label2,
        });
        var button = new OpenGrindButton(OpenGrindButton.Words($"Read stage {stage.NextNumber}")) { VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => read();
        var line = new Grid { ColumnSpacing = 16 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.Children.Add(track);
        Grid.SetColumn(words, 1);
        line.Children.Add(words);
        Grid.SetColumn(button, 2);
        line.Children.Add(button);
        var box = new Border
        {
            Padding = new Thickness(16, 12, 14, 12),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Panel,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = line,
        };
        Content = Ui.Column(14, new SolveHeadline(stage.Headline, quiet, animates), box);
        Focusable = false;
    }
}

/// "Solved ✓" beside the difficulty on the statement, once this attempt has solved the question.
public sealed class SolvedPill : UserControl
{
    public SolvedPill()
    {
        var words = Ui.Text("Solved", 11, Palette.Positive, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var tick = Ui.Image("checkmark", 9, Palette.Positive);
        tick.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 19,
            Padding = new Thickness(7, 0, 8, 0),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Panel,
            BorderBrush = Palette.Faded(Palette.Positive, 0.3),
            BorderThickness = new Thickness(1),
            Child = Ui.Row(4, words, tick),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Left;
        AutomationProperties.SetName(this, "Solved in this attempt");
    }
}

/// Thin green progress bar that takes the width it is given.
public sealed class MomentBar : UserControl
{
    private readonly Rectangle fill;
    private readonly double fraction;

    public MomentBar(double fraction, double height = 4)
    {
        this.fraction = Math.Clamp(fraction, 0, 1);
        var track = new Grid { Height = height };
        track.Children.Add(new Rectangle { RadiusX = height / 2, RadiusY = height / 2, Fill = Palette.FillStrong });
        fill = new Rectangle { RadiusX = height / 2, RadiusY = height / 2, Fill = Palette.Positive, HorizontalAlignment = HorizontalAlignment.Left, Width = height };
        track.Children.Add(fill);
        Content = track;
        Focusable = false;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
        SizeChanged += (_, e) => fill.Width = Math.Max(height, e.NewSize.Width * this.fraction);
    }
}

public static class MomentCard
{
    public static Border Wrap(Control child, Thickness padding)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.46, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Palette.WithAlpha(Palette.PositiveFill.Color, 0.6), 0),
                new GradientStop(Palette.Panel.Color, 1),
            },
        };
        return new Border
        {
            CornerRadius = new CornerRadius(10),
            Padding = padding,
            Background = gradient,
            BorderBrush = Palette.Faded(Palette.Positive, 0.2),
            BorderThickness = new Thickness(1),
            Child = child,
        };
    }

    public static void Rise(Control element) => Motion.AppearOnce(element, TimeSpan.FromMilliseconds(550), TimeSpan.FromMilliseconds(450), rise: 4);
}

/// The results header's soft green wash while the card shows, with one brighter glow when it first appears.
public sealed class SolveGlow : UserControl
{
    public SolveGlow(bool animates)
    {
        IsHitTestVisible = false;
        Focusable = false;
        var soft = Layer(0.8);
        if (!animates)
        {
            Content = soft;
            return;
        }
        var flash = Layer(1.6);
        var stack = new Grid();
        stack.Children.Add(soft);
        stack.Children.Add(flash);
        Content = stack;
        Motion.GlowOnce(flash, TimeSpan.FromMilliseconds(400), TimeSpan.FromMilliseconds(2000));
    }

    private static Border Layer(double strength)
    {
        var color = Palette.PositiveFill.Color;
        var gradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.55, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb((byte)Math.Min(255, Math.Round(color.A * strength)), color.R, color.G, color.B), 0),
                new GradientStop(Palette.WithAlpha(color, 0), 1),
            },
        };
        return new Border { Background = gradient };
    }
}
