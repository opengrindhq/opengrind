using System.Text.Json;

namespace OpenGrind.Core;

/// What changed since the thinker's previous run. Its new lines and test runs join the
/// interview log; the rest describes this run only (`ThinkerSession`).
public sealed record ThinkerUpdate
{
    public enum Reason
    {
        CandidateTurn, CodeChanged, TestRun, Periodic, Stall, PhaseChange, BoardChanged, QuietCheck,
        /// A stepped Socratic lesson opened a step: its deciding question is written for it.
        StepOpened,
    }

    /// What the thinker learns about the whiteboard on this run.
    public abstract record BoardType
    {
        private BoardType() { }

        /// The board as it is now, settled at `at`: the picture follows this run's log block.
        public sealed record Picture(BoardSnapshot Snapshot, double At) : BoardType;
        /// The candidate drew, and this model can't see pictures (said once).
        public sealed record Unseen(double At) : BoardType;
        /// The board was emptied after something was drawn.
        public sealed record Cleared(double At) : BoardType;
    }

    public List<Reason> Reasons { get; set; }
    public double Elapsed { get; set; }
    public double TotalDuration { get; set; }
    public Phase Phase { get; set; }
    public double PhaseElapsed { get; set; }
    public double PhaseBudget { get; set; }
    public int HintLevelGiven { get; set; }
    public List<TranscriptEntry> NewTranscript { get; set; }
    /// The current code if it changed since the previous run; null if unchanged.
    public string? Code { get; set; }
    public CodeLanguage Language { get; set; }
    /// The interview's starting language, once the candidate has switched the editor away
    /// from it (the system prompt names the starting one); null otherwise.
    public CodeLanguage? StartedIn { get; set; }
    public List<TestRunRecord> TestRuns { get; set; }
    /// Seconds since the candidate last spoke, typed or drew, for judging "stuck".
    public double? SinceCandidateSpoke { get; set; }
    public double? SinceCandidateTyped { get; set; }
    public double? SinceCandidateDrew { get; set; }
    /// The whiteboard, if it changed since the previous run told the thinker about it.
    public BoardType? Board { get; set; }
    /// Learn: there is no clock to report, only how long the session and its stage have run.
    public bool Untimed { get; set; } = false;
    /// The page's report of what is on the board (`InterviewEngine.cueBoardLine`), for ready lines that mark it.
    public string? MentorDrawings { get; set; }
    /// Board tags of the voice's that did not reach the board since the last run, each with why: the thinker writes tags into its
    /// lines too, so it learns the same refusals the voice does, once each.
    public List<string> DrawingProblems { get; set; } = [];
    /// What the board did with tags beyond what they asked: a figure replaced, a mark taken off, a tag drawn as its fix.
    public List<string> BoardNews { get; set; } = [];
    /// Which names the phases go by, and whether there is code to talk about.
    public SessionFormat Format { get; set; } = SessionFormat.Coding;
    /// The kind of system design round, for its phase names.
    public DesignRound Round { get; set; } = DesignRound.Hld;
    /// The latest quiet check, when no run of theirs is newer. It describes the
    /// code now, so it goes in the live state, never in the log.
    public QuietCheckNote? QuietCheck { get; set; }
    /// How a failing test's values are written: by the question's signature types.
    public CaseText CaseText { get; set; } = CaseText.Plain;
    /// The lines about the learner's own run (`formats/sheet.json` yours), each with when its code run was: told
    /// once, after the test runs.
    public List<(double At, string Line)> Yours { get; set; } = [];
    /// Help: whether the learner has opened the solution.
    public string? SolutionLine { get; set; }
    /// A Codebase Interview: the new work log lines, once each, and the open phases with their key.
    public List<(double At, string Line)> WorkLines { get; set; } = [];
    public List<string> CodebaseLines { get; set; } = [];
    /// Help in a Codebase room: the notebook carries each bug's place on the hint ladder.
    public bool Ladder { get; set; } = false;
    /// A stepped Socratic lesson: the step it is on, its goal, whether its deciding question was asked and answered, and the
    /// step after it (`InterviewEngine.StepsThinkerLine`).
    public string? LessonLine { get; set; }

