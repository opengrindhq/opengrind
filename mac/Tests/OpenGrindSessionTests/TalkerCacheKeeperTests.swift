import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// A prompt-cache client that records what it was asked to prime.
final class FakeCacheClient: PromptCacheClient {
    private let state = Mutex<(primes: [ChatRequest], warmUps: Int, failure: (any Error)?)>(([], 0, nil))
    let usage: Usage

    init(usage: Usage = Usage(inputTokens: 40, cacheReadTokens: 4000)) {
        self.usage = usage
    }

    func warmUp() async -> TimeInterval? {
        state.withLock { $0.warmUps += 1 }
        return 0.3
    }

    func primeCache(_ request: ChatRequest) async throws -> Usage {
        let failure = state.withLock { s -> (any Error)? in
            s.primes.append(request)
            return s.failure
        }
        if let failure { throw failure }
        return usage
    }

    /// Makes every later priming call fail with `error` (nil: succeed again).
    func fail(with error: (any Error)?) { state.withLock { $0.failure = error } }

    var primes: [ChatRequest] { state.withLock { $0.primes } }
    var warmUps: Int { state.withLock { $0.warmUps } }
}

@Suite("Talker cache keeper")
struct TalkerCacheKeeperTests {
    static let priming = ChatRequest(
        model: "claude-haiku-5-5", system: [SystemBlock("You are Sam.", cache: true)], messages: [.user("Hello.")],
        maxTokens: 250, thinking: .disabled, effort: .low, purpose: .talker)

    final class OutcomeLog: Sendable {
        private let items = Mutex<[TalkerCacheKeeper.Outcome]>([])
        func append(_ outcome: TalkerCacheKeeper.Outcome) { items.withLock { $0.append(outcome) } }
        var all: [TalkerCacheKeeper.Outcome] { items.withLock { $0 } }
    }

    /// A keeper on a manual clock, its loop running, and what it reported.
    struct Rig {
        let clock = ManualClock()
        let client = FakeCacheClient()
        let outcomes = OutcomeLog()
        let keeper: TalkerCacheKeeper
        let loop: Task<Void, Never>

        init(maxIdlePrimes: Int = 12) {
            let outcomes = self.outcomes
            keeper = TalkerCacheKeeper(
                client: client, clock: clock, initialRequest: TalkerCacheKeeperTests.priming, idleLimit: 240,
                maxIdlePrimes: maxIdlePrimes
            ) { outcome in outcomes.append(outcome) }
            let keeper = self.keeper
            loop = Task { await keeper.run() }
        }

        var reported: [TalkerCacheKeeper.Outcome] { outcomes.all }

        /// Moves the clock once the keeper is asleep, so the move can't race its next deadline.
        func advance(to time: TimeInterval) async throws {
            try await eventually("the keeper sleeps") { clock.sleeperCount == 1 }
            clock.advance(to: time)
        }

        /// A talker request through the watched model, consumed to the end.
        func talk(_ text: String, through talker: any ChatModel) async throws -> ChatRequest {
            var request = TalkerCacheKeeperTests.priming
            request.messages = [.user(text)]
            request.messages[0].cacheBreakpoint = true
            _ = try await talker.complete(request)
            return request
        }
    }

    @Test func primesAfterFourIdleMinutesAndNotBefore() async throws {
        let rig = Rig()
        defer { rig.loop.cancel() }
        try await rig.advance(to: 239)
        await settle()  // quiet: no priming before four minutes
        #expect(rig.client.primes.isEmpty)

        rig.clock.advance(to: 240)
        try await eventually("primed") { rig.client.primes.count == 1 }
        #expect(rig.client.primes.first == Self.priming, "before the talker has run, the session's priming request")
        try await eventually("reported") { rig.reported.count == 1 }
        guard case .primed(let usage, let model, _) = rig.reported.first else {
            Issue.record("expected a priming, got \(rig.reported)")
            return
        }
        #expect(usage == rig.client.usage)
        #expect(model == "claude-haiku-5-5")

        // Still idle: again four minutes after the last priming, not after the last talker call.
        try await rig.advance(to: 479)
        await settle()  // quiet: no second priming before eight minutes
        #expect(rig.client.primes.count == 1)
        rig.clock.advance(to: 480)
        try await eventually("primed again") { rig.client.primes.count == 2 }
    }

