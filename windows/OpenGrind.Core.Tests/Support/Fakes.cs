// The engine tests' support, twin of mac/Tests/OpenGrindCoreTests/Support/Fakes.swift: waiting, the scripted models, the ears, the
// mouth, the runner, the fixtures and the `Harness` that wires an engine to them. Swift's free functions (`eventually`, `settle`)
// are static methods of `Fakes`; what an engine test reads from the engine (an `await engine.phase` in Swift) is
// `await engine.Read(e => e.Phase)`, which runs the read on the engine's own scheduler. The Harness is written against the
// engine's public API and cannot compile before the engine is merged.
using System.Diagnostics;
using System.Threading.Channels;

namespace OpenGrind.Core.Tests;

// MARK: - Waiting

/// A wait that ran out its `Fakes.HangLimit`: the test is failed as hung.
internal sealed class TimedOut(string message) : Exception(message);

internal static class Fakes
{
    /// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac
    /// with every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
    public static readonly TimeSpan HangLimit = TimeSpan.FromSeconds(double.TryParse(Environment.GetEnvironmentVariable("OPENGRIND_HANG_LIMIT"), out var s) ? s : 240);

    /// Polls `condition` until it holds, failing the test as hung after `HangLimit`.
    public static Task Eventually(Func<bool> condition) => Eventually("condition", condition);

    public static Task Eventually(string message, Func<bool> condition) => Eventually(message, () => Task.FromResult(condition()));

    public static Task Eventually(Func<Task<bool>> condition) => Eventually("condition", condition);

    public static async Task Eventually(string message, Func<Task<bool>> condition)
    {
        var watch = Stopwatch.StartNew();
        var spins = 0;
        while (watch.Elapsed < HangLimit)
        {
            if (await condition()) return;
            spins += 1;
            if (spins < 100) await Task.Yield(); else await Task.Delay(1);
        }
        throw new TimedOut($"Timed out waiting for {message}");
    }

    /// Lets background tasks run for a moment, for "nothing happens" checks.
    public static async Task Settle(int ms = 30)
    {
        try { await Task.Delay(ms); }
        catch (OperationCanceledException) { }
    }
}

/// What an engine test reads from the engine: Swift's `await engine.phase` hops onto the actor, so this does too. The read runs on
/// the engine's scheduler, so it sees the state between two of the engine's own steps, never in the middle of one.
internal static class EngineReads
{
    public static Task<T> Read<T>(this InterviewEngine engine, Func<InterviewEngine, T> read) => engine.Actor.Run(() => read(engine));
}

// MARK: - A gate a scripted reply can wait on

internal sealed class Gate
{
    private readonly Lock gate = new();
    private bool isOpen;
    private List<TaskCompletionSource> waiters = [];

    public void Open()
    {
        List<TaskCompletionSource> released;
        lock (gate)
        {
            isOpen = true;
            released = waiters;
            waiters = [];
        }
        foreach (var w in released) w.TrySetResult();
    }

    /// Lets everyone waiting now through, leaving the gate shut for later waiters.
    public void Release()
    {
        List<TaskCompletionSource> released;
        lock (gate)
        {
            released = waiters;
            waiters = [];
        }
        foreach (var w in released) w.TrySetResult();
    }

    /// Waits until the gate opens or the calling task is cancelled (Swift reads `Task.isCancelled`; a token says it here).
    public async Task WaitUnlessCancelled(CancellationToken cancellationToken = default)
    {
        var waiter = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (gate)
        {
            if (isOpen) return;
            waiters.Add(waiter);
        }
        // Cancelling lets everyone waiting through, as Swift's handler does; it runs at once if the token is cancelled already.
        using var registration = cancellationToken.Register(Release);
        await waiter.Task;
    }

    public async Task Wait()
    {
        var waiter = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (gate)
        {
            if (isOpen) return;
            waiters.Add(waiter);
        }
        await waiter.Task;
    }
}

// MARK: - Scripted chat model

/// Replies from a queue (then from a fallback), streaming word by word. Records requests
/// and how many streams the consumer cancelled. The notes fallback's calls (`LessonNote`) always go to the fallback: they run
/// beside the talker's, and would otherwise take a reply queued for it.
internal sealed class ScriptedChatModel : IChatModel
{
    public sealed record Reply
    {
        public List<string> Deltas { get; set; }
        public ChatCompletion.StopReasonType StopReason { get; set; }
        public Gate? Gate { get; set; }
        public ChatModelError? Error { get; set; }
        public Usage Usage { get; set; }
        public List<JSONValue> RawContent { get; set; }
        /// Stream this many deltas, then wait for `MidGate` before the rest.
        public int? PauseAfter { get; set; }
        public Gate? MidGate { get; set; }

