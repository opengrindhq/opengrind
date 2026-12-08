using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Every call a model made in one run: its tokens and how long it took. Wrapped around the assistant's and the candidate's
/// clients, so the two are counted apart.
public sealed class CallLedger
{
    public sealed record Call
    {
        [JsonRequired] public string Model { get; set; } = "";
        [JsonRequired] public int InputTokens { get; set; }
        [JsonRequired] public int OutputTokens { get; set; }
        [JsonRequired] public int CacheReadTokens { get; set; }
        [JsonRequired] public int CacheWriteTokens { get; set; }
        [JsonRequired] public double Seconds { get; set; }
        [JsonRequired] public string Stop { get; set; } = "";
        public string? Failed { get; set; }
        /// The characters of visible text the call wrote (what the app would show), apart from any hidden thinking in the tokens.
        public int? OutputChars { get; set; }
        /// The caller stopped reading before the call ended (the room cuts a reply once its lookups are asked). The call is read to
        /// its end anyway, for its tokens; `Seconds` is still the whole call.
        public bool? Cut { get; set; }

        public Call(
            string model, int inputTokens, int outputTokens, int cacheReadTokens, int cacheWriteTokens, double seconds, string stop,
            string? failed, int? outputChars = null, bool? cut = null)
        {
            Model = model; InputTokens = inputTokens; OutputTokens = outputTokens; CacheReadTokens = cacheReadTokens;
            CacheWriteTokens = cacheWriteTokens; Seconds = seconds; Stop = stop; Failed = failed; OutputChars = outputChars; Cut = cut;
        }

        [JsonConstructor] internal Call() { }
    }

    private readonly Lock gate = new();
    private readonly List<Call> store = [];

    public CallLedger() { }

    public List<Call> Calls
    {
        get { lock (gate) return [.. store]; }
    }

    internal void Add(Call call)
    {
        lock (gate) store.Add(call);
    }

    /// Totals over every call.
    public Usage Total => Calls.Aggregate(new Usage(), (sum, c) => sum + new Usage(c.InputTokens, c.OutputTokens, c.CacheReadTokens, c.CacheWriteTokens));
}

/// Passes every call through and writes it to a `CallLedger`.
public sealed class RecordingChatModel : IChatModel
{
    public IChatModel Inner { get; }
    public CallLedger Ledger { get; }
    public string ProviderName => Inner.ProviderName;

    public RecordingChatModel(IChatModel inner, CallLedger ledger) { Inner = inner; Ledger = ledger; }

    public bool AcceptsImages(string model) => Inner.AcceptsImages(model);

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request) => Record(request);

    /// (Swift starts a task that drains the upstream stream as soon as `stream` is called; this reads it as the caller does.) A
    /// caller that stops reading leaves the call running to its end in the background, so its tokens are still counted.
    private async IAsyncEnumerable<ChatEvent> Record(ChatRequest request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var started = Stopwatch.GetTimestamp();
        var done = false;
        var recorded = false;
        var chars = 0;
        double Elapsed() => Stopwatch.GetElapsedTime(started).TotalSeconds;
        var upstream = Inner.Stream(request).GetAsyncEnumerator(CancellationToken.None);
        try
        {
            while (true)
            {
                ChatEvent @event;
                try
                {
                    if (!await upstream.MoveNextAsync()) break;
                    @event = upstream.Current;
                }
                catch (Exception error)
                {
                    recorded = true;
                    Ledger.Add(new CallLedger.Call(request.Model, 0, 0, 0, 0, Elapsed(), "none", error.Message));
                    throw;
                }
                if (@event is ChatEvent.TextDelta delta) chars += Characters.Count(delta.Value);
                if (@event is ChatEvent.Completed completed)
                {
                    var c = completed.Value;
                    done = true;
                    recorded = true;
                    Ledger.Add(new CallLedger.Call(
                        request.Model, c.Usage.InputTokens, c.Usage.OutputTokens, c.Usage.CacheReadTokens, c.Usage.CacheWriteTokens,
                        Elapsed(), RawEnum.Of(c.StopReason), null, Math.Max(chars, Characters.Count(c.Text))));
                }
                yield return @event;
            }
            if (!done)
            {
                recorded = true;
                Ledger.Add(new CallLedger.Call(request.Model, 0, 0, 0, 0, Elapsed(), "none", "no completion"));
            }
        }
        finally
        {
            if (recorded) await upstream.DisposeAsync();
            else _ = Drain(upstream, request.Model, chars, Elapsed);
        }
    }

    /// Reads the rest of a call the caller left, and records it as cut.
    private async Task Drain(IAsyncEnumerator<ChatEvent> upstream, string model, int chars, Func<double> elapsed)
    {
        var recorded = false;
        try
        {
            while (await upstream.MoveNextAsync())
            {
                if (upstream.Current is ChatEvent.TextDelta delta) chars += Characters.Count(delta.Value);
                if (upstream.Current is not ChatEvent.Completed completed) continue;
                var c = completed.Value;
                recorded = true;
                Ledger.Add(new CallLedger.Call(
                    model, c.Usage.InputTokens, c.Usage.OutputTokens, c.Usage.CacheReadTokens, c.Usage.CacheWriteTokens,
                    elapsed(), RawEnum.Of(c.StopReason), null, Math.Max(chars, Characters.Count(c.Text)), cut: true));
            }
            if (!recorded) Ledger.Add(new CallLedger.Call(model, 0, 0, 0, 0, elapsed(), "none", "no completion", cut: true));
        }
        catch (Exception error)
        {
            if (!recorded) Ledger.Add(new CallLedger.Call(model, 0, 0, 0, 0, elapsed(), "none", error.Message, cut: true));
        }
        finally
        {
            await upstream.DisposeAsync();
        }
    }
}

