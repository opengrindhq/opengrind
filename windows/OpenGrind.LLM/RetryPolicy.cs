using System.Globalization;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// When and how long to wait before retrying a failed request.
///
/// By default only failures that happen before any text reached the caller are retried: once
/// a `.textDelta` has been delivered (and maybe spoken), a silent retry would repeat it.
/// `retriesAfterOutput` lifts that for callers that never see the deltas.
public sealed record RetryPolicy
{
    /// Retries after the first attempt. 0 disables retrying.
    public int MaxRetries { get; set; }
    /// Backoff before the first retry; doubles on each later one, with jitter.
    public double InitialBackoff { get; set; }
    /// Upper bound on a computed backoff.
    public double MaxBackoff { get; set; }
    /// If the server's `retry-after` asks for longer than this, give up instead of waiting.
    /// This is what keeps a talker request from hanging on a rate limit.
    public double MaxRetryAfter { get; set; }
    /// The most time all of one request's retries may spend waiting, `retry-after` included. A
    /// wait that would go past it gives up instead (a computed backoff is shortened to fit).
    public double MaxTotalWait { get; set; }
    /// HTTP statuses worth retrying. Only failures sorted as `ModelFailureKind.Temporary` are
    /// retried at all; this narrows that further.
    public HashSet<int> RetryableStatuses { get; set; }
    /// Retry a failure even after text has streamed. Only for callers that wait for the
    /// finished answer (`ChatModel.Complete`): the retry streams its text again from the start,
    /// so anyone reading the deltas would see the beginning twice.
    public bool RetriesAfterOutput { get; set; }

    public RetryPolicy(
        int maxRetries, double initialBackoff, double maxBackoff, double maxRetryAfter,
        double maxTotalWait = double.PositiveInfinity, HashSet<int>? retryableStatuses = null,
        bool retriesAfterOutput = false)
    {
        MaxRetries = maxRetries; InitialBackoff = initialBackoff; MaxBackoff = maxBackoff;
        MaxRetryAfter = maxRetryAfter; MaxTotalWait = maxTotalWait; RetryableStatuses = retryableStatuses ?? DefaultRetryableStatuses;
        RetriesAfterOutput = retriesAfterOutput;
    }

    /// 429 rate limited, 500 API error, 529 overloaded: the retryable rows of the Claude API
    /// error table. 502–504 come from proxies and load balancers in front of a server; 408 is
    /// OpenRouter's and Gemini's timeout, 498 Groq's "flex tier at capacity".
    public static readonly HashSet<int> DefaultRetryableStatuses = [408, 429, 498, 500, 502, 503, 504, 529];

    /// Seconds the talker's retries may wait in all: about one beat of a conversation's
    /// silence. Long enough for a 429's typical one-second `retry-after` and an overload's
    /// first backoff; short enough that a failing model pauses the room within ~4 s of the
    /// candidate going quiet (plus the requests' own round trips).
    public const double TalkerWaitCap = 3;

    /// Calls whose text is read as it streams but that can wait: a few patient retries, before
    /// any text only, at most 30 s of waiting in all. The clients' default.
    public static readonly RetryPolicy Standard = new(maxRetries: 3, initialBackoff: 0.5, maxBackoff: 8, maxRetryAfter: 30, maxTotalWait: 30);

    /// Calls that only want the finished answer (thinker, report): `.standard`, and retried
    /// after text has streamed too. A multi-minute report cut by an overload part-way through
    /// would otherwise be lost outright, though nobody has seen a word of it.
    public static readonly RetryPolicy Background = new(
        maxRetries: 3, initialBackoff: 0.5, maxBackoff: 8, maxRetryAfter: 30, maxTotalWait: 30, retriesAfterOutput: true);

    /// The talker: two quick retries and at most `TalkerWaitCap` of waiting in all, a
    /// `retry-after` included only if it fits. After that the engine pauses the interview and
    /// says what failed, so a person never sits through a silent stall.
    public static readonly RetryPolicy LowLatency = new(
        maxRetries: 2, initialBackoff: 0.25, maxBackoff: 1, maxRetryAfter: TalkerWaitCap, maxTotalWait: TalkerWaitCap);

    public static readonly RetryPolicy None = new(maxRetries: 0, initialBackoff: 0, maxBackoff: 0, maxRetryAfter: 0);

    /// Seconds to wait before retry number `retry` (0-based), or null to give up. `waited` is
    /// what earlier retries of the same request have already waited.
    internal double? Delay(int beforeRetry, double? retryAfter, double waited = 0)
    {
        var retry = beforeRetry;
        if (retry >= MaxRetries) return null;
        var budget = MaxTotalWait - waited;
        if (retryAfter is { } after)
        {
            var wait = Math.Max(0, after);
            return wait <= MaxRetryAfter && wait <= budget ? wait : null;
        }
        var exponential = Math.Min(MaxBackoff, InitialBackoff * Math.Pow(2, retry));
        // Equal jitter: at least half the backoff, so retries from parallel clients spread out
        // without ever retrying immediately.
        var delay = exponential * (0.5 + 0.5 * Random.Shared.NextDouble());
        if (!(budget > 0.05)) return null;
        return Math.Min(delay, budget);
    }

