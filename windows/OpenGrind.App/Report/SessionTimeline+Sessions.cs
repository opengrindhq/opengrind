using OpenGrind.Core;
using OpenGrind.Session;
using Band = OpenGrind.Core.SessionTimeline.Band;
using Lane = OpenGrind.Core.SessionTimeline.Lane;
using Mark = OpenGrind.Core.SessionTimeline.Mark;
using Pin = OpenGrind.Core.SessionTimeline.Pin;
using Tone = OpenGrind.Core.SessionTimeline.Tone;
using Style = OpenGrind.Core.SessionTimeline.Style;

namespace OpenGrind.App;

/// The timeline of each kind of session the app saves, from what it saved.
public static class SessionTimelineSessionsExtensions
{
    extension(SessionTimeline)
    {
        /// An interview: its phases against the plan, who talked when, the code changing, each run's count, the board, and the
        /// report's moments.
        public static SessionTimeline Interview(ReportDocument document)
        {
            var layout = new PhaseTimelineLayout(
                document.PhaseTimings, document.DurationMinutes, document.Outcome?.Elapsed, document.Format, document.DesignRound);
            var lanes = new SessionLanes(document);
            var bands = new List<Band>();
            foreach (var row in document.PhaseTimings)
            {
                if (row.Start is not { } start || row.Actual is not { } actual || !(actual > 0)) continue;
                var name = PhaseTimelineLayout.Name(row.Phase, document.Format, document.DesignRound);
                double? over = row.Planned > 0 && actual - row.Planned >= PhaseTimelineLayout.Threshold * 60 ? start + row.Planned : null;
                bands.Add(new Band(name, start, start + actual,
                    help: $"{name} · {PhaseTimelineLayout.Whole(actual / 60)} of {PhaseTimelineLayout.Whole(row.Planned / 60)} min planned · {Format.Clock(start)}–{Format.Clock(start + actual)}",
                    overFrom: over));
            }
            var interviewer = document.InterviewerName.Length == 0 ? "The interviewer" : document.InterviewerName;
            var rows = new List<Lane> { TalkLane(lanes, interviewer, document.InterviewerName.Length == 0 ? "Interviewer" : document.InterviewerName) };
            if (!document.IsDesign)
            {
                rows.Add(CodeLane(lanes));
                rows.Add(RunsLane(lanes));
            }
            rows.Add(BoardLane(document, interviewer));
            var used = document.Outcome?.Elapsed ?? document.PhaseTimings.Where(t => t.Actual is not null).Sum(t => t.Actual!.Value);
            // A moment the report placed past the end is put at the end: the picture, its time and the transcript then agree.
            var pins = (document.Report?.Timeline ?? []).Select((entry, index) =>
                new Pin($"moment-{index}", 0, used > 0 ? Math.Min(Math.Max(entry.Minute * 60, 0), used) : Math.Max(entry.Minute * 60, 0), entry.Event,
                    topic: PhaseTimelineLayout.Name(entry.Phase, document.Format, document.DesignRound))).ToList();
            var summary = lanes.YourShare is { } share ? $"{layout.Summary} · {SessionTimeline.Said(share)}" : layout.Summary;
            return new SessionTimeline(layout.ScaleMinutes * 60, used, bands, rows, SessionTimeline.Numbered(pins), summary);
        }

        /// A Learn session: its stages as bands, you and the teacher talking, the board, the code
        /// and each run, and the summary's wrong turns as pins. Learn has no plan, so the scale is the time spent.
        public static SessionTimeline Learn(ReportDocument document)
        {
            var stages = LearnStep.Stages(document);
            var used = document.Outcome?.Elapsed ?? (stages.Count > 0 ? stages[^1].End : 0);
            var teacher = document.InterviewerName.Length == 0 ? "The teacher" : document.InterviewerName;
            var lanes = new SessionLanes(document);
            var rows = new List<Lane>
            {
                TalkLane(lanes, teacher, document.InterviewerName.Length == 0 ? "Teacher" : document.InterviewerName), BoardLane(document, teacher),
            };
            if (!document.IsDesign)
            {
                rows.Add(CodeLane(lanes));
                rows.Add(RunsLane(lanes));
            }
            // The wrong turns the summary dates; one placed past the end is put at the end, as an interview's moments are.
            var pins = new List<Pin>();
            var mistakes = document.Summary?.Mistakes ?? [];
            for (var index = 0; index < mistakes.Count; index++)
            {
                if (mistakes[index].Minute is not { } minute) continue;
                var at = used > 0 ? Math.Min(Math.Max(minute * 60, 0), used) : Math.Max(minute * 60, 0);
                pins.Add(new Pin(LearnStep.PinID(index), 0, at, mistakes[index].Mistake, topic: LearnStep.Stage(at, stages)?.Title));
            }
            var facts = new List<string> { Format.Clock(used) };
            var walked = document.LessonSteps.Count > 0;
            if (walked)
            {
                var reached = stages.Select(s => s.Number).Where(n => n is not null).Distinct().Count();
                facts.Add($"{reached} step{(reached == 1 ? "" : "s")}");
            }
            else if (stages.Count > 0) facts.Add($"{stages.Count} of {RawEnum.AllCases<LearnStage>().Length} stages");
            if (lanes.Runs.Count > 0) facts.Add($"{lanes.Runs.Count} run{(lanes.Runs.Count == 1 ? "" : "s")}");
            if (lanes.YourShare is { } share) facts.Add(SessionTimeline.Said(share));
            var timeline = new SessionTimeline(
                used, used,
                stages.Select(s => new Band(s.Title, s.Start, s.End, help: $"{s.Title} · {Format.Clock(s.Start)}–{Format.Clock(s.End)}")).ToList(),
                rows, SessionTimeline.Numbered(pins), string.Join(" · ", facts));
            timeline.BandsTitle = walked ? "Steps" : "Stages";
            return timeline;
        }

