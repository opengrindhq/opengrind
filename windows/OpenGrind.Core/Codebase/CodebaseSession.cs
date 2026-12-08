using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// One exchange with the assistant, as the room shows it.
[JsonConverter(typeof(Coding))]
public sealed record CodebaseChatTurn
{
    [JsonConverter(typeof(Coding))]
    public abstract record StateType
    {
        public sealed record Streaming : StateType;
        public sealed record Done : StateType;
        public sealed record Failed(string Message) : StateType;

        public sealed class Coding : JsonConverter<StateType>
        {
            public override StateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var (name, p) = SwiftEnum.ReadCase(ref reader, "CodebaseChatTurn.State");
                return name switch
                {
                    "streaming" => new Streaming(),
                    "done" => new Done(),
                    "failed" => new Failed(SwiftEnum.Get<string>(p, "_0", options)),
                    _ => throw SwiftEnum.UnknownCase("CodebaseChatTurn.State", name),
                };
            }

            public override void Write(Utf8JsonWriter w, StateType value, JsonSerializerOptions o)
            {
                switch (value)
                {
                    case Streaming: SwiftEnum.Bare(w, "streaming"); return;
                    case Done: SwiftEnum.Bare(w, "done"); return;
                    case Failed e: SwiftEnum.Begin(w, "failed"); SwiftEnum.Field(w, "_0", e.Message, o); SwiftEnum.End(w); return;
                    default: throw new JsonException("unknown CodebaseChatTurn.State");
                }
            }
        }
    }

    /// The work log id of the prompt.
    public int Id { get; set; }
    public string Prompt { get; set; }
    public CodebaseAssistantModel Model { get; set; }
    /// What the person attached to the prompt, as it was sent: the chat shows a line for each.
    public List<CodebaseAttached> Attached { get; set; } = [];
    /// What the assistant looked up before it answered, in order: the chat shows a line for each.
    public List<CodebaseLookup> Lookups { get; set; } = [];
    /// The reply with the format's rights applied: what the person sees, copies and is matched on when they paste.
    public CodebaseReply Reply { get; set; }
    /// The reply as the model wrote it: what the next request sends back, so a cut note never reaches the model.
    public string Raw { get; set; } = "";
    /// The work log id of the reply, once it is complete.
    public int? ReplyLine { get; set; }
    public StateType State { get; set; }

    /// Why the reply may end before it is finished, when it may: at the output limit, or for any other reason but a finished turn
    /// (the context window, a pause, a stream that sent no ending). The room says so under it and offers Continue.
    [JsonConverter(typeof(RawEnum<CutType>))]
    public enum CutType { Limit, Early }

    public CutType? Cut { get; set; }

    public CodebaseChatTurn(
        int id, string prompt, CodebaseAssistantModel model, CodebaseReply reply, StateType state, string raw = "", int? replyLine = null,
        CutType? cut = null, List<CodebaseLookup>? lookups = null, List<CodebaseAttached>? attached = null)
    {
        Id = id; Prompt = prompt; Model = model; Reply = reply; State = state; Raw = raw; ReplyLine = replyLine; Cut = cut; Lookups = lookups ?? [];
        Attached = attached ?? [];
    }

    /// Reads a turn saved before `cut` existed (and before `raw` did) as one that wasn't cut, and one saved before lookups as
    /// one that made none, and one saved before attachments as one with none.
    public sealed class Coding : JsonConverter<CodebaseChatTurn>
    {
        public override CodebaseChatTurn Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("CodebaseChatTurn: expected an object");
            var id = SwiftEnum.Get<int>(c, "id", o);
            var prompt = SwiftEnum.Get<string>(c, "prompt", o);
            var model = SwiftEnum.Get<CodebaseAssistantModel>(c, "model", o);
            var attached = SwiftEnum.Optional<List<CodebaseAttached>>(c, "attached", o) ?? [];
            var lookups = SwiftEnum.Optional<List<CodebaseLookup>>(c, "lookups", o) ?? [];
            var reply = SwiftEnum.Get<CodebaseReply>(c, "reply", o);
            var raw = SwiftEnum.Optional<string>(c, "raw", o) ?? "";
            var replyLine = SwiftEnum.OptionalValue<int>(c, "replyLine", o);
            var state = SwiftEnum.Get<StateType>(c, "state", o);
            // `cut` was a Bool in a first build of this: true is the limit.
            CutType? cut = null;
            if (c.TryGetProperty("cut", out var value))
            {
                if (value.ValueKind == JsonValueKind.String) cut = RawEnum.Parse<CutType>(value.GetString());
                else if (value.ValueKind == JsonValueKind.True) cut = CutType.Limit;
            }
            return new CodebaseChatTurn(id, prompt, model, reply, state, raw, replyLine, cut, lookups, attached);
        }

        public override void Write(Utf8JsonWriter w, CodebaseChatTurn value, JsonSerializerOptions o)
        {
            w.WriteStartObject();
            SwiftEnum.Field(w, "id", value.Id, o);
            SwiftEnum.Field(w, "prompt", value.Prompt, o);
            SwiftEnum.Field(w, "model", value.Model, o);
            if (value.Attached.Count > 0) SwiftEnum.Field(w, "attached", value.Attached, o);
            if (value.Lookups.Count > 0) SwiftEnum.Field(w, "lookups", value.Lookups, o);
            SwiftEnum.Field(w, "reply", value.Reply, o);
            SwiftEnum.Field(w, "raw", value.Raw, o);
            if (value.ReplyLine is { } replyLine) SwiftEnum.Field(w, "replyLine", replyLine, o);
            SwiftEnum.Field(w, "state", value.State, o);
            if (value.Cut is { } cut) SwiftEnum.Field(w, "cut", cut, o);
            w.WriteEndObject();
        }
    }
}

public static class CodebaseChatTurnExtensions
{
    extension(CodebaseChatTurn.CutType cut)
    {
        /// The line under the reply.
        public string Line => cut == CodebaseChatTurn.CutType.Limit ? CodebaseAssistantPrompt.CutLine : CodebaseAssistantPrompt.EarlyLine;
    }
}

/// Swift's `extension CodebaseReply: Codable`.
[JsonConverter(typeof(Coding))]
public sealed partial record CodebaseReply
{
    private CodebaseReply(string text, List<string> codeBlocks, List<int> cutBlocks)
    {
        Text = text; CodeBlocks = codeBlocks; CutBlocks = cutBlocks;
    }

