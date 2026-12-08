import Foundation
import OpenGrindCore
import OpenGrindLLM

/// What a model takes as its reasoning setting, read from the client profiles (the same
/// tables the clients send from, so the Models pane can't promise what the wire won't do).
public enum ModelReasoning: Sendable, Hashable {
    /// Claude: thinking and effort per `AnthropicModelProfile`.
    case claude(AnthropicModelProfile)
    /// Named levels: OpenAI and OpenRouter effort, Gemini 3/4 thinking levels, Groq effort.
    case levels(ReasoningLevels)
    /// Gemini 2.5: a thinking budget, 0 turning it off where `off` is set.
    case geminiBudget(off: Int?)
    /// Nothing to set (no reasoning, or a local server, where it's a chat-template switch).
    case none

    /// Whether the talker can run with reasoning off. When it can't, reasoning tokens count
    /// toward the talker's output limit, so the session raises it.
    public var canTurnOff: Bool {
        switch self {
        case .claude(let profile): profile.thinkingOff != .alwaysOn
        case .levels(let levels): levels.canTurnOff
        case .geminiBudget(let off): off != nil
        case .none: true
        }
    }

    /// The efforts worth offering: the levels the model accepts, as `Effort`s.
    public var efforts: [Effort] {
        switch self {
        case .claude: [.low, .medium, .high, .xhigh, .max]
        case .levels(let levels): [Effort.low, .medium, .high, .xhigh, .max].filter { levels.levels.contains($0.rawValue) }
        case .geminiBudget, .none: []
        }
    }

    /// One line for Settings → Advanced: "Effort low–max; reasoning can be off."
    public var summary: String {
        switch self {
        case .claude(let profile):
            switch profile.thinkingOff {
            case .alwaysOn: return "Effort low–max; thinking is always on."
            case .betweenTools: return "Effort low–max; thinking can only be lowered, not turned off."
            case .disabled:
                return profile.maxEffortWithThinkingOff.map { "Effort low–max; thinking can be off up to \($0.rawValue) effort." }
                    ?? "Effort low–max; thinking can be off."
            }
        case .levels(let levels):
            let range = levels.levels.count > 1 ? "\(levels.levels.first!)–\(levels.levels.last!)" : levels.levels.first ?? "—"
            return levels.canTurnOff
                ? "Reasoning \(levels.off!) or \(range)."
                : "Reasoning \(range); it can't be turned off."
        case .geminiBudget(let off):
            return off == nil ? "Thinking budget; it can't be turned off." : "Thinking budget; 0 turns it off."
        case .none:
            return "No reasoning setting."
        }
    }
}

/// A model the Models pane offers. Prices come from `Pricing`, reasoning from the client
/// profiles; only the words and limits live here. Facts from the providers' model and pricing
/// pages on 30 Oct 2026 (docs/mac/modules/llm.md § Model catalogue).
public struct CatalogModel: Sendable, Hashable, Identifiable {
    public enum Status: String, Sendable, Hashable { case stable, preview, legacy }

    public var provider: ModelProvider
    /// The id sent to the provider.
    public var model: String
    public var name: String
    /// What it is, in one line.
    public var summary: String
    /// What it suits, in a few words: the second line of its row in the model list.
    public var goodFor: String
    public var status: Status
    public var contextTokens: Int?
    /// The provider's output limit; the clients cap requests to it.
    public var maxOutputTokens: Int?
    /// Free-tier availability, where the provider says.
    public var freeTier: Bool?
    /// A dated price change or a pricing quirk worth showing.
    public var priceNote: String?

    public var id: String { "\(provider.rawValue)/\(model)" }
    public var pricing: ModelPricing? { Pricing.pricing(for: model) }
    public var reasoning: ModelReasoning { ModelCatalog.reasoning(provider: provider, model: model) }

