using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// Which problem a session was about.
public sealed record SessionProblem
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    [JsonRequired] public Difficulty Difficulty { get; set; }
    /// Coding, system design or Build; files from before there were two read as coding.
    public SessionFormat? Format { get; set; }
    /// A system design round other than HLD; null for HLD and for every other format.
    public DesignRound? Round { get; set; }

    public SessionProblem(string id, string title, Difficulty difficulty, SessionFormat? format = null, DesignRound? round = null)
    {
        Id = id; Title = title; Difficulty = difficulty; Format = format; Round = round;
    }

    public SessionProblem(ProblemDossier dossier)
        : this(dossier.Id, dossier.Title, dossier.Difficulty, dossier.Format == SessionFormat.Coding ? null : dossier.Format,
               dossier.IsDesign && dossier.DesignRound != DesignRound.Hld ? dossier.DesignRound : null) { }

    [JsonConstructor] internal SessionProblem() { }

    [JsonIgnore] public SessionFormat SessionFormat => Format ?? SessionFormat.Coding;
    [JsonIgnore] public DesignRound DesignRound => Round ?? DesignRound.Hld;
}

/// `config.json`: how the interview was set up. Written when it starts, never changed.
public sealed partial record SessionRecord
{
    /// The format this build writes.
    public const int CurrentFormat = 1;

    [JsonRequired] public int Format { get; set; }
    /// An interview, or practice with no AI (`SessionStore.SavePractice`). Files from before practice existed read as interviews (the
    /// backfill).
    [JsonRequired] public SessionKind Kind { get; set; } = SessionKind.Interview;
    /// How a Build attempt was run. Null for every other session.
    public BuildFormat? BuildFormat { get; set; }
    /// How a Codebase attempt was run. Null for every other session.
    public CodebaseFormat? CodebaseFormat { get; set; }
    /// How a Learn lesson was taught. Null for every other session, and for a lesson from before there were two styles (read as Socratic).
    public TeachingStyle? Teaching { get; set; }
    [JsonRequired, JsonConverter(typeof(SwiftUUID))] public Guid SessionID { get; set; }
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset StartedAt { get; set; }
    [JsonRequired] public SessionProblem Problem { get; set; } = null!;
    /// Started with "Random interview": the problem's identity was hidden until the report.
    [JsonRequired] public bool IsRandom { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public double DurationMinutes { get; set; }
    [JsonRequired] public Strictness Strictness { get; set; }
    [JsonRequired] public IOMode Mode { get; set; }
    [JsonRequired] public string InterviewerName { get; set; } = "";
    public string? CandidateName { get; set; }
    /// The settings in force (model ids and efforts, provider, voice, turn-taking). Holds no secrets: keys live in the credential store.
    [JsonRequired] public OpenGrindSettings Settings { get; set; } = null!;
    /// The TTS engine and voice actually used ("pocket/alba"), which differs from the settings when the requested engine wasn't
    /// available. Null in text mode.
    public string? VoiceUsed { get; set; }
    /// The online assessment this attempt was a part of; null for every other session (`AssessmentRunMark`).
    public AssessmentRunMark? Run { get; set; }

    public SessionRecord(
        Guid sessionID, DateTimeOffset startedAt, SessionProblem problem, bool isRandom, CodeLanguage language,
        double durationMinutes, Strictness strictness, IOMode mode, string interviewerName, string? candidateName,
        OpenGrindSettings settings, string? voiceUsed)
    {
        Format = CurrentFormat;
        SessionID = sessionID; StartedAt = startedAt; Problem = problem; IsRandom = isRandom;
        Language = language; DurationMinutes = durationMinutes; Strictness = strictness; Mode = mode;
        InterviewerName = interviewerName; CandidateName = candidateName; Settings = settings;
        VoiceUsed = voiceUsed;
    }

    [JsonConstructor] internal SessionRecord() { }
}

/// Passed and total tests in a run.
public sealed record TestTally
{
    [JsonRequired] public int Passed { get; set; }
    [JsonRequired] public int Total { get; set; }
    [JsonRequired] public RunResult.StatusType Status { get; set; }

