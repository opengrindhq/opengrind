import Foundation

/// Decides whether candidate speech during an interviewer line should stop the line
///.
///
/// Headphones: no echo risk, so a short burst with one real word is enough. Speakers (and
/// unknown routes): wait longer and require at least two recognised words that are neither
/// backchannels nor words of the interviewer's own line, because residual echo after
/// cancellation tends to come back as fragments of that line, misheard ("all the ways out" for
/// "all the days up to"): a word that sounds like one of the line's counts as the line's
/// (`EchoFilter.isInLine`).
public struct BargeInPolicy: Sendable, Hashable {
    public var headphonesMinSpeech: TimeInterval
    public var speakersMinSpeech: TimeInterval
    public var headphonesMinWords: Int
    public var speakersMinWords: Int
    /// Words that, on their own, are listening noises rather than a turn.
    public var backchannelWords: Set<String>

    public init(
        headphonesMinSpeech: TimeInterval = 0.25, speakersMinSpeech: TimeInterval = 0.4,
        headphonesMinWords: Int = 1, speakersMinWords: Int = 2,
        backchannelWords: Set<String> = BargeInPolicy.defaultBackchannelWords
    ) {
        self.headphonesMinSpeech = headphonesMinSpeech; self.speakersMinSpeech = speakersMinSpeech
        self.headphonesMinWords = headphonesMinWords; self.speakersMinWords = speakersMinWords
        self.backchannelWords = backchannelWords
    }

    /// "mm-hm", "yeah", "okay", "right", "sure", "got it" and their recognition variants.
    /// Multi-word ones ("got it", "makes sense", "i see") are covered word by word: a turn
    /// made only of these words is a backchannel, one more word makes it real speech.
    public static let defaultBackchannelWords: Set<String> = [
        "mm", "mhm", "mmhm", "mmm", "hm", "hmm", "uh", "huh", "uhhuh", "ah", "oh", "yeah", "yea", "yes", "yep", "yup",
        "ok", "okay", "right", "sure", "got", "it", "alright", "cool", "i", "see", "makes", "sense", "gotcha", "true",
    ]

    public enum Decision: String, Sendable, Hashable {
        /// Not enough evidence yet; keep playing and keep watching.
        case keepListening
        /// Only listening noises; keep playing.
        case backchannel
        /// Only words from the interviewer's own line; probably echo. Keep playing.
        case echo
        /// Real speech: stop the interviewer.
        case takeOver
    }

    public func decide(route: OutputRoute, speechDuration: TimeInterval, partial: String, interviewerLine: String) -> Decision {
        let words = partial.lowercased().spokenWords
        guard !words.isEmpty else { return .keepListening }
        let content = words.filter { !backchannelWords.contains($0) }
        guard !content.isEmpty else { return .backchannel }

        if route == .headphones {
            return speechDuration >= headphonesMinSpeech && content.count >= headphonesMinWords ? .takeOver : .keepListening
        }
        let lineWords = Set(interviewerLine.lowercased().spokenWords)
        let novel = content.filter { !EchoFilter.isInLine($0, lineWords) }
        if novel.count >= speakersMinWords && speechDuration >= speakersMinSpeech { return .takeOver }
        return novel.isEmpty ? .echo : .keepListening
    }

    /// True if the text is nothing but backchannel words.
    public func isBackchannel(_ text: String) -> Bool {
        let words = text.lowercased().spokenWords
        return !words.isEmpty && words.allSatisfy { backchannelWords.contains($0) }
    }
}