    init(
        _ provider: ModelProvider, _ model: String, _ name: String, _ summary: String, goodFor: String,
        status: Status = .stable, context: Int? = nil, maxOutput: Int? = nil, freeTier: Bool? = nil, priceNote: String? = nil
    ) {
        self.provider = provider; self.model = model; self.name = name; self.summary = summary; self.goodFor = goodFor
        self.status = status
        self.contextTokens = context; self.maxOutputTokens = maxOutput; self.freeTier = freeTier; self.priceNote = priceNote
    }
}

/// A suggested model for a role, with why.
public struct ModelRecommendation: Sendable, Hashable {
    public var role: ModelRole
    public var choice: RoleModel
    /// One line: why this model for this role, and what is unmeasured.
    public var reason: String

    /// Whether there is a model to take. A server you run has no fixed models, so its recommendation is only a reason.
    public var hasModel: Bool { !choice.model.isEmpty }
}

/// A whole-interview choice applied with one click.
public struct ModelPreset: Sendable, Hashable, Identifiable {
    public var id: String
    public var name: String
    public var summary: String
    public var roles: [ModelRole: RoleModel]

    /// Keys this preset needs.
    public var keyAccounts: [APIKeyAccount] {
        let accounts = Set(roles.values.compactMap { $0.provider.requiresKey ? $0.provider.keyAccount : nil })
        return APIKeyAccount.allCases.filter(accounts.contains)
    }

    /// Whether `models` already has every role as this preset sets it.
    public func matches(_ models: ModelSettings) -> Bool {
        ModelRole.allCases.allSatisfy { role in roles[role].map { $0 == models[role] } ?? true }
    }

    public func apply(to models: inout ModelSettings) {
        for (role, choice) in roles { models.choose(choice, for: role) }
    }
}

