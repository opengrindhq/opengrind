import Foundation

/// Code in the editor's colours, worked out in Swift as escaped HTML with marked words (as it does for SQL).
/// A page runs no script, so a solution is coloured here. A mark never runs over a line end: a long string or comment is
/// closed at each newline and opened again after it, because the chapter page sets every line in a span of its own.
///
/// Classes: `tok-k` keyword (and the primitive types, as in the editor), `tok-s` string, `tok-n` number, `tok-c` comment,
/// `tok-t` type, `tok-f` function name, `tok-p` preprocessor line, annotation or decorator.
enum CodeColours {
    /// `code` as escaped HTML. A language this doesn't know comes back escaped and plain.
    static func html(_ code: String, language: String) -> String {
        guard let name = canonical(language) else { return MarkdownHTML.escape(code) }
        if name == "sql" { return SQLStatementHTML.highlighted(code) }
        guard let rules = rules[name] else { return MarkdownHTML.escape(code) }
        var lexer = Lexer(code.replacingOccurrences(of: "\r\n", with: "\n"), rules)
        return lexer.run()
    }

    /// Whether `html(_:language:)` colours this language (a file extension or a fence name).
    static func knows(_ language: String) -> Bool { canonical(language) != nil }

    private static func canonical(_ language: String) -> String? {
        switch language.trimmingCharacters(in: .whitespaces).lowercased() {
        case "python", "py": return "python"
        case "java": return "java"
        case "cpp", "c++", "cc", "cxx", "c", "h", "hh", "hpp": return "cpp"
        case "javascript", "js", "mjs", "jsx", "ts", "tsx", "typescript": return "javascript"
        case "sql": return "sql"
        default: return nil
        }
    }

    // MARK: - Colours

    /// The tok- rules in the editor's colours (`mac/editor/src/theme.js`), light and dark, needing no variables.
    static let css: String = """
        .tok-k { color: #6a3fd8; font-weight: 600; }
        .tok-s, .tok-n { color: #a6470f; }
        .tok-c { color: #6e7384; }
        .tok-t { color: #9c3584; }
        .tok-f { color: #0b7fa8; }
        .tok-p { color: #7a5200; }
        @media (prefers-color-scheme: dark) {
            .tok-k { color: #b3a8ff; }
            .tok-s, .tok-n { color: #f0a868; }
            .tok-c { color: #7f8396; }
            .tok-t { color: #f08bd0; }
            .tok-f { color: #5cc8f2; }
            .tok-p { color: #f2b65a; }
        }
        """

    // MARK: - Languages

    private enum Annotations { case none, java, python }

    private struct Rules {
        var keywords: Set<String>
        var types: Set<String> = []
        /// A capitalised word like `Map` is a type.
        var capitalisedTypes = false
        var hashComments = false
        var slashComments = false
        var tripleQuotes: [String] = []
        var backtick = false
        var preprocessor = false
        var annotations = Annotations.none
        /// Words after which the next name is a function being defined.
        var definers: Set<String> = []
        var stringPrefixes = false
        var dollar = false
    }

    private static func words(_ text: String) -> Set<String> { Set(text.split(whereSeparator: { $0 == " " || $0 == "\n" }).map(String.init)) }

