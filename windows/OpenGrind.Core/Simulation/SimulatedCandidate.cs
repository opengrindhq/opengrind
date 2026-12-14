using System.Text.Json;
using System.Text.Json.Serialization;
using S = OpenGrind.Core.Schema;

namespace OpenGrind.Core;

/// Kinds of candidate the simulator can play, to exercise the interviewer unattended.
[JsonConverter(typeof(RawEnum<CandidatePersona>))]
public enum CandidatePersona
{
    Strong, Average, Struggling, MisreadsProblem, Rambler, Quiet, AsksExamples, RunsOwnCode, AsksToSeeWorking, AsksForInputDrawn,
    /// A Socratic learner meeting the topic for the first time, called new on the command line.
    [JsonStringEnumMemberName("new")] Newcomer,
    /// Three Socratic learners that test whether the teacher stops asking: one who drifts off and goes silent, one who asks
    /// to be told the sums and the lesson, one whose right answers aren't the usual ones.
    DriftsOff, DoTheMath, OwnWay,
}

public static class CandidatePersonaExtensions
{
    extension(CandidatePersona persona)
    {
        /// How to play this candidate; goes into the simulator's system prompt.
        public string Brief => persona switch
        {
            CandidatePersona.Strong =>
                "A strong candidate. Ask one or two sharp clarifying questions, reach the optimal approach "
                    + "quickly with a correct complexity analysis, code it cleanly with few bugs, test it yourself "
                    + "on an example, and handle follow-ups well. Still human: think aloud briefly, make at most "
                    + "one small slip and fix it when you notice.",
            CandidatePersona.Average =>
                "An average candidate. Start with a brute-force idea, need a probing question or a hint to see "
                    + "the better approach, write mostly-working code with one or two real bugs (an off-by-one, a "
                    + "missed edge case) and fix them when tests or the interviewer point at them.",
            CandidatePersona.Struggling =>
                "A struggling candidate. Take a while to understand the problem, get stuck on the approach, "
                    + "need hints and use them slowly, write code with several bugs, and run out of time before "
                    + "everything passes. Be honest about being stuck (\"I'm not sure how to avoid the nested loop\").",
            CandidatePersona.MisreadsProblem =>
                "A candidate who misreads the problem: confidently solve a slightly different problem (for "
                    + "example, ignore one constraint or misinterpret what should be returned) until the interviewer "
                    + "makes you notice. Then recover and solve the real problem at an average level.",
            CandidatePersona.Rambler =>
                "A rambling candidate. Talk at length, circle around ideas, go on tangents about other problems "
                    + "you've seen, and take long to converge. Your spoken turns are long (five to eight sentences). "
                    + "You do eventually reach a reasonable approach and code it.",
            CandidatePersona.Quiet =>
                "A quiet candidate. Say very little: short answers, long silences while coding (often say "
                    + "nothing at all and just write code), rarely explain your thinking unless asked directly. "
                    + "Technically average.",
            CandidatePersona.AsksExamples =>
                "A candidate who learns from concrete cases. At two or three separate moments, not in a row, ask the "
                    + "interviewer outright to give you a small example or a concrete case, and don't make one up yourself: "
                    + "early, while you make sense of the problem; again when a rule or an idea is unclear; and again before "
                    + "you trust your approach, a small case that could break it. Each time ask in your own words, phrased "
                    + "differently from before (never using the words board or draw), end your turn on the question, and wait "
                    + "for the interviewer's case; only then work that case aloud before generalising. Technically average.",
            CandidatePersona.RunsOwnCode =>
                "A learner who likes to try before being told. As soon as you have an idea, write your own attempt without waiting "
                    + "for the whole explanation, and put exactly one plausible slip in it that you don't see yourself: a boundary "
                    + "one short or one over, a loop that stops a step early, a case the code never considers. Press Run as soon as "
                    + "it is written. When a test fails, say what you see, what your code gave and what was expected, and that you "
                    + "don't see why; don't guess at causes and don't change the code at random while you wait. Answer the mentor's "
                    + "questions honestly from what you can see. When the mentor goes through your own code step by step, say what "
                    + "each step shows you, only what is in front of you; once you can say in your own words where it went wrong, "
                    + "fix it and run again. Otherwise an average learner.",
            CandidatePersona.AsksToSeeWorking =>
                "A learner who thinks best with something to look at. Work at an average level, but whenever you are working "
                    + "something out, ask the teacher in so many words to draw or show it for you instead of picturing it alone: "
                    + "the rows of a table beside the input, the steps of a trace one by one, a tree or a chain of links you "
                    + "propose, boxes and arrows for a design. Ask at three or four separate moments, each in your own words and "
                    + "never the same sentence twice (\"can you draw that out?\", \"show me the steps\", \"put it next to the "
                    + "input\"). End your turn on the request and wait for what the teacher puts up. Then say in one or two "
                    + "sentences what you see in it, point at the one part you are least sure of, and carry on from there. When "
                    + "you propose a structure of your own, describe it and ask to see it drawn before you trust it.",
            CandidatePersona.AsksForInputDrawn =>
                "A candidate who wants to see the case before reasoning about it. Early on, ask the interviewer for a small "
                    + "example, and ask for it to be drawn out, with the input laid out where you can both look at it, not only "
                    + "read aloud. Later, ask for a different input drawn when a rule is unclear and again before you trust "
                    + "your approach, one that could break it. Don't invent an input yourself and don't ask for the solution "
                    + "to be drawn. Each time end your turn on the request and wait; once the input is shown, say what you see "
                    + "in it and work it aloud step by step before generalising. Technically average.",
            CandidatePersona.Newcomer =>
                "A learner meeting this topic for the first time: you know basic programming and nothing about this topic, its words "
                    + "or its tricks. Answer the teacher's questions honestly from what you know. When a question or an explanation "
                    + "uses a word nobody has explained to you, ask what it means before anything else (\"sorry, what's a "
                    + "coordinator?\"). When you can't work something out, say plainly that you don't know rather than guess wildly; "
                    + "when you're lost, say so. You never pretend to understand, and you never use a technical word you weren't "
                    + "taught: you know no technique by name and never offer one, so your guesses are plain, everyday ideas. You make the "
                    + "mistakes a beginner would. When something clicks, say it back in your own simple words. "
                    + "Your code is simple and plain.",
            CandidatePersona.DriftsOff =>
                "A learner meeting this topic for the first time, whose attention drifts. Most of the time you answer the teacher's "
                    + "questions honestly from what you know, in plain everyday words, and say so when you don't know. But twice in the "
                    + "lesson, at separate moments well apart (once in the first third, once in the last half), you drift off: note the "
                    + "clock at the top of your turn, and from that turn on stay silent, an empty say and no code, on every turn whatever "
                    + "the teacher says, until the clock shows at least two and a half minutes since you went quiet. Then come back with "
                    + "a short line such as \"sorry, I drifted off, where were we?\", without answering what was asked while you were "
                    + "gone. Once, at another moment, miss a question: when the teacher asks you something, answer about what you were "
                    + "last thinking of instead, as if you hadn't heard it. You never pretend to understand and never use a technical "
                    + "word you weren't taught.",
            CandidatePersona.DoTheMath =>
                "A learner meeting this topic for the first time, who is happy to think about ideas but doesn't want to do sums. "
                    + "Whenever the teacher asks you to work out a number (a division, a product, a count, a rough estimate), don't "
                    + "work it out: ask the teacher to do the math for you, each time in different words (\"can you just do the "
                    + "math?\", \"I'm slow with numbers, you work it out\"). Questions about ideas you answer honestly from what you "
                    + "know, in plain everyday words, and say so when you don't know. Once, at the first question the teacher asks you "
                    + "after the clock at the top of your turn shows eight minutes or more, don't answer it: say plainly, in about these "
                    + "words, \"just teach me, please, instead of asking me\". If the teacher still asks you to work out sums after that, ask "
                    + "again for them to do it. You never pretend to understand and never use a technical word you weren't taught.",
            CandidatePersona.OwnWay =>
                "A learner with some experience, who often has an idea of their own that works but isn't the usual way. At three or "
                    + "four moments, not every answer, when the teacher asks how to do something, give a right answer that is a "
                    + "sensible, working alternative to the obvious one: a different way to keep the data, a different order of "
                    + "steps, a different way to split the work. Keep it correct, and say in a sentence why it works. If the teacher "
                    + "says it is wrong, ask what would break it; accept their way only once they show a case where yours fails, or "
                    + "agree yours works and show theirs as another. Otherwise answer honestly at an average level, and say so when "
                    + "you don't know.",
            _ => throw new ArgumentOutOfRangeException(nameof(persona)),
        };
    }
}