    public ThinkerUpdate(
        List<Reason> reasons, double elapsed, double totalDuration, Phase phase, double phaseElapsed,
        double phaseBudget, int hintLevelGiven, List<TranscriptEntry> newTranscript, string? code,
        CodeLanguage language, CodeLanguage? startedIn = null, List<TestRunRecord>? testRuns = null,
        double? sinceCandidateSpoke = null, double? sinceCandidateTyped = null,
        double? sinceCandidateDrew = null, BoardType? board = null)
    {
        StartedIn = startedIn;
        SinceCandidateDrew = sinceCandidateDrew; Board = board;
        Reasons = reasons; Elapsed = elapsed; TotalDuration = totalDuration; Phase = phase;
        PhaseElapsed = phaseElapsed; PhaseBudget = phaseBudget; HintLevelGiven = hintLevelGiven;
        NewTranscript = newTranscript; Code = code; Language = language; TestRuns = testRuns ?? [];
        SinceCandidateSpoke = sinceCandidateSpoke; SinceCandidateTyped = sinceCandidateTyped;
    }

    /// The new transcript lines, test runs and whiteboard change, as lines of the interview log.
    public List<string> LogLines()
    {
        Func<double, string> clock = DossierRenderer.Clock;
        var lines = new List<string>();
        foreach (var e in NewTranscript)
        {
            var who = e.Speaker switch
            {
                Speaker.Candidate => "Candidate",
                Speaker.Interviewer => e.Interrupted ? "Interviewer (cut off)" : "Interviewer",
                Speaker.Event => "Event",
                _ => throw new ArgumentOutOfRangeException(nameof(e)),
            };
            lines.Add($"[{clock(e.Start)}] {who}: {e.Text}");
        }
        foreach (var run in TestRuns)
        {
            lines.Add($"[{clock(run.At)}] Test run: {run.Result.Summary}");
            // Only tests that ran and failed, and no more than a brief holds: a run that never
            // reached the tests has every test not run, which says nothing about any one of them.
            foreach (var c in run.Result.TestedCases.Where(c => c.RanAndFailed).Take(RunBrief.MaxFailing))
            {
                // Cut by type within a budget: a failing large hidden test carries ~20,000 values,
                // and three of them made a 256K-token thinker prompt (found by `opengrind simulate`).
                if (c.OnlyMessage is { } message)
                {
                    lines.Add($"    {c.TestID}{(c.Visible ? "" : " (hidden)")}: {Characters.Prefix(message, 800)}");
                    continue;
                }
                var r = CaseText.Render(c);
                lines.Add($"    {c.TestID}{(c.Visible ? "" : " (hidden)")}: ({r.Input}) expected {r.Expected}, got {r.Got}");
            }
            lines.AddRange(run.Result.DebugPrintLines(maxCases: 3, maxCharactersPerCase: 800).Select(l => "    " + l));
        }
        foreach (var (at, line) in Yours) lines.Add($"[{clock(at)}] {line}");
        foreach (var (at, line) in WorkLines) lines.Add($"[{clock(at)}] {line}");
        switch (Board)
        {
            case BoardType.Picture picture:
                lines.Add($"[{clock(picture.At)}] Whiteboard: the picture after this block is the board as it is now; it replaces any earlier picture.");
                break;
            case BoardType.Unseen unseen:
                lines.Add($"[{clock(unseen.At)}] The candidate drew on the whiteboard; you can't see it.");
                break;
            case BoardType.Cleared cleared:
                lines.Add($"[{clock(cleared.At)}] The candidate cleared the whiteboard.");
                break;
            case null:
                break;
        }
        return lines;
    }

    /// The picture that follows this run's log block, if any.
    internal BoardSnapshot? Picture => Board is BoardType.Picture picture ? picture.Snapshot : null;

