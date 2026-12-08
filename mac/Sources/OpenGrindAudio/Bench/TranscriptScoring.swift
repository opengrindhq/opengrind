import Foundation

/// Word error rate and key-term accuracy for `opengrind bench accuracy`, after a normaliser that
/// makes equivalent spellings compare equal: "O(n log n)" and "O of n log n", "maxProfit",
/// "max_profit" and "max profit", "27" and "twenty-seven", "min-heap" and "min heap".
///
/// It deliberately does not forgive anything a reader could misread: "often" is not "O of n",
/// "heap" is not "heapq", and "teacher" is not "integer".
public enum TranscriptScoring {
    /// Lower-case words with notation, identifiers and numbers spelled out.
    public static func words(_ text: String) -> [String] {
        var s = text
        s = s.replacingOccurrences(of: "\u{2019}", with: "'")
        s = s.replacingOccurrences(of: "²", with: "^2")
        s = bigO(s)
        s = s.replacingOccurrences(of: #"\^\s*2\b"#, with: " squared ", options: .regularExpression)
        s = s.replacingOccurrences(of: #"\^\s*(\d+)"#, with: " to the $1 ", options: .regularExpression)
        // Digits grouped with commas: "10,000" is one number.
        s = s.replacingOccurrences(of: #"(\d),(\d{3})\b"#, with: "$1$2", options: .regularExpression)
        s = s.replacingOccurrences(of: #"(\d),(\d{3})\b"#, with: "$1$2", options: .regularExpression)
        s = splitIdentifiers(s)
        var out: [String] = []
        for raw in s.lowercased().split(whereSeparator: { !($0.isLetter || $0.isNumber || $0 == "'") }) {
            var word = String(raw).trimmingCharacters(in: CharacterSet(charactersIn: "'"))
            if word.hasSuffix("'s"), word.count > 2, word.dropLast(2).allSatisfy(\.isNumber) { word = String(word.dropLast(2)) }
            guard !word.isEmpty else { continue }
            if word == "oh" { word = "o" }
            if let spelled = spelledNumber(word) {
                out += spelled
            } else {
                out.append(word)
            }
        }
        return out
    }

    /// Word-level edit distance between the normalised texts.
    public static func editDistance(reference: [String], hypothesis: [String]) -> Int {
        guard !reference.isEmpty else { return hypothesis.count }
        guard !hypothesis.isEmpty else { return reference.count }
        var previous = Array(0...hypothesis.count)
        for i in 1...reference.count {
            var row = [i] + Array(repeating: 0, count: hypothesis.count)
            for j in 1...hypothesis.count {
                let substitution = previous[j - 1] + (reference[i - 1] == hypothesis[j - 1] ? 0 : 1)
                row[j] = min(substitution, previous[j] + 1, row[j - 1] + 1)
            }
            previous = row
        }
        return previous[hypothesis.count]
    }

    /// Whether any of `term`'s alternatives ("heapq|heap q") appears, as whole words in order,
    /// in `hypothesis`.
    public static func contains(term: String, in hypothesis: [String]) -> Bool {
        for alternative in term.split(separator: "|") {
            let wanted = words(String(alternative))
            guard !wanted.isEmpty, wanted.count <= hypothesis.count else { continue }
            for start in 0...(hypothesis.count - wanted.count) where Array(hypothesis[start..<(start + wanted.count)]) == wanted {
                return true
            }
        }
        return false
    }

    // MARK: - Pieces

    /// "O(n log n)" → "O of n log n"; "O(n*amount)" → "O of n times amount"; "O(n²)" → "O of n^2".
    static func bigO(_ text: String) -> String {
        guard let regex = try? NSRegularExpression(pattern: #"\b[Oo]\s*\(([^()]*(?:\([^()]*\)[^()]*)*)\)"#) else { return text }
        let ns = text as NSString
        var result = text
        for match in regex.matches(in: text, range: NSRange(location: 0, length: ns.length)).reversed() {
            var inner = ns.substring(with: match.range(at: 1))
            inner = inner.replacingOccurrences(of: "*", with: " times ")
            inner = inner.replacingOccurrences(of: "·", with: " times ")
            inner = inner.replacingOccurrences(of: #"log\s*\(([^)]*)\)"#, with: "log $1", options: .regularExpression)
            inner = inner.replacingOccurrences(of: #"\bnlogn\b"#, with: "n log n", options: .regularExpression)
            inner = inner.replacingOccurrences(of: #"\blogn\b"#, with: "log n", options: .regularExpression)
            inner = inner.replacingOccurrences(of: "/", with: " over ")
            result = (result as NSString).replacingCharacters(in: match.range, with: " O of \(inner) ")
        }
        return result
    }

    /// `maxProfit` → "max Profit", `KthLargest` → "Kth Largest", `left_max` → "left max",
    /// `self.heap` → "self heap", `min-heap` → "min heap".
    static func splitIdentifiers(_ text: String) -> String {
        var out = ""
        let chars = Array(text)
        for (i, c) in chars.enumerated() {
            if c == "_" || c == "-" || c == "–" {
                out.append(" ")
                continue
            }
            if c == ".", i > 0, i + 1 < chars.count, chars[i - 1].isLetter, chars[i + 1].isLetter {
                out.append(" ")
                continue
            }
            if c.isUppercase, i > 0, chars[i - 1].isLowercase {
                out.append(" ")
            }
            out.append(c)
        }
        return out
    }

    /// "27" → ["twenty", "seven"], "3rd" → ["third"]; nil for anything that isn't a number.
    static func spelledNumber(_ word: String) -> [String]? {
        if let value = Int(word) { return cardinal(value) }
        for suffix in ["st", "nd", "rd", "th"] where word.hasSuffix(suffix) {
            guard let value = Int(word.dropLast(2)) else { continue }
            var spelled = cardinal(value)
            if let last = spelled.popLast() { spelled.append(ordinal(of: last)) }
            return spelled
        }
        return nil
    }

    private static let ones = [
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen",
    ]
    private static let tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]

    static func cardinal(_ n: Int) -> [String] {
        if n < 0 { return ["minus"] + cardinal(-n) }
        if n < 20 { return [ones[n]] }
        if n < 100 { return [tens[n / 10]] + (n % 10 == 0 ? [] : [ones[n % 10]]) }
        let scales: [(Int, String)] = [(1_000_000_000, "billion"), (1_000_000, "million"), (1_000, "thousand"), (100, "hundred")]
        for (size, name) in scales where n >= size {
            return cardinal(n / size) + [name] + (n % size == 0 ? [] : cardinal(n % size))
        }
        return [String(n)]
    }

    private static func ordinal(of word: String) -> String {
        let irregular = ["one": "first", "two": "second", "three": "third", "five": "fifth", "eight": "eighth", "nine": "ninth", "twelve": "twelfth"]
        if let o = irregular[word] { return o }
        if word.hasSuffix("y") { return word.dropLast() + "ieth" }
        return word + "th"
    }
}
