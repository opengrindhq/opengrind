import Foundation

/// Which of the assistant's two models answered: the fast one, or the strong one on request. Never a model id.
public enum CodebaseAssistantModel: String, Codable, Sendable, Hashable, CaseIterable {
    case fast, strong
}

/// One action in a Codebase session, as `formats/worklog.schema.json` has it.
public enum CodebaseAction: Sendable, Hashable {
    public enum Speaker: String, Codable, Sendable, Hashable { case candidate, interviewer }

    case open(file: String)
    case say(who: Speaker, text: String)
    case prompt(model: CodebaseAssistantModel, words: Int)
    case reply(prompt: Int, lines: Int, codeLines: Int)
    case copy(reply: Int, block: Int, lines: Int)
    /// `reply` is the reply whose code block the paste matches; nil when it matches none.
    case paste(file: String, lines: Int, reply: Int?)
    case edit(file: String, added: Int, removed: Int)
    /// A file renamed or moved, its text as it was.
    case rename(file: String, to: String)
    case run(phase: String, passed: Int, of: Int)
    case phaseOpened(phase: String)
    case modelSwitched(to: CodebaseAssistantModel)
    /// The assistant looked something up while it answered `prompt`: a search's pattern or a read file's path, and how many
    /// matches or lines it got back.
    case lookup(prompt: Int, tool: CodebaseLookup.Tool, target: String, results: Int)
    /// The person attached something to `prompt`: a file or some of its lines (its path), or a failing test (its name), and how
    /// many of the file's lines went.
    case attach(prompt: Int, what: CodebaseAttached.Kind, target: String, lines: Int)

    public var kind: String {
        switch self {
        case .open: "open"
        case .say: "say"
        case .prompt: "prompt"
        case .reply: "reply"
        case .copy: "copy"
        case .paste: "paste"
        case .edit: "edit"
        case .rename: "rename"
        case .run: "run"
        case .phaseOpened: "phase-opened"
        case .modelSwitched: "model-switched"
        case .lookup: "lookup"
        case .attach: "attach"
        }
    }
}

/// One line of the work log: code's record, never a model's.
public struct CodebaseWorkLogLine: Codable, Sendable, Hashable, Identifiable {
    /// From 1, with no gap.
    public var id: Int
    /// Milliseconds since the session started; never goes back.
    public var at: Int
    public var action: CodebaseAction
    /// A run's failed tests by cause (wrong answer, too slow, crashed, out of memory); nil on any other line and on a run that
    /// passed everything. A hidden test is counted here, never named.
    public var failed: CodebaseFailures?

    public init(id: Int, at: Int, action: CodebaseAction, failed: CodebaseFailures? = nil) {
        self.id = id; self.at = at; self.action = action; self.failed = failed
    }

    private enum Key: String, CodingKey {
        case id, at, kind, file, who, text, model, words, prompt, lines, codeLines, reply, block, added, removed, phase, passed, of, to, failed, tool, target, results
        case what
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: Key.self)
        try c.encode(id, forKey: .id)
        try c.encode(at, forKey: .at)
        try c.encode(action.kind, forKey: .kind)
        switch action {
        case .open(let file):
            try c.encode(file, forKey: .file)
        case .say(let who, let text):
            try c.encode(who, forKey: .who); try c.encode(text, forKey: .text)
        case .prompt(let model, let words):
            try c.encode(model, forKey: .model); try c.encode(words, forKey: .words)
        case .reply(let prompt, let lines, let codeLines):
            try c.encode(prompt, forKey: .prompt); try c.encode(lines, forKey: .lines); try c.encode(codeLines, forKey: .codeLines)
        case .copy(let reply, let block, let lines):
            try c.encode(reply, forKey: .reply); try c.encode(block, forKey: .block); try c.encode(lines, forKey: .lines)
        case .paste(let file, let lines, let reply):
            try c.encode(file, forKey: .file); try c.encode(lines, forKey: .lines)
            // Required, and null when the paste matches nothing the assistant wrote.
            if let reply { try c.encode(reply, forKey: .reply) } else { try c.encodeNil(forKey: .reply) }
        case .edit(let file, let added, let removed):
            try c.encode(file, forKey: .file); try c.encode(added, forKey: .added); try c.encode(removed, forKey: .removed)
        case .rename(let file, let to):
            try c.encode(file, forKey: .file); try c.encode(to, forKey: .to)
        case .run(let phase, let passed, let of):
            try c.encode(phase, forKey: .phase); try c.encode(passed, forKey: .passed); try c.encode(of, forKey: .of)
            if let failed, !failed.isEmpty { try c.encode(failed, forKey: .failed) }
        case .phaseOpened(let phase):
            try c.encode(phase, forKey: .phase)
        case .modelSwitched(let to):
            try c.encode(to, forKey: .to)
        case .lookup(let prompt, let tool, let target, let results):
            try c.encode(prompt, forKey: .prompt); try c.encode(tool, forKey: .tool); try c.encode(target, forKey: .target)
            try c.encode(results, forKey: .results)
        case .attach(let prompt, let what, let target, let lines):
            try c.encode(prompt, forKey: .prompt); try c.encode(what, forKey: .what); try c.encode(target, forKey: .target)
            try c.encode(lines, forKey: .lines)
        }
    }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: Key.self)
        id = try c.decode(Int.self, forKey: .id)
        at = try c.decode(Int.self, forKey: .at)
        let kind = try c.decode(String.self, forKey: .kind)
        func int(_ key: Key) throws -> Int { try c.decode(Int.self, forKey: key) }
        func text(_ key: Key) throws -> String { try c.decode(String.self, forKey: key) }
        switch kind {
        case "open": action = .open(file: try text(.file))
        case "say": action = .say(who: try c.decode(CodebaseAction.Speaker.self, forKey: .who), text: try text(.text))
        case "prompt": action = .prompt(model: try c.decode(CodebaseAssistantModel.self, forKey: .model), words: try int(.words))
        case "reply": action = .reply(prompt: try int(.prompt), lines: try int(.lines), codeLines: try int(.codeLines))
        case "copy": action = .copy(reply: try int(.reply), block: try int(.block), lines: try int(.lines))
        case "paste": action = .paste(file: try text(.file), lines: try int(.lines), reply: try c.decodeIfPresent(Int.self, forKey: .reply))
        case "edit": action = .edit(file: try text(.file), added: try int(.added), removed: try int(.removed))
        case "rename": action = .rename(file: try text(.file), to: try text(.to))
        case "run":
            action = .run(phase: try text(.phase), passed: try int(.passed), of: try int(.of))
            failed = try c.decodeIfPresent(CodebaseFailures.self, forKey: .failed)
        case "phase-opened": action = .phaseOpened(phase: try text(.phase))
        case "model-switched": action = .modelSwitched(to: try c.decode(CodebaseAssistantModel.self, forKey: .to))
        case "lookup":
            action = .lookup(
                prompt: try int(.prompt), tool: try c.decode(CodebaseLookup.Tool.self, forKey: .tool), target: try text(.target),
                results: try int(.results))
        case "attach":
            action = .attach(
                prompt: try int(.prompt), what: try c.decode(CodebaseAttached.Kind.self, forKey: .what), target: try text(.target),
                lines: try int(.lines))
        default: throw DecodingError.dataCorruptedError(forKey: .kind, in: c, debugDescription: "unknown kind \(kind)")
        }
    }
}

