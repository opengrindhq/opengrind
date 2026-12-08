using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// A `ICodeRunner` that "runs" Python by looking the code up in a table of C# functions.
/// Comparison follows the dossier's compare mode closely enough for the verifier's logic.
internal sealed class FakeCodeRunner : ICodeRunner
{
    internal abstract record Program
    {
        private Program() { }

        /// Called once per test with the test's arguments.
        public sealed record Function(Func<List<JSONValue>, JSONValue> Body) : Program;
        /// Like `Function`, also saying how many milliseconds the test "took".
        public sealed record Timed(Func<List<JSONValue>, (JSONValue Value, double Ms)> Body) : Program;
        public sealed record CompileError(string Message) : Program;
    }

    internal abstract class Failure : Exception
    {
        private Failure(string message) : base(message) { }

        public sealed class Crash(string message) : Failure(message);

        /// Ends the whole run with `.timeout`, like a wall-clock kill.
        public sealed class Timeout() : Failure("timed out");
    }

    internal sealed record Call(string Code, List<TestCase> Tests);

    private readonly List<(string Code, Program Program)> programs;
    private readonly List<CodeLanguage> languages;
    private readonly Lock gate = new();
    private readonly List<Call> log = [];
    /// After a timeout, report the tests after the timed-out one as not run, as `LocalCodeRunner`
    /// does, instead of leaving them out (which reads the same: a missing test was not run).
    private readonly bool reportsSkippedTests;

    public FakeCodeRunner(List<(string Code, Program Program)> programs, List<CodeLanguage>? languages = null, bool reportsSkippedTests = false)
    {
        this.programs = programs;
        this.languages = languages ?? [CodeLanguage.Python];
        this.reportsSkippedTests = reportsSkippedTests;
    }

    public List<Call> Calls
    {
        get { lock (gate) return [.. log]; }
    }

    public List<Call> CallsRunning(string code) => Calls.Where(c => c.Code == code).ToList();

    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult(languages);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
    {
        lock (gate) log.Add(new Call(code, tests));
        // Exact match first; generators arrive wrapped in extra code.
        var program = programs.FirstOrDefault(p => p.Code == code).Program ?? programs.FirstOrDefault(p => code.Contains(p.Code, StringComparison.Ordinal)).Program;
        if (program is null)
            return Task.FromResult(new RunResult(RunResult.StatusType.CompileError, language, [], 1, "SyntaxError: unknown program"));
        Func<List<JSONValue>, (JSONValue Value, double Ms)> body;
        switch (program)
        {
            case Program.CompileError c:
                return Task.FromResult(new RunResult(RunResult.StatusType.CompileError, language, [], 1, c.Message));
            case Program.Function f:
                body = args => (f.Body(args), 0);
                break;
            case Program.Timed t:
                body = t.Body;
                break;
            default:
                throw new InvalidOperationException();
        }
        var cases = new List<CaseResult>();
        var status = RunResult.StatusType.Passed;
        for (var index = 0; index < tests.Count; index++)
        {
            var test = tests[index];
            try
            {
                var (actual, ms) = body(test.Args);
                var passed = Same(actual, test.Expected, dossier.Compare);
                if (!passed && status == RunResult.StatusType.Passed) status = RunResult.StatusType.Failed;
                cases.Add(new CaseResult(test.Id, passed, test.Visible, test.Args, test.Expected, actual, timeMs: ms));
            }
            catch (Failure.Timeout)
            {
                cases.Add(new CaseResult(test.Id, false, test.Visible, test.Args, test.Expected, null, error: "Timed out: took longer than 2 s",
                                         outcome: CaseResult.OutcomeType.Timeout));
                if (reportsSkippedTests)
                {
                    foreach (var skipped in tests.Skip(index + 1))
                        cases.Add(new CaseResult(skipped, error: $"stopped after test {index + 1} (timeout)"));
                }
                return Task.FromResult(new RunResult(RunResult.StatusType.Timeout, language, cases, 10_000));
            }
            catch (Exception error)
            {
                status = RunResult.StatusType.RuntimeError;
                cases.Add(new CaseResult(test.Id, false, test.Visible, test.Args, test.Expected, null, error: error.Message,
                                         outcome: CaseResult.OutcomeType.Error));
            }
        }
        return Task.FromResult(new RunResult(status, language, cases, 5));
    }

    private static bool Same(JSONValue actual, JSONValue expected, CompareMode mode)
    {
        if (mode is CompareMode.UnorderedList)
        {
            if (actual.ArrayValue is not { } a || expected.ArrayValue is not { } b) return actual == expected;
            return a.Select(v => v.CompactText).Order(StringComparer.Ordinal).SequenceEqual(b.Select(v => v.CompactText).Order(StringComparer.Ordinal));
        }
        return SchemaValidator.Equal(actual, expected);
    }
}

