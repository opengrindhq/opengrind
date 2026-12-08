using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An interview's phases against its plan: the overruns, the time to spare and the summary line the session's timeline shows
/// (`SessionTimeline.Interview`). Pure layout, so the rules are unit-tested.
public sealed record PhaseTimelineLayout
{
    public sealed record Segment
    {
        public enum KindType { Planned, Actual, Overrun, Spare }

        public Phase? Phase { get; set; }
        public KindType Kind { get; set; }
        public double Minutes { get; set; }
        /// Text in the bar: "Coding 15" (planned), "12", "+2", "7 min to spare".
        public string Label { get; set; }
        public string Help { get; set; }
        /// A planned phase's name cut short, for a pill too narrow for the whole of it: "Wrap".
        public string Short { get; set; } = "";
        public string Id => $"{Kind.ToString().ToLowerInvariant()}-{(Phase is { } p ? RawEnum.Of(p) : "spare")}";

        public Segment(Phase? phase, KindType kind, double minutes, string label, string help, string @short = "")
        {
            Phase = phase; Kind = kind; Minutes = minutes; Label = label; Help = help; Short = @short;
        }
    }

    /// Minutes the bars span: the booked length, or longer if the interview ran over.
    public double ScaleMinutes { get; set; }
    public List<Segment> Planned { get; set; }
    public List<Segment> Actual { get; set; }
    /// "38 of 45 min used · Clarify and Approach ran 3 min over between them".
    public string Summary { get; set; }
    public SessionFormat Format { get; set; }
    public DesignRound Round { get; set; }

    /// Below this a difference isn't drawn: half a minute rounds to nothing on a 45-minute bar.
    public const double Threshold = 0.5;

    public PhaseTimelineLayout(
        List<PhaseTiming> timings, double durationMinutes, double? elapsed, SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld)
    {
        Format = format;
        Round = round;
        var used = elapsed ?? timings.Where(t => t.Actual is not null).Sum(t => t.Actual!.Value);
        ScaleMinutes = Math.Max(durationMinutes, used / 60);
        Planned = timings.Where(t => t.Planned > 0).Select(row =>
        {
            var minutes = row.Planned / 60;
            return new Segment(row.Phase, Segment.KindType.Planned, minutes,
                label: $"{Name(row.Phase, format, round)} {Whole(minutes)}",
                help: $"{Name(row.Phase, format, round)}: {Whole(minutes)} min planned",
                @short: Abbreviation(Name(row.Phase, format, round)));
        }).ToList();
        var actual = new List<Segment>();
        var overruns = new List<(Phase Phase, double Over)>();
        foreach (var row in timings)
        {
            if (row.Actual is not { } seconds || !(seconds > 0)) continue;
            var minutes = seconds / 60;
            var plannedMinutes = row.Planned / 60;
            var over = minutes - plannedMinutes;
            var range = row.Start is { } start ? $"{OpenGrind.App.Format.Clock(start)}–{OpenGrind.App.Format.Clock(start + seconds)}" : "";
            var help = $"{Name(row.Phase, format, round)} · {Whole(minutes)} of {Whole(plannedMinutes)} min · {range}";
            if (over >= Threshold && plannedMinutes > 0)
            {
                actual.Add(new Segment(row.Phase, Segment.KindType.Actual, plannedMinutes, Whole(minutes), help));
                actual.Add(new Segment(row.Phase, Segment.KindType.Overrun, over, $"+{Whole(over)}", help));
                overruns.Add((row.Phase, over));
            }
            else
            {
                actual.Add(new Segment(row.Phase, Segment.KindType.Actual, minutes, Whole(minutes), help));
            }
        }
        var spare = ScaleMinutes - actual.Sum(s => s.Minutes);
        if (spare >= Threshold)
        {
            actual.Add(new Segment(null, Segment.KindType.Spare, spare, $"{Whole(spare)} min to spare", $"{Whole(spare)} of {(int)durationMinutes} min not used"));
        }
        Actual = actual;

        var summary = OpenGrind.App.Format.MinutesUsed(used, durationMinutes) + " used";
        var total = Whole(overruns.Sum(o => o.Over));
        var names = overruns.Select(o => Name(o.Phase, format, round)).ToList();
        switch (names.Count)
        {
            case 0: summary += " · every phase within its plan"; break;
            case 1: summary += $" · {names[0]} ran {total} min over"; break;
            default:
                summary += $" · {string.Join(", ", names.Take(names.Count - 1))} and {names[^1]} ran {total} min over between them";
                break;
        }
        Summary = summary;
    }