    public TestTally(RunResult result)
    {
        Passed = result.PassedCount;
        Total = result.TestedCases.Count;
        Status = result.Status;
    }

    [JsonConstructor] internal TestTally() { }
}

/// `outcome.json`: how the interview ended. Written as "report pending" before the report call and again once the report is in; a
/// session directory without one was interrupted (the app quit or crashed mid-interview).
public sealed partial record SessionOutcome
{
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset EndedAt { get; set; }
    public EndReason? EndReason { get; set; }
    /// Interview time actually used, pauses excluded.
    [JsonRequired] public double Elapsed { get; set; }
    /// The last phase reached before the end.
    [JsonRequired] public Phase LastPhase { get; set; }
    /// The report's overall signal; null without a report.
    public Report.HireSignal? Overall { get; set; }
    /// Why there is no report, when one was wanted.
    public string? ReportError { get; set; }
    /// The report model's failure, sorted, when that is why there is no report: the report screen's failure card reads it. Null for
    /// older sessions and other causes.
    /// (`ReportFailure` itself is in `SessionOutcomeExtensions`: a `ModelFailure` is an `Exception` here, which JSON must not see.)
    [JsonInclude, JsonPropertyName("reportFailure")] internal ModelFailureFields? ReportFailureFields { get; set; }
    /// The candidate's last test run, if any.
    public TestTally? LastRun { get; set; }
    [JsonRequired] public CostSummary Cost { get; set; } = CostSummary.Empty;
    [JsonRequired] public LatencySummary Latency { get; set; } = LatencySummary.Empty;
    /// The editor's language at the end, when the candidate switched it during the interview (`SessionRecord.Language` is the one it
    /// started in); null when it never changed.
    public CodeLanguage? FinalLanguage { get; set; }
    /// Learn: the pattern its summary named, for History's row; null without a summary (and for an interview, which has `Overall`
    /// instead). A Learn session never has a hire signal.
    public string? Pattern { get; set; }

    public SessionOutcome(
        DateTimeOffset endedAt, EndReason? endReason, double elapsed, Phase lastPhase, Report.HireSignal? overall,
        string? reportError, TestTally? lastRun, CostSummary cost, LatencySummary latency,
        CodeLanguage? finalLanguage = null)
    {
        EndedAt = endedAt; EndReason = endReason; Elapsed = elapsed; LastPhase = lastPhase;
        Overall = overall; ReportError = reportError; LastRun = lastRun; Cost = cost;
        Latency = latency; FinalLanguage = finalLanguage;
    }

    [JsonConstructor] internal SessionOutcome() { }
}

public static class SessionOutcomeExtensions
{
    extension(SessionOutcome outcome)
    {
        /// The report model's failure, sorted, when that is why there is no report.
        public ModelFailure? ReportFailure
        {
            get => outcome.ReportFailureFields?.ToFailure();
            set => outcome.ReportFailureFields = ModelFailureFields.Of(value);
        }
    }
}

/// One row of the History list.
public sealed partial record SessionHistoryEntry
{
    /// The directory name, e.g. `2026-10-29-1830-trapping-rain-water-3fa2c1`.
    public string Id { get; set; }
    public string Directory { get; set; }
    public SessionRecord Record { get; set; }
    /// Null if the interview never finished saving, and for practice.
    public SessionOutcome? Outcome { get; set; }
    /// A practice attempt's `practice.json`; null for an interview.
    public PracticeOutcome? Practice { get; set; }
    /// A Codebase practice kept to resume (`resume.json`), until it is finished or thrown away. Null for every other session.
    public CodebaseResume? Kept { get; set; }

