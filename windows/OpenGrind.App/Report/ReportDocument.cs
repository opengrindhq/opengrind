using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One phase's planned and actual time, for the report's "timeline vs time plan".
public sealed record PhaseTiming
{
    public Phase Phase { get; set; }
    /// Seconds the scaled time plan gave the phase.
    public double Planned { get; set; }
    /// When the phase began, seconds into the interview; null if it never happened.
    public double? Start { get; set; }
    /// Seconds spent in it; null if it never happened.
    public double? Actual { get; set; }
    public Phase Id => Phase;

    public PhaseTiming(Phase phase, double planned, double? start, double? actual)
    {
        Phase = phase; Planned = planned; Start = start; Actual = actual;
    }

    /// Positive when the phase ran over its plan.
    public double? Overrun => Actual is { } actual ? actual - Planned : null;

    /// Every plannable phase in order, with the actual time from the engine's phase marks: a phase lasts until the next mark (or the end of
    /// the interview). Skipped phases have no actual time. Marks for `NotStarted`/`Ended` only bound the others.
    public static List<PhaseTiming> Rows(List<PhaseMark> marks, TimePlan plan, double elapsed)
    {
        var ordered = marks.OrderBy(m => m.At).ToList();
        return Phase.Plannable.Select(phase =>
        {
            var planned = plan.Minutes(phase) * 60;
            var index = ordered.FindIndex(m => m.Phase == phase);
            if (index < 0) return new PhaseTiming(phase, planned, null, null);
            var start = ordered[index].At;
            var next = ordered.Skip(index + 1).FirstOrDefault(m => m.Phase != phase);
            var end = next?.At ?? Math.Max(elapsed, start);
            return new PhaseTiming(phase, planned, start, Math.Max(0, end - start));
        }).ToList();
    }
}

/// A walkthrough's move to a lesson step: its number from 1, its title, and when, seconds in.
public sealed record LessonMark
{
    public int Number { get; set; }
    public string Title { get; set; }
    public double At { get; set; }

    public LessonMark(int number, string title, double at)
    {
        Number = number; Title = title; At = at;
    }
}