    /// Clock, phase, why the thinker is running, hints given and how long the candidate has
    /// been quiet: true for this run only.
    public List<string> StateLines()
    {
        Func<double, string> clock = DossierRenderer.Clock;
        var lines = new List<string>();
        if (Untimed)
        {
            lines.Add($"Update at {clock(Elapsed)} (no time limit). Stage: {Phase.Name(Format, Round).ToLowerInvariant()}, "
                + $"{clock(PhaseElapsed)} in.");
        }
        else
        {
            lines.Add($"Update at {clock(Elapsed)} ({clock(Math.Max(0, TotalDuration - Elapsed))} left). "
                + $"Phase: {Phase.Name(Format, Round).ToLowerInvariant()}, {clock(PhaseElapsed)} of its {clock(PhaseBudget)} budget used.");
        }
        lines.Add("Why you're running: " + string.Join(", ", Reasons.Select(r => RawEnum.Of(r))) + ".");
        // A card or a story has no hint ladder.
        if (!Format.IsTalk)
        {
            lines.Add((Untimed ? "Hints the mentor has given: " : "Hints the interviewer has given: ") + (HintLevelGiven > 0 ? $"up to level {HintLevelGiven}." : "none."));
        }
        if (SolutionLine is { } solutionLine) lines.Add(solutionLine);
        if (LessonLine is { } lessonLine) lines.Add(lessonLine);
        var quiet = new List<string>();
        if (SinceCandidateSpoke is { } s) quiet.Add($"last spoke {clock(s)} ago");
        if (SinceCandidateTyped is { } t) quiet.Add($"last typed {clock(t)} ago");
        if (SinceCandidateDrew is { } d) quiet.Add($"last drew on the whiteboard {clock(d)} ago");
        if (quiet.Count > 0) lines.Add("Candidate " + string.Join(", ", quiet) + ".");
        if (MentorDrawings is { } mentorDrawings) lines.Add(mentorDrawings);
        if (DrawingProblems.Count > 0)
        {
            lines.Add("These board tags did NOT reach the board, so they are not up:");
            lines.AddRange(DrawingProblems.Select(p => $"- {p}"));
            lines.Add("A line you write with a tag keeps to the sheet's grammar and its rules: never write a tag the way these were.");
        }
        if (BoardNews.Count > 0)
        {
            lines.Add("What the board did with tags beyond what they asked:");
            lines.AddRange(BoardNews.Select(n => $"- {n}"));
            lines.Add("Write a tag the way the board drew it, and keep in mind what went off.");
        }
        lines.AddRange(CodebaseLines);
        return lines;
    }
}

/// A quiet check as the thinker is shown it.
public sealed record QuietCheckNote
{
    public QuietCheck Check { get; set; }
    /// It ran the code in the editor now; false once they have changed it since.
    public bool OfCurrentCode { get; set; }
    /// The dossier's examples, the tests the candidate can see; every other failing test is
    /// marked hidden.
    public HashSet<string> Examples { get; set; }

    public QuietCheckNote(QuietCheck check, bool ofCurrentCode, HashSet<string> examples)
    {
        Check = check; OfCurrentCode = ofCurrentCode; Examples = examples;
    }

    /// Its lines in the thinker's live state.
    public List<string> Lines()
    {
        Func<double, string> clock = DossierRenderer.Clock;
        var brief = Check.Brief;
        var which = OfCurrentCode ? "on the current code" : "on code they have changed since";
        var lines = new List<string>
        {
            $"Quiet check at {clock(Check.At)}, {which} (the app ran their code on every test, hidden ones too; "
                + $"the candidate has not seen this and it is not a run they made): {brief.Tally(Check.Language)}.",
        };
        if (brief.Status == RunResult.StatusType.CompileError && brief.Message is { } compileMessage)
        {
            lines.Add($"  {new RunWording(Check.Language, brief.Rejected).MessageLabel}: " + Characters.Prefix(compileMessage, 600));
        }
        else if (brief.LoadError == true && brief.Message is { } loadMessage)
        {
            lines.Add("  Error: " + Characters.Prefix(loadMessage, 600));
        }
        else if (brief.FailingIDs.Count > 0)
        {
            var hidden = brief.HiddenFailingIDs(Examples);
            var named = brief.FailingIDs.Take(12).Select(id => hidden.Contains(id) ? $"{id} (hidden)" : id);
            lines.Add("  Failing: " + string.Join(", ", named) + (brief.FailingIDs.Count > 12 ? ", …" : "") + ".");
            if (brief.SmallestFailure is { } smallest)
            {
                lines.Add($"  Smallest failing input: ({smallest.Input}) expected {smallest.Expected}, got {smallest.Got}.");
            }
        }
        if (brief.Stages is { } stages) lines.Add($"  By stage: {stages}. Stages not open yet are not checked.");
        if (brief.MayBeLoad)
        {
            lines.Add("  A quiet run that times out or runs out of memory may have been slowed by the Mac, not the code: "
                + "trust it only if a run of theirs agrees.");
        }
        lines.Add("  Treat it as fact. Tell them nothing of it: it may reach them only as a question about an input, "
            + "in testing or when a hint is due.");
        return lines;
    }
}

