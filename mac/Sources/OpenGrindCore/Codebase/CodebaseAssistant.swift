import Foundation

/// The assistant's two models for one Codebase room. The fast one always; the strong one only where the format allows it.
public struct CodebaseAssistantModels: Sendable {
    public struct Choice: Sendable {
        public var client: any ChatModel
        /// The id sent to the provider.
        public var model: String
        public var effort: Effort?
        public init(client: any ChatModel, model: String, effort: Effort? = nil) {
            self.client = client; self.model = model; self.effort = effort
        }
    }

    public var fast: Choice
    /// The thinker's model (strong on request uses it, so the plan needs one new role, not two).
    public var strong: Choice?

    public init(fast: Choice, strong: Choice? = nil) { self.fast = fast; self.strong = strong }
}

/// Builds the assistant's request. What it may hold is fixed here and only here: the format's rules, the brief with the briefs
/// of the phases open now, the list of the project's files with their lengths, what its lookups found in the project as it was
/// then, and the conversation so far. Never the planted bugs, the explain keys, the reference, the chapter, the dossier or any
/// test: none of them is an input, and a lookup reads only the project's files.
public enum CodebaseAssistantPrompt {
    public struct Turn: Sendable, Hashable {
        public var prompt: String
        /// The lookups made before the reply, in order.
        public var lookups: [CodebaseLookup]
        public var reply: String
        public init(prompt: String, lookups: [CodebaseLookup] = [], reply: String) {
            self.prompt = prompt; self.lookups = lookups; self.reply = reply
        }
    }

    /// The most a reply may run to. Thinking counts against it: the fast model thinks by default, and a reply came back at 468
    /// characters, cut inside a code block, at 4,000 on 27 Nov. 16,000 leaves room for the thinking and a whole file's rewrite.
    public static let maxTokens = 16_000

    /// What the person is told, under a reply that stopped at the cap.
    public static let cutLine = "This reply was cut short."
    /// And under one that stopped for another reason than the limit.
    public static let earlyLine = "This reply stopped early."

    /// The system prompt for this format, brief and project.
    public static func system(rights: CodebaseAssistantRights, brief: String, project: BuildProject) throws -> String {
        let rules: String
        if let lines = rights.codeBlockLines {
            rules = try PromptLibrary.part("codebase-assistant-snippets", values: ["SNIPPET_LINES": String(lines)])
        } else {
            rules = try PromptLibrary.part("codebase-assistant-full")
        }
        return try PromptLibrary.render(PromptLibrary.template(.codebaseAssistant), name: PromptName.codebaseAssistant.rawValue, values: [
            "RULES": rules,
            "LANGUAGE": project.language.displayName,
            "LOOKUPS": String(CodebaseLookup.maxLookups),
            "PER_REPLY": String(CodebaseLookup.maxPerReply),
            "MATCHES": String(CodebaseLookup.maxMatches),
            "READ_LINES": String(rights.readLines),
            "BRIEF": brief.trimmingCharacters(in: .whitespacesAndNewlines),
            "FILES": fileList(project),
        ])
    }

    /// The project's files as the assistant first sees them: each path and its length, never its text.
    public static func fileList(_ project: BuildProject) -> String {
        project.files.keys.sorted().map { path in
            let count = CodebaseLookup.lines(of: project.files[path] ?? "").count
            return "\(path) (\(count) \(count == 1 ? "line" : "lines"))"
        }.joined(separator: "\n")
    }

    /// The question's brief and the briefs of the phases open now, which is all the room has told the person.
    public static func brief(question: CodebaseQuestion, openPhases: [CodebasePhase]) -> String {
        ([question.statement] + openPhases.map { "\($0.title): \($0.brief)" }).joined(separator: "\n\n")
    }

    /// What the model is told when its lookups for one answer are spent.
    public static func lookupsSpent() throws -> String { try PromptLibrary.part("codebase-assistant-lookups-spent") }

    /// Lookups' messages, a pair for each round: the lines the model wrote in one reply, and what they got back, together and in
    /// the same order. A lookup with no round (saved before a reply could ask for several) is a round of its own.
    public static func messages(_ lookups: [CodebaseLookup]) -> [ChatMessage] {
        var rounds: [[CodebaseLookup]] = []
        for lookup in lookups {
            if let round = lookup.round, let last = rounds.last?.last, last.round == round {
                rounds[rounds.count - 1].append(lookup)
            } else {
                rounds.append([lookup])
            }
        }
        return rounds.flatMap { round in
            [ChatMessage.assistant(round.map(\.line).joined(separator: "\n")), .user(round.map(\.result).joined(separator: "\n\n"))]
        }
    }

    /// One call: the system prompt, the earlier turns as the person saw them (each with its lookups), the new prompt and the
    /// lookups made for it so far. With `continuing`, the reply that was cut short so far follows them, and the request asks the
    /// model to carry on from where it stopped.
    public static func request(
        rights: CodebaseAssistantRights, brief: String, project: BuildProject, history: [Turn], prompt: String,
        lookups: [CodebaseLookup] = [], model: String, effort: Effort?, continuing partial: String? = nil
    ) throws -> ChatRequest {
        var messages: [ChatMessage] = []
        for turn in history {
            messages.append(.user(turn.prompt))
            messages += Self.messages(turn.lookups)
            messages.append(.assistant(turn.reply))
        }
        messages.append(.user(prompt))
        messages += Self.messages(lookups)
        if let partial {
            messages.append(.assistant(partial))
            messages.append(.user(try PromptLibrary.part("codebase-assistant-continue")))
        }
        // The conversation only grows, by lookups within an answer and by turns between answers: a breakpoint on its end lets the
        // next call read all of it from the cache where the route caches, not only the system prompt.
        messages[messages.count - 1].cacheBreakpoint = true
        return ChatRequest(
            model: model, system: [SystemBlock(try system(rights: rights, brief: brief, project: project), cache: true)],
            messages: messages, maxTokens: maxTokens, effort: effort, purpose: .assistant)
    }
}