    public sealed class Coding : JsonConverter<CodebaseReply>
    {
        public override CodebaseReply Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("CodebaseReply: expected an object");
            return new CodebaseReply(
                SwiftEnum.Get<string>(c, "text", o), SwiftEnum.Get<List<string>>(c, "codeBlocks", o),
                SwiftEnum.Optional<List<int>>(c, "cutBlocks", o) ?? []);
        }

        public override void Write(Utf8JsonWriter w, CodebaseReply value, JsonSerializerOptions o)
        {
            w.WriteStartObject();
            SwiftEnum.Field(w, "text", value.Text, o);
            SwiftEnum.Field(w, "codeBlocks", value.CodeBlocks, o);
            if (value.CutBlocks.Count != 0) SwiftEnum.Field(w, "cutBlocks", value.CutBlocks, o);
            w.WriteEndObject();
        }
    }
}

/// A run of a Codebase project, kept with the dossier it ran on (the phases it covered).
public sealed record CodebaseRun
{
    public RunResult Result { get; set; }
    public ProblemDossier Dossier { get; set; }
    /// Seconds into the session.
    public double At { get; set; }
    /// The phase this run opened, if it opened one.
    public string? Opened { get; set; }
    /// An app task's run: the framework's report, which the room's output lists. Null for a project.
    public AppReport? Report { get; set; }

    public CodebaseRun(RunResult result, ProblemDossier dossier, double at, string? opened = null, AppReport? report = null)
    {
        Result = result; Dossier = dossier; At = at; Opened = opened; Report = report;
    }

    /// The run's failed tests by cause among `cases`: an app task's run that didn't compile counts every test as not compiled.
    public CodebaseFailures Failures(List<CaseResult> cases) =>
        new(cases, compileError: Report is not null && Result.Status == RunResult.StatusType.CompileError);

    /// Per phase, in the question's order.
    public List<BuildStageTally> Tallies(List<CodebasePhase> order)
    {
        var byPhase = new Dictionary<string, BuildStageTally>();
        foreach (var tally in Result.PhaseTallies(Dossier)) byPhase.TryAdd(tally.Stage, tally);
        return order.Where(p => byPhase.ContainsKey(p.Id)).Select(p => byPhase[p.Id]).ToList();
    }

    /// Per phase, in the question's order: its examples, hidden tests and large tests, each counted over every test the run was
    /// given, so a test it never reached counts as not passed. What the result screen shows after Finish; no test is named.
    public List<CodebasePhaseOutcome> Outcomes(List<CodebasePhase> order)
    {
        var passed = Result.TestedCases.Where(c => c.Passed).Select(c => c.TestID).ToHashSet();
        var outcomes = new List<CodebasePhaseOutcome>();
        foreach (var phase in order)
        {
            var tests = Dossier.Tests.Where(t => t.Stage == phase.Id).ToList();
            if (tests.Count == 0) continue;
            CodebasePhaseOutcome.Count CountOf(Func<TestCase, bool> pick)
            {
                var some = tests.Where(pick).ToList();
                return new CodebasePhaseOutcome.Count(some.Count(t => passed.Contains(t.Id)), some.Count);
            }
            var ids = tests.Select(t => t.Id).ToHashSet();
            var failures = Failures(Result.Cases.Where(c => ids.Contains(c.TestID)).ToList());
            outcomes.Add(new CodebasePhaseOutcome(
                phase.Id, phase.Title, examples: CountOf(t => t.Visible && !t.IsLarge), hidden: CountOf(t => !t.Visible && !t.IsLarge),
                large: CountOf(t => t.IsLarge), failed: failures.IsEmpty ? null : failures));
        }
        return outcomes;
    }
}

/// One phase of a judged run (Finish's verdict, or an assessment's Submit), as the result screen and the record keep it:
/// examples, hidden tests and large tests counted apart. A hidden test is never named: its id names the edge it checks.
public sealed record CodebasePhaseOutcome
{
    public sealed record Count
    {
        [JsonRequired] public int Passed { get; set; }
        [JsonRequired] public int Total { get; set; }
        public Count(int passed, int total) { Passed = passed; Total = total; }
    }

    [JsonRequired] public string Phase { get; set; }
    [JsonRequired] public string Title { get; set; }
    [JsonRequired] public Count Examples { get; set; }
    [JsonRequired] public Count Hidden { get; set; }
    [JsonRequired] public Count Large { get; set; }
    /// Why the phase's failed tests failed, hidden and large ones counted with the rest; null when none failed or in a record from before.
    public CodebaseFailures? Failed { get; set; }

    public CodebasePhaseOutcome(string phase, string title, Count examples, Count hidden, Count large, CodebaseFailures? failed = null)
    {
        Phase = phase; Title = title; Examples = examples; Hidden = hidden; Large = large; Failed = failed;
    }

    /// Every test of the phase passed.
    [JsonIgnore]
    public bool Passed
    {
        get
        {
            var all = new[] { Examples, Hidden, Large };
            return all.Sum(c => c.Total) > 0 && all.All(c => c.Passed == c.Total);
        }
    }
}

public abstract class CodebaseSessionError : Exception
{
    private CodebaseSessionError(string message) : base(message) { }

    public sealed class FormatNotOffered(CodebaseFormat format) : CodebaseSessionError($"This question doesn't offer {format.Title}.")
    {
        public CodebaseFormat Format { get; } = format;
    }

    public sealed class NoProject(CodeLanguage language) : CodebaseSessionError($"This project doesn't come in {language.DisplayName}.")
    {
        public CodeLanguage Language { get; } = language;
    }

    /// A With AI format needs its assistant's models; On your own must never be given any.
    public sealed class AssistantMissing() : CodebaseSessionError("A With AI format needs the assistant's model.");
    public sealed class AssistantNotAllowed() : CodebaseSessionError("On your own has no assistant.");
    public sealed class NoAssistant() : CodebaseSessionError("There is no assistant in this format.");
    public sealed class StrongNotAllowed() : CodebaseSessionError("This format has one fast model only.");
    public sealed class EmptyPrompt() : CodebaseSessionError("Write something to ask first.");
    public sealed class Busy() : CodebaseSessionError("The assistant is still answering.");
    /// Continue, when the newest reply wasn't cut short.
    public sealed class NothingToContinue() : CodebaseSessionError("There is no cut reply to carry on.");
    /// The model stopped at its output limit before writing a word: its thinking used the room.
    public sealed class OutOfRoom() : CodebaseSessionError("The assistant ran out of room before it wrote anything. Ask again.");
    /// The model stopped for another reason before writing a word (or a continuation added nothing).
    public sealed class StoppedEmpty() : CodebaseSessionError("The assistant stopped before it wrote anything. Ask again.");
    /// The model declined; whatever it wrote is dropped unread.
    public sealed class Declined() : CodebaseSessionError("The assistant declined to answer that.");
    public sealed class NotAnAssessment() : CodebaseSessionError("Only an assessment has Submit.");
    /// Submit judges the hidden tests, so it waits until they are on this machine.
    public sealed class HiddenTestsMissing() : CodebaseSessionError("Submit needs this question's hidden tests, which aren't downloaded yet.");

