using System.Globalization;

namespace OpenGrind.Core;

/// A session as one picture across its time: its phases as bands, one lane per kind of thing that happened, and the
/// report's moments as numbered pins. Every mark is something the session recorded; only the pins' words are a model's. Each kind of
/// session builds one from what it saves (an interview's transcript and runs, a Codebase work log, a practice's runs and hints), and
/// one view draws them all.
public sealed record SessionTimeline
{
    /// What a mark's colour says. The view maps these to the palette.
    public enum Tone
    {
        /// The person (the accent).
        You,
        /// The interviewer or teacher.
        Other,
        /// The AI assistant of a With AI round (violet).
        Assistant,
        Neutral,
        Pass,
        Fail,
        Warning,
    }

    public enum Style
    {
        /// Bars with a length: who was talking.
        Spans,
        /// Thin upright ticks: an edit, a file opened.
        Ticks,
        /// Small round marks, bigger for more: a prompt, a paste.
        Dots,
        /// A count in a pill: a run's passed of total.
        Chips,
    }

    public sealed record Band
    {
        public string Title { get; set; }
        /// Seconds into the session.
        public double Start { get; set; }
        public double End { get; set; }
        /// Where it passed its planned length, when it did.
        public double? OverFrom { get; set; }
        public string Help { get; set; }

        /// (Swift's order is `title:start:end:overFrom:help:`; C# wants the parameter with no default before the ones that have.)
        public Band(string title, double start, double end, string help, double? overFrom = null)
        {
            Title = title; Start = start; End = end; OverFrom = overFrom; Help = help;
        }
    }

    public sealed record Mark
    {
        public double Start { get; set; }
        /// Equal to `Start` for a tick, a dot or a chip.
        public double End { get; set; }
        public Tone Tone { get; set; }
        /// 0 to 1: how big a dot is drawn (a paste of many lines is bigger).
        public double Weight { get; set; }
        /// A chip's count.
        public int? Passed { get; set; }
        public int? Total { get; set; }
        /// A chip's words in place of a count, for a run that never reached its tests ("didn't compile").
        public string? Label { get; set; }
        /// What the mark was, in a few words, for the pointer and a screen reader.
        public string Help { get; set; }

        /// (Swift's order is `start:end:tone:weight:passed:total:label:help:`; C# wants the parameters with no default before the
        /// ones that have, so call it by name.)
        public Mark(
            double start, Tone tone, string help, double? end = null, double weight = 0.5, int? passed = null, int? total = null,
            string? label = null)
        {
            Start = start; End = end ?? start; Tone = tone; Weight = weight; Passed = passed; Total = total;
            Label = label; Help = help;
        }
    }

    public sealed record Lane
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public Style Style { get; set; }
        public List<Mark> Marks { get; set; }

