import Foundation

/// Tunables for `VoiceActivityTracker`. Times are in seconds; the tracker converts them to samples.
public struct VoiceActivityConfiguration: Sendable, Equatable {
    /// Energy frame length. 20 ms is short enough for a fast onset and long enough for a stable RMS.
    public var frameSeconds = 0.02
    /// Consecutive loud frames that open an onset candidate (60 ms).
    public var onsetFrames = 3
    /// Loud frames in a row needed for a run to count as speech inside a turn. Keyboard clicks are
    /// one or two 20 ms frames, words are longer, so typing alone never keeps a turn "speaking".
    public var evidenceFrames = 3
    /// A frame is loud when it is this far above the tracked noise floor…
    public var marginDB: Float = 10
    /// …and above this absolute level (dBFS RMS). VPIO's noise suppressor can push the floor to
    /// digital silence, where a pure relative margin would call anything speech.
    public var absoluteFloorDB: Float = -55
    /// Noise floor = minimum frame energy over this window, rising by at most `floorRiseDBPerSecond`.
    public var noiseFloorWindowSeconds = 5.0
    public var floorRiseDBPerSecond: Float = 3
    /// Silero probability that confirms speech.
    public var speechThreshold: Float = 0.5
    /// Silero probability that confirms speech on its own, without an energy onset (quiet speakers).
    public var vadOnlyThreshold: Float = 0.85
    /// Silero probability below which a window counts as silence.
    public var silenceThreshold: Float = 0.3
    /// Energy silence that ends a stretch of speech (`paused`).
    public var minPauseSeconds = 0.2
    /// Silero silence that ends speech when the energy gate keeps firing (typing, a fan, music).
    public var vadPauseSeconds = 0.6
    /// An onset candidate Silero hasn't confirmed by then is dropped.
    public var onsetTimeoutSeconds = 0.6

    /// While the interviewer talks, residual echo looks like speech; these raise the bar.
    public var interviewerExtraMarginDB: Float = 8
    public var interviewerSpeechThreshold: Float = 0.85
    public var interviewerOnsetFrames = 5

    public init() {}
}

/// Decides when the candidate starts speaking, pauses and resumes, from two signals:
/// an energy gate on 20 ms frames (fast, precise timing, fooled by noise) and Silero VAD
/// probabilities on 256 ms windows (robust, but coarse and slow to let go).
///
/// - Onsets come from the energy gate and must be confirmed by a Silero window that overlaps
///   them, so a cough or a keyboard burst doesn't start a turn but the reported start time is
///   the energy onset, not the (later) window edge.
/// - Pauses come from the energy gate (`minPauseSeconds` of quiet). Silero can't do this quickly:
///   measured on FluidAudio's 256 ms model, a window whose first 80 ms is speech still scores
///   1.0, so Silero only "lets go" 256–320 ms after the last word (with four interleaved streams).
///   Silero ends speech on its own only when energy never drops (typing, steady noise).
///
/// Pure value-type logic over sample indices, so it is unit-tested with synthetic inputs.
public struct VoiceActivityTracker: Sendable {
    public enum Transition: Sendable, Equatable {
        case speechStarted(sample: Int)
        case paused(sample: Int)
        case resumed(sample: Int)
    }

    public enum State: Sendable, Equatable {
        /// No speech since the turn was committed (or ever).
        case idle
        case speaking
        /// Speech stopped inside the current turn.
        case paused
    }

    public private(set) var state: State = .idle
    /// Latest frame energy and the tracked noise floor, for the level meter and diagnostics.
    public private(set) var lastEnergyDB: Float = -100
    public private(set) var noiseFloorDB: Float = -60
    public var interviewerSpeaking = false

    private var config: VoiceActivityConfiguration
    private let sampleRate: Int
    private let frameSamples: Int