    public sealed class UnknownQuestion(string id) : CodebaseSessionError($"There is no explain question {id}.")
    {
        public string Id { get; } = id;
    }

    /// A kept practice brought back into a session for another question, format or language, or one already under way.
    public sealed class NotThisAttempt() : CodebaseSessionError("This kept practice is for another question, format or language.");
}

/// A Codebase practice session, with no view: the project as it is now, the phases, Run and Submit, the
/// assistant in a With AI format, the explain answers, and the work log of everything the person did. The room's views, the
/// simulated candidates and the tests all drive this one type.
///
/// What it holds is only what the room may read. What the room holds back is reached through `heldBack`, and only to show an
/// explain key in On your own after an answer; the assistant's request never has it as an input.
///
/// A plain class: its state is touched on the caller's thread (the room's), and nothing here knows a view.
public sealed class CodebaseSession
{
    /// The question as this room reads it: every name filled in for `Language`.
    public CodebaseQuestion Question { get; }
    public CodebaseFormat Format { get; }
    public CodeLanguage Language { get; }
    /// The files as they are now.
    public BuildProject Project { get; private set; }
    public CodebaseProgress Progress { get; private set; }
    public List<CodebaseChatTurn> Chat { get; private set; } = [];
    public CodebaseWorkLog Log { get; private set; } = new();
    public CodebaseRun? LastRun { get; private set; }
    /// Assessment's Submit: every hidden test, the large ones included.
    public CodebaseRun? Submission { get; private set; }
    /// Finish's verdict: every test of the open phases, hidden ones included. Null until Finish, and always in an assessment,
    /// whose verdict is its Submit.
    public CodebaseRun? Verdict { get; private set; }
    /// The assistant's model the next prompt goes to.
    public CodebaseAssistantModel Model { get; private set; } = CodebaseAssistantModel.Fast;
    public bool IsRunning { get; private set; }
    public bool IsAsking { get; private set; }
    /// The answers' keys shown so far (On your own only), by question id.
    public Dictionary<string, string> RevealedKeys { get; private set; } = [];
    /// Paste line id -> the text pasted: what the review compares with the project at the end.
    public Dictionary<int, string> Pasted { get; private set; } = [];
    /// Every run of the open phases, by its line: the tests that passed and failed, for the review's measures.
    public List<CodebaseRunMark> RunMarks { get; private set; } = [];

    /// Told of every line the work log gains or grows (an edit joins the line before it), after it is recorded: an Interview's
    /// room passes them on to the interviewer. Never told of Submit, which is no line.
    public Action<CodebaseWorkLogLine>? OnLine { get; set; }

    /// An app task's framework: the one whose code is `Language`. Null for a project.
    public CodebaseFramework? Framework => Question.Frameworks.FirstOrDefault(f => f.Language == Language);
    /// The files the candidate reads and never changes: an app task's visible test files.
    public HashSet<string> ReadOnly => Question.ReadOnly(Language);

    /// The question as given, its names not yet filled in: a fresh attempt in another language starts from this.
    public CodebaseQuestion Original { get; }
    private readonly ICodeRunner runner;
    private readonly IInterviewClock clock;
    private readonly CodebaseAssistantModels? assistant;
    private readonly Func<Task<CodebaseHeldBack>>? heldBack;
    /// The question with its large tests unpacked, made the first time a run needs them.
    private CodebaseQuestion? runnable;

    /// `assistant`: the assistant's models, for a With AI format; null for On your own, which never reaches a model.
    /// `heldBack`: loads what the room holds back; used only for On your own's explain keys.
    public CodebaseSession(
        CodebaseQuestion question, CodebaseFormat format, CodeLanguage language, ICodeRunner runner,
        IInterviewClock? clock = null, CodebaseAssistantModels? assistant = null, Func<Task<CodebaseHeldBack>>? heldBack = null)
    {
        if (!question.Formats.Contains(format)) throw new CodebaseSessionError.FormatNotOffered(format);
        if (!question.Start.TryGetValue(language, out var start)) throw new CodebaseSessionError.NoProject(language);
        if (format.WithAI && assistant is null) throw new CodebaseSessionError.AssistantMissing();
        if (!format.WithAI && assistant is not null) throw new CodebaseSessionError.AssistantNotAllowed();
        Original = question;
        var filled = question.Rendered(language);
        Question = filled;
        Format = format;
        Language = language;
        this.runner = runner;
        this.clock = clock ?? new SystemClock();
        this.assistant = assistant;
        this.heldBack = heldBack;
        // A copy: the person's edits never reach the question's own start.
        Project = start with { Files = new Dictionary<string, string>(start.Files) };
        Progress = new CodebaseProgress(filled, format);
    }

    public CodebaseAssistantRights? Rights => Format.Assistant;

    /// A new attempt at the same question in `language`, for starting over in another language: the same format, runner, held-back
    /// loader and assistant models (reused, never built again), and the model the person had picked. Its project is the start of
    /// `language` and its log is empty but for a Strong pick. Throws when the project doesn't come in `language`.
    public CodebaseSession Fresh(CodeLanguage @in, IInterviewClock? clock = null)
    {
        var next = new CodebaseSession(Original, Format, @in, runner, clock ?? this.clock, assistant, heldBack);
        if (Model == CodebaseAssistantModel.Strong)
        {
            try { next.Choose(CodebaseAssistantModel.Strong); } catch { }
        }
        return next;
    }

    /// The phases this format runs, open or not, in order.
    public List<CodebasePhase> Phases => Progress.Phases;

    /// The example tests of the open phases: what the tests view shows. Hidden and large tests never appear.
    public List<TestCase> VisibleTests => Question.Tests(Progress.Open.Select(p => p.Id).ToHashSet(), hidden: false);

