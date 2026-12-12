import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// The session with what its models and ports might do: supplied ears and mouth, a talker whose
/// prompt cache has to be kept warm, and a report model whose answer is half right or wrong.
@Suite("Interview session robustness")
struct SessionRobustnessTests {
    static let intro = InterviewSessionTests.intro
    static let answer = InterviewSessionTests.answer

    static func scripted(report: [ScriptedChatModel.Response]) -> ScriptedChatModel {
        ScriptedChatModel(script: .byPurpose([
            .talker: [.init(intro), .init(answer)],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: report,
        ]), exhaustion: .repeatLast)
    }

    // MARK: - Supplied speech ports

    @Test func suppliedEarsAndMouthRunAVoiceInterview() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let ears = FakeSpeechInput()
        let mouth = RecordingSpeechOutput()
        let made = Mutex<[IOMode]>([])
        let scripted = Self.scripted(report: [.init(Fixtures.reportJSON)])
        let services = SessionServices(
            models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
            speechPorts: { mode, _ in
                made.withLock { $0.append(mode) }
                return SpeechPorts(input: ears, output: mouth, route: .headphones)
            },
            runner: FakeCodeRunner(), store: SessionStore(root: temp.url), clock: clock)
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .voice), settings: OpenGrindSettings(),
            services: services)

        await session.prepare()
        let state = await session.state
        #expect(state.status == .ready, "no speech stack and no microphone permission needed")
        for kind in [PreparationProgress.StepKind.speechModels, .voice, .phrases, .microphone] {
            #expect(state.preparation[kind] == .skipped("The ears and mouth are supplied with the session."), "\(kind)")
        }
        #expect(made.withLock { $0 }.isEmpty, "the ports are made at start, not while preparing")

        try await session.start()
        #expect(made.withLock { $0 } == [.voice])
        try await eventually("the intro was spoken through the supplied mouth") { mouth.spoken.contains(Self.intro) }
        try await eventually("the ears were started") { ears.callLog.contains("start") }

        // One spoken turn, through the session's mute gate into the engine.
        let t = clock.now
        ears.send(.speechStarted(at: t))
        ears.send(.partial(text: "can the list be empty", at: t + 0.5))
        ears.send(.paused(at: t + 1))
        ears.send(.turnScore(probability: 0.95, at: t + 1))
        ears.send(.transcript(text: "Can the list be empty?", start: t, end: t + 1))
        for _ in 0..<12 {
            clock.advance(by: 0.25)
            await settle(5)  // waits: drives the session's clock a step at a time
        }
        try await eventually("the answer was spoken") { mouth.spoken.contains(Self.answer) }
        #expect(await session.latestSnapshot?.transcript.contains {
            $0.speaker == .candidate && $0.text == "Can the list be empty?"
        } == true)

        let commits = ears.callLog.filter { $0 == "commit" }.count
        await session.setMicrophoneMuted(true)
        #expect(await session.state.isMicrophoneMuted, "supplied ears sit behind the same mute gate")
        #expect(await !session.state.isTalkingWhileMuted)
        ears.send(.speechStarted(at: clock.now))
        try await eventually("talking while muted says so") { await session.state.isTalkingWhileMuted }
        await session.setMicrophoneMuted(false)
        #expect(await !session.state.isTalkingWhileMuted, "unmuting takes it down")
        #expect(ears.callLog.filter { $0 == "commit" }.count == commits + 1, "unmuting discards what was heard while muted")

        let result = try await session.end()
        #expect(result.report == Fixtures.checked(in: result.directory))
        try await eventually("the engine stopped the ears") { ears.callLog.contains("stop") }
        #expect(result.directory.map { FileManager.default.fileExists(atPath: $0.transcriptURL.path) } == true)
    }

    @Test func aVoiceInterviewNeedsEarsFromTheSuppliedPorts() async throws {
        let scripted = Self.scripted(report: [])
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .voice), settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                speechPorts: { _, _ in SpeechPorts(input: nil, output: RecordingSpeechOutput()) }))
        await #expect(throws: SessionError.self) { try await session.start() }
        guard case .blocked(.setupFailed(let message)) = await session.state.status else {
            Issue.record("expected a setup failure, got \(await session.state.status)")
            return
        }
        #expect(message == "A voice interview needs ears, and the supplied speech ports have none.")
    }

    // MARK: - Keeping the talker's cache warm

    @Test func theTalkersCacheIsReprimedInALongSilenceAndNotAfterTheEnd() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let cache = FakeCacheClient(usage: Usage(inputTokens: 30, cacheReadTokens: 5000))
        let scripted = Self.scripted(report: [.init(Fixtures.reportJSON)])
        let models = ChatModels(talker: scripted, thinker: scripted, report: scripted, talkerCache: cache)
        // A short idle limit keeps the test clear of the engine's own silence nudges (30 s and up).
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(models), runner: FakeCodeRunner(), store: SessionStore(root: temp.url), clock: clock,
                talkerCacheIdleLimit: 5))

        await session.prepare()
        #expect(cache.warmUps == 1)
        #expect(cache.primes.count == 1, "preparation primes once")
        #expect(await session.state.preparation[.promptCache] == .done("already warm (5000 tokens)"))

        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        clock.advance(to: 4.9)
        await settle()  // quiet: no priming within five seconds of the intro
        #expect(cache.primes.count == 1, "the intro's own request is under five seconds old")
        clock.advance(to: 5)
        try await eventually("re-primed after the idle limit") { cache.primes.count == 2 }
        let intro = try #require(scripted.requests.last { $0.purpose == .talker })
        #expect(cache.primes.last == intro, "the talker's last request, byte for byte")
        try await eventually("counted") { await session.costSummary().lines.first { $0.purpose == .warmup }?.calls == 2 }

        let result = try await session.end()
        let primesAtEnd = cache.primes.count
        clock.advance(by: 600)
        await settle()  // quiet: no priming once the interview is over
        #expect(cache.primes.count == primesAtEnd, "no priming once the interview is over")

        let warmup = try #require(result.outcome.cost.lines.first { $0.purpose == .warmup })
        #expect(warmup.calls == primesAtEnd)
        let logged = try SessionStore(root: temp.url).load(id: try #require(result.directory).id).events().filter {
            if case .modelCall(.warmup, _, _, _, _, _) = $0.kind { true } else { false }
        }
        #expect(logged.count == primesAtEnd, "every priming is in the log, the first one too")
    }

    // MARK: - The report

    @Test func aReportReadLenientlyIsKeptAndItsRepairsAreLogged() async throws {
        // Hire signal "strong" lost a whole report in the trapping-rain-water simulation.
        let temp = TemporaryDirectory()
        let json = Fixtures.reportJSON.replacingOccurrences(of: #""signal":"hire""#, with: #""signal":"strong""#)
        #expect(json != Fixtures.reportJSON)
        let scripted = Self.scripted(report: [.init(json)])
        let session = InterviewSessionTests.session(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text),
            models: ChatModels(talker: scripted, thinker: scripted, report: scripted), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)

        let result = try await session.end()
        let report = try #require(result.report)
        #expect(report.dimensions.first?.signal == .strongHire)
        #expect(report.decodingRepairs.map(\.description) == ["dimensions[0].signal: \"strong\" read as strongHire"])
        #expect(result.outcome.reportError == nil)

        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(saved.report == report, "report.json keeps the repairs")
        let notices = try saved.events().compactMap { event -> String? in
            if case .notice(let notice) = event.kind { notice.message } else { nil }
        }
        #expect(notices.contains("The report model's answer needed 1 repair: dimensions[0].signal: \"strong\" read as strongHire"))
    }

    @Test func anUnreadableReportSavesAnErrorAPersonCanRead() async throws {
        let temp = TemporaryDirectory()
        let scripted = Self.scripted(report: [.init("I'm sorry, I can't write a report for this interview.")])
        let session = InterviewSessionTests.session(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text),
            models: ChatModels(talker: scripted, thinker: scripted, report: scripted), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)

        let result = try await session.end()
        #expect(result.report == nil)
        // It once read "The operation couldn't be completed. (OpenGrindCore.StructuredReplyError error 0.)".
        #expect(result.outcome.reportError == "The report model's answer had no JSON object in it.")
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(saved.entry.outcome?.reportError == result.outcome.reportError)
    }

    /// A report cut off at the token limit says so, and its call (billed in full) is still in
    /// the cost summary and the log. Before, parsing threw before the call was recorded, and the
    /// error blamed whatever field the truncated text lacked.
    @Test func aCutOffReportSaysSoAndItsCallIsStillCounted() async throws {
        let temp = TemporaryDirectory()
        let cut = String(Fixtures.reportJSON.prefix(Fixtures.reportJSON.count * 2 / 3))
        let usage = Usage(inputTokens: 18_000, outputTokens: 64_000)
        let scripted = Self.scripted(report: [.init(cut, stopReason: .maxTokens, usage: usage)])
        let session = InterviewSessionTests.session(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text),
            models: ChatModels(talker: scripted, thinker: scripted, report: scripted), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)

        let result = try await session.end()
        #expect(result.report == nil)
        #expect(result.outcome.reportError == "The report model's answer was cut off after 64000 output tokens, before it "
            + "was complete. A lower effort for that model in Settings leaves more room for the answer.")
        let line = try #require(result.outcome.cost.lines.first { $0.purpose == .report })
        #expect(line.calls == 1 && line.usage == usage)
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        let reportCalls = try saved.events().compactMap { event -> ChatCompletion.StopReason? in
            if case .modelCall(.report, _, _, let stop, _, _) = event.kind { stop } else { nil }
        }
        #expect(reportCalls == [.maxTokens])
        #expect(saved.entry.outcome?.cost == result.outcome.cost)

        // A retry that is cut off again is counted too, and the saved outcome says so.
        await #expect(throws: SessionError.self) { try await session.retryReport() }
        let afterRetry = try #require(SessionStore(root: temp.url).history().first?.outcome)
        #expect(afterRetry.cost.lines.first { $0.purpose == .report }?.calls == 2)
        #expect(afterRetry.reportError == result.outcome.reportError)
    }

    @Test func errorTextIsTheErrorsOwnWordsExceptWhereThoseSayNothing() {
        #expect(ErrorText.describe(ChatModelError.http(status: 529, type: "overloaded_error", message: "Overloaded"))
            == "Claude is overloaded right now (HTTP 529 overloaded_error: Overloaded). Try again in a minute.")
        #expect(ErrorText.describe(StructuredReplyError.undecodable(type: "Report", reason: "overall: missing"))
            == "The report model's answer didn't match the schema: overall: missing")
        #expect(ErrorText.describe(ScriptedChatModel.ScriptError.exhausted(purpose: .report))
            == "The scripted report model ran out of replies.")
        #expect(ErrorText.describe(CancellationError()) == "Cancelled.")
        let decoding = DecodingError.typeMismatch(Int.self, DecodingError.Context(
            codingPath: [AnyKey("editor"), AnyKey("fontSize")], debugDescription: "Expected Int."))
        #expect(ErrorText.describe(decoding) == "editor.fontSize: Expected Int.")
    }

    struct AnyKey: CodingKey {
        var stringValue: String
        var intValue: Int? { nil }
        init(_ string: String) { stringValue = string }
        init?(stringValue: String) { self.stringValue = stringValue }
        init?(intValue: Int) { nil }
    }
}
