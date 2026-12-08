import Foundation
import OpenGrindCore

/// When and how long to wait before retrying a failed request.
///
/// By default only failures that happen before any text reached the caller are retried: once
/// a `.textDelta` has been delivered (and maybe spoken), a silent retry would repeat it.
/// `retriesAfterOutput` lifts that for callers that never see the deltas.
public struct RetryPolicy: Sendable, Hashable {
    /// Retries after the first attempt. 0 disables retrying.
    public var maxRetries: Int
    /// Backoff before the first retry; doubles on each later one, with jitter.
    public var initialBackoff: TimeInterval
    /// Upper bound on a computed backoff.
    public var maxBackoff: TimeInterval
    /// If the server's `retry-after` asks for longer than this, give up instead of waiting.
    /// This is what keeps a talker request from hanging on a rate limit.
    public var maxRetryAfter: TimeInterval
    /// The most time all of one request's retries may spend waiting, `retry-after` included. A
    /// wait that would go past it gives up instead (a computed backoff is shortened to fit).
    public var maxTotalWait: TimeInterval
    /// HTTP statuses worth retrying. Only failures sorted as `ModelFailureKind.temporary` are
    /// retried at all; this narrows that further.
    public var retryableStatuses: Set<Int>
    /// Retry a failure even after text has streamed. Only for callers that wait for the
    /// finished answer (`ChatModel.complete`): the retry streams its text again from the start,
    /// so anyone reading the deltas would see the beginning twice.
    public var retriesAfterOutput: Bool

    public init(
        maxRetries: Int, initialBackoff: TimeInterval, maxBackoff: TimeInterval, maxRetryAfter: TimeInterval,
        maxTotalWait: TimeInterval = .infinity, retryableStatuses: Set<Int> = RetryPolicy.defaultRetryableStatuses,
        retriesAfterOutput: Bool = false
    ) {
        self.maxRetries = maxRetries; self.initialBackoff = initialBackoff; self.maxBackoff = maxBackoff
        self.maxRetryAfter = maxRetryAfter; self.maxTotalWait = maxTotalWait; self.retryableStatuses = retryableStatuses
        self.retriesAfterOutput = retriesAfterOutput
    }

    /// 429 rate limited, 500 API error, 529 overloaded: the retryable rows of the Claude API
    /// error table. 502–504 come from proxies and load balancers in front of a server; 408 is
    /// OpenRouter's and Gemini's timeout, 498 Groq's "flex tier at capacity".
    public static let defaultRetryableStatuses: Set<Int> = [408, 429, 498, 500, 502, 503, 504, 529]

    /// Calls whose text is read as it streams but that can wait: a few patient retries, before
    /// any text only, at most 30 s of waiting in all. The clients' default.
    public static let standard = RetryPolicy(maxRetries: 3, initialBackoff: 0.5, maxBackoff: 8, maxRetryAfter: 30, maxTotalWait: 30)

    /// Calls that only want the finished answer (thinker, report): `.standard`, and retried
    /// after text has streamed too. A multi-minute report cut by an overload part-way through
    /// would otherwise be lost outright, though nobody has seen a word of it.
    public static let background = RetryPolicy(
        maxRetries: 3, initialBackoff: 0.5, maxBackoff: 8, maxRetryAfter: 30, maxTotalWait: 30, retriesAfterOutput: true)

    /// The talker: two quick retries and at most `talkerWaitCap` of waiting in all, a
    /// `retry-after` included only if it fits. After that the engine pauses the interview and
    /// says what failed, so a person never sits through a silent stall.
    public static let lowLatency = RetryPolicy(
        maxRetries: 2, initialBackoff: 0.25, maxBackoff: 1, maxRetryAfter: talkerWaitCap, maxTotalWait: talkerWaitCap)

    /// Seconds the talker's retries may wait in all: about one beat of a conversation's
    /// silence. Long enough for a 429's typical one-second `retry-after` and an overload's
    /// first backoff; short enough that a failing model pauses the room within ~4 s of the
    /// candidate going quiet (plus the requests' own round trips).
    public static let talkerWaitCap: TimeInterval = 3

    public static let none = RetryPolicy(maxRetries: 0, initialBackoff: 0, maxBackoff: 0, maxRetryAfter: 0)