    /// The explain questions of the open explain phases.
    public List<CodebaseExplainQuestion> OpenQuestions =>
        Progress.Open.Where(p => p.Kind == CodebasePhaseKind.Explain).SelectMany(p => Question.ExplainQuestions(p.Id)).ToList();

    private double Now => clock.Now + offset;
    /// Seconds the clock is behind the attempt's own time: a resumed practice carries on from where it was kept.
    private double offset;

    /// Records a line and tells `OnLine`.
    private int Record(CodebaseAction action, double? at = null)
    {
        var id = Log.Record(action, at ?? Now);
        if (Log.Lines.Count > 0) OnLine?.Invoke(Log.Lines[^1]);
        return id;
    }

    // MARK: - Files

    /// The person opened a file in the editor.
    public void Open(string file)
    {
        Record(new CodebaseAction.Open(file));
    }

    /// The person typed in a file (or made it): its whole text now. Gathered into one edit line per stretch of typing.
    public void Edit(string file, string text)
    {
        if (ReadOnly.Contains(file)) return;
        var existing = Project.Files.TryGetValue(file, out var found);
        var old = found ?? "";
        if (!(old != text || !existing)) return;
        var change = CodebaseWorkLog.LineChanges(old, text);
        Project.Files[file] = text;
        Record(new CodebaseAction.Edit(file, change.Added, change.Removed));
    }

    /// The person renamed or moved a file: one line, its text unchanged.
    public void Rename(string file, string @to)
    {
        if (file == @to || file == Project.Entry || ReadOnly.Contains(file) || ReadOnly.Contains(@to) || !Project.Files.Remove(file, out var text)) return;
        Project.Files[@to] = text;
        Record(new CodebaseAction.Rename(file, @to));
    }

    /// The person deleted a file.
    public void Remove(string file)
    {
        if (file == Project.Entry || ReadOnly.Contains(file) || !Project.Files.Remove(file, out var old)) return;
        Record(new CodebaseAction.Edit(file, 0, CodebaseWorkLog.LineChanges(old, "").Removed));
    }

    /// The person pasted `pasted` into `file`, which now reads `text`. The paste is the assistant's when it matches one of its
    /// code blocks; the newest reply that has one is named.
    public int? Paste(string pasted, string into, string text)
    {
        if (ReadOnly.Contains(into)) return null;
        Project.Files[into] = text;
        var source = Enumerable.Reverse(Chat).FirstOrDefault(turn =>
            turn.ReplyLine is not null && turn.Reply.CodeBlocks.Any(block => CodebasePasteMatch.Matches(pasted, block)))?.ReplyLine;
        var lines = CodebaseReply.Lines(pasted.Trim(CodebaseReply.Newlines)).Length;
        var line = Record(new CodebaseAction.Paste(into, lines, source));
        Pasted[line] = pasted;
        return source;
    }

    /// Copy on a reply's code block: its text, logged.
    public string? Copy(int turn, int block)
    {
        if (Chat.FirstOrDefault(t => t.Id == turn) is not { } found || found.ReplyLine is not { } reply
            || block < 0 || block >= found.Reply.CodeBlocks.Count) return null;
        var text = found.Reply.CodeBlocks[block];
        Record(new CodebaseAction.Copy(reply, block, CodebaseReply.Lines(text).Length));
        return text;
    }

    /// A turn of the Interview transcript.
    public void Say(CodebaseAction.Speaker who, string text)
    {
        Record(new CodebaseAction.Say(who, text));
    }

    // MARK: - Run and Submit

    /// Runs what the round shows: the open phases' examples, and an open scale or speed-up phase's large tests. A run that
    /// passes all of them opens the next phase. The hidden edge tests wait for Finish. Null when no open phase has tests (only an
    /// explain phase is open), a run is already going, or Finish has judged.
    public async Task<CodebaseRun?> Run()
    {
        var open = Progress.OpenTestPhases;
        if (IsRunning || Verdict is not null || open.LastOrDefault() is not { } newest) return null;
        var ids = open.Select(p => p.Id).ToHashSet();
        var run = await Judge(ids, q => q.RoundTests(ids));
        if (run is null) return null;
        var passed = run.Result.TestedCases.Count(c => c.Passed);
        var failed = run.Failures(run.Result.Cases);
        var line = Log.Record(new CodebaseAction.Run(newest.Id, passed, run.Dossier.Tests.Count), run.At, failed.IsEmpty ? null : failed);
        RunMarks.Add(new CodebaseRunMark(
            line, open.Select(p => p.Id).ToList(), run.Result.Cases.Where(c => c.Passed).Select(c => c.TestID).ToList(),
            run.Result.Cases.Where(c => !c.Passed).Select(c => c.TestID).ToList()));
        LastRun = run;
        if (Log.Lines.Count > 0) OnLine?.Invoke(Log.Lines[^1]);
        if (Progress.Record(run.Result, run.Dossier) is { } opened)
        {
            run.Opened = opened.Id;
            LastRun = run;
            Record(new CodebaseAction.PhaseOpened(opened.Id));
        }
        LastRun = run;
        return run;
    }

    /// Assessment's Submit: the examples of its phases and every hidden test of the question, the scale or speed-up phase's
    /// included, though it shows no such phase. Not a run of the open phases, so it opens nothing and isn't a run line.
    public async Task<CodebaseRun> Submit()
    {
        if (!Format.Submits) throw new CodebaseSessionError.NotAnAssessment();
        if (Question.TestsMissing) throw new CodebaseSessionError.HiddenTestsMissing();
        var shown = Phases.Select(p => p.Id).ToHashSet();
        var all = Question.Phases.Where(p => p.Kind.HasTests).Select(p => p.Id).ToHashSet();
        var run = await Judge(all, q => [.. q.Tests(shown, hidden: false), .. q.Tests(all, examples: false)]);
        if (run is null) throw new CodebaseSessionError.Busy();
        Submission = run;
        return run;
    }

    /// Finish: the judge runs every test of the open phases, examples, hidden and large, once. That verdict is what the
    /// record keeps. An assessment's is its Submit: Finish hands the work in first if it wasn't, as an assessment does when
    /// its time ends, and judges nothing more after it. Null without the hidden tests (nothing can count as finished on the
    /// examples alone), with no open phase that has tests, or while a run is going. Not a run line.
    public async Task<CodebaseRun?> Finish()
    {
        if (Format.Submits)
        {
            if (Submission is null)
            {
                try { await Submit(); } catch { }
            }
            return Submission;
        }
        if (Verdict is { } judged) return judged;
        var open = Progress.OpenTestPhases;
        if (Question.TestsMissing || open.Count == 0) return null;
        var ids = open.Select(p => p.Id).ToHashSet();
        Verdict = await Judge(ids, q => q.Tests(ids));
        return Verdict;
    }

