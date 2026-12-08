import Foundation

/// A failing test as its Ask in the room's output attaches it to a prompt: its name, what the run said, and where, when the run
/// named a place. Only a test the room shows: a hidden test is never one.
public struct CodebaseFailureNote: Codable, Sendable, Hashable {
    public var test: String
    public var message: String
    public var path: String?
    public var line: Int?

    public init(test: String, message: String, path: String? = nil, line: Int? = nil) {
        self.test = test; self.message = message; self.path = path; self.line = line
    }

    /// An app task's failing test as the output lists it: its title, its message and the `file:line` it points at.
    public init(_ failed: CodebaseAppRun.Line) {
        var path: String?, line: Int?
        if let place = failed.place {
            let parts = place.split(separator: ":")
            if parts.count > 1, let number = Int(parts[parts.count - 1]) {
                path = parts.dropLast().joined(separator: ":"); line = number
            } else {
                path = place
            }
        }
        self.init(test: failed.title, message: failed.message ?? "", path: path, line: line)
    }

    /// `path:line`, `path`, or nil.
    public var place: String? { path.map { p in line.map { "\(p):\($0)" } ?? p } }

    /// What its Ask puts in the field, for the person to change before sending.
    public var question: String { "Why does \(test) fail?" }
}


/// Something attached to a prompt: what a chip in the assistant's field stands for.
public enum CodebaseAttachment: Sendable, Hashable {
    /// A file of the project: the whole of it when it fits the read limit, else that many lines around `around` (the cursor).
    case file(path: String, around: Int?)
    /// Lines the person picked with ⌘K, and their text as it was then (`picked`), which is what goes: lines typed above them
    /// before the prompt is sent would move them. Nil reads them from the project as it is.
    case lines(CodebaseLines, picked: [String]?)
    /// A failing test, from its Ask in the output.
    case failure(CodebaseFailureNote)
}

/// What one attachment sent with a prompt, as the turn keeps it and the chat shows it.
public struct CodebaseAttached: Codable, Sendable, Hashable {
    public enum Kind: String, Codable, Sendable, Hashable, CaseIterable { case file, lines, failure }

    public var kind: Kind
    /// The file's path, or the failing test's name.
    public var target: String
    /// The file's lines sent, 1-based and inclusive; nil for a failure and an empty file.
    public var from: Int?
    public var to: Int?
    /// The file's length in lines; nil for a failure.
    public var of: Int?
    /// What the model got: the lines with their numbers, the failure, or a note that the chat already holds them unchanged.
    public var text: String
    /// The chat already held this text unchanged, so only a note was sent.
    public var repeated: Bool
    /// Which of the person's messages it went with, from 1.
    public var turn: Int?
    /// Its work log line.
    public var logLine: Int?

    public init(
        kind: Kind, target: String, from: Int? = nil, to: Int? = nil, of: Int? = nil, text: String, repeated: Bool = false, turn: Int? = nil,
        logLine: Int? = nil
    ) {
        self.kind = kind; self.target = target; self.from = from; self.to = to; self.of = of; self.text = text; self.repeated = repeated
        self.turn = turn; self.logLine = logLine
    }

    /// The lines it covers: none for a failure.
    public var lineCount: Int {
        guard let from, let to else { return 0 }
        return to - from + 1
    }

    /// The quiet line under the prompt in the chat: "Attached sheet.py, lines 1–40", "… (already in the chat)", "Attached the
    /// failing test total".
    public var summary: String {
        guard kind != .failure else { return "Attached the failing test \(target)" }
        let name = target.split(separator: "/").last.map(String.init) ?? target
        var line = "Attached \(name)"
        if let from, let to { line += from == to ? ", line \(from)" : ", lines \(from)\u{2013}\(to)" }
        return line + (repeated ? " (already in the chat)" : "")
    }

    /// "a.py, lines 3-9", or the path alone.
    var span: String { target + (from.map { f in ", lines \(f)-\(to ?? f)" } ?? "") }

    /// What a request sends in its place once it is older than the turns it keeps whole.
    public var omitted: String {
        let when = turn.map { " with message \($0)" } ?? " earlier"
        return kind == .failure
            ? "(The failing test \(target), attached\(when): left out here.)"
            : "(\(span), attached\(when): left out here. Look it up if you need it.)"
    }