        public Lane(string id, string title, Style style, List<Mark> marks)
        {
            Id = id; Title = title; Style = style; Marks = marks;
        }
    }

    /// A moment the report picked out, numbered in the order it happened.
    public sealed record Pin
    {
        public string Id { get; set; }
        public int Number { get; set; }
        public double At { get; set; }
        /// What it is about (a dimension's name), when the report says.
        public string? Topic { get; set; }
        public string Text { get; set; }

        /// (Swift's order is `id:number:at:topic:text:`.)
        public Pin(string id, int number, double at, string text, string? topic = null)
        {
            Id = id; Number = number; At = at; Topic = topic; Text = text;
        }
    }

    /// The scale's length: the time booked or used, whichever is longer.
    public double Seconds { get; set; }
    /// Time used. Between it and `Seconds` is time to spare.
    public double Used { get; set; }
    public List<Band> Bands { get; set; }
    /// Lanes with nothing in them are left out.
    public List<Lane> Lanes { get; set; }
    public List<Pin> Pins { get; set; }
    /// One line of facts beside the title.
    public string Summary { get; set; }
    /// What the bands are called beside them: a lesson's are its stages.
    public string BandsTitle { get; set; } = "Phases";

    public SessionTimeline(double seconds, double used, List<Band> bands, List<Lane> lanes, List<Pin> pins, string summary)
    {
        Seconds = Math.Max(Math.Max(seconds, used), 1);
        Used = used;
        Bands = bands;
        Lanes = lanes.Where(l => l.Marks.Count > 0).ToList();
        Pins = pins;
        Summary = summary;
    }

    /// Numbers pins in the order they happened, from 1; ties keep their given order.
    public static List<Pin> Numbered(List<Pin> pins) =>
        pins.Select((pin, offset) => (pin, offset)).OrderBy(p => p.pin.At).ThenBy(p => p.offset)
            .Select((pair, index) => pair.pin with { Number = index + 1 }).ToList();

    /// A typed or spoken line's place on the scale when only its moment and words are known: about 2.5 words a second, ending at that
    /// moment (a typed line is saved when it is sent), never before the start.
    public static (double Start, double End) Span(double endingAt, int words)
    {
        var length = words / 2.5;
        return endingAt >= length ? (endingAt - length, endingAt) : (0, Math.Max(length, endingAt));
    }

    /// Who talked when, as one lane: the other side in grey first, then you in the accent drawn over it. One strip in place of a
    /// lane each keeps the picture quiet, and an interruption still shows. Its title is its key, "You · Sam": the view colours
    /// each name as its marks. `other` names them in a mark's words ("The interviewer"), `name` in the title ("Interviewer").
    public static Lane Talk(List<(double Start, double End)> you, List<(double Start, double End)> them, string other, string name)
    {
        var theirs = them.Select(s => new Mark(start: s.Start, end: s.End, tone: Tone.Other, help: $"{other}, {Clock(s.Start)}–{Clock(s.End)}"));
        var yours = you.Select(s => new Mark(start: s.Start, end: s.End, tone: Tone.You, help: $"You, {Clock(s.Start)}–{Clock(s.End)}"));
        return new Lane("talk", $"You · {name}", Style.Spans, theirs.Concat(yours).ToList());
    }

    /// Your share of the words said or typed, 0 to 1; null when neither side said anything.
    public static double? Share(int yours, int theirs) => yours + theirs > 0 ? (double)yours / (yours + theirs) : null;

    /// "you said 42% of the words", for a timeline's line of facts.
    public static string Said(double share) => $"you said {(int)Math.Round(share * 100, MidpointRounding.AwayFromZero)}% of the words";

    /// Joins spans that are less than `gap` seconds apart: a lane of hairs says nothing.
    public static List<(double Start, double End)> Joined(List<(double Start, double End)> spans, double gap = 4)
    {
        var @out = new List<(double Start, double End)>();
        foreach (var span in spans.OrderBy(s => s.Start))
        {
            if (@out.Count > 0 && span.Start - @out[^1].End < gap)
            {
                @out[^1] = (@out[^1].Start, Math.Max(@out[^1].End, span.End));
            }
            else
            {
                @out.Add(span);
            }
        }
        return @out;
    }

    // MARK: - A Codebase attempt

    /// A Codebase attempt from its work log: its phases from the lines that opened them, the talk with the
    /// interviewer in an Interview, the assistant's prompts and the pastes of its code, edits, files opened and runs, and the report's
    /// moments as pins. `phases` are the format's phases in order, as (id, title). `firstIsKnown` is false when `phases` aren't the
    /// format's own (only the ones a run judged): the first of them may not be where the session began, so no band is drawn before
    /// the first phase a line opened.
    public static SessionTimeline Codebase(
        List<CodebaseWorkLogLine> log, double seconds, List<(string Id, string Title)> phases, CodebaseReport? report, bool withAI,
        bool interview, bool firstIsKnown = true)
    {
        var end = Math.Max(seconds, log.Count > 0 ? log[^1].At / 1000.0 : 0);
        double Time(CodebaseWorkLogLine line) => line.At / 1000.0;
        string TitleOf(string id) =>
            phases.Any(p => p.Id == id) ? phases.First(p => p.Id == id).Title
                : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(id.Replace("-", " ").ToLowerInvariant());

        // Phases: the first is open from the start; each later one from the line that opened it.
        var opens = new List<(string Id, double At)>();
        if (firstIsKnown && phases.Count > 0) opens.Add((phases[0].Id, 0));
        foreach (var line in log)
        {
            if (line.Action is CodebaseAction.PhaseOpened { Phase: var id } && !opens.Any(o => o.Id == id)) opens.Add((id, Time(line)));
        }
        var bands = opens.Select((open, index) =>
        {
            var to = index + 1 < opens.Count ? opens[index + 1].At : end;
            return new Band(TitleOf(open.Id), open.At, to, help: $"{TitleOf(open.Id)} · {Clock(open.At)}–{Clock(to)}");
        }).ToList();

        var you = new List<(double Start, double End)>();
        var them = new List<(double Start, double End)>();
        int yourWords = 0, theirWords = 0;
        List<Mark> prompts = [], pastes = [], edits = [], opened = [], runs = [];
        var biggest = (double)Math.Max(log.Select(l => l.Action is CodebaseAction.Paste p ? (int?)p.Lines : null).Max() ?? 1, 1);
        foreach (var line in log)
        {
            var t = Time(line);
            switch (line.Action)
            {
                case CodebaseAction.Say say:
                    var words = say.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
                    var span = Span(endingAt: t, words: words);
                    if (say.Who == CodebaseAction.Speaker.Candidate) { you.Add(span); yourWords += words; }
                    else { them.Add(span); theirWords += words; }
                    break;
                case CodebaseAction.Prompt prompt:
                    prompts.Add(new Mark(
                        start: t, tone: Tone.Assistant, weight: Math.Min(1, 0.3 + prompt.Words / 120.0),
                        help: $"{Clock(t)} · A prompt of {prompt.Words} words{(prompt.Model == CodebaseAssistantModel.Strong ? ", strong model" : "")}"));
                    break;
                case CodebaseAction.Paste paste:
                    pastes.Add(new Mark(
                        start: t, tone: paste.Reply is null ? Tone.Neutral : Tone.Assistant, weight: 0.25 + 0.75 * paste.Lines / biggest,
                        help: $"{Clock(t)} · Pasted {paste.Lines} line{(paste.Lines == 1 ? "" : "s")} into {paste.File}{(paste.Reply is null ? "" : " from the assistant")}"));
                    break;
                case CodebaseAction.Edit edit:
                    edits.Add(new Mark(start: t, tone: Tone.Neutral, help: $"{Clock(t)} · Edited {edit.File} (+{edit.Added} −{edit.Removed})"));
                    break;
                case CodebaseAction.Open open:
                    opened.Add(new Mark(start: t, tone: Tone.Neutral, help: $"{Clock(t)} · Opened {open.File}"));
                    break;
                case CodebaseAction.Run run:
                    // Why the rest failed, when the run kept it: a wrong answer must never read as a slow one.
                    var why = line.Failed is { } failed ? failed.IsEmpty ? "" : $" ({failed.Text})" : "";
                    runs.Add(new Mark(
                        start: t, tone: run.Passed == run.Of && run.Of > 0 ? Tone.Pass : Tone.Fail, passed: run.Passed, total: run.Of,
                        help: $"{Clock(t)} · Ran the tests: {run.Passed} of {run.Of} passed{why}"));
                    break;
                case CodebaseAction.Rename rename:
                    edits.Add(new Mark(start: t, tone: Tone.Neutral, help: $"{Clock(t)} · Renamed {rename.File} to {rename.To}"));
                    break;
                case CodebaseAction.Reply or CodebaseAction.Copy or CodebaseAction.PhaseOpened or CodebaseAction.ModelSwitched or CodebaseAction.Lookup or CodebaseAction.Attach:
                    break;
            }
        }
        var lanes = new List<Lane>();
        if (interview)
        {
            lanes.Add(Talk(Joined(you), Joined(them), "The interviewer", "Interviewer"));
        }
        if (withAI)
        {
            lanes.Add(new Lane("prompts", "Prompts", Style.Dots, prompts));
        }
        lanes.Add(new Lane("pastes", "Pastes", Style.Dots, pastes));
        lanes.Add(new Lane("edits", "Edits", Style.Ticks, edits));
        lanes.Add(new Lane("opened", "Files read", Style.Ticks, opened));
        lanes.Add(new Lane("runs", "Runs", Style.Chips, runs));

        // Pins: every moment a dimension cites, at its line's time.
        var at = new Dictionary<int, double>();
        foreach (var line in log) at.TryAdd(line.Id, Time(line));
        var pins = new List<Pin>();
        foreach (var dimension in report?.Ordered(withAI) ?? [])
        {
            for (var index = 0; index < dimension.Moments.Count; index++)
            {
                var moment = dimension.Moments[index];
                if (!at.TryGetValue(moment.Line, out var t)) continue;
                pins.Add(new Pin(PinID(dimension.Dimension, index), number: 0, at: t, text: moment.Comment, topic: dimension.Dimension.Title));
            }
        }

        var facts = new List<string> { Clock(end) };
        if (bands.Count > 0)
        {
            facts.Add(firstIsKnown ? $"{bands.Count} of {Math.Max(phases.Count, bands.Count)} phases opened" : Count(bands.Count, "phase") + " opened");
        }
        if (withAI) facts.Add(Count(prompts.Count, "prompt"));
        facts.Add(Count(runs.Count, "run"));
        var pasted = pastes.Count(p => p.Tone == Tone.Assistant);
        if (withAI && pasted > 0) facts.Add($"{Count(pasted, "paste")} of its code");
        if (interview && Share(yourWords, theirWords) is { } yours) facts.Add(Said(yours));
        return new SessionTimeline(end, end, bands, lanes, Numbered(pins), string.Join(" · ", facts));
    }

    /// The pin of a dimension's moment, so the page can open that moment's text.
    public static string PinID(CodebaseDimension dimension, int index) => $"{RawEnum.Of(dimension)}#{index}";

    /// "4 prompts", "1 run".
    internal static string Count(int n, string noun) => $"{n} {noun}{(n == 1 ? "" : "s")}";

    /// "12:05", "1:02:05".
    public static string Clock(double seconds)
    {
        var s = Math.Max(0, (int)Math.Round(seconds, MidpointRounding.AwayFromZero));
        return s >= 3600
            ? $"{s / 3600}:{s / 60 % 60:00}:{s % 60:00}"
            : $"{s / 60}:{s % 60:00}";
    }
}

