using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier.Tests;

// The Codebase room's core with no view, on small pages made here in our own words. Every model is a fake:
// nothing here reaches a real model or an API key.

/// Passes the tests it is told to, and remembers what each run was given.
internal sealed class CodebaseFakeRunner : ICodeRunner
{
    public sealed record Call(List<string> Tests, List<string> Methods, Dictionary<string, string> Files);

    private readonly Lock gate = new();
    private readonly List<Call> calls = [];
    private HashSet<string> failing = [];
    private Dictionary<string, CaseResult.OutcomeType> outcomes = [];

    public void Fail(HashSet<string> ids)
    {
        lock (gate) { failing = ids; outcomes = []; }
    }

    /// Fails `id` the way `outcome` says: a wrong answer, a timeout, a crash.
    public void Fail(string id, CaseResult.OutcomeType outcome)
    {
        lock (gate) { failing.Add(id); outcomes[id] = outcome; }
    }

    public List<Call> Runs
    {
        get { lock (gate) return [.. calls]; }
    }

    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python, CodeLanguage.Java]);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
        Run(new BuildProject(language, new Dictionary<string, string> { ["solution.py"] = code }, "solution.py"), dossier, tests);

    public Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests)
    {
        var methods = dossier.Signature is Signature.Design { Value: var d } ? d.Methods.Select(m => m.Name).ToList() : [];
        HashSet<string> failing;
        Dictionary<string, CaseResult.OutcomeType> outcomes;
        lock (gate)
        {
            calls.Add(new Call(tests.Select(t => t.Id).ToList(), methods, new Dictionary<string, string>(project.Files)));
            failing = [.. this.failing];
            outcomes = new Dictionary<string, CaseResult.OutcomeType>(this.outcomes);
        }
        var cases = tests.Select(test => new CaseResult(
            test.Id, passed: !failing.Contains(test.Id), visible: test.Visible, args: test.Args, expected: test.Expected,
            actual: failing.Contains(test.Id) ? "wrong" : test.Expected, stdout: "", error: null, timeMs: 1,
            outcome: failing.Contains(test.Id) ? outcomes.GetValueOrDefault(test.Id, CaseResult.OutcomeType.Wrong) : CaseResult.OutcomeType.Passed)).ToList();
        return Task.FromResult(new RunResult(cases.All(c => c.Passed) ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, project.Language, cases, 1));
    }
}

/// Answers every request with the next scripted text, word by word, and keeps the requests. Each event is handed out only when
/// the caller asks for it, so `Read` says how far each call was read.
internal sealed class CodebaseFakeModel : IChatModel
{
    public string ProviderName => "fake";
    private readonly Lock gate = new();
    private readonly List<string> replies;
    private readonly List<ChatRequest> seen = [];
    private List<ChatCompletion.StopReasonType> stops = [];
    private readonly List<(int Read, int Of)> taken = [];

    public CodebaseFakeModel(params string[] replies) { this.replies = [.. replies]; }

    /// How each reply ends, in order; a reply past the list ends its turn.
    public CodebaseFakeModel Ending(params ChatCompletion.StopReasonType[] reasons)
    {
        lock (gate) stops = [.. reasons];
        return this;
    }

    public List<ChatRequest> Requests
    {
        get { lock (gate) return [.. seen]; }
    }

    /// For each call, how many of its events the caller read, and how many it had.
    public List<(int Read, int Of)> Read
    {
        get { lock (gate) return [.. taken]; }
    }

    public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        string text;
        ChatCompletion.StopReasonType stop;
        var events = new List<ChatEvent>();
        int call;
        lock (gate)
        {
            seen.Add(request);
            text = "All right.";
            if (replies.Count > 0) { text = replies[0]; replies.RemoveAt(0); }
            stop = ChatCompletion.StopReasonType.EndTurn;
            if (stops.Count > 0) { stop = stops[0]; stops.RemoveAt(0); }
            for (var i = 0; i < text.Length; i += 7) events.Add(new ChatEvent.TextDelta(text.Substring(i, Math.Min(7, text.Length - i))));
            events.Add(new ChatEvent.Completed(new ChatCompletion(text, stop, new Usage(), 0.1, request.Model)));
            taken.Add((0, events.Count));
            call = taken.Count - 1;
        }
        await Task.CompletedTask;
        foreach (var @event in events)
        {
            lock (gate) taken[call] = (taken[call].Read + 1, taken[call].Of);
            yield return @event;
        }
    }
}

/// A chat model whose stream ends with text and no ending at all.
internal sealed class CodebaseNoEndingModel : IChatModel
{
    public string ProviderName => "no-ending";

    public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        await Task.CompletedTask;
        yield return new ChatEvent.TextDelta("Some words");
    }
}

/// A chat model that records a failure if anything asks it anything.
internal sealed class CodebaseTripwireModel : IChatModel
{
    public string ProviderName => "tripwire";

    public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        await Task.CompletedTask;
        Assert.Fail($"a model was asked: {request.Purpose}");
        yield break;
    }
}