    /// Parses a `retry-after` header given in seconds. The HTTP-date form is not used by
    /// the APIs we talk to; it falls back to exponential backoff.
    internal static double? RetryAfter(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("retry-after", out var values)) return null;
        var value = values.FirstOrDefault();
        if (value is null) return null;
        return double.TryParse(value.Trim(' ', '\t'), NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) ? seconds : null;
    }

    /// The sets compare by content: Swift's synthesized `==`.
    public bool Equals(RetryPolicy? other) =>
        other is not null && MaxRetries == other.MaxRetries && InitialBackoff == other.InitialBackoff && MaxBackoff == other.MaxBackoff
        && MaxRetryAfter == other.MaxRetryAfter && MaxTotalWait == other.MaxTotalWait && RetryableStatuses.SetEquals(other.RetryableStatuses)
        && RetriesAfterOutput == other.RetriesAfterOutput;

    public override int GetHashCode() =>
        HashCode.Combine(MaxRetries, InitialBackoff, MaxBackoff, MaxRetryAfter, MaxTotalWait, RetryableStatuses.Count, RetriesAfterOutput);
}

/// Why one attempt failed, with what the retry loop needs to decide what to do next.
internal sealed class AttemptFailure : Exception
{
    internal abstract record KindType
    {
        private KindType() { }

        public sealed record Http(int Status, string? Type, string Message, double? RetryAfter) : KindType;
        public sealed record Transport(string Message) : KindType;
    }

    public KindType Kind { get; set; }
    /// No text had been delivered to the caller when it failed, so retrying is invisible
    /// even to a caller reading the deltas.
    public bool BeforeOutput { get; set; }

    public AttemptFailure(KindType kind, bool beforeOutput) : base(kind switch
    {
        KindType.Http http => http.Message,
        KindType.Transport transport => transport.Message,
        _ => "",
    })
    {
        Kind = kind; BeforeOutput = beforeOutput;
    }

    public ChatModelError PublicError => Kind switch
    {
        KindType.Http http => new ChatModelError.Http(http.Status, http.Type, http.Message),
        KindType.Transport transport => new ChatModelError.Transport(transport.Message),
        _ => throw new InvalidOperationException(),
    };

    public int? Status => Kind is KindType.Http http ? http.Status : null;

    /// The failure's own words (Swift's `message`).
    public string ErrorMessage => Kind switch
    {
        KindType.Http http => http.Message,
        KindType.Transport transport => transport.Message,
        _ => "",
    };

    /// How long to wait before retrying, or null when this failure isn't retried: only
    /// temporary failures are (a rate limit, an overload, a 5xx, the network), never one that
    /// waiting can't fix (no credit, a missing model, a rejected key).
    public double? RetryDelay(RetryPolicy policy, int retry, double waited = 0, ProviderFamily family = ProviderFamily.Unknown)
    {
        if (!(BeforeOutput || policy.RetriesAfterOutput)) return null;
        if (ModelFailureKind.Classify(PublicError, family) != ModelFailureKind.Temporary) return null;
        switch (Kind)
        {
            case KindType.Http http:
                string[] retryableTypes =
                [
                    "overloaded_error", "rate_limit_error", "api_error", "timeout_error", "rate_limit_exceeded",
                    "RESOURCE_EXHAUSTED", "UNAVAILABLE", "INTERNAL", "server_error",
                ];
                var retryableType = retryableTypes.Contains(http.Type ?? "");
                if (!(policy.RetryableStatuses.Contains(http.Status) || retryableType)) return null;
                return policy.Delay(retry, http.RetryAfter, waited);
            case KindType.Transport:
                return policy.Delay(retry, null, waited);
            default:
                return null;
        }
    }
}

internal static class RetryPolicyRunner
{
    /// Runs `attempt` until it succeeds, retrying per `policy`.
    ///
    /// `recover` gets the first look at every failure. If it returns true it has changed
    /// something (switched to a fallback request shape), and the attempt is repeated at once
    /// without counting as a retry. It must only return true a bounded number of times.
    ///
    /// `family` is the provider's, for sorting its failures (`ModelFailureKind.Classify`).
    ///
    /// `cancellationToken` is Swift's task cancellation: it is checked before each attempt and ends the waits.
    public static async Task<T> WithRetries<T>(
        RetryPolicy policy, Func<Task<T>> attempt, ProviderFamily family = ProviderFamily.Unknown,
        Func<AttemptFailure, bool>? recover = null, CancellationToken cancellationToken = default)
    {
        var retries = 0;
        double waited = 0;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return await attempt();
            }
            catch (AttemptFailure failure)
            {
                if (recover is not null && recover(failure)) continue;
                if (failure.RetryDelay(policy, retries, waited, family) is not { } delay) throw failure.PublicError;
                retries++;
                waited += delay;
                if (delay > 0) await Task.Delay(TimeSpan.FromSeconds(delay), cancellationToken);
            }
        }
    }
}

internal static class ErrorExtensions
{
    extension(Exception error)
    {
        /// URLSession reports a cancelled task as `URLError.cancelled`; the stream consumer
        /// sees cancellation either way. Here that is any `OperationCanceledException`.
        internal bool IsCancellation => error is OperationCanceledException;
    }
}

/// A monotonic stopwatch for latency fields.
internal readonly struct Stopwatch
{
    private readonly long start;

    public Stopwatch()
    {
        start = System.Diagnostics.Stopwatch.GetTimestamp();
    }

    public double Elapsed => System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalSeconds;
}
