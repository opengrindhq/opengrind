import Foundation

/// One lookup the assistant made while it answered: the line it wrote, what it was given back, and how the chat names it.
///
/// No model route has tool calls, so the assistant looks things up in plain text: a reply that starts with lines of the form
/// `LOOKUP search <regex> [in <glob>]` or `LOOKUP read <path> [<from>-<to>]` asks for those lookups, at most `maxPerReply` of them,
/// and anything after them is dropped (the room stops reading the reply there). The room runs them on the project as it is now,
/// never on anything else, and sends their results back together as the next message.
public struct CodebaseLookup: Codable, Sendable, Hashable {
    public enum Tool: String, Codable, Sendable, Hashable { case search, read }

    /// What a lookup line asks for.
    public enum Request: Sendable, Hashable {
        case search(pattern: String, glob: String?)
        case read(path: String, from: Int?, to: Int?)
        /// A line that starts as a lookup but asks for nothing the room can do.
        case unknown

        public var tool: Tool? {
            switch self {
            case .search: .search
            case .read: .read
            case .unknown: nil
            }
        }

        /// The line that asks for it, as the protocol writes one.
        public var line: String {
            switch self {
            case .search(let pattern, let glob): "LOOKUP search \(pattern)" + (glob.map { " in \($0)" } ?? "")
            case .read(let path, let from, let to): "LOOKUP read \(path)" + (from.map { " \($0)" + (to.map { "-\($0)" } ?? "") } ?? "")
            case .unknown: "LOOKUP"
            }
        }
    }

    /// The lookup line as the model wrote it, trimmed: what later requests send back as its message.
    public var line: String
    /// What the model was given back.
    public var result: String
    /// A search's matches, or the lines a read gave back.
    public var results: Int
    /// Why it gave nothing, in a few words for the chat; nil when it worked.
    public var problem: String?
    /// The lines a read gave back.
    public var from: Int?
    public var to: Int?
    /// Its work log line; nil for a line that asked for nothing the room can do, which isn't logged.
    public var logLine: Int?
    /// Which reply of the answer asked for it, from 1: lookups of one round were asked in one reply and answered in one message.
    /// Nil in turns saved before a reply could ask for several, where each lookup was its own round.
    public var round: Int?

    public init(
        line: String, result: String, results: Int, problem: String? = nil, from: Int? = nil, to: Int? = nil, logLine: Int? = nil,
        round: Int? = nil
    ) {
        self.line = line; self.result = result; self.results = results; self.problem = problem; self.from = from; self.to = to
        self.logLine = logLine; self.round = round
    }

    /// What the line asks for.
    public var request: Request { Self.parse(line) ?? .unknown }

    /// Whether it spent one of the answer's lookups: a line that asks for nothing the room can do doesn't.
    public var counts: Bool { request.tool != nil }

    /// The most lookups for one answer, and the most replies of one answer that ask for lookups.
    public static let maxLookups = 8
    /// The most lookups one reply may ask for; they run together and their results go back in one message.
    public static let maxPerReply = 3
    /// The most matches a search gives back.
    public static let maxMatches = 50
    /// The most characters of a matched line a search gives back.
    public static let maxLineCharacters = 200
    static let mark = "LOOKUP "

    // MARK: - Reading a reply

    /// The first lookup a reply asks for; nil when the reply is an answer.
    public static func parse(_ reply: String) -> Request? {
        guard let line = lookupLines(reply).first else { return nil }
        let rest = line.dropFirst(mark.count).trimmingCharacters(in: .whitespaces)
        let tool = rest.prefix { $0 != " " }
        let argument = rest.dropFirst(tool.count).trimmingCharacters(in: .whitespaces)
        switch tool {
        case "search":
            var pattern = argument
            var glob: String?
            if let at = argument.range(of: " in ", options: .backwards) {
                let after = argument[at.upperBound...].trimmingCharacters(in: .whitespaces)
                if !after.isEmpty, !after.contains(" ") {
                    glob = unquoted(after)
                    pattern = String(argument[..<at.lowerBound])
                }
            }
            pattern = unquoted(pattern.trimmingCharacters(in: .whitespaces))
            return pattern.isEmpty ? .unknown : .search(pattern: pattern, glob: glob.flatMap { $0.isEmpty ? nil : $0 })
        case "read":
            var words = argument.split(separator: " ").map(String.init)
            var from: Int?, to: Int?
            if words.count > 1, let range = lineRange(words[words.count - 1]) {
                (from, to) = range
                words.removeLast()
            }
            let path = unquoted(words.joined(separator: " "))
            return path.isEmpty ? .unknown : .read(path: path, from: from, to: to)
        default:
            return .unknown
        }
    }