        public Reply(
            List<string> deltas, ChatCompletion.StopReasonType stopReason = ChatCompletion.StopReasonType.EndTurn, Gate? gate = null,
            ChatModelError? error = null, Usage? usage = null, List<JSONValue>? rawContent = null, int? pauseAfter = null, Gate? midGate = null)
        {
            Deltas = deltas; StopReason = stopReason; Gate = gate; Error = error;
            Usage = usage ?? new Usage(inputTokens: 200, outputTokens: 20, cacheReadTokens: 3000, cacheWriteTokens: 0);
            RawContent = rawContent ?? []; PauseAfter = pauseAfter; MidGate = midGate;
        }

        /// Splits text into small deltas (about one word each) like a real stream.
        public static Reply Text(string s, Gate? gate = null, ChatCompletion.StopReasonType stopReason = ChatCompletion.StopReasonType.EndTurn)
        {
            var deltas = new List<string>();
            var current = new System.Text.StringBuilder();
            foreach (var ch in Characters.Of(s))
            {
                current.Append(ch);
                if (ch == " ") { deltas.Add(current.ToString()); current.Clear(); }
            }
            if (current.Length > 0) deltas.Add(current.ToString());
            return new Reply(deltas, stopReason, gate);
        }

        public static Reply Failure(ChatModelError error) => new([], error: error);
    }

    private readonly Lock gate = new();
    private readonly Queue<Reply> queue = new();
    private readonly List<ChatRequest> requestLog = [];
    private int cancelled;
    private int completed;
    private readonly Func<ChatRequest, Reply> fallback;

    public string ProviderName => "scripted";

    /// Answers `AcceptsImages(model)`: a vision model, or a text-only one.
    public bool SeesImages { get; }

    public ScriptedChatModel(bool seesImages = false, Func<ChatRequest, Reply>? fallback = null)
    {
        SeesImages = seesImages;
        this.fallback = fallback ?? (_ => Reply.Text("[WAIT]"));
    }

    public bool AcceptsImages(string model) => SeesImages;

    public void Enqueue(params Reply[] replies)
    {
        lock (gate) foreach (var reply in replies) queue.Enqueue(reply);
    }

    public void Enqueue(params string[] texts)
    {
        lock (gate) foreach (var text in texts) queue.Enqueue(Reply.Text(text));
    }

    public List<ChatRequest> Requests { get { lock (gate) return [.. requestLog]; } }
    public int RequestCount { get { lock (gate) return requestLog.Count; } }
    public int CancelledCount { get { lock (gate) return cancelled; } }
    public int CompletedCount { get { lock (gate) return completed; } }
    public int Queued { get { lock (gate) return queue.Count; } }

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        Reply reply;
        lock (gate)
        {
            requestLog.Add(request);
            reply = queue.Count == 0 || request.Purpose == ChatRequest.PurposeType.LessonNote ? fallback(request) : queue.Dequeue();
        }
        return new Scripted(this, reply, request);
    }

    /// One reply's stream. It starts as the engine asks for it, as Swift's does, and goes on whether or not anyone reads it; a reader
    /// that stops before it has finished (or is cancelled) counts as one cancelled stream and stops it.
    private sealed class Scripted : IAsyncEnumerable<ChatEvent>
    {
        private readonly ScriptedChatModel model;
        private readonly Reply reply;
        private readonly ChatRequest request;
        private readonly Channel<ChatEvent> events = Channel.CreateUnbounded<ChatEvent>(new UnboundedChannelOptions { SingleReader = true });
        private readonly CancellationTokenSource stop = new();
        private volatile bool terminated;
        private Exception? failure;

        public Scripted(ScriptedChatModel model, Reply reply, ChatRequest request)
        {
            this.model = model; this.reply = reply; this.request = request;
            _ = Task.Run(Produce);
        }

        private async Task Produce()
        {
            var token = stop.Token;
            if (reply.Gate is { } gate) await gate.Wait();
            if (token.IsCancellationRequested) return;
            events.Writer.TryWrite(new ChatEvent.FirstByte(0.05));
            for (var i = 0; i < reply.Deltas.Count; i++)
            {
                if (i == reply.PauseAfter && reply.MidGate is { } mid) await mid.Wait();
                if (token.IsCancellationRequested) return;
                events.Writer.TryWrite(new ChatEvent.TextDelta(reply.Deltas[i]));
                await Task.Yield();
            }
            if (reply.Error is { } error)
            {
                failure = error;
                terminated = true;
                events.Writer.TryComplete();
                return;
            }
            events.Writer.TryWrite(new ChatEvent.Completed(new ChatCompletion(
                string.Concat(reply.Deltas), reply.StopReason, reply.Usage with { }, totalTime: 0.2, model: request.Model,
                rawContent: [.. reply.RawContent], timeToFirstToken: 0.1)));
            terminated = true;
            events.Writer.TryComplete();
            lock (model.gate) model.completed += 1;
        }

        public async IAsyncEnumerator<ChatEvent> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            try
            {
                await foreach (var e in events.Reader.ReadAllAsync(cancellationToken)) yield return e;
            }
            finally
            {
                // A stream that was finished (or failed) before its reader stopped is not a cancelled one.
                if (!terminated)
                {
                    lock (model.gate) model.cancelled += 1;
                    stop.Cancel();
                }
            }
            if (failure is { } error) throw error;
        }
    }
}

