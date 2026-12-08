import Foundation

/// A place in the project an assistant reply points at: a file, and the line or lines when it gives them. The room draws each as a
/// link that opens the file with those lines marked.
///
/// A reply cites code as `path:12`, `path:12-40` (an en dash too), `path#L12-L40`, `path line 12`, `path, lines 12–40` or
/// `path (lines 12–40)`, or names the file alone, in plain text or inside backticks. The path is the project's, or a part of it that
/// ends one file's path only, down to a bare file name; a name no file has, or that two files share, stays plain text.
public struct CodebaseCitation: Sendable, Hashable {
    /// The project's path for the file.
    public var path: String
    /// The cited lines, 1-based and inclusive; nil when the reply names the file alone.
    public var first: Int?
    public var last: Int?
    /// The citation as the reply wrote it, backticks and all.
    public var written: String

    public init(path: String, first: Int? = nil, last: Int? = nil, written: String = "") {
        self.path = path
        if let first {
            let last = last ?? first
            self.first = min(first, last)
            self.last = max(first, last)
        }
        self.written = written
    }

    /// The cited lines, when there are some.
    public var lines: CodebaseLines? { first.map { CodebaseLines(path: path, first: $0, last: last ?? $0) } }

    // MARK: - Links

    /// The scheme of a citation's link.
    public static let scheme = "opengrind-cite"

    /// The link the room draws it with: `opengrind-cite:src/a.py#L12-40`, the path's other characters percent-encoded.
    public var link: String {
        var out = Self.scheme + ":" + Self.encoded(path)
        if let first, let last { out += first == last ? "#L\(first)" : "#L\(first)-\(last)" }
        return out
    }

    /// The citation a link stands for; nil for any other link.
    public init?(link: String) {
        guard link.hasPrefix(Self.scheme + ":") else { return nil }
        let rest = link.dropFirst(Self.scheme.count + 1)
        let parts = rest.split(separator: "#", maxSplits: 1, omittingEmptySubsequences: false)
        guard let path = String(parts[0]).removingPercentEncoding, !path.isEmpty else { return nil }
        guard parts.count == 2 else {
            self.init(path: path)
            return
        }
        let fragment = parts[1]
        guard fragment.hasPrefix("L") else { return nil }
        let numbers = fragment.dropFirst().split(separator: "-", omittingEmptySubsequences: false).map { Int($0) }
        guard (1...2).contains(numbers.count), let first = numbers[0], first > 0 else { return nil }
        guard numbers.count == 1 || numbers[1].map({ $0 > 0 }) == true else { return nil }
        self.init(path: path, first: first, last: numbers.count == 2 ? numbers[1] : first)
    }

    static func encoded(_ path: String) -> String {
        var out = ""
        for byte in path.utf8 {
            let c = Character(Unicode.Scalar(byte))
            if byte < 128, c.isLetter || c.isNumber || "-._~/".contains(c) {
                out.append(c)
            } else {
                out += String(format: "%%%02X", byte)
            }
        }
        return out
    }

    // MARK: - Finding them

    // 1: an opening backtick; 2: the path; 3, 4: `:12-40` or `#L12-L40`; 5: the closing backtick; 6, 7: ` (lines 12–40)`;
    // 8, 9: ` lines 12–40`.
    private static let pattern: NSRegularExpression = {
        let range = "[ \\t]?[-\\u2013\\u2014][ \\t]?"
        let lines = "(?:lines?|L)[ \\t]?"
        let path = "(?:[\\w.-]+/)*[\\w-]+(?:\\.[\\w-]+)*"
        let inner = "(?:(?::|#L)([0-9]+)(?:\(range)L?([0-9]+))?)?"
        let after = "(?:,?[ \\t]+(?:\\(\(lines)([0-9]+)(?:\(range)([0-9]+))?\\)|\(lines)([0-9]+)(?:\(range)([0-9]+))?))?"
        return try! NSRegularExpression(pattern: "(?<![\\w./`-])(`?)(\(path))\(inner)(\\1)(?![\\w`])\(after)(?![0-9])")
    }()

    private static let codeSpan = try! NSRegularExpression(pattern: "`[^`\\n]+`")
    private static let markdownLink = try! NSRegularExpression(pattern: "\\[[^\\]\\n]*\\]\\([^)\\n]*\\)")

    /// The citations in a reply's prose, in order, each time it is written. Lines inside fenced code blocks are left alone, and so
    /// are links the reply wrote itself and code spans that hold more than a citation.
    public static func find(in text: String, files: [String]) -> [CodebaseCitation] {
        var out: [CodebaseCitation] = []
        let project = Set(files)
        forEachProseLine(text) { line in
            out += matches(in: line, project: project).map(\.citation)
            return line
        }
        return out
    }

    /// The reply with each citation in its prose made a Markdown link to it, the words kept as written.
    public static func linked(_ text: String, files: [String]) -> String {
        let project = Set(files)
        return forEachProseLine(text) { line in
            let found = matches(in: line, project: project)
            guard !found.isEmpty else { return line }
            let ns = line as NSString
            var out = ""
            var at = 0
            for match in found {
                out += ns.substring(with: NSRange(location: at, length: match.range.location - at))
                out += "[\(linkText(match.citation.written))](\(match.citation.link))"
                at = match.range.location + match.range.length
            }
            return out + ns.substring(from: at)
        }
    }

    /// A citation's words as a link's text: outside a code span, the characters Markdown would read as emphasis, a link or an escape
    /// are escaped, so `src/__init__.py:3` reads as written.
    static func linkText(_ written: String) -> String {
        var out = ""
        var inCode = false
        for c in written {
            if c == "`" { inCode.toggle() }
            if !inCode, "\\_*[]".contains(c) { out.append("\\") }
            out.append(c)
        }
        return out
    }

