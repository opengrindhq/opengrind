using System.Diagnostics;
using System.Text.Json;
using System.Threading.Channels;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Session.Tests;

/// A fresh directory under the system temp directory, removed when the value goes away.
public sealed class TemporaryDirectory : IDisposable
{
    public string Url { get; }

    public TemporaryDirectory(string label = "opengrind-session-tests")
    {
        Url = Path.Combine(Path.GetTempPath(), $"{label}-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        Directory.CreateDirectory(Url);
    }

    ~TemporaryDirectory() { Remove(); }

    public void Dispose()
    {
        Remove();
        GC.SuppressFinalize(this);
    }

    private void Remove()
    {
        try { Directory.Delete(Url, recursive: true); } catch { }
    }

    public string File(string path) => Path.Combine(Url, path);
}

// MARK: - Waiting

/// A wait that ran out its `Fixtures.HangLimit`: the test is failed as hung.
internal sealed class TimedOut(string message) : Exception(message);

internal static partial class FixtureWaiting
{
    /// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with
    /// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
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
    public static async Task Settle(int ms = 40)
    {
        try { await Task.Delay(ms); }
        catch (OperationCanceledException) { }
    }
}

// MARK: - Dossiers

internal static class Fixtures
{
    private static List<JSONValue> Ints(params long[] values) => values.Select(v => (JSONValue)v).ToList();

    /// A small, complete dossier in our own words (a pair-difference problem).
    public static ProblemDossier Dossier(
        string id = "pair-gap", string title = "Pair With Gap", Difficulty difficulty = Difficulty.Easy, List<string>? topics = null) => new(
        id: id, title: title, difficulty: difficulty, topics: topics ?? ["arrays", "hashing"],
        statement: "Given a list of integers `nums` and an integer `k`, return true if two different positions hold values whose difference is exactly `k`.",
        examples:
        [
            new Example("nums = [1, 5, 3], k = 2", "true", explanation: "5 - 3 = 2"),
            new Example("nums = [4, 4], k = 1", "false"),
        ],
        constraints: ["1 <= len(nums) <= 10^5", "0 <= k <= 10^9"],
        signature: new Signature.Function(new FunctionSignature("has_pair_with_gap",
        [
            new Param("nums", new ValueType.List(new ValueType.Int())), new Param("k", new ValueType.Int()),
        ], new ValueType.Bool())),
        clarifications:
        [
            new Clarification("Can the list be empty?", "No, it has at least one element."),
            new Clarification("Can k be zero?", "Yes. Then you need two equal values.", volunteer: true),
        ],
        solutionLadder:
        [
            new SolutionStep("brute", "All pairs", "Check every pair.", "O(n^2)", "O(1)", optimal: false, keyInsight: "Try everything."),
            new SolutionStep("set", "Seen set", "Remember values; look up x - k and x + k.", "O(n)", "O(n)", optimal: true,
                keyInsight: "Look up the partner value instead of scanning for it."),
        ],
        wrongApproaches: [],
        hints:
        [
            new Hint(1, "What do you know about the values you've already passed?", "stuck"),
            new Hint(2, "Could you keep the values you've seen in a hash set?", "still stuck"),
        ],
        tests:
        [
            new TestCase("ex1", [Ints(1, 5, 3), 2], true, visible: true),
            new TestCase("zero-k", [Ints(4, 4), 0], true, category: TestCase.CategoryType.Edge),
        ],
        followUps: [new FollowUp("What if it doesn't fit in memory?", "Sort externally.")],
        timePlan: TimePlan.Standard45,
        rubric: [new RubricItem(RubricDimension.ProblemSolving, "Finds the set idea", "Needs hints")],
        neverReveal: ["hash set"],
        vocabulary: ["nums"],
        interviewerNotes: "Strong candidates handle k = 0 unprompted.",
        provenance: "test fixture");

    public static Report Report => new(
        Core.Report.HireSignal.Hire, "Found the linear solution and tested it.",
        [
            new Report.DimensionAssessment(
                RubricDimension.ProblemSolving, Core.Report.HireSignal.Hire, "Moved from brute force to a set.",
                [new Report.EvidenceQuote(1, "", "Clarified first.", cite: "T1")]),
        ],
        [new Report.Insight("Asked about edge cases")], [new Report.Insight("State complexity unprompted")],
        [new Report.TimelineEntry(0, Phase.Intro, "Started")],
        new Report.OptimalSolutionType(
            "Seen set", "Look up partners.", "O(n)", "O(n)", "Keep a set.", "def has_pair_with_gap(nums, k): ...", "Same."));

    public static string NotebookJSON(Notebook? notebook = null) =>
        JsonSerializer.Serialize(notebook ?? Notebook.Blank, CoreJson.Default.Notebook);

    /// `report` as a session saves it: its citations resolved in that session's report input.
    public static Report? Checked(Report? report, SessionDirectory? directory)
    {
        if (directory is null) return null;
        try { return (report ?? Report).Citing(SessionJSON.Read(directory.ReportInputURL, CoreJson.Default.ReportInput)); }
        catch { return null; }
    }

    public static string ReportJSON => JsonSerializer.Serialize(Report, CoreJson.Default.Report);

