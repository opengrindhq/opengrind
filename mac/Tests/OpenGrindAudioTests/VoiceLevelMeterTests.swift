import Foundation
import Synchronization
import Testing
@testable import OpenGrindAudio

/// The orb's voice level: recorded when audio is scheduled, read where the speaker is.
@Suite struct VoiceLevelMeterTests {
    static let rate = 24_000.0

    /// 0.5 s of silence, then 0.5 s of a −14 dBFS-RMS tone, then silence, scheduled at 0.
    static func meterWithBurst(start: Double = 0.5, length: Double = 0.5) -> VoiceLevelMeter {
        let meter = VoiceLevelMeter(sampleRate: rate, automaticTicks: false)
        let amplitude = Float(0.2 * 2.0.squareRoot())  // RMS 0.2 ≈ −14 dBFS
        let tone = (0..<Int(length * rate)).map { amplitude * sin(Float($0) * 2 * .pi * 220 / Float(rate)) }
        meter.record(tone, at: Int64(start * rate))
        // The host clock in these tests is the timeline itself: second t is sample t × rate.
        meter.setPositionSource { $0 * rate }
        return meter
    }

    /// Ticks at 60 Hz from `from` to `to`, read as the published level at the played time.
    static func run(_ meter: VoiceLevelMeter, from: Double, to: Double) -> [(time: Double, reading: VoiceLevelMeter.Reading)] {
        var out: [(Double, VoiceLevelMeter.Reading)] = []
        var index = 0
        while from + Double(index) / 60 <= to + 1e-9 {
            let t = from + Double(index) / 60
            out.append((t, meter.tick(at: t - meter.tuning.lookAhead)))
            index += 1
        }
        return out
    }

    @Test func theLevelFollowsTheAudioAtThePlayedPositionNotWhenItWasScheduled() {
        let meter = Self.meterWithBurst()
        // Everything was recorded at once, before any of it played: what matters is where the
        // speaker is.
        #expect(meter.rawLevel(at: 0.45 * Self.rate) == 0)
        #expect(meter.rawLevel(at: 0.5 * Self.rate) > 0.5, "the window is centred on the position")
        #expect(meter.rawLevel(at: 0.6 * Self.rate) > 0.9)
        #expect(meter.rawLevel(at: 1.1 * Self.rate) == 0)

        let trace = Self.run(meter, from: 0, to: 1.6)
        func level(at time: Double) -> Float { trace.min { abs($0.time - time) < abs($1.time - time) }!.reading.level }
        #expect(level(at: 0.45) == 0, "silent before the sound")
        // Attack 60 ms: two-thirds of the way within about one time constant.
        #expect(level(at: 0.5 + 0.1) > 0.7)
        #expect(level(at: 0.95) > 0.9)
        // Release 240 ms: still visible a little after the sound ends, gone within a second.
        let tail = level(at: 1.0 + 0.12)
        #expect(tail > 0.3 && tail < 0.8, "\(tail)")
        #expect(level(at: 1.6) < 0.1)
    }

    /// The level is published `lookAhead` early and shown ~20 ms after publishing: the smoothed
    /// rise should reach half its height on screen when the sound starts, not ~60 ms after.
    @Test func theSmoothedRiseLandsOnTheSoundOnScreen() {
        let meter = Self.meterWithBurst()
        let display = 0.02
        var halfway: Double?
        var index = 0
        while halfway == nil, index < 120 {
            let published = Double(index) / 120
            if meter.tick(at: published).level >= 0.93 / 2 { halfway = published + display }
            index += 1
        }
        let onScreen = try! #require(halfway)
        #expect(abs(onScreen - 0.5) < 0.025, "half-rise on screen at \(onScreen) s for a sound at 0.5 s")
    }

    @Test func theLevelIsSmoothNotJittery() {
        let meter = Self.meterWithBurst()
        let trace = Self.run(meter, from: 0, to: 1.6).map(\.reading.level)
        let steps = zip(trace, trace.dropFirst()).map { abs($1 - $0) }
        // At 60 Hz, a 60 ms attack moves at most ~1 − e^(−16.7/60) ≈ 0.24 of the way per tick.
        #expect(steps.max()! < 0.3)
    }

    @Test func aLeadInRisesBeforeSoundThatFollowsSilenceAndHandsOverToTheLevel() {
        let meter = Self.meterWithBurst()
        let trace = Self.run(meter, from: 0, to: 1.0)
        func reading(at time: Double) -> VoiceLevelMeter.Reading { trace.min { abs($0.time - time) < abs($1.time - time) }!.reading }
        #expect(reading(at: 0.2).anticipation == 0, "nothing coming within the lead window")
        #expect(reading(at: 0.48).anticipation > 0.5, "the breath before the first sound")
        #expect(reading(at: 0.48).level == 0)
        #expect(reading(at: 0.9).anticipation < 0.05, "once speaking, the level takes over")
        #expect(reading(at: 0.3).playing, "audio is still to come")
    }

