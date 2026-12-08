import Foundation

/// A reference recording for cloning a voice: checked, cut and levelled the same way whether it
/// was recorded in the app or uploaded, then saved as the 24 kHz mono WAV PocketTTS clones from.
///
/// **Ten seconds at most.** PocketTTS's Mimi encoder (`mimi_encoderv2`) has a fixed input of
/// 240,000 samples, 10 s at 24 kHz: shorter audio is zero-padded and longer audio silently
/// truncated, though FluidAudio's docs say 1–30 s. So a longer upload is cut to a 10 s window
/// the user chooses rather than always its first 10 s, which may be an intro or music.
public enum VoiceClip {
    /// What PocketTTS clones from.
    public static let sampleRate = 24_000.0
    /// The encoder's whole input (`PocketTtsVoiceCloner.maxDurationSeconds`).
    public static let maximumSeconds = 10.0
    /// FluidAudio accepts 1 s; under ~3 s of speech there is too little voice to copy.
    public static let minimumSeconds = 3.0

    /// Why a clip can't be cloned from.
    public enum Problem: Error, Equatable, Sendable, LocalizedError {
        /// Speech spans only `seconds`.
        case tooShort(seconds: Double)
        /// Nothing above the noise floor, or less than half a second of it.
        case silent
        /// Speech, but far too quiet to carry a voice.
        case tooQuiet

        public var errorDescription: String? {
            switch self {
            case .tooShort(let seconds):
                String(format: "Only %.1f s of speech. Clone from at least 3 seconds; 5 to 10 is best.", seconds)
            case .silent:
                "There's no speech in it, only silence or very faint noise."
            case .tooQuiet:
                "It's too quiet. Speak closer to the microphone, or raise its input level in System Settings → Sound."
            }
        }
    }

    /// Levels in 20 ms frames.
    public struct Analysis: Sendable, Equatable {
        public var duration: Double
        /// Time in frames loud enough to be speech.
        public var speechSeconds: Double
        /// The 95th-percentile frame level in dBFS: how loud the speech is, ignoring pauses.
        public var loudness: Double
        /// From the first speech frame's start to the last one's end; nil if none.
        public var speech: ClosedRange<Double>?
    }

    static let frameSeconds = 0.02
    /// A 20 ms frame above −45 dBFS RMS counts as speech: a quiet room sits around −60, normal
    /// speech a hand's width from a laptop's microphone at −30 to −15.
    static let speechThreshold = -45.0
    static let silentLoudness = -55.0
    static let quietLoudness = -38.0
    /// Kept around the speech when silence is trimmed off the ends.
    static let edgePadding = 0.15
    /// Peaks are raised to −1 dBFS, by at most 20 dB, never lowered.
    static let targetPeak: Float = 0.89
    static let maximumGain: Float = 10

    public static func analyze(_ samples: [Float], sampleRate: Double = sampleRate) -> Analysis {
        let duration = Double(samples.count) / sampleRate
        let frame = max(1, Int(sampleRate * frameSeconds))
        var levels: [Double] = []
        levels.reserveCapacity(samples.count / frame + 1)
        var firstSpeech: Int?
        var lastSpeech: Int?
        var speechFrames = 0
        var start = 0
        samples.withUnsafeBufferPointer { buffer in
            while start < buffer.count {
                let end = min(start + frame, buffer.count)
                var sum: Float = 0
                for i in start..<end { sum += buffer[i] * buffer[i] }
                let rms = (sum / Float(end - start)).squareRoot()
                let db = 20 * log10(Double(max(rms, 1e-7)))
                if db > speechThreshold {
                    speechFrames += 1
                    if firstSpeech == nil { firstSpeech = levels.count }
                    lastSpeech = levels.count
                }
                levels.append(db)
                start = end
            }
        }
        let sorted = levels.sorted()
        let loudness = sorted.isEmpty ? -140 : sorted[min(sorted.count - 1, Int(Double(sorted.count) * 0.95))]
        var speech: ClosedRange<Double>?
        if let firstSpeech, let lastSpeech {
            speech = Double(firstSpeech) * frameSeconds...min(duration, Double(lastSpeech + 1) * frameSeconds)
        }
        return Analysis(duration: duration, speechSeconds: Double(speechFrames) * frameSeconds, loudness: loudness, speech: speech)
    }