    /// The phases the judge passed, in order: Finish's verdict's, or an assessment's Submit's (its own two phases). None before.
    public List<string> PhasesPassed
    {
        get
        {
            if ((Format.Submits ? Submission : Verdict) is not { } judged) return [];
            var passed = judged.Outcomes(Question.Phases).Where(o => o.Passed).Select(o => o.Phase).ToHashSet();
            return Phases.Select(p => p.Id).Where(passed.Contains).ToList();
        }
    }

    private async Task<CodebaseRun?> Judge(HashSet<string> ids, Func<CodebaseQuestion, List<TestCase>> pick)
    {
        if (IsRunning) return null;
        IsRunning = true;
        try
        {
            var started = Now;
            if (Question.IsApp) return await JudgeApp(ids, pick(Question), started);
            List<TestCase> tests;
            ProblemDossier dossier;
            try
            {
                var q = await InflatedQuestion();
                tests = pick(q);
                dossier = q.DossierFor(ids, tests);
            }
            catch (Exception error)
            {
                var failed = new RunResult(RunResult.StatusType.InternalError, Language, [], 0, error.Message);
                var shown = pick(Question);
                return new CodebaseRun(failed.Covering(shown), Question.DossierFor(ids, shown), started);
            }
            var result = await runner.Run(Project, dossier, tests);
            return new CodebaseRun(result, dossier, started);
        }
        finally { IsRunning = false; }
    }

    /// An app task's run: the framework runs the visible test files, and the hidden ones when `tests` has a hidden test.
    private async Task<CodebaseRun> JudgeApp(HashSet<string> ids, List<TestCase> tests, double started)
    {
        var dossier = Question.DossierFor(ids, tests);
        if (Framework is not { } framework)
        {
            var failed = new RunResult(RunResult.StatusType.Unavailable, Language, [], 0, $"This task doesn't come in {Language.DisplayName}.");
            return new CodebaseRun(failed.Covering(tests), dossier, started, report: AppReport.Unavailable(failed.Message ?? ""));
        }
        var hidden = tests.Any(t => !t.Visible) ? Question.HiddenFiles : null;
        var sent = CodebaseAppRun.Files(Project, Question.Start.GetValueOrDefault(Language), framework, hidden);
        var report = await runner.Run(sent.Files, framework.Id, sent.Tests);
        if (hidden is not null) report = CodebaseAppRun.WithHiddenTests(report);
        return new CodebaseRun(CodebaseAppRun.Result(report, tests, Language), dossier, started, report: report);
    }

    private async Task<CodebaseQuestion> InflatedQuestion()
    {
        if (runnable is { } ready) return ready;
        var q = Question;
        var inflated = await Task.Run(() => q.Inflated());
        runnable = inflated;
        return inflated;
    }

    // MARK: - Explain

    /// An answer to an explain question; empty clears it. The next phase opens once every question of the phase has one.
    public void Answer(string id, string text)
    {
        if (!Question.Explain.Any(q => q.Id == id)) throw new CodebaseSessionError.UnknownQuestion(id);
        if (Progress.Answer(id, text) is { } opened) Record(new CodebaseAction.PhaseOpened(opened.Id));
    }

    /// On your own: an answered question's key, as a card's Reveal shows one. Null in a With AI format, whose answers wait for
    /// the review after Finish, and before an answer.
    public async Task<string?> RevealKey(string @for)
    {
        if (Format != CodebaseFormat.OnYourOwn || !Progress.Answers.ContainsKey(@for) || heldBack is not { } load) return null;
        if (RevealedKeys.TryGetValue(@for, out var shown)) return shown;
        var key = (await load()).Rendered(Language, Original.Names).Key(@for);
        if (key is not null) RevealedKeys[@for] = key;
        return key;
    }

    // MARK: - The assistant

    /// Picks the model the next prompt goes to. Strong only where the format allows it.
    public void Choose(CodebaseAssistantModel next)
    {
        if (Rights is not { } rights) throw new CodebaseSessionError.NoAssistant();
        if (!(next == CodebaseAssistantModel.Fast || (rights.StrongOnRequest && assistant?.Strong is not null))) throw new CodebaseSessionError.StrongNotAllowed();
        if (next == Model) return;
        Model = next;
        Record(new CodebaseAction.ModelSwitched(next));
    }

    /// The model and client a turn goes to: the strong one only where the format allows it and it is picked.
    private static (CodebaseAssistantModel Model, CodebaseAssistantModels.Choice Choice) Chosen(
        CodebaseAssistantModel wanted, CodebaseAssistantRights rights, CodebaseAssistantModels assistant) =>
        wanted == CodebaseAssistantModel.Strong && rights.StrongOnRequest
            ? (assistant.Strong is { } strong ? (CodebaseAssistantModel.Strong, strong) : (CodebaseAssistantModel.Fast, assistant.Fast))
            : (CodebaseAssistantModel.Fast, assistant.Fast);

    /// What a request sends for `current`: the earlier turns, the finished ones before `end`, each with what was attached to it, its
    /// lookups and its reply as the model wrote it, and the message being answered. Blocks older than the last few turns go as
    /// one-line notes (`CodebaseContext.Messages`).
    private (List<CodebaseAssistantPrompt.Turn> History, string Prompt) RequestTurns(int end, CodebaseChatTurn current)
    {
        // A turn with nothing written (a reply that never came) is never sent back: an empty assistant message is refused.
        var done = Chat.Take(end).Where(turn => turn.State is CodebaseChatTurn.StateType.Done && turn.Raw.Length > 0).ToList();
        var texts = CodebaseContext.Messages([.. done.Select(t => (t.Prompt, t.Attached)), (current.Prompt, current.Attached)]);
        var history = done.Select((turn, i) => new CodebaseAssistantPrompt.Turn(texts[i], turn.Raw, turn.Lookups)).ToList();
        return (history, texts[^1]);
    }

