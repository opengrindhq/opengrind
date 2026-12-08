// Ported in full.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An online assessment's page as figures: each part's tests at Submit, the time it used of its minutes, what it ran in and what didn't pass,
/// and the run's tests across both parts as a count. No score of the run: nothing real to base one on.
///
///     var data = AssessmentRunData.Make(entry1, entry2, directory2.ReadCodebase(), reviewed: report is not null);
public sealed record AssessmentRunData
{
    /// Tests passed of tests run.
    public sealed record Count(int Passed, int Total);

    /// A run of the part, minutes into it: its tests passed of those it ran, and whether it is the one judged (Submit).
    public sealed record Mark(double Minute, int Passed, int Total, bool Submit = false);

    public sealed record Part
    {
        /// 1 (the coding question) or 2 (the app task).
        public int Number { get; set; }
        /// The part's session id; null for a part never started.
        public string? Id { get; set; }
        public string Title { get; set; } = "";
        /// The tests at Submit; null when nothing judged them.
        public Count? Tests { get; set; }
        public Count? Examples { get; set; }
        public Count? Hidden { get; set; }
        /// Whole minutes used, at least 1; null for a part never started.
        public int? MinutesUsed { get; set; }
        public int MinutesAllowed { get; set; }
        public string? Language { get; set; }
        /// Part 2's phases opened; null for part 1.
        public int? PhasesOpened { get; set; }
        /// Part 2's review of how the assistant was used is written; null for part 1.
        public bool? Reviewed { get; set; }
        /// Every run of the part, the judged one marked.
        public List<Mark> Marks { get; set; } = [];
        /// What didn't pass, a line each; empty when every test passed.
        public List<string> Missed { get; set; } = [];

        /// "Coding" or "App task".
        public string Kind => Number == 1 ? "Coding" : "App task";
        public bool Started => Id is not null;

        /// The line under the figures: the language, examples and hidden tests apart, and part 2's phases and review.
        public string Detail
        {
            get
            {
                var parts = new List<string>();
                if (Language is { } language) parts.Add(language);
                if (Examples is { Total: > 0 } examples) parts.Add($"examples {examples.Passed}/{examples.Total}");
                if (Hidden is { Total: > 0 } hidden) parts.Add($"hidden {hidden.Passed}/{hidden.Total}");
                if (PhasesOpened is { } opened) parts.Add($"{opened} phase{(opened == 1 ? "" : "s")} opened");
                if (Reviewed is { } reviewed) parts.Add(reviewed ? "reviewed" : "not reviewed yet");
                return parts.Count == 0 ? "Not started" : string.Join(" · ", parts);
            }
        }
    }

    public List<Part> Parts { get; set; } = [];
    public DateTimeOffset? Date { get; set; }
    public Difficulty? Difficulty { get; set; }

    /// The run's own title, as History's row names it.
    public const string Title = "Coding, then App task";

    /// Both parts' minutes.
    public int AllowedMinutes => Parts.Sum(p => p.MinutesAllowed);

    /// The tests of the judged parts, added up.
    public Count? Tests
    {
        get
        {
            var judged = Parts.Where(p => p.Tests is not null).Select(p => p.Tests!).ToList();
            return judged.Count == 0 ? null : new Count(judged.Sum(t => t.Passed), judged.Sum(t => t.Total));
        }
    }

    /// The big figure: "22 of 30", or "No tests judged".
    public string Headline => Tests is { } tests ? $"{tests.Passed} of {tests.Total}" : "No tests judged";

    /// What the figure counts, and what a part without one lacked.
    public string Line
    {
        get
        {
            var judged = Parts.Where(p => p.Tests is not null).ToList();
            if (judged.Count >= Parts.Count) return "tests passed across both parts.";
            var unjudged = Parts.Where(p => p.Tests is null).Select(p =>
                p.Started ? $"Part {p.Number} wasn't submitted, so nothing in it was judged." : $"Part {p.Number} was never started.").ToList();
            if (judged.FirstOrDefault() is not { } only) return string.Join(" ", unjudged);
            return string.Join(" ", new[] { $"tests passed in part {only.Number}." }.Concat(unjudged));
        }
    }

    /// The header's facts: "2 parts", the minutes allowed, and the assistant in part 2.
    public List<string> Facts => ["2 parts", $"{AllowedMinutes} min allowed", "With AI on part 2"];

    /// Where each part starts on the run's timeline, in minutes: part 1 at 0, part 2 where part 1's minutes end.
    public List<double> Offsets
    {
        get
        {
            var at = 0.0;
            var offsets = new List<double>();
            foreach (var part in Parts)
            {
                offsets.Add(at);
                at += part.MinutesAllowed;
            }
            return offsets;
        }
    }

    /// The page's figures from the run's two parts (either null when never reached), part 2's `codebase.json` and whether its review
    /// (`codebase-report.json`) is written.
    public static AssessmentRunData Make(SessionHistoryEntry? part1, SessionHistoryEntry? part2, CodebaseAttempt? attempt, bool reviewed) => new()
    {
        Parts = [Coding(part1), App(part2, attempt, reviewed)],
        Date = (part1 ?? part2)?.Date,
        Difficulty = (part1 ?? part2)?.Problem.Difficulty,
    };