    public static RunResult PassingRun => new(RunResult.StatusType.Passed, CodeLanguage.Python,
    [
        new CaseResult("ex1", passed: true, visible: true, args: [Ints(1, 5, 3), 2], expected: true, actual: true),
        new CaseResult("zero-k", passed: true, visible: false, args: [Ints(4, 4), 0], expected: true, actual: true),
    ], wallTimeMs: 40);
}

// MARK: - Fakes

internal sealed class FakeCodeRunner(RunResult? result = null, List<CodeLanguage>? languages = null) : ICodeRunner
{
    private readonly RunResult result = result ?? Fixtures.PassingRun;
    private readonly List<CodeLanguage> languages = languages ?? [CodeLanguage.Python];
    private readonly Lock gate = new();
    private readonly List<string> codes = [];
    private readonly List<CodeLanguage> runLanguageLog = [];

    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult(languages);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
    {
        lock (gate) { codes.Add(code); runLanguageLog.Add(language); }
        return Task.FromResult(result);
    }

    public List<string> RunCodes { get { lock (gate) return [.. codes]; } }
    public List<CodeLanguage> RunLanguages { get { lock (gate) return [.. runLanguageLog]; } }
}

internal sealed class FakeSpeechInput(bool measuresRoom = false) : ISpeechInput
{
    private readonly TestStream<SpeechInputEvent> source = new();
    private readonly Lock gate = new();
    private readonly List<string> calls = [];

    public IAsyncEnumerable<SpeechInputEvent> Events => source.Stream;
    public bool MeasuresRoom { get; } = measuresRoom;

    public void Send(SpeechInputEvent @event) => source.Yield(@event);

    public Task Start() { Note("start"); return Task.CompletedTask; }
    public Task Stop() { Note("stop"); return Task.CompletedTask; }
    public Task CommitTurn() { Note("commit"); return Task.CompletedTask; }
    public Task SetInterviewerSpeaking(bool speaking) { Note($"speaking:{(speaking ? "true" : "false")}"); return Task.CompletedTask; }
    public Task SetVocabulary(List<string> terms) { Note($"vocabulary:{terms.Count}"); return Task.CompletedTask; }
    public Task EndSpeech() { Note("endSpeech"); return Task.CompletedTask; }

    private void Note(string call) { lock (gate) calls.Add(call); }

    public List<string> CallLog { get { lock (gate) return [.. calls]; } }
}

/// A mouth that records what it was asked to prepare and to say, and finishes every line at once.
internal sealed class RecordingSpeechOutput : ISpeechOutput
{
    private readonly TestStream<PlaybackEvent> source = new();
    private readonly Lock gate = new();
    private List<string>? preparedPhrases;
    private readonly List<string> lines = [];
    private readonly List<SpeakingPace> setPaces = [];

    public IAsyncEnumerable<PlaybackEvent> Events => source.Stream;

    public Task Prepare(List<string> phrases)
    {
        lock (gate) preparedPhrases = phrases;
        return Task.CompletedTask;
    }

    public async Task Speak(Guid id, IAsyncEnumerable<string> chunks)
    {
        var text = new List<string>();
        await foreach (var chunk in chunks) text.Add(chunk);
        var line = string.Join(" ", text);
        lock (gate) lines.Add(line);
        source.Yield(new PlaybackEvent.Started(id, 0));
        source.Yield(new PlaybackEvent.Finished(id, line, true, 0));
    }

    public Task Stop(Guid? id) => Task.CompletedTask;

    public Task SetPace(double rate, double sentencePause)
    {
        lock (gate) setPaces.Add(new SpeakingPace(rate, sentencePause));
        return Task.CompletedTask;
    }

    public List<string>? Prepared { get { lock (gate) return preparedPhrases; } }
    /// Every pace it was set to, in order.
    public List<SpeakingPace> Paces { get { lock (gate) return [.. setPaces]; } }
    /// Every line spoken, in order.
    public List<string> Spoken { get { lock (gate) return [.. lines]; } }
}

/// Collects a stream's elements in the background.
internal sealed class Collector<TElement> : IDisposable
{
    private readonly Lock gate = new();
    private readonly List<TElement> items = [];
    private readonly CancellationTokenSource cancellation = new();

    public Collector(IAsyncEnumerable<TElement> stream)
    {
        var token = cancellation.Token;
        _ = Task.Run(async () =>
        {
            try
            {
                await foreach (var element in stream.WithCancellation(token)) lock (gate) items.Add(element);
            }
            catch (OperationCanceledException) { }
        });
    }

    public void Dispose() => cancellation.Cancel();

    public List<TElement> Elements { get { lock (gate) return [.. items]; } }
}

/// Swift's `AsyncStream.makeStream`: values go in with `Yield`, come out of `Stream`. One reader.
internal sealed class TestStream<T>
{
    private readonly Channel<T> channel = Channel.CreateUnbounded<T>(new UnboundedChannelOptions { SingleReader = true });

    public void Yield(T value) => channel.Writer.TryWrite(value);
    public void Finish() => channel.Writer.TryComplete();
    public IAsyncEnumerable<T> Stream => channel.Reader.ReadAllAsync();
}
