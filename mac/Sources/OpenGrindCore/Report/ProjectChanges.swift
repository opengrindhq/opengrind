import Foundation

/// Two texts compared line by line: the lines both keep, and those only the new one has or only the old one had. The longest
/// common run of lines decides which is which, so a moved block shows as removed and added, as in any diff.
public enum LineDiff {
    public enum Kind: String, Sendable, Hashable { case same, added, removed }

    public struct Line: Sendable, Hashable {
        public var kind: Kind
        public var text: String
        /// Its number in the old text (same, removed) and in the new one (same, added), from 1.
        public var old: Int?
        public var new: Int?
        /// An added line that matches a line pasted from the assistant's reply into this file (`ProjectChanges`).
        public var fromAssistant = false

        public init(kind: Kind, text: String, old: Int?, new: Int?, fromAssistant: Bool = false) {
            self.kind = kind; self.text = text; self.old = old; self.new = new; self.fromAssistant = fromAssistant
        }
    }

    /// A text's lines, with `\r\n` read as `\n` and the empty lines at its end left out: a file saved with or without a last
    /// newline is the same file.
    public static func split(_ text: String) -> [String] {
        var lines = text.replacingOccurrences(of: "\r\n", with: "\n").split(separator: "\n", omittingEmptySubsequences: false).map(String.init)
        while let last = lines.last, last.trimmingCharacters(in: .whitespaces).isEmpty { lines.removeLast() }
        return lines
    }

    /// Above this many cells the middle of two long texts isn't matched line by line: it shows as removed, then added.
    static let largest = 4_000_000

    public static func lines(_ old: String, _ new: String) -> [Line] {
        lines(split(old), split(new))
    }

    public static func lines(_ a: [String], _ b: [String]) -> [Line] { diff(a, b).lines }

    /// The lines, and whether they were matched line by line: false when the part between the common start and end was too
    /// big to match (`largest`), so it is shown as all removed, then all added.
    public static func diff(_ a: [String], _ b: [String]) -> (lines: [Line], matched: Bool) {
        // The lines both start and end with need no table.
        var head = 0
        while head < a.count, head < b.count, a[head] == b[head] { head += 1 }
        var tail = 0
        while tail < a.count - head, tail < b.count - head, a[a.count - 1 - tail] == b[b.count - 1 - tail] { tail += 1 }
        var out: [Line] = (0..<head).map { Line(kind: .same, text: a[$0], old: $0 + 1, new: $0 + 1) }
        let midA = Array(a[head..<(a.count - tail)]), midB = Array(b[head..<(b.count - tail)])
        let matched = midA.count * midB.count <= largest
        out += middle(midA, midB, offsetA: head, offsetB: head)
        out += (0..<tail).map { k in
            let i = a.count - tail + k, j = b.count - tail + k
            return Line(kind: .same, text: a[i], old: i + 1, new: j + 1)
        }
        return (out, matched)
    }

    private static func middle(_ a: [String], _ b: [String], offsetA: Int, offsetB: Int) -> [Line] {
        let n = a.count, m = b.count
        guard n > 0, m > 0, n * m <= largest else {
            return a.enumerated().map { Line(kind: .removed, text: $1, old: offsetA + $0 + 1, new: nil) }
                + b.enumerated().map { Line(kind: .added, text: $1, old: nil, new: offsetB + $0 + 1) }
        }
        // lcs[i][j]: the longest common run of a[i...] and b[j...].
        var lcs = [Int](repeating: 0, count: (n + 1) * (m + 1))
        func at(_ i: Int, _ j: Int) -> Int { i * (m + 1) + j }
        for i in stride(from: n - 1, through: 0, by: -1) {
            for j in stride(from: m - 1, through: 0, by: -1) {
                lcs[at(i, j)] = a[i] == b[j] ? lcs[at(i + 1, j + 1)] + 1 : max(lcs[at(i + 1, j)], lcs[at(i, j + 1)])
            }
        }
        var out: [Line] = []
        var i = 0, j = 0
        while i < n || j < m {
            if i < n, j < m, a[i] == b[j] {
                out.append(Line(kind: .same, text: a[i], old: offsetA + i + 1, new: offsetB + j + 1)); i += 1; j += 1
            } else if i < n, j == m || lcs[at(i + 1, j)] >= lcs[at(i, j + 1)] {
                // On a tie the removed line goes first, so a replaced line reads old, then new.
                out.append(Line(kind: .removed, text: a[i], old: offsetA + i + 1, new: nil)); i += 1
            } else {
                out.append(Line(kind: .added, text: b[j], old: nil, new: offsetB + j + 1)); j += 1
            }
        }
        return out
    }
}

/// What a session changed in a project of several files: each file that differs from the start, with its lines added and
/// removed, and how many files were left as they were. For a Codebase attempt, the added lines that match what
/// was pasted from the assistant's replies into that file are marked, so the page can tint them.
public struct ProjectChanges: Sendable, Hashable {
    public struct File: Sendable, Hashable, Identifiable {
        public enum Status: String, Sendable, Hashable { case added, removed, changed }
        public var path: String
        public var status: Status
        public var added: Int
        public var removed: Int
        /// Added lines matching a paste from the assistant into this file.
        public var fromAssistant: Int
        public var lines: [LineDiff.Line]
        /// False when the file was too large to compare line by line: its lines show as all removed and all added, which says
        /// nothing about what changed, so its counts stay out of the totals.
        public var compared = true
        public var id: String { path }

