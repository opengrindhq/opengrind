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
