import Foundation

/// Searching a project's files as an editor's Search view does: a query with match case, whole word and regex, the hits grouped by
/// file, and a line per hit with the text it was found in. The assistant's lookup (`CodebaseLookup`) scans the files the same way.
///
/// Offsets and lengths are in UTF-16 units, as the editor page counts them.
public enum ProjectSearch {
    public struct Options: Sendable, Hashable {
        public var matchCase: Bool
        public var wholeWord: Bool
        public var regex: Bool

        public init(matchCase: Bool = false, wholeWord: Bool = false, regex: Bool = false) {
            self.matchCase = matchCase; self.wholeWord = wholeWord; self.regex = regex
        }

        /// The options a click on an assistant's search lookup runs its pattern with: the person's own, with regular expression on,
        /// because a lookup's pattern is one. Match case and whole word stay as they were.
        public var forAssistantPattern: Options {
            var options = self
            options.regex = true
            return options
        }
    }

    /// A stretch of a preview to emphasise.
    public struct Span: Sendable, Hashable {
        public var start: Int
        public var length: Int

        public init(start: Int, length: Int) { self.start = start; self.length = length }
    }

    /// A line with at least one hit.
    public struct Match: Sendable, Hashable {
        /// 1-based.
        public var line: Int
        /// Where the line's first hit starts, and how long it is: what the editor selects.
        public var column: Int
        public var length: Int
        /// The line as the list shows it: its indent dropped, and cut to `previewLength` around the first hit.
        public var preview: String
        /// The hits within `preview`.
        public var spans: [Span]

        public init(line: Int, column: Int, length: Int, preview: String, spans: [Span]) {
            self.line = line; self.column = column; self.length = length; self.preview = preview; self.spans = spans
        }
    }

    /// One file's lines with hits.
    public struct FileMatches: Sendable, Hashable, Identifiable {
        public var path: String
        public var matches: [Match]
        /// Every hit in the file, those past the cap too.
        public var count: Int

        public init(path: String, matches: [Match], count: Int) { self.path = path; self.matches = matches; self.count = count }

        public var id: String { path }
        /// "Clinic.java".
        public var name: String { path.split(separator: "/").last.map(String.init) ?? path }
        /// "src/main/java", or "" for a file at the top.
        public var folder: String { path.split(separator: "/").dropLast().joined(separator: "/") }
    }

    public struct Results: Sendable, Hashable {
        public var files: [FileMatches]
        /// Every hit, those past the cap too.
        public var total: Int
        /// Every file with a hit, those past the cap too.
        public var fileCount: Int
        /// More lines had hits than are listed.
        public var capped: Bool
        /// Why nothing could be searched: a pattern that isn't a regular expression.
        public var problem: String?

        public init(files: [FileMatches] = [], total: Int = 0, fileCount: Int = 0, capped: Bool = false, problem: String? = nil) {
            self.files = files; self.total = total; self.fileCount = fileCount; self.capped = capped; self.problem = problem
        }

        /// "12 results in 3 files", "No results", or the problem.
        public var summary: String {
            if let problem { return problem }
            if total == 0 { return "No results" }
            return "\(total) \(total == 1 ? "result" : "results") in \(fileCount) \(fileCount == 1 ? "file" : "files")"
        }

        /// "3 usages in 2 files" or "No usages", for Find usages' list.
        public var usageSummary: String {
            if total == 0 { return "No usages" }
            return "\(total) \(total == 1 ? "usage" : "usages") in \(fileCount) \(fileCount == 1 ? "file" : "files")"
        }

        /// The line under the summary when the list was cut: what was kept, and what to do.
        public var cappedNote: String? {
            capped ? "Only the first \(ProjectSearch.maxLines) lines are listed. Narrow the search to see the rest." : nil
        }
    }

    /// The most lines listed.
    public static let maxLines = 500
    /// The longest preview, and how much of the line before the first hit it keeps when it has to cut.
    public static let previewLength = 200
    static let previewLead = 10

    /// The regular expression a query and its options stand for; nil for an empty query or a pattern that isn't one.
    public static func expression(_ query: String, _ options: Options) -> NSRegularExpression? {
        guard !query.isEmpty else { return nil }
        var pattern = options.regex ? query : NSRegularExpression.escapedPattern(for: query)
        if options.wholeWord { pattern = "(?<!\\w)(?:" + pattern + ")(?!\\w)" }
        return try? NSRegularExpression(pattern: pattern, options: options.matchCase ? [] : [.caseInsensitive])
    }

