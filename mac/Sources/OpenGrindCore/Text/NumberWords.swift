import Foundation

/// English words for small numbers, used where a TTS voice would otherwise say digits
/// awkwardly ("10^9" as "ten to the ninth", not "ten caret nine").
enum NumberWords {
    private static let ones = [
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen",
    ]
    private static let tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    private static let irregularOrdinals = [
        "one": "first", "two": "second", "three": "third", "five": "fifth", "eight": "eighth",
        "nine": "ninth", "twelve": "twelfth",
    ]

    /// "21" -> "twenty-one". Returns nil outside 0...999.
    static func cardinal(_ n: Int) -> String? {
        guard (0...999).contains(n) else { return nil }
        if n < 20 { return ones[n] }
        if n < 100 {
            let t = tens[n / 10]
            return n % 10 == 0 ? t : "\(t)-\(ones[n % 10])"
        }
        let hundreds = "\(ones[n / 100]) hundred"
        return n % 100 == 0 ? hundreds : "\(hundreds) \(cardinal(n % 100)!)"
    }

    /// "9" -> "ninth", "21" -> "twenty-first". Returns nil outside 0...999.
    static func ordinal(_ n: Int) -> String? {
        guard let words = cardinal(n) else { return nil }
        // Only the last word changes: "twenty-one" -> "twenty-first".
        let separators: Set<Character> = [" ", "-"]
        let lastStart = words.lastIndex(where: { separators.contains($0) }).map { words.index(after: $0) } ?? words.startIndex
        let head = words[..<lastStart]
        let last = String(words[lastStart...])
        let ordinalLast: String
        if let irregular = irregularOrdinals[last] {
            ordinalLast = irregular
        } else if last.hasSuffix("y") {
            ordinalLast = last.dropLast() + "ieth"
        } else {
            ordinalLast = last + "th"
        }
        return head + ordinalLast
    }
}

/// Small helpers over NSRegularExpression for rewrite passes.
enum Rx {
    static func make(_ pattern: String, _ options: NSRegularExpression.Options = []) -> NSRegularExpression {
        // Patterns are compile-time constants in this module; a bad one is a programming error.
        try! NSRegularExpression(pattern: pattern, options: options)
    }

    /// Replaces every match, right to left so earlier ranges stay valid. `transform` gets
    /// the capture groups (index 0 is the whole match; missing groups are empty).
    static func replace(_ regex: NSRegularExpression, in text: String, _ transform: ([String]) -> String) -> String {
        let ns = text as NSString
        let matches = regex.matches(in: text, range: NSRange(location: 0, length: ns.length))
        guard !matches.isEmpty else { return text }
        let result = NSMutableString(string: text)
        for match in matches.reversed() {
            var groups: [String] = []
            for i in 0..<match.numberOfRanges {
                let r = match.range(at: i)
                groups.append(r.location == NSNotFound ? "" : ns.substring(with: r))
            }
            result.replaceCharacters(in: match.range, with: transform(groups))
        }
        return result as String
    }

    static func replace(_ regex: NSRegularExpression, in text: String, with template: String) -> String {
        regex.stringByReplacingMatches(in: text, range: NSRange(location: 0, length: (text as NSString).length), withTemplate: template)
    }

    static func matches(_ regex: NSRegularExpression, _ text: String) -> Bool {
        regex.firstMatch(in: text, range: NSRange(location: 0, length: (text as NSString).length)) != nil
    }
}

extension String {
    /// Words as a listener would count them: letters, digits and apostrophes.
    var spokenWords: [String] {
        split(whereSeparator: { !($0.isLetter || $0.isNumber || $0 == "'" || $0 == "’") }).map { String($0) }
    }

    /// Lowercased, hyphens and underscores as spaces, whitespace collapsed. Used for
    /// phrase matching that should not care about "two-pointer" vs "two pointer".
    var matchKey: String {
        let mapped = lowercased().map { ch -> Character in
            (ch == "-" || ch == "_" || ch == "‐" || ch == "–") ? " " : ch
        }
        return String(mapped).split(whereSeparator: \.isWhitespace).joined(separator: " ")
    }

    var trimmed: String { trimmingCharacters(in: .whitespacesAndNewlines) }

    func capitalizingFirstLetter() -> String {
        guard let first = first else { return self }
        return first.uppercased() + dropFirst()
    }
}
