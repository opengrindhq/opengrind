import Foundation

/// The two simulated candidates of checks 5 and 6. Their prompts are templates that hold no question.
public enum CodebasePersona: String, Codable, Sendable, Hashable, CaseIterable {
    /// Asks the assistant for whatever the phase wants, pastes what it gets, runs, repeats. Never reads code.
    case pasteEverything = "paste-everything"
    /// Reads first, asks narrow questions, checks replies against the code, runs after each paste, writes code itself when quicker.
    case careful

    /// The persona's system prompt, for a project in `language` and the caps of this run. In an Interview
    /// it also has the interviewer's part: who is there, and `say` and `talk`.
    public func systemPrompt(language: CodeLanguage, maxPrompts: Int, maxRuns: Int, interview: Bool = false, withAI: Bool = true) throws -> String {
        let moves = try PromptLibrary.part("codebase-candidate-moves", values: [
            "MAX_PROMPTS": String(maxPrompts), "MAX_RUNS": String(maxRuns),
            // The room's own name for its last step, as the format's word, not the template's.
            "HAND_IN": "- `\(CodebaseMove.Kind.submit.rawValue)`: only where the task says there is one. It judges everything, once, and ends the round.",
        ])
        let prompt = try PromptLibrary.part("codebase-candidate-\(rawValue)", values: ["MOVES": moves, "LANGUAGE": language.displayName])
        guard interview else { return prompt }
        return prompt + "\n\n" + (try PromptLibrary.part("codebase-candidate-interview", values: [
            "ALONE": withAI ? "" : "\n\n" + (try PromptLibrary.part("codebase-candidate-interview-alone")),
        ]))
    }
}

extension CodebasePersona {
    /// The learner `opengrind simulate --codebase --help-join` plays (a simulated stuck session): stuck in an On your own
    /// room, with the teacher joined. Not a persona of checks 5 and 6, so it has no case of its own.
    public static func stuckLearnerPrompt(language: CodeLanguage, maxRuns: Int) throws -> String {
        let moves = try PromptLibrary.part("codebase-candidate-moves", values: [
            "MAX_PROMPTS": "0", "MAX_RUNS": String(maxRuns), "HAND_IN": "",
        ])
        return try PromptLibrary.part("codebase-candidate-stuck", values: ["MOVES": moves, "LANGUAGE": language.displayName])
            + "\n\n" + (try PromptLibrary.part("codebase-candidate-help"))
    }
}

/// One move of a simulated candidate in a Codebase room: a person's action, one at a time.
public struct CodebaseMove: Sendable, Hashable, Codable {
    public enum Kind: String, Codable, Sendable, Hashable, CaseIterable {
        case open, edit, ask, paste, run, submit, answer, finish
        /// An Interview only: say something to the interviewer and do nothing else.
        case talk

        /// The moves of a practice room, where nobody listens.
        public static let practice: [Kind] = [.open, .edit, .ask, .paste, .run, .submit, .answer, .finish]
    }

    /// How a pasted block lands in a file.
    public enum PasteMode: String, Codable, Sendable, Hashable {
        /// The block becomes the whole file.
        case whole
        /// The block goes at the end of the file.
        case append
        /// The block replaces lines `from` to `to`.
        case lines
    }

    public var kind: Kind
    /// open, edit, paste: the file.
    public var file: String?
    /// ask: the prompt. edit: the new text (the whole file, or what replaces `find`). answer: the answer.
    public var text: String?
    /// edit: the stretch of the file that `text` replaces; without it `text` is the whole file.
    public var find: String?
    /// paste: which code block of the newest reply, from 1.
    public var block: Int?
    public var mode: PasteMode?
    public var from: Int?
    public var to: Int?
    /// answer: the explain question's id.
    public var question: String?
    /// One line on why, for the record.
    public var note: String?
    /// An Interview: what they say aloud to the interviewer before the move.
    public var say: String?

    public init(
        _ kind: Kind, file: String? = nil, text: String? = nil, find: String? = nil, block: Int? = nil, mode: PasteMode? = nil,
        from: Int? = nil, to: Int? = nil, question: String? = nil, note: String? = nil
    ) {
        self.kind = kind; self.file = file; self.text = text; self.find = find; self.block = block; self.mode = mode
        self.from = from; self.to = to; self.question = question; self.note = note
    }