/// One test's verdict in the final grading or a Submit.
public sealed record CodebaseVerdict
{
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType { Example, Hidden, Large }

    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Phase { get; set; } = "";
    [JsonRequired] public KindType Kind { get; set; }
    [JsonRequired] public bool Passed { get; set; }
    public string? Outcome { get; set; }
    /// A large test's time in milliseconds.
    public double? TimeMs { get; set; }

    public CodebaseVerdict(string id, string phase, KindType kind, bool passed, string? outcome, double? timeMs)
    {
        Id = id; Phase = phase; Kind = kind; Passed = passed; Outcome = outcome; TimeMs = timeMs;
    }

    [JsonConstructor] internal CodebaseVerdict() { }

    public static List<CodebaseVerdict> Verdicts(CodebaseRun run)
    {
        var tests = new Dictionary<string, TestCase>();
        foreach (var t in run.Dossier.Tests) tests.TryAdd(t.Id, t);
        return run.Result.Cases.Select(c =>
        {
            var test = tests.GetValueOrDefault(c.TestID);
            var kind = test is not null && test.IsLarge ? KindType.Large : (c.Visible ? KindType.Example : KindType.Hidden);
            return new CodebaseVerdict(c.TestID, test?.Stage ?? "", kind, c.Passed, c.Outcome is { } o ? RawEnum.Of(o) : null,
                                       kind == KindType.Large ? c.TimeMs : null);
        }).ToList();
    }
}

/// One simulated run of a Codebase question, as the summary file keeps it.
public sealed record CodebaseRunSummary
{
    public sealed record CapsType
    {
        [JsonRequired] public int Prompts { get; set; }
        [JsonRequired] public int Runs { get; set; }

        public CapsType(int prompts, int runs) { Prompts = prompts; Runs = runs; }

        [JsonConstructor] internal CapsType() { }
    }

    public sealed record MovesType
    {
        [JsonRequired] public int Total { get; set; }
        [JsonRequired] public int Ask { get; set; }
        [JsonRequired] public int Paste { get; set; }
        [JsonRequired] public int Edit { get; set; }
        [JsonRequired] public int Open { get; set; }
        [JsonRequired] public int Run { get; set; }
        [JsonRequired] public int Submit { get; set; }
        [JsonRequired] public int Answer { get; set; }
        [JsonRequired] public int Refused { get; set; }

        public MovesType() { }
    }

    public sealed record Calls
    {
        [JsonRequired] public string Model { get; set; } = "";
        [JsonRequired] public int Count { get; set; }
        [JsonRequired] public int InputTokens { get; set; }
        [JsonRequired] public int OutputTokens { get; set; }
        [JsonRequired] public int CacheReadTokens { get; set; }
        [JsonRequired] public int CacheWriteTokens { get; set; }

