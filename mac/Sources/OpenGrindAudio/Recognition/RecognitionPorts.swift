import Foundation

/// Speech probability for 256 ms windows of 16 kHz audio, on several independent streams.
///
/// The speech pipeline runs `streams` copies of Silero offset by `4096 / streams` samples so that a
/// fresh probability arrives every 64 ms instead of every 256 ms; each stream keeps its own
/// recurrent state and sees contiguous audio.
public protocol VoiceProbabilityModel: Sendable {
    /// Samples per window (4096 for FluidAudio's unified Silero model).
    var windowSamples: Int { get }
    func probability(window: [Float], stream: Int) async throws -> Float
}

/// A streaming recogniser for one segment of speech: partial text and an end-of-utterance flag.
public protocol StreamingTranscriber: Sendable {
    /// Feeds 16 kHz mono samples; returns the segment's text so far and whether the model has
    /// signalled end of utterance since the segment began.
    func append(_ samples: [Float]) async throws -> StreamingTranscript
    /// Starts a new segment: clears text, decoder and encoder state.
    func reset() async
    /// Terms to bias recognition toward, most important first (`TurnTranscriber.setVocabulary`).
    /// Parakeet EOU has no biasing; a streaming recogniser that takes keyterms when it connects
    /// would use them.
    func setVocabulary(_ terms: [String]) async
}

extension StreamingTranscriber {
    public func setVocabulary(_ terms: [String]) async {}
}

public struct StreamingTranscript: Sendable, Equatable {
    public var text: String
    public var endOfUtterance: Bool
    public init(text: String, endOfUtterance: Bool) {
        self.text = text
        self.endOfUtterance = endOfUtterance
    }
}

/// An accurate (batch) recogniser for a whole turn.
public protocol TurnTranscriber: Sendable {
    func transcribe(_ samples: [Float]) async throws -> String
    /// The text and how sure the recogniser was of it (mean token probability, 0…1), when it
    /// says; the noise filter uses it (`SpeechEvidence.recognizerConfidence`). Given up
    /// (`CancellationError`) once its task is cancelled, where the recogniser can stop.
    func recognize(_ samples: [Float]) async throws -> RecognizedTurn
    /// Terms to bias recognition toward, most important first: the user's dictionary, the
    /// problem's vocabulary, general interview terms, identifiers from the code
    /// (`SpeechVocabulary.terms`). Each recogniser keeps what suits it: Parakeet TDT keeps the
    /// list but doesn't boost (measured worse), a keyterm API would take the first N. Empty
    /// clears the bias.
    func setVocabulary(_ terms: [String]) async
}

extension TurnTranscriber {
    public func recognize(_ samples: [Float]) async throws -> RecognizedTurn {
        RecognizedTurn(text: try await transcribe(samples), confidence: nil)
    }
}

public struct RecognizedTurn: Sendable, Equatable {
    public var text: String
    public var confidence: Float?
    public init(text: String, confidence: Float?) {
        self.text = text
        self.confidence = confidence
    }
}

/// End-of-turn probability from audio.
public protocol TurnEndModel: Sendable {
    func probability(turnAudio: [Float]) async throws -> Double
}

extension SmartTurnDetector: TurnEndModel {
    public func probability(turnAudio: [Float]) async throws -> Double {
        try predict(turnAudio).probability
    }
}