    @Test func aRestartedTimelineForgetsWhatWasScheduled() {
        let meter = Self.meterWithBurst()
        #expect(meter.rawLevel(at: 0.6 * Self.rate) > 0.9)
        meter.reset()
        #expect(meter.rawLevel(at: 0.6 * Self.rate) == 0)
        #expect(!meter.tick(at: 0.6).playing)
    }

    @Test func theLevelMapsDecibelsOntoZeroToOne() {
        let tuning = VoiceLevelMeter.Tuning()
        func level(_ db: Float) -> Float { VoiceLevelMeter.normalized(meanSquare: pow(10, db / 10), tuning: tuning) }
        #expect(level(-60) == 0)
        #expect(abs(level(-27) - 0.5) < 0.01)
        #expect(level(-6) == 1)
    }

    /// The real thing on its own timer: about 60 readings a second while there is audio, then
    /// it stops by itself.
    @Test(.timeLimit(.minutes(10)))
    func thePublisherRunsAtSixtyHertzWhileThereIsAudioAndThenStops() async throws {
        let meter = VoiceLevelMeter(sampleRate: Self.rate)
        let origin = VoiceLevelMeter.hostSeconds()
        meter.setPositionSource { ($0 - origin) * Self.rate }
        let tone = (0..<Int(0.5 * Self.rate)).map { 0.3 * sin(Float($0) * 2 * .pi * 220 / Float(Self.rate)) }
        meter.record(tone, at: Int64(0.1 * Self.rate))
        try await Task.sleep(for: .milliseconds(400))  // waits: the meter's rate on its real timer, judged only as a budget
        let midway = meter.tickCount
        withinBudget(midway >= 18 && midway <= 30, "\(midway) ticks in 0.4 s")
        #expect(meter.reading.level > 0.5)
        // 0.6 s of audio, then the release: the meter falls silent by itself.
        try await eventually("the meter fell silent") { meter.reading == .silent }
        let settled = meter.tickCount
        try await Task.sleep(for: .milliseconds(300))  // quiet: the timer stopped once the level fell away
        #expect(meter.tickCount == settled, "the timer stopped once the level fell away")
        #expect(meter.reading == .silent)
    }

    /// Through `AudioIO` on the offline engine: the position comes from the player's own
    /// render position, so the level rises when the rendered output reaches the sound.
    @Test(.timeLimit(.minutes(10)))
    func audioIOReportsTheLevelWhereThePlayerHasRendered() throws {
        let audio = AudioIO(mode: .offline(sampleRate: 48_000))
        try audio.start()
        let tone = (0..<Int(0.3 * Self.rate)).map { 0.3 * sin(Float($0) * 2 * .pi * 220 / Float(Self.rate)) }
        audio.schedule(tone, at: Int64(0.2 * Self.rate))
        _ = try audio.renderOffline(frames: Int(0.1 * 48_000))
        let before = try #require(audio.playedSampleTime(atHostSeconds: VoiceLevelMeter.hostSeconds()))
        #expect(audio.outputLevel.rawLevel(at: before) == 0)
        _ = try audio.renderOffline(frames: Int(0.25 * 48_000))
        let during = try #require(audio.playedSampleTime(atHostSeconds: VoiceLevelMeter.hostSeconds()))
        #expect(during > 0.2 * Self.rate && during < 0.5 * Self.rate, "\(during)")
        #expect(audio.outputLevel.rawLevel(at: during) > 0.8)
        // A stop restarts the timeline: nothing scheduled before it counts.
        audio.stop()
        #expect(audio.outputLevel.rawLevel(at: during) == 0)
    }

    @Test func anOfflineEnvelopeMatchesTheLiveSmoothing() {
        let tone = (0..<Int(0.5 * Self.rate)).map { Float(0.2 * 2.0.squareRoot()) * sin(Float($0) * 2 * .pi * 220 / Float(Self.rate)) }
        let envelope = VoiceEnvelope(samples: tone, sampleRate: Self.rate, frameRate: 60, leadingSilence: 0.5, duration: 1.6)
        let meter = Self.meterWithBurst()
        let live = (0..<96).map { (time: Double($0) / 60, reading: meter.tick(at: Double($0) / 60 - 0.02)) }
        #expect(envelope.readings.count == live.count)
        for (offline, online) in zip(envelope.readings, live.map(\.reading)) {
            #expect(abs(offline.level - online.level) < 0.02)
        }
    }
}