    private var runLength = 0
    private var runStart = 0
    private var pendingOnset: Int?
    /// End of the last loud run long enough to be speech (tracked in every state).
    private var lastLoudEnd = Int.min / 2
    /// Start of the current stretch of speech.
    private var speakingSince = 0
    /// Whether the energy gate has seen this stretch of speech. Speech confirmed by Silero alone
    /// (too quiet for the gate) is ended by Silero, or it would flap between paused and resumed.
    private var energyTracked = false
    /// Where the last stretch of speech ended (the last `paused` sample); confirmation windows must
    /// start after it, or the tail of the previous speech would "confirm" anything.
    private var lastSpeechEnd = Int.min / 2
    /// Start of the current run of silent Silero windows while speaking.
    private var vadSilenceStart: Int?
    /// Estimated start of a run of high Silero windows with no energy onset (quiet speech).
    private var vadOnlyRunStart: Int?
    private var floorHistory: [Float]
    private var floorIndex = 0
    private var smoothedFloor: Float = -60

    public init(configuration: VoiceActivityConfiguration = .init(), sampleRate: Int = 16_000) {
        config = configuration
        self.sampleRate = sampleRate
        frameSamples = Int((configuration.frameSeconds * Double(sampleRate)).rounded())
        let frames = max(1, Int(configuration.noiseFloorWindowSeconds / configuration.frameSeconds))
        floorHistory = [Float](repeating: -60, count: frames)
    }

    /// Samples per energy frame.
    public var frameLength: Int { frameSamples }

    /// The margin above the floor a frame needs to be loud (outside the interviewer's lines).
    public var marginDB: Float { config.marginDB }
    /// The level a frame must exceed to be loud, now.
    public var thresholdDB: Float { max(noiseFloorDB + margin, config.absoluteFloorDB) }
    /// The speech threshold Silero windows are held to, now.
    public var currentSpeechThreshold: Float { speechThreshold }

    /// Starts the floor at a measured room level instead of the default −60 dBFS, and sets the
    /// margin (the room measurement, docs/mac/modules/audio.md § Measuring the room). Without it a
    /// noisy room is "loud" for the first seconds, until the floor has climbed at 3 dB/s.
    public mutating func calibrate(floorDB: Float, marginDB: Float) {
        for i in floorHistory.indices { floorHistory[i] = floorDB }
        smoothedFloor = floorDB
        noiseFloorDB = floorDB
        config.marginDB = marginDB
    }

    /// The interviewer's tail is over: back to the candidate's thresholds, and an onset seen
    /// during the tail is forgotten unless its sound is still going (a candidate who started
    /// right on the line's last word is still loud and is picked up again on the next frame;
    /// an echo has ended).
    public mutating func endInterviewerTail() {
        interviewerSpeaking = false
        if runLength == 0 { pendingOnset = nil }
        vadOnlyRunStart = nil
    }

    /// Ends speech in progress at `sample` (push-to-talk released); nil when not speaking.
    public mutating func forcePause(at sample: Int) -> Transition? {
        guard state == .speaking else { return nil }
        return pause(at: max(sample, speakingSince + frameSamples))
    }

    private func samples(_ seconds: Double) -> Int { Int((seconds * Double(sampleRate)).rounded()) }
    private var onsetFrames: Int { interviewerSpeaking ? config.interviewerOnsetFrames : config.onsetFrames }
    private var speechThreshold: Float { interviewerSpeaking ? config.interviewerSpeechThreshold : config.speechThreshold }
    private var margin: Float { config.marginDB + (interviewerSpeaking ? config.interviewerExtraMarginDB : 0) }

    /// Starts a new turn: the next confirmed speech is `speechStarted`. Ongoing speech carries on
    /// as the new turn's opening (the caller reports `speechStarted` for it).
    public mutating func commitTurn() {
        if state == .paused { state = .idle }
        pendingOnset = nil
        vadOnlyRunStart = nil
    }