    public SessionHistoryEntry(
        string id, string directory, SessionRecord record, SessionOutcome? outcome = null, PracticeOutcome? practice = null, CodebaseResume? kept = null)
    {
        Id = id; Directory = directory; Record = record; Outcome = outcome; Practice = practice; Kept = kept;
    }

    public SessionProblem Problem => Record.Problem;
    public DateTimeOffset Date => Record.StartedAt;
    /// Time actually used; null if unknown (interrupted).
    public double? Duration => Outcome?.Elapsed ?? Practice?.TimeTaken;
    public Report.HireSignal? Overall => Outcome?.Overall;
    /// A finished interview or a saved practice attempt.
    public bool IsComplete => Outcome is not null || Practice is not null;
    /// The language the session ended in: the one it started in unless the editor was switched.
    public CodeLanguage Language => Practice?.FinalLanguage ?? Outcome?.FinalLanguage ?? Record.Language;
    /// The editor was switched to another language at least once.
    public bool SwitchedLanguage =>
        Practice?.LanguageSwitches is { Count: > 0 } || (Outcome?.FinalLanguage is { } final && final != Record.Language);
}

/// Everything saved for one session.
public sealed record SavedSession
{
    public SessionHistoryEntry Entry { get; set; }
    public List<TranscriptEntry> Transcript { get; set; }
    /// Editor snapshots in time order, read from `code/`. Times are whole seconds (the file names).
    public List<CodeSnapshot> CodeSnapshots { get; set; }
    public Notebook? Notebook { get; set; }
    public Report? Report { get; set; }
    /// Learn's summary (`summary.json`), in place of a report.
    public LearnSummary? Summary { get; set; }
    /// What the report is written from, for regenerating it later.
    public ReportInput? ReportInput { get; set; }

    public SavedSession(
        SessionHistoryEntry entry, List<TranscriptEntry> transcript, List<CodeSnapshot> codeSnapshots, Notebook? notebook, Report? report,
        LearnSummary? summary = null, ReportInput? reportInput = null)
    {
        Entry = entry; Transcript = transcript; CodeSnapshots = codeSnapshots; Notebook = notebook; Report = report;
        Summary = summary; ReportInput = reportInput;
    }

    public SessionDirectory Directory => new(Entry.Directory);

    /// The session log, parsed. Lines that don't decode (a newer build's event kinds, a line cut short by a crash) are skipped.
    public List<SessionEvent> Events()
    {
        var text = File.ReadAllText(Directory.EventsURL);
        var events = new List<SessionEvent>();
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                if (JsonSerializer.Deserialize(line, CoreJson.Default.SessionEvent) is { } e) events.Add(e);
            }
            catch { }
        }
        return events;
    }
}

/// One session's directory and the files in it (docs/mac/architecture.md § Persistence):
///
/// ```
/// config.json        SessionRecord, at start
/// events.jsonl       the engine's session log, as it happens
/// transcript.json    [TranscriptEntry], at the end
/// code/<t>.<ext>     editor snapshots, t = seconds into the interview, ext the language's
/// drafts/solution.<ext>  the code of each language left behind when the editor was switched
/// notebook.json      the thinker's last notebook
/// report-input.json  ReportInput, so the report can be regenerated
/// report.json        Report
/// summary.json       LearnSummary, in place of report.json for a Learn session
/// outcome.json       SessionOutcome, written as "report pending" before the report call and again at the end
/// board.excalidraw   the whiteboard's scene, after each settled change (absent if never drawn on)
/// board.png          its last picture; removed when the board is cleared
/// boards/<phase>.png a Learn session's board as it stood at the end of each phase; empty when it was cleared
/// ```
public sealed partial record SessionDirectory(string Url)
{
    public string Id => Path.GetFileName(Url.TrimEnd(Path.DirectorySeparatorChar, '/'));
    public string ConfigURL => File("config.json");
    public string EventsURL => File("events.jsonl");
    public string TranscriptURL => File("transcript.json");
    public string CodeDirectory => Path.Combine(Url, "code");
    /// The drafts of languages not in use at the end (an interview or attempt whose editor was switched); absent otherwise.
    public string DraftsDirectory => Path.Combine(Url, "drafts");
    public string NotebookURL => File("notebook.json");
    public string ReportInputURL => File("report-input.json");
    public string ReportURL => File("report.json");
    public string SummaryURL => File("summary.json");
    public string OutcomeURL => File("outcome.json");
    /// The whiteboard as Excalidraw left it (scene JSON), and its last picture.
    public string BoardSceneURL => File("board.excalidraw");
    public string BoardImageURL => File("board.png");
    /// A Learn session's board at the end of each of its phases, for the summary's steps.
    public string StageBoardsDirectory => Path.Combine(Url, "boards");