    /// The lookup lines a reply asks for, trimmed, in order; empty when the reply is an answer. A reply that starts with lookup
    /// lines asks for them, up to the first line that isn't one, and the rest is dropped. Models also write a short sentence first
    /// ("I'll read the service.") and the lookups last, against the prompt: a reply that ends with lookup lines after at most
    /// `prefaceLines` lines of prose and no code asks for them too, its sentence dropped. The room runs at most `maxPerReply`.
    public static func lookupLines(_ reply: String) -> [String] {
        let lines = CodebaseReply.normalized(reply).split(separator: "\n").map { $0.trimmingCharacters(in: .whitespaces) }.filter { !$0.isEmpty }
        guard let start = lines.firstIndex(where: { $0.hasPrefix(mark) }) else { return [] }
        let block = Array(lines[start...].prefix { $0.hasPrefix(mark) })
        if start == 0 { return block }
        guard start <= prefaceLines, start + block.count == lines.count,
              !lines[..<start].contains(where: { $0.hasPrefix("```") || $0.hasPrefix("~~~") }) else { return [] }
        return block
    }

    /// Whether a reply still streaming has asked for all it will: it starts with whole lookup lines, and then a line has begun
    /// that is no lookup, or one has begun after `maxPerReply` of them (so the room can say the rest weren't run). The room stops
    /// reading it there, so nothing after the lookups is waited for.
    public static func lookupsComplete(_ partial: String) -> Bool {
        let text = String(CodebaseReply.normalized(partial).drop { $0.isWhitespace })
        guard text.hasPrefix(mark) else { return false }
        var lines = text.split(separator: "\n", omittingEmptySubsequences: false).map { $0.trimmingCharacters(in: .whitespaces) }
        // The last piece is the line still being written; it is empty when the text ends with a line break.
        let open = lines.removeLast()
        let whole = lines.filter { !$0.isEmpty }
        if whole.contains(where: { !$0.hasPrefix(mark) }) || whole.count > maxPerReply { return true }
        // Enough of the open line to tell whether it is a lookup.
        let told = open.count >= mark.count || (!open.isEmpty && !mark.hasPrefix(open))
        guard !whole.isEmpty, told else { return false }
        return whole.count >= maxPerReply || !open.hasPrefix(mark)
    }

    /// The most lines of prose before a lookup line that still make the reply a lookup.
    static let prefaceLines = 2

    /// Whether a reply still streaming may turn out to be a lookup: the room shows nothing of it until it knows.
    public static func mayBeLookup(_ partial: String) -> Bool {
        let text = String(CodebaseReply.normalized(partial).drop { $0.isWhitespace })
        return text.count < mark.count ? mark.hasPrefix(text) : text.hasPrefix(mark)
    }

    /// `12-40`, `12–40` or `12`.
    static func lineRange(_ word: String) -> (Int, Int?)? {
        let parts = word.replacingOccurrences(of: "–", with: "-").split(separator: "-", omittingEmptySubsequences: false)
        guard (1...2).contains(parts.count), let from = Int(parts[0]), from >= 0 else { return nil }
        if parts.count == 1 { return (from, nil) }
        guard let to = Int(parts[1]) else { return nil }
        return (from, to)
    }

    /// A word without the quotes or backticks a model may put around it.
    static func unquoted(_ word: String) -> String {
        for mark in ["`", "\"", "'"] where word.count >= 2 && word.hasPrefix(mark) && word.hasSuffix(mark) {
            return String(word.dropFirst().dropLast())
        }
        return word
    }

    // MARK: - Running a round

    /// How many replies asked for `lookups`: a lookup with no round was a reply of its own.
    public static func rounds(_ lookups: [CodebaseLookup]) -> Int {
        var count = 0
        var last: Int?
        for lookup in lookups {
            if lookup.round == nil || lookup.round != last { count += 1 }
            last = lookup.round
        }
        return count
    }

    /// Whether an answer's lookups are spent: `maxLookups` lookups made, or `maxLookups` replies that asked for some. A line that
    /// asks for nothing the room can do spends no lookup, but its reply is one of the rounds, so such lines can't go on forever.
    public static func spent(_ lookups: [CodebaseLookup]) -> Bool {
        lookups.filter(\.counts).count >= maxLookups || rounds(lookups) >= maxLookups
    }

    /// Runs one reply's lookup lines after an answer's `earlier` lookups, as its next round: at most `maxPerReply`, and no more
    /// than the lookups left. The last result says when the others weren't run, and, with `spentNote`, when this round spent the
    /// answer's lookups.
    public static func runRound(
        _ lines: [String], after earlier: [CodebaseLookup], in project: BuildProject, readLines: Int, spentNote: String?
    ) -> [CodebaseLookup] {
        let number = rounds(earlier) + 1
        var left = maxLookups - earlier.filter(\.counts).count
        var out: [CodebaseLookup] = []
        for line in lines.prefix(maxPerReply) {
            let request = parse(line) ?? .unknown
            if request.tool != nil {
                guard left > 0 else { break }
                left -= 1
            }
            var lookup = run(request, line: line, in: project, readLines: readLines)
            lookup.round = number
            out.append(lookup)
        }
        guard !out.isEmpty else { return out }
        if spent(earlier + out) {
            if let spentNote { out[out.count - 1].result += "\n\n" + spentNote }
        } else if lines.count > out.count {
            out[out.count - 1].result += "\n\n(Only the first \(maxPerReply) lookups of a reply are run. Ask again for the rest if you still need them.)"
        }
        return out
    }

