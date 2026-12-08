// `models(for:)` is `ModelsFor`: C# can't have a property and a method both named `Models`.
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session;

/// What a model takes as its reasoning setting, read from the client profiles (the same
/// tables the clients send from, so the Models pane can't promise what the wire won't do).
public abstract record ModelReasoning
{
    private ModelReasoning() { }

    /// Claude: thinking and effort per `AnthropicModelProfile`.
    public sealed record Claude(AnthropicModelProfile Profile) : ModelReasoning;
    /// Named levels: OpenAI and OpenRouter effort, Gemini 3/4 thinking levels, Groq effort.
    public sealed record Levels(ReasoningLevels Value) : ModelReasoning;
    /// Gemini 2.5: a thinking budget, 0 turning it off where `off` is set.
    public sealed record GeminiBudget(int? Off) : ModelReasoning;
    /// Nothing to set (no reasoning, or a local server, where it's a chat-template switch).
    public sealed record None() : ModelReasoning;

    /// Whether the talker can run with reasoning off. When it can't, reasoning tokens count
    /// toward the talker's output limit, so the session raises it.
    public bool CanTurnOff => this switch
    {
        Claude c => c.Profile.ThinkingOff != AnthropicModelProfile.ThinkingOffType.AlwaysOn,
        Levels l => l.Value.CanTurnOff,
        GeminiBudget b => b.Off is not null,
        _ => true,
    };

    /// The efforts worth offering: the levels the model accepts, as `Effort`s.
    public List<Effort> Efforts => this switch
    {
        Claude => [Effort.Low, Effort.Medium, Effort.High, Effort.Xhigh, Effort.Max],
        Levels l => new[] { Effort.Low, Effort.Medium, Effort.High, Effort.Xhigh, Effort.Max }
            .Where(e => l.Value.Levels.Contains(RawEnum.Of(e))).ToList(),
        _ => [],
    };

    /// One line for Settings → Advanced: "Effort low–max; reasoning can be off."
    public string Summary
    {
        get
        {
            switch (this)
            {
                case Claude c:
                    return c.Profile.ThinkingOff switch
                    {
                        AnthropicModelProfile.ThinkingOffType.AlwaysOn => "Effort low–max; thinking is always on.",
                        AnthropicModelProfile.ThinkingOffType.BetweenTools => "Effort low–max; thinking can only be lowered, not turned off.",
                        _ => c.Profile.MaxEffortWithThinkingOff is { } e
                            ? $"Effort low–max; thinking can be off up to {RawEnum.Of(e)} effort."
                            : "Effort low–max; thinking can be off.",
                    };
                case Levels l:
                {
                    var levels = l.Value.Levels;
                    var range = levels.Count > 1 ? $"{levels[0]}–{levels[^1]}" : levels.FirstOrDefault() ?? "—";
                    return l.Value.CanTurnOff ? $"Reasoning {l.Value.Off} or {range}." : $"Reasoning {range}; it can't be turned off.";
                }
                case GeminiBudget b:
                    return b.Off is null ? "Thinking budget; it can't be turned off." : "Thinking budget; 0 turns it off.";
                default:
                    return "No reasoning setting.";
            }
        }
    }
}

/// A model the Models pane offers. Prices come from `Pricing`, reasoning from the client
/// profiles; only the words and limits live here. Facts from the providers' model and pricing
/// pages on 30 Oct 2026 (docs/mac/modules/llm.md § Model catalogue).
public sealed record CatalogModel
{
    public enum StatusType { Stable, Preview, Legacy }

    public ModelProvider Provider { get; set; }
    /// The id sent to the provider.
    public string Model { get; set; }
    public string Name { get; set; }
    /// What it is, in one line.
    public string Summary { get; set; }
    /// What it suits, in a few words: the second line of its row in the model list.
    public string GoodFor { get; set; }
    public StatusType Status { get; set; }
    public int? ContextTokens { get; set; }
    /// The provider's output limit; the clients cap requests to it.
    public int? MaxOutputTokens { get; set; }
    /// Free-tier availability, where the provider says.
    public bool? FreeTier { get; set; }
    /// A dated price change or a pricing quirk worth showing.
    public string? PriceNote { get; set; }

    public string Id => $"{Provider.Id}/{Model}";
    public ModelPricing? Pricing => OpenGrind.Core.Pricing.PricingFor(Model);
    public ModelReasoning Reasoning => ModelCatalog.Reasoning(Provider, Model);