    /// Seconds to wait before retry number `retry` (0-based), or nil to give up. `waited` is
    /// what earlier retries of the same request have already waited.
    func delay(beforeRetry retry: Int, retryAfter: TimeInterval?, waited: TimeInterval = 0) -> TimeInterval? {
        guard retry < maxRetries else { return nil }
        let budget = maxTotalWait - waited
        if let retryAfter {
            let wait = max(0, retryAfter)
            return wait <= maxRetryAfter && wait <= budget ? wait : nil
        }
        let exponential = min(maxBackoff, initialBackoff * pow(2, Double(retry)))
        // Equal jitter: at least half the backoff, so retries from parallel clients spread out
        // without ever retrying immediately.
        let delay = exponential * Double.random(in: 0.5...1.0)
        guard budget > 0.05 else { return nil }
        return min(delay, budget)
    }

    /// Parses a `retry-after` header given in seconds. The HTTP-date form is not used by
    /// the APIs we talk to; it falls back to exponential backoff.
    static func retryAfter(from response: HTTPURLResponse) -> TimeInterval? {
        guard let value = response.value(forHTTPHeaderField: "retry-after") else { return nil }
        return TimeInterval(value.trimmingCharacters(in: .whitespaces))
    }
}

/// Why one attempt failed, with what the retry loop needs to decide what to do next.
struct AttemptFailure: Error {
    enum Kind {
        case http(status: Int, type: String?, message: String, retryAfter: TimeInterval?)
        case transport(String)
    }
    var kind: Kind
    /// No text had been delivered to the caller when it failed, so retrying is invisible
    /// even to a caller reading the deltas.
    var beforeOutput: Bool

    var publicError: ChatModelError {
        switch kind {
        case .http(let status, let type, let message, _): .http(status: status, type: type, message: message)
        case .transport(let message): .transport(message)
        }
    }

    var status: Int? { if case .http(let status, _, _, _) = kind { status } else { nil } }
    var message: String {
        switch kind {
        case .http(_, _, let message, _): message
        case .transport(let message): message
        }
    }

    /// How long to wait before retrying, or nil when this failure isn't retried: only
    /// temporary failures are (a rate limit, an overload, a 5xx, the network), never one that
    /// waiting can't fix (no credit, a missing model, a rejected key).
    func retryDelay(_ policy: RetryPolicy, retry: Int, waited: TimeInterval = 0, family: ProviderFamily = .unknown) -> TimeInterval? {
        guard beforeOutput || policy.retriesAfterOutput else { return nil }
        guard ModelFailureKind.classify(publicError, family: family) == .temporary else { return nil }
        switch kind {
        case .http(let status, let type, _, let retryAfter):
            let retryableType = ["overloaded_error", "rate_limit_error", "api_error", "timeout_error", "rate_limit_exceeded",
                                 "RESOURCE_EXHAUSTED", "UNAVAILABLE", "INTERNAL", "server_error"].contains(type ?? "")
            guard policy.retryableStatuses.contains(status) || retryableType else { return nil }
            return policy.delay(beforeRetry: retry, retryAfter: retryAfter, waited: waited)
        case .transport:
            return policy.delay(beforeRetry: retry, retryAfter: nil, waited: waited)
        }
    }
}

/// Runs `attempt` until it succeeds, retrying per `policy`.
///
/// `recover` gets the first look at every failure. If it returns true it has changed
/// something (switched to a fallback request shape), and the attempt is repeated at once
/// without counting as a retry. It must only return true a bounded number of times.
///
/// `family` is the provider's, for sorting its failures (`ModelFailureKind.classify`).
func withRetries<T>(
    policy: RetryPolicy,
    family: ProviderFamily = .unknown,
    recover: (AttemptFailure) -> Bool = { _ in false },
    attempt: () async throws -> T
) async throws -> T {
    var retries = 0
    var waited: TimeInterval = 0
    while true {
        try Task.checkCancellation()
        do {
            return try await attempt()
        } catch let failure as AttemptFailure {
            if recover(failure) { continue }
            guard let delay = failure.retryDelay(policy, retry: retries, waited: waited, family: family) else {
                throw failure.publicError
            }
            retries += 1
            waited += delay
            if delay > 0 { try await Task.sleep(for: .seconds(delay)) }
        }
    }
}

extension Error {
    /// URLSession reports a cancelled task as `URLError.cancelled`; the stream consumer
    /// sees cancellation either way.
    var isCancellation: Bool {
        self is CancellationError || (self as? URLError)?.code == .cancelled
    }
}

/// A monotonic stopwatch for latency fields.
struct Stopwatch: Sendable {
    private let start = ContinuousClock.now
    var elapsed: TimeInterval {
        let d = ContinuousClock.now - start
        return Double(d.components.seconds) + Double(d.components.attoseconds) / 1e18
    }
}
