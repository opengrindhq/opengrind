import Foundation

/// Big-O as speech recognition hears it, written back as notation before anything reads it.
///
/// Parakeet hears "O of n" as "often" and "O of 1" as "of one" ("time complexity is often",
/// "often squared", "space complexity is of one": recorded interviews). The talker's
/// prompt says so, and Haiku still argued with a correct answer, so the text is fixed first.
///
/// The rules only fire where big-O is meant, because "often" is an ordinary word too:
/// - "O of …" (said right) is always notation: "O of n log n" → O(n log n).
/// - "often" followed by squared, cubed or log is always O(n…): "often squared" → O(n²).
/// - Bare "often", "of one", "of n", "over 1", "is login", "OFN", "Oven" and "O1" only after a linking word (is,
///   be, in, and, takes…) in an utterance that talks about time, space or complexity: "space
///   complexity is often" → O(n), but not "I often forget", "how often", "that happens often".
/// - "n login", "n log in" and "an login" are always "n log n" ("cost of n login" in a recorded session,
///   31 Oct): nobody says "n login" meaning a sign-in.
/// - After an interviewer line that asked about cost ("what would each add cost?", "the time
///   complexity?", "how fast…"), the answer is about complexity: the cue above holds, its first
///   word counts as linked ("Of one." → O(1), "Login, because…" → O(log n)), and "login" or "log in"
///   elsewhere is "log n" ("uh, login I think" → "uh, log n I think").
/// "log in" stays a sign-in where it reads like one: after I, you, to, the, a… ("I'll log in", "the
/// login page") or before again, page, screen… ("log in again").
/// tools/stt-bench has the cases and the traps; `opengrind bench accuracy --rewrite` scores them.
public enum ComplexityPhrases {
    /// `question`: the interviewer's last line, which may make a short answer about complexity
    /// ("what would each add cost?" → "Login." is log n).
    public static func rewrite(_ text: String, after question: String? = nil) -> String {
        let tokens = tokenize(text)
        guard !tokens.isEmpty else { return text }
        let words = tokens.map(\.word)
        let asked = question.map(asksAboutCost) ?? false
        let cue = asked || words.contains { cueWords.contains($0) } || words.contains { $0.hasPrefix("complexit") }

        var replacements: [(range: Range<String.Index>, with: String)] = []
        var i = 0
        while i < words.count {
            if let (end, expression) = match(at: i, words: words, cue: cue, asked: asked) {
                var start = i
                if start > 0, words[start - 1] == "big" { start -= 1 }
                replacements.append((tokens[start].range.lowerBound..<tokens[end - 1].range.upperBound, "O(\(expression))"))
                i = end
            } else if let (end, expression) = logN(at: i, words: words, asked: asked) {
                let capital = text[tokens[i].range].first?.isUppercase == true
                replacements.append((tokens[i].range.lowerBound..<tokens[end - 1].range.upperBound,
                                     capital ? expression.prefix(1).uppercased() + expression.dropFirst() : expression))
                i = end
            } else {
                i += 1
            }
        }
        var result = text
        for r in replacements.reversed() { result.replaceSubrange(r.range, with: r.with) }
        return result
    }

    // MARK: - Matching

    /// A big-O phrase starting at `i`: where it ends (exclusive) and its expression.
    private static func match(at i: Int, words: [String], cue: Bool, asked: Bool) -> (Int, String)? {
        let w = words[i]
        // The first word of an answer to a cost question is linked too ("Of one.", "Login.").
        let linked = i > 0 ? linkWords.contains(words[i - 1]) : asked
        // "O of …", said right.
        if w == "o", i + 1 < words.count, words[i + 1] == "of", let (end, e) = expression(from: i + 2, words: words, anIsN: true) {
            return (end, e)
        }
        // "O1", "O(1)", "OO1", "001".
        if oneWords.contains(w), cue { return (i + 1, "1") }
        // "over 1", "over an": O of, heard as a word.
        if w == "over", cue, linked, let (end, e) = expression(from: i + 1, words: words, anIsN: true) {
            return (end, e)
        }
        // "is login": O of log n. Not after "to" ("wants me to login"), and "log in" in two words
        // only in an answer to a cost question ("sign up and log in" is a sign-in).
        let before = i > 0 ? words[i - 1] : ""
        if cue, linked, before != "to", let length = logIn(at: i, words: words), length == 1 || (asked && before != "and") {
            return tail(from: i + length, words: words, base: ["log", "n"])
        }
        // "often", "ofn", "oven": O of n, maybe with a tail ("often squared", "often log k").
        if misheardOfN.contains(w) {
            if let (end, e) = tail(from: i + 1, words: words, base: ["n"], anIsN: true), end > i + 1 { return (end, e) }
            guard cue, linked else { return nil }
            return (i + 1, "n")
        }
        // "of one", "of n", "of n log n": the O dropped.
        if w == "of", cue, linked, let (end, e) = expression(from: i + 1, words: words) {
            return (end, e)
        }
        return nil
    }

