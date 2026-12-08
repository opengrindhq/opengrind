namespace OpenGrind.Core;

/// The assistant's two models for one Codebase room. The fast one always; the strong one only where the format allows it.
public sealed record CodebaseAssistantModels
{
    public sealed record Choice
    {
        public IChatModel Client { get; set; }
        /// The id sent to the provider.
        public string Model { get; set; }
        public Effort? Effort { get; set; }

        public Choice(IChatModel client, string model, Effort? effort = null)
        {
            Client = client; Model = model; Effort = effort;
        }
    }

    public Choice Fast { get; set; }
    /// The thinker's model (strong on request uses it, so the plan needs one new role, not two).
    public Choice? Strong { get; set; }

    public CodebaseAssistantModels(Choice fast, Choice? strong = null)
    {
        Fast = fast; Strong = strong;
    }
}

/// Builds the assistant's request. What it may hold is fixed here and only here: the format's rules, the brief with the briefs
/// of the phases open now, the list of the project's files with their lengths, what its lookups found in the project as it was
/// then, and the conversation so far. Never the planted bugs, the explain keys, the reference, the chapter, the dossier or any
/// test: none of them is an input, and a lookup reads only the project's files.
public static class CodebaseAssistantPrompt
{
    public sealed record Turn
    {
        public string Prompt { get; set; }
        /// The lookups made before the reply, in order.
        public List<CodebaseLookup> Lookups { get; set; }
        public string Reply { get; set; }

        public Turn(string prompt, string reply, List<CodebaseLookup>? lookups = null)
        {
            Prompt = prompt; Lookups = lookups ?? []; Reply = reply;
        }
    }

    /// The most a reply may run to. Thinking counts against it: the fast model thinks by default, and a reply came back at 468
    /// characters, cut inside a code block, at 4,000 on 27 Nov. 16,000 leaves room for the thinking and a whole file's rewrite.
    public const int MaxTokens = 16_000;

    /// What the person is told, under a reply that stopped at the cap.
    public const string CutLine = "This reply was cut short.";
    /// And under one that stopped for another reason than the limit.
    public const string EarlyLine = "This reply stopped early.";

    /// The system prompt for this format, brief and project.
    public static string System(CodebaseAssistantRights rights, string brief, BuildProject project)
    {
        string rules;
        if (rights.CodeBlockLines is { } lines)
        {
            rules = PromptLibrary.Part("codebase-assistant-snippets", new Dictionary<string, string> { ["SNIPPET_LINES"] = lines.ToString() });
        }
        else
        {
            rules = PromptLibrary.Part("codebase-assistant-full");
        }
        return PromptLibrary.Render(PromptLibrary.Template(PromptName.CodebaseAssistant), PromptName.CodebaseAssistant.RawValue, new Dictionary<string, string>
        {
            ["RULES"] = rules,
            ["LANGUAGE"] = project.Language.DisplayName,
            ["LOOKUPS"] = CodebaseLookup.MaxLookups.ToString(),
            ["PER_REPLY"] = CodebaseLookup.MaxPerReply.ToString(),
            ["MATCHES"] = CodebaseLookup.MaxMatches.ToString(),
            ["READ_LINES"] = rights.ReadLines.ToString(),
            ["BRIEF"] = brief.Trim(),
            ["FILES"] = FileList(project),
        });
    }

    /// The project's files as the assistant first sees them: each path and its length, never its text.
    public static string FileList(BuildProject project) =>
        string.Join("\n", project.Files.Keys.OrderBy(k => k, StringComparer.Ordinal).Select(path =>
        {
            var count = CodebaseLookup.Lines(project.Files[path]).Count;
            return $"{path} ({count} {(count == 1 ? "line" : "lines")})";
        }));

    /// The question's brief and the briefs of the phases open now, which is all the room has told the person.
    public static string Brief(CodebaseQuestion question, List<CodebasePhase> openPhases) =>
        string.Join("\n\n", new[] { question.Statement }.Concat(openPhases.Select(p => $"{p.Title}: {p.Brief}")));

    /// What the model is told when its lookups for one answer are spent.
    public static string LookupsSpent() => PromptLibrary.Part("codebase-assistant-lookups-spent");

    /// Lookups' messages, a pair for each round: the lines the model wrote in one reply, and what they got back, together and in
    /// the same order. A lookup with no round (saved before a reply could ask for several) is a round of its own.
    public static IEnumerable<ChatMessage> Messages(List<CodebaseLookup> lookups)
    {
        var rounds = new List<List<CodebaseLookup>>();
        foreach (var lookup in lookups)
        {
            if (lookup.Round is { } round && rounds.Count > 0 && rounds[^1][^1].Round == round) rounds[^1].Add(lookup);
            else rounds.Add([lookup]);
        }
        return rounds.SelectMany(r => new[]
        {
            ChatMessage.Assistant(string.Join("\n", r.Select(l => l.Line))), ChatMessage.User(string.Join("\n\n", r.Select(l => l.Result))),
        });
    }

    /// One call: the system prompt, the earlier turns as the person saw them (each with its lookups), the new prompt and the
    /// lookups made for it so far. With `continuing`, the reply that was cut short so far follows them, and the request asks the
    /// model to carry on from where it stopped.
    public static ChatRequest Request(
        CodebaseAssistantRights rights, string brief, BuildProject project, List<Turn> history, string prompt,
        string model, Effort? effort, string? continuing = null, List<CodebaseLookup>? lookups = null)
    {
        var messages = new List<ChatMessage>();
        foreach (var turn in history)
        {
            messages.Add(ChatMessage.User(turn.Prompt));
            messages.AddRange(Messages(turn.Lookups));
            messages.Add(ChatMessage.Assistant(turn.Reply));
        }
        messages.Add(ChatMessage.User(prompt));
        messages.AddRange(Messages(lookups ?? []));
        if (continuing is { } partial)
        {
            messages.Add(ChatMessage.Assistant(partial));
            messages.Add(ChatMessage.User(PromptLibrary.Part("codebase-assistant-continue")));
        }
        // The conversation only grows, by lookups within an answer and by turns between answers: a breakpoint on its end lets the
        // next call read all of it from the cache where the route caches, not only the system prompt.
        messages[^1].CacheBreakpoint = true;
        return new ChatRequest(
            model, [new SystemBlock(System(rights, brief, project), cache: true)], messages, MaxTokens, ChatRequest.PurposeType.Assistant,
            effort: effort);
    }
}