    private string File(string name) => Path.Combine(Url, name);

    // MARK: Writing

    public void WriteRecord(SessionRecord record) => SessionJSON.Write(record, ConfigURL, SessionJson.Default.SessionRecord);
    public void WriteTranscript(List<TranscriptEntry> transcript) => SessionJSON.Write(transcript, TranscriptURL, SessionJson.Default.ListTranscriptEntry);
    public void WriteNotebook(Notebook notebook) => SessionJSON.Write(notebook, NotebookURL, CoreJson.Default.Notebook);
    public void WriteReportInput(ReportInput input) => SessionJSON.Write(input, ReportInputURL, CoreJson.Default.ReportInput);
    public void WriteReport(Report report) => SessionJSON.Write(report, ReportURL, CoreJson.Default.Report);
    public void WriteSummary(LearnSummary summary) => SessionJSON.Write(summary, SummaryURL, CoreJson.Default.LearnSummary);
    public void WriteOutcome(SessionOutcome outcome) => SessionJSON.Write(outcome, OutcomeURL, SessionJson.Default.SessionOutcome);

    /// Keeps the board's picture as the one `phase` ends with: each settled picture replaces the last in that phase, and a cleared
    /// board leaves an empty file, so the step reads as cleared rather than as the step before it.
    public void WriteStageBoard(BoardSnapshot picture, Phase phase)
    {
        System.IO.Directory.CreateDirectory(StageBoardsDirectory);
        var png = picture.IsEmpty ? [] : picture.Png;
        AtomicFile.Write(Path.Combine(StageBoardsDirectory, $"{RawEnum.Of(phase)}.png"), png);
    }

    /// Keeps the board's picture as the one a walkthrough's lesson step `number` (from 1) ends with, as `WriteStageBoard` does for a
    /// phase: `step-N.png` beside the phases' pictures. A step's picture is the last board that held anything during the step: a
    /// teacher who clears the board at the step's end, before the next step opens, leaves it be. An empty picture is kept only when
    /// the board was clear for the whole step.
    public void WriteStepBoard(BoardSnapshot picture, int step)
    {
        System.IO.Directory.CreateDirectory(StageBoardsDirectory);
        var file = Path.Combine(StageBoardsDirectory, $"step-{step}.png");
        if (picture.IsEmpty && System.IO.File.Exists(file) && new FileInfo(file).Length > 0) return;
        AtomicFile.Write(file, picture.IsEmpty ? [] : picture.Png);
    }

    /// The pictures `WriteStageBoard` kept, by phase; an empty one is a cleared board. None for a session saved before them.
    public Dictionary<Phase, byte[]> ReadStageBoards()
    {
        var output = new Dictionary<Phase, byte[]>();
        foreach (var phase in RawEnum.AllCases<Phase>())
        {
            try { output[phase] = System.IO.File.ReadAllBytes(Path.Combine(StageBoardsDirectory, $"{RawEnum.Of(phase)}.png")); }
            catch { }
        }
        return output;
    }

