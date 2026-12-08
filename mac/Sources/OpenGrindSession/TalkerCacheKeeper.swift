import Foundation
import OpenGrindCore
import Synchronization

/// Keeps the talker's prompt cache warm through long silences.
///
/// Claude's prompt cache lives five minutes from the last request that read it. In a long
/// silent coding stretch the talker isn't called for minutes, the entry expires, and the first
/// reply afterwards pays a cold prefill: full input price, and a slower first token on the
/// critical path. The keeper sits in front of the talker model (`watching(_:)`), notes every
/// request the engine sends (no engine change), and when the talker has been idle for
/// `idleLimit` it sends the last talker request again as a cache pre-warm (`max_tokens: 0`,
/// `PromptCacheClient.primeCache`). The same bytes, so it reads and refreshes exactly the
/// entries the next real turn will read (docs/mac/modules/session.md § Keeping the talker's cache warm).
///
/// `run()` is the loop; the session runs it while the interview is on and cancels it at the
/// end. Priming continues through a paused interview, which keeps the first reply after the
/// pause fast; `maxIdlePrimes` bounds how long that goes on with no talker activity at all.
final class TalkerCacheKeeper: Sendable {
    /// What one re-priming did.
    enum Outcome: Sendable {
        case primed(usage: Usage, model: String, seconds: TimeInterval)
        case failed(message: String, model: String)
    }

    let idleLimit: TimeInterval
    let maxIdlePrimes: Int
    private let client: any PromptCacheClient
    private let clock: any InterviewClock
    private let onPrime: @Sendable (Outcome) async -> Void
    private let state: Mutex<State>

    private struct State {
        /// What to prime with: the last talker request, or the session's priming request
        /// before the talker has run.
        var lastRequest: ChatRequest
        /// The last talker request or re-priming, on `clock`.
        var lastActivity: TimeInterval
        /// Talker requests seen, so the loop can tell whether one arrived while it slept.
        var talkerCalls = 0
        /// Re-primings since the last talker request.
        var idlePrimes = 0
    }

    /// - Parameters:
    ///   - client: the talker's own client (not a wrapper), which primes.
    ///   - clock: the interview clock; the idle time is measured on it.
    ///   - initialRequest: what to prime with until the talker has run (the priming request).
    ///   - idleLimit: how long the talker may be idle before re-priming. Four minutes leaves a
    ///     minute of the five-minute TTL for the priming round trip.
    ///   - maxIdlePrimes: re-primings in a row without a talker request before the keeper
    ///     waits for one (12 × 4 min: a paused interview left open stops costing after ~48 min).
    ///   - onPrime: told about every re-priming, for the cost summary and the session log.
    init(
        client: any PromptCacheClient, clock: any InterviewClock, initialRequest: ChatRequest,
        idleLimit: TimeInterval = 240, maxIdlePrimes: Int = 12, onPrime: @escaping @Sendable (Outcome) async -> Void
    ) {
        self.client = client
        self.clock = clock
        self.idleLimit = idleLimit
        self.maxIdlePrimes = maxIdlePrimes
        self.onPrime = onPrime
        state = Mutex(State(lastRequest: initialRequest, lastActivity: clock.now))
    }

    /// `talker`, with every request noted by this keeper. Streams pass through untouched, so
    /// cancelling one (a barge-in, `[WAIT]`) still cancels the request.
    func watching(_ talker: any ChatModel) -> any ChatModel {
        WatchedTalker(inner: talker, keeper: self)
    }

    /// Re-primes whenever the talker has been idle for `idleLimit`, until cancelled.
    func run() async {
        while !Task.isCancelled {
            let (deadline, callsBefore) = state.withLock { ($0.lastActivity + idleLimit, $0.talkerCalls) }
            do {
                try await clock.sleep(until: deadline)
            } catch {
                return
            }
            if Task.isCancelled { return }
            let due: ChatRequest? = state.withLock { s in
                // The talker ran while we slept: its request refreshed the cache; wait again.
                guard s.talkerCalls == callsBefore else { return nil }
                guard s.idlePrimes < maxIdlePrimes else {
                    s.lastActivity = clock.now  // look again in another `idleLimit`
                    return nil
                }
                return s.lastRequest
            }
            guard let request = due else { continue }

            let started = clock.now
            let outcome: Outcome
            do {
                let usage = try await client.primeCache(request)
                outcome = .primed(usage: usage, model: request.model, seconds: clock.now - started)
            } catch {
                if error is CancellationError || Task.isCancelled { return }
                outcome = .failed(message: error.localizedDescription, model: request.model)
            }
            state.withLock { s in
                s.lastActivity = max(s.lastActivity, clock.now)
                if s.talkerCalls == callsBefore { s.idlePrimes += 1 }
            }
            await onPrime(outcome)
        }
    }

    /// The engine sent a talker request.
    fileprivate func talkerCalled(_ request: ChatRequest) {
        let now = clock.now
        state.withLock { s in
            s.lastRequest = request
            s.lastActivity = now
            s.talkerCalls += 1
            s.idlePrimes = 0
        }
    }

    /// Talker requests seen so far.
    var talkerCalls: Int { state.withLock { $0.talkerCalls } }
}

/// The talker model as the engine sees it when a `TalkerCacheKeeper` is watching.
private struct WatchedTalker: ChatModel {
    let inner: any ChatModel
    let keeper: TalkerCacheKeeper

    var providerName: String { inner.providerName }
    func acceptsImages(model: String) -> Bool { inner.acceptsImages(model: model) }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        // Another call through the talker's client isn't the talker's request: re-priming with it
        // would make that call again instead of keeping the talker's cache.
        if request.purpose == .talker { keeper.talkerCalled(request) }
        return inner.stream(request)
    }
}
