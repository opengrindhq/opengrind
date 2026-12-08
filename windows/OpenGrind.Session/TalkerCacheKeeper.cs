using OpenGrind.Core;

namespace OpenGrind.Session;

/// Keeps the talker's prompt cache warm through long silences.
///
/// Claude's prompt cache lives five minutes from the last request that read it. In a long
/// silent coding stretch the talker isn't called for minutes, the entry expires, and the first
/// reply afterwards pays a cold prefill: full input price, and a slower first token on the
/// critical path. The keeper sits in front of the talker model (`Watching(_)`), notes every
/// request the engine sends (no engine change), and when the talker has been idle for
/// `IdleLimit` it sends the last talker request again as a cache pre-warm (`max_tokens: 0`,
/// `IPromptCacheClient.PrimeCache`). The same bytes, so it reads and refreshes exactly the
/// entries the next real turn will read (docs/mac/modules/session.md § Keeping the talker's cache warm).
///
/// `Run()` is the loop; the session runs it while the interview is on and cancels it at the
/// end. Priming continues through a paused interview, which keeps the first reply after the
/// pause fast; `MaxIdlePrimes` bounds how long that goes on with no talker activity at all.
internal sealed class TalkerCacheKeeper
{
    /// What one re-priming did.
    internal abstract record Outcome
    {
        internal sealed record Primed(Usage Usage, string Model, double Seconds) : Outcome;
        internal sealed record Failed(string Message, string Model) : Outcome;
    }

    public double IdleLimit { get; }
    public int MaxIdlePrimes { get; }
    private readonly IPromptCacheClient client;
    private readonly IInterviewClock clock;
    private readonly Func<Outcome, Task> onPrime;
    private readonly Lock gate = new();
    /// What to prime with: the last talker request, or the session's priming request before the talker has run.
    private ChatRequest lastRequest;
    /// The last talker request or re-priming, on `clock`.
    private double lastActivity;
    /// Talker requests seen, so the loop can tell whether one arrived while it slept.
    private int talkerCallCount;
    /// Re-primings since the last talker request.
    private int idlePrimes;

    /// - Parameters:
    ///   - client: the talker's own client (not a wrapper), which primes.
    ///   - clock: the interview clock; the idle time is measured on it.
    ///   - initialRequest: what to prime with until the talker has run (the priming request).
    ///   - idleLimit: how long the talker may be idle before re-priming. Four minutes leaves a
    ///     minute of the five-minute TTL for the priming round trip.
    ///   - maxIdlePrimes: re-primings in a row without a talker request before the keeper
    ///     waits for one (12 × 4 min: a paused interview left open stops costing after ~48 min).
    ///   - onPrime: told about every re-priming, for the cost summary and the session log.
    public TalkerCacheKeeper(
        IPromptCacheClient client, IInterviewClock clock, ChatRequest initialRequest, Func<Outcome, Task> onPrime,
        double idleLimit = 240, int maxIdlePrimes = 12)
    {
        this.client = client;
        this.clock = clock;
        IdleLimit = idleLimit;
        MaxIdlePrimes = maxIdlePrimes;
        this.onPrime = onPrime;
        lastRequest = initialRequest;
        lastActivity = clock.Now;
    }

    /// `talker`, with every request noted by this keeper. Streams pass through untouched, so
    /// cancelling one (a barge-in, `[WAIT]`) still cancels the request.
    public IChatModel Watching(IChatModel talker) => new WatchedTalker(talker, this);

    /// Re-primes whenever the talker has been idle for `IdleLimit`, until cancelled.
    public async Task Run(CancellationToken cancellationToken = default)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            double deadline;
            int callsBefore;
            lock (gate) { deadline = lastActivity + IdleLimit; callsBefore = talkerCallCount; }
            try
            {
                await clock.Sleep(deadline, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                return;
            }
            if (cancellationToken.IsCancellationRequested) return;
            ChatRequest? due;
            lock (gate)
            {
                // The talker ran while we slept: its request refreshed the cache; wait again.
                if (talkerCallCount != callsBefore) due = null;
                else if (idlePrimes >= MaxIdlePrimes)
                {
                    lastActivity = clock.Now;  // look again in another `idleLimit`
                    due = null;
                }
                else due = lastRequest;
            }
            if (due is not { } request) continue;

            var started = clock.Now;
            Outcome outcome;
            try
            {
                var usage = await client.PrimeCache(request).ConfigureAwait(false);
                outcome = new Outcome.Primed(usage, request.Model, clock.Now - started);
            }
            catch (Exception error)
            {
                if (error is OperationCanceledException || cancellationToken.IsCancellationRequested) return;
                outcome = new Outcome.Failed(error.Message, request.Model);
            }
            lock (gate)
            {
                lastActivity = Math.Max(lastActivity, clock.Now);
                if (talkerCallCount == callsBefore) idlePrimes += 1;
            }
            await onPrime(outcome).ConfigureAwait(false);
        }
    }

    /// The engine sent a talker request.
    private void TalkerCalled(ChatRequest request)
    {
        var now = clock.Now;
        lock (gate)
        {
            lastRequest = request;
            lastActivity = now;
            talkerCallCount += 1;
            idlePrimes = 0;
        }
    }

    /// Talker requests seen so far.
    public int TalkerCalls
    {
        get { lock (gate) return talkerCallCount; }
    }

    /// The talker model as the engine sees it when a `TalkerCacheKeeper` is watching.
    private sealed class WatchedTalker(IChatModel inner, TalkerCacheKeeper keeper) : IChatModel
    {
        public string ProviderName => inner.ProviderName;
        public bool AcceptsImages(string model) => inner.AcceptsImages(model);

        public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
        {
            // Another call through the talker's client isn't the talker's request: re-priming with it
            // would make that call again instead of keeping the talker's cache.
            if (request.Purpose == ChatRequest.PurposeType.Talker) keeper.TalkerCalled(request);
            return inner.Stream(request);
        }
    }
}