    /// The report input with its whiteboard's picture read back from `board.png` (the JSON keeps only the facts); without the file the
    /// report goes without the picture.
    internal ReportInput ReadReportInput()
    {
        var input = SessionJSON.Read(ReportInputURL, CoreJson.Default.ReportInput);
        if (input.Board is not null)
        {
            try { input.Board.Png = System.IO.File.ReadAllBytes(BoardImageURL); }
            catch { }
        }
        return input;
    }

    /// Saves the whiteboard: the scene always, the picture unless the board is empty (then a picture from before is removed, so
    /// nothing shows a board the candidate cleared).
    public void WriteBoard(string scene, BoardSnapshot picture)
    {
        AtomicFile.Write(BoardSceneURL, System.Text.Encoding.UTF8.GetBytes(scene));
        if (picture.IsEmpty || picture.Png.Length == 0)
        {
            if (System.IO.File.Exists(BoardImageURL)) System.IO.File.Delete(BoardImageURL);
        }
        else
        {
            AtomicFile.Write(BoardImageURL, picture.Png);
        }
    }

    /// Writes each snapshot as `code/<t>.<ext>`, `t` the whole seconds into the interview, zero-padded so the files sort in time
    /// order. Snapshots in the same second get `-1`, `-2`. The extension is the snapshot's own language, `language` (the
    /// interview's) when it has none.
    public void WriteCode(List<CodeSnapshot> snapshots, CodeLanguage language)
    {
        if (snapshots.Count == 0) return;
        System.IO.Directory.CreateDirectory(CodeDirectory);
        var used = new HashSet<string>();
        foreach (var snapshot in snapshots)
        {
            var @base = ((int)Math.Floor(Math.Max(0, snapshot.At))).ToString("D4", CultureInfo.InvariantCulture);
            var name = @base;
            var counter = 1;
            while (used.Contains(name))
            {
                name = $"{@base}-{counter}";
                counter += 1;
            }
            used.Add(name);
            var ext = FileExtension(snapshot.LanguageStartingWith(language));
            AtomicFile.Write(Path.Combine(CodeDirectory, $"{name}.{ext}"), System.Text.Encoding.UTF8.GetBytes(snapshot.Code));
        }
    }

    /// Writes each draft as `drafts/solution.<ext>` (nothing when there are none).
    public void WriteDrafts(List<CodeDraft> drafts)
    {
        if (drafts.Count == 0) return;
        System.IO.Directory.CreateDirectory(DraftsDirectory);
        foreach (var draft in drafts)
        {
            AtomicFile.Write(Path.Combine(DraftsDirectory, $"solution.{FileExtension(draft.Language)}"), System.Text.Encoding.UTF8.GetBytes(draft.Code));
        }
    }

    /// The drafts saved by `WriteDrafts`, in `CodeLanguage` order.
    public List<CodeDraft> ReadDrafts()
    {
        var drafts = new List<CodeDraft>();
        foreach (var language in RawEnum.AllCases<CodeLanguage>())
        {
            try { drafts.Add(new CodeDraft(language, System.IO.File.ReadAllText(Path.Combine(DraftsDirectory, $"solution.{FileExtension(language)}")))); }
            catch { }
        }
        return drafts;
    }

    /// The language a file extension names; null for one this build doesn't write.
    public static CodeLanguage? LanguageForExtension(string ext)
    {
        foreach (var language in RawEnum.AllCases<CodeLanguage>()) if (FileExtension(language) == ext) return language;
        return null;
    }

    public static string FileExtension(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "py",
        CodeLanguage.Cpp => "cpp",
        CodeLanguage.Java => "java",
        CodeLanguage.JavaScript => "js",
        _ => "sql",
    };

    // MARK: Reading