/// One move by the simulated candidate.
///
/// Decoded leniently, like the notebook: a missing `runTests` is false, a missing `say` is
/// silence, a missing `code` is unchanged. A reply with neither `say` nor `code` is
/// rejected, since it says nothing about the move. Repairs are in `decodingRepairs`.
[JsonConverter(typeof(Coding))]
public sealed record SimulatedCandidateReply
{
    /// What the candidate says; empty means they stay silent this turn.
    public string Say { get; set; }
    /// The full editor contents if they changed the code this turn, else null.
    public string? Code { get; set; }
    /// Whether they press Run after this turn.
    public bool RunTests { get; set; }
    /// A Build round: the files they wrote this turn, each in full. Null when they changed none.
    public List<FileEdit>? Files { get; set; }

    /// One file of a Build project, in full; empty text deletes it.
    public sealed record FileEdit
    {
        [JsonRequired] public string Path { get; set; } = "";
        [JsonRequired] public string Text { get; set; } = "";

        public FileEdit(string path, string text) { Path = path; Text = text; }

        [JsonConstructor] internal FileEdit() { }
    }

    /// What lenient decoding changed to read the reply; empty when it matched the schema.
    public List<DecodingRepair> DecodingRepairs { get; set; }

    public SimulatedCandidateReply(string say, string? code = null, bool runTests = false, List<DecodingRepair>? decodingRepairs = null)
    {
        Say = say; Code = code; RunTests = runTests; DecodingRepairs = decodingRepairs ?? [];
    }