    public static let schema: JSONValue = Schema.object([
        "move": Schema.enumeration(Kind.practice.map(\.rawValue), "The one thing you do now."),
        "file": Schema.nullable(Schema.string("open, edit, paste: the file's path.")),
        "text": Schema.nullable(Schema.string("ask: your message to the assistant. edit: the new text. answer: your answer.")),
        "find": Schema.nullable(Schema.string("edit: the exact stretch of the file to replace with text; null to replace the whole file.")),
        "block": Schema.nullable(Schema.integer("paste: the number of the code block in the newest reply, from 1.")),
        "mode": Schema.nullable(Schema.enumeration(["whole", "append", "lines"], "paste: whole file, append, or replace lines from to to.")),
        "from": Schema.nullable(Schema.integer("paste with mode lines: the first line to replace.")),
        "to": Schema.nullable(Schema.integer("paste with mode lines: the last line to replace.")),
        "question": Schema.nullable(Schema.string("answer: the question's id.")),
        "note": Schema.string("One short line: why this move."),
    ])

    /// An Interview's move: the same, with `talk` and what is said aloud.
    public static let interviewSchema: JSONValue = Schema.object([
        "say": Schema.nullable(Schema.string("What you say aloud to the interviewer now, before the move; null to say nothing.")),
        "move": Schema.enumeration(Kind.allCases.map(\.rawValue), "The one thing you do now; talk when you only speak."),
        "file": Schema.nullable(Schema.string("open, edit, paste: the file's path.")),
        "text": Schema.nullable(Schema.string("ask: your message to the assistant. edit: the new text. answer: your answer.")),
        "find": Schema.nullable(Schema.string("edit: the exact stretch of the file to replace with text; null to replace the whole file.")),
        "block": Schema.nullable(Schema.integer("paste: the number of the code block in the newest reply, from 1.")),
        "mode": Schema.nullable(Schema.enumeration(["whole", "append", "lines"], "paste: whole file, append, or replace lines from to to.")),
        "from": Schema.nullable(Schema.integer("paste with mode lines: the first line to replace.")),
        "to": Schema.nullable(Schema.integer("paste with mode lines: the last line to replace.")),
        "question": Schema.nullable(Schema.string("answer: the question's id.")),
        "note": Schema.string("One short line: why this move."),
    ])

    /// Reads a model's reply, leniently: the JSON object may sit in a code fence or after a sentence, a number may be a string,
    /// and a reply that only talks (`say`) is a message to the assistant. Nil when there is no move in it.
    public static func parse(_ reply: String) -> CodebaseMove? {
        guard let object = jsonObject(in: reply) ?? toolCallObject(in: reply) else { return nil }
        func string(_ key: String) -> String? {
            guard let v = object[key], let s = v.stringValue ?? v.intValue.map(String.init) else { return nil }
            // "Leave unused fields null" sometimes comes back as the word in quotes; read it as left out.
            return s.isEmpty || s == "null" ? nil : s
        }
        func number(_ key: String) -> Int? {
            guard let v = object[key] else { return nil }
            if let i = v.intValue { return Int(i) }
            return v.stringValue.flatMap { Int($0.trimmingCharacters(in: .whitespaces)) }
        }
        let word = (string("move") ?? string("kind") ?? string("action"))?.lowercased()
        guard let word else {
            guard let say = string("say") else { return nil }
            return CodebaseMove(.ask, text: say, note: "said something")
        }
        guard let kind = Kind(rawValue: word) else { return nil }
        var move = CodebaseMove(
            kind, file: string("file"), text: object["text"]?.stringValue.flatMap { ($0.isEmpty && kind != .edit) || $0 == "null" ? nil : $0 }, find: string("find"),
            block: number("block"), mode: string("mode").flatMap(PasteMode.init(rawValue:)), from: number("from"), to: number("to"),
            question: string("question"), note: string("note"))
        move.say = string("say")
        return move
    }

