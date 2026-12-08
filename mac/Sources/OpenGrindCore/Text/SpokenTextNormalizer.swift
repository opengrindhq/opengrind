import Foundation

/// Rewrites code-flavoured text into words a TTS voice says the way an engineer would
///: `O(n log n)` → "O of n log n",
/// `nums[i] + nums[j]` → "nums of i plus nums of j", `1e9+7` → "ten to the ninth plus seven",
/// `maxProfit` → "max profit". "Hmm" is left out and "Mm-hm" is said "Okay": no voice says
/// either as the sound it is.
///
/// Words voices get wrong ("ID", "a read replica", "300ms") are said as `formats/pronunciation.json` says.
///
/// The transcript keeps the written form; only the text sent to TTS is normalised.
/// Rules are conservative in ordinary prose (a hyphen is a minus only next to a single
/// letter or a short index name) and aggressive inside expressions (inside `O(...)`,
/// brackets and call arguments, every operator is spoken).
public struct SpokenTextNormalizer: Sendable {
    let pronunciation: Pronunciation

    public init() { pronunciation = .shared }

    public func normalize(_ text: String) -> String {
        var s = text.replacingOccurrences(of: "`", with: "")
        s = Self.withoutThinkingSounds(s)
        s = Self.humsAsOkay(s)
        s = Self.unicodeSymbols(s)
        s = Rx.replace(Self.cPlusPlus, in: s, with: "C plus plus")
        s = Rx.replace(Self.cSharp, in: s, with: "C sharp")
        // formats/pronunciation.json: units and respellings before the code rules, so "TB/day" isn't
        // "TB over day" and "NoSQL" isn't split; acronyms and homographs after, so "user_id" is said as "user ID".
        s = pronunciation.numbers(s)
        s = pronunciation.respelled(s)
        s = rewriteCode(s, expression: false)
        s = pronunciation.words(s)
        return Self.cleanup(s)
    }

    /// The shared pipeline. `expression` is true inside O(...), brackets and arguments.
    private func rewriteCode(_ text: String, expression: Bool) -> String {
        // Big-O first: its contents are rewritten as an expression, and later passes must
        // not consume its parentheses.
        var s = bigO(text)
        s = Self.scientific(s)
        s = Self.powers(s)
        s = indexing(s)
        s = calls(s)
        s = Self.emptyLiterals(s)
        s = Self.operators(s, expression: expression)
        s = Self.identifiers(s)
        return s
    }

    private func expression(_ text: String) -> String {
        Self.cleanup(rewriteCode(text, expression: true))
    }

    // MARK: - Numbers

