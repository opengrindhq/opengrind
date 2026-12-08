using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A snapshot of the editor at a moment in the interview.
public sealed record CodeSnapshot
{
    /// Seconds since the interview started.
    [JsonRequired] public double At { get; set; }
    [JsonRequired] public string Code { get; set; } = "";
    /// The editor's language when it isn't the one the interview started in; null means the interview's own language
    /// (`InterviewConfig.Language`), as in every file from before the language could change.
    public CodeLanguage? Language { get; set; }

    public CodeSnapshot(double at, string code, CodeLanguage? language = null)
    {
        At = at; Code = code; Language = language;
    }

    [JsonConstructor] internal CodeSnapshot() { }

    /// The snapshot's language, for an interview that started in `initial`.
    public CodeLanguage LanguageStartingWith(CodeLanguage initial) => Language ?? initial;
}

/// When a phase began.
public sealed record PhaseMark
{
    [JsonRequired] public Phase Phase { get; set; }
    /// Seconds since the interview started.
    [JsonRequired] public double At { get; set; }

    public PhaseMark(Phase phase, double at) { Phase = phase; At = at; }

    [JsonConstructor] internal PhaseMark() { }
}

/// One step's lines of a lesson's notes column: its number (from 1) and title in a walkthrough, null in a lesson without steps.
public sealed record LessonNotes
{
    public int? Step { get; set; }
    public string? Title { get; set; }
    [JsonRequired] public List<string> Lines { get; set; }

    public LessonNotes(int? step, string? title, List<string> lines) { Step = step; Title = title; Lines = lines; }

    [JsonConstructor] internal LessonNotes() { Lines = []; }
}

/// Everything the report is written from. `InterviewEngine.ReportInput()` builds one.
public sealed record ReportInput
{
    [JsonRequired] public InterviewConfig Config { get; set; }
    [JsonRequired] public List<TranscriptEntry> Transcript { get; set; }
    [JsonRequired] public List<CodeSnapshot> CodeTimeline { get; set; }
    [JsonRequired] public List<TestRunRecord> TestRuns { get; set; }
    /// Observations the thinker made during the interview, in order.
    [JsonRequired] public List<Notebook.EvidenceNote> Evidence { get; set; }
    public Notebook? FinalNotebook { get; set; }
    [JsonRequired] public List<PhaseMark> PhaseTimeline { get; set; }
    [JsonRequired] public int HintLevelGiven { get; set; }
    public EndReason? EndReason { get; set; }
    /// Interview time actually used, in seconds.
    [JsonRequired] public double Elapsed { get; set; }
    /// The editor's language changes, in order; null when there were none (and in every file from before the language could
    /// change). `Config.Language` stays the starting language.
    public List<LanguageSwitch>? LanguageSwitches { get; set; }
    /// The whiteboard as the candidate left it; null when nothing was left on it (and in every file from before the board). Its
    /// picture is `board.png`, not part of this file.
    public BoardPicture? Board { get; set; }
    /// The quiet checks of an interview in coding, SQL or a staged Build round, the final one last. Null when
    /// there were none to make: checks off, no runner, Learn, system design, a classic Build round, and every file from before them.
    /// Empty: checks were on and none ran.
    public List<QuietCheck>? QuietChecks { get; set; }
    /// A lesson's notes column: the lines the board's notes held, grouped by the step they went up in. Null when none went up,
    /// outside Learn, and in every file from before the column.
    public List<LessonNotes>? LessonNotes { get; set; }

