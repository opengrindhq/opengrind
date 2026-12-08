using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One of a practice attempt's four figures: what it counts, the number or word, and a short line under it.
public sealed record PracticeTile(string Label, string Value, string Detail, PracticeTile.ToneType Tone = PracticeTile.ToneType.Plain, bool IsWords = false)
{
    /// The detail's colour: good for quicker than last time, bad for slower. (Swift's `Tone`.)
    public enum ToneType { Plain, Good, Bad }
}

/// What a practice attempt's page says at the top: Solved or Not solved with its tests, then four figures (the time, the runs to green, the
/// hints, the solution). Only facts the attempt kept.
public static class PracticeTiles
{
    /// The attempt passed every test, hidden ones included: the rule a question's status uses (`QuestionStatus.Of`).
    public static bool Solved(PracticeOutcome practice) => practice.FinalTally?.PassedEveryTest == true;

    /// "Solved" or "Not solved".
    public static string Headline(PracticeOutcome practice) => Solved(practice) ? "Solved" : "Not solved";

    /// The tests under the headline: "22 of 22 tests · examples 3/3 · hidden 19/19"; an attempt whose hidden tests never ran says so.
    /// A Codebase project, whose phases are judged, gives its number of `tasks`: "2 of 3 tasks passed".
    public static string TestsLine(PracticeOutcome practice, int? tasks = null)
    {
        if (tasks is > 0) return $"{practice.PhasesPassed?.Count ?? 0} of {tasks} tasks passed";
        if (practice.FinalTally is { } final) return $"{final.Passed} of {final.Total} tests · " + PracticeFacts.TestsDetail(practice);
        if (practice.ExamplesOnlyTally is { } run) return $"Examples {run.ExamplesPassed} of {run.ExamplesTotal} · hidden tests never ran";
        return "The tests never ran";
    }

    /// "at 6 min", "at 40 s": a moment of the attempt, said as time since its start.
    public static string At(double seconds) => $"at {Format.Duration(seconds)}";

    /// The four figures. `past` is the question's solves before this attempt (`PastSolves`); `hintsTotal` is how many hints the question has,
    /// when its dossier was read.
    public static List<PracticeTile> Tiles(PracticeOutcome practice, List<PastSolve> past, int? hintsTotal) =>
        [Time(practice, past), Runs(practice), Hints(practice, hintsTotal), Solution(practice)];

    /// Time to solve, against the last solve: "▼ 7 min vs last time". A Build attempt, and one not solved, has its time taken: a Build log's
    /// runs can't tell the stage that solved it (`SolveMoment.SolveSeconds`).
    public static PracticeTile Time(PracticeOutcome practice, List<PastSolve> past)
    {
        var planned = $"of {(int)practice.TargetMinutes} min";
        if (practice.BuildFormat is not null || !Solved(practice) || SolveMoment.SolveSeconds(practice) is not { } seconds)
            return new PracticeTile("Time taken", Format.Duration(practice.TimeTaken), planned);
        if (SolveMoment.Delta(seconds, past) is not { } delta)
            return new PracticeTile("Time to solve", Format.Duration(seconds), past.Count == 0 ? "first solve" : planned);
        if (Math.Abs(delta) < 30) return new PracticeTile("Time to solve", Format.Duration(seconds), "same as last time");
        var words = Format.Duration(Math.Abs(delta));
        return delta < 0
            ? new PracticeTile("Time to solve", Format.Duration(seconds), $"▼ {words} vs last time", PracticeTile.ToneType.Good)
            : new PracticeTile("Time to solve", Format.Duration(seconds), $"▲ {words} vs last time", PracticeTile.ToneType.Bad);
    }

    /// The runs until every test passed, and how the first one went: "4", "first 1/3 at 6 min".
    public static PracticeTile Runs(PracticeOutcome practice)
    {
        var log = practice.RunLog ?? [];
        var index = log.FindIndex(r => r.PassedEveryTest);
        // Runs to green only for a solved attempt: one that went green and then broke is Not solved.
        if (practice.BuildFormat is null && Solved(practice) && index >= 0)
        {
            var first = log[0];
            var detail = index == 0 ? "green on the first run"
                : first.Total == 0 ? "first run didn't compile" : $"first {first.Passed}/{first.Total} {At(first.At)}";
            return new PracticeTile("Runs to green", $"{index + 1}", detail);
        }
        if (log.Count > 0)
        {
            var best = log.MaxBy(r => r.Passed)!;
            // A Build attempt says its stages passed, when it kept them.
            var detail = practice.BuildFormat is not null && practice.StagesPassed is { Count: > 0 } stages ? Format.Count(stages.Count, "stage") + " passed" : best.Total == 0 ? "never compiled" : $"best {best.Passed}/{best.Total}";
            return new PracticeTile("Runs", $"{log.Count}", detail);
        }
        var count = practice.Runs + practice.Submits;
        return new PracticeTile("Runs", $"{count}", count == 0 ? "never run" : "their times weren't kept");
    }

    /// The hints asked for, of how many the question has, and when: "1", "of 3 · at 14 min".
    public static PracticeTile Hints(PracticeOutcome practice, int? total)
    {
        var shown = practice.HintsRevealed;
        var parts = total is { } t ? new List<string> { $"of {t}" } : [];
        if (shown.Count > 0) parts.Add("at " + string.Join(", ", shown.Take(3).Select(h => Format.Duration(h.At))) + (shown.Count > 3 ? "…" : ""));
        else if (total is null) parts.Add("none asked");
        return new PracticeTile("Hints", $"{shown.Count}", string.Join(" · ", parts));
    }

    /// Whether the solution was opened, and when.
    public static PracticeTile Solution(PracticeOutcome practice)
    {
        if (practice.SolutionShown)
            return new PracticeTile("Solution", "Opened", practice.SolutionShownAt is { } at ? At(at) : "", IsWords: true);
        var own = Solved(practice) && practice.HintsRevealed.Count == 0 && !practice.HadHelp;
        return new PracticeTile("Solution", "Not opened", own ? "solved on your own" : "", IsWords: true);
    }

    /// The question's solves before this attempt ended: what "vs last time" compares with. A later solve isn't "last time" for an old attempt.
    public static List<PastSolve> PastSolves(List<SessionHistoryEntry> history, string id, string attempt, DateTimeOffset endedAt, LocalProgress.Mark? mark) =>
        SolveMoment.PastSolves(history, id, attempt, mark).Where(p => p.Date < endedAt).ToList();
}