    private static let cPlusPlus = Rx.make(#"\bC\+\+"#)
    private static let cSharp = Rx.make(#"\bC#"#)
    private static let scientificNotation = Rx.make(#"\b(\d+(?:\.\d+)?)[eE]([+-]?\d{1,3})\b"#)
    /// `base^exp`, `base**exp` or `base^(exp)`: parentheses around the exponent only in pairs.
    private static let power = Rx.make(#"\b([A-Za-z_][A-Za-z0-9_]*|\d+)\s*(?:\^|\*\*)\s*(?:\((-?[A-Za-z0-9_]+)\)|(-?[A-Za-z0-9_]+))"#)
    private static let plusSmallNumber = Rx.make(#"(\bten to the (?:minus )?[a-z]+(?:-[a-z]+)?)\s*\+\s*(\d{1,3})\b"#)

    /// "1e9" → "ten to the ninth", "2.5e5" → "2.5 times ten to the fifth".
    static func scientific(_ s: String) -> String {
        let rewritten = Rx.replace(scientificNotation, in: s) { g in
            guard let exp = Int(g[2]) else { return g[0] }
            let power = tenToThe(exp)
            return g[1] == "1" ? power : "\(g[1]) times \(power)"
        }
        return Rx.replace(plusSmallNumber, in: rewritten) { g in
            "\(g[1]) plus \(NumberWords.cardinal(Int(g[2]) ?? 0) ?? g[2])"
        }
    }

    private static func tenToThe(_ exp: Int) -> String {
        if exp < 0 { return "ten to the minus \(NumberWords.cardinal(-exp) ?? String(-exp))" }
        return "ten to the \(NumberWords.ordinal(exp) ?? String(exp))"
    }

    /// "n^2" → "n squared", "10^9" → "ten to the ninth", "2^n" → "two to the n".
    static func powers(_ s: String) -> String {
        let rewritten = Rx.replace(power, in: s) { g in
            let base = g[1], exp = g[2].isEmpty ? g[3] : g[2]
            let baseWord = Int(base).flatMap(NumberWords.cardinal) ?? base
            if let e = Int(exp) {
                if base == "10" && e >= 3 { return tenToThe(e) }
                if e == 2 { return "\(baseWord) squared" }
                if e == 3 { return "\(baseWord) cubed" }
                if e < 0 { return "\(baseWord) to the minus \(NumberWords.cardinal(-e) ?? String(-e))" }
                return "\(baseWord) to the \(NumberWords.ordinal(e) ?? exp)"
            }
            return "\(baseWord) to the \(exp)"
        }
        return Rx.replace(plusSmallNumber, in: rewritten) { g in
            "\(g[1]) plus \(NumberWords.cardinal(Int(g[2]) ?? 0) ?? g[2])"
        }
    }

    // MARK: - Big-O, indexing, calls

    private static let complexityNames: [Character: String] = ["O": "O", "Θ": "theta", "Ω": "omega"]

    /// "O(n log n)" → "O of n log n". Handles nested parentheses: "O(n log(n))".
    func bigO(_ s: String) -> String {
        let chars = Array(s)
        var out = ""
        var i = 0
        while i < chars.count {
            let ch = chars[i]
            let boundary = i == 0 || !(chars[i - 1].isLetter || chars[i - 1].isNumber || chars[i - 1] == "_")
            if let name = Self.complexityNames[ch], boundary, i + 1 < chars.count, chars[i + 1] == "(",
               let close = Self.matchingParen(chars, open: i + 1) {
                let inner = String(chars[(i + 2)..<close])
                out += "\(name) of \(expression(inner))"
                i = close + 1
                continue
            }
            out.append(ch)
            i += 1
        }
        return out
    }

    private static func matchingParen(_ chars: [Character], open: Int) -> Int? {
        var depth = 0
        for i in open..<chars.count {
            if chars[i] == "(" { depth += 1 }
            if chars[i] == ")" { depth -= 1; if depth == 0 { return i } }
        }
        return nil
    }

    private static let indexed = Rx.make(#"\b([A-Za-z_][A-Za-z0-9_]*)((?:\[[^\[\]]*\])+)"#)
    private static let bracketGroup = Rx.make(#"\[([^\[\]]*)\]"#)

    /// "arr[i]" → "arr of i", "grid[r][c]" → "grid of r, c", "int[]" → "int array".
    func indexing(_ s: String) -> String {
        var current = s
        for _ in 0..<4 {   // innermost brackets first: "a[b[i]]" needs two passes
            let next = Rx.replace(Self.indexed, in: current) { g in
                let parts = Self.bracketGroup.matches(in: g[2], range: NSRange(location: 0, length: (g[2] as NSString).length))
                    .map { (g[2] as NSString).substring(with: $0.range(at: 1)).trimmed }
                if parts.contains(where: \.isEmpty) { return "\(g[1]) array" }
                return "\(g[1]) of \(parts.map(expression).joined(separator: ", "))"
            }
            if next == current { break }
            current = next
        }
        return current
    }

    private static let call = Rx.make(#"\b([A-Za-z_][A-Za-z0-9_]*)\(([^()]*)\)"#)

    /// "len(nums)" → "length of nums", "max(a, b)" → "max of a and b", "item(s)" → "items".
    func calls(_ s: String) -> String {
        var current = s
        for _ in 0..<4 {   // innermost calls first: "max(a, len(b))"
            let next = Rx.replace(Self.call, in: current) { g in
                let name = g[1], inner = g[2].trimmed
                if inner == "s" || inner == "es", name.allSatisfy(\.isLetter) { return name + inner }
                let args = Self.splitArguments(inner).map(expression)
                let spokenName: String
                switch name.lowercased() {
                case "sqrt": spokenName = "square root"
                case "abs": spokenName = "absolute value"
                case "len": spokenName = "length"
                case "log", "log2", "ln":
                    if args.count == 1, !args[0].contains(" ") { return "log \(args[0])" }
                    spokenName = "log"
                default: spokenName = name
                }
                switch args.count {
                case 0: return spokenName
                case 1: return "\(spokenName) of \(args[0])"
                case 2: return "\(spokenName) of \(args[0]) and \(args[1])"
                default: return "\(spokenName) of \(args.dropLast().joined(separator: ", ")), and \(args.last!)"
                }
            }
            if next == current { break }
            current = next
        }
        return current
    }

    private static func splitArguments(_ inner: String) -> [String] {
        guard !inner.isEmpty else { return [] }
        return inner.split(separator: ",").map { String($0).trimmed }.filter { !$0.isEmpty }
    }

    private static let emptyList = Rx.make(#"(?<![\w\]])\[\](?!\w)"#)
    private static let emptyMap = Rx.make(#"(?<![\w}])\{\}(?!\w)"#)
    private static let emptyString = Rx.make(#"(?<!\w)""(?!\w)"#)

    static func emptyLiterals(_ s: String) -> String {
        var r = Rx.replace(emptyList, in: s, with: "an empty list")
        r = Rx.replace(emptyMap, in: r, with: "an empty map")
        return Rx.replace(emptyString, in: r, with: "an empty string")
    }

    // MARK: - Operators

    private struct Rule: @unchecked Sendable {
        let regex: NSRegularExpression
        let template: String
        init(_ pattern: String, _ template: String) { regex = Rx.make(pattern); self.template = template }
    }

    /// Applied in order in both modes. Multi-character operators come first.
    private static let operatorRules: [Rule] = [
        Rule(#"(?<=\w)\+\+"#, " plus plus"),
        Rule(#"(?<=\w)--(?![\w-])"#, " minus minus"),
        Rule(#"\s*!==?\s*"#, " not equal to "),
        Rule(#"\s*===?\s*"#, " equals "),
        Rule(#"\s*<=\s*"#, " less than or equal to "),
        Rule(#"\s*>=\s*"#, " greater than or equal to "),
        Rule(#"\s*(?:->|=>)\s*"#, " arrow "),
        Rule(#"\s*&&\s*"#, " and "),
        Rule(#"\s*\|\|\s*"#, " or "),
        Rule(#"\s*\+=\s*"#, " plus equals "),
        Rule(#"\s*-=\s*"#, " minus equals "),
        Rule(#"\s*\*=\s*"#, " times equals "),
        Rule(#"\s*<<\s*"#, " shift left "),
        Rule(#"\s*>>\s*"#, " shift right "),
        Rule(#"\s+//\s+"#, " floor divided by "),
        Rule(#"\s+=\s+"#, " equals "),
        Rule(#"\s+<\s+"#, " less than "),
        Rule(#"\s+>\s+"#, " greater than "),
        Rule(#"\s+\+\s+"#, " plus "),
        Rule(#"(?<=[a-z0-9\])])\+(?=[a-z0-9(])"#, " plus "),
        Rule(#"(?<=[\w)\]])\s*\*\s*(?=[\w(])"#, " times "),
        Rule(#"(?<=\d)%"#, " percent"),
        Rule(#"(?<=\w)\s*%\s*(?=\w)"#, " mod "),
        Rule(#"\b([a-z]|\d+)\s*/\s*(\d+|[a-z])\b"#, "$1 over $2"),
        Rule(#"(?<=[\w)\]])\s+/\s+(?=[\w(])"#, " over "),
        Rule(#"\s+&\s+"#, " and "),
        Rule(#"#\s*of\b"#, "number of"),
        Rule(#"~\s*(?=\d)"#, "about "),
    ]

    /// Hyphens in prose: a minus only after a single letter or a short index name.
    private static let proseRules: [Rule] = [
        Rule(#"\b(\d+)\s?[-–]\s?(\d+)\b"#, "$1 to $2"),
        Rule(#"\b([a-z]|mid|len|lo|hi|left|right|end|start|size)\s*-\s*(\d+|[a-z])\b"#, "$1 minus $2"),
        Rule(#"\b(squared|cubed|to the [a-z]+(?:-[a-z]+)?)\s+-\s+(\d+)\b"#, "$1 minus $2"),
        Rule(#"(?<![\w)\]])-(?=\d)"#, "minus "),
    ]

    /// Inside expressions every hyphen between operands is a minus, and "n!" is factorial.
    private static let expressionRules: [Rule] = [
        Rule(#"(?<=[\w)\]])\s*-\s*(?=[\w(])"#, " minus "),
        Rule(#"(?<![\w)\]])-(?=[\w(])"#, "minus "),
        Rule(#"(?<=\w)!"#, " factorial"),
    ]

    static func operators(_ s: String, expression: Bool) -> String {
        var r = s
        for rule in operatorRules { r = Rx.replace(rule.regex, in: r, with: rule.template) }
        for rule in expression ? expressionRules : proseRules { r = Rx.replace(rule.regex, in: r, with: rule.template) }
        return r
    }

    // MARK: - Identifiers

    private static let dotted = Rx.make(#"\b([a-z_][a-z0-9_]+)\.([a-z_][a-z0-9_]+)\b(?!\()"#)
    private static let snake = Rx.make(#"\b_*[A-Za-z][A-Za-z0-9]*(?:_+[A-Za-z0-9]+)+_*\b"#)
    private static let camelCandidate = Rx.make(#"\b[A-Za-z][A-Za-z0-9]*(?:[a-z0-9][A-Z]|[A-Z][A-Z][a-z])[A-Za-z0-9]*\b"#)
    private static let pluralAcronym = Rx.make(#"^[A-Z]{2,}s$"#)
    private static let camelBoundary = Rx.make(#"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])"#)
    private static let keepAsIs: Set<String> = [
        "JavaScript", "TypeScript", "GitHub", "YouTube", "PowerPoint", "iPhone", "iPad", "macOS", "iOS",
        "OpenAI", "ChatGPT", "PyTorch", "NumPy", "LinkedIn",
    ]

    /// "node.next" → "node dot next", "max_profit" → "max profit", "isValidBST" → "is valid BST".
    static func identifiers(_ s: String) -> String {
        var r = s
        for _ in 0..<3 {   // "node.next.val" needs a second pass
            let next = Rx.replace(dotted, in: r) { g in "\(g[1]) dot \(g[2])" }
            if next == r { break }
            r = next
        }
        r = Rx.replace(snake, in: r) { g in
            g[0].split(separator: "_").map { spokenSegment(String($0)) }.joined(separator: " ")
        }
        r = Rx.replace(camelCandidate, in: r) { g in
            let token = g[0]
            if keepAsIs.contains(token) || Rx.matches(pluralAcronym, token) { return token }
            // "iPhone"-style brand casing: one lowercase letter, then a capital.
            if let first = token.first, first.isLowercase, token.dropFirst().first?.isUppercase == true { return token }
            let marked = Rx.replace(camelBoundary, in: token, with: " ")
            return marked.split(separator: " ").map { spokenSegment(String($0)) }.joined(separator: " ")
        }
        return r
    }

    /// Lowercases a word segment unless it is all capitals: an acronym ("BST") or a
    /// constant-style name ("N" in `MAX_N`).
    private static func spokenSegment(_ segment: String) -> String {
        let letters = segment.filter(\.isLetter)
        if !letters.isEmpty && letters.allSatisfy(\.isUppercase) { return segment }
        return segment.lowercased()
    }

    // MARK: - Thinking sounds

    /// "Hmm", "Hm", "Hmmm…", with the punctuation that belongs to it and the space after.
    private static let thinkingSound = Rx.make(#"(?<![\w'’-])[Hh]m+(?![\w'’-])(?:\s*(?:[.!?…,;:]+|[—–]))?\s*"#)
    /// The same closing a clause: "That's odd, hmm." keeps its full stop and loses the comma.
    private static let closingThinkingSound = Rx.make(#"(?<=[\w)\]'’"])(?:\s*[,;—–])?\s*\b[Hh]m+(?![\w'’-])(?=\s*[.!?…]|\s*$)"#)
    /// Where one was taken from the start of a sentence, before a lower-case word.
    private static let openedSentence = Rx.make(#"(^\s*|[.!?…]\s+)\u0001+([a-z])(?=[a-z]+\b)"#)

    /// "Hmm. What does the sort cost?" → "What does the sort cost?", "Okay, hmm, so…" → "Okay,
    /// so…", "Hmm." → "". No voice the app offers says "Hmm" as a thinking sound, in any
    /// spelling tried ("Hm", "Hmmm…", "Mm", "Mmm" among them): it comes out as "H M", "him",
    /// "um" or a stray word (31 Oct; docs/mac/modules/audio.md § "Hmm" is shown, not said). So the
    /// caption keeps it and the voice skips it; a sentence it opened gets its capital back.
    static func withoutThinkingSounds(_ s: String) -> String {
        guard s.range(of: "hm", options: .caseInsensitive) != nil else { return s }
        let closed = Rx.replace(closingThinkingSound, in: s, with: "")
        let marked = Rx.replace(thinkingSound, in: closed, with: "\u{1}")
        guard marked != s else { return s }
        let capitalised = Rx.replace(openedSentence, in: marked) { g in g[1] + g[2].uppercased() }
        return capitalised.replacingOccurrences(of: "\u{1}", with: "").trimmed
    }

    /// "Mm-hm", "Mm-hmm", "Mhm", "Uh-huh", and "Mm" or "Mmm" when capitalised (a lower-case
    /// "mm" may be millimetres).
    private static let hum = Rx.make(#"(?<![\w'’-])(?:[Mm]m*-?[Hh]m+|[Uu]h-?huh|Mm+)(?![\w'’-])"#)

    /// "Mm-hm. Go on." → "Okay. Go on.". The voices hum "Mm-hm" in a quarter of takes at best
    /// and otherwise say "men men", "Amen" or "N M N", and
    /// a stock line's take is cached for good. The prompts no longer suggest it; this catches
    /// a model that writes it anyway. The caption keeps what was written.
    static func humsAsOkay(_ s: String) -> String {
        Rx.replace(hum, in: s) { g in g[0].first?.isUppercase == true ? "Okay" : "okay" }
    }

    // MARK: - Symbols and cleanup

    private static let symbolWords: [(String, String)] = [
        ("≤", " less than or equal to "), ("≥", " greater than or equal to "), ("≠", " not equal to "),
        ("→", " to "), ("⇒", " so "), ("×", " times "), ("·", " times "), ("÷", " divided by "),
        ("²", " squared"), ("³", " cubed"), ("√", "square root of "), ("∞", "infinity"), ("≈", "about "),
    ]

    static func unicodeSymbols(_ s: String) -> String {
        var r = s
        for (symbol, words) in symbolWords where r.contains(symbol) {
            r = r.replacingOccurrences(of: symbol, with: words)
        }
        return r
    }

    private static let multipleSpaces = Rx.make(#"[ \t]{2,}"#)
    private static let spaceBeforePunctuation = Rx.make(#"\s+([,.!?;:])"#)

    static func cleanup(_ s: String) -> String {
        var r = Rx.replace(multipleSpaces, in: s, with: " ")
        r = Rx.replace(spaceBeforePunctuation, in: r, with: "$1")
        return r.trimmed
    }
}