/// The models per provider, the recommended pick per role, and the presets.
///
/// Only Haiku 5.5's talker latency has been measured (0.92 s first byte, 30 Oct). Every other
/// talker recommendation is a guess from the provider's own descriptions, and says so.
public enum ModelCatalog {
    public static let models: [CatalogModel] = [
        // Anthropic
        CatalogModel(.anthropic, "claude-haiku-5-5", "Haiku 5.5", "Anthropic's fastest model; thinking can be off.",
                     goodFor: "The talker: fastest first word, thinking off",
                     priceNote: "5× above 100K prompt tokens."),
        CatalogModel(.anthropic, "claude-sonnet-5-5", "Sonnet 5.5", "Balanced reasoning; what the thinker was tuned on.",
                     goodFor: "The thinker: tuned on it, cheap cache hits",
                     priceNote: "Cache hits at 0.05× input."),
        CatalogModel(.anthropic, "claude-opus-5-5", "Opus 5.5", "Anthropic's strongest model; always thinks.",
                     goodFor: "Reports: the deepest judgement",
                     priceNote: "Cache hits at 0.05× input."),
        // Gemini
        CatalogModel(.gemini, "gemini-4-argon", "Gemini 4 Argon", "Google's flagship reasoning model, 1M context.",
                     goodFor: "Reports: Google's best",
                     context: 1_048_576, maxOutput: 65_536, freeTier: false,
                     priceNote: "Doubles to $4 / $20 on 1 Dec 2026."),
        CatalogModel(.gemini, "gemini-3.8-flash", "Gemini 3.8 Flash", "The most capable Flash; thinks at least at low.",
                     goodFor: "The thinker: capable at a third of Sonnet's price",
                     context: 1_048_576, maxOutput: 65_536, freeTier: true,
                     priceNote: "Doubles on 1 Jan 2027."),
        CatalogModel(.gemini, "gemini-3.6-flash", "Gemini 3.6 Flash", "Previous-generation Flash; thinking down to minimal.",
                     goodFor: "A cheaper Flash; thinks down to minimal",
                     context: 1_048_576, maxOutput: 65_536, freeTier: true, priceNote: "Doubles on 1 Jan 2027."),
        CatalogModel(.gemini, "gemini-3.5-flash-lite", "Gemini 3.5 Flash-Lite",
                     "Google's fastest, cheapest current model; thinks minimally by default.",
                     goodFor: "The talker: Google's fastest and cheapest",
                     context: 1_048_576, maxOutput: 65_536, freeTier: true),
        CatalogModel(.gemini, "gemini-3.1-flash-lite", "Gemini 3.1 Flash-Lite", "An older Flash-Lite, a little cheaper.",
                     goodFor: "The cheapest calls; older and weaker",
                     maxOutput: 65_536, freeTier: true),
        CatalogModel(.gemini, "gemini-3.1-pro-preview", "Gemini 3.1 Pro (preview)", "Preview Pro model.",
                     goodFor: "Trying Google's preview Pro", status: .preview,
                     maxOutput: 65_536, freeTier: false, priceNote: "$4 / $18 above 200K prompt tokens."),
        // OpenAI
        CatalogModel(.openai, "gpt-6-astra", "GPT-6 Astra", "OpenAI's most capable model; always reasons.",
                     goodFor: "OpenAI's most capable, at a price",
                     context: 1_050_000, maxOutput: 128_000, priceNote: "2× input, 1.5× output above 272K."),
        CatalogModel(.openai, "gpt-6.1-sol", "GPT-6.1 Sol", "Near-Astra quality at a fifth of the price; always reasons.",
                     goodFor: "The thinker and reports: near-Astra for less",
                     context: 1_050_000, maxOutput: 128_000, priceNote: "Cache hits at 0.05× input."),
        CatalogModel(.openai, "gpt-6.1-terra", "GPT-6.1 Terra", "Fast and efficient; reasoning can be off.",
                     goodFor: "The talker: fast, and reasoning can be off",
                     context: 1_050_000, maxOutput: 128_000, priceNote: "Cache hits at 0.05× input."),
        CatalogModel(.openai, "gpt-6-luna", "GPT-6 Luna", "The most efficient GPT-6, for focused tasks; reasoning can be off.",
                     goodFor: "Small, focused jobs at the lowest price",
                     context: 1_050_000, maxOutput: 128_000),
        // Groq
        CatalogModel(.groq, "openai/gpt-oss-20b", "GPT-OSS 20B", "About 1,000 tokens/s; always reasons, at least at low.",
                     goodFor: "A very fast talker that always reasons a little",
                     context: 131_072, maxOutput: 65_536),
        CatalogModel(.groq, "openai/gpt-oss-120b", "GPT-OSS 120B", "Groq's strongest production model, about 500 tokens/s.",
                     goodFor: "Everything but the talker: Groq's strongest",
                     context: 131_072, maxOutput: 65_536),
        CatalogModel(.groq, "qwen/qwen3.8-27b", "Qwen3.8 27B (preview)", "About 450 tokens/s; reasoning can be off.",
                     goodFor: "Fast replies with reasoning off",
                     status: .preview, context: 131_072, maxOutput: 16_384),
        CatalogModel(.groq, "llama-3.3-70b-versatile", "Llama 3.3 70B", "No reasoning step, about 280 tokens/s.",
                     goodFor: "Plain answers with no reasoning step",
                     context: 131_072, maxOutput: 32_768, priceNote: "Groq lists it as contact-sales pricing; unpriced here."),
        // OpenRouter (ids from its public model list; it adds a network hop)
        CatalogModel(.openrouter, "anthropic/claude-haiku-5.5", "Claude Haiku 5.5", "Haiku through OpenRouter.",
                     goodFor: "Claude's fast talker, through one key",
                     context: 1_000_000, maxOutput: 128_000),
        CatalogModel(.openrouter, "anthropic/claude-sonnet-5.5", "Claude Sonnet 5.5", "Sonnet through OpenRouter.",
                     goodFor: "Sonnet's judgement through one key",
                     context: 1_000_000, maxOutput: 128_000),
        CatalogModel(.openrouter, "anthropic/claude-opus-5.5", "Claude Opus 5.5", "Opus through OpenRouter.",
                     goodFor: "Reports through one key",
                     context: 1_000_000, maxOutput: 128_000),
        CatalogModel(.openrouter, "google/gemini-3.8-flash", "Gemini 3.8 Flash", "Gemini Flash through OpenRouter.",
                     goodFor: "The thinker: cheap, and it caches implicitly",
                     context: 1_048_576, maxOutput: 65_536, priceNote: "Listed 10% above Google's own price."),
        CatalogModel(.openrouter, "google/gemini-4-argon", "Gemini 4 Argon", "Gemini's flagship through OpenRouter.",
                     goodFor: "Long, careful jobs through one key",
                     context: 1_048_576, maxOutput: 65_536),
        CatalogModel(.openrouter, "openai/gpt-6.1-sol", "GPT-6.1 Sol", "GPT-6.1 Sol through OpenRouter.",
                     goodFor: "Near-Astra quality through one key",
                     context: 1_050_000, maxOutput: 128_000),
        // DeepSeek has no provider of its own: OpenRouter reaches it. Facts from OpenRouter's model list, 17 Nov 2026.
        // "Good for" from the simulated trial of 18 Nov.
        CatalogModel(.openrouter, "deepseek/deepseek-v4.1-flash-1017", "DeepSeek V4.1 Flash", "DeepSeek's October 17 Flash snapshot through OpenRouter; reasoning can be off.",
                     goodFor: "A cheap teacher; trails Sonnet as a thinker",
                     context: 1_048_576, maxOutput: 131_072,
                     priceNote: "Sellers price it differently; OpenRouter routes to the cheapest first."),
    ]