    @Test func aTalkerRequestPostponesPrimingAndIsWhatGetsPrimed() async throws {
        let rig = Rig()
        defer { rig.loop.cancel() }
        let talker = rig.keeper.watching(ScriptedChatModel("Okay."))

        try await rig.advance(to: 100)
        let sent = try await rig.talk("Can the list be empty?", through: talker)
        #expect(rig.keeper.talkerCalls == 1)

        // The loop wakes at 240, sees the talker ran at 100, and waits until 340.
        try await rig.advance(to: 339)
        await settle()  // quiet: no priming soon after the talker's own request
        #expect(rig.client.primes.isEmpty, "the talker's own request refreshed the cache at 100")
        rig.clock.advance(to: 340)
        try await eventually("primed") { rig.client.primes.count == 1 }
        #expect(rig.client.primes.first == sent, "the same bytes the next turn's prefix starts with")
    }

    /// Another call through the talker's client isn't primed: priming with it would make that call again.
    @Test func anotherCallThroughTheTalkersClientIsNotPrimed() async throws {
        let rig = Rig()
        defer { rig.loop.cancel() }
        let talker = rig.keeper.watching(ScriptedChatModel("{}"))
        try await rig.advance(to: 100)
        let other = ChatRequest(model: "claude-haiku-5-5", system: [SystemBlock("Another call.")], messages: [.user("a sofa")],
                                maxTokens: 100, purpose: .other)
        _ = try await talker.complete(other)
        #expect(rig.keeper.talkerCalls == 0)
        rig.clock.advance(to: 240)
        try await eventually("primed") { rig.client.primes.count == 1 }
        #expect(rig.client.primes.first == Self.priming, "the talker's request, not the other call")
    }

    @Test func idlePrimingStopsAfterTheLimitUntilTheTalkerRunsAgain() async throws {
        let rig = Rig(maxIdlePrimes: 2)
        defer { rig.loop.cancel() }
        let talker = rig.keeper.watching(ScriptedChatModel("Okay."))
        for minute in [4.0, 8, 12, 16] {
            try await rig.advance(to: minute * 60)
            await settle()  // quiet: no priming while paused
        }
        #expect(rig.client.primes.count == 2, "a paused interview left open stops costing")

        _ = try await rig.talk("I'm back.", through: talker)
        try await rig.advance(to: 16 * 60 + 240)
        try await eventually("priming resumed") { rig.client.primes.count == 3 }
    }

    @Test func aFailedPrimingIsReportedAndTheKeeperCarriesOn() async throws {
        let rig = Rig()
        defer { rig.loop.cancel() }
        rig.client.fail(with: ChatModelError.http(status: 529, type: "overloaded_error", message: "Overloaded"))
        try await rig.advance(to: 240)
        try await eventually("reported") { rig.reported.count == 1 }
        guard case .failed(let message, _) = rig.reported.first else {
            Issue.record("expected a failure, got \(rig.reported)")
            return
        }
        #expect(message.hasPrefix("Claude is overloaded"))

        rig.client.fail(with: nil)
        try await rig.advance(to: 480)
        try await eventually("primed after the failure") { rig.reported.count == 2 }
        if case .primed = rig.reported.last {} else { Issue.record("expected a priming, got \(rig.reported)") }
    }

    @Test func cancellingTheLoopStopsIt() async throws {
        let rig = Rig()
        try await eventually("the keeper sleeps") { rig.clock.sleeperCount == 1 }
        rig.loop.cancel()
        await rig.loop.value
        rig.clock.advance(to: 3600)
        await settle()  // quiet: nothing primed and no timer left
        #expect(rig.client.primes.isEmpty)
        #expect(rig.clock.sleeperCount == 0)
    }

    @Test func theWatchedTalkerPassesStreamsThrough() async throws {
        let rig = Rig()
        defer { rig.loop.cancel() }
        let scripted = ScriptedChatModel("Okay, go ahead.")
        let talker = rig.keeper.watching(scripted)
        #expect(talker.providerName == scripted.providerName)
        let completion = try await talker.complete(Self.priming)
        #expect(completion.text == "Okay, go ahead.")
        #expect(scripted.requests == [Self.priming])
    }
}