    /// A spoken expression: "n", "one", "log k", "n log n", "n squared", "n times k".
    /// `anIsN`: "an" is heard for "n" right after "O of" ("O of an extra space").
    private static func expression(from start: Int, words: [String], anIsN: Bool = false) -> (Int, String)? {
        guard start < words.count else { return nil }
        let w = words[start]
        if w == "one" || w == "1" { return (start + 1, "1") }
        if let length = logIn(at: start, words: words) { return tail(from: start + length, words: words, base: ["log", "n"]) }
        if w == "log", start + 1 < words.count, isVariable(words[start + 1], anIsN: anIsN) {
            return tail(from: start + 2, words: words, base: ["log", variable(words[start + 1])], anIsN: anIsN)
        }
        if isVariable(w, anIsN: anIsN) { return tail(from: start + 1, words: words, base: [variable(w)], anIsN: anIsN) }
        return nil
    }

    private static func isVariable(_ w: String, anIsN: Bool) -> Bool { variables.contains(w) || (anIsN && w == "an") }
    private static func variable(_ w: String) -> String { w == "an" ? "n" : w }

    /// Continues an expression with what may follow a variable: squared, cubed, log x, login,
    /// times or into y, plus y.
    private static func tail(from start: Int, words: [String], base: [String], anIsN: Bool = false) -> (Int, String)? {
        var parts = base
        var j = start
        while j < words.count, parts.count < 8 {
            let w = words[j]
            if w == "squared" || w == "square" {
                parts[parts.count - 1] += "²"; j += 1
            } else if w == "cubed" || w == "cube" {
                parts[parts.count - 1] += "³"; j += 1
            } else if let length = logIn(at: j, words: words) {
                parts += ["log", "n"]; j += length
            } else if w == "log", j + 1 < words.count, isVariable(words[j + 1], anIsN: anIsN) {
                parts += ["log", variable(words[j + 1])]; j += 2
            } else if w == "times" || w == "into", j + 1 < words.count, variables.contains(words[j + 1]) {
                parts[parts.count - 1] += "·" + words[j + 1]; j += 2
            } else if w == "plus", j + 1 < words.count, variables.contains(words[j + 1]) {
                parts += ["+", words[j + 1]]; j += 2
            } else {
                break
            }
        }
        return (j, parts.joined(separator: " "))
    }

    /// "login" or "log in" at `j` heard for "log n": how many words it takes, or nil where it
    /// reads as a sign-in ("log in again", "login page").
    private static func logIn(at j: Int, words: [String]) -> Int? {
        let length: Int
        if words[j] == "login" {
            length = 1
        } else if words[j] == "log", j + 1 < words.count, words[j + 1] == "in" {
            length = 2
        } else {
            return nil
        }
        if j + length < words.count, signInAfter.contains(words[j + length]) { return nil }
        return length
    }

    /// Log n said without the O, written as words: "n login" anywhere, and "login" alone in an
    /// answer to a cost question.
    private static func logN(at i: Int, words: [String], asked: Bool) -> (Int, String)? {
        if words[i] == "n" || words[i] == "an", i + 1 < words.count, let length = logIn(at: i + 1, words: words) {
            return (i + 1 + length, "n log n")
        }
        if asked, i == 0 || !signInBefore.contains(words[i - 1]), let length = logIn(at: i, words: words) {
            return (i + length, "log n")
        }
        return nil
    }

