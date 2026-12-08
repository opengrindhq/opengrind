namespace OpenGrind.Core;

/// Per-model prices in US dollars per million tokens.
public sealed record ModelPricing
{
    public double InputPerMTok { get; set; }
    public double OutputPerMTok { get; set; }
    /// Price of a cache read as a fraction of the input price.
    public double CacheReadMultiplier { get; set; }
    /// Price of a cache write as a multiple of the input price (Claude's 5-minute writes,
    /// OpenAI's 30-minute ones). Providers that cache implicitly without a write charge
    /// (Gemini) never report writes, so the value doesn't matter for them.
    public double CacheWriteMultiplier { get; set; }
    /// Input-side prices (input, cache reads and writes) are multiplied by this when the
    /// prompt is over `longPromptThreshold`. 1 for models priced the same at any length.
    public double LongPromptMultiplier { get; set; }
    /// The output price's multiplier above the threshold; null means `longPromptMultiplier`
    /// (Haiku 5.5 charges 5× for everything, Gemini 3.1 Pro and the GPT-6 family 2× input and
    /// 1.5× output).
    public double? LongPromptOutputMultiplier { get; set; }
    /// Prompt tokens (input, cache reads and writes) above which the long-prompt price applies.
    public int LongPromptThreshold { get; set; }

    public ModelPricing(
        double inputPerMTok, double outputPerMTok, double cacheReadMultiplier, double cacheWriteMultiplier,
        double longPromptMultiplier = 1, double? longPromptOutputMultiplier = null,
        int longPromptThreshold = Pricing.StandardContextLimit)
    {
        InputPerMTok = inputPerMTok; OutputPerMTok = outputPerMTok;
        CacheReadMultiplier = cacheReadMultiplier; CacheWriteMultiplier = cacheWriteMultiplier;
        LongPromptMultiplier = longPromptMultiplier; LongPromptOutputMultiplier = longPromptOutputMultiplier;
        LongPromptThreshold = longPromptThreshold;
    }

    /// Dollar cost of one call's usage. `Usage.inputTokens` excludes cached tokens, as in
    /// the Messages API (the other clients map their usage to that meaning), so the four
    /// token kinds are priced independently.
    public double Cost(Usage usage)
    {
        const double perToken = 1.0 / 1_000_000;
        var prompt = usage.InputTokens + usage.CacheReadTokens + usage.CacheWriteTokens;
        var isLong = prompt > LongPromptThreshold;
        var inputTier = isLong ? LongPromptMultiplier : 1;
        var outputTier = isLong ? (LongPromptOutputMultiplier ?? LongPromptMultiplier) : 1;
        var input = (double)usage.InputTokens * InputPerMTok
            + (double)usage.CacheReadTokens * InputPerMTok * CacheReadMultiplier
            + (double)usage.CacheWriteTokens * InputPerMTok * CacheWriteMultiplier;
        return (input * inputTier + (double)usage.OutputTokens * OutputPerMTok * outputTier) * perToken;
    }
}

/// A price that takes over from a date on (Google's Gemini prices change twice in the next
/// three months).
public sealed record PriceChange
{
    /// The first moment the new price applies, midnight UTC of the provider's date. The pages
    /// give dates without a time zone, so a call on the night of the change may be priced
    /// either way.
    public DateTimeOffset Effective { get; set; }
    public ModelPricing Pricing { get; set; }