/// A `IChatModel` that replays canned completions in order, streaming each in chunks.
internal sealed class ScriptedChatModel : IChatModel
{
    public string ProviderName => "scripted";
    private readonly Lock gate = new();
    private readonly List<ChatCompletion> script;
    private readonly List<ChatRequest> log = [];
    private readonly int chunkSize;

    public ScriptedChatModel(List<ChatCompletion> completions, int chunkSize = 97)
    {
        script = [.. completions];
        this.chunkSize = chunkSize;
    }

    public ScriptedChatModel(IEnumerable<string> texts) : this(texts.Select(t => Completion(t)).ToList()) { }

    public static ChatCompletion Completion(string text, ChatCompletion.StopReasonType stop = ChatCompletion.StopReasonType.EndTurn, int outputTokens = 1_000) =>
        new(text, stop, new Usage(inputTokens: 5_000, outputTokens: outputTokens), totalTime: 42, model: "claude-opus-5-5");

    public List<ChatRequest> Requests
    {
        get { lock (gate) return [.. log]; }
    }

    public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        ChatCompletion? next;
        lock (gate)
        {
            log.Add(request);
            next = script.Count == 0 ? null : script[0];
            if (next is not null) script.RemoveAt(0);
        }
        await Task.CompletedTask;
        if (next is null) throw new ChatModelError.Transport("script exhausted");
        yield return new ChatEvent.FirstByte(0.3);
        var rest = next.Text;
        while (rest.Length > 0)
        {
            var take = rest[..Math.Min(chunkSize, rest.Length)];
            yield return new ChatEvent.TextDelta(take);
            rest = rest[take.Length..];
        }
        yield return new ChatEvent.Completed(next);
    }
}

/// Collects values from callbacks.
internal sealed class Recorder<TValue>
{
    private readonly Lock gate = new();
    private readonly List<TValue> storage = [];

    public void Append(TValue value)
    {
        lock (gate) storage.Add(value);
    }

    public List<TValue> Values
    {
        get { lock (gate) return [.. storage]; }
    }
}

internal static class DossierTestExtensions
{
    extension(ProblemDossier dossier)
    {
        /// A copy whose lists and the records in them are its own: Swift copies a value; a test changes the copy.
        public ProblemDossier Copy() => dossier with
        {
            Examples = dossier.Examples.Select(e => e with { }).ToList(),
            Clarifications = dossier.Clarifications.Select(c => c with { }).ToList(),
            SolutionLadder = dossier.SolutionLadder.Select(s => s with { }).ToList(),
            WrongApproaches = dossier.WrongApproaches.Select(w => w with { }).ToList(),
            Hints = dossier.Hints.Select(h => h with { }).ToList(),
            Tests = dossier.Tests.Select(t => t with { }).ToList(),
            FollowUps = dossier.FollowUps.Select(f => f with { }).ToList(),
            Rubric = dossier.Rubric.Select(r => r with { }).ToList(),
            TimePlan = dossier.TimePlan with { },
            Figures = dossier.Figures?.Select(f => f with { }).ToList(),
        };

        /// The dossier with one test changed.
        public ProblemDossier ReplacingTest(string id, Action<TestCase> change)
        {
            var copy = dossier with { Tests = dossier.Tests.Select(t => t with { }).ToList() };
            if (copy.Tests.FirstOrDefault(t => t.Id == id) is { } test) change(test);
            return copy;
        }

        public TestCase? Test(string id) => dossier.Tests.FirstOrDefault(t => t.Id == id);
    }

    extension(VerificationReport report)
    {
        public VerificationReport.TestOutcome? Outcome(string id) => report.Tests.FirstOrDefault(t => t.TestID == id);

        public bool Has(VerificationReport.Code code, VerificationReport.Severity? severity = null) =>
            report.Issues.Any(i => i.Code == code && (severity is null || i.Severity == severity));
    }
}

/// Swift compares a dossier, a draft or a report with `==`, field by field: here by what they write as JSON, which is every field
/// the type has (a record compares its lists by reference, and `Assert.Equivalent` walks a dossier's derived properties for ever).
internal static class Same
{
    public static void As(ProblemDossier expected, ProblemDossier actual) =>
        Assert.Equal(DossierJSON.Compact(expected), DossierJSON.Compact(actual));

    public static void As(DossierDraft expected, DossierDraft actual) =>
        Assert.Equal(DossierJSON.Compact(expected), DossierJSON.Compact(actual));

    public static void As(VerificationReport expected, VerificationReport actual) =>
        Assert.Equal(DossierJSON.Compact(expected), DossierJSON.Compact(actual));

    /// Two lists of tests, compared as a dossier holding them compares its tests.
    public static void As(List<TestCase> expected, List<TestCase> actual) =>
        As(Fixtures.ClosestPair with { Tests = expected }, Fixtures.ClosestPair with { Tests = actual });
}