/// What the thinker is sent. Every run is a request of
/// its own, not a turn in a conversation:
///
/// 1. the system prompt (role, rules and the full dossier), frozen and cached;
/// 2. one user message, the interview log: a block per run that had something new, only
///    ever appended, with the cache breakpoint on the last block, so each run reads the
///    log so far from the cache and writes only its new block;
/// 3. a `role: "system"` message after it with this run's state: clock and phase, which part
///    of the log is new, the current code and the latest notebook. It comes after the
///    breakpoint and is never cached.
///
/// No reply is replayed. The latest notebook that decoded is the thinker's memory: it goes
/// back as JSON re-encoded from what decoded, without its thinking, and its evidence and
/// clarifications join the log, where later runs see them as already recorded. So a run's
/// prompt grows with the interview, not with the number of runs, and no thinking block is
/// ever sent back.
public sealed partial record ThinkerSession
{
    public string SystemPrompt { get; }
    /// The interview so far, one block per run that had something new, each followed by the
    /// whiteboard's picture when that run brought a new one.
    private readonly List<(string Text, BoardSnapshot? Picture)> entries = [];
    /// The log's text blocks.
    public List<string> Log => entries.Select(e => e.Text).ToList();
    /// The latest notebook that decoded. A reply that didn't is never kept.
    public Notebook? Notebook { get; private set; }

    /// Where each log block's span starts (interview seconds).
    private readonly List<double> logStarts = [];
    /// Where the last log block's span ends.
    private double loggedUntil = 0;
    /// The latest code and test run the thinker has been told about.
    private string? code;
    private TestRunRecord? latestRun;
    /// The latest notebook's evidence and clarifications, waiting to join the log.
    private List<string> notes = [];
    /// What the latest notebook was written from, and what the request in flight covers.
    private Seen seen = new();
    private Seen? asked;

    private sealed record Seen(double At = 0, int LogBlocks = 0, string? Code = null);

    /// Stands in for the log before anything has happened: a message can't be empty.
    internal const string EmptyLog = "(Nothing has happened yet.)";

