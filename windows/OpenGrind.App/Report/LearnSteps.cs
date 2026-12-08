using OpenGrind.Core;

namespace OpenGrind.App;

/// One stage of a lesson as its summary draws it: its time, the board as the stage ended, and
/// the wrong turns made in it. Pure, so which picture each step shows is tested without a window.
public sealed record LearnStep
{
    public abstract record BoardType
    {
        /// Nothing had been drawn yet.
        public sealed record None : BoardType;
        /// The board was cleared by the end of the step.
        public sealed record Cleared : BoardType;
        /// The board's picture; `Unchanged` when the step drew nothing and this is the one the step before ended with.
        public sealed record Picture(byte[] Png, bool Unchanged) : BoardType;
    }

    public string Title { get; set; }
    public double Start { get; set; }
    public double End { get; set; }
    public List<Phase> Phases { get; set; }
    /// A walkthrough's step: its number in the lesson. Null for a stage of phases.
    public int? Number { get; set; }
    public BoardType Board { get; set; } = new BoardType.None();
    /// The pins of the wrong turns made in the step, by their numbers on the timeline.
    public List<SessionTimeline.Pin> Pins { get; set; } = [];
    /// The title, or for a walkthrough's step its number and when it began, since a step gone back to comes again.
    public string Id => Number is { } number ? $"step-{number}-{(int)Start}" : Title;

    public LearnStep(string title, double start, double end, List<Phase> phases, int? number = null, BoardType? board = null,
                     List<SessionTimeline.Pin>? pins = null)
    {
        Title = title; Start = start; End = end; Phases = phases; Number = number;
        Board = board ?? new BoardType.None();
        Pins = pins ?? [];
    }

    /// The pin of the summary's `index`-th wrong turn.
    public static string PinID(int index) => $"mistake-{index}";

    /// The stage a moment falls in; the last stage holds the end.
    public static LearnStep? Stage(double t, List<LearnStep> steps) =>
        StageIndex(t, steps) is { } index ? steps[index] : null;

    public static int? StageIndex(double t, List<LearnStep> steps)
    {
        var found = steps.FindIndex(s => t >= s.Start && t < s.End);
        if (found >= 0) return found;
        return steps.Count > 0 && t >= steps[^1].Start ? steps.Count - 1 : null;
    }

    /// The stages the session went through, in order, from its phase marks: a learner's stages (Problem holds intro and
    /// clarifying), or a system design lesson's. A phase that never ran, or took no time, has no step.
    public static List<LearnStep> Stages(ReportDocument document)
    {
        if (document.LessonSteps.Count > 0) return LessonSteps(document);
        var output = new List<LearnStep>();
        foreach (var row in document.PhaseTimings)
        {
            if (row.Start is not { } start || row.Actual is not { } actual || actual <= 0) continue;
            var title = document.IsDesign ? DesignStage.Of(row.Phase).Title(document.DesignRound) : LearnStage.Of(row.Phase).Title;
            if (output.Count > 0 && output[^1].Title == title)
            {
                output[^1].End = start + actual;
                output[^1].Phases.Add(row.Phase);
            }
            else
            {
                output.Add(new LearnStep(title, start, start + actual, [row.Phase]));
            }
        }
        return output;
    }

    /// A walkthrough's steps, from its lesson-step events: each lasts until the next move or the end, and a repeated move to
    /// the step already open is one step. A step gone back to later shows again, where it came.
    public static List<LearnStep> LessonSteps(ReportDocument document)
    {
        var marks = document.LessonSteps.OrderBy(m => m.At).ToList();
        var end = Math.Max(document.Outcome?.Elapsed ?? 0, marks.LastOrDefault()?.At ?? 0);
        var output = new List<LearnStep>();
        foreach (var mark in marks)
        {
            if (output.Count > 0 && output[^1].Number == mark.Number) continue;
            if (output.Count > 0) output[^1].End = mark.At;
            output.Add(new LearnStep(mark.Title, mark.At, end, [], number: mark.Number));
        }
        return output.Where(s => s.End > s.Start || s.Id == output.LastOrDefault()?.Id).ToList();
    }

    /// The steps with the board each ended with and the wrong turns in each. A step's picture is its last phase's that has one, or
    /// a walkthrough step's own;
    /// a step that drew nothing shows the board as the step before left it. Empty when the session kept no pictures (it was
    /// saved before they were kept, or nobody drew): the summary then leaves the row out.
    public static List<LearnStep> Steps(ReportDocument document, List<SessionTimeline.Pin> pins)
    {
        var steps = Stages(document);
        var walked = document.LessonSteps.Count > 0;
        var pictures = walked ? document.StepBoards.Values.ToList() : document.StageBoards.Values.ToList();
        if (!pictures.Any(png => png.Length > 0)) return [];
        BoardType last = new BoardType.None();
        foreach (var step in steps)
        {
            byte[]? png;
            if (walked) png = step.Number is { } number && document.StepBoards.TryGetValue(number, out var own) ? own : null;
            else png = step.Phases.AsEnumerable().Reverse().Select(p => document.StageBoards.TryGetValue(p, out var board) ? board : null).FirstOrDefault(b => b is not null);
            if (png is not null) last = png.Length == 0 ? new BoardType.Cleared() : new BoardType.Picture(png, Unchanged: false);
            else if (last is BoardType.Picture picture) last = new BoardType.Picture(picture.Png, Unchanged: true);
            step.Board = last;
        }
        foreach (var pin in pins)
        {
            if (StageIndex(pin.At, steps) is not { } index) continue;
            steps[index].Pins.Add(pin);
        }
        return steps;
    }
}