internal static class CodebasePages
{
    /// Raw DEFLATE of `value`'s JSON in base64, as the catalog build stores a large test's calls.
    internal static JsonObject Packed(JsonNode value)
    {
        var json = Encoding.UTF8.GetBytes(value.ToJsonString());
        using var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, CompressionLevel.Optimal, leaveOpen: true)) deflate.Write(json);
        return new JsonObject { ["deflate"] = Convert.ToBase64String(output.ToArray()), ["bytes"] = json.Length };
    }

    internal static JsonObject Test(string id, string phase, string[]? calls = null, string? inputs = null, string? expected = null) =>
        new()
        {
            ["id"] = id, ["phase"] = phase,
            ["args"] = new JsonObject
            {
                ["calls"] = new JsonArray((calls ?? ["Counter", "add", "total"]).Select(c => (JsonNode?)JsonValue.Create(c)).ToArray()),
                ["inputs"] = JsonNode.Parse(inputs ?? """[[], ["a"], []]"""),
            },
            ["expected"] = JsonNode.Parse(expected ?? "[null, null, 1]"),
        };

    /// A tally project: fix, build and scale, or explain, fix and speed-up.
    internal static byte[] Page(bool reading = false, int longFile = 3)
    {
        var phases = reading
            ? JsonNode.Parse("""
                [{"id": "explain", "title": "Explain", "kind": "explain", "brief": "Say what the counter does."},
                 {"id": "fix", "title": "Fix", "kind": "fix", "brief": "Make the failing tests pass."},
                 {"id": "speed-up", "title": "Speed up", "kind": "speed-up", "brief": "Make it fast.", "stackMb": 8}]
                """)!
            : JsonNode.Parse("""
                [{"id": "fix", "title": "Fix", "kind": "fix", "brief": "Make the failing tests pass."},
                 {"id": "build", "title": "Build", "kind": "build", "brief": "Add reset."},
                 {"id": "scale", "title": "Scale", "kind": "scale", "brief": "Make it fast.", "stackMb": 8}]
                """)!;
        var last = reading ? "speed-up" : "scale";
        var second = reading ? "fix" : "build";
        var methods = JsonNode.Parse($$"""
            [{"name": "add", "params": [{"name": "word", "type": "string"}], "returns": "void", "phase": "fix"},
             {"name": "total", "params": [], "returns": "int", "phase": "fix"},
             {"name": "reset", "params": [], "returns": "void", "phase": "{{(reading ? "fix" : "build")}}"}]
            """)!;
        var body = string.Join("\n", Enumerable.Range(1, longFile).Select(i => $"    # line {i}"));
        var examples = new JsonArray(Test("ex-fix", "fix"), Test("ex-second", second), Test("ex-last", last));
        if (!reading) examples.RemoveAt(examples.Count - 1);
        var big = new JsonObject
        {
            ["id"] = $"big-{last}", ["phase"] = last, ["timeMs"] = new JsonObject { ["python"] = 9000, ["java"] = 3000 },
            ["args"] = Packed(JsonNode.Parse("""{"calls": ["Counter", "add", "total"], "inputs": [[], ["b"], []]}""")!),
            ["expected"] = new JsonObject { ["sha256"] = new string('0', 64), ["bytes"] = 12 },
        };
        var page = new JsonObject
        {
            ["id"] = "tally", ["title"] = "Tally", ["summary"] = "A word counter.", ["difficulty"] = "easy", ["track"] = "projects", ["topic"] = "tools",
            ["domain"] = "codebase", ["statement"] = "You have joined the team that owns a word counter.",
            ["formats"] = reading ? JsonNode.Parse("""["code-reading", "on-your-own"]""") : JsonNode.Parse("""["inherited-project", "assessment", "on-your-own"]"""),
            ["signature"] = new JsonObject { ["kind"] = "class", ["name"] = "Counter", ["constructor"] = new JsonArray(), ["methods"] = methods },
            ["compare"] = new JsonObject { ["mode"] = "exact" },
            ["limits"] = new JsonObject { ["timeMs"] = 2000, ["memoryMb"] = 256 },
            ["codebase"] = new JsonObject
            {
                ["phases"] = phases,
                ["start"] = new JsonObject
                {
                    ["python"] = new JsonObject
                    {
                        ["entry"] = "solution.py",
                        ["files"] = new JsonObject
                        {
                            ["solution.py"] = "from tally.counter import Counter\n",
                            ["tally/counter.py"] = $"class Counter:\n{body}\n    def add(self, word):\n        pass\n",
                        },
                    },
                    ["java"] = new JsonObject { ["entry"] = "Counter.java", ["files"] = new JsonObject { ["Counter.java"] = "class Counter {}\n" } },
                },
                ["explain"] = reading
                    ? JsonNode.Parse("""[{"id": "what-it-counts", "phase": "explain", "question": "What does add count?"}, {"id": "when-it-resets", "phase": "explain", "question": "When does the total go back?"}]""")
                    : new JsonArray(),
            },
            ["tests"] = new JsonObject
            {
                ["examples"] = examples,
                ["hidden"] = new JsonArray(Test("hid-fix", "fix"), Test("hid-second", second), Test("hid-last", last), big),
            },
            // A locally built file still carries what the room holds back; reading the question must leave it out.
            ["heldBack"] = new JsonObject
            {
                ["bugs"] = JsonNode.Parse("""[{"id": "T1", "what": "add skips every word", "tests": ["ex-fix"], "neverReveal": ["skips every word"], "phase": "fix"}]"""),
                ["explain"] = reading ? JsonNode.Parse("""[{"id": "what-it-counts", "phase": "explain", "key": "every word given, repeats included"}]""") : new JsonArray(),
                ["reference"] = JsonNode.Parse("""{"code": {"python": "class Counter: reference-only"}, "files": {"python": {"tally/counter.py": "reference-only"}}}"""),
            },
        };
        return Encoding.UTF8.GetBytes(page.ToJsonString());
    }

    internal static CodebaseQuestion Question(bool reading = false, int longFile = 3) => CodebasePage.Question(Page(reading, longFile));

    /// The page with its hidden tests taken away, as a page that is served without them (`NoHiddenTests`).
    internal static byte[] PageWithoutHiddenTests()
    {
        var page = JsonNode.Parse(Page())!.AsObject();
        page["tests"]!.AsObject().Remove("hidden");
        return Encoding.UTF8.GetBytes(page.ToJsonString());
    }

    internal static CodebaseAssistantModels Assistant(IChatModel fast, IChatModel? strong = null) =>
        new(new CodebaseAssistantModels.Choice(fast, "fast-model"), strong is null ? null : new CodebaseAssistantModels.Choice(strong, "strong-model"));
}

public class CodebaseLoadingTests
{
    [Fact]
    public void APageReadsIntoPhasesProjectsAndTests()
    {
        var q = CodebasePages.Question();
        Assert.Equal([CodebaseFormat.InheritedProject, CodebaseFormat.Assessment, CodebaseFormat.OnYourOwn], q.Formats);
        Assert.Equal([CodebasePhaseKind.Fix, CodebasePhaseKind.Build, CodebasePhaseKind.Scale], q.Phases.Select(p => p.Kind));
        Assert.Equal(8, q.Phases.Last().StackMb);
        Assert.Equal([CodeLanguage.Python, CodeLanguage.Java], q.Languages);
        Assert.Equal("solution.py", q.Start[CodeLanguage.Python].Entry);
        Assert.Equal("build", q.MethodPhases["reset"]);
        Assert.False(q.TestsMissing);
        var big = Assert.Single(q.Dossier.Tests, t => t.Id == "big-scale");
        Assert.True(big.TimeMs?.Milliseconds(CodeLanguage.Java) == 3000 && big.TimeMs?.Milliseconds(CodeLanguage.Python) == 9000);
        Assert.True(big.StackMb == 8, "a test runs on its phase's stack");
        Assert.True(big.Args.Count == 0 && q.PackedTests.ContainsKey("big-scale"), "a large test stays packed until a run needs it");
        Assert.Null(q.Dossier.Tests.First(t => t.Id == "hid-fix").StackMb);
    }

