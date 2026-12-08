using System.Text.Json;
using System.Text.Json.Serialization;
using S = OpenGrind.Core.Schema;

namespace OpenGrind.Core;

/// What a Learn session ends with instead of a report: the pattern, the key insight, the
/// mistakes made and what to try next. A study note, so there is no score and no hire signal anywhere in it.
///
/// Decoded leniently, like the report: a bad mistake or next step is dropped, a near-miss kind is mapped, missing text is left
/// empty. A reply is rejected only when it has neither a key insight nor a pattern, which is all a summary is for. What was repaired
/// is in `DecodingRepairs`.
[JsonConverter(typeof(Coding))]
public sealed partial record LearnSummary
{
    /// One or two sentences on how the session went, to the learner.
    public string Headline { get; set; }
    public PatternType Pattern { get; set; }
    public string KeyInsight { get; set; }
    /// The optimal solution in a paragraph: what it keeps, each step, why it's right, its cost.
    public string HowItWorks { get; set; }
    public List<MistakeType> Mistakes { get; set; }
    /// Problems or patterns this one is related to, a sentence each.
    public List<string> Connections { get; set; }
    /// Most useful first.
    public List<NextStep> NextSteps { get; set; }
    /// The optimal solution in the session's final language; null when the model couldn't write one.
    public string? SolutionCode { get; set; }
    /// A walkthrough's steps the session reached, a sentence each with the step's answer; null for a Socratic lesson.
    public List<string>? Covered { get; set; }
    /// A walkthrough's questions from the learner, with the answers; null for a Socratic lesson.
    public List<QuestionType>? Questions { get; set; }
    public List<DecodingRepair> DecodingRepairs { get; set; }

    public LearnSummary(
        string headline, PatternType pattern, string keyInsight, string howItWorks, List<MistakeType> mistakes,
        List<string> connections, List<NextStep> nextSteps, string? solutionCode, List<string>? covered = null,
        List<QuestionType>? questions = null, List<DecodingRepair>? decodingRepairs = null)
    {
        Headline = headline; Pattern = pattern; KeyInsight = keyInsight; HowItWorks = howItWorks;
        Mistakes = mistakes; Connections = connections; NextSteps = nextSteps;
        SolutionCode = solutionCode; Covered = covered; Questions = questions; DecodingRepairs = decodingRepairs ?? [];
    }

    /// A question the learner asked in a walkthrough, and the teacher's answer. (Swift's `Question`; C# can't name a type
    /// and its property alike.)
    public sealed record QuestionType
    {
        [JsonRequired] public string Question { get; set; } = "";
        [JsonRequired] public string Answer { get; set; } = "";
        /// Minutes into the session, when known.
        public double? Minute { get; set; }

        public QuestionType(string question, string answer, double? minute)
        {
            Question = question; Answer = answer; Minute = minute;
        }

        [JsonConstructor] internal QuestionType() { }
    }

    /// The pattern's name, null when the model left it empty (History's row shows it).
    public string? PatternName => Pattern.Name.Trimmed.Length == 0 ? null : Pattern.Name.Trimmed;

    /// (Swift's `Pattern`; C# can't name a type and a property alike.)
    public sealed record PatternType
    {
        /// Its usual name: "Running minimum".
        [JsonRequired] public string Name { get; set; } = "";
        /// What the pattern is and how to recognise a problem that needs it.
        [JsonRequired] public string Explanation { get; set; } = "";

        public PatternType(string name, string explanation) { Name = name; Explanation = explanation; }

        [JsonConstructor] internal PatternType() { }
    }

    /// (Swift's `Mistake`; C# can't name a type and its property alike.)
    public sealed record MistakeType
    {
        /// What they thought or wrote.
        [JsonRequired] public string Mistake { get; set; } = "";
        /// Why it fails (with the counterexample) and what to remember.
        [JsonRequired] public string Lesson { get; set; } = "";
        /// Minutes into the session, when known.
        public double? Minute { get; set; }

        public MistakeType(string mistake, string lesson, double? minute)
        {
            Mistake = mistake; Lesson = lesson; Minute = minute;
        }

        [JsonConstructor] internal MistakeType() { }
    }