    public PriceChange(DateTimeOffset effective, ModelPricing pricing)
    {
        Effective = effective; Pricing = pricing;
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
///
/// `pricing(for:on:)` is `PricingFor`: C# can't name a member after its class.
public static class Pricing
{
    public const int StandardContextLimit = 100_000;

    /// Today's prices (before any entry in `changes`).
    public static readonly Dictionary<string, ModelPricing> Models = new()
    {
        // Anthropic
        ["claude-haiku-5-5"] = new ModelPricing(
            inputPerMTok: 0.10, outputPerMTok: 0.50, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1.25,
            longPromptMultiplier: 5),
        ["claude-sonnet-5-5"] = new ModelPricing(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        ["claude-opus-5-5"] = new ModelPricing(inputPerMTok: 4, outputPerMTok: 20, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        // Google Gemini
        ["gemini-4-argon"] = Gemini(2, 10, cached: 0.10),
        ["gemini-3.8-flash"] = Gemini(0.75, 3.75, cached: 0.075),
        ["gemini-3.6-flash"] = Gemini(0.75, 3.75, cached: 0.075),
        ["gemini-3.5-flash-lite"] = Gemini(0.30, 2.50, cached: 0.03),
        ["gemini-3.1-flash-lite"] = Gemini(0.25, 1.50, cached: 0.025),
        ["gemini-3.1-pro-preview"] = new ModelPricing(
            inputPerMTok: 2, outputPerMTok: 12, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1,
            longPromptMultiplier: 2, longPromptOutputMultiplier: 1.5, longPromptThreshold: 200_000),
        // OpenAI
        ["gpt-6-astra"] = OpenAI(10, 50, cacheRead: 0.1),
        ["gpt-6.1-sol"] = OpenAI(2, 10, cacheRead: 0.05),
        ["gpt-6.1-terra"] = OpenAI(1, 5, cacheRead: 0.05),
        ["gpt-6-luna"] = OpenAI(0.10, 0.50, cacheRead: 0.1),
        // Groq
        ["openai/gpt-oss-120b"] = new ModelPricing(inputPerMTok: 0.15, outputPerMTok: 0.60, cacheReadMultiplier: 1, cacheWriteMultiplier: 1),
        ["openai/gpt-oss-20b"] = new ModelPricing(inputPerMTok: 0.075, outputPerMTok: 0.30, cacheReadMultiplier: 1, cacheWriteMultiplier: 1),
        ["qwen/qwen3.8-27b"] = new ModelPricing(inputPerMTok: 0.80, outputPerMTok: 4.00, cacheReadMultiplier: 1, cacheWriteMultiplier: 1),
        // OpenRouter, from its public model list, where the id differs from the provider's or the
        // price does (its Gemini 3.8 Flash is 10% above Google's). Other `vendor/model` ids fall
        // back to the provider's own price.
        ["anthropic/claude-haiku-5.5"] = new ModelPricing(
            inputPerMTok: 0.10, outputPerMTok: 0.50, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1.25,
            longPromptMultiplier: 5),
        ["anthropic/claude-sonnet-5.5"] = new ModelPricing(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        ["anthropic/claude-opus-5.5"] = new ModelPricing(inputPerMTok: 4, outputPerMTok: 20, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25),
        ["google/gemini-3.8-flash"] = Gemini(0.825, 4.125, cached: 0.0825),
        // From OpenRouter's public model list on 17 Nov 2026: the price it lists for the model, which is its cheapest seller's
        // ($0.036 in, $0.01 cached, $0.50 out per million). Sellers run from $0.036 to $0.60 in and $0.07 to $2.40 out, and
        // OpenRouter routes to the cheapest first, so a call can cost more than this.
        ["deepseek/deepseek-v4.1-flash-1017"] = new ModelPricing(
            inputPerMTok: 0.036, outputPerMTok: 0.50, cacheReadMultiplier: 0.01 / 0.036, cacheWriteMultiplier: 1),
    };

    /// Announced price changes, each list in date order.
    public static readonly Dictionary<string, List<PriceChange>> Changes = new()
    {
        ["gemini-4-argon"] = [new PriceChange(Utc(2026, 12, 1), Gemini(4, 20, cached: 0.20))],
        ["gemini-3.8-flash"] = [new PriceChange(Utc(2027, 1, 1), Gemini(1.50, 7.50, cached: 0.15))],
        ["gemini-3.6-flash"] = [new PriceChange(Utc(2027, 1, 1), Gemini(1.50, 7.50, cached: 0.15))],
    };

    /// Pricing for a model id on `date` (now when null). Dated snapshots ("claude-haiku-5-5-20261015") match
    /// their family's entry, the longest family that fits; an OpenRouter-style id
    /// ("google/gemini-3.8-flash") falls back to the id after the vendor prefix, since
    /// OpenRouter passes the provider's price through. Unknown models (a local talker, say)
    /// have no price.
    public static ModelPricing? PricingFor(string model, DateTimeOffset? date = null)
    {
        var on = date ?? DateTimeOffset.Now;
        if (Key(model) is { } key) return PricingFor(key, on);
        var slash = model.IndexOf('/');
        if (slash >= 0 && Key(model[(slash + 1)..]) is { } after) return PricingFor(after, on);
        return null;
    }

    public static double? Cost(Usage usage, string model, DateTimeOffset? date = null) => PricingFor(model, date)?.Cost(usage);

    private static string? Key(string model)
    {
        if (Models.ContainsKey(model)) return model;
        return Models.Keys.Where(k => model.StartsWith(k + "-", StringComparison.Ordinal)).MaxBy(k => k.Length);
    }

    private static ModelPricing? PricingFor(string key, DateTimeOffset date)
    {
        var current = Changes.TryGetValue(key, out var list) ? list.LastOrDefault(c => c.Effective <= date) : null;
        return current?.Pricing ?? Models.GetValueOrDefault(key);
    }

    private static ModelPricing Gemini(double input, double output, double cached) =>
        new(inputPerMTok: input, outputPerMTok: output, cacheReadMultiplier: cached / input, cacheWriteMultiplier: 1);

    private static ModelPricing OpenAI(double input, double output, double cacheRead) =>
        new(inputPerMTok: input, outputPerMTok: output, cacheReadMultiplier: cacheRead, cacheWriteMultiplier: 1.25,
            longPromptMultiplier: 2, longPromptOutputMultiplier: 1.5, longPromptThreshold: 272_000);

    private static DateTimeOffset Utc(int year, int month, int day) => new(year, month, day, 0, 0, 0, TimeSpan.Zero);
}

/// Running totals of token usage and estimated cost, per purpose (talker, thinker, ...).
public sealed record UsageLedger
{
    public sealed record Entry
    {
        public Usage Usage { get; set; } = new();
        public int Calls { get; set; } = 0;
        public double CostUSD { get; set; } = 0.0;
        /// Models seen for this purpose, in first-use order.
        public List<string> Models { get; set; } = [];
        public Entry() { }
    }

    public Dictionary<ChatRequest.PurposeType, Entry> ByPurpose { get; private set; } = [];
    /// Models that had no price; their calls add no cost.
    public HashSet<string> UnpricedModels { get; private set; } = [];
    /// Calls whose prompt was over 100K tokens (priced higher only on models that have a
    /// long-prompt multiplier; counted for every model as a sign the context is growing).
    public int CallsOverStandardContext { get; private set; } = 0;

    public UsageLedger() { }

    /// A ledger of its own with the same totals. (No Swift twin: a struct copies itself; this is a class record, which does not.)
    public UsageLedger Copy() => new()
    {
        ByPurpose = ByPurpose.ToDictionary(p => p.Key, p => p.Value with { Usage = p.Value.Usage with { }, Models = [.. p.Value.Models] }),
        UnpricedModels = [.. UnpricedModels],
        CallsOverStandardContext = CallsOverStandardContext,
    };

    /// - Parameter date: when the call was made (now when null), for prices that change on a date.
    public void Record(Usage usage, string model, ChatRequest.PurposeType purpose, DateTimeOffset? at = null)
    {
        var old = ByPurpose.GetValueOrDefault(purpose) ?? new Entry();
        var entry = old with { Usage = old.Usage + usage, Calls = old.Calls + 1, Models = [.. old.Models] };
        if (!entry.Models.Contains(model)) entry.Models.Add(model);
        if (Pricing.Cost(usage, model, at) is { } cost)
        {
            entry.CostUSD += cost;
        }
        else
        {
            UnpricedModels.Add(model);
        }
        ByPurpose[purpose] = entry;
        if (usage.InputTokens + usage.CacheReadTokens + usage.CacheWriteTokens > Pricing.StandardContextLimit)
        {
            CallsOverStandardContext += 1;
        }
    }

    public double TotalCostUSD => ByPurpose.Values.Sum(e => e.CostUSD);
    public Usage TotalUsage => ByPurpose.Values.Aggregate(new Usage(), (sum, e) => sum + e.Usage);
}