    [Fact]
    public void TheHeldBackPartIsReadOnlyOnPurpose()
    {
        var held = Assert.IsType<CodebaseHeldBack>(CodebasePage.HeldBackInQuestionFile(CodebasePages.Page()));
        Assert.Equal(["T1"], held.Bugs.Select(b => b.Id));
        Assert.Equal("class Counter: reference-only", held.Reference.Code["python"]);
        // A served page has none.
        var page = JsonNode.Parse(CodebasePages.Page())!.AsObject();
        page.Remove("heldBack");
        Assert.Null(CodebasePage.HeldBackInQuestionFile(Encoding.UTF8.GetBytes(page.ToJsonString())));
    }

    [Fact]
    public void WithoutHiddenTestsTheQuestionStillReads()
    {
        var page = CodebasePages.PageWithoutHiddenTests();
        var q = CodebasePage.Question(page);
        Assert.True(q.TestsMissing && q.Dossier.Tests.All(t => t.Visible));
        // The served hidden tests file puts them back.
        var hidden = Encoding.UTF8.GetBytes(new JsonArray(CodebasePages.Test("hid-fix", "fix")).ToJsonString());
        var joined = CodebasePage.Question(page, hidden);
        Assert.True(!joined.TestsMissing && joined.Dossier.Tests.Any(t => t.Id == "hid-fix" && !t.Visible));
    }

    [Fact]
    public void ALargeTestIsInflatedBeforeARun()
    {
        var q = CodebasePages.Question().Inflated();
        var big = Assert.Single(q.Dossier.Tests, t => t.Id == "big-scale");
        Assert.Equal<JSONValue>([JSONValue.Parse("""["Counter","add","total"]"""), JSONValue.Parse("""[[],["b"],[]]""")], big.Args);
        Assert.Empty(q.PackedTests);
        Assert.Throws<CodebaseQuestion.InflateError>(() => CodebaseQuestion.Inflate("not base64!", "x"));
    }

    [Fact]
    public void FormatsRunTheirPhases()
    {
        var q = CodebasePages.Question();
        Assert.Equal(["fix", "build", "scale"], q.PhasesFor(CodebaseFormat.InheritedProject).Select(p => p.Id));
        Assert.Equal(["fix", "build"], q.PhasesFor(CodebaseFormat.Assessment).Select(p => p.Id));
        var reading = CodebasePages.Question(reading: true);
        Assert.Equal(["explain", "fix", "speed-up"], reading.PhasesFor(CodebaseFormat.CodeReading).Select(p => p.Id));
        Assert.Equal(["explain", "fix", "speed-up"], reading.PhasesFor(CodebaseFormat.OnYourOwn).Select(p => p.Id));
        Assert.False(CodebaseFormat.InheritedProject.Runs(reading.Phases[0]), "an explain phase runs only in Code reading and On your own");
        Assert.Equal([CodebaseFormat.InheritedProject, CodebaseFormat.Assessment, CodebaseFormat.OnYourOwn], CodebaseFormat.Formats(1 | 4 | 8));
    }
}

public class CodebasePhaseTests
{
    [Fact]
    public async Task ARunJudgesTheExamplesAndAScalePhasesLargeTestsAndOpensTheNextWhenAllPass()
    {
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, runner, new ManualClock());
        Assert.Equal(["fix"], session.Progress.Open.Select(p => p.Id));
        Assert.Equal(["ex-fix"], session.VisibleTests.Select(t => t.Id));

        runner.Fail(["ex-fix"]);
        var first = await session.Run();
        Assert.NotNull(first);
        Assert.Null(first.Opened);
        Assert.Equal(["ex-fix"], runner.Runs[0].Tests);
        Assert.Equal(["add", "total"], runner.Runs[0].Methods);

        runner.Fail([]);
        var second = await session.Run();
        Assert.NotNull(second);
        Assert.Equal("build", second.Opened);
        Assert.Equal("Add reset.", session.Progress.Current?.Brief);
        Assert.Equal(["Scale"], session.Progress.Locked.Select(p => p.Title));

        await session.Run();
        Assert.Equal(["ex-fix", "ex-second"], runner.Runs[2].Tests);
        Assert.Equal(["add", "total", "reset"], runner.Runs[2].Methods);
        Assert.Equal(["fix", "build", "scale"], session.Progress.Open.Select(p => p.Id));

