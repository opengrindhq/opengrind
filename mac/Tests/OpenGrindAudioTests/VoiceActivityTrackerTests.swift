import Foundation
import Testing
@testable import OpenGrindAudio

/// Drives the tracker with a synthetic timeline: per-frame energies plus Silero-like windows that
/// score high when at least ~70 ms of them is "voice" (the behaviour measured on the real model).
private struct Timeline {
    var energy: [Float] = []          // one value per 20 ms frame
    var voiced: [Bool] = []           // what Silero would hear, per frame
    let frame = 320
    let window = 4096
    let hop = 1024                    // 4 interleaved Silero streams

    mutating func add(seconds: Double, energyDB: Float, voiced isVoiced: Bool) {
        let n = Int((seconds / 0.02).rounded())
        energy += Array(repeating: energyDB, count: n)
        voiced += Array(repeating: isVoiced, count: n)
    }

    /// Single loud frames (keyboard clicks) every `period` seconds.
    mutating func addClicks(seconds: Double, period: Double, clickFrames: Int = 1, background: Float = -70) {
        let n = Int((seconds / 0.02).rounded())
        let every = Int((period / 0.02).rounded())
        for i in 0..<n {
            energy.append(i % every < clickFrames ? -20 : background)
            voiced.append(false)
        }
    }

    func vadProbability(start: Int, end: Int) -> Float {
        let first = max(0, start / frame), last = min(voiced.count, end / frame)
        guard first < last else { return 0.1 }
        let voicedFrames = voiced[first..<last].filter { $0 }.count
        return voicedFrames * frame >= 1120 ? 1.0 : 0.1
    }

    /// Runs everything in sample order and returns transitions with the sample at which each was emitted.
    func run(_ tracker: inout VoiceActivityTracker, interviewerSpeaking: Bool = false) -> [(VoiceActivityTracker.Transition, emittedAt: Int)] {
        tracker.interviewerSpeaking = interviewerSpeaking
        var out: [(VoiceActivityTracker.Transition, Int)] = []
        let total = energy.count * frame
        var nextWindowEnd = window
        for f in 0..<energy.count {
            let end = (f + 1) * frame
            for t in tracker.ingestFrame(energyDB: energy[f], endSample: end) { out.append((t, end)) }
            while nextWindowEnd <= end && nextWindowEnd <= total {
                let p = vadProbability(start: nextWindowEnd - window, end: nextWindowEnd)
                for t in tracker.ingestVAD(probability: p, startSample: nextWindowEnd - window, endSample: nextWindowEnd) {
                    out.append((t, nextWindowEnd))
                }
                nextWindowEnd += hop
            }
        }
        return out
    }
}

private func seconds(_ sample: Int) -> Double { Double(sample) / 16_000 }

@Suite struct VoiceActivityTrackerTests {
    @Test func speechIsConfirmedQuicklyAndTimedByTheEnergyGate() {
        var timeline = Timeline()
        timeline.add(seconds: 1.0, energyDB: -70, voiced: false)
        timeline.add(seconds: 1.5, energyDB: -25, voiced: true)
        timeline.add(seconds: 1.0, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        let events = timeline.run(&tracker)

        #expect(events.count == 2)
        guard events.count == 2 else { return }
        #expect(events[0].0 == .speechStarted(sample: 16_000))
        // Confirmed by the first window holding ≥70 ms of speech: within 70 ms + one 64 ms hop.
        #expect(seconds(events[0].emittedAt) - 1.0 <= 0.07 + 0.064 + 1e-9)
        #expect(events[1].0 == .paused(sample: 40_000))
        // Emitted after exactly minPause (200 ms) of quiet, not after Silero lets go (~300 ms).
        #expect(abs(seconds(events[1].emittedAt) - 2.7) < 0.021)
    }

    @Test func keyboardClicksNeverStartSpeech() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.addClicks(seconds: 3, period: 0.12)
        timeline.addClicks(seconds: 2, period: 0.1, clickFrames: 3)  // even slow, heavy keys
        var tracker = VoiceActivityTracker()
        #expect(timeline.run(&tracker).isEmpty)
        #expect(tracker.state == .idle)
    }

    @Test func aNoiseBurstSileroRejectsIsDropped() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.add(seconds: 0.3, energyDB: -20, voiced: false)  // door slam, chair scrape
        timeline.add(seconds: 1.0, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        #expect(timeline.run(&tracker).isEmpty)
    }