    public ReportInput(
        InterviewConfig config, List<TranscriptEntry> transcript, List<CodeSnapshot> codeTimeline, List<TestRunRecord> testRuns,
        List<Notebook.EvidenceNote> evidence, Notebook? finalNotebook, List<PhaseMark> phaseTimeline, int hintLevelGiven,
        EndReason? endReason, double elapsed, List<LanguageSwitch>? languageSwitches = null, BoardPicture? board = null,
        List<QuietCheck>? quietChecks = null, List<LessonNotes>? lessonNotes = null)
    {
        Board = board;
        QuietChecks = quietChecks;
        LessonNotes = lessonNotes;
        Config = config; Transcript = transcript; CodeTimeline = codeTimeline; TestRuns = testRuns;
        Evidence = evidence; FinalNotebook = finalNotebook; PhaseTimeline = phaseTimeline;
        HintLevelGiven = hintLevelGiven; EndReason = endReason; Elapsed = elapsed;
        LanguageSwitches = languageSwitches is { Count: > 0 } ? languageSwitches : null;
    }

    [JsonConstructor] internal ReportInput() { Config = null!; Transcript = []; CodeTimeline = []; TestRuns = []; Evidence = []; PhaseTimeline = []; }

    /// The language in use at the end: the final code's.
    [JsonIgnore] public CodeLanguage FinalLanguage => (LanguageSwitches ?? []).FinalLanguage(Config.Language);

    /// The code each language other than the final one was left with: its last snapshot. The final language's code is the
    /// timeline's last snapshot.
    [JsonIgnore]
    public List<CodeDraft> OtherDrafts
    {
        get
        {
            var latest = new Dictionary<CodeLanguage, string>();
            var order = new List<CodeLanguage>();
            foreach (var s in CodeTimeline)
            {
                var language = s.LanguageStartingWith(Config.Language);
                if (!latest.ContainsKey(language)) order.Add(language);
                latest[language] = s.Code;
            }
            var drafts = new List<CodeDraft>();
            foreach (var language in order.Where(l => l != FinalLanguage))
            {
                if (latest.TryGetValue(language, out var code) && code.Trimmed.Length > 0) drafts.Add(new CodeDraft(language, code));
            }
            return drafts;
        }
    }
}

/// Builds the report request for Claude Opus 5.5 and decodes the answer.
///
/// The report runs once, after the interview, so it uses the strongest model with adaptive thinking at high effort: latency doesn't
/// matter here and calibration does.
public sealed record ReportGenerator
{
    public string Model { get; set; }
    public int MaxTokens { get; set; }
    public Effort Effort { get; set; }
    public ThinkingMode Thinking { get; set; }
    public string SystemTemplate { get; }
    /// For a system design session, unless a test gave its own template.
    private readonly string? designTemplate;
    private readonly string? buildTemplate;

    /// The output limit for thinking and the report together. Opus 5.5 always thinks and its thinking counts toward `max_tokens`;
    /// the API guide asks for at least 64K at effort xhigh or max, which Settings offers for the report. The first real session's
    /// report used 4,996 output tokens, thinking included, at high; billing is per token used, so the headroom costs nothing
    /// unless it is needed.
    public const int DefaultMaxTokens = 64_000;

    private ReportGenerator(string model, int maxTokens, Effort effort, ThinkingMode thinking, string template, string? designTemplate, string? buildTemplate)
    {
        Model = model; MaxTokens = maxTokens; Effort = effort; Thinking = thinking;
        SystemTemplate = template;
        this.designTemplate = designTemplate;
        this.buildTemplate = buildTemplate;
    }

    /// A generator whose system prompt is `template` for every kind of session. (Swift's `init(…, template:)`.)
    public static ReportGenerator Of(
        string template, string model = "claude-opus-5-5", int maxTokens = DefaultMaxTokens, Effort effort = Effort.High,
        ThinkingMode thinking = ThinkingMode.Adaptive) =>
        new(model, maxTokens, effort, thinking, template, designTemplate: null, buildTemplate: null);

    public ReportGenerator(
        string model = "claude-opus-5-5", int maxTokens = DefaultMaxTokens, Effort effort = Effort.High,
        ThinkingMode thinking = ThinkingMode.Adaptive)
        : this(model, maxTokens, effort, thinking, PromptLibrary.Template(PromptName.Report),
            PromptLibrary.Template(PromptName.DesignReport), PromptLibrary.Template(PromptName.BuildReport)) { }