    /// The text without its first line, the one that says what it is and when: what two blocks are compared on.
    var body: String { text.split(separator: "\n", maxSplits: 1, omittingEmptySubsequences: false).dropFirst().first.map(String.init) ?? "" }

    /// Its work log line's action.
    public func action(prompt: Int) -> CodebaseAction {
        .attach(prompt: prompt, what: kind, target: String(target.prefix(200)), lines: lineCount)
    }

    /// A logged attachment in a few words, as the review, the report and the interviewer read it: "they attached
    /// sheet/sheet.py: 40 lines", "they attached the failing test `total`".
    public static func compact(what: Kind, target: String, lines: Int) -> String {
        switch what {
        case .file: "they attached the file \(target): \(lines) \(lines == 1 ? "line" : "lines")"
        case .lines: "they attached lines of \(target): \(lines) \(lines == 1 ? "line" : "lines")"
        case .failure: "they attached the failing test `\(target)`"
        }
    }
}

/// What attaching sends: a file's text or a failure, cut to the read limit, labelled with what it is and the message it went with,
/// and only a note when the newest block of the same thing the chat holds says the same.
public enum CodebaseContext {
    /// The most files an @ attaches to one prompt.
    public static let maxFiles = 3
    /// The most lines and characters of a failure's message sent.
    public static let failureLines = 40
    public static let failureCharacters = 4_000
    /// The person's messages a request sends with their blocks whole: the one being answered and the two before it.
    public static let keptTurns = 3

    /// What `attachment` sends with message `turn`, from `project` as it is now; nil for a file no longer in it. `earlier` is what
    /// the chat's finished turns sent, in order: when the newest whole block of the same thing says the same, a note goes instead.
    public static func attach(
        _ attachment: CodebaseAttachment, in project: BuildProject, readLines: Int, turn: Int = 1, earlier: [CodebaseAttached] = []
    ) -> CodebaseAttached? {
        var out: CodebaseAttached
        switch attachment {
        case .file(let path, let around):
            guard let text = project.files[path] else { return nil }
            let lines = CodebaseLookup.lines(of: text)
            let span = window(count: lines.count, around: around, limit: readLines)
            out = block(kind: .file, path: path, lines: lines, span: span, turn: turn)
        case .lines(let picked, let snapshot):
            guard let text = project.files[picked.path] else { return nil }
            let lines = CodebaseLookup.lines(of: text)
            if let snapshot, !snapshot.isEmpty {
                // The lines as they were when picked, under the numbers they had then.
                let shown = Array(snapshot.prefix(readLines))
                var all = lines
                let first = max(picked.first, 1)
                let last = first + shown.count - 1
                if all.count < last { all += Array(repeating: "", count: last - all.count) }
                all.replaceSubrange((first - 1)..<last, with: shown)
                out = block(kind: .lines, path: picked.path, lines: all, span: first...last, turn: turn, of: lines.count, snapshot: true)
            } else {
                let first = min(max(picked.first, 1), max(lines.count, 1))
                let last = min(max(picked.last, first), lines.count, first + readLines - 1)
                out = block(kind: .lines, path: picked.path, lines: lines, span: lines.isEmpty ? nil : first...last, turn: turn)
            }
        case .failure(let note):
            var message = note.message.split(separator: "\n", omittingEmptySubsequences: false).prefix(failureLines).joined(separator: "\n")
            if message.count > failureCharacters { message = String(message.prefix(failureCharacters)) + "…" }
            var text = ["A failing test from their last run, as the room showed it.", "Test: \(note.test)"]
            if let place = note.place { text.append("Place: \(place)") }
            if !message.isEmpty { text += ["Message:", message] }
            out = CodebaseAttached(kind: .failure, target: note.test, text: text.joined(separator: "\n"), turn: turn)
        }
        if let last = earlier.last(where: { !$0.repeated && $0.kind == out.kind && $0.target == out.target }),
           last.body == out.body, last.from == out.from, last.to == out.to {
            let when = last.turn.map { "with message \($0)" } ?? "earlier in this chat"
            out.text = out.kind == .failure
                ? "The failing test \(out.target), unchanged since it was attached \(when)."
                : "\(out.span), unchanged since it was attached \(when)."
            out.repeated = true
        }
        return out
    }