// MARK: - Ears

internal sealed class FakeSpeechInput : ISpeechInput
{
    private readonly AsyncStreamSource<SpeechInputEvent> source = AsyncStreamSource<SpeechInputEvent>.Unbounded();
    private readonly Lock gate = new();
    private int commits;
    private readonly List<bool> speaking = [];
    private readonly List<List<string>> vocabulary = [];
    private bool started;
    private bool stopped;

    public IAsyncEnumerable<SpeechInputEvent> Events => source.Stream;
    public bool MeasuresRoom { get; }

    public FakeSpeechInput(bool measuresRoom = false)
    {
        MeasuresRoom = measuresRoom;
    }

    public void Send(SpeechInputEvent @event) => source.Yield(@event);

    public Task Start() { lock (gate) started = true; return Task.CompletedTask; }
    public Task Stop() { lock (gate) stopped = true; return Task.CompletedTask; }
    public Task CommitTurn() { lock (gate) commits += 1; return Task.CompletedTask; }
    public Task SetInterviewerSpeaking(bool speaking) { lock (gate) this.speaking.Add(speaking); return Task.CompletedTask; }
    public Task SetVocabulary(List<string> terms) { lock (gate) vocabulary.Add([.. terms]); return Task.CompletedTask; }

    public int CommitCount { get { lock (gate) return commits; } }
    public List<bool> SpeakingCalls { get { lock (gate) return [.. speaking]; } }
    public List<List<string>> VocabularyCalls { get { lock (gate) return vocabulary.Select(v => (List<string>)[.. v]).ToList(); } }
    public bool Started { get { lock (gate) return started; } }
    public bool Stopped { get { lock (gate) return stopped; } }
}

// MARK: - Mouth

internal sealed class FakeSpeechOutput : ISpeechOutput
{
    public enum Mode { AutoComplete, Manual }

    public sealed record Line(Guid Id)
    {
        public List<string> Chunks { get; set; } = [];
        public bool FeedFinished { get; set; }
        public string Heard { get; set; } = "";
        public bool Finished { get; set; }
        public bool Stopped { get; set; }
        public string Text => string.Join(" ", Chunks);

        /// A copy that shares nothing with this line: what a Swift struct read gives.
        internal Line Copy() => this with { Chunks = [.. Chunks] };
    }

    private readonly AsyncStreamSource<PlaybackEvent> source = AsyncStreamSource<PlaybackEvent>.Unbounded();
    private readonly Lock gate = new();
    private readonly Mode mode;
    private readonly List<Line> lineLog = [];
    private List<string> preparedPhrases = [];
    private readonly List<Guid?> stopLog = [];
    /// A line's audio doesn't start until `Start(id)`: speech still being synthesised.
    private bool holdsStarts;

    public IAsyncEnumerable<PlaybackEvent> Events => source.Stream;

    public FakeSpeechOutput(Mode mode = Mode.AutoComplete)
    {
        this.mode = mode;
    }

