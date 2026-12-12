import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// Push-to-talk through the microphone gate: shut until held, the held turn's own ending let
/// through after the release, mute over both (`MicrophoneGate`).
@Suite("Push-to-talk gate")
struct PushToTalkGateTests {
    let inner = FakeSpeechInput()
    let clock = ManualClock(now: 10)
    let gate: MicrophoneGate
    let collected: Collector<SpeechInputEvent>

    init() {
        gate = MicrophoneGate(wrapping: inner, clock: clock)
        collected = Collector(gate.events)
    }

    /// What reached the engine, the level meter's readings left out.
    var heard: [SpeechInputEvent] { collected.elements.filter { if case .level = $0 { false } else { true } } }

    @Test func nothingCountsUntilTheKeyIsHeld() async throws {
        await gate.setPushToTalk(true)
        inner.send(.speechStarted(at: 1))
        inner.send(.paused(at: 2))
        inner.send(.transcript(text: "Some five.", start: 1, end: 2))
        inner.send(.roomMeasured(RoomMeasurement(outcome: .measured, seconds: 2, floorDB: -60, noiseDB: -55, peakVoice: 0, marginDB: 10, thresholdDB: -50)))
        try await eventually { heard.count == 1 }
        await settle()  // quiet: nothing but the room measurement passes
        #expect(heard.map(\.isRoom) == [true], "only the room measurement passes")

        await gate.setTalkHeld(true)
        #expect(inner.callLog == ["commit"], "pressing discards what was heard before")
        inner.send(.speechStarted(at: 11))
        try await eventually { collected.elements.contains(.speechStarted(at: 11)) }
    }

    /// The engine holds the first line for the room measurement only if the ears behind the gate make one.
    @Test func theGateSaysWhetherTheEarsMeasureTheRoom() {
        #expect(!gate.measuresRoom)
        #expect(MicrophoneGate(wrapping: FakeSpeechInput(measuresRoom: true), clock: clock).measuresRoom)
    }

    @Test func releaseEndsTheSpeechAndLetsItsTurnFinish() async throws {
        await gate.setPushToTalk(true)
        await gate.setTalkHeld(true)
        inner.send(.speechStarted(at: 11))
        inner.send(.partial(text: "so the", at: 11.2))
        try await eventually { heard.count == 2 }
        await gate.setTalkHeld(false)
        #expect(inner.callLog == ["commit", "endSpeech"])
        // The ears' forced pause and the turn's analysis come through; new speech doesn't.
        inner.send(.paused(at: 11.5))
        inner.send(.turnScore(probability: 0.4, at: 11.5))
        inner.send(.evidence(SpeechEvidence(speechSeconds: 0.5, voicedSeconds: 0.4, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 30)))
        inner.send(.partial(text: "so the answer", at: 11.6))
        inner.send(.transcript(text: "So the answer.", start: 11, end: 11.5))
        inner.send(.speechStarted(at: 12))
        inner.send(.paused(at: 13))
        try await eventually { collected.elements.contains(.transcript(text: "So the answer.", start: 11, end: 11.5)) }
        await settle()  // quiet: no event after the transcript
        let kinds = heard.map { "\($0)".prefix(while: { $0 != "(" }) }
        #expect(kinds == ["speechStarted", "partial", "paused", "turnScore", "evidence", "transcript"])
    }

    @Test func muteWinsOverAHeldKey() async throws {
        await gate.setPushToTalk(true)
        await gate.setTalkHeld(true)
        inner.send(.speechStarted(at: 11))
        try await eventually { heard.count == 1 }
        await gate.setMuted(true)
        #expect(inner.callLog == ["commit", "endSpeech"], "the held turn ends on its own words, as at a release")
        try await eventually { collected.elements.last == .level(0) }
        await gate.setTalkHeld(false)
        #expect(inner.callLog == ["commit", "endSpeech"], "already shut: the release changes nothing")
        await gate.setTalkHeld(true)
        inner.send(.speechStarted(at: 14))
        await settle()  // quiet: nothing heard while muted passes
        #expect(!collected.elements.contains(.speechStarted(at: 14)))
        await gate.setMuted(false)
        #expect(inner.callLog.last == "commit", "unmuted with the key still down: open again")
    }

    @Test func turningItOffOpensTheGate() async throws {
        await gate.setPushToTalk(true)
        await gate.setPushToTalk(false)
        inner.send(.speechStarted(at: 11))
        try await eventually { collected.elements.contains(.speechStarted(at: 11)) }
    }
}

private extension SpeechInputEvent {
    var isRoom: Bool { if case .roomMeasured = self { true } else { false } }
}
