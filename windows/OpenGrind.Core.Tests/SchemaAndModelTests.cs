using System.Text.Json;

namespace OpenGrind.Core.Tests;

public class SchemaTests
{
    public static TheoryData<string> Schemas => ["notebook", "report", "candidate"];

    [Theory]
    [MemberData(nameof(Schemas))]
    public void SchemasFollowStructuredOutputRules(string name)
    {
        var schema = name == "notebook" ? Notebook.Schema() : name == "report" ? Report.Schema() : SimulatedCandidateReply.Schema;
        Assert.Empty(Schema.Violations(schema));
    }

    [Fact]
    public void LintCatchesEachRule()
    {
        JSONValue bad = new Dictionary<string, JSONValue>
        {
            ["type"] = "object",
            ["properties"] = new Dictionary<string, JSONValue>
            {
                ["a"] = new Dictionary<string, JSONValue> { ["type"] = "integer", ["minimum"] = 0 },
                ["b"] = new Dictionary<string, JSONValue>
                {
                    ["type"] = "object",
                    ["properties"] = new Dictionary<string, JSONValue> { ["c"] = new Dictionary<string, JSONValue> { ["type"] = "string" } },
                },
            },
            ["required"] = new List<JSONValue> { "a" },
        };
        var v = Schema.Violations(bad);
        Assert.Contains(v, s => s.Contains("additionalProperties"));
        Assert.Contains(v, s => s.Contains("$.b: property not listed"));
        Assert.Contains(v, s => s.Contains("forbidden keyword 'minimum'"));
        Assert.Contains(v, s => s.Contains("$.b.c: property not listed"));
    }

    [Fact]
    public void NullableUsesAnyOf()
    {
        var n = Schema.Nullable(Schema.String());
        Assert.Equal(2, n["anyOf"]?.ArrayValue?.Count);
        Assert.Equal(new Dictionary<string, JSONValue> { ["type"] = "null" }, n["anyOf"]?.ArrayValue?[^1]);
    }

    [Fact]
    public void NotebookRoundTripsThroughJSONWithIfKey()
    {
        var n = Fixtures.Notebook(cutIn: new Notebook.CutInAdvice(should: true, reason: CutInReason.Misunderstanding, confidence: 0.9, line: "What should it return?"),
                                  phaseAdvice: Phase.Approach,
                                  evidence: [new Notebook.EvidenceNote(minute: 3.5, dimension: RubricDimension.Communication, polarity: Notebook.EvidenceNote.PolarityType.Positive,
                                                                       observation: "Asked about k = 0", quote: "can k be zero")]);
        n.Playbook = [new Notebook.PlaybookLine(condition: "they ask about negatives", say: "They can be negative.")];
        var json = Fixtures.NotebookJSON(n);
        Assert.Contains("\"if\":\"they ask about negatives\"", json, StringComparison.Ordinal);
        Assert.Equivalent(n, ThinkerSession.DecodeNotebook(json), strict: true);
        Assert.Equivalent(n, ThinkerSession.DecodeNotebook($"```json\n{json}\n```"), strict: true);
    }

    [Fact]
    public void NotebookFromHandWrittenJSON()
    {
        var json = """
            {"summary":"Brute force so far.","understanding":{"level":"understood","evidence":"restated it"},
             "approach":{"current":"brute","description":"check all pairs","correctness":"correct","timeComplexity":"O(n^2)","spaceComplexity":null,"concerns":[]},
             "codeReview":{"status":"notStarted","bugs":[{"severity":"major","line":4,"description":"k = 0 matches itself","exposedBy":"a single element with k zero"}],"missingEdgeCases":["k = 0"]},
             "flags":{"misunderstanding":0,"wrongApproach":0.1,"stuck":0.2,"rambling":0,"offTrack":0},
             "cutIn":{"should":false,"reason":"none","confidence":0,"line":null},
             "hint":{"levelGiven":0,"due":true,"nextLevel":1,"wording":"What about values you've passed?"},
             "playbook":[{"if":"they say done","say":"Walk me through the first example?"}],
             "phaseAdvice":{"moveTo":null,"reason":""},"newClarifications":[],"evidence":[]}
            """;
        var n = ThinkerSession.DecodeNotebook(json);
        Assert.Equal(4, n.CodeReview.Bugs.First().Line);
        Assert.Equal(1, n.Hint.NextLevel);
        Assert.Equal("they say done", n.Playbook.First().Condition);
        Assert.Null(n.Approach.SpaceComplexity);
    }

    [Fact]
    public void UndecodableNotebookIsAClearError()
    {
        Assert.ThrowsAny<StructuredReplyError>(() => ThinkerSession.DecodeNotebook("sorry, I can't"));
        Assert.ThrowsAny<StructuredReplyError>(() => ThinkerSession.DecodeNotebook("{\"summary\": 3}"));
    }
}