        await session.Run();
        Assert.Equal(["ex-fix", "ex-second", "big-scale"], runner.Runs[3].Tests);
        Assert.True(session.Progress.IsComplete);
        Assert.Equal(["run", "run", "phase-opened", "run", "phase-opened", "run"], session.Log.Lines.Select(l => l.Action.Kind));
        // A run line counts only what the run judged.
        var counts = session.Log.Lines.Select(l => l.Action).OfType<CodebaseAction.Run>().Select(r => r.Of).ToList();
        Assert.Equal([1, 1, 2, 3], counts);
        var firstLine = Assert.IsType<CodebaseAction.Run>(session.Log.Lines[0].Action);
        Assert.True(firstLine.Phase == "fix" && firstLine.Passed == 0 && firstLine.Of == 1);
    }

    [Fact]
    public async Task AFailingHiddenEdgeTestNeitherShowsNorHoldsAPhaseShut()
    {
        var runner = new CodebaseFakeRunner();
        runner.Fail(["hid-fix", "hid-second", "hid-last"]);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, runner, new ManualClock(),
                                          CodebasePages.Assistant(new CodebaseFakeModel()));
        for (var i = 0; i < 3; i++) await session.Run();
        Assert.True(session.Progress.IsComplete, "the gate is the examples and the large tests");
        var judged = runner.Runs.SelectMany(r => r.Tests).ToList();
        Assert.DoesNotContain(judged, t => t.StartsWith("hid-", StringComparison.Ordinal));
        var seen = string.Join(" ", session.LastRun?.Result.Cases.Select(c => c.TestID) ?? [])
            + " " + string.Join(" ", session.Log.Lines) + " " + string.Join(" ", session.Attempt().LastRun?.Phases ?? []);
        Assert.DoesNotContain("hid-", seen);
        Assert.True(session.Attempt().LastRun?.Outcomes?.All(o => o.Hidden.Total == 0));
        Assert.True(session.PhasesPassed.Count == 0 && session.Attempt().PhasesPassed.Count == 0, "nothing is passed before the judge");
    }

    // 27 Nov: two large tests failed on wrong answers, the room showed a time and a cross, and the person went after speed.
    [Fact]
    public async Task ARunSaysWhyEachTestFailedAndTheWorkLogKeepsIt()
    {
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, runner, new ManualClock());
        await session.Run(); await session.Run();
        runner.Fail("big-scale", CaseResult.OutcomeType.Wrong);
        runner.Fail("ex-fix", CaseResult.OutcomeType.Timeout);
        var run = await session.Run();
        Assert.NotNull(run);
        var line = session.Log.Lines[^1];
        Assert.Equal("1 wrong answer, 1 too slow", line.Failed?.Text);
        Assert.All(session.Log.Lines.SkipLast(1), l => Assert.Null(l.Failed));
        var json = session.Log.JsonLines();
        Assert.Contains("\"failed\":{\"slow\":1,\"wrong\":1}", json);
        Assert.Equal(line.Failed, CodebaseWorkLog.Parse(json).Lines[^1].Failed);
        // The phase's verdict counts the same causes, and no test is named.
        var scale = run.Outcomes(session.Question.Phases).First(o => o.Phase == "scale");
        Assert.Equal("1 wrong answer", scale.Failed?.Text);
        Assert.False(json.Contains("big-scale") || json.Contains("ex-fix"));
        // A project that never built says its tests didn't run, not that they were slow.
        Assert.Equal("1 didn't run", new CodebaseFailures([new CaseResult(session.Question.Dossier.Tests[0])]).Text);
        Assert.Equal("out of memory", CodebaseTestFailure.Of(CaseResult.OutcomeType.MemoryLimit)?.Label);
        Assert.Equal("crashed", CodebaseTestFailure.Of(CaseResult.OutcomeType.Error)?.Label);
    }

    [Fact]
    public async Task AFailingLargeTestHoldsTheScaleOrSpeedUpPhaseShut()
    {
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, runner, new ManualClock());
        await session.Run(); await session.Run();
        runner.Fail(["big-scale"]);
        var run = await session.Run();
        Assert.NotNull(run);
        Assert.False(session.Progress.IsDone(session.Question.Phase("scale")!));
        Assert.Equal(new CodebasePhaseOutcome.Count(0, 1), run.Outcomes(session.Question.Phases)[^1].Large);

        // Code reading's speed-up phase runs its large tests too; its fix phase runs only its examples.
        var reading = new CodebaseSession(CodebasePages.Question(reading: true), CodebaseFormat.OnYourOwn, CodeLanguage.Python, runner, new ManualClock());
        reading.Answer("what-it-counts", "words");
        reading.Answer("when-it-resets", "on reset");
        runner.Fail([]);
        await reading.Run();
        Assert.Equal(["ex-fix", "ex-second"], runner.Runs[^1].Tests);
        runner.Fail(["big-speed-up"]);
        await reading.Run();
        Assert.Equal(["ex-fix", "ex-second", "ex-last", "big-speed-up"], runner.Runs[^1].Tests);
        Assert.False(reading.Progress.IsComplete);
    }

    [Fact]
    public async Task FinishJudgesEveryTestOfTheOpenPhasesAndThatVerdictIsTheRecord()
    {
        var runner = new CodebaseFakeRunner();
        var clock = new ManualClock();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, runner, clock,
                                          CodebasePages.Assistant(new CodebaseFakeModel()));
        for (var i = 0; i < 3; i++) await session.Run();
        var lines = session.Log.Lines.Count;
        runner.Fail(["hid-second"]);
        var verdict = await session.Finish();
        Assert.NotNull(verdict);
        Assert.Equal(["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"], runner.Runs[^1].Tests);
        Assert.Equal(lines, session.Log.Lines.Count);
        var outcomes = verdict.Outcomes(session.Question.Phases);
        Assert.Equal(["fix", "build", "scale"], outcomes.Select(o => o.Phase));
        Assert.True(outcomes[1].Hidden == new CodebasePhaseOutcome.Count(0, 1) && outcomes[1].Examples == new CodebasePhaseOutcome.Count(1, 1) && !outcomes[1].Passed);
        Assert.True(outcomes[2].Large == new CodebasePhaseOutcome.Count(1, 1) && outcomes[2].Hidden == new CodebasePhaseOutcome.Count(1, 1));
        Assert.Equal(["fix", "build", "scale"], session.Progress.Passed);
        Assert.Equal(["fix", "scale"], session.PhasesPassed);
        var attempt = session.Attempt();
        Assert.Equal(["fix", "scale"], attempt.PhasesPassed);
        Assert.Equal(outcomes, attempt.Verdict?.Outcomes);
        Assert.Empty(attempt.Verdict!.Result.Cases.First(c => c.TestID == "hid-second").Args);
        // Finish judges once; the room runs nothing after it.
        Assert.Same(verdict, await session.Finish());
        Assert.Equal(4, runner.Runs.Count);
        Assert.Null(await session.Run());
    }

    [Fact]
    public async Task FinishWithoutTheHiddenTestsJudgesNothing()
    {
        var question = CodebasePages.Question();
        question.TestsMissing = true;
        question.Dossier.Tests.RemoveAll(t => !t.Visible);
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, runner, new ManualClock());
        await session.Run();
        Assert.Null(await session.Finish());
        Assert.Single(runner.Runs);
        Assert.True(session.Attempt().Verdict is null && session.PhasesPassed.Count == 0);
    }

    [Fact]
    public void ARunStoppedEarlyOpensNothing()
    {
        var q = CodebasePages.Question();
        var progress = new CodebaseProgress(q, CodebaseFormat.InheritedProject);
        var tests = q.Tests(["fix"]);
        var dossier = q.DossierFor(["fix"], tests);
        var compiled = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], 1).Covering(tests);
        Assert.Null(progress.Record(compiled, dossier));
        Assert.Single(progress.Open);
    }

    [Fact]
    public async Task AssessmentSubmitJudgesEveryHiddenTestScaleIncluded()
    {
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.Assessment, CodeLanguage.Python, runner, new ManualClock(),
                                          CodebasePages.Assistant(new CodebaseFakeModel()));
        Assert.Equal(["fix", "build"], session.Phases.Select(p => p.Id));
        await session.Run();
        await session.Run();
        Assert.True(session.Progress.IsComplete);
        Assert.Equal([["ex-fix"], ["ex-fix", "ex-second"]], runner.Runs.Select(r => r.Tests));
        runner.Fail(["hid-second"]);
        var submitted = await session.Submit();
        Assert.Equal(["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"], runner.Runs[^1].Tests);
        Assert.Equal(6, submitted.Result.Cases.Count);
        Assert.True(session.Submission is not null && session.Verdict is null);
        Assert.DoesNotContain(session.Log.Lines, l => l.Action.Kind == "run" && l.Id > 4);
        Assert.Equal(["fix"], session.PhasesPassed);
        Assert.Same(submitted, await session.Finish());
        Assert.Equal(3, runner.Runs.Count);
    }

    [Fact]
    public async Task AssessmentFinishWithoutSubmitHandsTheWorkIn()
    {
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.Assessment, CodeLanguage.Python, runner, new ManualClock(),
                                          CodebasePages.Assistant(new CodebaseFakeModel()));
        await session.Run();
        var finished = await session.Finish();
        Assert.NotNull(finished);
        Assert.Equal(["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"], runner.Runs[^1].Tests);
        Assert.True(ReferenceEquals(session.Submission, finished) && session.Verdict is null);
        Assert.Same(finished, await session.Finish());
        Assert.Equal(2, runner.Runs.Count);
    }

    [Fact]
    public async Task SubmitIsAssessmentsOnly()
    {
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new CodebaseFakeRunner(), new ManualClock());
        await Assert.ThrowsAsync<CodebaseSessionError.NotAnAssessment>(() => session.Submit());
    }

    [Fact]
    public async Task ExplainOpensTheNextPhaseOnceEveryQuestionHasAnAnswer()
    {
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(reading: true), CodebaseFormat.OnYourOwn, CodeLanguage.Python, runner, new ManualClock(),
                                          heldBack: () => Task.FromResult(CodebasePage.HeldBackInQuestionFile(CodebasePages.Page(reading: true))!));
        Assert.Null(await session.Run());
        Assert.Equal(["what-it-counts", "when-it-resets"], session.OpenQuestions.Select(q => q.Id));
        Assert.Null(await session.RevealKey("what-it-counts"));
        session.Answer("what-it-counts", "every word");
        Assert.Single(session.Progress.Open);
        Assert.Equal("every word given, repeats included", await session.RevealKey("what-it-counts"));
        session.Answer("when-it-resets", "   ");
        Assert.Single(session.Progress.Open);
        session.Answer("when-it-resets", "on reset");
        Assert.Equal(["explain", "fix"], session.Progress.Open.Select(p => p.Id));
        Assert.Equal(new CodebaseAction.PhaseOpened("fix"), session.Log.Lines[^1].Action);
        var unknown = Assert.Throws<CodebaseSessionError.UnknownQuestion>(() => session.Answer("nope", "x"));
        Assert.Equal("nope", unknown.Id);
    }

    [Fact]
    public async Task WithAIExplainAnswersAreKeptAndNoKeyIsShown()
    {
        var session = new CodebaseSession(CodebasePages.Question(reading: true), CodebaseFormat.CodeReading, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(new CodebaseFakeModel()),
                                          heldBack: () => { Assert.Fail("a With AI room loaded what it holds back"); throw new OperationCanceledException(); });
        session.Answer("what-it-counts", "every word");
        session.Answer("when-it-resets", "on reset");
        Assert.Null(await session.RevealKey("what-it-counts"));
        Assert.Equal(new Dictionary<string, string> { ["what-it-counts"] = "every word", ["when-it-resets"] = "on reset" }, session.Attempt().Answers);
    }
}

