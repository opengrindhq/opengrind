namespace OpenGrind.Core.Tests;

/// The other providers' prices (30 Oct 2026), their dated changes and long-prompt tiers.
public class ProviderPricingTests
{
    private static DateTimeOffset Date(string text) => DateTimeOffset.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    private static bool Near(double? value, double expected) => value is { } v && Math.Abs(v - expected) < 1e-9;

    [Fact]
    public void GeminiPricesChangeOnTheirDates()
    {
        var call = new Usage(inputTokens: 1_000_000);
        Assert.True(Near(Pricing.Cost(call, "gemini-4-argon", Date("2026-11-30T23:59:59Z")), 2));
        Assert.True(Near(Pricing.Cost(call, "gemini-4-argon", Date("2026-12-01T00:00:00Z")), 4));
        Assert.True(Near(Pricing.Cost(call, "gemini-3.8-flash", Date("2026-12-31T12:00:00Z")), 0.75));
        Assert.True(Near(Pricing.Cost(call, "gemini-3.8-flash", Date("2027-01-01T00:00:00Z")), 1.50));
        Assert.True(Near(Pricing.Cost(call, "gemini-3.5-flash-lite", Date("2027-06-01T00:00:00Z")), 0.30), "no change announced");
        // Cache hits: Argon's $0.10 is 0.05× input, and stays 0.05× after the change.
        var cached = new Usage(cacheReadTokens: 1_000_000);
        Assert.True(Near(Pricing.Cost(cached, "gemini-4-argon", Date("2026-11-01T00:00:00Z")), 0.10));
        Assert.True(Near(Pricing.Cost(cached, "gemini-4-argon", Date("2026-12-02T00:00:00Z")), 0.20));
    }

    [Fact]
    public void LongPromptsCostMoreWhereTheProviderSays()
    {
        // Gemini 3.1 Pro: $2/$12 up to 200K prompt tokens, $4/$18 above.
        var shortCall = new Usage(inputTokens: 200_000, outputTokens: 1_000);
        var longCall = new Usage(inputTokens: 200_001, outputTokens: 1_000);
        var longInput = 200_001 * 4.0 / 1e6;
        Assert.True(Near(Pricing.Cost(shortCall, "gemini-3.1-pro-preview"), 0.412));
        Assert.True(Near(Pricing.Cost(longCall, "gemini-3.1-pro-preview"), longInput + 0.018));
        // GPT-6.1 Sol: above 272K input tokens, input ×2 and output ×1.5; cache hits 0.05×, writes 1.25×.
        var sol = new Usage(inputTokens: 100_000, outputTokens: 10_000, cacheReadTokens: 160_000, cacheWriteTokens: 20_000);
        var inputSide = (100_000 * 2.0 + 160_000 * 0.1 + 20_000 * 2.5) / 1e6;
        var outputSide = 10_000 * 15.0 / 1e6;
        Assert.True(Near(Pricing.Cost(sol, "gpt-6.1-sol"), inputSide * 2 + outputSide));
        var solShort = new Usage(inputTokens: 1_000, outputTokens: 100, cacheReadTokens: 9_000);
        var shortCost = (1_000 * 2.0 + 9_000 * 0.1 + 100 * 10.0) / 1e6;
        Assert.True(Near(Pricing.Cost(solShort, "gpt-6.1-sol"), shortCost));
    }

    [Fact]
    public void IdsResolveToTheirFamilyOrProvider()
    {
        Assert.Equal(Pricing.Models["gpt-6.1-sol"], Pricing.PricingFor("gpt-6.1-sol-2026-09-01")); // a dated snapshot
        Assert.Equal(Pricing.Models["openai/gpt-oss-120b"], Pricing.PricingFor("openai/gpt-oss-120b")); // Groq's id
        // OpenRouter: its own listed price where it differs, else the provider's.
        Assert.Equal(0.825, Pricing.PricingFor("google/gemini-3.8-flash")?.InputPerMTok);
        Assert.Equal(Pricing.Models["gpt-6.1-sol"], Pricing.PricingFor("openai/gpt-6.1-sol"));
        Assert.Equal(5, Pricing.PricingFor("anthropic/claude-haiku-5.5")?.LongPromptMultiplier);
        Assert.Null(Pricing.PricingFor("meta/some-model"));
        Assert.Null(Pricing.PricingFor("llama-3.3-70b-versatile")); // contact sales
    }

    [Fact]
    public void TheLedgerPricesACallOnItsDay()
    {
        var ledger = new UsageLedger();
        ledger.Record(new Usage(inputTokens: 1_000_000), "gemini-4-argon", ChatRequest.PurposeType.Report, Date("2026-12-05T00:00:00Z"));
        Assert.True(Near(ledger.TotalCostUSD, 4));
        ledger.Record(new Usage(inputTokens: 10), "qwen3-4b", ChatRequest.PurposeType.Talker);
        Assert.Equivalent(new HashSet<string> { "qwen3-4b" }, ledger.UnpricedModels, strict: true);
    }
}