    public Task Prepare(List<string> phrases)
    {
        lock (gate) preparedPhrases = [.. phrases];
        return Task.CompletedTask;
    }

    public async Task Speak(Guid id, IAsyncEnumerable<string> chunks)
    {
        lock (gate) lineLog.Add(new Line(id));
        var started = false;
        await foreach (var chunk in chunks)
        {
            bool stopped;
            lock (gate)
            {
                var line = lineLog.FirstOrDefault(l => l.Id == id);
                if (line is null || line.Stopped) stopped = true;
                else { line.Chunks.Add(chunk); stopped = false; }
            }
            if (stopped) break;
            if (!started)
            {
                started = true;
                bool held;
                lock (gate) held = holdsStarts;
                if (!held) source.Yield(new PlaybackEvent.Started(id, 0));
            }
        }
        string? heard = null;
        lock (gate)
        {
            var line = lineLog.FirstOrDefault(l => l.Id == id);
            if (line is not null)
            {
                line.FeedFinished = true;
                if (mode == Mode.AutoComplete && !line.Finished)
                {
                    line.Finished = true;
                    line.Heard = line.Text;
                    heard = line.Heard;
                }
            }
        }
        if (heard is not null) source.Yield(new PlaybackEvent.Finished(id, heard, true, 0));
    }

    public Task Stop(Guid? id)
    {
        (Guid Id, string Heard)? heard = null;
        lock (gate)
        {
            stopLog.Add(id);
            var i = lineLog.FindLastIndex(l => (id is null || l.Id == id) && !l.Finished);
            if (i >= 0)
            {
                lineLog[i].Finished = true;
                lineLog[i].Stopped = true;
                heard = (lineLog[i].Id, lineLog[i].Heard);
            }
        }
        if (heard is { } h) source.Yield(new PlaybackEvent.Finished(h.Id, h.Heard, false, 0));
        return Task.CompletedTask;
    }

    // Test controls (manual mode).

    /// From now on a line is silent until `Start(id)`, as while the voice is still being made.
    public void HoldStarts() { lock (gate) holdsStarts = true; }

    /// The line's first audio plays.
    public void Start(Guid id) => source.Yield(new PlaybackEvent.Started(id, 0));

    public void Progress(Guid id, string heard)
    {
        lock (gate)
        {
            if (lineLog.FirstOrDefault(l => l.Id == id) is { } line) line.Heard = heard;
        }
        source.Yield(new PlaybackEvent.Progress(id, heard, 0));
    }

    /// Plays the line to the end.
    public void Complete(Guid id)
    {
        string? text = null;
        lock (gate)
        {
            if (lineLog.FirstOrDefault(l => l.Id == id) is { Finished: false } line)
            {
                line.Finished = true;
                line.Heard = line.Text;
                text = line.Heard;
            }
        }
        if (text is not null) source.Yield(new PlaybackEvent.Finished(id, text, true, 0));
    }

    public List<Line> Lines { get { lock (gate) return lineLog.Select(l => l.Copy()).ToList(); } }
    public List<Guid?> Stops { get { lock (gate) return [.. stopLog]; } }
    public List<string> Prepared { get { lock (gate) return [.. preparedPhrases]; } }
    public Line? LastLine => Lines.LastOrDefault();
}

// MARK: - Runner

internal sealed class FakeCodeRunner(RunResult result) : ICodeRunner
{
    private readonly Lock gate = new();
    private RunResult result = result;
    private readonly List<string> calls = [];
    private readonly List<CodeLanguage> languageCalls = [];
    private readonly List<Gate?> gates = [];
    private readonly List<bool> cancelled = [];
    private readonly List<int> testCounts = [];

    /// What the next runs return.
    public void SetResult(RunResult @new) { lock (gate) result = @new; }

    /// The next calls wait, in order, on these gates (null: that call doesn't wait). A held call
    /// that is cancelled returns at once with the runner's cancelled result, as `LocalCodeRunner` does.
    public void Hold(List<Gate?> nextCalls) { lock (gate) gates.AddRange(nextCalls); }

    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
        Run(code, language, dossier, tests, CancellationToken.None);