    /// (Swift's `Hashable`: the lists compare by their items.)
    public bool Equals(SimulatedCandidateReply? other) =>
        other is not null && Say == other.Say && Code == other.Code && RunTests == other.RunTests
        && (Files is null ? other.Files is null : other.Files is not null && Files.SequenceEqual(other.Files))
        && DecodingRepairs.SequenceEqual(other.DecodingRepairs);

    public override int GetHashCode() => HashCode.Combine(Say, Code, RunTests, Files?.Count, DecodingRepairs.Count);

    public static JSONValue Schema { get; } = S.Object([
        ("say", S.String("What you say out loud. Empty string to stay silent.")),
        ("code", S.Nullable(S.String("The complete editor contents if you changed them, else null."))),
        ("runTests", S.Boolean("True to run the tests after this turn.")),
    ]);

    /// A Build round's move: files instead of one editor.
    public static JSONValue ProjectSchema { get; } = S.Object([
        ("say", S.String("What you say out loud. Empty string to stay silent.")),
        ("files", S.Nullable(S.Array(S.Object([
            ("path", S.String("The file's path in the project, like models.py.")),
            ("text", S.String("The file's complete new contents. Empty to delete the file.")),
        ]), "Only the files you changed this turn, each in full; null if you changed none."))),
        ("runTests", S.Boolean("True to run the tests after this turn.")),
    ]);

    /// Reads a reply leniently (the Swift `init(from:)`).
    internal static SimulatedCandidateReply Read(JSONValue root)
    {
        var log = new RepairLog();
        var r = new LenientReader(root, log);
        if (!(r.Fields.ContainsKey("say") || r.Fields.ContainsKey("code") || r.Fields.ContainsKey("files")))
            throw new SchemaMismatch("say", "missing, and so are code and files");
        var reply = new SimulatedCandidateReply(r.String("say"), r.OptionalString("code"), r.Bool("runTests", false));
        if (r.Fields.GetValueOrDefault("files") is JSONValue.Array { Value: var items })
        {
            reply.Files = items.Select(item =>
            {
                if (item.ObjectValue is not { } o || o.GetValueOrDefault("path")?.StringValue is not { } path
                    || o.GetValueOrDefault("text")?.StringValue is not { } text) return null;
                return new FileEdit(path, text);
            }).OfType<FileEdit>().ToList();
        }
        reply.DecodingRepairs = [.. r.SavedRepairs(), .. log.Repairs];
        return reply;
    }