    public sealed record NextStep
    {
        [JsonConverter(typeof(RawEnum<KindType>))]
        public enum KindType
        {
            /// Solve this one again in Practice, without help.
            Practise,
            /// A mock interview on it.
            Interview,
            /// A changed version of this problem.
            Variant,
            /// Another problem with the same pattern.
            Related,
        }

        [JsonRequired] public KindType Kind { get; set; }
        [JsonRequired] public string Text { get; set; } = "";
        /// When to do it, in days from now; null when it doesn't matter.
        public int? InDays { get; set; }

        public NextStep(KindType kind, string text, int? inDays) { Kind = kind; Text = text; InDays = inDays; }

        [JsonConstructor] internal NextStep() { }
    }

    public static JSONValue Schema { get; } = S.Object([
        ("headline", S.String("One or two sentences to the learner on how the session went.")),
        ("pattern", S.Object([
            ("name", S.String("The pattern's usual name.")),
            ("explanation", S.String("What the pattern is and how to recognise a problem that needs it.")),
        ])),
        ("keyInsight", S.String("The one realisation that makes the problem easy.")),
        ("howItWorks", S.String("The optimal solution in a short paragraph, with its complexity.")),
        ("mistakes", S.Array(S.Object([
            ("mistake", S.String()),
            ("lesson", S.String()),
            ("minute", S.Nullable(S.Number())),
        ]))),
        ("connections", S.Array(S.String())),
        ("nextSteps", S.Array(S.Object([
            ("kind", S.Enumeration(RawEnum.AllCases<NextStep.KindType>().Select(RawEnum.Of))),
            ("text", S.String()),
            ("inDays", S.Nullable(S.Integer())),
        ]), "Most useful first.")),
        ("solutionCode", S.Nullable(S.String("Complete optimal solution in the session's language, using the given signature."))),
    ]);

    /// A walkthrough's schema: the lesson's, with what the lesson covered and the learner's questions. A Socratic request keeps
    /// `Schema`, byte for byte.
    public static JSONValue WalkSchema { get; } = Adding(Schema, [
        ("covered", S.Array(S.String(), "The steps the session reached, in order, a sentence each with the step's answer.")),
        ("questions", S.Array(S.Object([
            ("question", S.String()),
            ("answer", S.String()),
            ("minute", S.Nullable(S.Number())),
        ]), "The learner's questions, in order, with the answers.")),
    ]);

    /// An object schema with more required properties, after its own.
    internal static JSONValue Adding(JSONValue schema, List<(string, JSONValue)> extra)
    {
        if (schema is not JSONValue.Object { Value: var o } || o.GetValueOrDefault("properties") is not JSONValue.Object { Value: var props }
            || o.GetValueOrDefault("required") is not JSONValue.Array { Value: var required }) return schema;
        var copy = new Dictionary<string, JSONValue>(o);
        var properties = new Dictionary<string, JSONValue>(props);
        var requires = new List<JSONValue>(required);
        foreach (var (key, value) in extra)
        {
            properties[key] = value;
            requires.Add(new JSONValue.String(key));
        }
        copy["properties"] = new JSONValue.Object(properties);
        copy["required"] = new JSONValue.Array(requires);
        return new JSONValue.Object(copy);
    }

    // MARK: - Lenient decoding

    /// Reads the summary model's reply or a saved `summary.json`.
    internal static LearnSummary Read(JSONValue root)
    {
        var log = new RepairLog();
        var r = new LenientReader(root, log);
        var pattern = r.Object("pattern", () => new PatternType("", ""), p => new PatternType(p.String("name"), p.String("explanation")));
        var insight = r.String("keyInsight");
        if (insight.Trimmed.Length == 0 && pattern.Name.Trimmed.Length == 0)
        {
            throw new SchemaMismatch("", "no key insight and no pattern (the answer's fields: "
                + string.Join(", ", r.Fields.Keys.Order(StringComparer.Ordinal)) + ")");
        }
        var summary = new LearnSummary(
            headline: r.String("headline"), pattern: pattern, keyInsight: insight, howItWorks: r.String("howItWorks"),
            mistakes: r.Objects("mistakes", m =>
                new MistakeType(m.RequiredString("mistake"), m.String("lesson"), m.Double("minute"))),
            connections: r.Strings("connections"),
            nextSteps: r.Objects("nextSteps", n =>
                new NextStep(n.RequiredEnumeration<NextStep.KindType>("kind"), n.RequiredString("text"), n.Int("inDays"))),
            solutionCode: r.OptionalString("solutionCode") is { } code && code.Trimmed.Length > 0 ? code : null,
            // Only a walkthrough's summary has these; a Socratic one reads them as absent, with nothing repaired.
            covered: r.Has("covered") ? r.Strings("covered") : null,
            questions: r.Has("questions")
                ? r.Objects("questions", q => new QuestionType(q.RequiredString("question"), q.String("answer"), q.Double("minute")))
                : null);
        summary.DecodingRepairs = [.. r.SavedRepairs(), .. log.Repairs];
        return summary;
    }

