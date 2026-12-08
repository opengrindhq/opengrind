import Foundation

/// Per-model prices in US dollars per million tokens.
public struct ModelPricing: Sendable, Hashable, Codable {
    public var inputPerMTok: Double
    public var outputPerMTok: Double
    /// Price of a cache read as a fraction of the input price.
    public var cacheReadMultiplier: Double
    /// Price of a cache write as a multiple of the input price (Claude's 5-minute writes,
    /// OpenAI's 30-minute ones). Providers that cache implicitly without a write charge
    /// (Gemini) never report writes, so the value doesn't matter for them.
    public var cacheWriteMultiplier: Double
    /// Input-side prices (input, cache reads and writes) are multiplied by this when the
    /// prompt is over `longPromptThreshold`. 1 for models priced the same at any length.
    public var longPromptMultiplier: Double
    /// The output price's multiplier above the threshold; nil means `longPromptMultiplier`
    /// (Haiku 5.5 charges 5× for everything, Gemini 3.1 Pro and the GPT-6 family 2× input and
    /// 1.5× output).
    public var longPromptOutputMultiplier: Double?
    /// Prompt tokens (input, cache reads and writes) above which the long-prompt price applies.
    public var longPromptThreshold: Int

    public init(
        inputPerMTok: Double, outputPerMTok: Double, cacheReadMultiplier: Double, cacheWriteMultiplier: Double,
        longPromptMultiplier: Double = 1, longPromptOutputMultiplier: Double? = nil,
        longPromptThreshold: Int = Pricing.standardContextLimit
    ) {
        self.inputPerMTok = inputPerMTok; self.outputPerMTok = outputPerMTok
        self.cacheReadMultiplier = cacheReadMultiplier; self.cacheWriteMultiplier = cacheWriteMultiplier
        self.longPromptMultiplier = longPromptMultiplier; self.longPromptOutputMultiplier = longPromptOutputMultiplier
        self.longPromptThreshold = longPromptThreshold
    }

    /// Dollar cost of one call's usage. `Usage.inputTokens` excludes cached tokens, as in
    /// the Messages API (the other clients map their usage to that meaning), so the four
    /// token kinds are priced independently.
    public func cost(of usage: Usage) -> Double {
        let perToken = 1.0 / 1_000_000
        let prompt = usage.inputTokens + usage.cacheReadTokens + usage.cacheWriteTokens
        let long = prompt > longPromptThreshold
        let inputTier = long ? longPromptMultiplier : 1
        let outputTier = long ? (longPromptOutputMultiplier ?? longPromptMultiplier) : 1
        let input = Double(usage.inputTokens) * inputPerMTok
            + Double(usage.cacheReadTokens) * inputPerMTok * cacheReadMultiplier
            + Double(usage.cacheWriteTokens) * inputPerMTok * cacheWriteMultiplier
        return (input * inputTier + Double(usage.outputTokens) * outputPerMTok * outputTier) * perToken
    }
}

/// A price that takes over from a date on (Google's Gemini prices change twice in the next
/// three months).
public struct PriceChange: Sendable, Hashable {
    /// The first moment the new price applies, midnight UTC of the provider's date. The pages
    /// give dates without a time zone, so a call on the night of the change may be priced
    /// either way.
    public var effective: Date
    public var pricing: ModelPricing

    public init(effective: Date, pricing: ModelPricing) {
        self.effective = effective; self.pricing = pricing
    }
}

/// The price table used for the in-app cost estimate, from the providers' pricing pages on
/// 30 Oct 2026. Prices change; this is an estimate, not a bill.
///
/// - Claude: Sonnet 5.5 and Opus 5.5 bill cache hits at 0.05× input (most models are 0.1×) and
///   charge the same at any prompt length; Haiku 5.5 charges 5× for a prompt over 100K tokens.
/// - Gemini: implicit caching only, no write charge; cache hits at 0.1× (0.05× on 4 Argon).
///   4 Argon doubles on 1 Dec 2026, 3.8 and 3.6 Flash on 1 Jan 2027 (`changes`). 3.1 Pro
///   Preview charges 2× input and 1.5× output above 200K tokens.
/// - OpenAI: cache writes 1.25× (30-minute lifetime), hits 0.1× (0.05× on 6.1 Sol and Terra),
///   2× input and 1.5× output above 272K input tokens.
/// - OpenRouter: its listed price per id (below), else the provider's own.
/// - Groq: per-token prices from the models page; its cache discount isn't on that page, so
///   cache hits are priced as input (an overestimate if there is one). Llama 3.3 70B shows
///   "contact sales" and has no price here.
public enum Pricing {
    public static let standardContextLimit = 100_000