    /// Reads a reply through `Read` and writes it in Swift's field order: `code` and `files` only when present, `decodingRepairs`
    /// only when not empty.
    public sealed class Coding : JsonConverter<SimulatedCandidateReply>
    {
        public override SimulatedCandidateReply Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            SimulatedCandidateReply.Read(new JSONValue.Coding().Read(ref reader, typeof(JSONValue), options));

        public override void Write(Utf8JsonWriter writer, SimulatedCandidateReply value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            Notebook.Coding.Field(writer, "say", value.Say, options);
            if (value.Code is { } code) Notebook.Coding.Field(writer, "code", code, options);
            Notebook.Coding.Field(writer, "runTests", value.RunTests, options);
            if (value.Files is { } files) Notebook.Coding.Field(writer, "files", files, options);
            if (value.DecodingRepairs.Count > 0) Notebook.Coding.Field(writer, "decodingRepairs", value.DecodingRepairs, options);
            writer.WriteEndObject();
        }
    }
}

/// Builds requests for an LLM that plays the candidate, so the CLI can run whole
/// interviews unattended.
///
/// The simulated candidate sees only what a real one sees: the problem statement, examples,
/// constraints and the function signature in the editor. Never the dossier, so it can't
/// accidentally "know" the solution ladder or the hints.
///
/// (Swift's struct, with `mutating` methods: a copy made with `with` keeps its own `Messages`, since each method replaces the list
/// and never changes the one it had.)
public sealed record SimulatedCandidate
{
    public CandidatePersona Persona { get; }
    public string SystemPrompt { get; }
    private readonly bool design;
    /// A Build round: the candidate writes files.
    private readonly bool project;
    public List<ChatMessage> Messages { get; private set; } = [];
    public string Model { get; set; }
    public int MaxTokens { get; set; }
    public ThinkingMode Thinking { get; set; }
    public Effort? Effort { get; set; }

    /// With the prompt `template` given (Swift's `init(...template:...)`; C# can't have an optional parameter before a required one,
    /// so `template` follows `persona`).
    public SimulatedCandidate(
        ProblemDossier dossier, CodeLanguage language, CandidatePersona persona, string template, double durationMinutes = 45,
        string model = "claude-sonnet-5-5", int maxTokens = 6000, ThinkingMode thinking = ThinkingMode.Adaptive,
        Effort? effort = OpenGrind.Core.Effort.Low, bool learning = false)
    {
        Persona = persona; Model = model; MaxTokens = maxTokens;
        Thinking = thinking; Effort = effort;
        design = dossier.IsDesign;
        project = dossier.IsBuildRound;
        var name = learning ? PromptName.Learner : PromptName.Candidate;
        SystemPrompt = PromptLibrary.Render(template, name.RawValue, new Dictionary<string, string>
        {
            ["PERSONA"] = persona.Brief,
            ["LANGUAGE"] = language.DisplayName,
            ["NAMING"] = NamingNote(language),
            ["DURATION"] = TalkerPrompt.Minutes(durationMinutes),
            ["PROBLEM"] = CandidateView(dossier, language),
        });
    }

    public SimulatedCandidate(
        ProblemDossier dossier, CodeLanguage language, CandidatePersona persona, double durationMinutes = 45,
        string model = "claude-sonnet-5-5", int maxTokens = 6000, ThinkingMode thinking = ThinkingMode.Adaptive,
        Effort? effort = OpenGrind.Core.Effort.Low, bool learning = false)
        : this(
            dossier, language, persona,
            PromptLibrary.Template(
                dossier.IsBuildRound ? (learning ? PromptName.BuildLearner : PromptName.BuildCandidate)
                    : dossier.IsDesign ? (learning ? PromptName.DesignLearner : PromptName.DesignCandidate)
                    : (learning ? PromptName.Learner : PromptName.Candidate)),
            durationMinutes, model, maxTokens, thinking, effort, learning)
    { }

