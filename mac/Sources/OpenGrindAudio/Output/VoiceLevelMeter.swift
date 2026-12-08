import Accelerate
import AVFoundation
import Foundation
import Synchronization

/// How loud the interviewer's voice is as it leaves the speaker, for Sam's orb.
///
/// - **Recorded at scheduling, read at playing.** `AudioIO.schedule` hands every buffer over
///   with the player sample time it will play at, and the meter keeps its energy in 5 ms frames
///   on that timeline. Reading looks up the frames at the position the speaker has reached
///   (render position net of output latency, extrapolated by host time between renders), so the
///   level follows what is heard, not when it was synthesised: PocketTTS runs ~5× real time and
///   Kokoro renders a whole sentence at once, so synthesis is up to seconds ahead of the sound.
/// - **Published at 60 Hz off the main thread.** While audio is scheduled, a timer on its own
///   queue turns the envelope into a `Reading` (attack/release smoothing, the lead-in before
///   speech) and stores it; readers take it under a lock. Nothing is sent to the main actor,
///   so the room's views aren't invalidated 60 times a second. The timer stops once playback
///   has ended and the level has fallen away.
/// - **Reads ahead of the speaker** (`lookAhead`, 60 ms): a frame drawn now is on screen ~20 ms
///   later, and the attack smoothing takes ~40 ms to reach half of a step. The audio for both
///   is already scheduled, so the smoothed level's rise lands on the sound instead of after it.
public final class VoiceLevelMeter: Sendable {
    public struct Reading: Sendable, Equatable {
        /// Loudness 0…1 (−42…−12 dBFS over 30 ms), smoothed with a fast attack and slow release.
        public var level: Float
        /// 0…1 over the quarter second before sound that follows silence: the breath before
        /// the interviewer speaks. Falls to 0 once the sound has started.
        public var anticipation: Float
        /// Audio is playing or about to.
        public var playing: Bool

        public init(level: Float = 0, anticipation: Float = 0, playing: Bool = false) {
            self.level = level
            self.anticipation = anticipation
            self.playing = playing
        }

        public static let silent = Reading()
    }

    public struct Tuning: Sendable {
        public var floorDB: Float = -42
        public var ceilingDB: Float = -12
        /// The RMS window, centred on the played position.
        public var window: Double = 0.03
        public var attack: Double = 0.06
        public var release: Double = 0.24
        /// How far ahead a coming sound raises `anticipation`.
        public var leadWindow: Double = 0.25
        public var lookAhead: Double = 0.06
        public var publishInterval: Double = 1.0 / 60
        public init() {}
    }

    /// Played position (player samples, net of output latency) at a host time in seconds; nil
    /// before the first render.
    public typealias PositionSource = @Sendable (_ hostSeconds: Double) -> Double?

    static let frameSeconds = 0.005
    static let capacity = 1 << 14  // 82 s of 5 ms frames: more than a line is ever scheduled ahead

    private struct State {
        var sampleRate: Double
        var frameSamples: Int
        var sums: [Float]
        var tags: [Int64]
        /// The frame after the last one recorded.
        var endFrame: Int64 = 0
        var recorded = false
        var smoothed: Float = 0
        var anticipation: Float = 0
        var lastTick: Double?
        var reading = Reading.silent
        var timer: DispatchSourceTimer?
        var position: PositionSource?
        var ticks = 0
    }

    public let tuning: Tuning
    private let automatic: Bool
    private let state: Mutex<State>
    private static let queue = DispatchQueue(label: "OpenGrind.VoiceLevel", qos: .userInteractive)

    /// - Parameter automaticTicks: false for tests, which call `tick(at:)` themselves.
    public init(sampleRate: Double = 24_000, tuning: Tuning = .init(), automaticTicks: Bool = true) {
        self.tuning = tuning
        automatic = automaticTicks
        let frame = max(1, Int((sampleRate * Self.frameSeconds).rounded()))
        state = Mutex(State(
            sampleRate: sampleRate, frameSamples: frame,
            sums: [Float](repeating: 0, count: Self.capacity), tags: [Int64](repeating: -1, count: Self.capacity)))
    }

    deinit {
        state.withLock { $0.timer?.cancel() }
    }