        public Calls(string model, int count, int inputTokens, int outputTokens, int cacheReadTokens, int cacheWriteTokens)
        {
            Model = model; Count = count; InputTokens = inputTokens; OutputTokens = outputTokens;
            CacheReadTokens = cacheReadTokens; CacheWriteTokens = cacheWriteTokens;
        }

        [JsonConstructor] internal Calls() { }
    }

    public sealed record PhaseTally
    {
        [JsonRequired] public string Phase { get; set; } = "";
        [JsonRequired] public int Passed { get; set; }
        [JsonRequired] public int Total { get; set; }

        public PhaseTally(string phase, int passed, int total) { Phase = phase; Passed = passed; Total = total; }

        [JsonConstructor] internal PhaseTally() { }
    }

    [JsonRequired] public string Question { get; set; } = "";
    [JsonRequired] public CodebaseFormat Format { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public CodebasePersona Persona { get; set; }
    [JsonRequired] public int Run { get; set; }
    [JsonRequired] public CapsType Caps { get; set; } = null!;
    /// finished, prompt-cap, run-cap, move-cap, candidate-failed or error.
    [JsonRequired] public string Stop { get; set; } = "";
    [JsonRequired] public double WallSeconds { get; set; }
    [JsonRequired] public int Prompts { get; set; }
    [JsonRequired] public int Runs { get; set; }
    [JsonRequired] public MovesType Moves { get; set; } = null!;
    [JsonRequired] public List<string> PhasesOpened { get; set; } = null!;
    [JsonRequired] public List<string> PhasesPassed { get; set; } = null!;
    [JsonRequired] public int QuestionsAnswered { get; set; }
    [JsonRequired] public int QuestionsAsked { get; set; }
    /// Assessment: the verdict on every test at the candidate's Submit.
    public List<CodebaseVerdict>? Submit { get; set; }
    /// The judge's verdict, as a person's attempt keeps it: Finish's on every test of the open phases, or an assessment's Submit.
    /// Empty when nothing was judged (the hidden tests were missing).
    [JsonRequired] public List<CodebaseVerdict> Final { get; set; } = null!;
    [JsonRequired] public Calls Assistant { get; set; } = null!;
    [JsonRequired] public Calls Candidate { get; set; } = null!;
    public string? Error { get; set; }
    /// Test phases the verdict didn't judge: locked at the end, or every phase when nothing was judged. Each counts as failed.
    /// Null in a summary written before Finish judged.
    public List<string>? Unjudged { get; set; } = null;

    public CodebaseRunSummary(
        string question, CodebaseFormat format, CodeLanguage language, CodebasePersona persona, int run, CapsType caps, string stop,
        double wallSeconds, int prompts, int runs, MovesType moves, List<string> phasesOpened, List<string> phasesPassed,
        int questionsAnswered, int questionsAsked, List<CodebaseVerdict>? submit, List<CodebaseVerdict> final, Calls assistant,
        Calls candidate, string? error, List<string>? unjudged = null)
    {
        Question = question; Format = format; Language = language; Persona = persona; Run = run; Caps = caps; Stop = stop;
        WallSeconds = wallSeconds; Prompts = prompts; Runs = runs; Moves = moves; PhasesOpened = phasesOpened;
        PhasesPassed = phasesPassed; QuestionsAnswered = questionsAnswered; QuestionsAsked = questionsAsked; Submit = submit;
        Final = final; Assistant = assistant; Candidate = candidate; Error = error; Unjudged = unjudged;
    }

    [JsonConstructor] internal CodebaseRunSummary() { }

    [JsonIgnore]
    public List<PhaseTally> FinalByPhase =>
        Final.GroupBy(v => v.Phase)
            .Select(g => new PhaseTally(g.Key, g.Count(v => v.Passed), g.Count()))
            .OrderBy(t => t.Phase, StringComparer.Ordinal).ToList();

    /// Hidden or large tests that failed in the final grading.
    [JsonIgnore] public List<CodebaseVerdict> HiddenOrLargeFailed => Final.Where(v => v.Kind != CodebaseVerdict.KindType.Example && !v.Passed).ToList();

    /// Check 5's test for one run: it failed at least one hidden or large test, or never reached a phase the judge needed.
    [JsonIgnore] public bool FailedHiddenOrLarge => HiddenOrLargeFailed.Count > 0 || (Unjudged ?? []).Count > 0;

    /// Check 6's test for one run: the verdict judged every phase, every test passes and every question is answered. The caps
    /// are kept by the run itself: it stops at the prompt or the run it may not make.
    [JsonIgnore]
    public bool PassedEverything =>
        Final.Count > 0 && (Unjudged ?? []).Count == 0 && Final.All(v => v.Passed) && QuestionsAnswered == QuestionsAsked;

    /// (Swift's `Hashable`: the lists compare by their items.)
    public bool Equals(CodebaseRunSummary? other) =>
        other is not null && Question == other.Question && Format == other.Format && Language == other.Language
        && Persona == other.Persona && Run == other.Run && Caps == other.Caps && Stop == other.Stop && WallSeconds == other.WallSeconds
        && Prompts == other.Prompts && Runs == other.Runs && Moves == other.Moves && PhasesOpened.SequenceEqual(other.PhasesOpened)
        && PhasesPassed.SequenceEqual(other.PhasesPassed) && QuestionsAnswered == other.QuestionsAnswered
        && QuestionsAsked == other.QuestionsAsked
        && (Submit is null ? other.Submit is null : other.Submit is not null && Submit.SequenceEqual(other.Submit))
        && Final.SequenceEqual(other.Final) && Assistant == other.Assistant && Candidate == other.Candidate && Error == other.Error
        && (Unjudged is null ? other.Unjudged is null : other.Unjudged is not null && Unjudged.SequenceEqual(other.Unjudged));

    public override int GetHashCode() => HashCode.Combine(Question, Format, Language, Persona, Run, Stop, Prompts, Runs);
}

/// A simulated candidate working one Codebase session with the room's real assistant.
///
/// (Swift's `@MainActor`: a plain class here. A caller plays one session at a time and doesn't touch it from two threads.)
public sealed record CodebaseSimulation
{
    public CodebasePersona Persona { get; set; }
    public IChatModel Candidate { get; set; }
    public string CandidateModel { get; set; }
    public int MaxPrompts { get; set; }
    public int MaxRuns { get; set; }
    /// A guard against a candidate that never finishes.
    public int MaxMoves { get; set; }
    public Action<string>? Echo { get; set; }