    /// Whether the interviewer's line asked what something costs: "what would each add cost?",
    /// "and the time complexity?", "how fast is that?", "can we beat O(n log n)?".
    static func asksAboutCost(_ line: String) -> Bool {
        if line.range(of: #"\bO\("#, options: .regularExpression) != nil { return true }
        let words = tokenize(line).map(\.word)
        for (k, w) in words.enumerated() {
            if askWords.contains(w) || w.hasPrefix("complexit") { return true }
            guard k > 0 else { continue }
            if w == "time", ["much", "running", "run", "total", "overall"].contains(words[k - 1]) { return true }
            if w == "o", words[k - 1] == "big" { return true }
        }
        return false
    }

    // MARK: - Words

    private static let misheardOfN: Set<String> = ["often", "ofn", "oven"]
    private static let oneWords: Set<String> = ["o1", "o(1)", "oo1", "001"]
    private static let variables: Set<String> = ["n", "k", "m", "v", "e", "h", "w"]
    /// Words that put the utterance about cost.
    private static let cueWords: Set<String> = [
        "time", "space", "runtime", "memory", "linear", "quadratic", "constant", "logarithmic",
        "big", "worst", "average", "amortized", "bound", "cost", "costs", "per", "each", "operation", "operations",
    ]
    /// Words in the interviewer's line that ask for a complexity. Not "time" alone ("take your
    /// time"): only "how much time", "running time".
    private static let askWords: Set<String> = [
        "cost", "costs", "costly", "expensive", "runtime", "memory", "space", "fast", "faster", "slow", "slower",
        "efficient", "efficiency", "scale", "scales", "linear", "quadratic", "logarithmic", "amortized",
    ]
    /// Before "log in" that is a sign-in: "I'll log in", "to log in", "the login page", "sign up and log in".
    private static let signInBefore: Set<String> = [
        "i", "you", "we", "they", "he", "she", "i'll", "you'll", "we'll", "they'll", "i'd", "you'd", "we'd", "i'm",
        "let's", "can", "could", "should", "will", "would", "must", "might", "can't", "cannot", "don't", "didn't",
        "doesn't", "won't", "to", "and", "or", "the", "a", "your", "my", "our", "their", "his", "her", "user", "users",
        "user's", "please", "after", "before", "on", "at", "during", "until",
    ]
    /// After "login" or "log in" that is a sign-in: "log in again", "the login page".
    private static let signInAfter: Set<String> = [
        "again", "page", "pages", "screen", "screens", "flow", "form", "button", "credentials", "details", "info",
        "service", "server", "endpoint", "api", "request", "requests", "token", "tokens", "session", "sessions",
        "system", "attempt", "attempts", "window", "prompt", "link", "error", "errors", "issue", "issues",
        "problem", "problems", "id", "name", "username", "password",
    ]
    /// What comes right before a complexity said as a value: "is often", "in O of n",
    /// "complexity often", "and of one".
    private static let linkWords: Set<String> = [
        "is", "be", "was", "were", "becomes", "become", "it's", "its", "that's", "thats", "in", "and",
        "both", "also", "still", "just", "only", "takes", "take", "costs", "cost", "gives", "get", "gets",
        "to", "from", "stays", "remains", "than", "complexity", "complexities", "space", "time", "runtime",
        "memory", "probably", "basically", "actually",
    ]

    // MARK: - Tokens

    private struct Token {
        let word: String
        let range: Range<String.Index>
    }

    private static let wordPattern = try! NSRegularExpression(pattern: "[A-Za-z0-9]+(?:['’][A-Za-z]+)?(?:\\(1\\))?")

    private static func tokenize(_ text: String) -> [Token] {
        let ns = NSRange(text.startIndex..., in: text)
        return wordPattern.matches(in: text, range: ns).compactMap { m in
            guard let r = Range(m.range, in: text) else { return nil }
            return Token(word: text[r].lowercased().replacingOccurrences(of: "’", with: "'"), range: r)
        }
    }
}