    /// What `attachments` send now, each logged against `prompt`: what the newest finished block of the same thing says already
    /// goes as a note, and two chips that send the same lines send them once.
    private List<CodebaseAttached> Attach(List<CodebaseAttachment> attachments, int prompt, CodebaseAssistantRights rights)
    {
        var finished = Chat.Where(t => t.State is CodebaseChatTurn.StateType.Done).ToList();
        var earlier = finished.SelectMany(t => t.Attached).ToList();
        var turn = finished.Count + 1;
        List<CodebaseAttached> output = [];
        HashSet<string> seen = [];
        foreach (var attachment in attachments)
        {
            if (CodebaseContext.Attach(attachment, Project, rights.ReadLines, turn) is not { } fresh
                || !seen.Add($"{fresh.Kind}|{fresh.Target}|{fresh.From ?? 0}|{fresh.To ?? 0}|{fresh.Body}")
                || CodebaseContext.Attach(attachment, Project, rights.ReadLines, turn, earlier) is not { } one) continue;
            one.LogLine = Record(one.Action(prompt));
            output.Add(one);
        }
        return output;
    }

    /// Sends a prompt with the brief and the list of files, and what the person attached (`attaching`): a file's text, lines or a
    /// failing test, sent with the prompt and logged after it. The assistant may look things up first: a reply that is a lookup
    /// line is run on the files as they are now, kept in the turn and logged, and the model is asked again, until it answers or
    /// its lookups are spent. The answer streams into `Chat`, cut where the format's rights say. A reply that stops at the
    /// output limit is kept and marked `Cut`; `ContinueReply` carries it on.
    public async Task<CodebaseChatTurn> Ask(string text, List<CodebaseAttachment>? attaching = null)
    {
        if (Rights is not { } rights || assistant is not { } models) throw new CodebaseSessionError.NoAssistant();
        var prompt = text.Trim();
        if (prompt.Length == 0) throw new CodebaseSessionError.EmptyPrompt();
        if (IsAsking) throw new CodebaseSessionError.Busy();
        var used = Chosen(Model, rights, models);
        IsAsking = true;
        try
        {
            var brief = CodebaseAssistantPrompt.Brief(Question, Progress.Open);
            var promptLine = Record(new CodebaseAction.Prompt(used.Model, prompt.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length));
            var attached = Attach(attaching ?? [], promptLine, rights);
            Chat.Add(new CodebaseChatTurn(
                promptLine, prompt, used.Model, new CodebaseReply("", rights.CodeBlockLines), new CodebaseChatTurn.StateType.Streaming(), attached: attached));
            var index = Chat.Count - 1;
            var (history, sent) = RequestTurns(index, Chat[index]);
            // Lookups asked for after the last ones allowed: not run; the model is told none are left, and what comes next is the answer.
            string? pending = null;
            while (true)
            {
                var request = CodebaseAssistantPrompt.Request(
                    rights, brief, Project, history, sent, used.Choice.Model, used.Choice.Effort, lookups: Chat[index].Lookups);
                if (pending is { } asked)
                {
                    request = request with { Messages = [.. request.Messages, ChatMessage.Assistant(asked), ChatMessage.User(CodebaseAssistantPrompt.LookupsSpent())] };
                }
                await Receive(request, used.Choice.Client, index, rights, after: "", lookups: pending is null);
                var lines = CodebaseLookup.LookupLines(Chat[index].Raw);
                if (pending is not null || lines.Count == 0) break;
                if (CodebaseLookup.Spent(Chat[index].Lookups))
                {
                    pending = string.Join("\n", lines);
                }
                else
                {
                    LookUp(lines, index, promptLine, rights);
                }
            }
            Chat[index].ReplyLine = Record(new CodebaseAction.Reply(promptLine, Chat[index].Reply.LineCount, Chat[index].Reply.CodeLineCount));
            return Chat[index] with { };
        }
        finally { IsAsking = false; }
    }

    /// Runs the lookups `lines` ask for on the project as it is now (`CodebaseLookup.Round`), keeps them in the turn, logs them,
    /// and clears the reply for the next call. The round that spends the last lookup or the last round tells the model so.
    private void LookUp(List<string> lines, int index, int promptLine, CodebaseAssistantRights rights)
    {
        var round = CodebaseLookup.RunRound(lines, Chat[index].Lookups, Project, rights.ReadLines, CodebaseAssistantPrompt.LookupsSpent());
        foreach (var lookup in round)
        {
            if (lookup.Action(promptLine) is { } action) lookup.LogLine = Record(action);
            Chat[index].Lookups = [.. Chat[index].Lookups, lookup];
        }
        Chat[index].Raw = "";
        Chat[index].Reply = new CodebaseReply("", rights.CodeBlockLines);
        Chat[index].Cut = null;
        Chat[index].State = new CodebaseChatTurn.StateType.Streaming();
    }

    /// Carries on the newest reply if it was cut short: the model is asked to go on from where it stopped, and what it writes
    /// is added to that same reply. The work log's line for the reply grows with it.
    public async Task<CodebaseChatTurn> ContinueReply()
    {
        if (Rights is not { } rights || assistant is not { } models) throw new CodebaseSessionError.NoAssistant();
        if (IsAsking) throw new CodebaseSessionError.Busy();
        if (Chat.Count == 0 || Chat[^1].Cut is null || Chat[^1].State is not CodebaseChatTurn.StateType.Done || Chat[^1].Raw.Length == 0)
            throw new CodebaseSessionError.NothingToContinue();
        var index = Chat.Count - 1;
        var used = Chosen(Chat[index].Model, rights, models);
        IsAsking = true;
        try
        {
            var turn = Chat[index] with { };
            var (history, sent) = RequestTurns(index, turn);
            var request = CodebaseAssistantPrompt.Request(
                rights, CodebaseAssistantPrompt.Brief(Question, Progress.Open), Project, history, sent, used.Choice.Model,
                used.Choice.Effort, continuing: turn.Raw, lookups: turn.Lookups);
            await Receive(request, used.Choice.Client, index, rights, after: turn.Raw, lookups: false);
            if (Chat[index].ReplyLine is { } line)
            {
                Log.ExtendReply(line, Chat[index].Reply.LineCount, Chat[index].Reply.CodeLineCount);
                if (Log.Lines.FirstOrDefault(l => l.Id == line) is { } grown) OnLine?.Invoke(grown);
            }
            return Chat[index] with { };
        }
        finally { IsAsking = false; }
    }