/// The Mac's `PricingTests` suite of this file (`PricingTests.cs` is the twin of its `ProviderPricingTests`).
public class ClaudePricingTests
{
    [Fact]
    public void PricesPerModel()
    {
        var u = new Usage(1_000_000, 1_000_000, 1_000_000, 1_000_000);
        var haiku = Assert.IsType<double>(Pricing.Cost(u, "claude-haiku-5-5"));
        var sonnet = Assert.IsType<double>(Pricing.Cost(u, "claude-sonnet-5-5"));
        var opus = Assert.IsType<double>(Pricing.Cost(u, "claude-opus-5-5"));
        // 4M tokens of prompt: over Haiku's 100K line, so every Haiku price is 5×.
        Assert.True(Math.Abs(haiku - (0.10 + 0.50 + 0.01 + 0.125) * 5) < 1e-9);
        Assert.True(Math.Abs(sonnet - (2 + 10 + 0.1 + 2.5)) < 1e-9);
        Assert.True(Math.Abs(opus - (4 + 20 + 0.2 + 5)) < 1e-9);
    }

    /// Only Haiku 5.5 charges more for a long prompt; Sonnet and Opus charge one rate.
    [Fact]
    public void OnlyHaikuPricesLongPromptsHigher()
    {
        var @long = new Usage(1_000, 100, 120_000);
        var @short = new Usage(1_000, 100, 90_000);
        var haikuLong = Assert.IsType<double>(Pricing.Cost(@long, "claude-haiku-5-5"));
        var haikuRate = (1_000 * 0.10 + 120_000 * 0.01 + 100 * 0.50) / 1_000_000;
        Assert.True(Math.Abs(haikuLong - haikuRate * 5) < 1e-12);
        var haikuShort = Assert.IsType<double>(Pricing.Cost(@short, "claude-haiku-5-5"));
        Assert.True(Math.Abs(haikuShort - (1_000 * 0.10 + 90_000 * 0.01 + 100 * 0.50) / 1_000_000) < 1e-12);
        var sonnetLong = Assert.IsType<double>(Pricing.Cost(@long, "claude-sonnet-5-5"));
        Assert.True(Math.Abs(sonnetLong - (1_000 * 2.0 + 120_000 * 0.1 + 100 * 10.0) / 1_000_000) < 1e-12);
    }

    [Fact]
    public void DatedSnapshotsMatchTheirFamilyAndUnknownModelsHaveNoPrice()
    {
        Assert.Equal(Pricing.Models["claude-haiku-5-5"], Pricing.PricingFor("claude-haiku-5-5-20261015"));
        Assert.Null(Pricing.PricingFor("qwen3-30b-local"));
        Assert.Null(Pricing.PricingFor("claude-haiku-5-55"));
    }

    [Fact]
    public void LedgerAccumulatesPerPurpose()
    {
        var ledger = new UsageLedger();
        var u = new Usage(1000, 100, 10_000);
        ledger.Record(u, "claude-haiku-5-5", ChatRequest.PurposeType.Talker);
        ledger.Record(u, "claude-haiku-5-5", ChatRequest.PurposeType.Talker);
        ledger.Record(u, "claude-sonnet-5-5", ChatRequest.PurposeType.Thinker);
        ledger.Record(u, "local-model", ChatRequest.PurposeType.Talker);
        Assert.Equal(3, ledger.ByPurpose[ChatRequest.PurposeType.Talker].Calls);
        Assert.Equal(["claude-haiku-5-5", "local-model"], ledger.ByPurpose[ChatRequest.PurposeType.Talker].Models);
        Assert.Equal(3000, ledger.ByPurpose[ChatRequest.PurposeType.Talker].Usage.InputTokens);
        Assert.Equal(["local-model"], ledger.UnpricedModels);
        var haikuOne = (1000 * 0.10 + 10_000 * 0.01 + 100 * 0.50) / 1_000_000;
        var sonnetOne = (1000 * 2.0 + 10_000 * 0.1 + 100 * 10.0) / 1_000_000;
        Assert.True(Math.Abs(ledger.TotalCostUSD - (2 * haikuOne + sonnetOne)) < 1e-12);
        Assert.Equal(0, ledger.CallsOverStandardContext);
        ledger.Record(new Usage(50_000, cacheReadTokens: 60_000), "claude-opus-5-5", ChatRequest.PurposeType.Report);
        Assert.Equal(1, ledger.CallsOverStandardContext);
    }
}

