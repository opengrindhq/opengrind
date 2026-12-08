import Foundation

/// Turning dossier terms, code identifiers and the user's dictionary into something a
/// recogniser can use.
public enum VocabularyTerms {
    /// More terms means more false replacements (FluidAudio tightens its similarity gate past 10
    /// and again past 100); an interview needs a few dozen at most.
    public static let maximumCount = 60

    /// Deduplicated (case-insensitively), trimmed, at least 3 characters, at most `limit`,
    /// keeping the caller's order (put the most important terms first).
    public static func prepare(_ terms: [String], limit: Int = maximumCount) -> [String] {
        var seen = Set<String>()
        var out: [String] = []
        for raw in terms {
            guard out.count < limit else { break }
            let term = raw.trimmingCharacters(in: .whitespacesAndNewlines)
            guard term.count >= 3, seen.insert(term.lowercased()).inserted else { continue }
            out.append(term)
        }
        return out
    }

    /// How an identifier is said aloud: `maxProfit` → "max profit", `left_index` → "left index",
    /// `isBST` → "is BST". Plain words come back unchanged.
    public static func spokenForm(of term: String) -> String {
        var words: [String] = []
        var current = ""
        let chars = Array(term)
        for (i, c) in chars.enumerated() {
            if c == "_" || c == "-" || c == " " {
                if !current.isEmpty { words.append(current); current = "" }
                continue
            }
            let prev: Character? = i > 0 ? chars[i - 1] : nil
            let next: Character? = i + 1 < chars.count ? chars[i + 1] : nil
            let boundary = c.isUppercase && !current.isEmpty
                && ((prev?.isLowercase ?? false) || (prev?.isNumber ?? false) || (next?.isLowercase ?? false))
            if boundary { words.append(current); current = "" }
            current.append(c)
        }
        if !current.isEmpty { words.append(current) }
        guard words.count > 1 else { return term }
        return words.map { word in
            // Lower-case ordinary words; keep acronyms (all caps, 2+ letters) as they are said.
            word.count > 1 && word == word.uppercased() && word.contains(where: \.isLetter) ? word : word.lowercased()
        }.joined(separator: " ")
    }

    /// What Parakeet TDT made of a spoken term in a recorded interview or on the bench, so text
    /// matching can find the mishearing and the CTC pass can decide whether it was the term.
    public static func mishearings(of spoken: String) -> [String] {
        knownMishearings[spoken.lowercased()] ?? []
    }

    static let knownMishearings: [String: [String]] = [
        "o of n": ["often", "of n", "o event"],
        "o of one": ["of one", "o of 1"],
        "o of n log n": ["often log n", "of n log n", "n login"],
        "n log n": ["n login", "and log n"],
        "log n": ["login", "log in"],
        "n squared": ["n square", "and squared"],
        "integer": ["teacher"],
        "hash map": ["hash mop", "hashmap"],
        "two pointers": ["to pointers", "too pointers"],
    ]
}