    /// Streams one reply (or the rest of one, after `before`) into `Chat[index]` and reads its stop reason: stopped at the limit
    /// is kept and marked cut, a refusal is dropped, a stream that fails keeps what the turn had before it began. With `lookups`,
    /// a reply that may still turn out to be a lookup line isn't shown while it streams.
    private async Task Receive(ChatRequest request, IChatModel client, int index, CodebaseAssistantRights rights, string after, bool lookups)
    {
        var before = after;
        var wasCut = Chat[index].Cut;
        if (before.Length != 0) { Chat[index].State = new CodebaseChatTurn.StateType.Streaming(); Chat[index].Cut = null; }
        var written = "";
        ChatCompletion.StopReasonType? stop = null;
        void Show()
        {
            var raw = before + written;
            Chat[index].Raw = raw;
            var hidden = lookups && before.Length == 0 && CodebaseLookup.MayBeLookup(raw);
            Chat[index].Reply = new CodebaseReply(hidden ? "" : raw, rights.CodeBlockLines);
        }
        try
        {
            await foreach (var @event in client.Stream(request))
            {
                switch (@event)
                {
                    case ChatEvent.TextDelta delta:
                        written += delta.Value;
                        Show();
                        // A reply that has asked for all its lookups is read no further: leaving the stream ends the call, so what
                        // the model would write after them is neither waited for nor, where the route stops on a closed stream, paid.
                        if (lookups && before.Length == 0 && CodebaseLookup.LookupsComplete(written))
                        {
                            stop = ChatCompletion.StopReasonType.StopSequence;
                        }
                        break;
                    case ChatEvent.Completed completed:
                        if (completed.Value.Text.Length != 0) written = completed.Value.Text;
                        stop = completed.Value.StopReason;
                        break;
                    case ChatEvent.FirstByte:
                        break;
                }
                if (stop == ChatCompletion.StopReasonType.StopSequence && @event is ChatEvent.TextDelta) break;
            }
        }
        catch (Exception error)
        {
            if (before.Length == 0)
            {
                Chat[index].State = new CodebaseChatTurn.StateType.Failed(error.Message);
            }
            else
            {
                written = "";
                Show();
                Chat[index].State = new CodebaseChatTurn.StateType.Done();
                Chat[index].Cut = wasCut;
            }
            throw;
        }
        if (stop == ChatCompletion.StopReasonType.Refusal)
        {
            // The API says to drop a refusal's partial text unread.
            written = "";
            Show();
            if (before.Length == 0)
            {
                Chat[index].State = new CodebaseChatTurn.StateType.Failed(new CodebaseSessionError.Declined().Message);
            }
            else
            {
                Chat[index].State = new CodebaseChatTurn.StateType.Done();
                Chat[index].Cut = wasCut;
            }
            throw new CodebaseSessionError.Declined();
        }
        Show();
        var blank = written.Trim().Length == 0;
        if (blank && (stop != ChatCompletion.StopReasonType.EndTurn || before.Length != 0))
        {
            // Nothing came, whatever the reason: a first reply fails, and a continuation that adds nothing leaves the reply as it was,
            // still marked, so Continue stays and the person is told.
            CodebaseSessionError why = stop == ChatCompletion.StopReasonType.MaxTokens
                ? new CodebaseSessionError.OutOfRoom() : new CodebaseSessionError.StoppedEmpty();
            if (before.Length == 0)
            {
                Chat[index].State = new CodebaseChatTurn.StateType.Failed(why.Message);
            }
            else
            {
                Chat[index].State = new CodebaseChatTurn.StateType.Done();
                Chat[index].Cut = wasCut;
            }
            throw why;
        }
        // Anything but a finished turn, or a stream that sent no ending, is a reply that may stop short of its end.
        Chat[index].Cut = stop == ChatCompletion.StopReasonType.MaxTokens ? CodebaseChatTurn.CutType.Limit
            : stop == ChatCompletion.StopReasonType.EndTurn ? null : CodebaseChatTurn.CutType.Early;
        Chat[index].State = new CodebaseChatTurn.StateType.Done();
    }

    // MARK: - Resuming

    /// A kept practice brought back into this new session, as `Attempt()` saved it: the files, the phases open and the gate's passed
    /// ones (`gatePassed`, which the attempt's own `PhasesPassed`, the judge's, doesn't keep), the answers, the chat, the work log,
    /// the runs so far, Submit's verdict, the keys already shown and the model picked. The clock carries on from the attempt's time. A
    /// reply that was still coming when it was kept ends there: cut short, with its reply line, so Continue carries it on, or, with
    /// nothing written yet, failed, so it is asked again and never sent back. Throws when the attempt is another question's,
    /// format's or language's, or this session has already begun.
    public void Resume(CodebaseAttempt from, List<string> gatePassed, Dictionary<string, string>? revealedKeys = null)
    {
        var attempt = from;
        if (!(attempt.Question == Question.Id && attempt.Format == Format && attempt.Language == Language && attempt.Project.Language == Language
              && Log.Lines.Count == 0 && Chat.Count == 0 && LastRun is null && !IsRunning && !IsAsking))
            throw new CodebaseSessionError.NotThisAttempt();
        Project = attempt.Project with { Files = new Dictionary<string, string>(attempt.Project.Files) };
        Progress.Restore(attempt.PhasesOpened.Count, gatePassed, attempt.Answers);
        Log = new CodebaseWorkLog([.. attempt.Log]);
        Chat = attempt.Chat.Select(turn =>
        {
            if (turn.State is not CodebaseChatTurn.StateType.Streaming) return turn with { };
            if (turn.Raw.Length == 0) return turn with { State = new CodebaseChatTurn.StateType.Failed(new CodebaseSessionError.StoppedEmpty().Message) };
            var kept = turn with { State = new CodebaseChatTurn.StateType.Done(), Cut = CodebaseChatTurn.CutType.Early };
            kept.ReplyLine ??= Log.Record(new CodebaseAction.Reply(turn.Id, turn.Reply.LineCount, turn.Reply.CodeLineCount), attempt.Seconds);
            return kept;
        }).ToList();
        Pasted = attempt.Pasted is { } pasted ? new Dictionary<int, string>(pasted) : [];
        RunMarks = attempt.Runs is { } runs ? [.. runs] : [];
        if (attempt.LastRun is { } kept)
        {
            // The dossier that run used: the phases open then, and what a Run of them judges.
            var ids = (RunMarks.Count > 0 ? RunMarks[^1].Phases : kept.Phases.Select(p => p.Stage)).ToHashSet();
            LastRun = new CodebaseRun(kept.Result, Question.DossierFor(ids, Question.RoundTests(ids)), kept.At);
        }
        if (attempt.Submission is { } submitted)
        {
            var all = Question.Phases.Where(p => p.Kind.HasTests).Select(p => p.Id).ToHashSet();
            Submission = new CodebaseRun(submitted.Result, Question.DossierFor(all, Question.Tests(all)), submitted.At);
        }
        var picked = attempt.Log.AsEnumerable().Reverse().Select(line => line.Action is CodebaseAction.ModelSwitched s ? (CodebaseAssistantModel?)s.To : null)
            .FirstOrDefault(m => m is not null);
        if (picked is { } model && Rights is { } rights && (model == CodebaseAssistantModel.Fast || (rights.StrongOnRequest && assistant?.Strong is not null)))
            Model = model;
        RevealedKeys = Format == CodebaseFormat.OnYourOwn && revealedKeys is not null ? new Dictionary<string, string>(revealedKeys) : [];
        offset = Math.Max(0, attempt.Seconds) - clock.Now;
    }