    /// A run that can be cancelled, as a task's cancellation reaches the runner in Swift (`Task.isCancelled`).
    public async Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken)
    {
        Gate? held = null;
        lock (gate)
        {
            calls.Add(code);
            languageCalls.Add(language);
            testCounts.Add(tests.Count);
            if (gates.Count > 0) { held = gates[0]; gates.RemoveAt(0); }
        }
        if (held is not null) await held.WaitUnlessCancelled(cancellationToken);
        var wasCancelled = cancellationToken.IsCancellationRequested;
        lock (gate) cancelled.Add(wasCancelled);
        if (wasCancelled) return new RunResult(RunResult.StatusType.InternalError, language, [], wallTimeMs: 1, message: "cancelled");
        lock (gate) return result with { Cases = [.. result.Cases] };
    }

    public List<string> RunCodes { get { lock (gate) return [.. calls]; } }
    public List<CodeLanguage> RunLanguages { get { lock (gate) return [.. languageCalls]; } }
    /// Whether each call that returned had been cancelled, in the order they returned.
    public List<bool> CancelledCalls { get { lock (gate) return [.. cancelled]; } }
    /// How many tests each call was given.
    public List<int> RunTestCounts { get { lock (gate) return [.. testCounts]; } }
}

// MARK: - Fixtures

internal static partial class Fixtures
{
    private static List<JSONValue> Ints(params long[] values) => values.Select(v => (JSONValue)v).ToList();

    /// A SQL question with one table: SQL's prompts and rooms.
    public static ProblemDossier SqlDossier
    {
        get
        {
            var d = new ProblemDossier(
                id: "sql-t", schemaVersion: 2, title: "T", difficulty: Difficulty.Easy, topics: [], statement: "S", examples: [], constraints: [],
                signature: new Signature.Function(new FunctionSignature("query", [], new ValueType.Void())), compare: new CompareMode.Exact(),
                clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45,
                rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "");
            d.Sql = new SQLTask("CREATE TABLE t (a INTEGER);", ["a"], ordered: false);
            return d;
        }
    }

    /// The SQL question with a ladder of two queries and a wrong one, for a SQL walkthrough.
    public static ProblemDossier SqlWalkDossier
    {
        get
        {
            var d = SqlDossier;
            d.SolutionLadder =
            [
                new SolutionStep("q-best", "Group and filter", "Group the rows, keep the groups that qualify.", "", "", optimal: true,
                    keyInsight: "A group's own count decides it.", referencePython: "SELECT a FROM t GROUP BY a HAVING COUNT(*) > 1;"),
                new SolutionStep("q-sub", "A subquery per row", "Count each value's rows in a subquery.", "", "", optimal: false,
                    keyInsight: "Correct, but it asks the same count again for every row.",
                    referencePython: "SELECT DISTINCT a FROM t x WHERE (SELECT COUNT(*) FROM t y WHERE y.a = x.a) > 1;"),
            ];
            d.SolutionLadder[0].ReferenceCode = new() { ["sql"] = d.SolutionLadder[0].ReferencePython! };
            d.WrongApproaches = [new WrongApproach("q-where", "Filter with WHERE before grouping.", "WHERE sees rows, not groups.",
                "a table where one value repeats", "What does WHERE see?")];
            return d;
        }
    }

    /// The coding fixture with what a walkthrough adds: the editorial and the best approach's code in every language.
    public static ProblemDossier CodingWalkDossier
    {
        get
        {
            var d = Dossier;
            d.Editorial = "## All pairs\n\nEDITORIAL-TEXT: check every pair.\n\n## Seen set\n\nRemember what you passed.";
            d.SolutionLadder[1].ReferenceCode = new()
            {
                ["python"] = d.SolutionLadder[1].ReferencePython!,
                ["java"] = "class Solution {\n    public boolean hasPairWithGap(int[] nums, int k) {\n        return false;\n    }\n}",
            };
            return d;
        }
    }

    /// The same problem with no code for its best approach, so it has no lesson outline: a Socratic lesson on it is today's,
    /// with no steps (a lesson on `Dossier` goes by its outline's steps).
    public static ProblemDossier SocraticDossier
    {
        get
        {
            var d = Dossier;
            d.SolutionLadder[1].ReferencePython = null;
            return d;
        }
    }