    public static string Name(Phase phase, SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld)
    {
        if (format != SessionFormat.Coding) return phase.Name(format, round);
        return phase == Phase.Clarify ? "Clarify" : phase.DisplayName;
    }

    /// A phase's name short enough for a narrow pill: its first word if that is short ("Wrap-up" → "Wrap",
    /// "Deep dive" → "Deep"), else that word's first four letters and a point ("Clarify" → "Clar.").
    public static string Abbreviation(string name)
    {
        var first = name.Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? name;
        var elements = new StringInfo(first);
        return elements.LengthInTextElements <= 6 ? first : elements.SubstringByTextElements(0, 4) + ".";
    }

    /// Whole minutes, at least 1 for anything that happened.
    public static string Whole(double minutes) =>
        Math.Max(1, (int)Math.Round(minutes, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture);
}

/// Who was talking, what the code and the tests did, and the moments that mattered, along the
/// session. Everything here comes from what was recorded; none of it is a model's opinion except
/// the moments, which are the report's own timeline.
public sealed record SessionLanes
{
    public sealed record Span
    {
        public double Start { get; set; }
        public double End { get; set; }

        public Span(double start, double end)
        {
            Start = start; End = end;
        }
    }

    public sealed record Run
    {
        public double At { get; set; }
        public int Passed { get; set; }
        public int Total { get; set; }
        public bool Clean { get; set; }
        /// Words in place of the count, for a run that never reached its tests.
        public string? Label { get; set; }

        public Run(double at, int passed, int total, bool clean, string? label = null)
        {
            At = at; Passed = passed; Total = total; Clean = clean; Label = label;
        }
    }

    public sealed record Moment
    {
        public double At { get; set; }
        public string Text { get; set; }

        public Moment(double at, string text)
        {
            At = at; Text = text;
        }
    }

    public List<Span> You { get; set; }
    public List<Span> Interviewer { get; set; }
    public List<Run> Runs { get; set; }
    public List<double> Code { get; set; }
    public List<Moment> Moments { get; set; }
    /// The candidate's share of the words said or typed, 0 to 1; null with nobody saying anything.
    public double? YourShare { get; set; }

    /// Pauses under this join two lines into one span: a lane of hairs says nothing.
    public const double JoinGap = 4;

    public SessionLanes(ReportDocument document)
    {
        You = Spans(document.Transcript, Speaker.Candidate);
        Interviewer = Spans(document.Transcript, Speaker.Interviewer);
        Runs = document.TestRuns.Select(r =>
            new Run(r.At, r.Result.PassedCount, r.Result.TestedCases.Count, r.Result.PassedEveryTest,
                r.Result.Status.RanTests ? null : DidNotRun(r.Result.Status))).ToList();
        Code = document.CodeChanges;
        Moments = MomentsOf(document.Report?.Timeline ?? []);
        YourShare = Share(document.Transcript);
    }

    /// A run that never reached its tests, in words: a "0/0" would read as a result.
    public static string DidNotRun(RunResult.StatusType status) =>
        status == RunResult.StatusType.CompileError ? "didn't compile" : "didn't run";

    /// The candidate's share of the words, 0 to 1; null when neither side said anything.
    public static double? Share(List<TranscriptEntry> transcript)
    {
        var a = Words(transcript, Speaker.Candidate);
        var b = Words(transcript, Speaker.Interviewer);
        return a + b > 0 ? (double)a / (a + b) : null;
    }

    private static int Words(List<TranscriptEntry> transcript, Speaker speaker) =>
        transcript.Where(e => e.Speaker == speaker).Sum(e => WordCount(e.Text));