    internal CatalogModel(
        ModelProvider provider, string model, string name, string summary, string goodFor,
        StatusType status = StatusType.Stable, int? context = null, int? maxOutput = null, bool? freeTier = null, string? priceNote = null)
    {
        Provider = provider; Model = model; Name = name; Summary = summary; GoodFor = goodFor;
        Status = status;
        ContextTokens = context; MaxOutputTokens = maxOutput; FreeTier = freeTier; PriceNote = priceNote;
    }
}

/// A suggested model for a role, with why.
public sealed record ModelRecommendation(ModelRole Role, RoleModel Choice, string Reason)
{
    /// Whether there is a model to take. A server you run has no fixed models, so its recommendation is only a reason.
    public bool HasModel => Choice.Model.Length > 0;
}

/// A whole-interview choice applied with one click.
public sealed record ModelPreset
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Summary { get; set; }
    public Dictionary<ModelRole, RoleModel> Roles { get; set; }

    public ModelPreset(string id, string name, string summary, Dictionary<ModelRole, RoleModel> roles)
    {
        Id = id; Name = name; Summary = summary; Roles = roles;
    }

    /// Keys this preset needs.
    public List<APIKeyAccount> KeyAccounts
    {
        get
        {
            var accounts = Roles.Values.Where(r => r.Provider.RequiresKey).Select(r => r.Provider.KeyAccount!.Value).ToHashSet();
            return Enum.GetValues<APIKeyAccount>().Where(accounts.Contains).ToList();
        }
    }

    /// Whether `models` already has every role as this preset sets it.
    public bool Matches(ModelSettings models) =>
        Enum.GetValues<ModelRole>().All(role => !Roles.TryGetValue(role, out var choice) || choice == models[role]);

    /// Sets each role of `models` (in place, as Swift's `inout`).
    public void Apply(ModelSettings models)
    {
        foreach (var (role, choice) in Roles) models.Choose(choice, role);
    }
}