/// Everything the report screen and the Markdown export show about one finished session, gathered from what was saved (`SavedSession`),
/// so a report just written and one opened from History look the same.
public sealed record ReportDocument
{
    public string SessionID { get; set; }
    public string? Directory { get; set; }
    public SessionProblem Problem { get; set; }
    public bool IsRandom { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    /// The language the interview ended in: the final code's.
    public CodeLanguage Language { get; set; }
    /// The language it started in, when the editor was switched; null otherwise.
    public CodeLanguage? StartLanguage { get; set; }
    /// The drafts of other languages kept in the session folder.
    public List<CodeDraft> OtherDrafts { get; set; } = [];
    public IOMode Mode { get; set; }
    public Strictness Strictness { get; set; }
    public double DurationMinutes { get; set; }
    public string InterviewerName { get; set; }
    public SessionOutcome? Outcome { get; set; }
    public Report? Report { get; set; }
    /// A Learn session: its page is the summary, not a report.
    public bool IsLearn { get; set; }
    public LearnSummary? Summary { get; set; }
    public List<TranscriptEntry> Transcript { get; set; }
    public string? FinalCode { get; set; }
    public RunResult? LastRun { get; set; }
    /// Every test run, for the session's lanes.
    public List<TestRunRecord> TestRuns { get; set; } = [];
    /// When the code was seen to change, seconds in.
    public List<double> CodeChanges { get; set; } = [];
    public List<PhaseTiming> PhaseTimings { get; set; }
    /// The whiteboard's last picture (`board.png`), when the candidate drew.
    public byte[]? BoardImage { get; set; }
    /// When the candidate's board settled on a new picture, and when the interviewer drew on it, seconds in (`events.jsonl`).
    public List<double> BoardChanges { get; set; } = [];
    public List<double> InterviewerDrew { get; set; } = [];
    /// A Learn session's board as each phase ended (`boards/`); empty data is a cleared board. None before 27 Nov.
    public Dictionary<Phase, byte[]> StageBoards { get; set; } = [];
    /// A walkthrough's steps as the lesson moved to each, in order (`events.jsonl` lessonStep); empty for any other session.
    public List<LessonMark> LessonSteps { get; set; } = [];
    /// A walkthrough's board as each step ended, by the step's number (`boards/step-N.png`), the last board that held anything in the step; empty data is a board clear for the whole step.
    public Dictionary<int, byte[]> StepBoards { get; set; } = [];
    /// A Build round's files against the start, which was the entry file's starter alone; null for one file.
    public ProjectChanges? Changes { get; set; }
    /// Whether `ReportInput` was saved, so the report can be (re)written.
    public bool CanWriteReport { get; set; }

    public ReportDocument(SavedSession saved)
    {
        var record = saved.Entry.Record;
        SessionID = saved.Entry.Id;
        Directory = saved.Entry.Directory;
        Problem = record.Problem;
        IsRandom = record.IsRandom;
        StartedAt = record.StartedAt;
        Language = saved.Entry.Language;
        StartLanguage = Language == record.Language ? null : record.Language;
        OtherDrafts = saved.Directory.ReadDrafts();
        Mode = record.Mode;
        Strictness = record.Strictness;
        DurationMinutes = record.DurationMinutes;
        InterviewerName = record.InterviewerName;
        Outcome = saved.Entry.Outcome;
        Report = saved.Report;
        IsLearn = saved.Entry.Record.Kind.SpeaksWithTeacher;
        Summary = saved.Summary;
        Transcript = saved.Transcript.Count == 0 ? saved.ReportInput?.Transcript ?? [] : saved.Transcript;
        FinalCode = saved.ReportInput?.CodeTimeline.LastOrDefault()?.Code ?? saved.CodeSnapshots.LastOrDefault()?.Code;
        LastRun = saved.ReportInput?.TestRuns.LastOrDefault()?.Result;
        TestRuns = saved.ReportInput?.TestRuns ?? [];
        CodeChanges = (saved.ReportInput?.CodeTimeline ?? saved.CodeSnapshots).Select(s => s.At).ToList();
        try { BoardImage = File.ReadAllBytes(saved.Directory.BoardImageURL); }
        catch { BoardImage = null; }
        List<SessionEvent> events;
        try { events = saved.Events(); }
        catch { events = []; }
        foreach (var e in events)
        {
            switch (e.Kind)
            {
                // Only your own pictures: one whose only change was the interviewer's drawing is in `InterviewerDrew`.
                case SessionEvent.KindType.BoardChanged changed:
                    if (changed.ByCandidate != false) BoardChanges.Add(e.T);
                    break;
                case SessionEvent.KindType.InterviewerDrew:
                    InterviewerDrew.Add(e.T);
                    break;
                case SessionEvent.KindType.LessonStep step:
                    LessonSteps.Add(new LessonMark(step.Number, step.Title, e.T));
                    break;
            }
        }
        if (IsLearn) StageBoards = saved.Directory.ReadStageBoards();
        if (IsLearn && LessonSteps.Count > 0) StepBoards = ReadStepBoards(saved.Directory.StageBoardsDirectory, LessonSteps);
        if (saved.ReportInput?.Config.Dossier is { Format: SessionFormat.Build } dossier && FinalCode is { } finalCode)
            Changes = BuildChanges(finalCode, dossier, Language);
        var plan = saved.ReportInput?.Config.TimePlan ?? TimePlan.Standard45.Scaled(record.DurationMinutes);
        PhaseTimings = PhaseTiming.Rows(
            saved.ReportInput?.PhaseTimeline ?? [], plan,
            saved.ReportInput?.Elapsed ?? saved.Entry.Outcome?.Elapsed ?? 0);
        // The report input is all a report needs; a missing outcome (the app quit while the report was being written) is rebuilt from it
        // when the report is written.
        CanWriteReport = saved.ReportInput is not null;
    }

    /// The result the session kept in memory, for when nothing could be saved or read back: a full disk mustn't cost the user a report
    /// that was already written.
    public ReportDocument(SessionResult result, InterviewSetup setup, List<PhaseMark> phaseMarks)
    {
        SessionID = result.Directory?.Id ?? "unsaved";
        Directory = result.Directory?.Url;
        Problem = result.Problem;
        IsRandom = setup.IsRandom;
        StartedAt = result.Outcome.EndedAt.AddSeconds(-result.Outcome.Elapsed);
        Language = result.Outcome.FinalLanguage ?? setup.Language;
        StartLanguage = Language == setup.Language ? null : setup.Language;
        Mode = setup.Mode;
        Strictness = setup.Strictness;
        DurationMinutes = setup.DurationMinutes;
        InterviewerName = setup.InterviewerName;
        Outcome = result.Outcome;
        Report = result.Report;
        IsLearn = setup.IsLearn;
        Summary = result.Summary;
        Transcript = result.Transcript;
        FinalCode = result.FinalCode;
        LastRun = result.LastRun;
        try { BoardImage = result.Directory is { } d ? File.ReadAllBytes(d.BoardImageURL) : null; }
        catch { BoardImage = null; }
        PhaseTimings = PhaseTiming.Rows(phaseMarks, setup.EngineConfig.TimePlan, result.Outcome.Elapsed);
        // `InterviewSession.RetryReport()` works from the input it holds in memory.
        CanWriteReport = true;
    }

    /// A walkthrough's step pictures, `step-N.png` beside the phases' in `boards/`, for the steps the lesson reached.
    public static Dictionary<int, byte[]> ReadStepBoards(string folder, List<LessonMark> steps)
    {
        var output = new Dictionary<int, byte[]>();
        foreach (var number in steps.Select(s => s.Number).Distinct())
        {
            try { output[number] = File.ReadAllBytes(Path.Combine(folder, StepBoardName(number))); }
            catch { }
        }
        return output;
    }

    /// The file a walkthrough's step picture is kept in, inside `boards/`.
    public static string StepBoardName(int number) => $"step-{number}.png";

    /// A Build round's project as the interview left it, against its start: the entry file's starter and nothing else.
    public static ProjectChanges BuildChanges(string finalCode, ProblemDossier dossier, CodeLanguage language)
    {
        var entry = BuildProject.EntryFile(language, dossier.Signature);
        return new ProjectChanges(
            // A Build round's starter is project text with the entry file's header, read the same way as the end.
            start: BuildProjectText.Files(ProblemCatalog.StarterCode(dossier, language), entry),
            end: BuildProjectText.Files(finalCode, entry), entry: entry);
    }

    public string Title => Problem.Title;
    public SessionFormat Format => Problem.SessionFormat;
    public DesignRound DesignRound => Problem.DesignRound;
    /// A system design session: a board and a conversation, no code and no tests.
    public bool IsDesign => Format == SessionFormat.SystemDesign;

    /// The transcript line to scroll to for evidence at `minute`: the last line that started at or before it (a quote is said during a
    /// line), else the first line.
    public static Guid? EntryID(double nearMinute, List<TranscriptEntry> inTranscript)
    {
        var seconds = nearMinute * 60;
        return (inTranscript.LastOrDefault(e => e.Start <= seconds + 0.5) ?? inTranscript.FirstOrDefault())?.Id;
    }
}
