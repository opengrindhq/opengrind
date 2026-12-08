import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// Talk and read through a whole session: supplied ears, and a mouth that must never be used.
@Suite("Talk and read session")
struct TalkAndReadSessionTests {
    static let intro = InterviewSessionTests.intro
    static let answer = InterviewSessionTests.answer

    @Test func theStepsAreTheEarsAndNoVoice() {
        #expect(PreparationProgress(mode: .voiceInTextOut).steps.map(\.kind)
            == [.chatModels, .modelCheck, .connection, .promptCache, .speechModels, .runner, .microphone])
        #expect(PreparationProgress(mode: .voice).steps.map(\.kind)
            == [.chatModels, .modelCheck, .connection, .promptCache, .speechModels, .voice, .phrases, .runner, .microphone])
        #expect(PreparationProgress(mode: .textInVoiceOut).steps.map(\.kind)
            == [.chatModels, .modelCheck, .connection, .promptCache, .voice, .phrases, .runner])
    }

    @Test func noSpeechModelsAreNeededBeyondTheEars() {
        #expect(SpeechStack.requiredModels(for: .voiceInTextOut) == SpeechStack.requiredModels(for: .voice))
        var voice = VoiceSettings()
        voice.engine = .kokoro
        let talkAndRead = SpeechStack.recommendedModels(for: .voiceInTextOut, voice: voice)
        #expect(talkAndRead == [.streamingASR], "no voice model: nothing is spoken")
        #expect(SpeechStack.recommendedModels(for: .voice, voice: voice).contains(.kokoro))
    }

    @Test func holdToTalkAppliesBecauseThePersonTalks() {
        var settings = OpenGrindSettings()
        settings.hearing.holdToTalk = true
        let services = SessionServices(models: .provided(ChatModels(
            talker: ScriptedChatModel(), thinker: ScriptedChatModel(), report: ScriptedChatModel())))
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .voiceInTextOut), settings: settings, services: services)
        #expect(session.engineSettings.pushToTalk)
    }

    /// A turn spoken in is answered in text, and the supplied mouth is given nothing: no line, no phrases to prepare.
    @Test func aTurnSpokenInGetsATextReplyAndNoSynthesis() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let ears = FakeSpeechInput()
        let mouth = RecordingSpeechOutput()
        let made = Mutex<[IOMode]>([])
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [.init(Self.intro), .init(Self.answer)],
            .thinker: [.init(Fixtures.notebookJSON())],
        ]), exhaustion: .repeatLast)
        let services = SessionServices(
            models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
            speechPorts: { mode, _ in
                made.withLock { $0.append(mode) }
                return SpeechPorts(input: ears, output: mouth, route: .speakers)
            },
            runner: FakeCodeRunner(), store: SessionStore(root: temp.url), clock: clock)
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .voiceInTextOut), settings: OpenGrindSettings(),
            services: services)

        await session.prepare()
        #expect(await session.state.status == .ready, "no voice to load and no microphone permission needed for supplied ears")
        try await session.start()
        #expect(made.withLock { $0 } == [.voiceInTextOut])
        try await eventually("the intro is on screen") {
            await session.latestSnapshot?.transcript.contains { $0.speaker == .interviewer && $0.text == Self.intro } == true
        }
        try await eventually("the ears were started") { ears.callLog.contains("start") }

        let t = clock.now
        ears.send(.speechStarted(at: t))
        ears.send(.partial(text: "can the list be empty", at: t + 0.5))
        // The decoded words go in before the pause is told. The engine reads the ears in order, however late it gets to them, so the turn it
        // ends has the final words; told the other way round, a clock that had moved on by the time the engine read the pause ended the
        // turn on the partial ones (the Windows twin of this test failed under load that way).
        ears.send(.transcript(text: "Can the list be empty?", start: t, end: t + 1))
        ears.send(.paused(at: t + 1))
        ears.send(.turnScore(probability: 0.95, at: t + 1))
        // Time moves while the answer is awaited, and only then: the engine's own waits (the turn's end, the reply) are the clock's, and the
        // answer shows however slowly it gets to them.
        try await eventually("the answer is on screen") {
            if await session.latestSnapshot?.transcript.contains(where: { $0.speaker == .interviewer && $0.text == Self.answer }) == true { return true }
            clock.advance(by: 0.25)
            await settle(5) // waits: inside eventually's poll, it lets the engine run between ticks of the fake clock
            return false
        }
        #expect(await session.latestSnapshot?.transcript.contains { $0.speaker == .candidate && $0.text == "Can the list be empty?" } == true)

        #expect(mouth.spoken.isEmpty, "nothing was handed to the voice")
        #expect(mouth.prepared == nil, "and no stock lines were prepared for it")
        #expect(await session.state.voice == nil, "no voice is recorded for the session")
        _ = try await session.end(generateReport: false)
    }

    @Test func aTalkAndReadSessionNeedsEarsFromTheSuppliedPorts() async throws {
        let scripted = ScriptedChatModel()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .voiceInTextOut), settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                speechPorts: { _, _ in SpeechPorts(input: nil, output: RecordingSpeechOutput()) }))
        await #expect(throws: SessionError.self) { try await session.start() }
    }
}