    private static int Minutes(SessionHistoryEntry? entry, double fallback) => (int)Math.Round(entry?.Record.Run?.Minutes ?? fallback, MidpointRounding.AwayFromZero);

    private static int? Used(PracticeOutcome? practice) =>
        practice is null ? null : Math.Max(1, (int)Math.Round(practice.TimeTaken / 60, MidpointRounding.AwayFromZero));

    private static Part Coding(SessionHistoryEntry? entry)
    {
        var part = new Part
        {
            Number = 1, Id = entry?.Id, Title = entry?.Problem.Title ?? "Not started", MinutesAllowed = Minutes(entry, AssessmentRunPick.CodingMinutes),
        };
        if (entry is null)
        {
            part.Missed = ["Not started."];
            return part;
        }
        var practice = entry.Practice;
        part.MinutesUsed = Used(practice);
        part.Language = entry.Language.DisplayName;
        var tally = practice?.FinalTally;
        part.Marks = (practice?.RunLog ?? []).Select(r => new Mark(r.At / 60, r.Passed, r.Total, Same(r, tally))).ToList();
        if (tally is not null && !part.Marks.Any(m => m.Submit)) part.Marks.Add(new Mark(tally.At / 60, tally.Passed, tally.Total, true));
        if (tally is null)
        {
            part.Missed = ["The tests never ran on it, so nothing was judged."];
            return part;
        }
        part.Tests = new Count(tally.Passed, tally.Total);
        part.Examples = new Count(tally.ExamplesPassed, tally.ExamplesTotal);
        part.Hidden = new Count(tally.HiddenPassed, tally.HiddenTotal);
        part.Missed = MissedLine(part.Examples, part.Hidden) is { } line ? [line] : [];
        return part;
    }

    /// Swift compares the tallies as values; a record compares them field by field too.
    private static bool Same(PracticeRunTally run, PracticeRunTally? tally) =>
        tally is not null && run.Status == tally.Status && run.At == tally.At && run.ExamplesPassed == tally.ExamplesPassed
        && run.ExamplesTotal == tally.ExamplesTotal && run.HiddenPassed == tally.HiddenPassed && run.HiddenTotal == tally.HiddenTotal;

    private static Part App(SessionHistoryEntry? entry, CodebaseAttempt? attempt, bool reviewed)
    {
        var part = new Part
        {
            Number = 2, Id = entry?.Id, Title = entry?.Problem.Title ?? "Not started", MinutesAllowed = Minutes(entry, AssessmentRunPick.AppMinutes),
        };
        if (entry is null)
        {
            part.Missed = ["Not started."];
            return part;
        }
        var practice = entry.Practice;
        part.MinutesUsed = Used(practice);
        part.Language = (attempt?.Language ?? entry.Language).DisplayName;
        part.PhasesOpened = attempt?.PhasesOpened.Count;
        part.Reviewed = reviewed;
        part.Marks = [];
        foreach (var line in attempt?.Log ?? [])
        {
            if (line.Action is CodebaseAction.Run run) part.Marks.Add(new Mark(line.At / 60_000.0, run.Passed, run.Of));
        }
        var tally = practice?.FinalTally;
        if (tally is not null) part.Marks.Add(new Mark((attempt?.Submission?.At ?? tally.At) / 60, tally.Passed, tally.Total, true));
        if (tally is null)
        {
            part.Missed = ["Not submitted, so nothing was judged."];
            return part;
        }
        part.Tests = new Count(tally.Passed, tally.Total);
        part.Examples = new Count(tally.ExamplesPassed, tally.ExamplesTotal);
        part.Hidden = new Count(tally.HiddenPassed, tally.HiddenTotal);
        if (attempt?.Submission is { } judged && !judged.Status.RanTests)
        {
            part.Missed = ["The project didn't run, so every test counts as failed."];
        }
        else if (attempt?.Submission?.Outcomes is { Count: > 0 } outcomes)
        {
            // Per phase, as counts: a hidden test's id names the edge it checks, so none is named.
            part.Missed = outcomes.Where(o => !o.Passed).Select(o =>
            {
                var total = o.Examples.Total + o.Hidden.Total + o.Large.Total;
                var passed = o.Examples.Passed + o.Hidden.Passed + o.Large.Passed;
                var why = o.Failed is { IsEmpty: false } failed ? $" ({failed.Text})" : "";
                return $"{o.Title}: {total - passed} of {total} tests didn't pass{why}.";
            }).ToList();
        }
        else
        {
            part.Missed = MissedLine(part.Examples, part.Hidden) is { } line ? [line] : [];
        }
        return part;
    }

    /// "Didn't pass: 1 of 3 examples, 4 of 13 hidden tests."; null when every test passed.
    public static string? MissedLine(Count? examples, Count? hidden)
    {
        var parts = new List<string>();
        if (examples is { } e && e.Passed < e.Total) parts.Add($"{e.Total - e.Passed} of {e.Total} example{(e.Total == 1 ? "" : "s")}");
        if (hidden is { } h && h.Passed < h.Total) parts.Add($"{h.Total - h.Passed} of {h.Total} hidden test{(h.Total == 1 ? "" : "s")}");
        return parts.Count == 0 ? null : "Didn't pass: " + string.Join(", ", parts) + ".";
    }
}