    /// Silent first, then too quiet, then too short: the most useful thing to fix first.
    public static func problem(with analysis: Analysis) -> Problem? {
        guard let speech = analysis.speech, analysis.speechSeconds >= 0.5, analysis.loudness > silentLoudness else { return .silent }
        if analysis.loudness < quietLoudness { return .tooQuiet }
        let span = speech.upperBound - speech.lowerBound
        if span < minimumSeconds { return .tooShort(seconds: span) }
        return nil
    }

    public static func problem(in samples: [Float], sampleRate: Double = sampleRate) -> Problem? {
        problem(with: analyze(samples, sampleRate: sampleRate))
    }

    /// The latest start a 10 s window can have in a clip of `duration` seconds.
    public static func latestStart(duration: Double) -> Double {
        max(0, duration - maximumSeconds)
    }

    /// The part of a clip of `duration` seconds the encoder will hear when it starts at `start`
    /// (clamped into the clip).
    public static func window(start: Double, duration: Double) -> ClosedRange<Double> {
        let from = min(max(0, start), latestStart(duration: duration))
        return from...min(duration, from + maximumSeconds)
    }

    /// `samples[window]` for a window in seconds.
    public static func cut(_ samples: [Float], to window: ClosedRange<Double>, sampleRate: Double = sampleRate) -> [Float] {
        let from = min(samples.count, max(0, Int((window.lowerBound * sampleRate).rounded())))
        let to = min(samples.count, max(from, Int((window.upperBound * sampleRate).rounded())))
        return Array(samples[from..<to])
    }

    /// What is cloned from: the 10 s window at `start`, resampled to 24 kHz, silence trimmed
    /// off both ends (a recording starts with the click of the button), quiet speech raised to
    /// a normal level.
    ///
    /// - Throws: `Problem` when the window has too little usable speech.
    public static func prepare(_ samples: [Float], sampleRate inputRate: Double = sampleRate, start: Double = 0) throws -> [Float] {
        let audio = StreamingResampler.resample(samples, from: inputRate, to: sampleRate)
        let duration = Double(audio.count) / sampleRate
        let windowed = cut(audio, to: window(start: start, duration: duration))
        let analysis = analyze(windowed)
        if let problem = problem(with: analysis) { throw problem }
        guard let speech = analysis.speech else { throw Problem.silent }
        let trimmed = cut(windowed, to: max(0, speech.lowerBound - edgePadding)...min(analysis.duration, speech.upperBound + edgePadding))
        return normalized(trimmed)
    }

    /// Raised so the loudest sample sits at −1 dBFS, by at most 20 dB; never lowered.
    static func normalized(_ samples: [Float]) -> [Float] {
        let peak = samples.reduce(Float(0)) { max($0, abs($1)) }
        guard peak > 0 else { return samples }
        let gain = min(maximumGain, targetPeak / peak)
        guard gain > 1 else { return samples }
        return samples.map { $0 * gain }
    }

    /// Saves a prepared clip as 24 kHz mono WAV.
    public static func write(_ samples: [Float], to url: URL) throws {
        try AudioPaths.ensureDirectory(url.deletingLastPathComponent())
        try AudioFileReader.write(samples, sampleRate: sampleRate, to: url)
    }

    /// Any audio file AVFoundation reads (WAV, M4A, MP3, AIFF), as 24 kHz mono.
    public static func read(_ url: URL) throws -> [Float] {
        try AudioFileReader.readMono(url, sampleRate: sampleRate)
    }
}
