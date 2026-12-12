import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio

/// The ears' side of telling noise from speech: the evidence each transcript carries, the room
/// measured when listening begins, and push-to-talk's release (fake models; docs/mac/modules/audio.md).
@Suite struct HearingPipelineTests {
    private func makeInput(
        voice: any VoiceProbabilityModel = FakeVoice(), transcriber: any TurnTranscriber = ConfidentTranscriber(confidence: 0.83),
        configuration: SpeechInputConfiguration = .fileInput
    ) -> FileSpeechInput {
        FileSpeechInput(
            models: SpeechModels(voice: voice, streaming: FakeStreaming(), turnEnd: FixedTurnEnd(value: 0.7), transcriber: transcriber),
            configuration: configuration)
    }

    private func run(_ input: FileSpeechInput, _ audio: [Float], before: (() async -> Void)? = nil) async -> [SpeechInputEvent] {
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try? await input.start()
        await input.inject(samples: audio)
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        return await log.events.filter { $0.kind != "level" && $0.kind != "partial" }
    }

    @Test func eachTranscriptComesWithItsEvidenceFirst() async throws {
        let events = await run(makeInput(), silence(seconds: 0.5) + tone(seconds: 0.6) + silence(seconds: 1.0))
        let kinds = events.map(\.kind)
        let transcript = try #require(kinds.firstIndex(of: "transcript"))
        #expect(kinds[transcript - 1] == "evidence")
        guard case .evidence(let e) = events[transcript - 1] else { return }
        #expect(abs(e.speechSeconds - 0.6) < 0.03, "the energy gate's stretch: 0.6 s of tone")
        // Every window holding ≥ 70 ms of the tone scores 1.0: 0.6 s of it reads as about 0.6 s voiced.
        #expect(abs(e.voicedSeconds - 0.6) < 0.07, "\(e)")
        #expect(e.peakVoice == 1 && e.meanVoice == 1)
        #expect(e.recognizerConfidence == 0.83)
        #expect(e.peakAboveFloorDB > 30, "a −20 dBFS tone over digital silence")
    }

    @Test func aShortBlipHasLittleVoicedTimeAndAWeakMean() async throws {
        // Silero half-believes it: windows score 0.6, enough to confirm the onset, not a voice.
        let events = await run(
            makeInput(voice: FakeVoice(score: 0.6)), silence(seconds: 0.5) + tone(seconds: 0.12) + silence(seconds: 1.0))
        let e = try #require(events.compactMap { if case .evidence(let e) = $0 { e } else { nil } }.last)
        #expect(e.voicedSeconds < 0.2, "\(e)")
        #expect(e.meanVoice < 0.8)
        #expect(NoiseFilter().noiseReason(text: "Mm.", evidence: e) != nil)
    }

    @Test func releaseEndsTheSpeechAtOnce() async throws {
        let input = makeInput()
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try await input.start()
        await input.inject(samples: silence(seconds: 0.5) + tone(seconds: 1.0))
        await input.waitUntilIdle()
        await input.endSpeech()
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        let events = await log.events.filter { $0.kind != "level" && $0.kind != "partial" }
        // Paused where the audio stopped, mid-tone: no 200 ms of silence needed.
        #expect(events.contains(.paused(at: 1.5)))
        #expect(events.map(\.kind).suffix(4) == ["paused", "score", "evidence", "transcript"])
    }

    @Test func speechAfterTheEndKeepsTheEndedTurnsAnalysis() async throws {
        // Muted mid-sentence and still talking: the words before the mute stay that turn's, its
        // analysis isn't thrown away by a resumption, and the new speech is only reported.
        let input = makeInput()
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try await input.start()
        await input.inject(samples: silence(seconds: 0.5) + tone(seconds: 1.0))
        await input.waitUntilIdle()
        await input.endSpeech()
        await input.inject(samples: silence(seconds: 0.5) + tone(seconds: 1.0) + silence(seconds: 1.0))
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        let events = await log.events.filter { $0.kind != "level" && $0.kind != "partial" }
        // (A pause is scored again as its silence lengthens: the later scores are left out.)
        #expect(events.map(\.kind).prefix(5) == ["started", "paused", "score", "evidence", "transcript"])
        #expect(events.map(\.kind).filter { $0 != "score" } == ["started", "paused", "evidence", "transcript", "started"])
        #expect(events.contains(.paused(at: 1.5)))
        #expect(events.last.map { if case .speechStarted(let at) = $0 { abs(at - 2.0) < 0.1 } else { false } } == true)

        // The next commit, with the candidate quiet, opens nothing; speech after it is a turn again.
        await input.commitTurn()
        await input.inject(samples: tone(seconds: 0.6) + silence(seconds: 1.0))
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        let after = await log.events.filter { $0.kind != "level" && $0.kind != "partial" }.dropFirst(events.count)
        #expect(after.map(\.kind).prefix(5) == ["started", "paused", "score", "evidence", "transcript"])
    }