    // MARK: - Running one

    /// Runs `request` on `project` as it is now: only the project's files, nothing else, ever. A read gives at most `readLines`
    /// lines. A bad pattern or path gives a short error as the result.
    public static func run(_ request: Request, line written: String? = nil, in project: BuildProject, readLines: Int) -> CodebaseLookup {
        let line = written ?? request.line
        switch request {
        case .search(let pattern, let glob):
            return search(pattern: pattern, glob: glob, line: line, in: project)
        case .read(let path, let from, let to):
            return read(path: path, from: from, to: to, line: line, in: project, limit: readLines)
        case .unknown:
            return CodebaseLookup(
                line: line, result: "Error: `\(line)` is not a lookup, so it didn't count. Write `LOOKUP search <regex> [in <glob>]` or `LOOKUP read <path> [<from>-<to>]`, each on a line of its own, as the whole reply.",
                results: 0, problem: "not a lookup it can make")
        }
    }

    static func search(pattern: String, glob: String?, line: String, in project: BuildProject) -> CodebaseLookup {
        let regex: NSRegularExpression
        do {
            regex = try NSRegularExpression(pattern: pattern)
        } catch {
            return CodebaseLookup(line: line, result: "Error: `\(pattern)` is not a valid regular expression.", results: 0, problem: "not a valid pattern")
        }
        let matcher = glob.map(GlobMatcher.init)
        var matches: [String] = []
        var total = 0
        // The Search view's scan: a line is one match however many hits it has.
        ProjectSearch.scan(regex, files: project.files, include: { matcher?.matches($0) ?? true }) { path, n, text, _ in
            total += 1
            if matches.count < maxMatches { matches.append("\(path):\(n + 1): \(shortened(text))") }
        }
        let scope = glob.map { " in files matching `\($0)`" } ?? ""
        let result: String
        if total == 0 {
            result = "No matches for `\(pattern)`\(scope)."
        } else {
            let head = total > maxMatches
                ? "\(total) matches for `\(pattern)`\(scope); the first \(maxMatches):"
                : "\(total) \(total == 1 ? "match" : "matches") for `\(pattern)`\(scope):"
            result = ([head] + matches).joined(separator: "\n")
        }
        return CodebaseLookup(line: line, result: result, results: total)
    }

    static func read(path asked: String, from: Int?, to: Int?, line: String, in project: BuildProject, limit: Int) -> CodebaseLookup {
        guard let path = resolve(asked, in: project), let text = project.files[path] else {
            let name = asked.split(separator: "/").last.map(String.init) ?? asked
            let alike = project.files.keys.sorted().filter { $0.split(separator: "/").last.map(String.init) == name }.prefix(3)
            let hint = alike.isEmpty ? " Paths are as the file list gives them." : " Did you mean \(alike.joined(separator: ", "))?"
            return CodebaseLookup(line: line, result: "Error: there is no file `\(asked)`.\(hint)", results: 0, problem: "no such file")
        }
        let all = lines(of: text)
        guard !all.isEmpty else { return CodebaseLookup(line: line, result: "\(path) is empty.", results: 0, from: nil, to: nil) }
        let first = max(from ?? 1, 1)
        guard first <= all.count else {
            return CodebaseLookup(
                line: line, result: "Error: \(path) has \(all.count) lines, so there is no line \(first).", results: 0,
                problem: "past the end of the file")
        }
        let asked = min(max(to ?? all.count, first), all.count)
        let last = min(asked, first + limit - 1)
        let body = (first...last).map { "\($0): \(all[$0 - 1])" }
        var result = ["\(path), lines \(first)-\(last) of \(all.count):"] + body
        if last < asked { result.append("(Cut at \(limit) lines. Read from line \(last + 1) for more.)") }
        return CodebaseLookup(line: line, result: result.joined(separator: "\n"), results: body.count, from: first, to: last)
    }

    /// The project's path for `asked`: itself, or the one file whose path ends with it.
    static func resolve(_ asked: String, in project: BuildProject) -> String? {
        var path = asked
        while path.hasPrefix("./") { path.removeFirst(2) }
        while path.hasPrefix("/") { path.removeFirst() }
        if project.files[path] != nil { return path }
        let ending = project.files.keys.filter { $0.hasSuffix("/" + path) }
        return ending.count == 1 ? ending[0] : nil
    }