public class ManualClockTests
{
    /// Polls `condition` until it holds, failing as hung after the limit (the Mac's `eventually`).
    private static async Task Eventually(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(240);
        var spins = 0;
        while (DateTime.UtcNow < deadline)
        {
            if (condition()) return;
            spins += 1;
            if (spins < 100) await Task.Yield(); else await Task.Delay(1);
        }
        throw new TimeoutException("Timed out waiting for condition");
    }

    [Fact]
    public async Task SleepersResumeInDeadlineOrderWhenAdvanced()
    {
        var clock = new ManualClock();
        var order = new OrderLog();
        var a = Task.Run(async () => { await clock.Sleep(2, TestContext.Current.CancellationToken); order.Append("a"); }, TestContext.Current.CancellationToken);
        var b = Task.Run(async () => { await clock.Sleep(1, TestContext.Current.CancellationToken); order.Append("b"); }, TestContext.Current.CancellationToken);
        await Eventually(() => clock.SleeperCount == 2);
        Assert.Equal(1, clock.NextDeadline);
        clock.Advance(1.5);
        await Eventually(() => order.Items.SequenceEqual(["b"]));
        clock.AdvanceTo(2);
        await a;
        await b;
        Assert.Equal(["b", "a"], order.Items);
        Assert.Equal(2, clock.Now);
    }

    [Fact]
    public async Task PastDeadlineReturnsImmediately()
    {
        var clock = new ManualClock(now: 10);
        await clock.Sleep(5, TestContext.Current.CancellationToken);
        Assert.Equal(0, clock.SleeperCount);
    }

    [Fact]
    public async Task CancellationWakesTheSleeperWithAnError()
    {
        var clock = new ManualClock();
        using var cts = new CancellationTokenSource();
        var t = Task.Run(() => clock.Sleep(100, cts.Token), TestContext.Current.CancellationToken);
        await Eventually(() => clock.SleeperCount == 1);
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => t);
        Assert.Equal(0, clock.SleeperCount);
    }

    [Fact]
    public void TimeNeverGoesBackwards()
    {
        var clock = new ManualClock(now: 5);
        clock.AdvanceTo(3);
        Assert.Equal(5, clock.Now);
    }
}

internal sealed class OrderLog
{
    private readonly Lock gate = new();
    private readonly List<string> items = [];
    public void Append(string s) { lock (gate) items.Add(s); }
    public List<string> Items { get { lock (gate) return [.. items]; } }
}

public class SessionEventTests
{
    [Fact]
    public void EventsEncodeAsOneJSONLineAndDecodeBack()
    {
        SessionEvent[] events =
        [
            new(1.5, 101.5, new SessionEvent.KindType.SpeechInput(new SpeechInputEvent.TurnScore(0.9, 101.4))),
            new(2, 102, new SessionEvent.KindType.PhaseChanged(Phase.Clarify, Phase.Approach, "thinker")),
            new(3, 103, new SessionEvent.KindType.Latency(new TurnLatency("candidateTurn"))),
            new(4, 104, new SessionEvent.KindType.Ended(EndReason.TimeUp)),
            new(5, 105, new SessionEvent.KindType.QuietCheck(new QuietCheck(
                4, CodeLanguage.Python, null, new RunBrief(Fixtures.PassingRun, Fixtures.Dossier), final: true))),
        ];
        foreach (var e in events)
        {
            var line = e.JsonLine();
            Assert.DoesNotContain("\n", line);
            Assert.Equivalent(e, JsonSerializer.Deserialize(line, CoreJson.Default.SessionEvent), strict: true);
        }
    }

    [Fact]
    public void JsonLinesSinkAppends()
    {
        var path = Path.Combine(Path.GetTempPath(), $"opengrind-test-{Guid.NewGuid()}.jsonl");
        try
        {
            var sink = new JSONLinesEventSink(path);
            sink.Record(new SessionEvent(0, 0, new SessionEvent.KindType.Paused()));
            sink.Record(new SessionEvent(1, 1, new SessionEvent.KindType.Resumed()));
            sink.Close();
            var lines = File.ReadAllText(path).Split('\n', StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(2, lines.Length);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void LatencyStagesAndTotal()
    {
        var l = new TurnLatency("candidateTurn")
        {
            SpeechEndedAt = 10, PauseDetectedAt = 10.15, EndOfTurnAt = 10.35, RequestSentAt = 10.36, FirstTokenAt = 10.8,
            FirstSentenceAt = 11.0, SpeechRequestedAt = 11.01, FirstAudioAt = 11.2,
        };
        Assert.True(Math.Abs(l.Total!.Value - 1.2) < 1e-9);
        Assert.Equal(["pause detected", "end of turn", "request sent", "first token", "first sentence", "to speech", "first audio"],
                     l.Stages.Select(s => s.Name));
    }
}