    /// A small original problem with every dossier field filled in. A new value on each read: a record is a reference, and
    /// Swift's `static let` a value a test may change.
    public static ProblemDossier Dossier => new(
        id: "pair-gap", title: "Pair With Gap", difficulty: Difficulty.Easy, topics: ["arrays", "hashing"],
        statement: "Given a list of integers `nums` and an integer `k`, return true if two different positions hold values whose difference is exactly `k`.",
        examples:
        [
            new Example("nums = [1, 5, 3], k = 2", "true", explanation: "5 - 3 = 2"),
            new Example("nums = [4, 4], k = 1", "false"),
        ],
        constraints: ["1 <= len(nums) <= 10^5", "-10^9 <= nums[i] <= 10^9", "0 <= k <= 10^9"],
        signature: new Signature.Function(new FunctionSignature("has_pair_with_gap",
        [
            new Param("nums", new ValueType.List(new ValueType.Int())), new Param("k", new ValueType.Int()),
        ], new ValueType.Bool())),
        clarifications:
        [
            new Clarification("Can the list be empty?", "No, it has at least one element."),
            new Clarification("Can k be zero?", "Yes. Then you need two equal values at different positions.", volunteer: true),
        ],
        solutionLadder:
        [
            new SolutionStep("brute", "All pairs", "Check every pair.", "O(n^2)", "O(1)", optimal: false, keyInsight: "Try everything.",
                referencePython: "def has_pair_with_gap(nums, k):\n    return any(abs(a-b)==k for i,a in enumerate(nums) for b in nums[i+1:])"),
            new SolutionStep("set", "Seen set", "Remember values seen so far; look up x - k and x + k.",
                "O(n)", "O(n)", optimal: true,
                keyInsight: "Look up the partner value instead of scanning for it.",
                referencePython: "def has_pair_with_gap(nums, k):\n    seen = set()\n    for x in nums:\n        if x - k in seen or x + k in seen:\n            return True\n        seen.add(x)\n    return False",
                commonBugs: ["k = 0 matches an element with itself"]),
        ],
        wrongApproaches:
        [
            new WrongApproach("adjacent", "Sort and only compare neighbours with a fixed step.",
                "Misses pairs that aren't adjacent after sorting when duplicates sit between.",
                "one, five, three with k equal to two", "What would that give you for one, five, three?"),
        ],
        hints:
        [
            new Hint(1, "What do you know about the values you've already passed?", "stuck on brute force"),
            new Hint(2, "Could you keep the values you've seen in a hash set?", "still stuck"),
            new Hint(3, "For each value, look up its partner in the set.", "late"),
        ],
        tests:
        [
            new TestCase("ex1", [Ints(1, 5, 3), 2], true, visible: true),
            new TestCase("zero-k", [Ints(4, 4), 0], true, category: TestCase.CategoryType.Edge),
        ],
        followUps: [new FollowUp("What if the list doesn't fit in memory?", "Sort externally, then two pointers.")],
        timePlan: TimePlan.Standard45,
        rubric:
        [
            new RubricItem(RubricDimension.ProblemSolving, "Finds the set idea unaided", "Needs the hint ladder"),
            new RubricItem(RubricDimension.Coding, "Clean, correct", "Buggy"),
        ],
        neverReveal: ["hash set", "partner value"],
        vocabulary: ["nums", "has_pair_with_gap"],
        interviewerNotes: "Strong candidates handle k = 0 without prompting.",
        provenance: "test fixture");

    /// Despite the name, one of two tests fails (the hidden k = 0 case).
    public static RunResult PassingRun => new(RunResult.StatusType.Failed, CodeLanguage.Python,
    [
        new CaseResult("ex1", passed: true, visible: true, args: [Ints(1, 5, 3), 2], expected: true, actual: true),
        new CaseResult("zero-k", passed: false, visible: false, args: [Ints(4, 4), 0], expected: true, actual: false),
    ], wallTimeMs: 40);

    /// Every test passes, the hidden one too.
    public static RunResult AllPassRun => new(RunResult.StatusType.Passed, CodeLanguage.Python,
    [
        new CaseResult("ex1", passed: true, visible: true, args: [Ints(1, 5, 3), 2], expected: true, actual: true),
        new CaseResult("zero-k", passed: true, visible: false, args: [Ints(4, 4), 0], expected: true, actual: true),
    ], wallTimeMs: 40);

    /// What the Python editor opens with: the signature `solution` is written under.
    public const string PythonStarter = "def has_pair_with_gap(nums, k):\n    pass\n";

    /// A correct solution: six lines of the candidate's own code under the signature.
    public const string Solution = """
        def has_pair_with_gap(nums, k):
            seen = set()
            for x in nums:
                if x - k in seen or x + k in seen:
                    return True
                seen.add(x)
            return False
        """;

