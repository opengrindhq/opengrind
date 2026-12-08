using System.Text;
using System.Text.Json.Serialization;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// A Codebase attempt on disk: an attempt like any other (`config.json`, `practice.json`, `project/`), plus its
/// work log, one line per action as `formats/worklog.schema.json` has it, and `codebase.json` with the chat, the explain
/// answers and the runs.
public sealed partial record SessionDirectory
{
    public string WorkLogURL => Path.Combine(Url, "worklog.jsonl");
    public string CodebaseURL => Path.Combine(Url, "codebase.json");
    /// The Interview's report, or a With AI practice's review once asked for.
    public string CodebaseReportURL => Path.Combine(Url, "codebase-report.json");

    public void WriteCodebaseReport(CodebaseReport report) => SessionJSON.Write(report, CodebaseReportURL, CoreJson.Default.CodebaseReport);

    public CodebaseReport? ReadCodebaseReport()
    {
        try { return SessionJSON.Read(CodebaseReportURL, CoreJson.Default.CodebaseReport); }
        catch { return null; }
    }

    public void WriteCodebase(CodebaseAttempt attempt)
    {
        AtomicFile.Write(WorkLogURL, Encoding.UTF8.GetBytes(attempt.WorkLog.JsonLines()));
        SessionJSON.Write(attempt, CodebaseURL, CoreJson.Default.CodebaseAttempt);
    }

    public CodebaseAttempt? ReadCodebase()
    {
        try { return SessionJSON.Read(CodebaseURL, CoreJson.Default.CodebaseAttempt); }
        catch { return null; }
    }

    /// `resume.json`: a Codebase practice kept to resume. Its being there, with no `practice.json`, is what makes the attempt
    /// unfinished rather than interrupted.
    public string ResumeURL => Path.Combine(Url, "resume.json");

    public void WriteResume(CodebaseResume resume) => SessionJSON.Write(resume, ResumeURL, SessionJson.Default.CodebaseResume);

    public CodebaseResume? ReadResume()
    {
        try { return SessionJSON.Read(ResumeURL, SessionJson.Default.CodebaseResume); }
        catch { return null; }
    }
}

/// What a kept Codebase practice needs beyond `codebase.json` to open its room again as it was left, and what History and the
/// start sheet say about it without reading the whole attempt. Only practice is kept: an Interview, the online assessment and a
/// help session end when they are left (`PracticeModel.KeepsToResume`).
public sealed record CodebaseResume
{
    /// How many of the format's steps are open, and how many it has: "step 2 of 3".
    [JsonRequired] public int Step { get; set; }
    [JsonRequired] public int Steps { get; set; }
    /// Seconds of the practice so far, on its own clock: the room carries on from here.
    [JsonRequired] public double Seconds { get; set; }
    /// The phases the gate passed (a run that passed every test of the open phases): the attempt keeps the judge's, empty before
    /// Finish.
    [JsonRequired] public List<string> GatePassed { get; set; } = [];
    /// The editor's tabs and the file on screen.
    [JsonRequired] public List<string> OpenFiles { get; set; } = [];
    [JsonRequired] public string ActiveFile { get; set; } = "";
    /// Explain answers typed and not yet submitted.
    [JsonRequired] public Dictionary<string, string> AnswerDrafts { get; set; } = [];
    /// On your own: the keys already shown, by question id.
    [JsonRequired] public Dictionary<string, string> RevealedKeys { get; set; } = [];
    /// The Markdown files shown as formatted reading text.
    [JsonRequired] public List<string> Reading { get; set; } = [];
    /// The help sessions joined so far, oldest first: the attempt counts as with help.
    [JsonRequired] public List<string> HelpSessions { get; set; } = [];
    /// The plan's card was closed once: the room opens on the code, not the plan.
    [JsonRequired] public bool KickoffClosed { get; set; }
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset UpdatedAt { get; set; }

    /// Which Codebase rooms are kept to resume when they are left: practice only. The real round can't be paused, but a practice can.
    /// An Interview's interviewer can't wait, and the online assessment is timed as the real one is: each ends when it is left, as
    /// before. A help session is a session of its own, saved when it ends, and never kept.
    public static bool Keeps(bool interview, bool assessment) => !interview && !assessment;