/// The models per provider, the recommended pick per role, and the presets.
///
/// Only Haiku 5.5's talker latency has been measured (0.92 s first byte, 30 Oct). Every other
/// talker recommendation is a guess from the provider's own descriptions, and says so.
public static partial class ModelCatalog
{
    public static readonly List<CatalogModel> Models =
    [
        // Anthropic
        new(ModelProvider.Anthropic, "claude-haiku-5-5", "Haiku 5.5", "Anthropic's fastest model; thinking can be off.",
            goodFor: "The talker: fastest first word, thinking off",
            priceNote: "5× above 100K prompt tokens."),
        new(ModelProvider.Anthropic, "claude-sonnet-5-5", "Sonnet 5.5", "Balanced reasoning; what the thinker was tuned on.",
            goodFor: "The thinker: tuned on it, cheap cache hits",
            priceNote: "Cache hits at 0.05× input."),
        new(ModelProvider.Anthropic, "claude-opus-5-5", "Opus 5.5", "Anthropic's strongest model; always thinks.",
            goodFor: "Reports: the deepest judgement",
            priceNote: "Cache hits at 0.05× input."),
        // Gemini
        new(ModelProvider.Gemini, "gemini-4-argon", "Gemini 4 Argon", "Google's flagship reasoning model, 1M context.",
            goodFor: "Reports: Google's best",
            context: 1_048_576, maxOutput: 65_536, freeTier: false,
            priceNote: "Doubles to $4 / $20 on 1 Dec 2026."),
        new(ModelProvider.Gemini, "gemini-3.8-flash", "Gemini 3.8 Flash", "The most capable Flash; thinks at least at low.",
            goodFor: "The thinker: capable at a third of Sonnet's price",
            context: 1_048_576, maxOutput: 65_536, freeTier: true,
            priceNote: "Doubles on 1 Jan 2027."),
        new(ModelProvider.Gemini, "gemini-3.6-flash", "Gemini 3.6 Flash", "Previous-generation Flash; thinking down to minimal.",
            goodFor: "A cheaper Flash; thinks down to minimal",
            context: 1_048_576, maxOutput: 65_536, freeTier: true, priceNote: "Doubles on 1 Jan 2027."),
        new(ModelProvider.Gemini, "gemini-3.5-flash-lite", "Gemini 3.5 Flash-Lite",
            "Google's fastest, cheapest current model; thinks minimally by default.",
            goodFor: "The talker: Google's fastest and cheapest",
            context: 1_048_576, maxOutput: 65_536, freeTier: true),
        new(ModelProvider.Gemini, "gemini-3.1-flash-lite", "Gemini 3.1 Flash-Lite", "An older Flash-Lite, a little cheaper.",
            goodFor: "The cheapest calls; older and weaker",
            maxOutput: 65_536, freeTier: true),
        new(ModelProvider.Gemini, "gemini-3.1-pro-preview", "Gemini 3.1 Pro (preview)", "Preview Pro model.",
            goodFor: "Trying Google's preview Pro", status: CatalogModel.StatusType.Preview,
            maxOutput: 65_536, freeTier: false, priceNote: "$4 / $18 above 200K prompt tokens."),
        // OpenAI
        new(ModelProvider.OpenAI, "gpt-6-astra", "GPT-6 Astra", "OpenAI's most capable model; always reasons.",
            goodFor: "OpenAI's most capable, at a price",
            context: 1_050_000, maxOutput: 128_000, priceNote: "2× input, 1.5× output above 272K."),
        new(ModelProvider.OpenAI, "gpt-6.1-sol", "GPT-6.1 Sol", "Near-Astra quality at a fifth of the price; always reasons.",
            goodFor: "The thinker and reports: near-Astra for less",
            context: 1_050_000, maxOutput: 128_000, priceNote: "Cache hits at 0.05× input."),
        new(ModelProvider.OpenAI, "gpt-6.1-terra", "GPT-6.1 Terra", "Fast and efficient; reasoning can be off.",
            goodFor: "The talker: fast, and reasoning can be off",
            context: 1_050_000, maxOutput: 128_000, priceNote: "Cache hits at 0.05× input."),
        new(ModelProvider.OpenAI, "gpt-6-luna", "GPT-6 Luna", "The most efficient GPT-6, for focused tasks; reasoning can be off.",
            goodFor: "Small, focused jobs at the lowest price",
            context: 1_050_000, maxOutput: 128_000),
        // Groq
        new(ModelProvider.Groq, "openai/gpt-oss-20b", "GPT-OSS 20B", "About 1,000 tokens/s; always reasons, at least at low.",
            goodFor: "A very fast talker that always reasons a little",
            context: 131_072, maxOutput: 65_536),
        new(ModelProvider.Groq, "openai/gpt-oss-120b", "GPT-OSS 120B", "Groq's strongest production model, about 500 tokens/s.",
            goodFor: "Everything but the talker: Groq's strongest",
            context: 131_072, maxOutput: 65_536),
        new(ModelProvider.Groq, "qwen/qwen3.8-27b", "Qwen3.8 27B (preview)", "About 450 tokens/s; reasoning can be off.",
            goodFor: "Fast replies with reasoning off",
            status: CatalogModel.StatusType.Preview, context: 131_072, maxOutput: 16_384),
        new(ModelProvider.Groq, "llama-3.3-70b-versatile", "Llama 3.3 70B", "No reasoning step, about 280 tokens/s.",
            goodFor: "Plain answers with no reasoning step",
            context: 131_072, maxOutput: 32_768, priceNote: "Groq lists it as contact-sales pricing; unpriced here."),
        // OpenRouter (ids from its public model list; it adds a network hop)
        new(ModelProvider.OpenRouter, "anthropic/claude-haiku-5.5", "Claude Haiku 5.5", "Haiku through OpenRouter.",
            goodFor: "Claude's fast talker, through one key",
            context: 1_000_000, maxOutput: 128_000),
        new(ModelProvider.OpenRouter, "anthropic/claude-sonnet-5.5", "Claude Sonnet 5.5", "Sonnet through OpenRouter.",
            goodFor: "Sonnet's judgement through one key",
            context: 1_000_000, maxOutput: 128_000),
        new(ModelProvider.OpenRouter, "anthropic/claude-opus-5.5", "Claude Opus 5.5", "Opus through OpenRouter.",
            goodFor: "Reports through one key",
            context: 1_000_000, maxOutput: 128_000),
        new(ModelProvider.OpenRouter, "google/gemini-3.8-flash", "Gemini 3.8 Flash", "Gemini Flash through OpenRouter.",
            goodFor: "The thinker: cheap, and it caches implicitly",
            context: 1_048_576, maxOutput: 65_536, priceNote: "Listed 10% above Google's own price."),
        new(ModelProvider.OpenRouter, "google/gemini-4-argon", "Gemini 4 Argon", "Gemini's flagship through OpenRouter.",
            goodFor: "Long, careful jobs through one key",
            context: 1_048_576, maxOutput: 65_536),
        new(ModelProvider.OpenRouter, "openai/gpt-6.1-sol", "GPT-6.1 Sol", "GPT-6.1 Sol through OpenRouter.",
            goodFor: "Near-Astra quality through one key",
            context: 1_050_000, maxOutput: 128_000),
        // DeepSeek has no provider of its own: OpenRouter reaches it. Facts from OpenRouter's model list, 17 Nov 2026.
        // "Good for" from the simulated trial of 18 Nov.
        new(ModelProvider.OpenRouter, "deepseek/deepseek-v4.1-flash-1017", "DeepSeek V4.1 Flash", "DeepSeek's October 17 Flash snapshot through OpenRouter; reasoning can be off.",
            goodFor: "A cheap teacher; trails Sonnet as a thinker",
            context: 1_048_576, maxOutput: 131_072,
            priceNote: "Sellers price it differently; OpenRouter routes to the cheapest first."),
    ];

