import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// A lesson's speed from the room: it starts at the speed last chosen, and a change reaches the voice and the teacher's beats.
/// An interview keeps the setting's pace whatever the room asks.
@Suite(.serialized) struct LessonSpeedTests {
    func session(kind: SessionKind, settings: OpenGrindSettings, mouth: RecordingSpeechOutput, store: TemporaryDirectory) -> InterviewSession {
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [.init("Hi, the problem is on your screen.")],
            .thinker: [.init(Fixtures.notebookJSON())],
        ]), exhaustion: .repeatLast)
        let services = SessionServices(
            models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
            speechPorts: { _, _ in SpeechPorts(input: FakeSpeechInput(), output: mouth, route: .headphones) },
            runner: FakeCodeRunner(), store: SessionStore(root: store.url), clock: ManualClock())
        return InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .voice, kind: kind), settings: settings, services: services)
    }

    @Test func aLessonStartsAtTheLastSpeedAndAChangeReachesTheVoiceAndTheBeats() async throws {
        let temp = TemporaryDirectory()
        var settings = OpenGrindSettings()
        settings.lessonSpeed = 1.25
        settings.speakingSpeed = .faster
        let mouth = RecordingSpeechOutput()
        let lesson = session(kind: .learn, settings: settings, mouth: mouth, store: temp)
        #expect(lesson.engineSettings.silence.lessonSpeed == 1.25)
        await lesson.prepare()
        try await lesson.start()
        try await eventually("opening") { !mouth.spoken.isEmpty }
        await lesson.setLessonSpeed(2)
        #expect(mouth.paces == [SpeakingPace(rate: 2, sentencePause: 0.16)])
        _ = try? await lesson.end(generateReport: false)
    }

    @Test func anInterviewIgnoresTheLessonSpeed() async throws {
        let temp = TemporaryDirectory()
        var settings = OpenGrindSettings()
        settings.lessonSpeed = 2
        let mouth = RecordingSpeechOutput()
        let interview = session(kind: .interview, settings: settings, mouth: mouth, store: temp)
        #expect(interview.engineSettings.silence.lessonSpeed == 1)
        await interview.prepare()
        try await interview.start()
        try await eventually("opening") { !mouth.spoken.isEmpty }
        await interview.setLessonSpeed(1.5)
        #expect(mouth.paces.isEmpty)
        _ = try? await interview.end(generateReport: false)
    }
}
