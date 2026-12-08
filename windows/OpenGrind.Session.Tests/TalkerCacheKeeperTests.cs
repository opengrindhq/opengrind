using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// A prompt-cache client that records what it was asked to prime.
internal sealed class FakeCacheClient(Usage? usage = null) : IPromptCacheClient
{
    private readonly Lock gate = new();
    private readonly List<ChatRequest> primeLog = [];
    private int warmUpCount;
    private Exception? failure;

    public Usage Usage { get; } = usage ?? new Usage(inputTokens: 40, cacheReadTokens: 4000);

    public Task<double?> WarmUp()
    {
        lock (gate) warmUpCount += 1;
        return Task.FromResult<double?>(0.3);
    }

    public Task<Usage> PrimeCache(ChatRequest request)
    {
        Exception? failing;
        lock (gate)
        {
            primeLog.Add(request);
            failing = failure;
        }
        if (failing is not null) return Task.FromException<Usage>(failing);
        return Task.FromResult(Usage);
    }

    /// Makes every later priming call fail with `error` (null: succeed again).
    public void Fail(Exception? error) { lock (gate) failure = error; }

    public List<ChatRequest> Primes { get { lock (gate) return [.. primeLog]; } }
    public int WarmUps { get { lock (gate) return warmUpCount; } }
}

/// Talker cache keeper.
public class TalkerCacheKeeperTests
{
    internal static readonly ChatRequest Priming = new(
        "claude-haiku-5-5", [new SystemBlock("You are Sam.", cache: true)], [ChatMessage.User("Hello.")],
        250, ChatRequest.PurposeType.Talker, thinking: ThinkingMode.Disabled, effort: Effort.Low);

    internal sealed class OutcomeLog
    {
        private readonly Lock gate = new();
        private readonly List<TalkerCacheKeeper.Outcome> items = [];
        public void Append(TalkerCacheKeeper.Outcome outcome) { lock (gate) items.Add(outcome); }
        public List<TalkerCacheKeeper.Outcome> All { get { lock (gate) return [.. items]; } }
    }

    /// A keeper on a manual clock, its loop running, and what it reported.
    internal sealed class Rig
    {
        public ManualClock Clock { get; } = new();
        public FakeCacheClient Client { get; } = new();
        public OutcomeLog Outcomes { get; } = new();
        public TalkerCacheKeeper Keeper { get; }
        public Task Loop { get; }
        private readonly CancellationTokenSource cancellation = new();

        public Rig(int maxIdlePrimes = 12)
        {
            var outcomes = Outcomes;
            Keeper = new TalkerCacheKeeper(
                Client, Clock, Priming, outcome => { outcomes.Append(outcome); return Task.CompletedTask; }, idleLimit: 240,
                maxIdlePrimes: maxIdlePrimes);
            var keeper = Keeper;
            var token = cancellation.Token;
            Loop = Task.Run(() => keeper.Run(token));
        }

        public void Cancel() => cancellation.Cancel();

        public List<TalkerCacheKeeper.Outcome> Reported => Outcomes.All;

        /// Moves the clock once the keeper is asleep, so the move can't race its next deadline.
        public async Task Advance(double to)
        {
            await FixtureWaiting.Eventually("the keeper sleeps", () => Clock.SleeperCount == 1);
            Clock.AdvanceTo(to);
        }

        /// A talker request through the watched model, consumed to the end.
        public static async Task<ChatRequest> Talk(string text, IChatModel talker)
        {
            var request = Priming with { Messages = [ChatMessage.User(text) with { CacheBreakpoint = true }] };
            _ = await talker.Complete(request, TestContext.Current.CancellationToken);
            return request;
        }
    }

    [Fact]
    public async Task PrimesAfterFourIdleMinutesAndNotBefore()
    {
        var rig = new Rig();
        try
        {
            await rig.Advance(239);
            await FixtureWaiting.Settle(); // quiet: no priming before four minutes
            Assert.Empty(rig.Client.Primes);

            rig.Clock.AdvanceTo(240);
            await FixtureWaiting.Eventually("primed", () => rig.Client.Primes.Count == 1);
            Assert.Equivalent(Priming, rig.Client.Primes[0], strict: true); // before the talker has run, the session's priming request
            await FixtureWaiting.Eventually("reported", () => rig.Reported.Count == 1);
            if (rig.Reported[0] is not TalkerCacheKeeper.Outcome.Primed primed)
            {
                Assert.Fail($"expected a priming, got {rig.Reported[0]}");
                return;
            }
            Assert.Equal(rig.Client.Usage, primed.Usage);
            Assert.Equal("claude-haiku-5-5", primed.Model);

            // Still idle: again four minutes after the last priming, not after the last talker call.
            await rig.Advance(479);
            await FixtureWaiting.Settle(); // quiet: no second priming before eight minutes
            Assert.Single(rig.Client.Primes);
            rig.Clock.AdvanceTo(480);
            await FixtureWaiting.Eventually("primed again", () => rig.Client.Primes.Count == 2);
        }
        finally { rig.Cancel(); }
    }