    /// - Parameter images: whether the report model can see pictures. With a final whiteboard whose picture is at hand, the picture
    ///   follows the session's text; otherwise the text only says the candidate used the board.
    public ChatRequest Request(ReportInput input, bool images = true)
    {
        var format = input.Config.Dossier.Format;
        // Help on a card or a story writes no report.
        if (format.IsTalk) throw new TalkIsHelpOnly();
        // A Codebase Interview's report is its own (`CodebaseReportWriter`).
        if (format == SessionFormat.Codebase) throw new CodebaseReportIsItsOwn();
        var template = format switch
        {
            SessionFormat.SystemDesign => designTemplate ?? SystemTemplate,
            SessionFormat.Build or SessionFormat.Codebase => buildTemplate ?? SystemTemplate,
            _ => SystemTemplate,
        };
        var name = format switch
        {
            SessionFormat.SystemDesign => PromptName.DesignReport,
            SessionFormat.Build or SessionFormat.Codebase => PromptName.BuildReport,
            _ => PromptName.Report,
        };
        var round = input.Config.Dossier.DesignRound;
        var values = format == SessionFormat.SystemDesign ? round.PromptValues(learning: input.Config.IsLearning) : [];
        // The final language: the optimal solution's code is written in it.
        values["LANGUAGE"] = input.FinalLanguage.DisplayName;
        values["STRICTNESS"] = TalkerPrompt.StrictnessNote(input.Config.Strictness);
        values["DOSSIER"] = DossierRenderer.Render(input.Config.Dossier, DossierRenderer.Audience.Report);
        var system = PromptLibrary.Render(template, RawEnum.Of(name), values);
        var picture = images && input.Board is { Png.Length: > 0 } board ? board.Png : null;
        var content = new List<ContentBlock> { new ContentBlock.Text(RenderSession(input, picture: picture is not null, numbered: true)) };
        if (picture is not null) content.Add(new ContentBlock.Image(picture, "image/png"));
        return new ChatRequest(
            model: Model, system: [new SystemBlock(system, cache: false)], messages: [new ChatMessage(ChatMessage.RoleType.User, content)],
            maxTokens: MaxTokens, purpose: ChatRequest.PurposeType.Report, thinking: Thinking, effort: Effort,
            jsonSchema: Report.Schema(format, round));
    }

    /// Decodes the report from the model's reply, leniently (see `Report`); what had to be repaired is in `DecodingRepairs`.
    ///
    /// - Throws: `StructuredReplyError`: `Refused`, `CutOff` at the token limit, or `Undecodable` naming the field when nothing
    ///   usable is there.
    public Report Parse(ChatCompletion completion) => StructuredReply.Decode(CoreJson.Default.Report, completion);

    /// Decodes the report and copies each piece of evidence's words from what it cites (`SessionIndex`): one that names nothing
    /// shown is removed, and `QuoteCheck` says how many.
    public Report Read(ChatCompletion completion, ReportInput input) => Parse(completion).Citing(input);

    /// Runs the report request and decodes it.
    ///
    /// A caller that accounts for model usage should call `Request`, `Complete` and `Parse` itself: when `Parse` throws here, the
    /// billed completion is lost with it.
    public async Task<(Report Report, ChatCompletion Completion)> Generate(ReportInput input, IChatModel chatModel)
    {
        var completion = await chatModel.Complete(Request(input));
        return (Read(completion, input), completion);
    }

