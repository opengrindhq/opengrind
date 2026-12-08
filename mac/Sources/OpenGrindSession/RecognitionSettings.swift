import Foundation
import OpenGrindAudio
import OpenGrindCore

/// How the candidate's speech is recognised (Settings → Voice).
public struct RecognitionSettings: Codable, Sendable, Hashable {
    /// The recogniser that transcribes each finished turn: the text the interviewer reads.
    /// Partials always come from Parakeet EOU, whatever this says.
    public var model = TurnRecognizer.recommended
    /// Words the user wants recognised: names, libraries, terms the recogniser gets wrong.
    /// Sent to the recogniser ahead of the problem's vocabulary (`SpeechVocabulary.terms`).
    /// Kept clean by whoever writes it (`SpeechVocabulary.parseDictionary`).
    public var dictionary: [String] = []

    public init() {}
}

/// The recognisers Settings → Voice offers for the turn re-decode. The interview
/// bench's numbers behind the choice show in Advanced (docs/mac/modules/audio.md § The interview
/// bench). Parakeet TDT Bark 3.0, Nemotron streaming, Apple's dictation model and CTC boosting
/// were measured too and aren't offered: worse on every count, with nothing to trade for it.
///
/// Decoded leniently: a name this build doesn't know (a later build's choice, or one dropped)
/// reads as the recommendation instead of failing the whole settings file.
public enum TurnRecognizer: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case parakeetV2 = "parakeet-tdt-v2"
    case parakeetV3 = "parakeet-tdt-v3"
    case parakeetUltra = "parakeet-ultra"
    case apple = "apple-speech"

    public static let recommended = TurnRecognizer.parakeetV2

    public var id: String { rawValue }

    public init(from decoder: any Decoder) throws {
        let raw = try? decoder.singleValueContainer().decode(String.self)
        self = raw.flatMap(TurnRecognizer.init(rawValue:)) ?? .recommended
    }

    /// The model OpenGrind downloads for it; nil for Apple's, which macOS installs and manages.
    public var model: ModelManager.Model? {
        switch self {
        case .parakeetV2: .batchASR
        case .parakeetV3: .batchASRv3
        case .parakeetUltra: .batchASRUltra
        case .apple: nil
        }
    }

    /// What can stand in when this one can't run, in order: the other Parakeet models, best on
    /// the bench first. Never Apple's: at almost three times the word errors it would be a
    /// downgrade the candidate couldn't see.
    public var standIns: [TurnRecognizer] {
        [.parakeetV2, .parakeetUltra, .parakeetV3].filter { $0 != self }
    }

    public var displayName: String {
        switch self {
        case .parakeetV2: "Parakeet TDT v2"
        case .parakeetV3: "Parakeet TDT v3"
        case .parakeetUltra: "Parakeet Ultra"
        case .apple: "Apple on-device"
        }
    }

    /// What tells one from another when choosing, in plain words. The bench's figures are in Advanced.
    public var summary: String {
        switch self {
        case .parakeetV2:
            "English only."
        case .parakeetV3:
            "Multilingual."
        case .parakeetUltra:
            "Multilingual. The largest download."
        case .apple:
            "Much less accurate: mishears many code terms."
        }
    }

    /// The interview bench, 30 Oct 2026: 114 lines a candidate says in seven synthetic voices
    /// (three Indian English), release build, M5 Pro.
    public struct Bench: Sendable, Hashable {
        /// Corpus word error rate.
        public var wordErrors: Double
        /// Complexities, techniques, identifiers and numbers recognised.
        public var keyTerms: Double
        /// Re-decoding a 5 s turn.
        public var fiveSecondTurn: Duration
    }

    public var bench: Bench {
        switch self {
        case .parakeetV2: Bench(wordErrors: 0.040, keyTerms: 0.907, fiveSecondTurn: .milliseconds(43))
        case .parakeetV3: Bench(wordErrors: 0.043, keyTerms: 0.899, fiveSecondTurn: .milliseconds(44))
        case .parakeetUltra: Bench(wordErrors: 0.040, keyTerms: 0.904, fiveSecondTurn: .milliseconds(45))
        case .apple: Bench(wordErrors: 0.109, keyTerms: 0.704, fiveSecondTurn: .milliseconds(96))
        }
    }

    /// Why it can't run now, as the end of a sentence that starts with its name.
    var unavailableReason: String {
        self == .apple ? "isn't installed on this Mac" : "isn't downloaded"
    }
}

/// The recogniser an interview will transcribe turns with, and whether it stands in for the
/// one in Settings.
public struct RecognizerChoice: Sendable, Hashable {
    /// The one Settings asked for.
    public var requested: TurnRecognizer
    /// The one that will run; nil when none can.
    public var recognizer: TurnRecognizer?

    public init(requested: TurnRecognizer, recognizer: TurnRecognizer?) {
        self.requested = requested
        self.recognizer = recognizer
    }

    public var isFallback: Bool { recognizer != requested }

    /// Why `recognizer` isn't the requested one, for a notice; nil when it is.
    public var fallbackReason: String? {
        guard isFallback else { return nil }
        guard let recognizer else {
            return "\(requested.displayName) \(requested.unavailableReason), and no other recogniser is downloaded."
        }
        return "\(requested.displayName) \(requested.unavailableReason), so \(recognizer.displayName) transcribes your turns. "
            + (requested == .apple ? "Install it in Settings → Voice." : "Download it in Settings → Voice.")
    }

    /// The model to download when none can run: the requested one's, or v2's for Apple's.
    public var missingModel: ModelManager.Model? {
        recognizer == nil ? requested.model ?? TurnRecognizer.recommended.model : nil
    }

    /// `requested` if it can run, else the first of its stand-ins that can.
    public static func resolve(_ requested: TurnRecognizer, canRun: (TurnRecognizer) -> Bool) -> RecognizerChoice {
        let recognizer = ([requested] + requested.standIns).first(where: canRun)
        return RecognizerChoice(requested: requested, recognizer: recognizer)
    }
}