    @Test func speechAfterAPauseResumesTheTurn() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.add(seconds: 1.0, energyDB: -25, voiced: true)
        timeline.add(seconds: 0.4, energyDB: -70, voiced: false)
        timeline.add(seconds: 0.8, energyDB: -25, voiced: true)
        timeline.add(seconds: 0.6, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        let kinds = timeline.run(&tracker).map(\.0)
        #expect(kinds == [
            .speechStarted(sample: 8_000), .paused(sample: 24_000),
            .resumed(sample: 30_400), .paused(sample: 43_200),
        ])
    }

    @Test func aBreathShorterThanTheMinimumPauseIsNotAPause() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.add(seconds: 0.8, energyDB: -25, voiced: true)
        timeline.add(seconds: 0.14, energyDB: -70, voiced: true)
        timeline.add(seconds: 0.8, energyDB: -25, voiced: true)
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        #expect(timeline.run(&tracker).map(\.0) == [.speechStarted(sample: 8_000), .paused(sample: 35_840)])
    }

    @Test func typingAfterSpeechEndsTheTurnThroughSilero() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.add(seconds: 1.0, energyDB: -25, voiced: true)
        // Clicks long enough to look like speech evidence to the energy gate.
        timeline.addClicks(seconds: 2, period: 0.1, clickFrames: 3)
        var tracker = VoiceActivityTracker()
        let events = timeline.run(&tracker)
        #expect(events.count == 2)
        guard events.count == 2, case .paused(let sample) = events[1].0 else { return }
        // Silero's first silent window starts near the end of speech: it may still hold the last
        // few tens of milliseconds of it (the model needs ~70 ms of voice to score high).
        #expect(seconds(sample) >= 1.5 - 0.07 && seconds(sample) <= 1.5 + 0.064)
        #expect(seconds(events[1].emittedAt) <= 1.5 + 0.064 + 0.6 + 0.064)
    }

    @Test func quietSpeechBelowTheEnergyGateIsCaughtBySilero() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.add(seconds: 1.5, energyDB: -60, voiced: true)  // below the -55 dBFS absolute floor
        timeline.add(seconds: 1.5, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        let events = timeline.run(&tracker)
        #expect(events.count == 2)
        guard events.count == 2, case .speechStarted(let start) = events[0].0, case .paused(let end) = events[1].0 else { return }
        #expect(abs(seconds(start) - 0.5) < 0.1)
        #expect(abs(seconds(end) - 2.0) < 0.1)
    }

    @Test func echoLevelSpeechIsIgnoredWhileTheInterviewerTalks() {
        var timeline = Timeline()
        timeline.add(seconds: 5.0, energyDB: -62, voiced: false)  // establish the floor
        timeline.add(seconds: 1.0, energyDB: -46, voiced: false)  // residual echo: 16 dB up, Silero unsure
        timeline.add(seconds: 1.0, energyDB: -62, voiced: false)
        var quiet = VoiceActivityTracker()
        #expect(timeline.run(&quiet, interviewerSpeaking: true).isEmpty)

        // Real speech over the interviewer still gets through.
        var barge = Timeline()
        barge.add(seconds: 5.0, energyDB: -62, voiced: false)
        barge.add(seconds: 1.0, energyDB: -25, voiced: true)
        barge.add(seconds: 0.5, energyDB: -62, voiced: false)
        var tracker = VoiceActivityTracker()
        let events = barge.run(&tracker, interviewerSpeaking: true)
        #expect(events.first?.0 == .speechStarted(sample: 80_000))
    }

    @Test func steadyNoiseRaisesTheFloorButNotTheTurn() {
        var timeline = Timeline()
        timeline.add(seconds: 1.0, energyDB: -70, voiced: false)
        // A fan comes on. The floor follows after the 5 s minimum window and a 3 dB/s rise; until
        // then the noise reads as loud, but Silero never confirms it.
        timeline.add(seconds: 16.0, energyDB: -40, voiced: false)
        timeline.add(seconds: 1.0, energyDB: -20, voiced: true)
        timeline.add(seconds: 1.0, energyDB: -40, voiced: false)
        var tracker = VoiceActivityTracker()
        let events = timeline.run(&tracker)
        #expect(tracker.noiseFloorDB > -42 && tracker.noiseFloorDB <= -40)
        #expect(events.map(\.0) == [.speechStarted(sample: 17 * 16_000), .paused(sample: 18 * 16_000)])
    }

    @Test func afterCommitTheNextSpeechStartsANewTurn() {
        var first = Timeline()
        first.add(seconds: 0.5, energyDB: -70, voiced: false)
        first.add(seconds: 0.5, energyDB: -25, voiced: true)
        first.add(seconds: 0.5, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        _ = first.run(&tracker)
        #expect(tracker.state == .paused)
        tracker.commitTurn()
        #expect(tracker.state == .idle)

        // Continue the same timeline: more speech after the commit is a new turn.
        var both = first
        both.add(seconds: 0.5, energyDB: -25, voiced: true)
        both.add(seconds: 0.5, energyDB: -70, voiced: false)
        var replay = VoiceActivityTracker()
        var sawCommit = false
        var kinds: [VoiceActivityTracker.Transition] = []
        // Replay with a commit right after the first pause.
        let frame = 320
        var nextWindowEnd = 4096
        for f in 0..<both.energy.count {
            let end = (f + 1) * frame
            kinds += replay.ingestFrame(energyDB: both.energy[f], endSample: end)
            while nextWindowEnd <= end {
                kinds += replay.ingestVAD(probability: both.vadProbability(start: nextWindowEnd - 4096, end: nextWindowEnd), startSample: nextWindowEnd - 4096, endSample: nextWindowEnd)
                nextWindowEnd += 1024
            }
            if !sawCommit, replay.state == .paused { replay.commitTurn(); sawCommit = true }
        }
        #expect(kinds == [.speechStarted(sample: 8_000), .paused(sample: 16_000), .speechStarted(sample: 24_000), .paused(sample: 32_000)])
    }

    @Test func theTailOfThePreviousSpeechCannotConfirmANoise() {
        var timeline = Timeline()
        timeline.add(seconds: 0.5, energyDB: -70, voiced: false)
        timeline.add(seconds: 1.0, energyDB: -25, voiced: true)
        timeline.add(seconds: 0.24, energyDB: -70, voiced: false)
        timeline.add(seconds: 0.08, energyDB: -20, voiced: false)  // a bump right after the pause
        timeline.add(seconds: 1.0, energyDB: -70, voiced: false)
        var tracker = VoiceActivityTracker()
        #expect(timeline.run(&tracker).map(\.0) == [.speechStarted(sample: 8_000), .paused(sample: 24_000)])
    }
}