    /// The session as one user message: facts first, then transcript, code, tests, notes, and the whiteboard when one was left.
    /// `picture`: the board's picture follows this text. `numbered`: the candidate's lines and the code carry the ids the report
    /// cites (`SessionIndex`).
    internal static string RenderSession(ReportInput input, bool picture = false, string? closing = "Write the report.", bool numbered = false)
    {
        var clock = DossierRenderer.Clock;
        var d = input.Config.Dossier;
        var lines = new List<string>();
        var ended = input.EndReason is { } reason ? $", ended: {RawEnum.Of(reason)}" : "";
        var hints = "Hints given: "
            + (input.HintLevelGiven > 0 ? $"up to level {input.HintLevelGiven} of {d.Hints.Select(h => h.Level).DefaultIfEmpty(0).Max()}." : "none.");
        var topic = d.IsDesign ? "system design, on a whiteboard, no code"
            : d.BuildRound is { } buildRound ? $"a low-level design round ({buildRound.Format.Title}), building classes in {LanguageSummary(input)}"
            : $"in {LanguageSummary(input)}";
        if (input.Config.IsLearning)
        {
            lines.Add($"Learn session with a mentor: {d.Title}, {topic}. No time limit; "
                + $"ran {Length(input.Elapsed)}{ended}. {hints}");
        }
        else
        {
            lines.Add($"Interview: {d.Title}, {topic}. Planned {TalkerPrompt.Minutes(input.Config.DurationMinutes)}, "
                + $"ran {Length(input.Elapsed)}{ended}. {hints}");
        }
        if (input.PhaseTimeline.Count > 0)
        {
            lines.Add("Phases: " + string.Join(", ", input.PhaseTimeline.Select(p => $"{p.Phase.Name(d.Format, d.DesignRound)} {clock(p.At)}")) + ".");
        }

        var index = numbered ? new SessionIndex(input) : null;
        if (index is not null) lines.AddRange(index.CitingLines());
        lines.Add("\n## Transcript");
        if (index is not null) lines.AddRange(index.TranscriptLines());
        foreach (var e in input.Transcript)
        {
            if (index is not null || (e.Speaker == Speaker.Interviewer && e.Text.Length == 0)) continue;
            switch (e.Speaker)
            {
                case Speaker.Candidate: lines.Add($"[{clock(e.Start)}] Candidate: {e.Text}"); break;
                case Speaker.Interviewer: lines.Add($"[{clock(e.Start)}] Interviewer{(e.Interrupted ? " (cut off)" : "")}: {e.Text}"); break;
                case Speaker.Event: lines.Add($"[{clock(e.Start)}] {e.Text}"); break;
            }
        }

        if (!d.IsDesign)
        {
            lines.Add("\n## Code timeline");
            var switched = (input.LanguageSwitches ?? []).Count > 0;
            var snapshots = SelectSnapshots(input.CodeTimeline, limit: 5, keepLastOfEachLanguage: switched);
            if (snapshots.Count == 0) lines.Add("The candidate wrote no code.");
            if (index is not null) lines.AddRange(index.CodeLines());
            for (var i = 0; i < snapshots.Count; i++)
            {
                if (index is not null) continue;
                var s = snapshots[i];
                var label = i == snapshots.Count - 1 ? "final code" : "code";
                var language = switched ? $", {s.LanguageStartingWith(input.Config.Language).DisplayName}" : "";
                lines.Add($"### {label} at {clock(s.At)}{language}");
                lines.Add(TalkerTurnState.NumberedExcerpt(s.Code, maxLines: 200, maxChars: 12_000));
            }

            lines.Add("\n## Test runs");
            if (input.TestRuns.Count == 0) lines.Add("The candidate never ran the tests.");
            foreach (var run in input.TestRuns)
            {
                var stages = d.IsBuildRound ? BuildSpec.TallyLine(run.Result, d) is { } tally ? $" By stage: {tally}." : "" : "";
                lines.Add($"- {clock(run.At)}: {run.Result.Summary}{stages}");
            }
            // Only with quiet checks: older inputs and Learn read exactly as before.
            lines.AddRange(new FactSheet(input).Lines());
        }

        lines.Add("\n## Observations made live by a second interviewer");
        if (input.Evidence.Count == 0) lines.Add("None recorded.");
        foreach (var e in input.Evidence)
        {
            var quote = e.Quote is { } q ? $" Quote: \"{q}\"" : "";
            lines.Add($"- [{e.Minute.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)} min] {RawEnum.Of(e.Dimension)}, {RawEnum.Of(e.Polarity)}: {e.Observation}{quote}");
        }
        if (input.FinalNotebook is { } n && n.Summary.Length > 0)
        {
            lines.Add("\n## Their last notes");
            lines.AddRange(TalkerTurnState.NotebookLines(n, Phase.WrapUp)
                .Where(l => !l.StartsWith("Ready lines", StringComparison.Ordinal) && !l.StartsWith("  - If ", StringComparison.Ordinal)));
        }
        if (input.Board is { } board)
        {
            lines.Add("\n## Whiteboard");
            lines.Add(picture
                ? $"The candidate's whiteboard as they left it (last changed at {clock(board.At)}) is the picture after this text."
                : $"The candidate drew on a whiteboard (last changed at {clock(board.At)}); you can't see it.");
        }
        if (closing is not null) lines.Add("\n" + closing);
        return string.Join("\n", lines);
    }