// MARK: - What a Codebase attempt shows besides the picture

/// The planted bugs as a Codebase report's measures record them, each with how it ended. Only what something judged:
/// a bug fixed by a run says whether the assistant came in since the run before; one whose tests only Finish's run judged is fixed
/// by Finish (when isn't known) or not fixed; one nothing judged is not checked.
public sealed record CodebaseBugChip
{
    public enum StateType { ByYou, WithAssistant, ByFinish, NotFixed, NotChecked }

    public string Id { get; set; }
    public string Label { get; set; }
    public StateType State { get; set; }

    private CodebaseBugChip(string id, string label, StateType state)
    {
        Id = id; Label = label; State = state;
    }

    public static List<CodebaseBugChip> Chips(CodebaseReport report)
    {
        // A report from before each bug's own Finish result was kept: a phase that passed at Finish passed every test in it, the
        // bug's too. One that didn't says nothing about a single bug.
        var passed = report.Outcome.Where(o => o.Passed).Select(o => o.Id).ToHashSet();
        var unnamed = 0;
        return report.Measures.Bugs.Select(bug =>
        {
            string label;
            if (bug.Reported is { Length: > 0 } reported)
            {
                label = reported;
            }
            else
            {
                unnamed += 1;
                label = $"Bug {unnamed}";
            }
            StateType state;
            if (bug.FixedAt is not null)
            {
                state = bug.WithAssistant == true ? StateType.WithAssistant : StateType.ByYou;
            }
            else if (bug.AtFinish is { } atFinish)
            {
                state = atFinish ? StateType.ByFinish : StateType.NotFixed;
            }
            else
            {
                state = passed.Contains(bug.Phase) ? StateType.ByFinish : StateType.NotChecked;
            }
            return new CodebaseBugChip(bug.Id, label, state);
        }).ToList();
    }
}

public static class SessionTimelineExtensions
{
    extension(CodebaseWorkLogLine)
    {
        /// The files opened before the first prompt, in the order opened; null when there was no prompt.
        public static List<string>? ReadFirst(List<CodebaseWorkLogLine> log)
        {
            var first = log.FindIndex(l => l.Action is CodebaseAction.Prompt);
            if (first < 0) return null;
            var files = new List<string>();
            foreach (var line in log.Take(first))
            {
                if (line.Action is CodebaseAction.Open open && !files.Contains(open.File)) files.Add(open.File);
            }
            return files;
        }
    }
}
