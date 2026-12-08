import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

@Suite("Microphone gate")
struct MicrophoneGateTests {
    let inner = FakeSpeechInput()
    let clock = ManualClock(now: 10)
    let gate: MicrophoneGate
    let collected: Collector<SpeechInputEvent>

    init() {
        gate = MicrophoneGate(wrapping: inner, clock: clock)
        collected = Collector(gate.events)
    }

    func waitFor(_ count: Int) async throws {
        try await eventually("\(count) events") { collected.elements.count >= count }
    }

    @Test func forwardsEverythingWhileUnmuted() async throws {
        inner.send(.speechStarted(at: 1))
        inner.send(.partial(text: "so I", at: 1.2))
        inner.send(.paused(at: 2))
        inner.send(.turnScore(probability: 0.9, at: 2))
        inner.send(.transcript(text: "So I would sort.", start: 1, end: 2))
        try await waitFor(5)
        #expect(collected.elements == [
            .speechStarted(at: 1), .partial(text: "so I", at: 1.2), .paused(at: 2), .turnScore(probability: 0.9, at: 2),
            .transcript(text: "So I would sort.", start: 1, end: 2),
        ])
    }

    @Test func mutingMidSentenceEndsTheTurnNow() async throws {
        inner.send(.speechStarted(at: 1))
        inner.send(.partial(text: "so I would", at: 1.5))
        try await waitFor(2)
        await gate.setMuted(true)
        #expect(gate.isMuted)
        try await waitFor(4)
        #expect(collected.elements.suffix(2) == [.paused(at: 10), .level(0)], "a pause at the mute, and the meter drops")

        // What they say while muted never reaches the engine; problems still do.
        inner.send(.partial(text: "so I would sort it, sorry, the dog", at: 3))
        inner.send(.paused(at: 4))
        inner.send(.transcript(text: "So I would sort it. Sorry, the dog.", start: 1, end: 4))
        inner.send(.level(0.8))
        inner.send(.problem(message: "The microphone was disconnected."))
        try await waitFor(5)
        await settle()  // quiet: no event after the five
        #expect(collected.elements.count == 5)
        #expect(collected.elements.last == .problem(message: "The microphone was disconnected."))
    }

    @Test func mutingBetweenTurnsAddsNoPause() async throws {
        inner.send(.speechStarted(at: 1))
        inner.send(.paused(at: 2))
        try await waitFor(2)
        await gate.setMuted(true)
        await gate.setMuted(true)  // no change, no events
        try await waitFor(3)
        await settle()  // quiet: muting twice sends nothing more
        #expect(collected.elements == [.speechStarted(at: 1), .paused(at: 2), .level(0)])
    }

    @Test func unmutingDiscardsWhatWasHeardWhileMuted() async throws {
        await gate.setMuted(true)
        inner.send(.speechStarted(at: 3))
        await settle()  // quiet: nothing is committed while muted
        #expect(!inner.callLog.contains("commit"))
        await gate.setMuted(false)
        #expect(!gate.isMuted)
        #expect(inner.callLog == ["commit"], "the ears drop the muted audio")
        inner.send(.speechStarted(at: 12))
        try await eventually("forwarded again") { collected.elements.contains(.speechStarted(at: 12)) }
        #expect(!collected.elements.contains(.speechStarted(at: 3)))
    }

    @Test func passesEngineCommandsThrough() async throws {
        try await gate.start()
        await gate.commitTurn()
        await gate.setInterviewerSpeaking(true)
        await gate.setVocabulary(["nums", "k"])
        await gate.setMuted(true)
        await gate.commitTurn()  // the engine ending a turn while muted still reaches the ears
        await gate.stop()
        #expect(inner.callLog == ["start", "commit", "speaking:true", "vocabulary:2", "commit", "stop"])
    }

    @Test func theEngineEndsAMutedTurnAndStaysQuiet() async throws {
        // Through a real engine: mute mid-sentence, and the turn ends on the low-score silence
        // threshold with the partial text, rather than hanging open.
        let talker = ScriptedChatModel(script: .byPurpose([
            .talker: [.init("Hi, the problem is on your screen."), .init("Okay, keep going.")],
        ]), exhaustion: .repeatLast)
        var settings = EngineSettings()
        settings.thinkerSchedule.enabled = false
        let engineClock = ManualClock()
        let ears = FakeSpeechInput()
        let gate = MicrophoneGate(wrapping: ears, clock: engineClock)
        let engine = try InterviewEngine(
            config: InterviewConfig(dossier: Fixtures.dossier(), mode: .voice),
            dependencies: EngineDependencies(
                talker: talker, thinker: talker, speechInput: gate, speechOutput: RecordingSpeechOutput(), clock: engineClock),
            settings: settings, starterCode: "")
        await engine.start()
        try await eventually("intro said") { await engine.currentSnapshot().phase == .clarify }

        ears.send(.speechStarted(at: engineClock.now))
        ears.send(.partial(text: "can the list be", at: engineClock.now + 0.5))
        try await eventually("turn open") { await engine.currentSnapshot().candidateSpeaking }
        await gate.setMuted(true)
        try await eventually("turn paused") { await !engine.currentSnapshot().candidateSpeaking }
        for _ in 0..<12 {
            engineClock.advance(by: 0.25)
            await settle(5)
        }
        try await eventually("the partial became a turn") {
            await engine.currentSnapshot().transcript.contains { $0.speaker == .candidate && $0.text == "can the list be" }
        }
        await engine.end()
    }
}

@Suite("Interview phrases")
struct InterviewPhrasesTests {
    @Test func matchesWhatTheEngineAsksTheMouthToPrepare() async throws {
        let mouth = RecordingSpeechOutput()
        let talker = ScriptedChatModel(script: .byPurpose([.talker: [.init("Hello.")]]), exhaustion: .repeatLast)
        let config = InterviewSetup(problem: Fixtures.dossier(), mode: .textInVoiceOut).engineConfig
        var settings = OpenGrindSettings()
        settings.turnTaking = .snappy
        let engineSettings = settings.engineSettings()
        let engine = try InterviewEngine(
            config: config, dependencies: EngineDependencies(talker: talker, thinker: talker, speechOutput: mouth),
            settings: engineSettings, starterCode: "")
        await engine.start()
        try await eventually("prepare called") { mouth.prepared != nil }
        #expect(mouth.prepared == InterviewPhrases.phrases(for: config, settings: engineSettings))
        let phrases = InterviewPhrases.phrases(for: config, settings: engineSettings)
        #expect(phrases.contains("Okay.") && phrases.contains("I see."))
        #expect(phrases.contains("No, it has at least one element."))
        #expect(Set(phrases).count == phrases.count)
        await engine.end()
    }
}