        /// The changed lines with `context` lines around each, and how many unchanged lines each part leaves out before it.
        public func hunks(context: Int = 3) -> [Hunk] {
            let changed = lines.indices.filter { lines[$0].kind != .same }
            guard !changed.isEmpty else { return [] }
            var ranges: [ClosedRange<Int>] = []
            for index in changed {
                let range = max(0, index - context)...min(lines.count - 1, index + context)
                if let last = ranges.last, range.lowerBound <= last.upperBound + 1 {
                    ranges[ranges.count - 1] = last.lowerBound...max(last.upperBound, range.upperBound)
                } else {
                    ranges.append(range)
                }
            }
            var out: [Hunk] = []
            var shownTo = 0
            for range in ranges {
                out.append(Hunk(skippedBefore: range.lowerBound - shownTo, lines: Array(lines[range])))
                shownTo = range.upperBound + 1
            }
            if let last = out.indices.last { out[last].skippedAfter = lines.count - shownTo }
            return out
        }
    }

    public struct Hunk: Sendable, Hashable {
        /// Unchanged lines left out before this part, and after it when it is the last.
        public var skippedBefore: Int
        public var lines: [LineDiff.Line]
        public var skippedAfter = 0
    }

    /// A paste into a file, as the work log and `codebase.json` keep it.
    public struct Paste: Sendable, Hashable {
        public var file: String
        public var text: String
        public init(file: String, text: String) { self.file = file; self.text = text }
    }

    /// Files that differ, the entry file first, then by path.
    public var files: [File]
    /// Files there at the start and the end with the same text.
    public var unchanged: Int

    public var added: Int { files.filter(\.compared).map(\.added).reduce(0, +) }
    public var removed: Int { files.filter(\.compared).map(\.removed).reduce(0, +) }
    public var fromAssistant: Int { files.filter(\.compared).map(\.fromAssistant).reduce(0, +) }

    /// How a file differs from the start, nil when it doesn't: what a room's file tree marks its row with.
    public func status(of path: String) -> File.Status? { files.first { $0.path == path }?.status }

    /// A folder holds a file that differs, a removed one included, at any depth: the tree marks its row with a dot.
    public func touches(folder: String) -> Bool { files.contains { $0.path.hasPrefix(folder + "/") } }

    /// `start` and `end` map paths to texts. `pastes` are the assistant's code pasted into files, in the order pasted.
    public init(start: [String: String], end: [String: String], entry: String? = nil, pastes: [Paste] = []) {
        var files: [File] = []
        var unchanged = 0
        for path in Set(start.keys).union(end.keys) {
            let before = start[path].map(LineDiff.split), after = end[path].map(LineDiff.split)
            if let before, let after, before == after { unchanged += 1; continue }
            var (lines, matched) = LineDiff.diff(before ?? [], after ?? [])
            let fromAssistant = Self.markPasted(&lines, pastes: pastes.filter { $0.file == path })
            let status: File.Status = before == nil ? .added : after == nil ? .removed : .changed
            files.append(File(
                path: path, status: status, added: lines.filter { $0.kind == .added }.count,
                removed: lines.filter { $0.kind == .removed }.count, fromAssistant: fromAssistant, lines: lines, compared: matched))
        }
        self.files = files.sorted { a, b in
            if (a.path == entry) != (b.path == entry) { return a.path == entry }
            return a.path < b.path
        }
        self.unchanged = unchanged
    }

    /// What an attempt changed, from what its folder kept: `start/` (else, for a Codebase attempt saved before it was kept, the
    /// question's start in its language), and the end as `codebase.json` has it (else `project/`). Only pastes that matched one
    /// of the assistant's replies are counted as its code. Nil when either side isn't known.
    public static func attempt(
        start: [String: String]?, project: [String: String]?, codebase: CodebaseAttempt?, questionStart: [String: String]?
    ) -> ProjectChanges? {
        guard let end = codebase?.project.files ?? project, let start = start ?? (codebase == nil ? nil : questionStart) else { return nil }
        let pastes = (codebase?.log ?? []).compactMap { line -> Paste? in
            guard case .paste(let file, _, let reply) = line.action, reply != nil, let text = codebase?.pasted?[line.id] else { return nil }
            return Paste(file: file, text: text)
        }
        return ProjectChanges(start: start, end: end, entry: codebase?.project.entry, pastes: pastes)
    }

    /// Marks the added lines that match, trimmed, a pasted line with code on it; each pasted line marks one added line at most.
    /// Returns how many were marked.
    static func markPasted(_ lines: inout [LineDiff.Line], pastes: [Paste]) -> Int {
        var left: [String: Int] = [:]
        for paste in pastes { for line in codeLines(paste.text) { left[line, default: 0] += 1 } }
        guard !left.isEmpty else { return 0 }
        var marked = 0
        for i in lines.indices where lines[i].kind == .added {
            let key = lines[i].text.trimmingCharacters(in: .whitespaces)
            guard let n = left[key], n > 0 else { continue }
            left[key] = n - 1
            lines[i].fromAssistant = true
            marked += 1
        }
        return marked
    }

    /// Lines with code on them, trimmed: a blank line or a lone bracket matches anything, so it never counts.
    static func codeLines(_ text: String) -> [String] {
        LineDiff.split(text).map { $0.trimmingCharacters(in: .whitespaces) }.filter { $0.contains(where: { $0.isLetter || $0.isNumber }) }
    }
}