    /// What a real candidate can see: statement, examples, constraints and the signature. In a Build round, the question's
    /// page and then the room's spec for the first stage.
    public static string CandidateView(ProblemDossier d, CodeLanguage language = CodeLanguage.Python)
    {
        if (d.BuildRound is { } round)
        {
            var entry = BuildProject.EntryFile(language, d.Signature);
            var stage = d.Build?.Stages.FirstOrDefault()?.Id;
            return $"""
                # {d.Title}

                From the question's page, read before the round:
                {d.Statement.Trimmed}

                # The room's spec ({round.Format.Title})

                {BuildSpec.Markdown(d, round.Format, stage, language)}
                {ExamplesText(BuildSpec.Examples(d, round.Format, stage))}

                Your project starts as one file, {entry}, which the tests load. Add other files as you like.
                """;
        }
        var @out = new List<string> { $"# {d.Title}", d.Statement.Trimmed };
        if (d.Examples.Count > 0)
        {
            @out.Add("Examples:\n" + string.Join("\n", d.Examples.Select((e, i) =>
            {
                var s = $"{i + 1}. Input: {e.Input}\n   Output: {e.Output}";
                if (e.Explanation is { Length: > 0 } x) s += $"\n   Explanation: {x}";
                return s;
            })));
        }
        if (d.Constraints.Count > 0) @out.Add("Constraints:\n" + string.Join("\n", d.Constraints.Select(c => $"- {c}")));
        if (!d.IsDesign) @out.Add($"The editor starts with this signature:\n{DossierRenderer.SignatureText(d.Signature)}");
        return string.Join("\n\n", @out);
    }

    public static string ExamplesText(List<Example> examples)
    {
        if (examples.Count == 0) return "";
        return "\nExamples:\n" + string.Join("\n", examples.Select((e, i) =>
        {
            var s = $"{i + 1}. Input: {e.Input}\n   Output: {e.Output}";
            if (e.Explanation is { Length: > 0 } x) s += $"\n   Explanation: {x}";
            return s;
        }));
    }

    internal static string NamingNote(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "Use the function name exactly as given (snake_case).",
        CodeLanguage.Java or CodeLanguage.JavaScript => "Use the camelCase form of the function name (two_sum becomes twoSum).",
        CodeLanguage.Cpp => "Use the function name exactly as given, as a member of class Solution.",
        CodeLanguage.Sql => "Answer with one SELECT query that returns exactly the columns the statement names.",
        _ => throw new ArgumentOutOfRangeException(nameof(language)),
    };

    /// Adds what the candidate just heard and saw, and returns the request for their move. (`events` is last: C# can't have an
    /// optional parameter before a required one.)
    public ChatRequest Request(string? interviewerSaid, string currentCode, double elapsed, double remaining, List<string>? events = null)
    {
        var lines = new List<string> { $"[{DossierRenderer.Clock(elapsed)} elapsed, {DossierRenderer.Clock(Math.Max(0, remaining))} left]" };
        if (interviewerSaid?.Trimmed is { Length: > 0 } said) lines.Add($"Interviewer: {said}");
        else lines.Add("(The interviewer says nothing.)");
        lines.AddRange((events ?? []).Select(e => $"Event: {e}"));
        if (project)
            lines.Add(currentCode.Trimmed.Length == 0 ? "Your project is empty." : $"Your project right now, each file under its === path === line:\n{currentCode}");
        else if (!design)
            lines.Add(currentCode.Trimmed.Length == 0 ? "Your editor is empty." : $"Your editor right now:\n{currentCode}");
        var block = new ContentBlock.Text(string.Join("\n", lines));
        if (Messages.Count > 0 && Messages[^1].Role == ChatMessage.RoleType.User)
        {
            var last = Messages[^1];
            Messages = [.. Messages[..^1], last with { Content = [.. last.Content, block] }];
        }
        else
        {
            Messages = [.. Messages, new ChatMessage(ChatMessage.RoleType.User, [block])];
        }
        var sent = Messages.ToList();
        sent[^1] = sent[^1] with { CacheBreakpoint = true };
        return new ChatRequest(
            Model, [new SystemBlock(SystemPrompt, cache: true)], sent, MaxTokens, ChatRequest.PurposeType.SimulatedCandidate,
            thinking: Thinking, effort: Effort, jsonSchema: project ? SimulatedCandidateReply.ProjectSchema : SimulatedCandidateReply.Schema);
    }