public class CodebaseAssistantTests
{
    [Fact]
    public async Task OnYourOwnNeverReachesAModel()
    {
        var q = CodebasePages.Question();
        Assert.Throws<CodebaseSessionError.AssistantNotAllowed>(() =>
            new CodebaseSession(q, CodebaseFormat.OnYourOwn, CodeLanguage.Python, new CodebaseFakeRunner(), assistant: CodebasePages.Assistant(new CodebaseTripwireModel())));
        var session = new CodebaseSession(q, CodebaseFormat.OnYourOwn, CodeLanguage.Python, new CodebaseFakeRunner(), new ManualClock());
        await Assert.ThrowsAsync<CodebaseSessionError.NoAssistant>(() => session.Ask("help"));
        Assert.Throws<CodebaseSessionError.AssistantMissing>(() =>
            new CodebaseSession(q, CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner()));
    }

    [Fact]
    public async Task TheRequestHoldsTheBriefAndTheFileListAndNothingElse()
    {
        // A search for everything and a read of every file: what comes back is the project's files and nothing else.
        var model = new CodebaseFakeModel("LOOKUP search .", "LOOKUP read tally/counter.py", "LOOKUP read solution.py", "Look at add in tally/counter.py:3.");
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        session.Edit("tally/counter.py", "class Counter:\n    edited now\n");
        await session.Ask("Why does total stay at zero?");
        Assert.Equal(4, model.Requests.Count);
        var request = model.Requests[0];
        Assert.True(request.Purpose == ChatRequest.PurposeType.Assistant && request.Model == "fast-model");
        var system = string.Concat(request.System.Select(b => b.Text));
        Assert.Contains("You have joined the team that owns a word counter.", system);
        Assert.Contains("Make the failing tests pass.", system);
        Assert.DoesNotContain("Add reset.", system);
        Assert.True(system.Contains("tally/counter.py (2 lines)") && system.Contains("solution.py (1 line)"), "the file list, with lengths");
        Assert.False(system.Contains("edited now") || system.Contains("from tally.counter import"), "no file's text");
        Assert.DoesNotContain("=== tally/counter.py ===", system);
        Assert.True(string.Concat(model.Requests[^1].Messages.Select(m => m.Text)).Contains("edited now"), "a lookup reads the files as they are now");
        foreach (var sent in model.Requests.Select(r => string.Concat(r.System.Select(b => b.Text)) + string.Concat(r.Messages.Select(m => m.Text))))
        {
            foreach (var held in new[] { "skips every word", "T1", "reference-only", "hid-fix", "big-scale", "ex-fix", "every word given" })
            {
                Assert.False(sent.Contains(held), $"{held} reached the assistant");
            }
        }
        Assert.Empty(PromptLibrary.Placeholders(system));
    }