    /// The catalogue's models for one provider, in catalogue order.
    public static List<CatalogModel> ModelsFor(ModelProvider provider) => Models.Where(m => m.Provider == provider).ToList();

    public static CatalogModel? Model(string id, ModelProvider provider) => Models.FirstOrDefault(m => m.Provider == provider && m.Model == id);

    /// Whether the client for `provider` sends `model` pictures (`IChatModel.AcceptsImages`), for what is decided before a client
    /// exists (the report's cost estimate). The hosted OpenAI-compatible providers and local servers never are: their models may be
    /// anything.
    public static bool AcceptsImages(ModelProvider provider, string model) => provider switch
    {
        ModelProvider.Anthropic => AnthropicClient.AcceptsImagesFor(model),
        ModelProvider.Gemini => GeminiClient.AcceptsImagesFor(model),
        ModelProvider.OpenAI => OpenAIResponsesClient.AcceptsImagesFor(model),
        _ => false,
    };

    /// How `model` on `provider` takes reasoning: the client's own table where there is one.
    public static ModelReasoning Reasoning(ModelProvider provider, string model)
    {
        switch (provider)
        {
            case ModelProvider.Anthropic:
                return new ModelReasoning.Claude(AnthropicModelProfile.ForModel(model));
            case ModelProvider.Gemini:
                return GeminiModelProfile.ForModel(model) switch
                {
                    GeminiModelProfile.Levels levels => new ModelReasoning.Levels(levels.Value),
                    GeminiModelProfile.Budget budget => new ModelReasoning.GeminiBudget(budget.Off),
                    _ => new ModelReasoning.None(),
                };
            case ModelProvider.OpenAI:
                return new ModelReasoning.Levels(OpenAIModelProfile.ForModel(model));
            case ModelProvider.Groq:
                if (GroqReasoning.TryGetValue(model, out var groq)) return groq is null ? new ModelReasoning.None() : new ModelReasoning.Levels(groq);
                return new ModelReasoning.Levels(new ReasoningLevels(["low", "medium", "high"]));
            case ModelProvider.OpenRouter:
                return new ModelReasoning.Levels(OpenRouterReasoningByModel.GetValueOrDefault(model) ?? OpenRouterReasoning);
            default:
                return new ModelReasoning.None();
        }
    }

    /// Groq's reasoning page: GPT-OSS takes low/medium/high, Qwen 3.8 also `none`; Llama has no
    /// reasoning (null: send nothing). Unknown Groq models get low/medium/high, and a 400 naming
    /// the parameter stops it being sent.
    internal static readonly Dictionary<string, ReasoningLevels?> GroqReasoning = new()
    {
        ["openai/gpt-oss-20b"] = new ReasoningLevels(["low", "medium", "high"]),
        ["openai/gpt-oss-120b"] = new ReasoningLevels(["low", "medium", "high"]),
        ["qwen/qwen3.8-27b"] = new ReasoningLevels(["low", "medium", "high"], off: "none"),
        ["llama-3.3-70b-versatile"] = null,
    };

    /// OpenRouter normalises `reasoning.effort` across vendors and documents `none` to turn it
    /// off; a model whose reasoning is mandatory rejects `none`, and the client then stops
    /// sending it.
    internal static readonly ReasoningLevels OpenRouterReasoning = new(["minimal", "low", "medium", "high", "xhigh", "max"], off: "none");

