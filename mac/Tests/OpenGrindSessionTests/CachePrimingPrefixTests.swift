import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// The prime writes the cache for the prefix the first talker call reads. A prefix is everything the cache key covers: the system
/// prompt (which carries the mode's words, the board and the names), the model, the effort and thinking settings. A typed
/// simulation once primed with the voice prompt, so its first call wrote the whole cache again.
@Suite("Cache priming prefix")
struct CachePrimingPrefixTests {
    static func scripted() -> ScriptedChatModel {
        ScriptedChatModel(script: .byPurpose([
            .talker: [.init(InterviewSessionTests.intro)],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: [.init(Fixtures.reportJSON)],
        ]), exhaustion: .repeatLast)
    }

    /// A session through preparation and its first talker call; returns what priming sent and what the talker sent first.
    static func prefixes(kind: SessionKind, mode: IOMode) async throws -> (prime: ChatRequest, first: ChatRequest, cache: FakeCacheClient) {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let scripted = scripted()
        let cache = FakeCacheClient()
        let ports: SessionServices.SpeechPortsFactory = { _, _ in
            SpeechPorts(input: FakeSpeechInput(), output: RecordingSpeechOutput(), route: .headphones)
        }
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, strictness: .demanding, mode: mode, kind: kind),
            settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted, talkerCache: cache)),
                speechPorts: mode == .text ? nil : ports, runner: FakeCodeRunner(), store: SessionStore(root: temp.url), clock: clock))
        await session.prepare()
        try await session.start()
        try await eventually("the first talker call") { scripted.requests.contains { $0.purpose == .talker } }
        let first = try #require(scripted.requests.first { $0.purpose == .talker })
        let prime = try #require(cache.primes.first)
        _ = try? await session.end(generateReport: false)
        return (prime, first, cache)
    }

    @Test(arguments: [SessionKind.interview, .learn], [IOMode.text, .voice, .textInVoiceOut])
    func theFirstTalkerCallReadsWhatThePrimeWrote(kind: SessionKind, mode: IOMode) async throws {
        let (prime, first, cache) = try await Self.prefixes(kind: kind, mode: mode)
        #expect(cache.primes.count == 1)
        #expect(prime.system == first.system, "the system prompt, its words for the mode and its cache breakpoint")
        #expect(prime.model == first.model)
        #expect(prime.effort == first.effort)
        #expect(prime.thinking == first.thinking)
        #expect(prime.maxTokens == first.maxTokens)
        #expect(prime.system.first?.cache == true)
    }

    @Test func theModesGiveDifferentPrefixesSoAPrimeMadeForOneCannotServeAnother() async throws {
        let typed = try await Self.prefixes(kind: .interview, mode: .text)
        let voice = try await Self.prefixes(kind: .interview, mode: .voice)
        #expect(typed.prime.system != voice.prime.system, "this is why the prime must be built with the session's own mode")
    }

    @Test func thePrimesUsageIsInTheCostSummaryAndTheLog() async throws {
        let temp = TemporaryDirectory()
        let cache = FakeCacheClient(usage: Usage(inputTokens: 30, cacheWriteTokens: 9000))
        let scripted = Self.scripted()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted, talkerCache: cache)),
                runner: FakeCodeRunner(), store: SessionStore(root: temp.url)))
        await session.prepare()
        #expect(await session.costSummary().lines.first { $0.purpose == .warmup }?.calls == 1, "counted before the start")
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end(generateReport: false)

        let warmup = try #require(result.outcome.cost.lines.first { $0.purpose == .warmup })
        #expect(warmup.calls == 1)
        let logged = try SessionStore(root: temp.url).load(id: try #require(result.directory).id).events().compactMap { event -> Usage? in
            if case .modelCall(.warmup, _, let usage, _, _, _) = event.kind { usage } else { nil }
        }
        #expect(logged == [cache.usage], "the preparation's prime is in events.jsonl too")
    }
}