    /// The catalogue's models for one provider, in catalogue order.
    public static func models(for provider: ModelProvider) -> [CatalogModel] {
        models.filter { $0.provider == provider }
    }

    public static func model(_ id: String, provider: ModelProvider) -> CatalogModel? {
        models.first { $0.provider == provider && $0.model == id }
    }

    /// Whether the client for `provider` sends `model` pictures (`ChatModel.acceptsImages`), for
    /// what is decided before a client exists (the report's cost estimate). The hosted
    /// OpenAI-compatible providers and local servers never are: their models may be anything.
    public static func acceptsImages(provider: ModelProvider, model: String) -> Bool {
        switch provider {
        case .anthropic: AnthropicClient.acceptsImages(model: model)
        case .gemini: GeminiClient.acceptsImages(model: model)
        case .openai: OpenAIResponsesClient.acceptsImages(model: model)
        case .openrouter, .groq, .ollama, .lmStudio, .custom: false
        }
    }

    /// How `model` on `provider` takes reasoning: the client's own table where there is one.
    public static func reasoning(provider: ModelProvider, model: String) -> ModelReasoning {
        switch provider {
        case .anthropic:
            return .claude(AnthropicModelProfile.forModel(model))
        case .gemini:
            switch GeminiModelProfile.forModel(model) {
            case .levels(let levels): return .levels(levels)
            case .budget(let off): return .geminiBudget(off: off)
            case .none: return .none
            }
        case .openai:
            return .levels(OpenAIModelProfile.forModel(model))
        case .groq:
            return groqReasoning[model].map { $0.map(ModelReasoning.levels) ?? .none } ?? .levels(ReasoningLevels(["low", "medium", "high"]))
        case .openrouter:
            return .levels(openRouterReasoningByModel[model] ?? openRouterReasoning)
        case .ollama, .lmStudio, .custom:
            return .none
        }
    }