    public CodebaseResume(
        int step, int steps, double seconds, List<string> gatePassed, List<string> openFiles, string activeFile,
        Dictionary<string, string>? answerDrafts = null, Dictionary<string, string>? revealedKeys = null, List<string>? reading = null,
        List<string>? helpSessions = null, bool kickoffClosed = true, DateTimeOffset? updatedAt = null)
    {
        Step = step; Steps = steps; Seconds = seconds; GatePassed = gatePassed; OpenFiles = openFiles; ActiveFile = activeFile;
        AnswerDrafts = answerDrafts ?? []; RevealedKeys = revealedKeys ?? []; Reading = reading ?? []; HelpSessions = helpSessions ?? [];
        KickoffClosed = kickoffClosed; UpdatedAt = updatedAt ?? DateTimeOffset.UtcNow;
    }

    [JsonConstructor] internal CodebaseResume() { }
}

/// A kept practice as the start sheet and History offer it: its directory, the attempt and how to open it again.
public sealed record CodebaseKept(SessionHistoryEntry Entry, CodebaseResume Resume, CodebaseAttempt Attempt)
{
    public SessionDirectory Directory => new(Entry.Directory);
    public CodebaseFormat Format => Attempt.Format;
    public CodeLanguage Language => Attempt.Language;
    public DateTimeOffset StartedAt => Entry.Record.StartedAt;
}

public sealed partial record SessionStore
{
    /// Keeps a Codebase practice to resume, as it is now: the first time (`into` null) a session directory with the practice's
    /// record, then the same one again. `codebase.json` and the work log are written first and `resume.json` last, so a crash
    /// between leaves the one before. No `practice.json`: the attempt counts for nothing until it is finished.
    public SessionDirectory KeepCodebasePractice(
        CodebaseAttempt attempt, CodebaseResume resume, CodebaseQuestion question, DateTimeOffset startedAt, string? candidateName,
        OpenGrindSettings settings, SessionDirectory? into = null)
    {
        if (into is { } kept)
        {
            kept.WriteCodebase(attempt);
            kept.WriteResume(resume);
            return kept;
        }
        var record = SessionRecord.Practice(startedAt, question.Dossier, false, attempt.Language, CodebaseMinutes, candidateName, settings);
        record.CodebaseFormat = attempt.Format;
        var directory = Create(record);
        try
        {
            directory.WriteCodebase(attempt);
            directory.WriteResume(resume);
        }
        catch
        {
            try { System.IO.Directory.Delete(directory.Url, recursive: true); } catch { }
            throw;
        }
        return directory;
    }

    /// The newest kept practice on a question (the attempt's own question id), with its attempt; null when there is none, or its files
    /// can't be read.
    public CodebaseKept? KeptCodebasePractice(string question, List<SessionHistoryEntry>? @in = null) =>
        KeptCodebasePractices(question, @in).FirstOrDefault();

    /// Every kept practice on a question, newest first: Start fresh throws them all away.
    public List<CodebaseKept> KeptCodebasePractices(string question, List<SessionHistoryEntry>? @in = null) =>
        (@in ?? History()).Select(Kept).OfType<CodebaseKept>().Where(k => k.Attempt.Question == question).ToList();

    /// A History entry as a kept practice; null when it isn't one, or its attempt can't be read.
    public static CodebaseKept? Kept(SessionHistoryEntry entry)
    {
        if (entry.Kept is not { } resume || new SessionDirectory(entry.Directory).ReadCodebase() is not { } attempt) return null;
        return new CodebaseKept(entry, resume, attempt);
    }