    [Fact]
    public async Task AReadGivesAtMost200LinesAndSaysWhenItCuts()
    {
        var model = new CodebaseFakeModel("LOOKUP read tally/counter.py", "It is long.");
        var session = new CodebaseSession(CodebasePages.Question(longFile: 260), CodebaseFormat.InheritedProject, CodeLanguage.Python,
                                          new CodebaseFakeRunner(), new ManualClock(), CodebasePages.Assistant(model));
        await session.Ask("What is in counter.py?");
        Assert.Contains("tally/counter.py (263 lines)", string.Concat(model.Requests[0].System.Select(b => b.Text)));
        var result = model.Requests[^1].Messages[^1].Text;
        Assert.True(result.Contains("200: ") && result.Contains("# line 199") && !result.Contains("201: "));
        Assert.Contains("Cut at 200 lines. Read from line 201 for more.", result);
        Assert.Equal("Read counter.py, lines 1–200", session.Chat[0].Lookups[0].Summary);
    }

    [Fact]
    public async Task AssessmentRepliesHaveTheirCodeBlocksCutToThreeLines()
    {
        var @long = string.Join("\n", Enumerable.Range(1, 10).Select(i => $"    step_{i}()"));
        var model = new CodebaseFakeModel($"Try this:\n```python\n{@long}\n```\nThen run it.\n```python\nx = 1\n```");
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.Assessment, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        var turn = await session.Ask("Write it all for me");
        Assert.Equal(3, turn.Reply.CodeBlocks[0].Split('\n').Length);
        Assert.True(turn.Reply.Text.Contains("step_3()") && !turn.Reply.Text.Contains("step_4()"));
        Assert.Contains(CodebaseReply.CutNote(3), turn.Reply.Text);
        Assert.Contains("Then run it.", turn.Reply.Text);
        Assert.Equal("x = 1", turn.Reply.CodeBlocks[1]);
        Assert.Equal([0], turn.Reply.CutBlocks);
        var system = string.Concat(model.Requests[0].System.Select(b => b.Text));
        Assert.Contains("at most 3 lines", system);
        Assert.Equal(4, Assert.IsType<CodebaseAction.Reply>(session.Log.Lines[^1].Action).CodeLines);
        // In the other formats a block is left whole.
        var open = new CodebaseReply($"```python\n{@long}\n```", null);
        Assert.Equal(10, open.CodeBlocks[0].Split('\n').Length);
    }

    [Fact]
    public void ACutBlockIsNeverShownWholeWhileItStreams()
    {
        var partial = "```python\n" + string.Join("\n", Enumerable.Range(1, 9).Select(i => $"a{i}"));
        var reply = new CodebaseReply(partial, 6);
        Assert.DoesNotContain("a7", reply.Text);
        Assert.Contains(CodebaseReply.CutNote(6), reply.Text);
    }

    // The 27 Nov cut: a reply of 468 characters stopped at the output limit inside a code block and was kept as done.
    [Fact]
    public async Task AReplyThatStopsAtTheLimitIsKeptAndMarkedCut()
    {
        var model = new CodebaseFakeModel("The fix:\n```python\ndef add(self, word):\n    self.n +").Ending(ChatCompletion.StopReasonType.MaxTokens);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        var turn = await session.Ask("Give me the fix");
        Assert.True(turn.Cut == CodebaseChatTurn.CutType.Limit && turn.State is CodebaseChatTurn.StateType.Done);
        Assert.EndsWith("self.n +", turn.Reply.Text);
        Assert.True(model.Requests[0].MaxTokens >= 16_000, "thinking counts against the cap");
        Assert.Equal(["prompt", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
        // Saved with the chat, and a turn saved before `cut` existed still reads.
        var data = JsonSerializer.Serialize(turn, CoreJson.Default.CodebaseChatTurn);
        Assert.Equal(CodebaseChatTurn.CutType.Limit, JsonSerializer.Deserialize(data, CoreJson.Default.CodebaseChatTurn)!.Cut);
        var old = System.Text.Json.Nodes.JsonNode.Parse(data)!.AsObject();
        old.Remove("cut");
        Assert.Null(JsonSerializer.Deserialize(old.ToJsonString(), CoreJson.Default.CodebaseChatTurn)!.Cut);
    }

    [Fact]
    public async Task ContinueCarriesTheSameReplyOnFromWhereItStopped()
    {
        var model = new CodebaseFakeModel("The fix:\n```python\ndef add(self, word):\n    self.n +", " 1\n```\nThat is all.")
            .Ending(ChatCompletion.StopReasonType.MaxTokens, ChatCompletion.StopReasonType.EndTurn);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        var seen = new List<CodebaseWorkLogLine>();
        session.OnLine = seen.Add;
        var first = await session.Ask("Give me the fix");
        var line = first.ReplyLine!.Value;
        var linesBefore = session.Log.Lines.Count;
        var turn = await session.ContinueReply();
        Assert.True(session.Chat.Count == 1 && turn.Id == first.Id, "one reply, grown");
        Assert.True(turn.Cut is null && turn.State is CodebaseChatTurn.StateType.Done && turn.ReplyLine == line);
        Assert.Equal("The fix:\n```python\ndef add(self, word):\n    self.n + 1\n```\nThat is all.", turn.Raw);
        Assert.Equal(["def add(self, word):\n    self.n + 1"], turn.Reply.CodeBlocks);
        Assert.Equal(linesBefore, session.Log.Lines.Count);
        var grown = Assert.IsType<CodebaseAction.Reply>(session.Log.Lines[line - 1].Action);
        Assert.True(grown.Lines == turn.Reply.LineCount && grown.CodeLines == 2);
        Assert.Equal(line, seen[^1].Id);
        // What the model was sent: the prompt, the partial reply as its own, and the ask to carry on.
        var sent = model.Requests[^1].Messages;
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User], sent.Select(m => m.Role));
        Assert.True(sent[0].Text == "Give me the fix" && sent[1].Text == first.Raw);
        Assert.True(sent[2].Text.Contains("stopped before it was finished") && PromptLibrary.Placeholders(sent[2].Text).Count == 0);
        await Assert.ThrowsAsync<CodebaseSessionError.NothingToContinue>(() => session.ContinueReply());
        // The next prompt carries the whole reply as history.
        await session.Ask("Thanks");
        Assert.Contains(turn.Raw, model.Requests[^1].Messages.Select(m => m.Text));
    }