    private static let rules: [String: Rules] = [
        "python": Rules(
            keywords: words("False None True and as assert async await break class continue def del elif else except finally for from global if import in is lambda nonlocal not or pass raise return try while with yield self cls"),
            hashComments: true, tripleQuotes: ["\"\"\"", "'''"], annotations: .python, definers: ["def"], stringPrefixes: true),
        "java": Rules(
            keywords: words("""
                abstract assert boolean break byte case catch char class const continue default do double else enum extends final finally float for goto if \
                implements import instanceof int interface long native new package private protected public return short static strictfp super switch \
                synchronized this throw throws transient try var void volatile while record yield null true false
                """),
            capitalisedTypes: true, slashComments: true, tripleQuotes: ["\"\"\""], annotations: .java, dollar: true),
        "cpp": Rules(
            keywords: words("""
                alignas alignof and auto bool break case catch char class const consteval constexpr const_cast continue decltype default delete do double \
                dynamic_cast else enum explicit export extern false final float for friend goto if inline int long mutable namespace new noexcept not nullptr \
                operator or override private protected public register reinterpret_cast return short signed sizeof static static_assert static_cast struct \
                switch template this throw true try typedef typeid typename union unsigned using virtual void volatile wchar_t while xor NULL
                """),
            types: words("""
                vector string map set unordered_map unordered_set multiset multimap pair tuple array deque list stack queue priority_queue bitset optional \
                variant function shared_ptr unique_ptr weak_ptr size_t ssize_t int8_t int16_t int32_t int64_t uint8_t uint16_t uint32_t uint64_t string_view \
                ostream istream cout cin cerr
                """),
            capitalisedTypes: true, slashComments: true, preprocessor: true),
        "javascript": Rules(
            keywords: words("""
                async await break case catch class const continue debugger default delete do else export extends false finally for from function if import \
                in instanceof let new null of return static super switch this throw true try typeof undefined var void while with yield interface type enum
                """),
            slashComments: true, backtick: true, definers: ["function"], dollar: true),
    ]

    // MARK: - The lexer

    private struct Lexer {
        let chars: [Character]
        let rules: Rules
        var out = ""
        var i = 0
        var expectName = false

        init(_ code: String, _ rules: Rules) {
            chars = Array(code)
            self.rules = rules
        }

        mutating func run() -> String {
            let n = chars.count
            while i < n {
                let c = chars[i]
                if c.isWhitespace {
                    take(i + 1, nil)
                    continue
                }
                let defining = expectName
                expectName = false
                if rules.hashComments && c == "#" {
                    take(lineEnd(i), "c")
                } else if rules.slashComments && starts("//", at: i) {
                    take(lineEnd(i), "c")
                } else if rules.slashComments && starts("/*", at: i) {
                    var j = i + 2
                    while j < n && !starts("*/", at: j) { j += 1 }
                    take(min(j + 2, n), "c")
                } else if rules.preprocessor && c == "#" && atLineStart(i) {
                    take(lineEnd(i), "p")
                } else if let q = rules.tripleQuotes.first(where: { starts($0, at: i) }) {
                    take(tripleEnd(q, from: i), "s")
                } else if c == "\"" || c == "'" {
                    take(quotedEnd(from: i, multiline: false), "s")
                } else if rules.backtick && c == "`" {
                    take(quotedEnd(from: i, multiline: true), "s")
                } else if c == "@", i + 1 < n, chars[i + 1].isLetter,
                          rules.annotations == .java || (rules.annotations == .python && atLineStart(i)) {
                    var j = i + 1
                    while j < n && (isWordPart(chars[j]) || chars[j] == ".") { j += 1 }
                    take(j, "p")
                } else if c.isASCII && c.isNumber {
                    take(numberEnd(from: i), "n")
                } else if isWordStart(c) {
                    word(defining: defining)
                } else {
                    take(i + 1, nil)
                }
            }
            return out
        }

        private mutating func word(defining: Bool) {
            let n = chars.count
            var end = i + 1
            while end < n && isWordPart(chars[end]) { end += 1 }
            let text = String(chars[i..<end])
            if rules.stringPrefixes, text.count <= 2, "rRbBfFuU".contains(where: { text.contains($0) }),
               text.allSatisfy({ "rRbBfFuU".contains($0) }), end < n, chars[end] == "\"" || chars[end] == "'" {
                if let q = rules.tripleQuotes.first(where: { starts($0, at: end) }) {
                    take(tripleEnd(q, from: end), "s")
                } else {
                    take(quotedEnd(from: end, multiline: false), "s")
                }
                return
            }
            let called = end < n && chars[end] == "("
            let capital = rules.capitalisedTypes && text.first!.isUppercase && text.contains { $0.isLowercase }
            if defining {
                take(end, "f")
            } else if rules.keywords.contains(text) {
                expectName = rules.definers.contains(text)
                take(end, "k")
            } else if rules.types.contains(text) || capital {
                take(end, "t")
            } else if called {
                take(end, "f")
            } else {
                take(end, nil)
            }
        }

