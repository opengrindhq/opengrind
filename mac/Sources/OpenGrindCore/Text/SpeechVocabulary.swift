import Foundation

/// The words speech recognition is biased toward in a voice interview: the user's own
/// dictionary, the problem's vocabulary, how candidates say complexities and techniques, and the
/// identifiers in the candidate's code, most important first. Recognisers keep as many as suit
/// them (`VocabularyTerms` in OpenGrindAudio), so the order is the priority.
public enum SpeechVocabulary {
    /// What candidates say in any coding interview, in the spoken form a recogniser hears
    /// ("O of n log n", not "O(n log n)"). Measured against `opengrind bench accuracy`; the
    /// complexities lead because they were the first recorded interview's mishearings.
    public static let general: [String] = [
        "O of n", "O of one", "O of n log n", "O of n squared", "O of log n", "n log n", "log n", "n squared",
        "time complexity", "space complexity", "linear time", "constant space", "brute force",
        "hash map", "hash set", "two pointers", "sliding window", "prefix sum", "binary search",
        "min heap", "max heap", "priority queue", "heapify", "monotonic stack", "deque",
        "BFS", "DFS", "recursion", "memoization", "dynamic programming", "bottom up", "top down",
        "base case", "greedy", "backtracking", "integer", "subarray", "amortized", "quadratic",
    ]

    /// Every term, in priority order, without duplicates (case-insensitive).
    ///
    /// - Parameters:
    ///   - dictionary: the user's own words (Settings → Voice); first, because the user listed
    ///     them knowing the recogniser gets them wrong.
    ///   - dossier: the problem's `vocabulary`.
    ///   - identifiers: names from the candidate's code (`InterviewEngine.identifiers(in:limit:)`).
    public static func terms(dictionary: [String], dossier: [String], identifiers: [String]) -> [String] {
        var seen = Set<String>()
        var out: [String] = []
        for raw in dictionary + dossier + general + identifiers {
            let term = raw.trimmingCharacters(in: .whitespacesAndNewlines)
            guard !term.isEmpty, seen.insert(term.lowercased()).inserted else { continue }
            out.append(term)
        }
        return out
    }

    /// The user's dictionary as typed in Settings: one entry per line or comma, trimmed, inner
    /// whitespace collapsed, at most 40 characters each, duplicates (case-insensitive) dropped,
    /// at most `maximumDictionaryCount`.
    public static func parseDictionary(_ text: String) -> [String] {
        cleanDictionary(text.split(whereSeparator: { $0 == "\n" || $0 == "," || $0 == ";" }).map(String.init))
    }

    public static let maximumDictionaryCount = 100

    /// `parseDictionary` for a list that is already split (a settings file edited by hand).
    public static func cleanDictionary(_ entries: [String]) -> [String] {
        var seen = Set<String>()
        var out: [String] = []
        for raw in entries {
            let term = raw.split(whereSeparator: \.isWhitespace).joined(separator: " ")
            guard !term.isEmpty, term.count <= 40, term.contains(where: { $0.isLetter || $0.isNumber }),
                  seen.insert(term.lowercased()).inserted else { continue }
            out.append(term)
            if out.count == maximumDictionaryCount { break }
        }
        return out
    }
}