    [Fact]
    public async Task ACutReplyCanBeCutAgainAndOnlyTheNewestCanContinue()
    {
        var model = new CodebaseFakeModel("one two", " three", "other")
            .Ending(ChatCompletion.StopReasonType.MaxTokens, ChatCompletion.StopReasonType.MaxTokens, ChatCompletion.StopReasonType.EndTurn);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        await session.Ask("a");
        var again = await session.ContinueReply();
        Assert.True(again.Cut == CodebaseChatTurn.CutType.Limit && again.Raw == "one two three", "cut again: Continue stays");
        await session.Ask("b");
        await Assert.ThrowsAsync<CodebaseSessionError.NothingToContinue>(() => session.ContinueReply());
        Assert.True(session.Chat[0].Cut == CodebaseChatTurn.CutType.Limit && session.Chat[1].Cut is null);
    }

    [Fact]
    public async Task AReplyThatLostTheWholeCapToThinkingFailsInsteadOfBeingKeptEmpty()
    {
        var model = new CodebaseFakeModel("").Ending(ChatCompletion.StopReasonType.MaxTokens);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        await Assert.ThrowsAsync<CodebaseSessionError.OutOfRoom>(() => session.Ask("Why?"));
        Assert.True(session.Chat[0].State == new CodebaseChatTurn.StateType.Failed(new CodebaseSessionError.OutOfRoom().Message) && session.Chat[0].Cut is null);
        Assert.Null(session.Chat[0].ReplyLine);
    }

    // Any ending but a finished turn is a reply that may stop short: the context window, a pause, a stream that sent no ending.
    [Fact]
    public async Task AReplyThatEndsAnyWayButFinishedIsMarkedAndCanContinue()
    {
        foreach (var stop in new[] { ChatCompletion.StopReasonType.Other, ChatCompletion.StopReasonType.StopSequence, ChatCompletion.StopReasonType.Cancelled })
        {
            var model = new CodebaseFakeModel("Half of it", " and the rest.").Ending(stop, ChatCompletion.StopReasonType.EndTurn);
            var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                              new ManualClock(), CodebasePages.Assistant(model));
            var turn = await session.Ask("Explain");
            Assert.True(turn.Cut == CodebaseChatTurn.CutType.Early && turn.State is CodebaseChatTurn.StateType.Done, $"{stop}");
            Assert.True(turn.Cut!.Value.Line == "This reply stopped early." && CodebaseChatTurn.CutType.Limit.Line == "This reply was cut short.");
            var after = await session.ContinueReply();
            Assert.True(after.Cut is null && after.Raw == "Half of it and the rest.");
        }
        // A finished turn is not marked, and a stream that ended with no completion at all is.
        var done = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                       new ManualClock(), CodebasePages.Assistant(new CodebaseFakeModel("All of it.")));
        Assert.Null((await done.Ask("Explain")).Cut);
        var silent = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                         new ManualClock(), CodebasePages.Assistant(new CodebaseNoEndingModel()));
        Assert.Equal(CodebaseChatTurn.CutType.Early, (await silent.Ask("Explain")).Cut);
    }

    [Fact]
    public async Task AContinuationThatAddsNothingKeepsTheMarkAndSaysSo()
    {
        var model = new CodebaseFakeModel("Half of it", "").Ending(ChatCompletion.StopReasonType.MaxTokens, ChatCompletion.StopReasonType.MaxTokens);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        await session.Ask("Explain");
        await Assert.ThrowsAsync<CodebaseSessionError.OutOfRoom>(() => session.ContinueReply());
        Assert.True(session.Chat[0].Cut == CodebaseChatTurn.CutType.Limit && session.Chat[0].State is CodebaseChatTurn.StateType.Done
                    && session.Chat[0].Raw == "Half of it", "still cut, Continue stays");
    }

    [Fact]
    public async Task ARefusalIsDroppedUnreadNotShown()
    {
        var model = new CodebaseFakeModel("Half of something").Ending(ChatCompletion.StopReasonType.Refusal);
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(model));
        await Assert.ThrowsAsync<CodebaseSessionError.Declined>(() => session.Ask("Why?"));
        Assert.True(session.Chat[0].Reply.Text.Length == 0 && session.Chat[0].Raw.Length == 0);
        Assert.IsType<CodebaseChatTurn.StateType.Failed>(session.Chat[0].State);
    }

    [Fact]
    public async Task StrongOnlyWhereTheFormatAllowsIt()
    {
        var fast = new CodebaseFakeModel();
        var strong = new CodebaseFakeModel("Strong answer.");
        var inherited = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                            new ManualClock(), CodebasePages.Assistant(fast, strong));
        inherited.Choose(CodebaseAssistantModel.Strong);
        await inherited.Ask("Plan the build phase");
        Assert.True(strong.Requests[0].Model == "strong-model" && fast.Requests.Count == 0);
        Assert.Equal(["model-switched", "prompt", "reply"], inherited.Log.Lines.Select(l => l.Action.Kind));
        var prompt = Assert.IsType<CodebaseAction.Prompt>(inherited.Log.Lines[1].Action);
        Assert.True(prompt.Model == CodebaseAssistantModel.Strong && prompt.Words == 4);

        var reading = new CodebaseSession(CodebasePages.Question(reading: true), CodebaseFormat.CodeReading, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(fast, strong));
        Assert.Throws<CodebaseSessionError.StrongNotAllowed>(() => reading.Choose(CodebaseAssistantModel.Strong));
    }
}

public class CodebaseWorkLogTests
{
    private static string Here([CallerFilePath] string path = "") => path;