    /// The latest reading. Cheap: a lock and a copy.
    public var reading: Reading { state.withLock { $0.reading } }

    /// Whether any audio has been recorded since the last reset: false means the voice gave
    /// the meter nothing to measure, and a speaking orb should move without a level.
    public var hasAudio: Bool { state.withLock { $0.recorded } }

    /// Ticks published so far (for measuring the publisher's rate).
    public var tickCount: Int { state.withLock { $0.ticks } }

    /// Set by `AudioIO`: where the speaker is on the player's timeline.
    public func setPositionSource(_ source: PositionSource?) {
        state.withLock { $0.position = source }
    }

    // MARK: Writing

    /// Records `samples` (mono, at the meter's rate) starting at `sampleTime` on the player's
    /// timeline. Called when they are scheduled, from any thread.
    public func record(_ samples: UnsafeBufferPointer<Float>, at sampleTime: Int64) {
        guard samples.count > 0, let base = samples.baseAddress else { return }
        var start = sampleTime
        var offset = 0
        if start < 0 {
            offset = Int(-start)
            start = 0
            guard offset < samples.count else { return }
        }
        state.withLock { s in
            let frameSamples = Int64(s.frameSamples)
            var t = start
            var i = offset
            while i < samples.count {
                let frame = t / frameSamples
                let count = Int(min(Int64(samples.count - i), (frame + 1) * frameSamples - t))
                var energy: Float = 0
                vDSP_svesq(base + i, 1, &energy, vDSP_Length(count))
                let slot = Int(frame % Int64(Self.capacity))
                if s.tags[slot] != frame {
                    s.tags[slot] = frame
                    s.sums[slot] = 0
                }
                s.sums[slot] += energy
                i += count
                t += Int64(count)
            }
            s.endFrame = max(s.endFrame, (t + frameSamples - 1) / frameSamples)
            s.recorded = true
            if automatic, s.timer == nil { s.timer = startTimer() }
        }
    }

    public func record(_ samples: [Float], at sampleTime: Int64) {
        samples.withUnsafeBufferPointer { record($0, at: sampleTime) }
    }

    /// The player's timeline restarted (a stop, a device change): what was recorded will
    /// never play. The level falls away from where it was rather than snapping to zero.
    public func reset() {
        state.withLock { s in
            for index in s.tags.indices { s.tags[index] = -1 }
            s.endFrame = 0
        }
    }

    // MARK: Reading

    /// Advances the smoothing to host time `now` and publishes the result. The timer calls it;
    /// tests call it directly.
    @discardableResult
    public func tick(at now: Double) -> Reading {
        state.withLock { s -> Reading in
            s.ticks += 1
            let dt = s.lastTick.map { min(max(now - $0, 0), 0.1) } ?? tuning.publishInterval
            s.lastTick = now
            var raw: Float = 0
            var anticipationTarget: Float = 0
            // Before the first render nobody knows where the speaker is; what is recorded is
            // still to come.
            var playing = s.endFrame > 0
            if let position = s.position?(now + tuning.lookAhead) {
                raw = Self.level(in: s, at: position, window: tuning.window, tuning: tuning)
                let frame = Int64(floor(position / Double(s.frameSamples)))
                playing = frame < s.endFrame
                if raw < 0.05, playing {
                    // Sound that follows silence within the lead window.
                    let leadFrames = Int64(tuning.leadWindow / Self.frameSeconds)
                    let threshold = Self.meanSquare(forLevel: 0.12, tuning: tuning) * Float(s.frameSamples)
                    var ahead: Int64 = 1
                    while ahead <= leadFrames {
                        let f = frame + ahead
                        let slot = Int(f % Int64(Self.capacity))
                        if f >= 0, s.tags[slot] == f, s.sums[slot] > threshold {
                            anticipationTarget = 1 - Float(ahead) / Float(leadFrames)
                            break
                        }
                        ahead += 1
                    }
                }
            }
            let tau = raw > s.smoothed ? tuning.attack : tuning.release
            s.smoothed += (raw - s.smoothed) * Float(1 - exp(-dt / tau))
            let leadTau = anticipationTarget > s.anticipation ? 0.05 : 0.12
            s.anticipation += (anticipationTarget - s.anticipation) * Float(1 - exp(-dt / leadTau))
            if s.smoothed < 0.01, raw == 0 { s.smoothed = 0 }
            if s.anticipation < 0.01, anticipationTarget == 0 { s.anticipation = 0 }
            s.reading = Reading(level: s.smoothed, anticipation: s.anticipation, playing: playing)
            if !playing, s.smoothed == 0, s.anticipation == 0 {
                s.timer?.cancel()
                s.timer = nil
                s.lastTick = nil
            }
            return s.reading
        }
    }

