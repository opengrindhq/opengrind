import Foundation

/// The short reaction a line opens with ("I see.", "Got it.", "Okay."), kept from repeating.
///
/// 44% of the interviewer's lines in eight recorded sessions opened with "Okay"
/// at first: the prompt listed it first and most examples began with it. The aim is a
/// reaction on every line, as a person thinking would give, just not the same one each time.
/// The prompt now asks for variety; this catches what it misses: an opener used by either of
/// the last two lines is swapped for one that wasn't. "Right." is never put in, because it
/// says the candidate is right (the prompt's "Right. agrees").
public enum Openers {
    /// Reactions a line may open with, lower-case and without punctuation.
    static let known: [String] = [
        "okay", "ok", "alright", "all right", "right", "mm-hm", "mm-hmm", "mhm", "hmm", "hm", "i see",
        "got it", "sure", "fair", "fair enough", "makes sense", "understood", "mm", "uh-huh",
    ]
    /// What a repeated opener becomes, in this order of preference.
    static let replacements = ["I see", "Got it", "Hmm", "Alright", "Fair enough", "Makes sense", "Okay"]

    /// `sentence` (a line's first) with its opener swapped if one of `recentLines` (newest
    /// last) opened the same way within the last two lines.
    public static func vary(_ sentence: String, recentLines: [String]) -> String {
        guard let (opener, range) = opener(of: sentence) else { return sentence }
        let recent = recentLines.suffix(2).compactMap { self.opener(of: $0)?.word }
        guard recent.contains(where: { same($0, opener) }) else { return sentence }
        let used = Set(recentLines.suffix(4).compactMap { self.opener(of: $0)?.word.lowercased() })
        let offset = recentLines.count % replacements.count
        let rotated = Array(replacements[offset...] + replacements[..<offset])
        guard let pick = rotated.first(where: { !used.contains($0.lowercased()) && !same($0, opener) }) else { return sentence }
        return sentence.replacingCharacters(in: range, with: pick)
    }

    /// The opener's words as written and their range (punctuation after it excluded).
    static func opener(of sentence: String) -> (word: String, range: Range<String.Index>)? {
        let trimmed = sentence.drop(while: { $0 == " " })
        let lower = trimmed.lowercased()
        for candidate in known.sorted(by: { $0.count > $1.count }) where lower.hasPrefix(candidate) {
            let end = trimmed.index(trimmed.startIndex, offsetBy: candidate.count)
            // A whole word: followed by punctuation, a space or the end.
            if end < trimmed.endIndex, trimmed[end].isLetter || trimmed[end] == "-" { continue }
            return (String(trimmed[trimmed.startIndex..<end]), trimmed.startIndex..<end)
        }
        return nil
    }

    /// "okay" and "ok" count as the same reaction, and so does "mm-hm", which is said "Okay"
    /// (`SpokenTextNormalizer.humsAsOkay`).
    static func same(_ a: String, _ b: String) -> Bool {
        let groups: [Set<String>] = [
            ["okay", "ok", "mm-hm", "mm-hmm", "mhm", "mm", "uh-huh"], ["hmm", "hm"], ["alright", "all right"],
        ]
        let x = a.lowercased(), y = b.lowercased()
        return x == y || groups.contains { $0.contains(x) && $0.contains(y) }
    }
}