    /// "6 s", "1 min 59 s", "15 min", "1 h 5 min": how long the session ran, in words a model can't read as minutes.
    internal static string Length(double seconds)
    {
        var total = Math.Max(0, (int)Math.Floor(seconds));
        int hours = total / 3600, minutes = total % 3600 / 60, secs = total % 60;
        if (hours > 0) return minutes > 0 ? $"{hours} h {minutes} min" : $"{hours} h";
        if (minutes == 0) return $"{secs} s";
        return secs > 0 ? $"{minutes} min {secs} s" : $"{minutes} min";
    }

    /// "Java (started in Python 3, switched the editor to Java at 12:30; …)", or just the language.
    internal static string LanguageSummary(ReportInput input)
    {
        var switches = input.LanguageSwitches ?? [];
        if (switches.Count == 0) return input.Config.Language.DisplayName;
        var clock = DossierRenderer.Clock;
        var moves = string.Join(", then ", switches.Select(s => $"to {s.To.DisplayName} at {clock(s.At)}"));
        return $"{input.FinalLanguage.DisplayName} (started in {input.Config.Language.DisplayName}, switched the editor "
            + $"{moves}; each language kept its own draft and nothing was translated, so the final code is "
            + $"{input.FinalLanguage.DisplayName})";
    }

    /// The final snapshot plus up to `limit - 1` earlier ones, evenly spread, skipping repeats. With `keepLastOfEachLanguage`, the
    /// last snapshot before each language change is kept as well (a draft the candidate left behind), so the report sees what was
    /// written in each.
    internal static List<CodeSnapshot> SelectSnapshots(List<CodeSnapshot> timeline, int limit, bool keepLastOfEachLanguage = false)
    {
        var distinct = new List<CodeSnapshot>();
        foreach (var s in timeline)
        {
            if (s.Code.Trimmed.Length > 0 && (distinct.Count == 0 || s.Code != distinct[^1].Code || s.Language != distinct[^1].Language))
            {
                distinct.Add(s);
            }
        }
        if (!(distinct.Count > limit && limit > 1)) return distinct;
        var step = (double)(distinct.Count - 1) / (limit - 1);
        var picked = new HashSet<int>(Enumerable.Range(0, limit).Select(i => (int)Math.Round(i * step, MidpointRounding.AwayFromZero)));
        if (keepLastOfEachLanguage)
        {
            for (var i = 0; i < distinct.Count - 1; i++)
            {
                if (distinct[i].Language != distinct[i + 1].Language) picked.Add(i);
            }
        }
        return picked.Order().Select(i => distinct[i]).ToList();
    }
}