    /// Reads a summary through `Read` and writes it in Swift's field order, `decodingRepairs` only when not empty.
    public sealed class Coding : JsonConverter<LearnSummary>
    {
        public override LearnSummary Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            LearnSummary.Read(new JSONValue.Coding().Read(ref reader, typeof(JSONValue), options));

        public override void Write(Utf8JsonWriter writer, LearnSummary value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            Notebook.Coding.Field(writer, "headline", value.Headline, options);
            Notebook.Coding.Field(writer, "pattern", value.Pattern, options);
            Notebook.Coding.Field(writer, "keyInsight", value.KeyInsight, options);
            Notebook.Coding.Field(writer, "howItWorks", value.HowItWorks, options);
            Notebook.Coding.Field(writer, "mistakes", value.Mistakes, options);
            Notebook.Coding.Field(writer, "connections", value.Connections, options);
            Notebook.Coding.Field(writer, "nextSteps", value.NextSteps, options);
            if (value.SolutionCode is { } code) Notebook.Coding.Field(writer, "solutionCode", code, options);
            if (value.Covered is { } covered) Notebook.Coding.Field(writer, "covered", covered, options);
            if (value.Questions is { } questions) Notebook.Coding.Field(writer, "questions", questions, options);
            if (value.DecodingRepairs.Count > 0) Notebook.Coding.Field(writer, "decodingRepairs", value.DecodingRepairs, options);
            writer.WriteEndObject();
        }
    }
}

public static class LearnSummaryExtensions
{
    extension(LearnSummary.NextStep.KindType kind)
    {
        /// The word shown to a reader. The raw value is the wire and file spelling and stays as it is.
        public string Label => kind switch
        {
            LearnSummary.NextStep.KindType.Practise => "Practice",
            LearnSummary.NextStep.KindType.Interview => "Interview",
            LearnSummary.NextStep.KindType.Variant => "Variant",
            LearnSummary.NextStep.KindType.Related => "Related",
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }
}

/// Builds the summary request (`learn-summary.md`) and decodes the answer. The session is rendered exactly as for a report
/// (`ReportGenerator.RenderSession`), so the summary sees the same facts; only the instructions and the schema differ. It runs on the
/// report's model and settings: one long call after the session, where depth matters and latency doesn't.
public sealed record LearnSummaryGenerator
{
    public string Model { get; set; }
    public int MaxTokens { get; set; }
    public Effort Effort { get; set; }
    public ThinkingMode Thinking { get; set; }
    public string SystemTemplate { get; }
    private readonly string? designTemplate;
    private readonly string? buildTemplate;
    private readonly string? designWalkTemplate;
    private readonly string? walkTemplate;
    private readonly string? buildWalkTemplate;
    /// A stepped Socratic lesson's (`*-learn-steps-summary.md`): the walkthrough's schema, with what the learner answered.
    private readonly string? designStepsTemplate;
    private readonly string? stepsTemplate;
    private readonly string? buildStepsTemplate;

    private LearnSummaryGenerator(string model, int maxTokens, Effort effort, ThinkingMode thinking, string template, string? designTemplate, string? buildTemplate,
                                  string? designWalkTemplate, string? walkTemplate, string? buildWalkTemplate,
                                  string? designStepsTemplate = null, string? stepsTemplate = null, string? buildStepsTemplate = null)
    {
        Model = model; MaxTokens = maxTokens; Effort = effort; Thinking = thinking;
        SystemTemplate = template;
        this.designTemplate = designTemplate;
        this.buildTemplate = buildTemplate;
        this.designWalkTemplate = designWalkTemplate;
        this.walkTemplate = walkTemplate;
        this.buildWalkTemplate = buildWalkTemplate;
        this.designStepsTemplate = designStepsTemplate;
        this.stepsTemplate = stepsTemplate;
        this.buildStepsTemplate = buildStepsTemplate;
    }