    /// The snapshots in `code/`, each with the language its extension names when that isn't `interviewLanguage` (null otherwise, as
    /// `CodeSnapshot.Language` means).
    internal List<CodeSnapshot> ReadCode(CodeLanguage? interviewLanguage = null)
    {
        string[] files;
        try { files = System.IO.Directory.GetFiles(CodeDirectory); }
        catch { return []; }
        var found = new List<(string Key, CodeSnapshot Snapshot)>();
        foreach (var file in files)
        {
            var stem = Path.GetFileNameWithoutExtension(file);
            var first = stem.Split('-')[0];
            if (!double.TryParse(first, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds)) continue;
            string code;
            try { code = System.IO.File.ReadAllText(file); }
            catch { continue; }
            var language = LanguageForExtension(Path.GetExtension(file).TrimStart('.'));
            found.Add((stem, new CodeSnapshot(seconds, code, language == interviewLanguage ? null : language)));
        }
        return found
            .OrderBy(f => f.Snapshot.At).ThenBy(f => f.Key.Length).ThenBy(f => f.Key, StringComparer.Ordinal)
            .Select(f => f.Snapshot).ToList();
    }
}

public abstract class SessionStoreError : Exception
{
    private SessionStoreError(string message) : base(message) { }

    public sealed class NotFound(string id) : SessionStoreError($"No saved session \"{id}\".")
    {
        public string Id { get; } = id;
    }

    public sealed class Unreadable(string id, string reason) : SessionStoreError($"The session \"{id}\" couldn't be read: {reason}")
    {
        public string Id { get; } = id;
        public string Reason { get; } = reason;
    }
}

/// Saved interviews: one directory each under the data root's `sessions/`, named `<yyyy-MM-dd-HHmm>-<problem>-<shortid>` so they sort
/// by date in a file browser and say what they were. Stateless, like `ProblemLibrary`: every call reads the disk.
public sealed partial record SessionStore
{
    public string Root { get; }

    public SessionStore(string root)
    {
        Root = root;
    }

    public SessionStore(OpenGrindPaths? paths = null)
    {
        Root = (paths ?? OpenGrindPaths.Standard).Sessions;
    }

    /// Creates the directory for a new session and writes `config.json`.
    public SessionDirectory Create(SessionRecord record)
    {
        System.IO.Directory.CreateDirectory(Root);
        var hex = record.SessionID.ToString("N").ToLowerInvariant();
        // Six hex characters keep names short; a longer suffix only if that ever collides.
        foreach (var length in new[] { 6, 10, 32 })
        {
            var name = DirectoryName(record.StartedAt, record.Problem.Id, hex[..length]);
            var url = Path.Combine(Root, name);
            if (System.IO.Directory.Exists(url) || File.Exists(url)) continue;
            System.IO.Directory.CreateDirectory(url);
            var directory = new SessionDirectory(url);
            directory.WriteRecord(record);
            return directory;
        }
        throw new IOException("The session's folder already exists.");
    }

    /// `2026-10-29-1830-trapping-rain-water-3fa2c1`, in the computer's time zone (it is read by people).
    public static string DirectoryName(DateTimeOffset date, string problemID, string shortID, TimeZoneInfo? timeZone = null)
    {
        var local = TimeZoneInfo.ConvertTime(date, timeZone ?? TimeZoneInfo.Local);
        return $"{local.ToString("yyyy-MM-dd-HHmm", CultureInfo.InvariantCulture)}-{problemID}-{shortID}";
    }

    /// Every saved session, newest first. Directories without a readable `config.json` are skipped so one damaged session doesn't
    /// hide the rest.
    public List<SessionHistoryEntry> History()
    {
        string[] directories;
        try { directories = System.IO.Directory.GetFileSystemEntries(Root); }
        catch { return []; }
        var entries = new List<SessionHistoryEntry>();
        foreach (var url in directories)
        {
            if (Path.GetFileName(url).StartsWith('.')) continue;
            try { entries.Add(Entry(url)); }
            catch { }
        }
        return entries
            .OrderByDescending(e => e.Record.StartedAt).ThenByDescending(e => e.Id, StringComparer.Ordinal)
            .ToList();
    }