/// The work log as it is recorded: numbered lines, times into the session that never go back, and typing gathered into one
/// edit line per stretch.
public struct CodebaseWorkLog: Sendable, Hashable {
    public private(set) var lines: [CodebaseWorkLogLine] = []
    /// When the last edit line was last added to, so the next keystrokes in the same file join it.
    private var lastEditAt: Int?

    /// Typing in one file joins the edit line before it unless this long passed since the last keystroke.
    public static let editPauseMs = 10_000

    public init() {}

    public init(lines: [CodebaseWorkLogLine]) { self.lines = lines }

    /// Adds a line `seconds` into the session; returns its id.
    @discardableResult
    public mutating func record(_ action: CodebaseAction, at seconds: TimeInterval, failed: CodebaseFailures? = nil) -> Int {
        let at = max(Int((seconds * 1000).rounded()), lines.last?.at ?? 0)
        if case .edit(let file, let added, let removed) = action, let last = lines.last,
           case .edit(let lastFile, let lastAdded, let lastRemoved) = last.action, lastFile == file,
           let lastEditAt, at - lastEditAt <= Self.editPauseMs {
            lines[lines.count - 1].action = .edit(file: file, added: lastAdded + added, removed: lastRemoved + removed)
            self.lastEditAt = at
            return last.id
        }
        let id = (lines.last?.id ?? 0) + 1
        lines.append(CodebaseWorkLogLine(id: id, at: at, action: action, failed: failed))
        if case .edit = action { lastEditAt = at } else { lastEditAt = nil }
        return id
    }

    /// A reply that was carried on after it was cut short: its line's counts now cover all of it. Its id and time stay.
    mutating func extendReply(id: Int, lines: Int, codeLines: Int) {
        guard let i = self.lines.firstIndex(where: { $0.id == id }), case .reply(let prompt, _, _) = self.lines[i].action else { return }
        self.lines[i].action = .reply(prompt: prompt, lines: lines, codeLines: codeLines)
    }

    /// One JSON object per line, as the attempt saves it.
    public func jsonLines() throws -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        return try lines.map { String(decoding: try encoder.encode($0), as: UTF8.self) + "\n" }.joined()
    }

    public static func parse(jsonLines text: String) throws -> CodebaseWorkLog {
        let decoder = JSONDecoder()
        let lines = try text.split(separator: "\n").map { try decoder.decode(CodebaseWorkLogLine.self, from: Data($0.utf8)) }
        return CodebaseWorkLog(lines: lines)
    }

    /// Lines added and removed going from `old` to `new`, counted by whole lines.
    public static func lineChanges(from old: String, to new: String) -> (added: Int, removed: Int) {
        let a = old.split(separator: "\n", omittingEmptySubsequences: false)
        let b = new.split(separator: "\n", omittingEmptySubsequences: false)
        var added = 0, removed = 0
        for change in b.difference(from: a) {
            switch change {
            case .insert: added += 1
            case .remove: removed += 1
            }
        }
        return (added, removed)
    }
}
