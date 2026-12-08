import Foundation

/// How voice-like the audio of a turn was, up to the pause it was analysed at.
///
/// Parakeet turns any audio it is given into words, so a chair or a breath that got past the
/// voice detector arrives as "Orfend." or "That is". These are the signals that tell the two
/// apart (`NoiseFilter`); docs/mac/modules/audio.md § Noise that became words has the measurements.
public struct SpeechEvidence: Sendable, Equatable, Codable {
    /// Seconds the energy gate called speech (the turn's stretches, start to pause).
    public var speechSeconds: Double
    /// Seconds Silero called speech: its windows at or above the speech threshold, times the
    /// spacing between windows (64 ms with four streams).
    public var voicedSeconds: Double
    /// Highest Silero probability over the turn's speech.
    public var peakVoice: Float
    /// Mean Silero probability over the windows that overlap the turn's speech.
    public var meanVoice: Float
    /// The loudest 20 ms frame of the turn's speech, in dB above the tracked noise floor.
    public var peakAboveFloorDB: Float
    /// The recogniser's mean token confidence for the turn (0…1); nil when it gives none.
    public var recognizerConfidence: Float?
    /// The streaming recogniser put out any text for the turn.
    public var streamingHeard: Bool

    public init(
        speechSeconds: Double, voicedSeconds: Double, peakVoice: Float, meanVoice: Float, peakAboveFloorDB: Float,
        recognizerConfidence: Float? = nil, streamingHeard: Bool = true
    ) {
        self.speechSeconds = speechSeconds; self.voicedSeconds = voicedSeconds; self.peakVoice = peakVoice
        self.meanVoice = meanVoice; self.peakAboveFloorDB = peakAboveFloorDB
        self.recognizerConfidence = recognizerConfidence; self.streamingHeard = streamingHeard
    }
}

/// The room's background noise, measured over the first seconds of listening, before the
/// interviewer speaks; the energy gate's floor and margin start from it.
public struct RoomMeasurement: Sendable, Equatable, Codable {
    public enum Outcome: String, Sendable, Equatable, Codable {
        /// Measured; the gate uses it.
        case measured
        /// Someone spoke while it was measuring: the defaults stand.
        case speechHeard
        /// The interviewer started before enough was heard: the defaults stand.
        case tooShort
    }

    public var outcome: Outcome
    /// Seconds of audio measured.
    public var seconds: Double
    /// Quiet frames: the 10th percentile of 20 ms frame levels, dBFS.
    public var floorDB: Float
    /// Loud frames: the 95th percentile, dBFS.
    public var noiseDB: Float
    /// Highest Silero probability heard while measuring.
    public var peakVoice: Float
    /// The margin above the floor the energy gate now uses, dB.
    public var marginDB: Float
    /// The level a frame must now exceed to count as loud, dBFS.
    public var thresholdDB: Float

    public init(
        outcome: Outcome, seconds: Double, floorDB: Float, noiseDB: Float, peakVoice: Float, marginDB: Float,
        thresholdDB: Float
    ) {
        self.outcome = outcome; self.seconds = seconds; self.floorDB = floorDB; self.noiseDB = noiseDB
        self.peakVoice = peakVoice; self.marginDB = marginDB; self.thresholdDB = thresholdDB
    }
}

extension SpeechEvidence {
    /// One line for logs and the debug drawer: "0.18 s voiced of 0.42 s · voice 0.61 (peak 0.93) · +14 dB · recogniser 0.48".
    public var summary: String {
        var parts = [
            String(format: "%.2f s voiced of %.2f s", voicedSeconds, speechSeconds),
            String(format: "voice %.2f (peak %.2f)", meanVoice, peakVoice),
            String(format: "+%.0f dB", peakAboveFloorDB),
        ]
        if let recognizerConfidence { parts.append(String(format: "recogniser %.2f", recognizerConfidence)) }
        if !streamingHeard { parts.append("no partials") }
        return parts.joined(separator: " · ")
    }
}

extension RoomMeasurement {
    /// One line for logs and the debug drawer.
    public var summary: String {
        switch outcome {
        case .measured:
            String(format: "%.1f s measured: floor %.0f dBFS, noise up to %.0f dBFS; gate %.0f dB above the floor (opens at %.0f dBFS)",
                   seconds, floorDB, noiseDB, marginDB, thresholdDB)
        case .speechHeard:
            String(format: "Speech heard after %.1f s of measuring (voice %.2f): the default gate stands (%.0f dB margin)",
                   seconds, peakVoice, marginDB)
        case .tooShort:
            String(format: "Only %.1f s measured before the interviewer spoke: the default gate stands (%.0f dB margin)",
                   seconds, marginDB)
        }
    }
}