    /// One energy frame: RMS dBFS over `frameLength` samples ending at `endSample`.
    public mutating func ingestFrame(energyDB: Float, endSample: Int) -> [Transition] {
        lastEnergyDB = energyDB
        updateNoiseFloor(energyDB)
        let threshold = max(noiseFloorDB + margin, config.absoluteFloorDB)
        if energyDB > threshold {
            if runLength == 0 { runStart = endSample - frameSamples }
            runLength += 1
        } else {
            runLength = 0
        }
        if runLength >= config.evidenceFrames { lastLoudEnd = endSample }

        switch state {
        case .idle, .paused:
            if let onset = pendingOnset, endSample - onset > samples(config.onsetTimeoutSeconds) {
                pendingOnset = nil
            }
            if pendingOnset == nil, runLength >= onsetFrames, runStart > lastSpeechEnd {
                pendingOnset = runStart
            }
            return []
        case .speaking:
            if lastLoudEnd > speakingSince { energyTracked = true }
            guard energyTracked else { return [] }
            let evidence = max(lastLoudEnd, speakingSince + frameSamples)
            if endSample - evidence >= samples(config.minPauseSeconds) {
                return [pause(at: evidence)]
            }
            return []
        }
    }

    /// One Silero window covering `[startSample, endSample)`.
    public mutating func ingestVAD(probability: Float, startSample: Int, endSample: Int) -> [Transition] {
        switch state {
        case .idle, .paused:
            // Only windows that begin after the last speech ended can vouch for new speech.
            guard startSample >= lastSpeechEnd - frameSamples else { return [] }
            if let onset = pendingOnset {
                if probability >= speechThreshold, endSample > onset + 2 * frameSamples {
                    return [start(at: onset, energyTracked: true)]
                }
                return []
            }
            guard probability >= max(speechThreshold, config.vadOnlyThreshold) else {
                vadOnlyRunStart = nil
                return []
            }
            // Quiet speech the energy gate missed: two high windows in a row confirm it. The model
            // scores a window high once ~70 ms of it is speech, so speech began about that long
            // before the first high window ended.
            if let first = vadOnlyRunStart {
                return [start(at: max(first, lastSpeechEnd), energyTracked: false)]
            }
            vadOnlyRunStart = max(startSample, endSample - samples(0.07))
            return []
        case .speaking:
            // Silero never extends speech: it lags the end of speech by a whole window, and the
            // energy gate already timed the pause. It only ends speech the gate can't see end.
            if probability >= config.silenceThreshold {
                vadSilenceStart = nil
                return []
            }
            if vadSilenceStart == nil { vadSilenceStart = max(startSample, speakingSince) }
            if let silence = vadSilenceStart, endSample - silence >= samples(config.vadPauseSeconds) {
                return [pause(at: silence)]
            }
            return []
        }
    }

    private mutating func start(at sample: Int, energyTracked tracked: Bool) -> Transition {
        let transition: Transition = state == .idle ? .speechStarted(sample: sample) : .resumed(sample: sample)
        state = .speaking
        speakingSince = sample
        energyTracked = tracked
        pendingOnset = nil
        vadOnlyRunStart = nil
        vadSilenceStart = nil
        return transition
    }

    private mutating func pause(at sample: Int) -> Transition {
        state = .paused
        lastSpeechEnd = sample
        pendingOnset = nil
        vadSilenceStart = nil
        vadOnlyRunStart = nil
        return .paused(sample: sample)
    }

    private mutating func updateNoiseFloor(_ energy: Float) {
        floorHistory[floorIndex] = energy
        floorIndex = (floorIndex + 1) % floorHistory.count
        let minimum = floorHistory.min() ?? energy
        let maxRise = config.floorRiseDBPerSecond * Float(config.frameSeconds)
        smoothedFloor = minimum < smoothedFloor ? minimum : min(minimum, smoothedFloor + maxRise)
        noiseFloorDB = smoothedFloor
    }
}

extension VoiceActivityTracker {
    /// RMS level in dBFS of `count` samples starting at `pointer`.
    static func energyDB(_ pointer: UnsafePointer<Float>, count: Int) -> Float {
        guard count > 0 else { return -100 }
        var sum: Float = 0
        for i in 0..<count { sum += pointer[i] * pointer[i] }
        return 10 * log10(sum / Float(count) + 1e-10)
    }
}