    /// Saves a Codebase practice attempt to History; `attempt.Format` becomes `attempt.format` in user.db. A practice that was kept
    /// (`kept`) is finished where it was kept: its record stays, and `resume.json` goes once `practice.json` is written.
    public SessionDirectory SaveCodebasePractice(
        CodebaseAttempt attempt, CodebaseQuestion question, DateTimeOffset startedAt, DateTimeOffset? endedAt, string? candidateName,
        OpenGrindSettings settings, bool interview = false, List<string>? helpSessions = null, AssessmentRunMark? run = null,
        SessionDirectory? kept = null)
    {
        var outcome = Outcome(attempt, question, endedAt ?? DateTimeOffset.UtcNow);
        if (interview) outcome.CodebaseInterview = true;
        // Help joined: a pass is "Solved with help", and History lists each help session.
        if (helpSessions is { Count: > 0 }) outcome.HelpSessions = helpSessions;
        if (kept is not null)
        {
            kept.WriteCodebase(attempt);
            kept.WriteProject(attempt.Project);
            if (question.Start.GetValueOrDefault(attempt.Language) is { } start) kept.WriteStart(start);
            kept.WritePractice(outcome);
            try { File.Delete(kept.ResumeURL); } catch { }
            return kept;
        }
        var record = SessionRecord.Practice(startedAt, question.Dossier, false, attempt.Language, CodebaseMinutes, candidateName, settings);
        record.CodebaseFormat = attempt.Format;
        record.Run = run;
        var directory = SavePractice(record, outcome, project: attempt.Project, start: question.Start.GetValueOrDefault(attempt.Language));
        try
        {
            directory.WriteCodebase(attempt);
        }
        catch
        {
            try { System.IO.Directory.Delete(directory.Url, recursive: true); } catch { }
            throw;
        }
        return directory;
    }

    /// A Codebase round is an hour; practice has no clock, so this is only the record's target.
    public const double CodebaseMinutes = 60.0;

    /// The attempt as History reads every practice. Only the judge's verdict counts: Finish's, when it covered every phase the
    /// format runs, or an assessment's Submit. A run of the round judges no hidden test, so it never counts. Without the hidden
    /// tests nothing counts.
    public static PracticeOutcome Outcome(CodebaseAttempt attempt, CodebaseQuestion question, DateTimeOffset endedAt)
    {
        var runsAll = question.PhasesFor(attempt.Format).Where(p => p.Kind.HasTests).Select(p => p.Id).ToHashSet();
        var lastCoveredAll = attempt.Verdict is { } verdict && verdict.Phases.Select(p => p.Stage).ToHashSet().SetEquals(runsAll);
        PracticeRunTally? lastRun = attempt.Verdict is { } run && lastCoveredAll && !question.TestsMissing && !attempt.Format.Submits
            ? new PracticeRunTally(run.Result, run.At) : null;
        var outcome = new PracticeOutcome(
            DateTimeOffset.FromUnixTimeSeconds((long)Math.Round(endedAt.ToUnixTimeMilliseconds() / 1000.0, MidpointRounding.AwayFromZero)),
            attempt.Seconds, false, CodebaseMinutes, lastRun,
            question.TestsMissing ? null : attempt.Submission is { } submission ? new PracticeRunTally(submission.Result, submission.At) : null,
            attempt.Log.Count(l => l.Action is CodebaseAction.Run), attempt.Submission is null ? 0 : 1,
            attempt.Project.Files.GetValueOrDefault(attempt.Project.Entry) ?? "", [], false, null, null);
        outcome.CodebaseFormat = attempt.Format;
        outcome.PhasesPassed = attempt.PhasesPassed;
        return outcome;
    }
}

public sealed partial class ChatModelFactory
{
    /// The assistant's models for a With AI format: the assistant role's fast model, and where the format allows
    /// a strong one, the thinker's. Null for On your own, which never reaches a model. Throws when a key, address or model is
    /// missing, or the plan names no assistant.
    public CodebaseAssistantModels? MakeCodebaseAssistant(CodebaseFormat format)
    {
        if (format.Assistant is not { } rights) return null;
        var fastChoice = Settings.Models.Assistant;
        var fast = new CodebaseAssistantModels.Choice(MakeModel(ModelRole.Assistant), fastChoice.Model, fastChoice.Effort);
        if (!rights.StrongOnRequest) return new CodebaseAssistantModels(fast);
        var strongChoice = Settings.Models.Thinker;
        var strong = new CodebaseAssistantModels.Choice(MakeModel(ModelRole.Thinker), strongChoice.Model, strongChoice.Effort);
        return new CodebaseAssistantModels(fast, strong);
    }
}