    /// Problems with at least one finished session, for the library's practiced filter. Practice attempts count: the filter answers
    /// "have I seen this problem?", and practising it (hints, perhaps the solution) spoils it for a mock interview as much as an
    /// interview.
    public HashSet<string> PracticedProblemIDs() => History().Where(e => e.IsComplete).Select(e => e.Problem.Id).ToHashSet();

    /// Everything saved for one session.
    public SavedSession Load(string id)
    {
        var url = DirectoryURL(id);
        var entry = Entry(url);
        var directory = new SessionDirectory(url);
        return new SavedSession(
            entry,
            Try(() => SessionJSON.Read(directory.TranscriptURL, SessionJson.Default.ListTranscriptEntry)) ?? [],
            directory.ReadCode(entry.Record.Language),
            Try(() => SessionJSON.Read(directory.NotebookURL, CoreJson.Default.Notebook)),
            Try(() => SessionJSON.Read(directory.ReportURL, CoreJson.Default.Report)),
            entry.IsLearn ? Try(() => SessionJSON.Read(directory.SummaryURL, CoreJson.Default.LearnSummary)) : null,
            Try(() => directory.ReadReportInput()));
    }

    /// Removes a session directory and everything in it.
    public void Delete(string id) => System.IO.Directory.Delete(DirectoryURL(id), recursive: true);

    private string DirectoryURL(string id)
    {
        // A plain child name only: no separators, no "..".
        if (id.Length == 0 || id.Contains('/') || id.Contains('\\') || id.StartsWith('.')) throw new SessionStoreError.NotFound(id);
        var url = Path.Combine(Root, id);
        if (!System.IO.Directory.Exists(url)) throw new SessionStoreError.NotFound(id);
        return url;
    }

    private static SessionHistoryEntry Entry(string url)
    {
        var directory = new SessionDirectory(url);
        SessionRecord record;
        try
        {
            record = SessionJSON.Read<SessionRecord>(directory.ConfigURL);
        }
        catch (Exception error)
        {
            throw new SessionStoreError.Unreadable(directory.Id, error.Message);
        }
        var outcome = Try(() => SessionJSON.Read<SessionOutcome>(directory.OutcomeURL));
        var practice = record.Kind == SessionKind.Practice ? directory.ReadPractice() : null;
        // Only a practice not yet finished can be kept: a `resume.json` left beside a `practice.json` is the end of a Finish cut short.
        var kept = record.Kind == SessionKind.Practice && practice is null ? directory.ReadResume() : null;
        return new SessionHistoryEntry(directory.Id, url, record, outcome, practice, kept);
    }

    private static T? Try<T>(Func<T?> read) where T : class
    {
        try { return read(); }
        catch { return null; }
    }
}

/// JSON files in a session directory: pretty-printed with sorted keys (readable, stable diffs), ISO 8601 dates, written atomically.
internal static class SessionJSON
{
    public static void Write<T>(T value, string path, JsonTypeInfo<T> type) => AtomicFile.Write(path, Encode(value, type));

    public static T Read<T>(string path, JsonTypeInfo<T> type) => Decode(File.ReadAllBytes(path), type);

    public static T Read<T>(string path) where T : IBackfilled<T> => Decode<T>(File.ReadAllBytes(path));

    public static byte[] Encode<T>(T value, JsonTypeInfo<T> type) => SwiftJSON.PrettySorted(JsonSerializer.SerializeToUtf8Bytes(value, type));

    public static T Decode<T>(byte[] data, JsonTypeInfo<T> type) =>
        JsonSerializer.Deserialize(data, type) ?? throw new JsonException("The file holds null.");

    /// A file an older build wrote may lack keys this build added; they are filled in first.
    public static T Decode<T>(byte[] data) where T : IBackfilled<T> => Backfill.Decode<T>(data);
}