    /// OpenRouter models whose list says which efforts they take, where that isn't the common ladder: DeepSeek V4.1 Flash takes
    /// `none`, `low`, `high` and `max` and is not mandatory, so a fast role turns thinking off with `reasoning: {"effort": "none"}` and
    /// a medium effort is sent as low (`ReasoningLevels.value` picks the highest level at or below the asked one).
    internal static readonly Dictionary<string, ReasoningLevels> OpenRouterReasoningByModel = new()
    {
        ["deepseek/deepseek-v4.1-flash-1017"] = new ReasoningLevels(["low", "high", "max"], off: "none"),
    };

    /// The output limit the clients cap requests to; null when unknown.
    public static int? MaxOutputTokens(ModelProvider provider, string model) => Model(model, provider)?.MaxOutputTokens;

    // MARK: - Recommendations

    /// The recommended model for `role` on `provider`, with a one-line reason. Servers you run
    /// yourself have no fixed models; their recommendation has an empty model and says what to
    /// look for.
    public static ModelRecommendation Recommendation(ModelRole role, ModelProvider provider)
    {
        var (model, effort, reason) = Pick(role, provider);
        return new ModelRecommendation(role, new RoleModel(model, effort, provider), reason);
    }

    private const string UnmeasuredTalker = "Its speed as the talker is unmeasured.";

    private static (string Model, Effort Effort, string Reason) Pick(ModelRole role, ModelProvider provider)
    {
        if (role == ModelRole.Teacher)
        {
            // The thinker's pick, at low effort with thinking off: a mentor explains, so the
            // stronger model is worth a slower first word.
            var (model, _, _) = Pick(ModelRole.Thinker, provider);
            return (model, Effort.Low, provider.UsesConfiguredServer
                ? "Type the model the server runs. Learn's teacher explains more than it reacts; prefer the strongest model you can run."
                : "Learn's teacher: explanations matter more than the first word's speed here, so the thinker's model, with thinking off. "
                    + "With Claude, Sonnet taught simulated struggling learners clearly better than Haiku.");
        }
        if (role == ModelRole.Assistant)
        {
            // The talker's pick: a fast model, as the real rounds give; strong on request uses the thinker's.
            var (model, effort, _) = Pick(ModelRole.Talker, provider);
            return (model, effort, provider.UsesConfiguredServer
                ? "Type the model the server runs. The Codebase assistant answers questions about the project; a fast model is what the real rounds give."
                : "The Codebase room's assistant: the talker's fast model, as the real rounds give. Strong on request uses the thinker's model.");
        }
        return (provider, role) switch
        {
            (ModelProvider.Anthropic, ModelRole.Talker) =>
                ("claude-haiku-5-5", Effort.Low, "The only talker measured: 0.92 s median to the first word, with thinking off."),
            (ModelProvider.Anthropic, ModelRole.Thinker) =>
                ("claude-sonnet-5-5", Effort.Medium,
                 "The thinker's prompts were tuned on it, and its cache hits at 0.05× keep the growing log cheap."),
            (ModelProvider.Anthropic, ModelRole.Report) =>
                ("claude-opus-5-5", Effort.High, "The deepest judgement for one long call after the interview."),

            (ModelProvider.Gemini, ModelRole.Talker) =>
                ("gemini-3.5-flash-lite", Effort.Low,
                 $"Google's fastest tier, thinking at minimal (it can't be fully off). {UnmeasuredTalker}"),
            (ModelProvider.Gemini, ModelRole.Thinker) =>
                ("gemini-3.8-flash", Effort.Medium,
                 "The most capable Flash at about a third of Sonnet's input price; unmeasured as the thinker."),
            (ModelProvider.Gemini, ModelRole.Report) =>
                ("gemini-4-argon", Effort.High, "Flagship reasoning for the report's single long call; unmeasured."),

            (ModelProvider.OpenAI, ModelRole.Talker) =>
                ("gpt-6.1-terra", Effort.Low,
                 $"Fast, and reasoning can be off (none), which OpenAI suggests for voice. {UnmeasuredTalker}"),
            (ModelProvider.OpenAI, ModelRole.Thinker) =>
                ("gpt-6.1-sol", Effort.Medium, "Near-Astra quality at Sonnet's price, cache hits at 0.05×; unmeasured as the thinker."),
            (ModelProvider.OpenAI, ModelRole.Report) =>
                ("gpt-6.1-sol", Effort.High, "Near-Astra quality at a fifth of its price for one long call."),

            (ModelProvider.Groq, ModelRole.Talker) =>
                ("openai/gpt-oss-20b", Effort.Low,
                 $"About 1,000 tokens/s and the cheapest here, but it always reasons a little first. {UnmeasuredTalker}"),
            (ModelProvider.Groq, ModelRole.Thinker) =>
                ("openai/gpt-oss-120b", Effort.Medium,
                 "Groq's strongest production model; its 131K context holds the thinker's prompt (~33K at most)."),
            (ModelProvider.Groq, ModelRole.Report) =>
                ("openai/gpt-oss-120b", Effort.High, "Groq's strongest production model, fast for a long call."),

            (ModelProvider.OpenRouter, ModelRole.Talker) =>
                ("anthropic/claude-haiku-5.5", Effort.Low,
                 $"The measured talker model, behind OpenRouter's extra hop and without Claude's cache controls. {UnmeasuredTalker}"),
            (ModelProvider.OpenRouter, ModelRole.Thinker) =>
                ("google/gemini-3.8-flash", Effort.Medium, "Capable and cheap; Gemini caches implicitly, so the log's prefix still caches."),
            (ModelProvider.OpenRouter, ModelRole.Report) =>
                ("anthropic/claude-opus-5.5", Effort.High, "The strongest model for one long call, where caching doesn't matter."),

            (_, ModelRole.Teacher) or (_, ModelRole.Assistant) => ("", Effort.Low, ""),  // answered above
            _ => ("", role == ModelRole.Talker ? Effort.Low : Effort.Medium,
                role == ModelRole.Talker
                    ? "Type the model the server runs. A 4B Qwen3 answered in 0.65 s but with weak judgment; a 20–26B MoE is untried."
                    : "Type the model the server runs. A 4B model wasn't good enough here; prefer a cloud model."),
        };
    }