    /// Groq's reasoning page: GPT-OSS takes low/medium/high, Qwen 3.8 also `none`; Llama has no
    /// reasoning (nil: send nothing). Unknown Groq models get low/medium/high, and a 400 naming
    /// the parameter stops it being sent.
    static let groqReasoning: [String: ReasoningLevels?] = [
        "openai/gpt-oss-20b": ReasoningLevels(["low", "medium", "high"]),
        "openai/gpt-oss-120b": ReasoningLevels(["low", "medium", "high"]),
        "qwen/qwen3.8-27b": ReasoningLevels(["low", "medium", "high"], off: "none"),
        "llama-3.3-70b-versatile": nil,
    ]

    /// OpenRouter normalises `reasoning.effort` across vendors and documents `none` to turn it
    /// off; a model whose reasoning is mandatory rejects `none`, and the client then stops
    /// sending it.
    static let openRouterReasoning = ReasoningLevels(["minimal", "low", "medium", "high", "xhigh", "max"], off: "none")

    /// OpenRouter models whose list says which efforts they take, where that isn't the common ladder: DeepSeek V4.1 Flash takes
    /// `none`, `low`, `high` and `max` and is not mandatory, so a fast role turns thinking off with `reasoning: {"effort": "none"}` and
    /// a medium effort is sent as low (`ReasoningLevels.value` picks the highest level at or below the asked one).
    static let openRouterReasoningByModel: [String: ReasoningLevels] = [
        "deepseek/deepseek-v4.1-flash-1017": ReasoningLevels(["low", "high", "max"], off: "none"),
    ]

    /// The output limit the clients cap requests to; nil when unknown.
    public static func maxOutputTokens(provider: ModelProvider, model: String) -> Int? {
        self.model(model, provider: provider)?.maxOutputTokens
    }

    // MARK: - Recommendations

    /// The recommended model for `role` on `provider`, with a one-line reason. Servers you run
    /// yourself have no fixed models; their recommendation has an empty model and says what to
    /// look for.
    public static func recommendation(for role: ModelRole, on provider: ModelProvider) -> ModelRecommendation {
        let (model, effort, reason) = pick(role, provider)
        return ModelRecommendation(role: role, choice: RoleModel(provider: provider, model: model, effort: effort), reason: reason)
    }

    private static let unmeasuredTalker = "Its speed as the talker is unmeasured."