    [Fact]
    public async Task ATalkerRequestPostponesPrimingAndIsWhatGetsPrimed()
    {
        var rig = new Rig();
        try
        {
            var talker = rig.Keeper.Watching(new ScriptedChatModel("Okay."));

            await rig.Advance(100);
            var sent = await Rig.Talk("Can the list be empty?", talker);
            Assert.Equal(1, rig.Keeper.TalkerCalls);

            // The loop wakes at 240, sees the talker ran at 100, and waits until 340.
            await rig.Advance(339);
            await FixtureWaiting.Settle(); // quiet: no priming soon after the talker's own request
            Assert.Empty(rig.Client.Primes); // the talker's own request refreshed the cache at 100
            rig.Clock.AdvanceTo(340);
            await FixtureWaiting.Eventually("primed", () => rig.Client.Primes.Count == 1);
            Assert.Equivalent(sent, rig.Client.Primes[0], strict: true); // the same bytes the next turn's prefix starts with
        }
        finally { rig.Cancel(); }
    }

    /// Another call through the talker's client isn't primed: priming with it would make that call again.
    [Fact]
    public async Task AnotherCallThroughTheTalkersClientIsNotPrimed()
    {
        var rig = new Rig();
        try
        {
            var talker = rig.Keeper.Watching(new ScriptedChatModel("{}"));
            await rig.Advance(100);
            var other = new ChatRequest("claude-haiku-5-5", [new SystemBlock("Another call.")], [ChatMessage.User("a sofa")],
                100, ChatRequest.PurposeType.Other);
            _ = await talker.Complete(other, TestContext.Current.CancellationToken);
            Assert.Equal(0, rig.Keeper.TalkerCalls);
            rig.Clock.AdvanceTo(240);
            await FixtureWaiting.Eventually("primed", () => rig.Client.Primes.Count == 1);
            Assert.Equivalent(Priming, rig.Client.Primes[0], strict: true); // the talker's request, not the other call
        }
        finally { rig.Cancel(); }
    }

    [Fact]
    public async Task IdlePrimingStopsAfterTheLimitUntilTheTalkerRunsAgain()
    {
        var rig = new Rig(maxIdlePrimes: 2);
        try
        {
            var talker = rig.Keeper.Watching(new ScriptedChatModel("Okay."));
            foreach (var minute in new[] { 4.0, 8, 12, 16 })
            {
                await rig.Advance(minute * 60);
                await FixtureWaiting.Settle(); // quiet: no priming while paused
            }
            Assert.Equal(2, rig.Client.Primes.Count); // a paused interview left open stops costing

            _ = await Rig.Talk("I'm back.", talker);
            await rig.Advance(16 * 60 + 240);
            await FixtureWaiting.Eventually("priming resumed", () => rig.Client.Primes.Count == 3);
        }
        finally { rig.Cancel(); }
    }

    [Fact]
    public async Task AFailedPrimingIsReportedAndTheKeeperCarriesOn()
    {
        var rig = new Rig();
        try
        {
            rig.Client.Fail(new ChatModelError.Http(529, "overloaded_error", "Overloaded"));
            await rig.Advance(240);
            await FixtureWaiting.Eventually("reported", () => rig.Reported.Count == 1);
            if (rig.Reported[0] is not TalkerCacheKeeper.Outcome.Failed failed)
            {
                Assert.Fail($"expected a failure, got {rig.Reported[0]}");
                return;
            }
            Assert.StartsWith("Claude is overloaded", failed.Message);

            rig.Client.Fail(null);
            await rig.Advance(480);
            await FixtureWaiting.Eventually("primed after the failure", () => rig.Reported.Count == 2);
            Assert.IsType<TalkerCacheKeeper.Outcome.Primed>(rig.Reported[^1]);
        }
        finally { rig.Cancel(); }
    }

    [Fact]
    public async Task CancellingTheLoopStopsIt()
    {
        var rig = new Rig();
        await FixtureWaiting.Eventually("the keeper sleeps", () => rig.Clock.SleeperCount == 1);
        rig.Cancel();
        await rig.Loop;
        rig.Clock.AdvanceTo(3600);
        await FixtureWaiting.Settle(); // quiet: nothing primed and no timer left
        Assert.Empty(rig.Client.Primes);
        Assert.Equal(0, rig.Clock.SleeperCount);
    }

    [Fact]
    public async Task TheWatchedTalkerPassesStreamsThrough()
    {
        var rig = new Rig();
        try
        {
            var scripted = new ScriptedChatModel("Okay, go ahead.");
            var talker = rig.Keeper.Watching(scripted);
            Assert.Equal(scripted.ProviderName, talker.ProviderName);
            var completion = await talker.Complete(Priming, TestContext.Current.CancellationToken);
            Assert.Equal("Okay, go ahead.", completion.Text);
            Assert.Equivalent(new List<ChatRequest> { Priming }, scripted.Requests, strict: true);
        }
        finally { rig.Cancel(); }
    }
}