    private static int WordCount(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    /// The report's moments in the order they happened, which is the order the page lists them in.
    /// (Swift's `moments(_:)`; the property `Moments` has the name.)
    public static List<Moment> MomentsOf(List<Report.TimelineEntry> timeline) =>
        timeline.Select(e => new Moment(e.Minute * 60, e.Event)).OrderBy(m => m.At).ToList();

    /// Where a line sits on the time scale. A line without an end was still in progress when it
    /// was saved, and a typed message is saved with no length at the moment it was sent; both get
    /// a length from their words (about 2.5 a second), a typed one ending when it was sent.
    public static Span Interval(TranscriptEntry e)
    {
        var estimate = WordCount(e.Text) / 2.5;
        if (e.End is not { } end) return new Span(e.Start, e.Start + estimate);
        if (end > e.Start) return new Span(e.Start, end);
        // Sent sooner than it could have been written (early on): keep its length, from the start.
        return e.Start >= estimate ? new Span(e.Start - estimate, e.Start) : new Span(0, estimate);
    }

    public static List<Span> Spans(List<TranscriptEntry> transcript, Speaker speaker)
    {
        var output = new List<Span>();
        foreach (var line in transcript.Where(e => e.Speaker == speaker && e.Text.Length > 0).Select(Interval).OrderBy(s => s.Start))
        {
            if (output.Count > 0 && line.Start - output[^1].End < JoinGap)
            {
                output[^1] = output[^1] with { End = Math.Max(output[^1].End, line.End) };
            }
            else
            {
                output.Add(line);
            }
        }
        return output;
    }
}

/// Where a timeline's run chips go. A chip sits at its run's time; one that would overlap the chip
/// before it joins that chip instead, which then shows the latest run and lists them all on hover.
/// Pure, so the rule is unit-tested.
public static class TestLabels
{
    public sealed record Chip
    {
        public double X { get; set; }
        public List<SessionLanes.Run> Runs { get; set; }
        public SessionLanes.Run Shown => Runs[^1];
        public string Help => string.Join("\n", Runs.Select(r => $"Ran at {Format.Clock(r.At)}: " + (r.Label ?? $"{r.Passed} of {r.Total} passed")));

        public Chip(double x, List<SessionLanes.Run> runs)
        {
            X = x; Runs = runs;
        }
    }

    /// Room between two chips.
    public const double Gap = 4;

    public static string Text(SessionLanes.Run run) => run.Label ?? $"{run.Passed}/{run.Total}";

    /// The share of tests that passed, 0 to 1; null for a run that never reached its tests.
    public static double? Share(SessionLanes.Run run) => run.Label is null && run.Total > 0 ? (double)run.Passed / run.Total : null;

    /// A chip's width: 10 pt monospaced digits, about 6.1 pt each, and 4 pt of padding a side.
    public static double Width(SessionLanes.Run run) => new StringInfo(Text(run)).LengthInTextElements * 6.1 + 8;

    public static List<Chip> Place(List<SessionLanes.Run> runs, double scaleSeconds, double width)
    {
        if (!(scaleSeconds > 0 && width > 0)) return [];
        var lane = width;
        var chips = new List<Chip>();
        foreach (var run in runs.OrderBy(r => r.At))
        {
            chips.Add(new Chip(Math.Max(0, Math.Min(lane * (run.At / scaleSeconds), lane - Width(run))), [run]));
            // Join the newest chip to the one before while they would touch. A joined chip shows its
            // latest run and stays inside the lane, which can pull it back over the chip before: so repeat.
            while (chips.Count >= 2)
            {
                var last = chips[^1];
                var before = chips[^2];
                if (!(last.X < before.X + Width(before.Shown) + Gap)) break;
                var joined = new Chip(before.X, [.. before.Runs, .. last.Runs]);
                joined.X = Math.Max(0, Math.Min(before.X, lane - Width(joined.Shown)));
                chips.RemoveRange(chips.Count - 2, 2);
                chips.Add(joined);
            }
        }
        // A lane narrower than a chip has no room for its count: leave it out rather than draw past the edge.
        return chips.Where(c => Width(c.Shown) <= lane).ToList();
    }
}