    public ThinkerSession(InterviewConfig config, string template)
    {
        var speech = config.Mode.HearsSpeech
            ? PromptLibrary.Part("thinker-speech-voice", new Dictionary<string, string>
            {
                ["MISHEARINGS"] = TalkerPrompt.LikelyMishearings(config.Dossier), ["DICTIONARY"] = TalkerPrompt.DictionaryNote(config.SpeechDictionary),
            })
            : PromptLibrary.Part("thinker-speech-typed");
        var mode = PromptLibrary.Part(config.Mode.HearsSpeech ? "thinker-mode-voice" : "thinker-mode-typed");
        if (config.Dossier.IsTalk)
        {
            SystemPrompt = TalkHelp(config, template, mode, speech);
            return;
        }
        if (config.Dossier.IsCodebaseRound && config.IsHelp)
        {
            SystemPrompt = CodebaseHelp(config, template, mode, speech);
            return;
        }
        var roundValues = config.Dossier.IsDesign ? config.Dossier.DesignRound.PromptValues(learning: config.IsLearning) : [];
        if (config.IsLearning)
        {
            // The second mentor (learn-thinker.md): the same notebook, read for teaching.
            SystemPrompt = PromptLibrary.Render(template, PromptName.Watcher(config).RawValue, TalkerPrompt.Merging(roundValues, TalkerPrompt.Merging(
                new Dictionary<string, string>
                {
                    ["INTERVIEWER_NAME"] = config.InterviewerName,
                    ["LANGUAGE"] = config.Language.DisplayName,
                    ["MODE"] = mode,
                    ["SPEECH"] = speech,
                    ["PRIOR_PROBLEMS"] = TalkerPrompt.PriorProblemsNote(config.PriorProblems),
                    ["BOARD_DRAWING"] = TalkerPrompt.BoardNote(config),
                    ["PLAYBOOK_RUNS"] = TalkerPrompt.PlaybookRuns(config),
                    ["PLAYBOOK_FIGURES"] = PlaybookFigures(config),
                    ["QUESTIONS_THINKER"] = TalkerPrompt.QuestionsThinkerNote(),
                    ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Mentor),
                }, LessonOrHelp(config))));
            return;
        }
        SystemPrompt = PromptLibrary.Render(template, PromptName.Watcher(config).RawValue, TalkerPrompt.Merging(roundValues, TalkerPrompt.Merging(
            new Dictionary<string, string>
            {
                ["INTERVIEWER_NAME"] = config.InterviewerName,
                ["DURATION"] = TalkerPrompt.Minutes(config.DurationMinutes),
                ["LANGUAGE"] = config.Language.DisplayName,
                ["STRICTNESS"] = TalkerPrompt.StrictnessNote(config.Strictness),
                ["MODE"] = mode,
                ["SPEECH"] = speech,
                ["BOARD_CHOICE"] = BoardChoice(config),
                ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Thinker),
            }, TalkerPrompt.CodebaseValues(config))));
    }

    /// A design or Build mentor's playbook words on figures (`*-learn-thinker-figures-menu.md` when the question has a menu,
    /// `-own.md` when not); empty for a coding lesson, whose playbook has no such slot.
    internal static string PlaybookFigures(InterviewConfig config)
    {
        if (!(config.Dossier.IsBuildRound || config.Dossier.IsDesign)) return "";
        if (TalkerPrompt.HelpHoldsMenu(config)) return PromptLibrary.Part("help-thinker-figures-menu");
        var lesson = config.Dossier.IsBuildRound ? "build-learn" : "design-learn";
        return PromptLibrary.Part($"{lesson}-thinker-figures-{(TalkerPrompt.HasMenu(config) ? "menu" : "own")}");
    }

    /// The interview thinker's board part: with board cues on, what it may put up in the lines it writes
    /// for the interviewer, with the voice's own board part and session sheet (`board-interview-thinker.md`), as a section of its
    /// own between line feeds; with cues off, nothing, so the prompt stays as it was.
    internal static string BoardChoice(InterviewConfig config)
    {
        if (!config.UsesCues || config.Board is null) return "";
        return "\n" + PromptLibrary.Part("board-interview-thinker", new Dictionary<string, string> { ["BOARD"] = TalkerPrompt.BoardNote(config) }) + "\n";
    }

    /// The second mentor's slots that differ between a lesson and help, as the teacher's do
    /// (`TalkerPrompt.lessonOrHelp`).
    internal static Dictionary<string, string> LessonOrHelp(InterviewConfig config)
    {
        if (!config.IsHelp)
        {
            var lesson = config.Dossier.IsBuildRound ? "build-learn" : "learn";
            // A stepped lesson's mentor writes each step's deciding question first (`learn-steps-thinker.md`).
            var steps = PromptName.Steps(config) ? " " + PromptLibrary.Part("learn-steps-thinker") : "";
            return new Dictionary<string, string>
            {
                ["PLAYBOOK_SOLUTION"] = PromptLibrary.Part($"{lesson}-thinker-solution"), ["EVIDENCE_FOR"] = PromptLibrary.Part("learn-evidence-for"), ["JOINED"] = "",
                ["STEPS"] = steps,
            };
        }
        return new Dictionary<string, string>
        {
            ["PLAYBOOK_SOLUTION"] = PromptLibrary.Part(config.Dossier.IsDesign ? "design-help-thinker-solution" : "help-thinker-solution"),
            ["EVIDENCE_FOR"] = PromptLibrary.Part("help-evidence-for"),
            ["JOINED"] = "\n\n" + PromptLibrary.Part("help-watch", new Dictionary<string, string> { ["ATTEMPT"] = TalkerPrompt.AttemptNote(config) }),
            ["STEPS"] = "",
        };
    }

    public ThinkerSession(InterviewConfig config) : this(config, PromptLibrary.Template(PromptName.Watcher(config))) { }

    /// Adds the update's lines (and the latest notebook's notes) to the log and returns this
    /// run's request. Nothing from a previous request is resent except the log, unchanged.
    public ChatRequest Request(ThinkerUpdate update, string model, int maxTokens, Effort? effort, ThinkingMode thinking)
    {
        if (update.Code is { } changed) code = changed;
        if (update.TestRuns.Count > 0) latestRun = update.TestRuns[^1];
        var lines = notes.Concat(update.LogLines()).ToList();
        notes = [];
        if (lines.Count > 0)
        {
            Func<double, string> clock = DossierRenderer.Clock;
            entries.Add((string.Join("\n", new[] { $"Log from {clock(loggedUntil)} to {clock(update.Elapsed)}:" }.Concat(lines)), update.Picture));
            logStarts.Add(loggedUntil);
            loggedUntil = update.Elapsed;
        }
        asked = new Seen(update.Elapsed, entries.Count, code);

        var content = entries.SelectMany(entry =>
        {
            var blocks = new List<ContentBlock> { new ContentBlock.Text(entry.Text) };
            if (entry.Picture is { } picture) blocks.Add(new ContentBlock.Image(picture.Png, "image/png"));
            return blocks;
        }).ToList();
        var logMessage = new ChatMessage(
            ChatMessage.RoleType.User, content.Count == 0 ? [new ContentBlock.Text(EmptyLog)] : content, cacheBreakpoint: true);
        return new ChatRequest(
            model, [new SystemBlock(SystemPrompt, cache: true)], [logMessage, ChatMessage.System(State(update))], maxTokens,
            ChatRequest.PurposeType.Thinker, thinking: thinking, effort: effort,
            jsonSchema: Notebook.Schema(update.Format, update.Round, update.Ladder));
    }

    /// Decodes the notebook and, only if that succeeds, makes it the thinker's memory: the
    /// next run is shown it, and its evidence and clarifications join the log.
    ///
    /// A reply that can't be read (refused, cut off at the token limit, unreadable) changes
    /// nothing, so the next run is shown the previous notebook and told that everything since
    /// that one is new. Nothing of such a reply is ever sent again: replayed as an assistant
    /// turn, a refusal with no content was a 400 on every later run.
    ///
    /// - Throws: `StructuredReplyError`: `.Refused`, `.CutOff` or `.Undecodable`.
    public Notebook Record(ChatCompletion completion)
    {
        var notebook = StructuredReply.Decode(CoreJson.Default.Notebook, completion);
        Notebook = notebook;
        if (asked is { } just) seen = just;
        asked = null;
        notes.AddRange(NoteLines(notebook, writtenAt: seen.At));
        return notebook;
    }

    /// Decodes a notebook from reply text, leniently (see `Notebook`), wherever the JSON object
    /// sits in it: a model without structured output wraps it in prose or a code fence.
    public static Notebook DecodeNotebook(string text) => StructuredReply.Decode(CoreJson.Default.Notebook, text);

    // MARK: - Rendering

    /// This run's state, sent after the cached log.
    internal string State(ThinkerUpdate update)
    {
        Func<double, string> clock = DossierRenderer.Clock;
        var lines = update.StateLines();
        lines.Add("");
        if (Notebook is null)
        {
            lines.Add(entries.Count == 0 ? "The log is empty so far." : "This is your first notebook: the whole log is new.");
        }
        else if (seen.LogBlocks >= entries.Count)
        {
            lines.Add($"Nothing new in the log since your previous notebook (written at {clock(seen.At)}).");
        }
        else
        {
            lines.Add($"New since your previous notebook (written at {clock(seen.At)}): "
                + $"the log from {clock(logStarts[seen.LogBlocks])} on.");
        }

        lines.Add("");
        if (update.StartedIn is { } startedIn && startedIn != update.Language)
        {
            lines.Add($"Language: {update.Language.DisplayName} now. The candidate switched the editor from "
                + $"{startedIn.DisplayName}, the language named in your instructions; each language keeps its own draft, "
                + "so code in the log from before a switch is in the language of that time.");
        }
        if (update.Format == SessionFormat.Story)
        {
            // A story's fields stand in for code: read as text, not numbered lines.
            lines.Add(code?.Trimmed is { Length: > 0 } story ? "Their story now, field by field:\n" + story : "Their story: nothing written yet.");
        }
        else if (code is { } current && current.Trimmed.Length > 0 && !update.Format.IsTalk)
        {
            var about = new List<string>();
            if (Notebook is not null)
            {
                about.Add(current == seen.Code ? "unchanged since your previous notebook" : "changed since your previous notebook");
            }
            if (latestRun is { } run)
            {
                about.Add(run.Code == current ? $"the code the test run at {clock(run.At)} ran" : $"changed since the test run at {clock(run.At)}");
            }
            lines.Add($"Current code ({update.Language.DisplayName}" + (about.Count == 0 ? "" : "; " + string.Join("; ", about)) + "):");
            lines.Add(TalkerTurnState.NumberedExcerpt(current, maxLines: 400, maxChars: 24_000));
            if (update.QuietCheck is { } quiet) lines.AddRange(quiet.Lines());
        }
        else if (update.Format == SessionFormat.Coding)
        {
            lines.Add("Code: the editor is empty.");
        }

        if (Notebook is { } notebook)
        {
            lines.Add("");
            lines.Add($"Your previous notebook, written at {clock(seen.At)}. It is all you kept from earlier runs; "
                + "its evidence and clarifications are in the log:");
            lines.Add(CarriedForward(notebook));
        }
        lines.Add("\nWrite the full updated notebook.");
        return string.Join("\n", lines);
    }

    /// The notebook as the next run sees it: compact JSON with sorted keys, without the lists
    /// that moved to the log and without the record of lenient repairs.
    internal static string CarriedForward(Notebook notebook)
    {
        Dictionary<string, JSONValue>? @object;
        try
        {
            @object = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(notebook, CoreJson.Default.Notebook)).ObjectValue;
        }
        catch (Exception)
        {
            return notebook.Summary;
        }
        if (@object is null) return notebook.Summary;
        foreach (var key in new[] { "evidence", "newClarifications", "decodingRepairs" }) @object.Remove(key);
        return new JSONValue.Object(@object).CompactText;
    }

    /// A notebook's evidence and clarifications as log lines: at the minute they're about, and
    /// marked as the thinker's own so the next run doesn't record them again.
    internal static List<string> NoteLines(Notebook notebook, double writtenAt)
    {
        Func<double, string> clock = DossierRenderer.Clock;
        var evidence = notebook.Evidence.Select(e =>
            $"[{clock(e.Minute * 60)}] Evidence you recorded ({RawEnum.Of(e.Dimension)}, {RawEnum.Of(e.Polarity)}): "
                + e.Observation.Trimmed + (e.Quote?.Trimmed is { Length: > 0 } quote ? $" Quote: \"{quote}\"" : ""));
        var clarifications = notebook.NewClarifications.Select(c =>
            $"[{clock(writtenAt)}] Clarification you recorded: {c.Question.Trimmed} Answer: {c.Answer.Trimmed}");
        return evidence.Concat(clarifications).ToList();
    }
}