    /// A file's lines, numbered as a read lookup gives them, with what they are and when above. `of` is the file's length now, when
    /// `lines` aren't the file as it is (a ⌘K snapshot).
    static func block(
        kind: CodebaseAttached.Kind, path: String, lines: [String], span: ClosedRange<Int>?, turn: Int, of: Int? = nil, snapshot: Bool = false
    ) -> CodebaseAttached {
        guard let span else {
            return CodebaseAttached(kind: kind, target: path, of: 0, text: "\(path) is empty.", turn: turn)
        }
        let count = of ?? lines.count
        let what = kind == .lines
            ? (snapshot ? " (the lines they picked, as they were when picked)" : " (the lines they picked)")
            : span.count < lines.count ? " (the lines around their cursor)" : ""
        let head = "\(path), lines \(span.lowerBound)-\(span.upperBound) of \(count)\(what), as it was when attached with message \(turn):"
        let body = span.map { "\($0): \(lines[$0 - 1])" }
        return CodebaseAttached(
            kind: kind, target: path, from: span.lowerBound, to: span.upperBound, of: count, text: ([head] + body).joined(separator: "\n"),
            turn: turn)
    }

    /// The lines of a file of `count` lines that are sent: all of them when they fit `limit`, else `limit` lines with `around` in
    /// the middle (the top of the file when there is no cursor), kept inside the file. Nil for an empty file.
    public static func window(count: Int, around: Int?, limit: Int) -> ClosedRange<Int>? {
        guard count > 0 else { return nil }
        guard count > limit else { return 1...count }
        let centre = min(max(around ?? 1, 1), count)
        let first = min(max(centre - limit / 2, 1), count - limit + 1)
        return first...(first + limit - 1)
    }

    /// The message the model gets for a prompt: each attachment in its own block, then the prompt.
    public static func message(_ prompt: String, attached: [CodebaseAttached]) -> String {
        message(prompt, blocks: attached.map(\.text))
    }

    static func message(_ prompt: String, blocks: [String]) -> String {
        guard !blocks.isEmpty else { return prompt }
        return (blocks.map { "<attached>\n\($0)\n</attached>" } + [prompt]).joined(separator: "\n\n")
    }

    /// The person's messages as a request sends them, oldest first, the last being the one answered now. The last `keep` keep
    /// their blocks whole; an older block becomes a one-line note, so a long chat doesn't send every file it was given again on each
    /// call. A kept note that points at a block left out gets that block back in its place.
    public static func messages(_ turns: [(prompt: String, attached: [CodebaseAttached])], keep: Int = keptTurns) -> [String] {
        let firstKept = max(turns.count - keep, 0)
        return turns.enumerated().map { index, turn in
            let blocks = turn.attached.map { one -> String in
                guard index >= firstKept else { return one.omitted }
                guard one.repeated else { return one.text }
                // The block the note points at: the newest whole one of the same thing before this message.
                for earlier in stride(from: index - 1, through: 0, by: -1) {
                    if let source = turns[earlier].attached.last(where: { !$0.repeated && $0.kind == one.kind && $0.target == one.target }) {
                        return earlier < firstKept ? source.text : one.text
                    }
                }
                return one.text
            }
            return message(turn.prompt, blocks: blocks)
        }
    }
}

/// The chips in the assistant's field and the rules for them, with no view: the open file, which follows the editor's active tab
/// until it is taken off for the question; lines from ⌘K, which win over it; up to three files from @; and a failing test.
public struct CodebasePromptContext: Sendable, Hashable {
    /// Lines from ⌘K: while they are on, the open file isn't sent. Changing them drops `picked`.
    public var lines: CodebaseLines? {
        didSet { if lines != oldValue { picked = nil } }
    }
    /// The lines' text when ⌘K picked them (`pick`): what goes, whatever is typed above them meanwhile.
    public private(set) var picked: [String]?
    /// The open file's chip follows the active tab; false once it was taken off, until "+ current file" brings it back.
    public var followsOpenFile = true
    /// Files an @ attached, in order.
    public private(set) var files: [String] = []
    /// A failing test, from its Ask.
    public var failure: CodebaseFailureNote?