    @Test func endSpeechWithNothingSaidDoesNothing() async throws {
        let input = makeInput()
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try await input.start()
        await input.inject(samples: silence(seconds: 0.5))
        await input.endSpeech()
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        #expect(await log.events.filter { $0.kind != "level" }.isEmpty)
    }

    @Test func theInterviewersTailKeepsTheirThresholdsForHalfASecond() async throws {
        // Something Silero scores 0.6 (enough normally, not while the interviewer talks), right
        // after their line ends: inside the tail it isn't speech, later the same sound is.
        func onset(after gap: Double, lasting length: Double = 0.3) async -> Bool {
            let input = makeInput(voice: FakeVoice(score: 0.6))
            let log = EventLog<SpeechInputEvent>()
            await log.follow(input.events)
            try? await input.start()
            await input.setInterviewerSpeaking(true)
            await input.inject(samples: silence(seconds: 1))
            await input.waitUntilIdle()
            await input.setInterviewerSpeaking(false)
            await input.inject(samples: silence(seconds: gap) + tone(seconds: length) + silence(seconds: 1))
            await input.waitUntilIdle()
            await log.catchUp(to: input.eventsSent)
            return await log.events.contains { $0.kind == "started" }
        }
        #expect(await onset(after: 0.05) == false, "an echo of the line's last word")
        #expect(await onset(after: 0.7) == true)
        #expect(await onset(after: 0.05, lasting: 1) == true, "a reply that starts on the line's last word and keeps going")
    }

    // MARK: - Room measurement

    private var measuring: SpeechInputConfiguration {
        var c = SpeechInputConfiguration.fileInput
        c.roomMeasurement = RoomMeasurementConfiguration()
        return c
    }

    private func room(_ events: [SpeechInputEvent]) -> RoomMeasurement? {
        events.lazy.compactMap { if case .roomMeasured(let r) = $0 { r } else { nil } }.first
    }

    @Test func theInputSaysWhetherItMeasuresTheRoom() {
        #expect(makeInput(configuration: measuring).measuresRoom)
        #expect(!makeInput().measuresRoom, "file input doesn't, so tests see the same gate")
    }

    @Test func aSteadyRoomSetsTheFloorAndKeepsTheBaseMargin() async throws {
        let hum = tone(seconds: 3, amplitude: 0.003, frequency: 120)  // −53 dBFS RMS
        let events = await run(makeInput(configuration: measuring), hum)
        let r = try #require(room(events))
        #expect(r.outcome == .measured)
        #expect(abs(r.seconds - 2) < 0.03)
        #expect(abs(r.floorDB - -53.5) < 1)
        #expect(r.marginDB == 10, "a steady hum's own spread is under the base margin")
        #expect(abs(r.thresholdDB - (r.floorDB + 10)) < 0.01, "and the gate starts from the measured floor at once")
    }

    @Test func anUnevenRoomWidensTheMargin() async throws {
        // A hum that swells by 12 dB twice a second (a fan's beat, traffic).
        var audio = tone(seconds: 3, amplitude: 0.002, frequency: 120)
        for i in audio.indices { audio[i] *= Float(1 + 3 * (0.5 + 0.5 * sin(2 * Double.pi * 2 * Double(i) / 16_000))) }
        let r = try #require(room(await run(makeInput(configuration: measuring), audio)))
        #expect(r.outcome == .measured)
        #expect(r.marginDB > 10 && r.marginDB <= 20)
        #expect(abs(r.marginDB - (r.noiseDB - r.floorDB + 4)) < 0.01)
    }

    @Test func speechWhileMeasuringKeepsTheDefaults() async throws {
        let events = await run(makeInput(configuration: measuring), silence(seconds: 0.6) + tone(seconds: 1.0) + silence(seconds: 1.5))
        let r = try #require(room(events))
        #expect(r.outcome == .speechHeard)
        #expect(r.marginDB == 10 && r.thresholdDB == -55, "\(r)")  // digital silence: the absolute floor
        #expect(events.map(\.kind).firstIndex(of: "room")! < events.map(\.kind).firstIndex(of: "started")!)
    }

    @Test func theInterviewerStartingEarlyEndsTheMeasurement() async throws {
        let input = makeInput(configuration: measuring)
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try await input.start()
        await input.inject(samples: silence(seconds: 0.5))
        await input.waitUntilIdle()
        await input.setInterviewerSpeaking(true)
        await input.inject(samples: silence(seconds: 2))
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        let r = try #require(room(await log.events))
        #expect(r.outcome == .tooShort, "0.25 s measured after the settling time; 0.75 s is the least that counts")
        #expect(r.seconds < 0.75)
    }
}

/// A recogniser that reports a fixed confidence.
actor ConfidentTranscriber: TurnTranscriber {
    let confidence: Float
    init(confidence: Float) { self.confidence = confidence }
    func transcribe(_ samples: [Float]) async throws -> String { "audio \(samples.count)" }
    func recognize(_ samples: [Float]) async throws -> RecognizedTurn {
        RecognizedTurn(text: try await transcribe(samples), confidence: confidence)
    }
    func setVocabulary(_ terms: [String]) async {}
}