    [Fact]
    public async Task APasteIsTheAssistantsWhenItMatchesACodeBlockItWrote()
    {
        var model = new CodebaseFakeModel("Change add:\n```python\n    def add(self, word):\n        self.n += 1\n```", "No code here.");
        var clock = new ManualClock();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          clock, CodebasePages.Assistant(model));
        var turn = await session.Ask("How do I count?");
        await session.Ask("Thanks");
        clock.Advance(3);
        Assert.Equal("    def add(self, word):\n        self.n += 1", session.Copy(turn.Id, 0));
        // Re-indented, with a blank line: still the assistant's.
        var reply = session.Paste("def add(self, word):\n\n    self.n += 1\n", "tally/counter.py", "class Counter:\n    def add(self, word):\n        self.n += 1\n");
        Assert.Equal(turn.ReplyLine, reply);
        Assert.Contains("self.n += 1", session.Project.Files["tally/counter.py"]);
        // A line of its own isn't.
        Assert.Null(session.Paste("print('mine')", "tally/counter.py", "x"));
        // Part of a block counts.
        Assert.Null(session.Paste("self.n += 1\n", "tally/counter.py", "y"));
        var pastes = session.Log.Lines.Select(l => l.Action).OfType<CodebaseAction.Paste>().Select(p => p.Reply).ToList();
        Assert.Equal([turn.ReplyLine, null, null], pastes);
        var copy = session.Log.Lines.First(l => l.Action.Kind == "copy");
        Assert.Equal(new CodebaseAction.Copy(turn.ReplyLine!.Value, 0, 2), copy.Action);
    }

    [Fact]
    public void IdsRunFromOneAndTimesNeverGoBack()
    {
        var log = new CodebaseWorkLog();
        Assert.Equal(1, log.Record(new CodebaseAction.Open("a.py"), 2));
        Assert.Equal(2, log.Record(new CodebaseAction.Open("b.py"), 1));
        Assert.Equal([2000, 2000], log.Lines.Select(l => l.At));
        // Typing in one file is gathered until a pause or another action.
        log.Record(new CodebaseAction.Edit("b.py", 1, 0), 3);
        log.Record(new CodebaseAction.Edit("b.py", 2, 1), 5);
        Assert.True(log.Lines.Count == 3 && log.Lines[2].Action == new CodebaseAction.Edit("b.py", 3, 1));
        log.Record(new CodebaseAction.Edit("b.py", 1, 0), 30);
        Assert.Equal(4, log.Lines.Count);
        log.Record(new CodebaseAction.Open("a.py"), 31);
        log.Record(new CodebaseAction.Edit("b.py", 1, 0), 32);
        Assert.Equal([1, 2, 3, 4, 5, 6], log.Lines.Select(l => l.Id));
    }

    [Fact]
    public void LinesAreWrittenInTheFormatsShape()
    {
        var log = new CodebaseWorkLog();
        log.Record(new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 3), 1);
        log.Record(new CodebaseAction.Reply(1, 4, 2), 2);
        log.Record(new CodebaseAction.Paste("a.py", 2, null), 3);
        log.Record(new CodebaseAction.PhaseOpened("build"), 4);
        log.Record(new CodebaseAction.Lookup(1, CodebaseLookup.Tool.Read, "a.py", 12), 5);
        var text = log.JsonLines();
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => JsonDocument.Parse(l).RootElement).ToList();
        Assert.True(lines[0].GetProperty("kind").GetString() == "prompt" && lines[0].GetProperty("model").GetString() == "fast"
                    && lines[0].GetProperty("at").GetInt32() == 1000);
        Assert.True(lines[2].TryGetProperty("reply", out var reply) && reply.ValueKind == JsonValueKind.Null, "a paste names its reply, or null");
        Assert.Equal("phase-opened", lines[3].GetProperty("kind").GetString());
        Assert.True(lines[4].GetProperty("kind").GetString() == "lookup" && lines[4].GetProperty("tool").GetString() == "read"
                    && lines[4].GetProperty("target").GetString() == "a.py" && lines[4].GetProperty("results").GetInt32() == 12
                    && lines[4].GetProperty("prompt").GetInt32() == 1);
        Assert.Equal(log.Lines, CodebaseWorkLog.Parse(text).Lines);
        // The format's own example reads.
        var example = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "../../formats/examples/worklog.jsonl"));
        var parsed = CodebaseWorkLog.Parse(File.ReadAllText(example));
        Assert.Equal(new CodebaseAction.PhaseOpened("fix"), parsed.Lines[0].Action);
        Assert.Contains(parsed.Lines, l => l.Action == new CodebaseAction.Lookup(15, CodebaseLookup.Tool.Search, "def total", 2));
    }

    [Fact]
    public void EditsCountWholeLines()
    {
        Assert.Equal((2, 1), CodebaseWorkLog.LineChanges("a\nb\nc", "a\nB\nc\nd"));
    }

    [Fact]
    public async Task TheAttemptKeepsFormatAnswersChatAndLog()
    {
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          new ManualClock(), CodebasePages.Assistant(new CodebaseFakeModel()));
        session.Open("tally/counter.py");
        await session.Run();
        await session.Ask("What next?");
        var attempt = session.Attempt();
        Assert.True(attempt.Format == CodebaseFormat.InheritedProject && attempt.PhasesOpened.SequenceEqual(["fix", "build"]) && attempt.PhasesPassed.Count == 0);
        Assert.True(attempt.Chat.Count == 1 && attempt.Log.Count == session.Log.Lines.Count);
        var decoded = JsonSerializer.Deserialize(JsonSerializer.Serialize(attempt, CoreJson.Default.CodebaseAttempt), CoreJson.Default.CodebaseAttempt)!;
        Assert.Equivalent(attempt, decoded, strict: true);
        Assert.True(decoded.LastRun?.Result.Cases.All(c => c.Visible));
    }
}

public class CodebaseFreshTests
{
    [Fact]
    public async Task AFreshSessionKeepsTheAssistantAndStartsEmpty()
    {
        var question = CodebasePages.Question();
        var fast = new CodebaseFakeModel("one");
        var strong = new CodebaseFakeModel("two");
        var session = new CodebaseSession(question, CodebaseFormat.InheritedProject, CodeLanguage.Python, new CodebaseFakeRunner(),
                                          assistant: CodebasePages.Assistant(fast, strong));
        session.Choose(CodebaseAssistantModel.Strong);
        session.Edit("tally/counter.py", "class Counter:\n    pass\n");
        Assert.NotEmpty(session.Log.Lines);

        var next = session.Fresh(CodeLanguage.Java);
        Assert.True(next.Language == CodeLanguage.Java && next.Format == CodebaseFormat.InheritedProject);
        Assert.Equivalent(question.Start[CodeLanguage.Java], next.Project, strict: true);
        // The Strong pick is the new log's only line, as it is when a room opens on Strong.
        Assert.Equal([new CodebaseAction.ModelSwitched(CodebaseAssistantModel.Strong)], next.Log.Lines.Select(l => l.Action));
        Assert.True(next.Chat.Count == 0 && next.LastRun is null);
        Assert.NotNull(next.Rights);
        Assert.Equal(CodebaseAssistantModel.Strong, next.Model);
        Assert.Equal(CodeLanguage.Python, session.Language);

        await next.Ask("What does add do?");
        Assert.True(strong.Requests.Count == 1 && fast.Requests.Count == 0, "the same models answer");
    }

    [Fact]
    public void ALanguageTheProjectLacksThrows()
    {
        var question = CodebasePages.Question();
        var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, new CodebaseFakeRunner());
        Assert.ThrowsAny<CodebaseSessionError>(() => session.Fresh(CodeLanguage.Cpp));
    }
}