    /// A notebook as the thinker would save it, keys sorted.
    public static string NotebookJSON(Notebook n) => JSONValue.SortedCompactText(n, CoreJson.Default.Notebook);

    public static Notebook Notebook(Notebook.CutInAdvice? cutIn = null, Notebook.HintAdvice? hint = null,
        Phase? phaseAdvice = null, List<Notebook.EvidenceNote>? evidence = null)
    {
        var n = OpenGrind.Core.Notebook.Blank;
        n.Summary = "Working through it.";
        n.CutIn = cutIn ?? OpenGrind.Core.Notebook.CutInAdvice.None;
        if (hint is not null) n.Hint = hint;
        n.PhaseAdvice = new Notebook.PhaseAdviceType(moveTo: phaseAdvice, reason: phaseAdvice is null ? "" : "ready");
        n.Evidence = evidence ?? [];
        return n;
    }
}

// MARK: - Harness

/// Wires an engine to fakes and a manual clock.
internal sealed class Harness
{
    public readonly ManualClock Clock = new();
    public readonly ScriptedChatModel Talker;
    public readonly ScriptedChatModel Thinker;
    public readonly FakeSpeechInput? Input;
    public readonly FakeSpeechOutput? Output;
    public readonly FakeCodeRunner Runner;
    public readonly RecordingEventSink Sink = new();
    public readonly InterviewEngine Engine;
    public readonly double TickInterval;
    public readonly FakeSpeechOutput.Mode OutputMode;

    public const string Intro = "Hi, I'm Sam, thanks for joining. We have about 45 minutes for one problem. It's on your screen now: find two values that differ by k. Any questions before you start?";
    /// An approach long enough for the phase guards to accept `[TO_CODING]` after it.
    public const string Approach = "I'll keep a set of the values I've seen, and for each new value check whether x minus k or x plus k is already in it. That's linear.";

    /// `dossier` and `notebook` are new values on each call when left out: a record is a reference, and a test may change what it was given.
    public Harness(
        IOMode mode = IOMode.Voice, FakeSpeechOutput.Mode outputMode = FakeSpeechOutput.Mode.AutoComplete, EngineSettings? settings = null,
        Notebook? notebook = null, double durationMinutes = 45, Strictness strictness = Strictness.Standard,
        bool thinkerEnabled = false, Gate? thinkerGate = null, string starterCode = "",
        Func<ChatRequest, ScriptedChatModel.Reply>? talkerFallback = null,
        bool talkerSeesImages = false, bool thinkerSeesImages = false, bool measuresRoom = false,
        BoardDrawingPolicy? boardDrawing = null,
        SessionPurpose purpose = SessionPurpose.Interview, ProblemDossier? dossier = null,
        bool quietChecks = false, HelpSeed? help = null, BoardData? board = null, TeachingStyle? teachingStyle = null,
        bool lessonNotes = false, bool lost = false)
    {
        // A copy: the engine and this constructor change settings (and a nested settings object is replaced, not changed, so the
        // test's own stays as it was).
        var s = settings is null ? new EngineSettings() : settings with { };
        if (settings is null) s.ThinkerSchedule = s.ThinkerSchedule with { Enabled = thinkerEnabled };
        // Off unless a test asks, whatever settings it passes: they add runner calls of their own.
        s.QuietChecks = s.QuietChecks with { Enabled = quietChecks };
        // Off unless a test asks: the notes fallback adds a talker-model call to every teaching reply on a board.
        s.LessonNotes = s.LessonNotes with { Enabled = lessonNotes };
        // Off unless a test asks: the lost switch adds directives and cuts closing questions in every Learn and help session.
        s.Lost = s.Lost with { Enabled = lost };
        TickInterval = s.TickInterval;
        OutputMode = outputMode;
        Talker = new ScriptedChatModel(seesImages: talkerSeesImages, fallback: talkerFallback);
        var json = Fixtures.NotebookJSON(notebook ?? Fixtures.Notebook());
        Thinker = new ScriptedChatModel(seesImages: thinkerSeesImages, fallback: _ => ScriptedChatModel.Reply.Text(json, gate: thinkerGate));
        Input = mode.HearsSpeech ? new FakeSpeechInput(measuresRoom: measuresRoom) : null;
        Output = mode.SpeaksAloud ? new FakeSpeechOutput(mode: outputMode) : null;
        Runner = new FakeCodeRunner(Fixtures.PassingRun);
        var config = new InterviewConfig(
            dossier: dossier ?? Fixtures.Dossier, durationMinutes: durationMinutes, mode: mode, strictness: strictness,
            boardDrawing: boardDrawing, purpose: purpose, board: board);
        config.Help = help;
        config.TeachingStyle = teachingStyle;
        Engine = new InterviewEngine(config: config, dependencies: new EngineDependencies(
            talker: Talker, thinker: Thinker, speechInput: Input, speechOutput: Output, codeRunner: Runner,
            clock: Clock, eventSink: Sink), settings: s, starterCode: starterCode);
    }