    // MARK: - The attempt

    /// Everything to save with the attempt, at `Now` seconds into it (Finish). The phases passed are the judge's (`PhasesPassed`).
    public CodebaseAttempt Attempt()
    {
        var attempt = new CodebaseAttempt(
            Question.Id, Format, Language, Project with { Files = new Dictionary<string, string>(Project.Files) },
            Progress.Open.Select(p => p.Id).ToList(), [.. Progress.Passed], new Dictionary<string, string>(Progress.Answers),
            Chat.Select(turn => turn with { }).ToList(), [.. Log.Lines], pasted: new Dictionary<int, string>(Pasted), runs: [.. RunMarks],
            lastRun: LastRun is { } last ? new CodebaseAttempt.Run(last, Question.Phases) : null,
            submission: Submission is { } submitted ? new CodebaseAttempt.Run(submitted, Question.Phases) : null, seconds: Now);
        attempt.PhasesPassed = PhasesPassed;
        attempt.Verdict = Verdict is { } verdict ? new CodebaseAttempt.Run(verdict, Question.Phases) : null;
        return attempt;
    }
}

/// A Codebase attempt as it is saved (`codebase.json` beside the work log).
public sealed record CodebaseAttempt
{
    /// A run as the record keeps it: per phase, without the tests' inputs, which the question has.
    public sealed record Run
    {
        [JsonRequired] public RunResult.StatusType Status { get; set; }
        [JsonRequired] public List<BuildStageTally> Phases { get; set; } = null!;
        /// Seconds into the session.
        [JsonRequired] public double At { get; set; }
        [JsonRequired] public RunResult Result { get; set; } = null!;
        /// Per phase, examples, hidden and large tests counted apart; null in a record saved before Finish judged.
        public List<CodebasePhaseOutcome>? Outcomes { get; set; }

        public Run(CodebaseRun run, List<CodebasePhase> order)
        {
            Status = run.Result.Status;
            Phases = run.Tallies(order);
            Outcomes = run.Outcomes(order);
            At = run.At;
            // A large test's inputs and answer run to megabytes; the record needs only whether it passed.
            var large = run.Dossier.Tests.Where(t => t.TimeMs is not null || !t.Visible).Select(t => t.Id).ToHashSet();
            var timed = run.Dossier.Tests.Where(t => t.TimeMs is not null).Select(t => t.Id).ToHashSet();
            Result = run.Result with
            {
                Cases = run.Result.Cases.Select(c =>
                    !large.Contains(c.TestID) ? c : c with { Args = [], Actual = timed.Contains(c.TestID) ? null : c.Actual }).ToList(),
            };
        }

        [JsonConstructor] internal Run() { }
    }

    [JsonRequired] public string Question { get; set; } = null!;
    [JsonRequired] public CodebaseFormat Format { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public BuildProject Project { get; set; } = null!;
    [JsonRequired] public List<string> PhasesOpened { get; set; } = null!;
    [JsonRequired] public List<string> PhasesPassed { get; set; } = null!;
    [JsonRequired] public Dictionary<string, string> Answers { get; set; } = null!;
    [JsonRequired] public List<CodebaseChatTurn> Chat { get; set; } = null!;
    [JsonRequired] public List<CodebaseWorkLogLine> Log { get; set; } = null!;
    /// The last run of the round: examples, and a scale or speed-up phase's large tests.
    public Run? LastRun { get; set; }
    public Run? Submission { get; set; }
    /// Seconds from the start to when this was taken.
    [JsonRequired] public double Seconds { get; set; }
    /// Paste line id -> the text pasted; null in an attempt saved before the review.
    public Dictionary<int, string>? Pasted { get; set; }
    /// Every run's tests that passed and failed; null in an attempt saved before the review.
    public List<CodebaseRunMark>? Runs { get; set; }

    public CodebaseAttempt(
        string question, CodebaseFormat format, CodeLanguage language, BuildProject project, List<string> phasesOpened,
        List<string> phasesPassed, Dictionary<string, string> answers, List<CodebaseChatTurn> chat, List<CodebaseWorkLogLine> log,
        Dictionary<int, string>? pasted = null, List<CodebaseRunMark>? runs = null, Run? lastRun = null, Run? submission = null,
        double seconds = 0)
    {
        Question = question; Format = format; Language = language; Project = project;
        PhasesOpened = phasesOpened; PhasesPassed = phasesPassed; Answers = answers; Chat = chat; Log = log;
        Pasted = pasted; Runs = runs; LastRun = lastRun; Submission = submission; Seconds = seconds;
    }

    [JsonConstructor] internal CodebaseAttempt() { }

    /// Finish's verdict on every test of the open phases; null in an assessment, before Finish, or without the hidden tests.
    public Run? Verdict { get; set; }

    /// The work log as `formats/worklog.schema.json` lines.
    [JsonIgnore] public CodebaseWorkLog WorkLog => new([.. Log]);
}

/// One run of the open phases as the review's measures read it: its work log line and the tests that passed and failed. Kept with
/// the attempt, never shown: the ids of hidden tests name the edge each checks.
public sealed record CodebaseRunMark
{
    [JsonRequired] public int Line { get; set; }
    [JsonRequired] public List<string> Phases { get; set; } = null!;
    [JsonRequired] public List<string> Passed { get; set; } = null!;
    [JsonRequired] public List<string> Failed { get; set; } = null!;

    public CodebaseRunMark(int line, List<string> phases, List<string> passed, List<string> failed)
    {
        Line = line; Phases = phases; Passed = passed; Failed = failed;
    }

    [JsonConstructor] internal CodebaseRunMark() { }
}