        /// A practice attempt: its runs, the hints and the solution when they were opened, help joined, and language switches. No
        /// phases and no moments: practice has no plan and no report. An attempt saved before every run was kept shows its last run.
        public static SessionTimeline Practice(PracticeOutcome practice, DateTimeOffset startedAt, List<SavedSession> help)
        {
            var end = practice.TimeTaken;
            var runs = practice.RunLog ?? new[] { practice.LastSubmit, practice.LastRun }.OfType<PracticeRunTally>().ToList();
            var lanes = new List<Lane>
            {
                new("runs", practice.RunLog is null ? "Last run" : "Runs", Style.Chips, runs.Select(run =>
                {
                    var label = run.Status.RanTests && run.Total > 0 ? null : SessionLanes.DidNotRun(run.Status);
                    return new Mark(run.At, run.PassedEveryTest ? Tone.Pass : Tone.Fail,
                        help: $"{Format.Clock(run.At)} · " + (label is { } words ? $"The code {words}" : $"{run.Passed} of {run.Total} passed"
                            + (run.HiddenTotal > 0 ? $" (hidden {run.HiddenPassed} of {run.HiddenTotal})" : "")),
                        passed: run.Passed, total: run.Total, label: label);
                }).ToList()),
                new("hints", "Hints", Style.Ticks, practice.HintsRevealed.Select((hint, index) =>
                    new Mark(hint.At, Tone.Warning, help: $"{Format.Clock(hint.At)} · Hint {index + 1} opened")).ToList()),
            };
            if (practice.SolutionShownAt is { } at)
            {
                lanes.Add(new Lane("solution", "Solution", Style.Ticks, [new Mark(at, Tone.Warning, help: $"{Format.Clock(at)} · The solution was shown")]));
            }
            var helped = new List<Mark>();
            foreach (var session in help)
            {
                var from = (session.Entry.Date - startedAt).TotalSeconds;
                if (from < 0) continue;
                var to = from + (session.Entry.Duration ?? 0);
                helped.Add(new Mark(from, Tone.Other, help: $"Help, {Format.Clock(from)}–{Format.Clock(to)}", end: to));
            }
            lanes.Add(new Lane("help", "Help", Style.Spans, helped));
            lanes.Add(new Lane("language", "Language", Style.Ticks, (practice.LanguageSwitches ?? []).Select(s =>
                new Mark(s.At, Tone.Neutral, help: $"{Format.Clock(s.At)} · Switched to {s.To.DisplayName}")).ToList()));
            // The time against the target when the timer ran: the page has no other place for it.
            var facts = new List<string>
            {
                practice.TimerUsed ? $"{Format.Clock(end)} of {(int)practice.TargetMinutes} min" : Format.Clock(end),
                $"{practice.Runs} run{(practice.Runs == 1 ? "" : "s")}",
            };
            if (practice.HintsRevealed.Count > 0) facts.Add($"{practice.HintsRevealed.Count} hint{(practice.HintsRevealed.Count == 1 ? "" : "s")}");
            if (practice.SolutionShown) facts.Add("solution shown");
            if (help.Count > 0) facts.Add("with help");
            return new SessionTimeline(end, end, [], lanes, [], string.Join(" · ", facts));
        }
    }

    /// You and the interviewer or teacher talking, as one strip.
    private static Lane TalkLane(SessionLanes lanes, string other, string name) =>
        SessionTimeline.Talk(lanes.You.Select(s => (s.Start, s.End)).ToList(), lanes.Interviewer.Select(s => (s.Start, s.End)).ToList(), other, name);

    private static Lane CodeLane(SessionLanes lanes) =>
        new("code", "Code", Style.Ticks, lanes.Code.Select(t => new Mark(t, Tone.Neutral, help: $"{Format.Clock(t)} · The code changed")).ToList());

    private static Lane RunsLane(SessionLanes lanes) =>
        new("runs", "Tests", Style.Chips, lanes.Runs.Select(r =>
            new Mark(r.At, r.Clean ? Tone.Pass : Tone.Fail, passed: r.Passed, total: r.Total, label: r.Label,
                help: $"{Format.Clock(r.At)} · " + (r.Label is { } words ? $"The code {words}" : $"Ran: {r.Passed} of {r.Total} passed"))).ToList());

    /// The board: your settled pictures and the interviewer's or teacher's drawings, from `events.jsonl`.
    private static Lane BoardLane(ReportDocument document, string other)
    {
        var drew = document.BoardChanges.Select(t => new Mark(t, Tone.Neutral, help: $"{Format.Clock(t)} · You drew on the board"))
            .Concat(document.InterviewerDrew.Select(t => new Mark(t, Tone.Other, help: $"{Format.Clock(t)} · {other} drew on the board")));
        return new Lane("board", "Board", Style.Ticks, drew.OrderBy(m => m.Start).ToList());
    }
}
