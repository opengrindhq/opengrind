import Foundation

/// Catches a talker repeating itself: a reply that says
/// the same thing as one of the interviewer's last few lines is treated as `[WAIT]`.
///
/// "The same thing" means the same key words in the same order, where key words are what's
/// left once acknowledgements, fillers, articles and short prepositions are set aside: "Okay,
/// take your time. What are you thinking about?" repeats "Take your time. What are you
/// thinking?". Word edit distance was rejected: "What's the time complexity of your solution?"
/// and "What's the space complexity of your solution?" are one word apart and are different
/// questions. Lines with fewer than `minWords` key words ("Yes.", "Right, go ahead.") are
/// legitimately repeated and never count.
///
/// The engine checks while the reply streams, so a reply that isn't a repeat loses nothing: a
/// sentence is held back only while the reply so far is still the start of a recent line, and
/// a sentence with no key words ("Okay.") is never held.
struct RepetitionGuard: Sendable {
    /// Key words of the recent lines that are long enough to count.
    let recent: [[String]]
    let minWords: Int

    init(recentLines: [String], minWords: Int) {
        self.minWords = minWords
        recent = recentLines.map(Self.keyWords).filter { $0.count >= minWords }
    }

    /// Nothing to compare with: no check needed.
    var isEmpty: Bool { recent.isEmpty }

    /// The reply so far (its key words) could still turn out to repeat a recent line.
    func mightRepeat(_ words: [String]) -> Bool {
        recent.contains { $0.count >= words.count && $0.starts(with: words) }
    }

    /// The whole reply repeats a recent line.
    func repeats(_ words: [String]) -> Bool {
        words.count >= minWords && recent.contains(words)
    }

    static func keyWords(_ text: String) -> [String] {
        text.lowercased().replacingOccurrences(of: "’", with: "'").spokenWords.filter { !ignoredWords.contains($0) }
    }

    /// Words that don't change what a line says.
    static let ignoredWords: Set<String> = [
        "okay", "ok", "right", "alright", "sure", "so", "well", "um", "uh", "er", "erm", "mm", "hm", "hmm", "mhm",
        "yeah", "got", "it", "a", "an", "the", "and", "but", "or", "then", "now", "just", "also", "really",
        "actually", "of", "to", "in", "on", "at", "for", "with", "about", "from", "by",
    ]
}