    /// The most rows the @ picker lists.
    public static let maxPicks = 6

    public init() {}

    /// ⌘K: the lines, and their text in `project` now.
    public mutating func pick(_ lines: CodebaseLines, in project: BuildProject) {
        self.lines = lines
        let all = CodebaseLookup.lines(of: project.files[lines.path] ?? "")
        let first = max(lines.first, 1), last = min(lines.last, all.count)
        picked = first <= last ? Array(all[(first - 1)...(last - 1)]) : nil
    }

    /// The open file's chip: the active file while the chip follows it and the file is in the project; none while ⌘K's lines are
    /// on (they win), and none for a file an @ attached already.
    public func openFile(active: String?, in project: BuildProject) -> String? {
        guard followsOpenFile, lines == nil, let active, project.files[active] != nil, !files.contains(active) else { return nil }
        return active
    }

    /// "+ current file" is on offer: the chip was taken off and there is an active file to bring back.
    public func offersOpenFile(active: String?, in project: BuildProject) -> Bool {
        !followsOpenFile && lines == nil && active.map { project.files[$0] != nil && !files.contains($0) } == true
    }

    /// An @'s pick; false when it is there already or three are.
    @discardableResult
    public mutating func add(_ path: String) -> Bool {
        guard !files.contains(path), files.count < CodebaseContext.maxFiles else { return false }
        files.append(path)
        return true
    }

    public mutating func remove(_ path: String) { files.removeAll { $0 == path } }

    /// A file was renamed or moved: its chips follow it.
    public mutating func moved(_ file: String, to new: String) {
        files = files.map { $0 == file ? new : $0 }
        if let lines, lines.path == file {
            let kept = picked
            self.lines = CodebaseLines(path: new, first: lines.first, last: lines.last)
            picked = kept
        }
    }

    /// A file was deleted: its chips go.
    public mutating func deleted(_ file: String) {
        remove(file)
        if lines?.path == file { lines = nil }
    }

    /// Every chip as an attachment, in the order they are shown: the lines or the open file, the @ files, then the failure.
    public func attachments(active: String?, cursor: Int?, in project: BuildProject) -> [CodebaseAttachment] {
        var out: [CodebaseAttachment] = []
        if let lines { out.append(.lines(lines, picked: picked)) }
        if let open = openFile(active: active, in: project) { out.append(.file(path: open, around: cursor)) }
        out += files.filter { project.files[$0] != nil }.map { .file(path: $0, around: nil) }
        if let failure { out.append(.failure(failure)) }
        return out
    }

    /// A prompt went: its lines, files and failure go with it. The open file's chip stays as it was.
    public mutating func sent() {
        lines = nil
        files = []
        failure = nil
    }

    /// What a failing test's Ask leaves in the field: its question when the field is empty, else what is typed there.
    public static func askPrompt(draft: String, note: CodebaseFailureNote) -> String {
        draft.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty ? note.question : draft
    }

    // MARK: - @

    /// What follows an @ typed at the end of the prompt (at its start or after a space), while the picker is open; nil when there
    /// is none.
    public static func mention(in prompt: String) -> String? {
        guard let at = prompt.lastIndex(of: "@") else { return nil }
        let query = prompt[prompt.index(after: at)...]
        guard !query.contains(where: \.isWhitespace) else { return nil }
        if at > prompt.startIndex, !prompt[prompt.index(before: at)].isWhitespace { return nil }
        return String(query)
    }

    /// The prompt without the @ and what follows it, once a file is picked or the picker is closed.
    public static func droppingMention(_ prompt: String) -> String {
        guard mention(in: prompt) != nil, let at = prompt.lastIndex(of: "@") else { return prompt }
        return String(prompt[..<at])
    }

    /// The picker's rows for `query`: Go to file's ranking, less the files attached already.
    public func picks(_ query: String, paths: [String]) -> [String] {
        Array(QuickOpen.rank(query, paths: paths.filter { !files.contains($0) }).prefix(Self.maxPicks))
    }

    /// Room for another @ file.
    public var canAddFile: Bool { files.count < CodebaseContext.maxFiles }
}