    private static func pick(_ role: ModelRole, _ provider: ModelProvider) -> (String, Effort, String) {
        if role == .teacher {
            // The thinker's pick, at low effort with thinking off: a mentor explains, so the
            // stronger model is worth a slower first word (measured on simulated learners).
            let (model, _, _) = pick(.thinker, provider)
            return (model, .low, provider.usesConfiguredServer
                ? "Type the model the server runs. Learn's teacher explains more than it reacts; prefer the strongest model you can run."
                : "Learn's teacher: explanations matter more than the first word's speed here, so the thinker's model, with thinking off. "
                    + "With Claude, Sonnet taught simulated struggling learners clearly better than Haiku.")
        }
        if role == .assistant {
            // The talker's pick: a fast model, as the real rounds give; strong on request uses the thinker's.
            let (model, effort, _) = pick(.talker, provider)
            return (model, effort, provider.usesConfiguredServer
                ? "Type the model the server runs. The Codebase assistant answers questions about the project; a fast model is what the real rounds give."
                : "The Codebase room's assistant: the talker's fast model, as the real rounds give. Strong on request uses the thinker's model.")
        }
        return switch (provider, role) {
        case (.anthropic, .talker):
            ("claude-haiku-5-5", .low,
             "The only talker measured: 0.92 s median to the first word, with thinking off.")
        case (.anthropic, .thinker):
            ("claude-sonnet-5-5", .medium,
             "The thinker's prompts were tuned on it, and its cache hits at 0.05× keep the growing log cheap.")
        case (.anthropic, .report):
            ("claude-opus-5-5", .high, "The deepest judgement for one long call after the interview.")

        case (.gemini, .talker):
            ("gemini-3.5-flash-lite", .low,
             "Google's fastest tier, thinking at minimal (it can't be fully off). \(unmeasuredTalker)")
        case (.gemini, .thinker):
            ("gemini-3.8-flash", .medium,
             "The most capable Flash at about a third of Sonnet's input price; unmeasured as the thinker.")
        case (.gemini, .report):
            ("gemini-4-argon", .high, "Flagship reasoning for the report's single long call; unmeasured.")

        case (.openai, .talker):
            ("gpt-6.1-terra", .low,
             "Fast, and reasoning can be off (none), which OpenAI suggests for voice. \(unmeasuredTalker)")
        case (.openai, .thinker):
            ("gpt-6.1-sol", .medium, "Near-Astra quality at Sonnet's price, cache hits at 0.05×; unmeasured as the thinker.")
        case (.openai, .report):
            ("gpt-6.1-sol", .high, "Near-Astra quality at a fifth of its price for one long call.")

        case (.groq, .talker):
            ("openai/gpt-oss-20b", .low,
             "About 1,000 tokens/s and the cheapest here, but it always reasons a little first. \(unmeasuredTalker)")
        case (.groq, .thinker):
            ("openai/gpt-oss-120b", .medium,
             "Groq's strongest production model; its 131K context holds the thinker's prompt (~33K at most).")
        case (.groq, .report):
            ("openai/gpt-oss-120b", .high, "Groq's strongest production model, fast for a long call.")

        case (.openrouter, .talker):
            ("anthropic/claude-haiku-5.5", .low,
             "The measured talker model, behind OpenRouter's extra hop and without Claude's cache controls. \(unmeasuredTalker)")
        case (.openrouter, .thinker):
            ("google/gemini-3.8-flash", .medium, "Capable and cheap; Gemini caches implicitly, so the log's prefix still caches.")
        case (.openrouter, .report):
            ("anthropic/claude-opus-5.5", .high, "The strongest model for one long call, where caching doesn't matter.")

        case (_, .teacher), (_, .assistant):
            ("", .low, "")  // answered above
        case (.ollama, _), (.lmStudio, _), (.custom, _):
            ("", role == .talker ? .low : .medium,
             role == .talker
                ? "Type the model the server runs. A 4B Qwen3 answered in 0.65 s but with weak judgment; a 20–26B MoE is untried."
                : "Type the model the server runs. A 4B model wasn't good enough here; prefer a cloud model.")
        }
    }

    // MARK: - Presets

    public static let presets: [ModelPreset] = [
        ModelPreset(
            id: "best-claude", name: "Best: Claude",
            summary: "Haiku talks, Sonnet thinks, Opus reports.",
            roles: [
                .talker: RoleModel(provider: .anthropic, model: "claude-haiku-5-5", effort: .low),
                .assistant: RoleModel(provider: .anthropic, model: "claude-haiku-5-5", effort: .low),
                .thinker: RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .medium),
                .report: RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high),
                .teacher: RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .low),
            ]),
        ModelPreset(
            id: "budget-gemini", name: "Budget: Gemini",
            summary: "Flash-Lite talks, 3.8 Flash thinks, 4 Argon reports. One AI Studio key.",
            roles: [
                .talker: RoleModel(provider: .gemini, model: "gemini-3.5-flash-lite", effort: .low),
                .assistant: RoleModel(provider: .gemini, model: "gemini-3.5-flash-lite", effort: .low),
                .thinker: RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .medium),
                .report: RoleModel(provider: .gemini, model: "gemini-4-argon", effort: .high),
                .teacher: RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .low),
            ]),
        ModelPreset(
            id: "mixed", name: "Mixed",
            summary: "Haiku talks, a cheaper Gemini 3.8 Flash thinks, Opus reports.",
            roles: [
                .talker: RoleModel(provider: .anthropic, model: "claude-haiku-5-5", effort: .low),
                .assistant: RoleModel(provider: .anthropic, model: "claude-haiku-5-5", effort: .low),
                .thinker: RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .medium),
                .report: RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high),
                .teacher: RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .low),
            ]),
    ]
}