    /// The unsmoothed level at a played position, for tests and offline rendering.
    public func rawLevel(at position: Double) -> Float {
        state.withLock { Self.level(in: $0, at: position, window: tuning.window, tuning: tuning) }
    }

    private static func level(in s: State, at position: Double, window: Double, tuning: Tuning) -> Float {
        guard position >= 0 else { return 0 }
        let frameSamples = Double(s.frameSamples)
        let count = max(1, Int64((window / frameSeconds).rounded()))
        let last = Int64(floor(position / frameSamples)) + count / 2
        var sum: Float = 0
        for frame in max(0, last - count + 1)...last {
            let slot = Int(frame % Int64(capacity))
            if s.tags[slot] == frame { sum += s.sums[slot] }
        }
        let meanSquare = sum / Float(Double(count) * frameSamples)
        return normalized(meanSquare: meanSquare, tuning: tuning)
    }

    static func normalized(meanSquare: Float, tuning: Tuning) -> Float {
        guard meanSquare > 0 else { return 0 }
        let db = 10 * log10(meanSquare)
        return min(max((db - tuning.floorDB) / (tuning.ceilingDB - tuning.floorDB), 0), 1)
    }

    private static func meanSquare(forLevel level: Float, tuning: Tuning) -> Float {
        pow(10, (tuning.floorDB + level * (tuning.ceilingDB - tuning.floorDB)) / 10)
    }

    private func startTimer() -> DispatchSourceTimer {
        let timer = DispatchSource.makeTimerSource(queue: Self.queue)
        timer.schedule(deadline: .now(), repeating: tuning.publishInterval, leeway: .milliseconds(2))
        timer.setEventHandler { [weak self] in
            self?.tick(at: VoiceLevelMeter.hostSeconds())
        }
        timer.resume()
        return timer
    }

    /// Now on the host clock (`mach_absolute_time`), the timebase of `AVAudioTime` and
    /// `CACurrentMediaTime`.
    public static func hostSeconds() -> Double {
        AVAudioTime.seconds(forHostTime: mach_absolute_time())
    }
}

/// The same envelope for audio that isn't playing: a whole line rendered offline, sampled at
/// video frame times (the orb's clips). Identical smoothing to the live meter, and the same
/// timing: the frame shown at `t` carries the reading published `displayLatency` before it.
public struct VoiceEnvelope: Sendable {
    public let readings: [VoiceLevelMeter.Reading]
    public let frameRate: Double

    /// - Parameter leadingSilence: seconds of silence before the line, so the lead-in shows.
    public init(
        samples: [Float], sampleRate: Double, frameRate: Double, leadingSilence: Double = 0, duration: Double? = nil,
        displayLatency: Double = 0.02, tuning: VoiceLevelMeter.Tuning = .init()
    ) {
        self.frameRate = frameRate
        let meter = VoiceLevelMeter(sampleRate: sampleRate, tuning: tuning, automaticTicks: false)
        let offset = Int64(leadingSilence * sampleRate)
        meter.record(samples, at: offset)
        meter.setPositionSource { time in time * sampleRate }
        let total = duration ?? (leadingSilence + Double(samples.count) / sampleRate + 0.5)
        let frames = Int((total * frameRate).rounded())
        var out: [VoiceLevelMeter.Reading] = []
        out.reserveCapacity(frames)
        // Ticks at the publisher's rate, read at each video frame, as the live orb does.
        var ticks = 0
        var current = VoiceLevelMeter.Reading.silent
        for index in 0..<frames {
            let t = Double(index) / frameRate
            while Double(ticks) * tuning.publishInterval <= t + 1e-9 {
                current = meter.tick(at: Double(ticks) * tuning.publishInterval - displayLatency)
                ticks += 1
            }
            out.append(current)
        }
        readings = out
    }
}