    /// How long a search may take before it stops: a pattern that backtracks without end would otherwise never finish.
    public static let budget: TimeInterval = 2
    static let tooLong = "The search took too long"

    /// Searches `files` (path to text) for `query`. The files come in path order, and a line is listed once with every hit in it. A
    /// hit of no length (`^$`) is no hit here. It stops, saying so, after `budget` seconds or when its task is cancelled.
    public static func run(_ query: String, options: Options = Options(), files: [String: String], limit: Int = maxLines,
                           budget: TimeInterval = budget) -> Results {
        guard !query.isEmpty else { return Results() }
        guard let regex = expression(query, options) else { return Results(problem: "Not a valid regular expression") }
        let deadline = Date().addingTimeInterval(budget)
        var results = Results()
        var lines = 0
        var current: FileMatches?
        func close() {
            if let file = current { results.files.append(file) }
            current = nil
        }
        let finished = scan(regex, files: files, stop: { Date() > deadline || Task.isCancelled }) { path, index, text, found in
            let ranges = found.filter { $0.length > 0 }
            guard !ranges.isEmpty else { return }
            if current?.path != path {
                if current?.matches.isEmpty == false { close() } else { current = nil }
                current = FileMatches(path: path, matches: [], count: 0)
                results.fileCount += 1
            }
            current?.count += ranges.count
            results.total += ranges.count
            if lines < limit {
                current?.matches.append(listing(line: index + 1, text: text, ranges: ranges))
                lines += 1
            } else {
                results.capped = true
            }
        }
        guard finished else { return Results(problem: tooLong) }
        if current?.matches.isEmpty == false { close() }
        return results
    }

    /// Every line of `files` that `regex` matches at all, file by file in path order: its path, its 0-based index, its text and the
    /// matches in it (UTF-16 ranges, an empty one for a match of no length, as `^$` makes). The lookup counts such a line; the Search
    /// view skips the empty ranges. False when `stop` said to stop, which it is asked while a match is under way too.
    @discardableResult
    static func scan(_ regex: NSRegularExpression, files: [String: String], include: (String) -> Bool = { _ in true },
                     stop: () -> Bool = { false },
                     visit: (_ path: String, _ index: Int, _ text: String, _ ranges: [NSRange]) -> Void) -> Bool {
        for path in files.keys.sorted() where include(path) {
            for (index, text) in CodebaseLookup.lines(of: files[path] ?? "").enumerated() {
                var ranges: [NSRange] = []
                var stopped = false
                let all = NSRange(location: 0, length: (text as NSString).length)
                regex.enumerateMatches(in: text, options: .reportProgress, range: all) { result, _, halt in
                    if let result { ranges.append(result.range) }
                    if stop() { stopped = true; halt.pointee = true }
                }
                if stopped { return false }
                if !ranges.isEmpty { visit(path, index, text, ranges) }
            }
        }
        return true
    }

    /// A use of a name the editor page found for Find usages: its file, its 1-based line, where it starts in the line and how long it
    /// is (UTF-16 units), and the line's text as the page has it now.
    public struct Usage: Sendable, Hashable {
        public var path: String
        public var line: Int
        public var column: Int
        public var length: Int
        public var text: String

        public init(path: String, line: Int, column: Int, length: Int, text: String) {
            self.path = path; self.line = line; self.column = column; self.length = length; self.text = text
        }
    }

    /// The Search view's list for Find usages: the uses grouped by file in path order, a line listed once with every use in it, cut at
    /// `limit` lines as a search is.
    public static func usages(_ found: [Usage], limit: Int = maxLines) -> Results {
        var results = Results()
        var lines = 0
        let byPath = Dictionary(grouping: found.filter { $0.length > 0 }, by: \.path)
        for path in byPath.keys.sorted() {
            let uses = byPath[path] ?? []
            var file = FileMatches(path: path, matches: [], count: uses.count)
            let byLine = Dictionary(grouping: uses, by: \.line)
            for line in byLine.keys.sorted() {
                let onLine = (byLine[line] ?? []).sorted { $0.column < $1.column }
                guard lines < limit else { results.capped = true; break }
                let ranges = onLine.map { NSRange(location: $0.column, length: $0.length) }
                file.matches.append(listing(line: line, text: onLine[0].text, ranges: ranges))
                lines += 1
            }
            results.total += uses.count
            results.fileCount += 1
            if !file.matches.isEmpty { results.files.append(file) }
        }
        return results
    }