        // MARK: Scanning

        private func starts(_ text: String, at index: Int) -> Bool {
            var j = index
            for ch in text {
                guard j < chars.count, chars[j] == ch else { return false }
                j += 1
            }
            return true
        }

        private func lineEnd(_ index: Int) -> Int {
            var j = index
            while j < chars.count && chars[j] != "\n" { j += 1 }
            return j
        }

        private func atLineStart(_ index: Int) -> Bool {
            var j = index - 1
            while j >= 0 && (chars[j] == " " || chars[j] == "\t") { j -= 1 }
            return j < 0 || chars[j] == "\n"
        }

        private func isWordStart(_ c: Character) -> Bool { c.isLetter || c == "_" || (rules.dollar && c == "$") }
        private func isWordPart(_ c: Character) -> Bool { c.isLetter || c.isNumber || c == "_" || (rules.dollar && c == "$") }

        /// After the closing triple quote, or the end of the code.
        private func tripleEnd(_ quote: String, from start: Int) -> Int {
            var j = start + 3
            while j < chars.count {
                if chars[j] == "\\" { j += 2 } else if starts(quote, at: j) { return j + 3 } else { j += 1 }
            }
            return chars.count
        }

        /// After the closing quote. A string on one line stops at the line's end if it was never closed.
        private func quotedEnd(from start: Int, multiline: Bool) -> Int {
            let quote = chars[start]
            var j = start + 1
            while j < chars.count {
                let ch = chars[j]
                if ch == "\\" { j += 2 } else if ch == quote { return j + 1 } else if ch == "\n" && !multiline { return j } else { j += 1 }
            }
            return chars.count
        }

        private func numberEnd(from start: Int) -> Int {
            let n = chars.count
            var j = start
            if starts("0x", at: j) || starts("0X", at: j) || starts("0b", at: j) || starts("0B", at: j) {
                j += 2
                while j < n && (chars[j].isHexDigit || chars[j] == "_") { j += 1 }
            } else {
                while j < n && (chars[j].isASCII && chars[j].isNumber || chars[j] == "_") { j += 1 }
                if j + 1 < n, chars[j] == ".", chars[j + 1].isASCII, chars[j + 1].isNumber {
                    j += 1
                    while j < n && (chars[j].isASCII && chars[j].isNumber || chars[j] == "_") { j += 1 }
                }
                if j < n, chars[j] == "e" || chars[j] == "E" {
                    var k = j + 1
                    if k < n, chars[k] == "+" || chars[k] == "-" { k += 1 }
                    if k < n, chars[k].isASCII, chars[k].isNumber {
                        j = k
                        while j < n && chars[j].isASCII && chars[j].isNumber { j += 1 }
                    }
                }
            }
            // A suffix such as L, f, u or j.
            while j < n && (chars[j].isLetter || chars[j] == "_") { j += 1 }
            return j
        }

        // MARK: Output

        /// Writes `chars[i..<end]` and moves on. A mark is closed at each newline and opened again after it, and
        /// leading spaces stay outside it so the chapter page can still read a line's indent.
        private mutating func take(_ end: Int, _ kind: String?) {
            let text = String(chars[i..<end])
            i = end
            guard let kind else {
                out += MarkdownHTML.escape(text)
                return
            }
            var first = true
            for piece in text.split(separator: "\n", omittingEmptySubsequences: false) {
                if !first { out += "\n" }
                first = false
                let lead = piece.prefix { $0 == " " || $0 == "\t" }
                let body = piece.dropFirst(lead.count)
                out += lead
                if !body.isEmpty { out += "<span class=\"tok-\(kind)\">\(MarkdownHTML.escape(String(body)))</span>" }
            }
        }
    }
}