    // MARK: - Presets

    public static readonly List<ModelPreset> Presets =
    [
        new("best-claude", "Best: Claude",
            "Haiku talks, Sonnet thinks, Opus reports.",
            new()
            {
                [ModelRole.Talker] = new RoleModel("claude-haiku-5-5", Effort.Low, ModelProvider.Anthropic),
                [ModelRole.Assistant] = new RoleModel("claude-haiku-5-5", Effort.Low, ModelProvider.Anthropic),
                [ModelRole.Thinker] = new RoleModel("claude-sonnet-5-5", Effort.Medium, ModelProvider.Anthropic),
                [ModelRole.Report] = new RoleModel("claude-opus-5-5", Effort.High, ModelProvider.Anthropic),
                [ModelRole.Teacher] = new RoleModel("claude-sonnet-5-5", Effort.Low, ModelProvider.Anthropic),
            }),
        new("budget-gemini", "Budget: Gemini",
            "Flash-Lite talks, 3.8 Flash thinks, 4 Argon reports. One AI Studio key.",
            new()
            {
                [ModelRole.Talker] = new RoleModel("gemini-3.5-flash-lite", Effort.Low, ModelProvider.Gemini),
                [ModelRole.Assistant] = new RoleModel("gemini-3.5-flash-lite", Effort.Low, ModelProvider.Gemini),
                [ModelRole.Thinker] = new RoleModel("gemini-3.8-flash", Effort.Medium, ModelProvider.Gemini),
                [ModelRole.Report] = new RoleModel("gemini-4-argon", Effort.High, ModelProvider.Gemini),
                [ModelRole.Teacher] = new RoleModel("gemini-3.8-flash", Effort.Low, ModelProvider.Gemini),
            }),
        new("mixed", "Mixed",
            "Haiku talks, a cheaper Gemini 3.8 Flash thinks, Opus reports.",
            new()
            {
                [ModelRole.Talker] = new RoleModel("claude-haiku-5-5", Effort.Low, ModelProvider.Anthropic),
                [ModelRole.Assistant] = new RoleModel("claude-haiku-5-5", Effort.Low, ModelProvider.Anthropic),
                [ModelRole.Thinker] = new RoleModel("gemini-3.8-flash", Effort.Medium, ModelProvider.Gemini),
                [ModelRole.Report] = new RoleModel("claude-opus-5-5", Effort.High, ModelProvider.Anthropic),
                [ModelRole.Teacher] = new RoleModel("claude-sonnet-5-5", Effort.Low, ModelProvider.Anthropic),
            }),
    ];
}