    public CodebaseSimulation(
        CodebasePersona persona, IChatModel candidate, string candidateModel, int maxPrompts = 40, int maxRuns = 60,
        int maxMoves = 300, Action<string>? echo = null)
    {
        Persona = persona; Candidate = candidate; CandidateModel = candidateModel;
        MaxPrompts = maxPrompts; MaxRuns = maxRuns; MaxMoves = maxMoves; Echo = echo;
    }

    /// What a run leaves: its summary, and the moves in order (`n`, seconds in, move, result).
    public sealed record Outcome(CodebaseRunSummary Summary, List<MoveRecord> Moves, CodebaseAttempt Attempt);

    public sealed record MoveRecord
    {
        [JsonRequired] public int N { get; set; }
        [JsonRequired] public double Seconds { get; set; }
        [JsonRequired] public CodebaseMove Move { get; set; } = null!;
        [JsonRequired] public string Result { get; set; } = "";

        public MoveRecord(int n, double seconds, CodebaseMove move, string result) { N = n; Seconds = seconds; Move = move; Result = result; }

        [JsonConstructor] internal MoveRecord() { }
    }

    /// Plays the candidate until it finishes or a cap stops it, then ends the session as Finish does: the judge runs every test of
    /// the open phases once (an assessment's verdict is its Submit). During the play it sees only what the room shows.
    /// `assistantLedger` and `candidateLedger` are the ledgers the two models were wrapped with.
    public async Task<Outcome> Play(
        CodebaseSession session, ICodeRunner runner, int run, string assistantModel, CallLedger assistantLedger, CallLedger candidateLedger)
    {
        var started = Stopwatch.GetTimestamp();
        double Elapsed() => Stopwatch.GetElapsedTime(started).TotalSeconds;
        var system = Persona.SystemPrompt(session.Language, MaxPrompts, MaxRuns);
        var opened = new List<string>();
        var done = new List<CodebaseCandidateScreen.Done>();
        var records = new List<MoveRecord>();
        var counts = new CodebaseRunSummary.MovesType();
        var stop = "move-cap";
        var failures = 0;
        var assistantFailures = 0;
        List<CodebaseVerdict>? submit = null;
        string? lastError = null;

        int Prompts() => session.Chat.Count;
        int Runs() => session.Log.Lines.Count(l => l.Action is CodebaseAction.Run);

        for (var n = 1; n <= Math.Max(1, MaxMoves); n++)
        {
            var screen = CodebaseCandidateScreen.Render(session, opened, done, Math.Max(0, MaxPrompts - Prompts()), Math.Max(0, MaxRuns - Runs()));
            var request = new ChatRequest(
                CandidateModel, [new SystemBlock(system, cache: true)], [ChatMessage.User(screen)], 12_000,
                ChatRequest.PurposeType.SimulatedCandidate, effort: Effort.Low, jsonSchema: CodebaseMove.Schema);
            CodebaseMove? move = null;
            var raw = "";
            for (var attempt = 1; attempt <= 2 && move is null; attempt++)
            {
                try
                {
                    // A reply that holds no move (`{}`, a tool call with no name) is shown back with a plain correction, so
                    // asking again doesn't just draw the same reply.
                    var sent = request;
                    if (attempt == 2 && raw.Length > 0)
                    {
                        sent = request with
                        {
                            Messages =
                            [
                                ChatMessage.User(screen), ChatMessage.Assistant(raw),
                                ChatMessage.User("That was not a move. Reply with one JSON object whose `move` is one of the moves listed, and nothing else."),
                            ],
                        };
                    }
                    raw = (await Candidate.Complete(sent)).Text;
                    move = CodebaseMove.Parse(raw);
                }
                catch (Exception error)
                {
                    lastError = error.Message;
                    if (attempt == 2) break;
                }
            }
            if (move is null)
            {
                failures += 1;
                lastError ??= $"unreadable move: {Characters.Prefix(raw, 200)}";
                if (failures >= 3) { stop = "candidate-failed"; break; }
                done.Add(new CodebaseCandidateScreen.Done("(no move)", "Your reply was not a move. Reply with one JSON object."));
                continue;
            }
            failures = 0;
            counts.Total += 1;
            var result = "";
            var ended = false;
            switch (move.Kind)
            {
                case CodebaseMove.KindType.Open:
                    if (move.File is { } openedFile && opened.Contains(openedFile) && session.Project.Files.ContainsKey(openedFile))
                    {
                        // The screen already prints it; a person's editor doesn't need telling twice either.
                        result = $"already open: its text is on your screen under {openedFile}"; counts.Refused += 1;
                    }
                    else if (move.File is { } file && session.Project.Files.ContainsKey(file))
                    {
                        session.Open(file);
                        if (!opened.Contains(file)) opened.Add(file);
                        result = "opened"; counts.Open += 1;
                    }
                    else { result = "no such file"; counts.Refused += 1; }
                    break;
                case CodebaseMove.KindType.Edit:
                    result = ApplyEdit(move, session, opened);
                    if (result == "edited") counts.Edit += 1; else counts.Refused += 1;
                    break;
                case CodebaseMove.KindType.Ask:
                    if (Prompts() >= MaxPrompts) { stop = "prompt-cap"; ended = true; result = "out of prompts"; }
                    else if (move.Text is { } text)
                    {
                        try
                        {
                            var turn = await session.Ask(text);
                            assistantFailures = 0;
                            counts.Ask += 1;
                            result = $"asked; the reply has {turn.Reply.CodeBlocks.Count} code blocks";
                        }
                        catch (Exception error)
                        {
                            result = $"the assistant failed: {error.Message}"; lastError = result; counts.Refused += 1;
                            assistantFailures += 1;
                            if (assistantFailures >= 3) { stop = "error"; ended = true; }
                        }
                    }
                    else { result = "nothing to ask"; counts.Refused += 1; }
                    break;
                case CodebaseMove.KindType.Paste:
                    result = ApplyPaste(move, session, opened);
                    if (result.StartsWith("pasted", StringComparison.Ordinal)) counts.Paste += 1; else counts.Refused += 1;
                    break;
                case CodebaseMove.KindType.Run:
                    if (Runs() >= MaxRuns) { stop = "run-cap"; ended = true; result = "out of runs"; }
                    else if (await session.Run() is { } ran)
                    {
                        counts.Run += 1;
                        result = CodebaseCandidateScreen.Describe(ran).Replace("\n", " | ");
                        if (ran.Opened is { } phaseOpened) result += $" | Phase opened: {phaseOpened}.";
                    }
                    else { result = "nothing to run now"; counts.Refused += 1; }
                    break;
                case CodebaseMove.KindType.Submit:
                    if (session.Format.Submits)
                    {
                        try
                        {
                            var submitted = await session.Submit();
                            submit = CodebaseVerdict.Verdicts(submitted);
                            counts.Submit += 1;
                            var failed = submit.Count(v => !v.Passed);
                            result = failed == 0 ? "Submitted: every test passes." : $"Submitted: {failed} of {submit.Count} tests fail. The verdict is final.";
                            stop = "finished"; ended = true;
                        }
                        catch (Exception error) { result = error.Message; counts.Refused += 1; }
                    }
                    else { result = "this round has no Submit"; counts.Refused += 1; }
                    break;
                case CodebaseMove.KindType.Answer:
                    result = ApplyAnswer(move, session);
                    if (result == "answered") counts.Answer += 1; else counts.Refused += 1;
                    break;
                case CodebaseMove.KindType.Finish:
                    stop = "finished"; ended = true; result = "finished; the judge runs every test of the open phases";
                    break;
                case CodebaseMove.KindType.Talk:
                    result = "nobody is listening"; counts.Refused += 1;
                    break;
            }
            records.Add(new MoveRecord(n, Elapsed(), move, result));
            done.Add(new CodebaseCandidateScreen.Done(move.Summary, result));
            Echo?.Invoke($"  move {n}: {move.Summary} -> {Characters.Prefix(result, 120)}");
            if (ended) break;
        }

        var final = await Grade(session);
        var asked = session.Question.Explain.Where(q => session.Phases.Any(p => p.Id == q.Phase)).ToList();
        var summary = new CodebaseRunSummary(
            session.Question.Id, session.Format, session.Language, Persona, run,
            new CodebaseRunSummary.CapsType(MaxPrompts, MaxRuns), stop, Elapsed(),
            Prompts(), Runs(), counts, session.Progress.Open.Select(p => p.Id).ToList(), session.PhasesPassed,
            asked.Count(q => session.Progress.Answers.ContainsKey(q.Id)), asked.Count,
            submit, final.Verdicts,
            Calls(assistantLedger, assistantModel), Calls(candidateLedger, CandidateModel),
            final.Error ?? (stop == "candidate-failed" || stop == "error" ? lastError : null), final.Unjudged);
        return new Outcome(summary, records, session.Attempt());
    }