    /// A generator whose system prompt is `template` for every kind of session. (Swift's `init(…, template:)`.)
    public static LearnSummaryGenerator Of(
        string template, string model = "claude-opus-5-5", int maxTokens = ReportGenerator.DefaultMaxTokens, Effort effort = Effort.High,
        ThinkingMode thinking = ThinkingMode.Adaptive) =>
        new(model, maxTokens, effort, thinking, template, designTemplate: null, buildTemplate: null, designWalkTemplate: null, walkTemplate: null, buildWalkTemplate: null);

    public LearnSummaryGenerator(
        string model = "claude-opus-5-5", int maxTokens = ReportGenerator.DefaultMaxTokens, Effort effort = Effort.High,
        ThinkingMode thinking = ThinkingMode.Adaptive)
        : this(model, maxTokens, effort, thinking, PromptLibrary.Template(PromptName.LearnSummary),
            PromptLibrary.Template(PromptName.DesignLearnSummary), PromptLibrary.Template(PromptName.BuildLearnSummary),
            PromptLibrary.Template(PromptName.DesignLearnWalkSummary), PromptLibrary.Template(PromptName.LearnWalkSummary),
            PromptLibrary.Template(PromptName.BuildLearnWalkSummary), PromptLibrary.Template(PromptName.DesignLearnStepsSummary),
            PromptLibrary.Template(PromptName.LearnStepsSummary), PromptLibrary.Template(PromptName.BuildLearnStepsSummary)) { }

    /// The report generator's settings, for the summary (it uses the report's role).
    public LearnSummaryGenerator(ReportGenerator report) : this(report.Model, report.MaxTokens, report.Effort, report.Thinking) { }

    public ChatRequest Request(ReportInput input, bool images = true)
    {
        var design = input.Config.Dossier.IsDesign;
        // A walkthrough's own prompt and schema (`design-learn-walk-summary.md`, `learn-walk-summary.md`,
        // `build-learn-walk-summary.md`, `WalkSchema`); every other lesson's are unchanged. A DSA, SQL or Build one's notes add
        // the outline the teacher took.
        // A stepped Socratic lesson's own prompts, with the walkthrough's schema: its steps are the summary page's strip, as a
        // walkthrough's are, and `covered` says what each step settled.
        var build = input.Config.Dossier.IsBuildRound;
        var walkingTemplate = PromptName.Steps(input.Config)
            ? (design ? designStepsTemplate : build ? buildStepsTemplate : stepsTemplate)
            : (design ? designWalkTemplate : build ? buildWalkTemplate : walkTemplate);
        var walks = (PromptName.Walks(input.Config) || PromptName.Steps(input.Config)) && walkingTemplate is not null;
        var template = walks ? walkingTemplate ?? SystemTemplate
            : design ? designTemplate ?? SystemTemplate
            : build ? buildTemplate ?? SystemTemplate : SystemTemplate;
        var lesson = walks && !design ? LessonOutline.Of(input.Config.Dossier, input.Config.Board) : null;
        var system = PromptLibrary.Render(template, RawEnum.Of(PromptName.LearnSummary), new Dictionary<string, string>
        {
            ["LANGUAGE"] = input.FinalLanguage.DisplayName,
            ["DOSSIER"] = DossierRenderer.Render(input.Config.Dossier, DossierRenderer.Audience.Mentor, lesson),
            ["NOTES"] = NotesPart(input.LessonNotes),
        });
        var picture = images && input.Board is { Png.Length: > 0 } board ? board.Png : null;
        var text = ReportGenerator.RenderSession(input, picture: picture is not null, closing: null);
        // The learner's history, for "connections"; the report has no use for it.
        if (input.Config.PriorProblems.Count > 0)
        {
            text += (design ? "\n\n## Systems they've done before\n" : "\n\n## Problems they've done before\n")
                + TalkerPrompt.PriorProblemsNote(input.Config.PriorProblems);
        }
        text += "\n\nWrite the summary.";
        var content = new List<ContentBlock> { new ContentBlock.Text(text) };
        if (picture is not null) content.Add(new ContentBlock.Image(picture, "image/png"));
        return new ChatRequest(
            model: Model, system: [new SystemBlock(system, cache: false)], messages: [new ChatMessage(ChatMessage.RoleType.User, content)],
            maxTokens: MaxTokens, purpose: ChatRequest.PurposeType.Report, thinking: Thinking, effort: Effort,
            jsonSchema: walks ? LearnSummary.WalkSchema : LearnSummary.Schema);
    }

