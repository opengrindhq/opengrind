import Foundation

/// Drops a spoken turn that is probably noise the recogniser turned into words: a chair, a
/// breath, a keyboard thump that got past the voice detector and came back as "Orfend." or
/// "That is".
///
/// All three must hold: a turn of one or two words, little speech by Silero's count, and weak
/// evidence that it was a voice. A plain "Yes." passes on the third: Silero is near-certain
/// about a voice however quiet it is, and the recogniser is sure of the word. The numbers and
/// the measurements behind them are in docs/mac/modules/audio.md § Noise that became words.
///
/// Context softens it (amended 31 Oct). Right after the interviewer asked something,
/// one word is what an answer looks like: in a recorded session a real "Seven." to "which
/// number sits in third place?" scored Silero 0.37 and was dropped. And "weak" is judged against
/// the session's own voice once there is enough of it.
public struct NoiseFilter: Sendable, Hashable {
    public var isEnabled = true
    /// Only a turn of at most this many words can be noise.
    public var maxWords = 2
    /// …with less Silero-confirmed speech than this.
    public var minVoicedSeconds = 0.3
    /// …and either Silero's mean over the turn below this (or below the session's own line,
    /// `calibratedStrongVoice`)…
    public var strongVoice: Float = 0.8
    /// …or the recogniser's mean token confidence below this, unless Silero was all but
    /// certain (`certainVoice`): a soft real word can be an unsure one ("Club." for "Hello?").
    public var minConfidence: Float = 0.6
    public var certainVoice: Float = 0.9

    /// A turn that begins at most this long after an interviewer's line ending in "?" (nothing
    /// said since, and not over a line) may be an answer to it (`FragmentContext.answersQuestion`).
    public var answerWindow: TimeInterval = 8
    /// Such a turn counts if both recognisers heard words (the streaming partial wasn't empty)
    /// and the re-decode is at least this sure.
    public var answerConfidence: Float = 0.6
    /// Short of that, the talker hears it as unclear (`FragmentVerdict.unclear`) if the streaming
    /// recogniser heard words, or if the re-decode is at least this sure: above every
    /// non-speech noise on the bench (0.42–0.73), none of which had a partial. Else it's dropped.
    public var unclearConfidence: Float = 0.75
    /// The session's own voice: once this many turns of more than `maxWords` words have
    /// counted, a short turn's Silero mean is judged against `calibrationFraction` of their
    /// median…
    public var calibrationTurns = 3
    public var calibrationFraction: Float = 0.85
    /// …but never below this, and never above `strongVoice`.
    public var calibrationFloor: Float = 0.45

    public init() {}

    /// Why `text` with `evidence` looks like noise, for the log; nil if it counts as a turn.
    /// Without evidence (typed input, supplied ears) nothing is noise. Judged without context.
    public func noiseReason(text: String, evidence: SpeechEvidence?) -> String? {
        if case .noise(let reason) = verdict(text: text, evidence: evidence) { return reason }
        return nil
    }

    /// Whether `text` with `evidence` counts as a turn, given what the engine knows around it.
    public func verdict(text: String, evidence: SpeechEvidence?, context: FragmentContext = FragmentContext()) -> FragmentVerdict {
        guard isEnabled, let e = evidence else { return .turn }
        let words = text.spokenWords.count
        guard words <= maxWords, e.voicedSeconds < minVoicedSeconds else { return .turn }
        let weakVoice = e.meanVoice < calibratedStrongVoice(context.sessionVoices)
        let unsure = e.meanVoice < certainVoice && (e.recognizerConfidence.map { $0 < minConfidence } ?? false)
        guard weakVoice || unsure else { return .turn }
        var parts = ["\(words) word\(words == 1 ? "" : "s")", String(format: "%.2f s voiced", e.voicedSeconds)]
        if weakVoice { parts.append(String(format: "voice %.2f", e.meanVoice)) }
        if unsure, let c = e.recognizerConfidence { parts.append(String(format: "recogniser %.2f", c)) }
        let reason = parts.joined(separator: ", ")
        // Every phantom turn of 30 Oct had no partial: noise rarely gets both recognisers to agree.
        guard context.answersQuestion else { return .noise(reason: reason) }
        let confidence = e.recognizerConfidence ?? 0
        if e.streamingHeard && confidence >= answerConfidence { return .turn }
        if e.streamingHeard || confidence >= unclearConfidence { return .unclear(reason: reason) }
        return .noise(reason: reason)
    }

    /// The Silero mean below which a short turn's voice is weak: `strongVoice`, or lower on a
    /// microphone where the session's real speech scores lower; never stricter than `strongVoice`.
    public func calibratedStrongVoice(_ sessionVoices: [Float]) -> Float {
        guard calibrationTurns > 0, sessionVoices.count >= calibrationTurns else { return strongVoice }
        let sorted = sessionVoices.sorted()
        let mid = sorted.count / 2
        let median = sorted.count % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2 : sorted[mid]
        return min(strongVoice, max(calibrationFloor, median * calibrationFraction))
    }
}

/// What the engine knows around a short turn that its evidence can't say.
public struct FragmentContext: Sendable, Hashable {
    /// The interviewer's last line asked something and the turn began within
    /// `NoiseFilter.answerWindow` of it ending, with nothing said since.
    public var answersQuestion = false
    /// Silero's mean over each turn of more than `NoiseFilter.maxWords` words that counted
    /// this session.
    public var sessionVoices: [Float] = []

    public init(answersQuestion: Bool = false, sessionVoices: [Float] = []) {
        self.answersQuestion = answersQuestion; self.sessionVoices = sessionVoices
    }
}

/// `NoiseFilter.verdict`: a turn, noise to drop, or a borderline word right after a question,
/// which the talker hears as `[possibly said: "…" (unclear)]` rather than not at all.
public enum FragmentVerdict: Sendable, Equatable {
    case turn
    case unclear(reason: String)
    case noise(reason: String)
}

/// A spoken turn the engine dropped as noise, for the debug drawer.
public struct DroppedFragment: Sendable, Equatable, Codable, Identifiable {
    public var id: UUID
    /// Interview time the speech started.
    public var at: TimeInterval
    public var text: String
    public var reason: String
    public var evidence: SpeechEvidence

    public init(id: UUID = UUID(), at: TimeInterval, text: String, reason: String, evidence: SpeechEvidence) {
        self.id = id; self.at = at; self.text = text; self.reason = reason; self.evidence = evidence
    }
}
