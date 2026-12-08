import Foundation

/// How the leak check reads text: the words a listener
/// hears, each reduced to a base form, compared as whole words. Interviewer sentences,
/// `neverReveal` phrases, hint texts and the candidate's words all go through it, so the
/// phrase written once in a dossier matches however a sentence inflects, spells or
/// abbreviates it:
///
/// - identifiers split the way the voice says them: `MinPriorityQueue` is "min priority queue";
/// - plural and verb endings and British spellings folded: "pointers", "swapping",
///   "memoisation";
/// - a few spoken abbreviations expanded: "DP" is "dynamic programming", "max" is "maximum";
/// - articles, possessives and demonstratives ignored: "the order of your loops" is
///   "order of the loops";
/// - small numbers as words: "1 coin" is "one coin".
///
/// Whole words on both sides: "top k" doesn't match "top key", nor "hash set" "rehash setting".
enum LeakWords {
    /// The folded words of `text`.
    static func of(_ text: String) -> [String] {
        var words: [String] = []
        for token in tokens(SpokenTextNormalizer.identifiers(text)) where !ignored.contains(token) {
            for word in expand(token) { words.append(fold(word)) }
        }
        return words
    }

    /// `phrase` occurs in `words` as a run of whole words.
    static func contains(_ words: [String], _ phrase: [String]) -> Bool {
        guard !phrase.isEmpty, phrase.count <= words.count else { return false }
        outer: for start in 0...(words.count - phrase.count) {
            for (offset, word) in phrase.enumerated() where words[start + offset] != word { continue outer }
            return true
        }
        return false
    }

    // MARK: - Words

    /// Lowercased runs of letters and digits. An apostrophe inside a word is dropped, and a
    /// possessive with it: "Kadane's" is "kadane", "don't" is "dont".
    static func tokens(_ text: String) -> [String] {
        var tokens: [String] = []
        var current = ""
        func flush() {
            var word = current
            current = ""
            if word.hasSuffix("'s") { word.removeLast(2) }
            word.removeAll { $0 == "'" }
            if !word.isEmpty { tokens.append(word) }
        }
        for ch in text.lowercased() {
            if ch.isLetter || ch.isNumber {
                current.append(ch)
            } else if (ch == "'" || ch == "’"), !current.isEmpty {
                current.append("'")
            } else {
                flush()
            }
        }
        flush()
        return tokens
    }

    /// Words that only point at a noun. Ignoring them makes "order of the loops" match "order
    /// of your loops" and "order of loops".
    static let ignored: Set<String> = [
        "a", "an", "the", "this", "that", "these", "those", "my", "your", "our", "their", "its", "his", "her",
    ]

    /// Spoken short forms of words a `neverReveal` phrase spells out. A short form here makes
    /// every phrase with the long form block it, and the candidate saying it unlocks them.
    /// Only forms an interviewer says aloud and that mean nothing else in an interview.
    static let abbreviations: [String: [String]] = [
        "dp": ["dynamic", "programming"],
        "bfs": ["breadth", "first", "search"],
        "dfs": ["depth", "first", "search"],
        "bst": ["binary", "search", "tree"],
        "min": ["minimum"], "minima": ["minimum"],
        "max": ["maximum"], "maxima": ["maximum"],
        "memo": ["memoize"],
    ]

    private static func expand(_ token: String) -> [String] {
        if token.allSatisfy(\.isNumber), let n = Int(token), let words = NumberWords.cardinal(n) {
            return words.split(whereSeparator: { $0 == " " || $0 == "-" }).map(String.init)
        }
        if let long = abbreviations[fold(token)] { return long }
        return [token]
    }

    // MARK: - Folding

    /// A light stemmer, the same for every text it reads, so two forms of a word meet at one
    /// base: "memoize", "memoises", "memoization" and "memoized" are all "memoiz"; "swapping"
    /// and "swaps" are "swap"; "moving" and "move" are "mov". Unrelated words can meet too
    /// ("same" and "Sam"), which matters only inside a whole phrase. Not a dictionary: some
    /// forms stay apart ("use" and "using"), which only lets a sentence through.
    static func fold(_ word: String) -> String {
        guard word.count >= 4, word.allSatisfy({ $0.isLetter && $0.isASCII }) else { return word }
        var w = word
        // British spellings, then the noun: "memoisation" → "memoization" → "memoize".
        for (british, american) in [("isation", "ization"), ("ising", "izing"), ("ised", "ized"), ("ises", "izes"), ("ise", "ize")]
        where w.hasSuffix(british) && w.count > british.count + 2 {
            w = String(w.dropLast(british.count)) + american
            break
        }
        if w.hasSuffix("ization") { w = String(w.dropLast(7)) + "ize" }
        // Plurals and third person: "queries" → "query", "loops" → "loop"; not "class", "plus", "axis".
        if w.hasSuffix("ies"), w.count >= 5 {
            w = String(w.dropLast(3)) + "y"
        } else if w.hasSuffix("s"), !w.hasSuffix("ss"), !w.hasSuffix("us"), !w.hasSuffix("is") {
            w.removeLast()
        }
        // -ing and -ed, keeping at least three letters with a vowel: "string", "thing" and "need" stay.
        for suffix in ["ing", "ed"] where w.hasSuffix(suffix) {
            let stem = String(w.dropLast(suffix.count))
            if stem.count >= 3, stem.contains(where: { "aeiouy".contains($0) }) { w = undoubled(stem) }
            break
        }
        // A final e, so "move" meets "moving" and "size" meets "sizes".
        if w.count >= 4, w.hasSuffix("e") { w.removeLast() }
        return w
    }

    /// "swapp" → "swap", "runn" → "run"; not "add", "fill", "pass" or "buzz", whose doubles are their own.
    private static func undoubled(_ stem: String) -> String {
        guard let last = stem.last, stem.count >= 4, stem.dropLast().last == last, "bgmnprt".contains(last) else { return stem }
        return String(stem.dropLast())
    }
}