    /// Today's prices (before any entry in `changes`).
    public static let models: [String: ModelPricing] = [
        // Anthropic
        "claude-haiku-5-5": ModelPricing(
            inputPerMTok: 0.10, outputPerMTok: 0.50, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1.25,
            longPromptMultiplier: 5),
        "claude-sonnet-5-5": ModelPricing(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        "claude-opus-5-5": ModelPricing(inputPerMTok: 4, outputPerMTok: 20, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        // Google Gemini
        "gemini-4-argon": gemini(2, 10, cached: 0.10),
        "gemini-3.8-flash": gemini(0.75, 3.75, cached: 0.075),
        "gemini-3.6-flash": gemini(0.75, 3.75, cached: 0.075),
        "gemini-3.5-flash-lite": gemini(0.30, 2.50, cached: 0.03),
        "gemini-3.1-flash-lite": gemini(0.25, 1.50, cached: 0.025),
        "gemini-3.1-pro-preview": ModelPricing(
            inputPerMTok: 2, outputPerMTok: 12, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1,
            longPromptMultiplier: 2, longPromptOutputMultiplier: 1.5, longPromptThreshold: 200_000),
        // OpenAI
        "gpt-6-astra": openAI(10, 50, cacheRead: 0.1),
        "gpt-6.1-sol": openAI(2, 10, cacheRead: 0.05),
        "gpt-6.1-terra": openAI(1, 5, cacheRead: 0.05),
        "gpt-6-luna": openAI(0.10, 0.50, cacheRead: 0.1),
        // Groq
        "openai/gpt-oss-120b": ModelPricing(inputPerMTok: 0.15, outputPerMTok: 0.60, cacheReadMultiplier: 1, cacheWriteMultiplier: 1),
        "openai/gpt-oss-20b": ModelPricing(inputPerMTok: 0.075, outputPerMTok: 0.30, cacheReadMultiplier: 1, cacheWriteMultiplier: 1),
        "qwen/qwen3.8-27b": ModelPricing(inputPerMTok: 0.80, outputPerMTok: 4.00, cacheReadMultiplier: 1, cacheWriteMultiplier: 1),
        // OpenRouter, from its public model list, where the id differs from the provider's or the
        // price does (its Gemini 3.8 Flash is 10% above Google's). Other `vendor/model` ids fall
        // back to the provider's own price.
        "anthropic/claude-haiku-5.5": ModelPricing(
            inputPerMTok: 0.10, outputPerMTok: 0.50, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1.25,
            longPromptMultiplier: 5),
        "anthropic/claude-sonnet-5.5": ModelPricing(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        "anthropic/claude-opus-5.5": ModelPricing(inputPerMTok: 4, outputPerMTok: 20, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        "google/gemini-3.8-flash": gemini(0.825, 4.125, cached: 0.0825),
        // From OpenRouter's public model list on 17 Nov 2026: the price it lists for the model, which is its cheapest seller's
        // ($0.036 in, $0.01 cached, $0.50 out per million). Sellers run from $0.036 to $0.60 in and $0.07 to $2.40 out, and
        // OpenRouter routes to the cheapest first, so a call can cost more than this.
        "deepseek/deepseek-v4.1-flash-1017": ModelPricing(
            inputPerMTok: 0.036, outputPerMTok: 0.50, cacheReadMultiplier: 0.01 / 0.036, cacheWriteMultiplier: 1),
    ]

    /// Announced price changes, each list in date order.
    public static let changes: [String: [PriceChange]] = [
        "gemini-4-argon": [PriceChange(effective: utc(2026, 12, 1), pricing: gemini(4, 20, cached: 0.20))],
        "gemini-3.8-flash": [PriceChange(effective: utc(2027, 1, 1), pricing: gemini(1.50, 7.50, cached: 0.15))],
        "gemini-3.6-flash": [PriceChange(effective: utc(2027, 1, 1), pricing: gemini(1.50, 7.50, cached: 0.15))],
    ]

    /// Pricing for a model id on `date`. Dated snapshots ("claude-haiku-5-5-20261015") match
    /// their family's entry, the longest family that fits; an OpenRouter-style id
    /// ("google/gemini-3.8-flash") falls back to the id after the vendor prefix, since
    /// OpenRouter passes the provider's price through. Unknown models (a local talker, say)
    /// have no price.
    public static func pricing(for model: String, on date: Date = Date()) -> ModelPricing? {
        if let key = key(for: model) { return pricing(key: key, on: date) }
        if let slash = model.firstIndex(of: "/"), let key = key(for: String(model[model.index(after: slash)...])) {
            return pricing(key: key, on: date)
        }
        return nil
    }

    public static func cost(of usage: Usage, model: String, on date: Date = Date()) -> Double? {
        pricing(for: model, on: date)?.cost(of: usage)
    }

    private static func key(for model: String) -> String? {
        if models[model] != nil { return model }
        return models.keys.filter { model.hasPrefix($0 + "-") }.max { $0.count < $1.count }
    }

    private static func pricing(key: String, on date: Date) -> ModelPricing? {
        let current = changes[key]?.last { $0.effective <= date }
        return current?.pricing ?? models[key]
    }

    private static func gemini(_ input: Double, _ output: Double, cached: Double) -> ModelPricing {
        ModelPricing(inputPerMTok: input, outputPerMTok: output, cacheReadMultiplier: cached / input, cacheWriteMultiplier: 1)
    }

    private static func openAI(_ input: Double, _ output: Double, cacheRead: Double) -> ModelPricing {
        ModelPricing(
            inputPerMTok: input, outputPerMTok: output, cacheReadMultiplier: cacheRead, cacheWriteMultiplier: 1.25,
            longPromptMultiplier: 2, longPromptOutputMultiplier: 1.5, longPromptThreshold: 272_000)
    }

    private static func utc(_ year: Int, _ month: Int, _ day: Int) -> Date {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        return calendar.date(from: DateComponents(year: year, month: month, day: day))!
    }
}

/// Running totals of token usage and estimated cost, per purpose (talker, thinker, ...).
public struct UsageLedger: Sendable, Hashable {
    public struct Entry: Sendable, Hashable, Codable {
        public var usage = Usage()
        public var calls = 0
        public var costUSD = 0.0
        /// Models seen for this purpose, in first-use order.
        public var models: [String] = []
        public init() {}
    }

    public private(set) var byPurpose: [ChatRequest.Purpose: Entry] = [:]
    /// Models that had no price; their calls add no cost.
    public private(set) var unpricedModels: Set<String> = []
    /// Calls whose prompt was over 100K tokens (priced higher only on models that have a
    /// long-prompt multiplier; counted for every model as a sign the context is growing).
    public private(set) var callsOverStandardContext = 0

    public init() {}

    /// - Parameter date: when the call was made, for prices that change on a date.
    public mutating func record(_ usage: Usage, model: String, purpose: ChatRequest.Purpose, at date: Date = Date()) {
        var entry = byPurpose[purpose] ?? Entry()
        entry.usage = entry.usage + usage
        entry.calls += 1
        if !entry.models.contains(model) { entry.models.append(model) }
        if let cost = Pricing.cost(of: usage, model: model, on: date) {
            entry.costUSD += cost
        } else {
            unpricedModels.insert(model)
        }
        byPurpose[purpose] = entry
        if usage.inputTokens + usage.cacheReadTokens + usage.cacheWriteTokens > Pricing.standardContextLimit {
            callsOverStandardContext += 1
        }
    }

    public var totalCostUSD: Double { byPurpose.values.reduce(0) { $0 + $1.costUSD } }
    public var totalUsage: Usage { byPurpose.values.reduce(Usage()) { $0 + $1.usage } }
}