    // MARK: Driving

    /// Starts the interview and waits until the intro has been spoken and heard.
    public async Task StartThroughIntro(string intro = Intro)
    {
        Talker.Enqueue(intro);
        await Engine.Start();
        if (Output is { } output && OutputMode == FakeSpeechOutput.Mode.Manual)
        {
            await Fakes.Eventually("intro line", () => output.Lines is [{ FeedFinished: true }]);
            output.Complete(output.Lines[0].Id);
        }
        await Fakes.Eventually("phase clarify", async () => await Engine.Read(e => e.Phase) == global::OpenGrind.Core.Phase.Clarify);
    }

    /// Advances the clock in steps, waiting for each tick the step crosses to be processed.
    public async Task Advance(double by, double step = 0.25)
    {
        var left = by;
        while (left > 1e-9)
        {
            var d = Math.Min(step, left);
            left -= d;
            var before = Clock.Now;
            Clock.Advance(d);
            var after = Clock.Now;
            if (Math.Floor(after / TickInterval + 1e-9) > Math.Floor(before / TickInterval + 1e-9))
            {
                await Fakes.Eventually($"tick at {after}", async () =>
                {
                    var (ticked, ended) = await Engine.Read(e => (e.LastTickClock, e.Ended));
                    return ticked >= after - 1e-9 || ended;
                });
            }
            await Task.Yield();
        }
    }

    /// One candidate utterance as the ears report it: onset, partial, pause, score, re-decode.
    public async Task Say(string text, double score, double speakingFor = 1.0)
    {
        if (Input is not { } input) return;
        var start = Clock.Now;
        input.Send(new SpeechInputEvent.SpeechStarted(start));
        input.Send(new SpeechInputEvent.Partial(text.ToLowerInvariant(), start));
        await Fakes.Eventually("speech started", async () => await Engine.Read(e => e.Turn) is not null);
        await Advance(speakingFor, step: Math.Min(0.25, speakingFor));
        var pause = Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(score, pause));
        input.Send(new SpeechInputEvent.Transcript(text, start, pause));
        await Fakes.Eventually("pause seen", async () => await Engine.Read(e =>
        {
            var turn = e.Turn;
            var meant = e.RewriteHeard(text);
            return turn is null || turn.Decoded == meant;
        }));
    }

    /// Waits until the `n`th interviewer line has been fully handed to the mouth and (in
    /// auto mode) heard to the end, and returns its spoken text.
    public async Task<string> SpokenLine(int n)
    {
        if (Output is not { } output) return "";
        await Fakes.Eventually($"line {n}", () => output.Lines.Count >= n && output.Lines[n - 1].FeedFinished);
        if (OutputMode == FakeSpeechOutput.Mode.AutoComplete)
            await Fakes.Eventually($"line {n} finished", async () => await Engine.Read(e => e.Utterance) is null);
        return output.Lines[n - 1].Text;
    }

    // MARK: Inspection

    /// Reads state off the engine, on its scheduler (`await h.engine.turn` in Swift).
    public Task<T> Read<T>(Func<InterviewEngine, T> read) => Engine.Read(read);

    public List<ChatRequest> TalkerRequests => Talker.Requests;
    /// The talker replies the engine logged, in order: one per finished reply or `[WAIT]`.
    public List<TalkerReplyRecord> ReplyRecords =>
        Sink.Events.Select(e => e.Kind is SessionEvent.KindType.TalkerReply r ? r.Record : null).OfType<TalkerReplyRecord>().ToList();
    public Task<global::OpenGrind.Core.Phase> Phase() => Engine.Read(e => e.Phase);
    public Task<EngineSnapshot> Snapshot() => Engine.CurrentSnapshot();
}