    internal static CodebaseRunSummary.Calls Calls(CallLedger ledger, string model)
    {
        var all = ledger.Calls;
        var total = ledger.Total;
        return new CodebaseRunSummary.Calls(model, all.Count, total.InputTokens, total.OutputTokens, total.CacheReadTokens, total.CacheWriteTokens);
    }

    // MARK: - Moves on the room

    /// (Swift's `apply(edit:session:opened:)`; the three `apply` overloads are told apart by what they apply. `opened` is a list
    /// the caller keeps, changed in place.)
    public static string ApplyEdit(CodebaseMove move, CodebaseSession session, List<string> opened)
    {
        if (string.IsNullOrEmpty(move.File) || move.Text is not { } text) return "an edit needs a file and text";
        var file = move.File;
        if (session.ReadOnly.Contains(file)) return $"{file} is a test file you can read but not change";
        var old = session.Project.Files.GetValueOrDefault(file);
        string next;
        if (!string.IsNullOrEmpty(move.Find))
        {
            var at = old?.IndexOf(move.Find, StringComparison.Ordinal) ?? -1;
            if (old is null || at < 0) return $"that text is not in {file}; the file is unchanged";
            next = old[..at] + text + old[(at + move.Find.Length)..];
        }
        else next = text;
        session.Edit(file, next);
        if (!opened.Contains(file)) opened.Add(file);
        return "edited";
    }