    /// A line's listing: the indent dropped, cut around the first hit when it is long, and the hits moved to match.
    static func listing(line: Int, text: String, ranges: [NSRange]) -> Match {
        let units = Array(text.utf16)
        var start = 0
        while start < units.count, units[start] == 0x20 || units[start] == 0x09 { start += 1 }
        let first = ranges[0]
        var prefix = ""
        if first.location - start > previewLead * 2 {
            start = first.location - previewLead
            prefix = "…"
        }
        start = min(start, first.location)
        if start > 0, start < units.count, UTF16.isTrailSurrogate(units[start]) { start -= 1 }
        var end = min(units.count, start + previewLength)
        var suffix = ""
        if end < units.count {
            if UTF16.isTrailSurrogate(units[end]) { end -= 1 }
            suffix = "…"
        }
        let shift = prefix.utf16.count - start
        let spans = ranges.compactMap { range -> Span? in
            let from = max(range.location, start), to = min(range.location + range.length, end)
            return to > from ? Span(start: from + shift, length: to - from) : nil
        }
        let preview = prefix + String(decoding: units[start..<end], as: UTF16.self) + suffix
        return Match(line: line, column: first.location, length: first.length, preview: preview, spans: spans)
    }
}

/// Go to file: a project's paths ranked against a few typed letters, as an editor's quick open ranks them. The letters are found in
/// order, the file's own name first, and runs, word starts and an early first letter score higher.
public enum QuickOpen {
    /// The most paths listed.
    public static let maxResults = 50

    /// `paths` ranked for `query`. An empty query keeps the order given (the caller puts the open files first).
    public static func rank(_ query: String, paths: [String], limit: Int = maxResults) -> [String] {
        let wanted = query.filter { !$0.isWhitespace }
        guard !wanted.isEmpty else { return Array(paths.prefix(limit)) }
        let scored = paths.compactMap { path in score(wanted, path: path).map { (path, $0) } }
        // Ties go to the shorter name, then the shorter path: `Booking.java` before `BookingTest.java`.
        func nameLength(_ path: String) -> Int { (path.split(separator: "/").last.map(String.init) ?? path).utf16.count }
        return scored.sorted { a, b in
            if a.1 != b.1 { return a.1 > b.1 }
            if nameLength(a.0) != nameLength(b.0) { return nameLength(a.0) < nameLength(b.0) }
            if a.0.utf16.count != b.0.utf16.count { return a.0.utf16.count < b.0.utf16.count }
            return a.0 < b.0
        }
        .prefix(limit).map(\.0)
    }

    /// How well `query` fits `path`; nil when its letters aren't all in it, in order. A query with a `/` is matched on the whole
    /// path; otherwise the name is tried first and wins by a wide margin.
    static func score(_ query: String, path: String) -> Int? {
        let name = path.split(separator: "/").last.map(String.init) ?? path
        if !query.contains("/"), let inName = fit(query, in: name) {
            var score = 1000 + inName
            let lowerName = name.lowercased(), lowerQuery = query.lowercased()
            let stem = lowerName.split(separator: ".").first.map(String.init) ?? lowerName
            if stem == lowerQuery || lowerName == lowerQuery { score += 100 } else if lowerName.hasPrefix(lowerQuery) { score += 50 }
            return score
        }
        return fit(query, in: path)
    }

    /// The letters of `query` found in order in `text`, case aside, each placed as early as it can be; nil when one is missing.
    static func fit(_ query: String, in text: String) -> Int? {
        let letters = Array(query.lowercased().utf16)
        let original = Array(text.utf16)
        let lower = Array(text.lowercased().utf16)
        guard lower.count == original.count else { return nil }
        var score = 0
        var at = 0
        var previous = -2
        for letter in letters {
            guard let found = lower[at...].firstIndex(of: letter) else { return nil }
            score += 1
            if found == previous + 1 { score += 5 }
            if isWordStart(found, original) { score += 8 }
            if found == 0 { score += 10 }
            previous = found
            at = found + 1
        }
        return score
    }

    /// The first letter, one after a separator, or a capital after a small letter (`Booking` in `ClinicBooking`).
    static func isWordStart(_ index: Int, _ units: [UInt16]) -> Bool {
        guard index > 0 else { return true }
        let before = units[index - 1], here = units[index]
        if "/._- ".utf16.contains(before) { return true }
        return (0x61...0x7A).contains(before) && (0x41...0x5A).contains(here)
    }
}