    /// A file's lines, a last line break making no empty line after it.
    public static func lines(of raw: String) -> [String] {
        let text = CodebaseReply.normalized(raw)
        guard !text.isEmpty else { return [] }
        var lines = text.split(separator: "\n", omittingEmptySubsequences: false).map(String.init)
        if text.hasSuffix("\n") { lines.removeLast() }
        return lines
    }

    static func shortened(_ text: String) -> String {
        let trimmed = text.trimmingCharacters(in: .whitespaces)
        return trimmed.count > maxLineCharacters ? trimmed.prefix(maxLineCharacters) + "…" : trimmed
    }

    // MARK: - What the room shows and logs

    /// The quiet line the chat shows for it: "Searched for `total` · 15 results", "Read Counter.java, lines 215–260".
    public var summary: String {
        switch request {
        case .search(let pattern, let glob):
            let scope = glob.map { " in `\($0)`" } ?? ""
            let tail = problem ?? "\(results) \(results == 1 ? "result" : "results")"
            return "Searched for `\(pattern)`\(scope) · \(tail)"
        case .read(let path, _, _):
            let name = path.split(separator: "/").last.map(String.init) ?? path
            if let problem { return "Tried to read \(name) · \(problem)" }
            guard let from, let to else { return "Read \(name), which is empty" }
            return from == to ? "Read \(name), line \(from)" : "Read \(name), lines \(from)–\(to)"
        case .unknown:
            return "Tried a lookup it can't make"
        }
    }

    /// A logged lookup in a few words, as the review, the report and the interviewer read it: "the assistant searched for
    /// `total`: 15 matches", "the assistant read tally/counter.py: 40 lines".
    public static func compact(tool: Tool, target: String, results: Int) -> String {
        switch tool {
        case .search: "the assistant searched for `\(target)`: \(results) \(results == 1 ? "match" : "matches")"
        case .read: "the assistant read \(target): \(results) \(results == 1 ? "line" : "lines")"
        }
    }

    /// Its work log line, or nil for a line that asked for nothing the room can do.
    public func action(prompt: Int) -> CodebaseAction? {
        switch request {
        case .search(let pattern, _): .lookup(prompt: prompt, tool: .search, target: String(pattern.prefix(200)), results: results)
        case .read(let path, _, _): .lookup(prompt: prompt, tool: .read, target: String(path.prefix(200)), results: results)
        case .unknown: nil
        }
    }
}

/// A path glob as ripgrep reads one: `*` within a folder, `**` across folders, `?` one character, `{a,b}` either. A glob without
/// a `/` matches a file's name in any folder; a glob ending in `/` matches everything under that folder.
public struct GlobMatcher: Sendable {
    private let regex: NSRegularExpression?
    private let byName: Bool

    public init(_ raw: String) {
        var glob = raw
        while glob.hasPrefix("./") { glob.removeFirst(2) }
        while glob.hasPrefix("/") { glob.removeFirst() }
        if glob.hasSuffix("/") { glob += "**" }
        byName = !glob.contains("/")
        regex = try? NSRegularExpression(pattern: Self.pattern(glob))
    }

    public func matches(_ path: String) -> Bool {
        guard let regex else { return false }
        let name = path.split(separator: "/").last.map(String.init) ?? path
        func hit(_ s: String) -> Bool { regex.firstMatch(in: s, range: NSRange(s.startIndex..., in: s)) != nil }
        return hit(path) || (byName && hit(name))
    }

    static func pattern(_ glob: String) -> String {
        var out = "^"
        let chars = Array(glob)
        var i = 0
        var braces = 0
        while i < chars.count {
            let c = chars[i]
            switch c {
            case "*":
                if i + 1 < chars.count, chars[i + 1] == "*" {
                    i += 1
                    if i + 1 < chars.count, chars[i + 1] == "/" {
                        i += 1
                        out += "(?:.*/)?"
                    } else {
                        out += ".*"
                    }
                } else {
                    out += "[^/]*"
                }
            case "?": out += "[^/]"
            case "{": braces += 1; out += "(?:"
            case "}" where braces > 0: braces -= 1; out += ")"
            case "," where braces > 0: out += "|"
            case "[":
                if let close = chars[(i + 1)...].firstIndex(of: "]") {
                    var set = String(chars[(i + 1)..<close]).replacingOccurrences(of: "\\", with: "\\\\")
                    if set.hasPrefix("!") { set = "^" + set.dropFirst() }
                    out += "[" + set + "]"
                    i = close
                } else {
                    out += "\\["
                }
            default:
                out += NSRegularExpression.escapedPattern(for: String(c))
            }
            i += 1
        }
        out += String(repeating: ")", count: braces)
        return out + "$"
    }
}