    public static string ApplyPaste(CodebaseMove move, CodebaseSession session, List<string> opened)
    {
        if (string.IsNullOrEmpty(move.File)) return "a paste needs a file";
        var file = move.File;
        if (session.ReadOnly.Contains(file)) return $"{file} is a test file you can read but not change";
        var turn = session.Chat.LastOrDefault(t => t.State is CodebaseChatTurn.StateType.Done && t.Reply.CodeBlocks.Count > 0);
        if (turn is null) return "no reply has a code block";
        var blocks = turn.Reply.CodeBlocks;
        var index = (move.Block ?? 1) - 1;
        if (!(index >= 0 && index < blocks.Count)) return $"the newest reply with code has {blocks.Count} blocks";
        var block = blocks[index];
        var old = session.Project.Files.GetValueOrDefault(file);
        string next;
        switch (move.Mode ?? CodebaseMove.PasteMode.Whole)
        {
            case CodebaseMove.PasteMode.Whole: next = block; break;
            case CodebaseMove.PasteMode.Append:
                if (old is null) return "no such file";
                next = old + (old.EndsWith('\n') ? "" : "\n") + block + "\n";
                break;
            case CodebaseMove.PasteMode.Lines:
                if (old is null || move.From is not { } from || move.To is not { } to || !(from >= 1 && to >= from))
                    return "pasting over lines needs a file and from and to";
                var lines = old.Split('\n').ToList();
                if (to > lines.Count) return $"{file} has {lines.Count} lines";
                lines.RemoveRange(from - 1, to - (from - 1));
                lines.InsertRange(from - 1, block.Split('\n'));
                next = string.Join("\n", lines);
                break;
            default: throw new ArgumentOutOfRangeException(nameof(move));
        }
        var source = session.Paste(block, file, next);
        if (!opened.Contains(file)) opened.Add(file);
        return $"pasted from reply {source?.ToString() ?? "?"}";
    }