    /// The board's notes column for the summary's prompt (`learn-summary-notes.md`), each step's lines under its number and
    /// title; empty when no note went up.
    internal static string NotesPart(List<LessonNotes>? notes)
    {
        if (notes is null || notes.Count == 0) return "";
        var lines = string.Join("\n\n", notes.Select(group =>
        {
            var heading = group.Step is { } step ? $"Step {step}" + (group.Title is { } title ? $": {title}" : "") + "\n" : "";
            return heading + string.Join("\n", group.Lines.Select(line => "- " + line.Replace("\n", " / ")));
        }));
        return "\n" + PromptLibrary.Part("learn-summary-notes", new Dictionary<string, string> { ["LINES"] = lines });
    }

    /// - Throws: `StructuredReplyError`: `Refused`, `CutOff` or `Undecodable`.
    public LearnSummary Parse(ChatCompletion completion) => StructuredReply.Decode(CoreJson.Default.LearnSummary, completion);

    public async Task<(LearnSummary Summary, ChatCompletion Completion)> Generate(ReportInput input, IChatModel chatModel)
    {
        var completion = await chatModel.Complete(Request(input));
        return (Parse(completion), completion);
    }
}

public sealed partial record LearnSummary
{
    /// The summary as Markdown sections (no title): the app's "Export as Markdown" and the CLI's `summary.md` put their own heading
    /// and facts above it. `fence` is the code block's language.
    public string Markdown(string fence)
    {
        var @out = new List<string>();
        if (Pattern.Name.Length > 0) @out.AddRange([$"## The pattern: {Pattern.Name}", ""]);
        if (Pattern.Explanation.Length > 0) @out.AddRange([Pattern.Explanation, ""]);
        if (Headline.Length > 0) @out.AddRange([Headline, ""]);
        if (KeyInsight.Length > 0) @out.AddRange(["## Key insight", "", KeyInsight, ""]);
        if (HowItWorks.Length > 0) @out.AddRange(["## How it works", "", HowItWorks, ""]);
        if (Covered is { Count: > 0 })
        {
            @out.AddRange(["## What the lesson covered", "", .. Covered.Select((c, i) => $"{i + 1}. {c}"), ""]);
        }
        if (Questions is { Count: > 0 })
        {
            @out.AddRange(["## Your questions", ""]);
            foreach (var q in Questions)
            {
                var at = q.Minute is { } minute ? $"[{DossierRenderer.Clock(minute * 60)}] " : "";
                @out.Add($"- {at}**{q.Question}** {q.Answer}".Trimmed);
            }
            @out.Add("");
        }
        if (Mistakes.Count > 0)
        {
            @out.AddRange(["## Along the way", ""]);
            foreach (var m in Mistakes)
            {
                var at = m.Minute is { } minute ? $"[{DossierRenderer.Clock(minute * 60)}] " : "";
                @out.Add($"- {at}**{m.Mistake}** {m.Lesson}".Trimmed);
            }
            @out.Add("");
        }
        if (NextSteps.Count > 0)
        {
            @out.AddRange(["## What next", ""]);
            foreach (var step in NextSteps)
            {
                var when = step.InDays is { } days ? days <= 0 ? " (today)" : days == 1 ? " (tomorrow)" : $" (in {days} days)" : "";
                @out.Add($"- {step.Kind.Label}{when}: {step.Text}");
            }
            @out.Add("");
        }
        if (Connections.Count > 0)
        {
            @out.AddRange(["## Connects to", "", .. Connections.Select(c => $"- {c}"), ""]);
        }
        if (SolutionCode is { } solutionCode)
        {
            @out.AddRange(["## The solution", "", $"```{fence}", SwiftSubstrings.TrimmingNewlines(solutionCode), "```", ""]);
        }
        while (@out.Count > 0 && @out[^1] == "") @out.RemoveAt(@out.Count - 1);
        return string.Join("\n", @out);
    }
}