    /// Each line outside fenced code blocks through `body`; the lines joined again.
    @discardableResult
    private static func forEachProseLine(_ text: String, _ body: (String) -> String) -> String {
        var fence: String?
        var out: [String] = []
        for line in text.split(separator: "\n", omittingEmptySubsequences: false).map(String.init) {
            let trimmed = line.drop { $0 == " " }
            if let open = fence {
                if trimmed.hasPrefix(open) { fence = nil }
                out.append(line)
            } else if trimmed.hasPrefix("```") || trimmed.hasPrefix("~~~") {
                fence = String(trimmed.prefix(3))
                out.append(line)
            } else {
                out.append(body(line))
            }
        }
        return out.joined(separator: "\n")
    }

    private static func matches(in line: String, project: Set<String>) -> [(range: NSRange, citation: CodebaseCitation)] {
        let ns = line as NSString
        let whole = NSRange(location: 0, length: ns.length)
        let spans = codeSpan.matches(in: line, range: whole).map(\.range)
        let links = markdownLink.matches(in: line, range: whole).map(\.range)
        func overlaps(_ a: NSRange, _ b: NSRange) -> Bool { a.location < b.location + b.length && b.location < a.location + a.length }
        // A number too large for an Int is no number.
        func number(_ match: NSTextCheckingResult, _ group: Int) -> Int? {
            let r = match.range(at: group)
            return r.location == NSNotFound ? nil : Int(ns.substring(with: r))
        }
        var out: [(NSRange, CodebaseCitation)] = []
        for match in pattern.matches(in: line, range: whole) {
            let written = ns.substring(with: match.range(at: 2))
            guard written.contains(".") || written.contains("/"), let path = resolve(written, in: project) else { continue }
            guard !links.contains(where: { overlaps($0, match.range) }) else { continue }
            let open = match.range(at: 1), close = match.range(at: 5)
            let quoted = NSRange(location: open.location, length: close.location + close.length - open.location)
            if open.length > 0 {
                // In backticks: the code span must be the citation itself.
                guard spans.contains(quoted) else { continue }
            } else if spans.contains(where: { overlaps($0, match.range) }) {
                continue
            }
            let groups = [(3, 4), (6, 7), (8, 9)]
            guard let (from, to) = groups.lazy.compactMap({ g in number(match, g.0).map { ($0, number(match, g.1)) } }).first else {
                out.append((match.range, CodebaseCitation(path: path, written: ns.substring(with: match.range))))
                continue
            }
            guard from > 0, (to ?? from) > 0 else { continue }
            out.append((match.range, CodebaseCitation(path: path, first: from, last: to ?? from, written: ns.substring(with: match.range))))
        }
        return out.map { (range: $0.0, citation: $0.1) }
    }

    /// The project's path for a path as a reply writes it: itself, or the one file whose path ends with it.
    public static func resolve(_ written: String, in files: Set<String>) -> String? {
        var path = written
        while path.hasPrefix("./") { path.removeFirst(2) }
        while path.hasPrefix("/") { path.removeFirst() }
        if files.contains(path) { return path }
        let ending = files.filter { $0.hasSuffix("/" + path) }
        return ending.count == 1 ? ending.first : nil
    }

    // MARK: - Lookups

    /// What a read lookup gave back, as a citation: nil for a search, or a read that gave nothing.
    public static func of(_ lookup: CodebaseLookup, files: [String]) -> CodebaseCitation? {
        guard case .read(let asked, _, _) = lookup.request, lookup.problem == nil, let from = lookup.from, let to = lookup.to,
              let path = resolve(asked, in: Set(files)) else { return nil }
        return CodebaseCitation(path: path, first: from, last: to, written: lookup.summary)
    }

    /// The lookup's line as the chat shows it, a read's file and lines made a link to them, and a search's pattern a link that
    /// searches for it: "Read [Counter.java, lines 215–260](…)", "Searched for [`total`](…) in `*.py` · 15 results".
    public static func linkedSummary(_ lookup: CodebaseLookup, files: [String]) -> String {
        let summary = lookup.summary
        if case .search(let pattern, let glob) = lookup.request, let link = searchLink(of: lookup) {
            let head = "Searched for `\(pattern)`" + (glob.map { " in `\($0)`" } ?? "")
            guard summary.hasPrefix(head) else { return summary }
            return "Searched for [`\(pattern)`](\(link))" + summary.dropFirst("Searched for `\(pattern)`".count)
        }
        guard let citation = of(lookup, files: files), summary.hasPrefix("Read ") else { return summary }
        return "Read [\(summary.dropFirst(5))](\(citation.link))"
    }

    // MARK: - Search lookups

    /// The scheme of a search lookup's link.
    public static let searchScheme = "opengrind-search"

    /// The link a search lookup's pattern is drawn with: `opengrind-search:total`, the pattern's other characters percent-encoded.
    /// Nil for a lookup that isn't a search, and for a pattern that can't sit in a code span (a backtick or a line break in it).
    public static func searchLink(of lookup: CodebaseLookup) -> String? {
        guard case .search(let pattern, let glob) = lookup.request else { return nil }
        let plain = { (word: String) in !word.contains("`") && !word.contains(where: \.isNewline) }
        guard !pattern.isEmpty, plain(pattern), glob.map(plain) ?? true else { return nil }
        return searchScheme + ":" + encoded(pattern)
    }

    /// The pattern a search lookup's link stands for; nil for any other link.
    public static func searchPattern(link: String) -> String? {
        guard link.hasPrefix(searchScheme + ":"), let pattern = String(link.dropFirst(searchScheme.count + 1)).removingPercentEncoding,
              !pattern.isEmpty else { return nil }
        return pattern
    }
}
