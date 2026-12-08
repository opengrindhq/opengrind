import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

@Suite struct HearingSettingsTests {
    @Test func defaultsAndOlderFiles() throws {
        let settings = try SettingsStore.decode(Data(#"{"turnTaking": "patient"}"#.utf8))
        #expect(settings.hearing == HearingSettings())
        #expect(settings.hearing.room == .normal && !settings.hearing.holdToTalk && settings.hearing.talkKey == .rightOption)
    }

    @Test func aValueThisBuildDoesntKnowFallsBackAlone() throws {
        let data = Data(#"{"hearing": {"room": "studio", "holdToTalk": true, "talkKey": "capsLock"}}"#.utf8)
        let settings = try SettingsStore.decode(data)
        #expect(settings.hearing.room == .normal)
        #expect(settings.hearing.holdToTalk)
        #expect(settings.hearing.talkKey == .rightOption)
    }

    @Test func theRoomMovesTheGateAndTheFilter() {
        #expect(RoomSensitivity.normal.inputConfiguration.voiceActivity == VoiceActivityConfiguration())
        #expect(RoomSensitivity.quiet.inputConfiguration.voiceActivity.marginDB < 10)
        let noisy = RoomSensitivity.noisy.inputConfiguration.voiceActivity
        #expect(noisy.marginDB > 10 && noisy.speechThreshold > 0.5 && noisy.onsetFrames > 3)
        var settings = OpenGrindSettings()
        #expect(settings.engineSettings().noiseFilter == NoiseFilter())
        settings.hearing.room = .quiet
        #expect(settings.engineSettings().noiseFilter.minVoicedSeconds < NoiseFilter().minVoicedSeconds)
        settings.hearing.holdToTalk = true
        #expect(settings.engineSettings().pushToTalk)
    }

    @Test func holdToTalkIsForVoiceInterviewsOnly() {
        var settings = OpenGrindSettings()
        settings.hearing.holdToTalk = true
        let services = SessionServices(models: .provided(ChatModels(
            talker: ScriptedChatModel(), thinker: ScriptedChatModel(), report: ScriptedChatModel())))
        for (mode, expected) in [(IOMode.voice, true), (.textInVoiceOut, false), (.text, false)] {
            let session = InterviewSession(
                setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: mode), settings: settings, services: services)
            #expect(session.engineSettings.pushToTalk == expected, "\(mode)")
        }
    }

    @Test func aHeldKeyOpensTheEarsAndTheReleaseEndsTheTurn() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let ears = FakeSpeechInput()
        let mouth = RecordingSpeechOutput()
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [.init("Hi, the problem is on your screen."), .init("Good question: yes.")],
            .thinker: [.init(Fixtures.notebookJSON())],
        ]), exhaustion: .repeatLast)
        var settings = OpenGrindSettings()
        settings.hearing.holdToTalk = true
        settings.hearing.talkKey = .rightCommand
        let services = SessionServices(
            models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
            speechPorts: { _, _ in SpeechPorts(input: ears, output: mouth, route: .headphones) },
            runner: FakeCodeRunner(), store: SessionStore(root: temp.url), clock: clock)
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .voice), settings: settings, services: services)
        await session.prepare()
        try await session.start()
        #expect(await session.state.talkKey == .rightCommand)
        try await eventually("intro") { mouth.spoken.contains("Hi, the problem is on your screen.") }

        // Not held: heard by the ears, never by the interviewer.
        ears.send(.speechStarted(at: clock.now))
        ears.send(.paused(at: clock.now + 0.3))
        ears.send(.transcript(text: "Some five.", start: clock.now, end: clock.now + 0.3))
        for _ in 0..<8 { clock.advance(by: 0.25); await settle(5) }  // quiet: no candidate line while nothing was said
        #expect(await session.latestSnapshot?.transcript.contains { $0.speaker == .candidate } == false)

        await session.setTalkHeld(true)
        #expect(await session.state.isTalkHeld)
        let t = clock.now
        ears.send(.speechStarted(at: t))
        ears.send(.partial(text: "can it be empty", at: t + 0.5))
        try await eventually { await session.latestSnapshot?.candidateSpeaking == true }
        clock.advance(by: 1)
        await session.setTalkHeld(false)
        #expect(ears.callLog.contains("endSpeech"))
        ears.send(.paused(at: t + 1))
        ears.send(.turnScore(probability: 0.3, at: t + 1))
        ears.send(.transcript(text: "Can it be empty?", start: t, end: t + 1))
        // No clock movement: a low score's 1.6 s of silence never passes, the release ends it.
        try await eventually("answered") { mouth.spoken.count == 2 }
        #expect(await session.latestSnapshot?.transcript.contains { $0.speaker == .candidate && $0.text == "Can it be empty?" } == true)
        _ = try await session.end(generateReport: false)
    }
}