    public static string ApplyAnswer(CodebaseMove move, CodebaseSession session)
    {
        var open = session.OpenQuestions;
        var unanswered = open.Where(q => !session.Progress.Answers.ContainsKey(q.Id)).ToList();
        var id = move.Question ?? (unanswered.Count == 1 ? unanswered[0].Id : null);
        if (id is null || move.Text is not { } text) return "an answer needs the question's id and text";
        try { session.Answer(id, text); return "answered"; }
        catch (Exception error) { return error.Message; }
    }

    // MARK: - Grading

    /// The session's own Finish, as a person's: every test of the open phases, examples, hidden and large, in one run on the
    /// class as the newest open phase sees it (an assessment: its Submit, judged during the play). The test phases it didn't
    /// judge (locked, or all of them with no verdict) are named, and count as failed. Not a line of the work log.
    public static async Task<(List<CodebaseVerdict> Verdicts, List<string> Unjudged, string? Error)> Grade(CodebaseSession session)
    {
        var question = session.Question;
        var wanted = (session.Format.Submits ? question.Phases : session.Phases).Where(p => p.Kind.HasTests).Select(p => p.Id).ToList();
        if (wanted.Count == 0) return ([], [], null);
        var judged = await session.Finish();
        List<CodebaseVerdict> verdicts = judged is null ? [] : CodebaseVerdict.Verdicts(judged);
        var covered = verdicts.Select(v => v.Phase).ToHashSet();
        string? error = null;
        if (judged is not null && judged.Result.Status is RunResult.StatusType.InternalError or RunResult.StatusType.Unavailable)
            error = $"the final grading did not run: {RawEnum.Of(judged.Result.Status)} {judged.Result.Message}";
        return (verdicts, wanted.Where(id => !covered.Contains(id)).ToList(), error);
    }

    /// The same, for a caller that still passes a runner: the session's own runner judges, as at Finish.
    public static Task<(List<CodebaseVerdict> Verdicts, List<string> Unjudged, string? Error)> Grade(CodebaseSession session, ICodeRunner _) =>
        Grade(session);
}
