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

    @Test func mutingMidSentenceEndsTheTurnOnItsOwnWords() async throws {
        inner.send(.speechStarted(at: 1))
        inner.send(.partial(text: "so I would", at: 1.5))
        try await waitFor(2)
        await gate.setMuted(true)
        #expect(gate.isMuted)
        #expect(inner.callLog == ["endSpeech"], "the ears end the speech now, as a push-to-talk release")
        try await waitFor(3)
        #expect(collected.elements.last == .level(0), "the meter drops")

        // The ended turn's pause, score, evidence and clean transcript come through; its tail
        // partial and what they say while muted don't. Problems always do.
        inner.send(.paused(at: 1.8))
        inner.send(.partial(text: "so I would sort", at: 1.9))
        inner.send(.turnScore(probability: 0.3, at: 1.8))
        inner.send(.evidence(SpeechEvidence(speechSeconds: 0.8, voicedSeconds: 0.7, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 30)))
        inner.send(.transcript(text: "So I would sort.", start: 1, end: 1.8))
        inner.send(.speechStarted(at: 3))
        inner.send(.partial(text: "sorry, the dog", at: 3.5))
        inner.send(.paused(at: 4))
        inner.send(.transcript(text: "Sorry, the dog.", start: 3, end: 4))
        inner.send(.level(0.8))
        inner.send(.problem(message: "The microphone was disconnected."))
        try await waitFor(8)
        await settle()  // quiet: no event after the eight
        let kinds = collected.elements.map { "\($0)".prefix(while: { $0 != "(" }) }
        #expect(kinds == ["speechStarted", "partial", "level", "paused", "turnScore", "evidence", "transcript", "problem"])
    }

    @Test func talkingWhileMutedIsReportedOnceASecond() async throws {
        let reports = Collector(gate.speechWhileMuted)
        await gate.setMuted(true)
        inner.send(.speechStarted(at: 1))
        try await eventually { reports.elements == [10] }
        inner.send(.partial(text: "so", at: 1.2))
        await settle()  // quiet: the partial is under a second after the first report
        clock.advance(by: 0.5)
        inner.send(.partial(text: "so the", at: 1.7))
        await settle()  // quiet: under a second since the last report
        #expect(reports.elements == [10])
        clock.advance(by: 0.5)
        inner.send(.partial(text: "so the answer", at: 2.2))
        try await eventually { reports.elements == [10, 11] }
        clock.advance(by: 2)
        inner.send(.level(0.9))
        inner.send(.problem(message: "x"))
        await settle()  // quiet: a level or a problem isn't talking
        #expect(reports.elements == [10, 11])
        await gate.setMuted(false)
        inner.send(.speechStarted(at: 5))
        try await eventually { collected.elements.contains(.speechStarted(at: 5)) }
        #expect(reports.elements == [10, 11], "heard, so not reported")
    }

    @Test func theEndedTurnsTailIsntTalkingWhileMuted() async throws {
        let reports = Collector(gate.speechWhileMuted)
        inner.send(.speechStarted(at: 1))
        try await waitFor(1)
        await gate.setMuted(true)
        inner.send(.paused(at: 1.5))
        inner.send(.partial(text: "so I", at: 1.6))
        try await waitFor(3)
        await settle()  // quiet: no report for the tail
        #expect(reports.elements.isEmpty, "the recogniser catching up on words said before the mute")
        inner.send(.speechStarted(at: 2))  // the ears saying they talk on: new speech
        try await eventually { reports.elements == [10] }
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

    @Test func theEngineEndsAMutedTurnOnItsCleanWords() async throws {
        // Through a real engine: mute mid-sentence, and the turn ends as at any pause, on the
        // ended turn's own score and its clean transcript rather than the partial.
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
        #expect(ears.callLog.last == "endSpeech")
        // What the ears send once they have ended the speech.
        ears.send(.paused(at: engineClock.now))
        ears.send(.turnScore(probability: 0.95, at: engineClock.now))
        ears.send(.evidence(SpeechEvidence(speechSeconds: 1, voicedSeconds: 0.9, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 30)))
        ears.send(.transcript(text: "Can the list be empty?", start: engineClock.now - 1, end: engineClock.now))
        try await eventually("turn paused") { await !engine.currentSnapshot().candidateSpeaking }
        for _ in 0..<4 {
            engineClock.advance(by: 0.25)
            await settle(5)
        }
        try await eventually("the clean words became a turn") {
            await engine.currentSnapshot().transcript.contains { $0.speaker == .candidate && $0.text == "Can the list be empty?" }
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