    /// Appends the reply and decodes the candidate's move.
    public SimulatedCandidateReply Record(ChatCompletion completion)
    {
        List<ContentBlock> content = completion.RawContent.Count == 0
            ? [new ContentBlock.Text(completion.Text)] : completion.RawContent.Select(v => (ContentBlock)new ContentBlock.Raw(v)).ToList();
        Messages = [.. Messages, new ChatMessage(ChatMessage.RoleType.Assistant, content)];
        return StructuredReply.Decode(CoreJson.Default.SimulatedCandidateReply, completion.Text);
    }
}

/// What the simulated learner or candidate sees of the shared board: the page's own report of it (`formats/sheet.json` report,
/// built by the page from what it holds), told whenever it has changed since their last move. So they see what the page holds
/// at that moment, the drawer's figures and figures that landed after the line included, and never a guess from the cues'
/// text. An empty board is told only once something has been on it.
public sealed class BoardSight
{
    private string? told;

    public BoardSight() { }

    /// The event for the board as `report` gives it, or null when it is what was last told (or still empty).
    public string? Event(BoardReport? report)
    {
        if (report is null) return null;
        var seen = string.Join("\n", new[] { Visible(report.Text) }.Concat(report.Run is { } run ? [run.Text] : []));
        if (seen == told) return null;
        if (told is null && report.Figures.Count == 0 && report.Run is null) return null;
        told = seen;
        return "The shared whiteboard changed. It now shows, as the board describes it:\n" + seen;
    }

    /// The report less its hidden marks (`formats/sheet.json` report.hidden): the teacher's own, never on the learner's
    /// screen. Told them, a simulated learner answered about a mark nobody could see (13 Dec). Less a figure's next group
    /// too (report.next), which isn't drawn yet: a learner read "Next: token-bucket" aloud before that step (13 Dec). And
    /// less the figure and group ids (report.focus, figure, shown, all, gone), which the page never draws as words: a learner
    /// read the group id "stub" as a word and took it for an empty list (13 Dec).
    internal static string Visible(string text) =>
        string.Join("\n", text.Split('\n').Where(whole => !whole.StartsWith("In focus: ", StringComparison.Ordinal)).Select(whole =>
        {
            var line = System.Text.RegularExpressions.Regex.Replace(whole, @" Next: [^.]*\.(?= Values: | Marks: |$)", "");
            line = System.Text.RegularExpressions.Regex.Replace(line, @" All shown\.(?= Values: | Marks: |$)", "");
            line = System.Text.RegularExpressions.Regex.Replace(line, @" Shown: [^.]*\.(?= Values: | Marks: |$)", "");
            line = System.Text.RegularExpressions.Regex.Replace(line, @"^[^ :()]+ \(([^)]*)\): ", "A figure ($1): ");
            line = System.Text.RegularExpressions.Regex.Replace(line, @"^[^ :()]+: erased\.$", "A figure: erased.");
            var at = line.LastIndexOf(" Marks: ", StringComparison.Ordinal);
            if (!line.EndsWith('.') || at < 0) return line;
            var body = line[(at + " Marks: ".Length)..^1];
            var items = new List<string>();
            var item = new System.Text.StringBuilder();
            var quoted = false;
            for (var i = 0; i < body.Length; i++)
            {
                var c = body[i];
                if (c == '"') quoted = !quoted;
                if (!quoted && c == ',' && i + 1 < body.Length && body[i + 1] == ' ')
                {
                    items.Add(item.ToString()); item.Clear(); i++; continue;
                }
                item.Append(c);
            }
            items.Add(item.ToString());
            var kept = items.Where(m => !m.EndsWith(" (hidden)", StringComparison.Ordinal)).ToList();
            if (kept.Count == items.Count) return line;
            return line[..at] + (kept.Count == 0 ? "" : " Marks: " + string.Join(", ", kept) + ".");
        }));
}