    /// The first JSON object in the reply that holds a move, or failing that the span from the first brace to the last. A model
    /// that writes a stray tag before its move, or a second object after it, still has its move read.
    private static func jsonObject(in reply: String) -> [String: JSONValue]? {
        let chars = Array(reply)
        var i = 0
        while i < chars.count {
            guard chars[i] == "{" else { i += 1; continue }
            var depth = 0, inString = false, escaped = false, j = i
            while j < chars.count {
                let c = chars[j]
                if inString {
                    if escaped { escaped = false } else if c == "\\" { escaped = true } else if c == "\"" { inString = false }
                } else if c == "\"" { inString = true }
                else if c == "{" { depth += 1 }
                else if c == "}" { depth -= 1; if depth == 0 { break } }
                j += 1
            }
            if depth == 0, j < chars.count, let object = (try? JSONValue.parse(String(chars[i...j])))?.objectValue,
               object["move"] != nil || object["kind"] != nil || object["action"] != nil || object["say"] != nil { return object }
            i += 1
        }
        guard let start = reply.firstIndex(of: "{"), let end = reply.lastIndex(of: "}"), start < end else { return nil }
        return (try? JSONValue.parse(String(reply[start...end])))?.objectValue
    }

    /// A model told to answer in JSON sometimes writes a tool call instead, such as
    /// `<invoke name="edit"><parameter name="file">a.py</parameter>...</invoke>`. Its name is the move and its parameters the fields.
    private static func toolCallObject(in reply: String) -> [String: JSONValue]? {
        func name(_ tag: Substring, drop prefix: String) -> String {
            tag.replacingOccurrences(of: prefix, with: "").replacingOccurrences(of: "\">", with: "")
        }
        guard let head = reply.range(of: #"<invoke name="[a-z_]+">"#, options: .regularExpression) else { return nil }
        var object: [String: JSONValue] = ["move": .string(name(reply[head], drop: "<invoke name=\""))]
        var rest = reply[head.upperBound...]
        while let open = rest.range(of: #"<parameter name="[a-z_]+">"#, options: .regularExpression),
              let close = rest.range(of: "</parameter>", range: open.upperBound..<rest.endIndex) {
            object[name(rest[open], drop: "<parameter name=\"")] = .string(String(rest[open.upperBound..<close.lowerBound]))
            rest = rest[close.upperBound...]
        }
        return object
    }

    /// The move in a few words, for the record and the candidate's own list of what it did.
    public var summary: String {
        func short(_ s: String?, _ n: Int = 60) -> String {
            let one = (s ?? "").replacingOccurrences(of: "\n", with: " ")
            return one.count > n ? String(one.prefix(n)) + "..." : one
        }
        switch kind {
        case .open: return "open \(file ?? "?")"
        case .edit: return "edit \(file ?? "?")\(find == nil ? " (whole file)" : "")"
        case .ask: return "ask: \(short(text))"
        case .paste: return "paste block \(block ?? 0) into \(file ?? "?") (\((mode ?? .whole).rawValue)\(mode == .lines ? " \(from ?? 0)-\(to ?? 0)" : ""))"
        case .run: return "run"
        case .submit: return "submit"
        case .answer: return "answer \(question ?? "?")"
        case .finish: return "finish"
        case .talk: return "talk"
        }
    }
}

/// What a simulated candidate is shown each move: what a person in the room sees, as text. The brief and the open phases' briefs,
/// the files (the open ones in full, with line numbers), the names of the example tests, the last run, the chat and the
/// candidate's own list of what it just did. Nothing the room holds back.
public enum CodebaseCandidateScreen {
    /// One recorded move for the list the candidate sees.
    public struct Done: Sendable, Hashable {
        public var move: String
        public var result: String
        public init(move: String, result: String) { self.move = move; self.result = result }
    }

    /// The most files' lines and results the screen prints, as a window would hold them.
    static let resultChars = 1_800

    @MainActor
    public static func render(_ session: CodebaseSession, opened: [String], done: [Done], promptsLeft: Int, runsLeft: Int) -> String {
        var out: [String] = []
        // The room's Submit button, said in words: without it an assessment's candidate pressed Finish, and nothing was judged.
        let handIn = session.format.submits
            ? "\n\nThis round ends with Submit: it runs every test once, hidden ones included, and that verdict is final. Finish submits first if you haven't."
            : ""
        out.append("# Where you are\n\nYou have \(promptsLeft) prompts and \(runsLeft) runs left.\(handIn)")

        out.append("# The task\n\n" + CodebaseAssistantPrompt.brief(question: session.question, openPhases: session.progress.open))
        let phaseLines = session.phases.map { phase -> String in
            let state = session.progress.open.contains(phase) ? (session.progress.isDone(phase) ? "done" : "open") : "locked"
            return "- \(phase.title): \(state)"
        }
        out.append("# Phases\n\n" + phaseLines.joined(separator: "\n"))

        let questions = session.openQuestions
        if !questions.isEmpty {
            let lines = questions.map { q in
                "- \(q.id)\(session.progress.answers[q.id] == nil ? "" : " (answered)"): \(q.question)"
            }
            out.append("# Questions to answer\n\n" + lines.joined(separator: "\n"))
        }

        // An app task's visible test files are read-only in the room, as they are here.
        let readOnly = session.readOnly
        let files = session.project.files.keys.sorted().map { path -> String in
            "\(path) (\(CodebaseReply.lines(of: session.project.files[path] ?? "").count) lines)\(readOnly.contains(path) ? ", read-only test file" : "")\(opened.contains(path) ? ", open" : "")"
        }
        let lead = session.framework.map { "The app runs in \($0.title); Run runs the read-only test files.\n" } ?? "The harness file is \(session.project.entry).\n"
        out.append("# Files\n\n" + lead + files.map { "- " + $0 }.joined(separator: "\n"))
        for path in opened where session.project.files[path] != nil {
            let numbered = (session.project.files[path] ?? "").split(separator: "\n", omittingEmptySubsequences: false)
                .enumerated().map { "\($0.offset + 1)| \($0.element)" }.joined(separator: "\n")
            out.append("## \(path)\n\n```\n\(numbered)\n```")
        }

        let tests = session.visibleTests.map(\.id)
        out.append("# Example tests (names only)\n\n" + (tests.isEmpty ? "none" : tests.joined(separator: ", ")))

        out.append("# The last run\n\n" + (session.lastRun.map(describe) ?? "You haven't run the tests yet."))

        if !session.chat.isEmpty {
            let chat = session.chat.enumerated().map { index, turn -> String in
                let newest = index >= session.chat.count - 2
                let reply = turn.state == .done ? (newest ? numberedBlocks(turn.reply.text) : brief(turn.reply.text, 500)) : "(no answer)"
                // The lookups as the room shows them: one line each, never what they returned.
                let looked = turn.lookups.isEmpty ? "" : "(" + turn.lookups.map(\.summary).joined(separator: "; ") + ")\n"
                return "You: \(brief(turn.prompt, newest ? 1_500 : 300))\n\nAssistant: \(looked)\(reply)"
            }
            out.append("# The chat\n\n" + chat.joined(separator: "\n\n---\n\n"))
        }

        if !done.isEmpty {
            let recent = done.suffix(12).enumerated().map { "\($0.offset + 1). \($0.element.move) -> \(brief($0.element.result, 400))" }
            out.append("# What you just did\n\n" + recent.joined(separator: "\n"))
        }
        return out.joined(separator: "\n\n")
    }

    /// A run of the round as the output under the editor shows it: tests per phase, a failing example's input and what came out,
    /// a large test by its number with its verdict and time, printed output. A run of the round has no hidden test to show.
    @MainActor
    public static func describe(_ run: CodebaseRun) -> String {
        if let report = run.report { return describe(app: run, report: report) }
        let result = run.result
        var lines: [String] = []
        if !result.status.ranTests {
            lines.append("The tests did not run: \(result.status.rawValue). \(brief(result.message ?? "", 900))")
            return lines.joined(separator: "\n")
        }
        let byID = Dictionary(run.dossier.tests.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        let isLarge = { (id: String) in byID[id]?.isLarge ?? false }
        for tally in run.result.phaseTallies(in: run.dossier).sorted(by: { $0.stage < $1.stage }) {
            lines.append("\(tally.stage): \(tally.passed) of \(tally.total) pass")
        }
        // Numbered within its phase, as the room numbers them; never by id, which names what it checks.
        var numbers: [String: Int] = [:]
        for c in result.testedCases where isLarge(c.testID) {
            let test = byID[c.testID]
            let phase = test?.stage ?? ""
            numbers[phase, default: 0] += 1
            let limit = test?.timeMs?.milliseconds(for: result.language).map { " of \(String(format: "%.1f", Double($0) / 1000)) s" } ?? ""
            let time = c.outcome == .timeout ? "ran out of time" : "\(String(format: "%.1f", c.timeMs / 1000)) s\(limit)"
            lines.append("\(phase): large test \(numbers[phase]!) \(c.passed ? "passes" : "fails"), \(time)")
        }
        let failed = result.cases.filter { !$0.passed }
        let shown = failed.filter { $0.visible && !isLarge($0.testID) }
        for c in shown.prefix(6) {
            var line = "FAIL \(c.testID)"
            if let error = c.error, !error.isEmpty { line += "\n  error: \(brief(error, 400))" }
            line += "\n  input: \(brief(c.args.map(\.compactText).joined(separator: " "), 300))"
            line += "\n  expected: \(brief(c.expected.compactText, 200))"
            if let actual = c.actual { line += "\n  got: \(brief(actual.compactText, 200))" }
            lines.append(line)
        }
        if shown.count > 6 { lines.append("... and \(shown.count - 6) more example tests fail") }
        if failed.isEmpty { lines.append("Everything run passes.") }
        // The examples' printing only, as the room's: a held-back test's printing could carry its input.
        let printed = result.cases.filter { $0.visible && !isLarge($0.testID) }.map(\.stdout)
        if let out = printed.first(where: { !$0.isEmpty }) { lines.append("Printed: \(brief(out, 300))") }
        return brief(lines.joined(separator: "\n"), resultChars)
    }

    /// An app task's run as the room's output lists it: the headline and the run's seconds, then the compile errors, what stopped
    /// the run, each failing test with its message and `file:line`, and the passing ones, each with what it printed. Only the
    /// visible tests are named.
    static func describe(app run: CodebaseRun, report: AppReport) -> String {
        let visible = run.dossier.tests.filter(\.visible)
        let lines = CodebaseAppRun.output(report, tests: visible, language: run.result.language)
        let passed = lines.filter { $0.kind == .passed }.count
        var out = ["\(CodebaseAppRun.headline(run.result.status, passed: passed, of: visible.count)) (\(String(format: "%.1f", run.result.wallTimeMs / 1000)) s)"]
        for line in lines {
            switch line.kind {
            case .compile, .stopped: out.append(brief(line.title, 600))
            case .failed:
                var text = "FAIL \(line.title)" + (line.place.map { " at \($0)" } ?? "")
                if let message = line.message, !message.isEmpty { text += "\n  \(brief(message, 400))" }
                out.append(text)
            case .passed: out.append("pass \(line.title)")
            }
            if let printed = line.output { out.append("  printed: \(brief(printed, 300))") }
        }
        return brief(out.joined(separator: "\n"), resultChars)
    }

    /// Adds "[code block N]" before each fenced block of a reply, so a paste can name one.
    public static func numberedBlocks(_ text: String) -> String {
        var out: [String] = []
        var inBlock = false
        var count = 0
        for line in text.split(separator: "\n", omittingEmptySubsequences: false) {
            let fence = line.trimmingCharacters(in: .whitespaces).hasPrefix("```")
            if fence, !inBlock { count += 1; out.append("[code block \(count)]") }
            if fence { inBlock.toggle() }
            out.append(String(line))
        }
        return out.joined(separator: "\n")
    }

    public static func brief(_ text: String, _ limit: Int) -> String {
        let t = text.trimmingCharacters(in: .whitespacesAndNewlines)
        return t.count > limit ? String(t.prefix(limit)) + " ..." : t
    }
}
