import Foundation
import Testing
@testable import OpenGrindCore

/// The other providers' prices (30 Oct 2026), their dated changes and long-prompt tiers.
@Suite struct ProviderPricingTests {
    static func date(_ text: String) -> Date { ISO8601DateFormatter().date(from: text)! }
    static func near(_ value: Double?, _ expected: Double) -> Bool { value.map { abs($0 - expected) < 1e-9 } ?? false }

    @Test func geminiPricesChangeOnTheirDates() throws {
        let call = Usage(inputTokens: 1_000_000)
        #expect(Self.near(Pricing.cost(of: call, model: "gemini-4-argon", on: Self.date("2026-11-30T23:59:59Z")), 2))
        #expect(Self.near(Pricing.cost(of: call, model: "gemini-4-argon", on: Self.date("2026-12-01T00:00:00Z")), 4))
        #expect(Self.near(Pricing.cost(of: call, model: "gemini-3.8-flash", on: Self.date("2026-12-31T12:00:00Z")), 0.75))
        #expect(Self.near(Pricing.cost(of: call, model: "gemini-3.8-flash", on: Self.date("2027-01-01T00:00:00Z")), 1.50))
        #expect(Self.near(Pricing.cost(of: call, model: "gemini-3.5-flash-lite", on: Self.date("2027-06-01T00:00:00Z")), 0.30), "no change announced")
        // Cache hits: Argon's $0.10 is 0.05× input, and stays 0.05× after the change.
        let cached = Usage(cacheReadTokens: 1_000_000)
        #expect(Self.near(Pricing.cost(of: cached, model: "gemini-4-argon", on: Self.date("2026-11-01T00:00:00Z")), 0.10))
        #expect(Self.near(Pricing.cost(of: cached, model: "gemini-4-argon", on: Self.date("2026-12-02T00:00:00Z")), 0.20))
    }

    @Test func longPromptsCostMoreWhereTheProviderSays() throws {
        // Gemini 3.1 Pro: $2/$12 up to 200K prompt tokens, $4/$18 above.
        let short = Usage(inputTokens: 200_000, outputTokens: 1_000)
        let long = Usage(inputTokens: 200_001, outputTokens: 1_000)
        let longInput: Double = 200_001 * 4.0 / 1e6
        #expect(Self.near(Pricing.cost(of: short, model: "gemini-3.1-pro-preview"), 0.412))
        #expect(Self.near(Pricing.cost(of: long, model: "gemini-3.1-pro-preview"), longInput + 0.018))
        // GPT-6.1 Sol: above 272K input tokens, input ×2 and output ×1.5; cache hits 0.05×, writes 1.25×.
        let sol = Usage(inputTokens: 100_000, outputTokens: 10_000, cacheReadTokens: 160_000, cacheWriteTokens: 20_000)
        let inputSide: Double = (100_000 * 2.0 + 160_000 * 0.1 + 20_000 * 2.5) / 1e6
        let outputSide: Double = 10_000 * 15.0 / 1e6
        #expect(Self.near(Pricing.cost(of: sol, model: "gpt-6.1-sol"), inputSide * 2 + outputSide))
        let solShort = Usage(inputTokens: 1_000, outputTokens: 100, cacheReadTokens: 9_000)
        let shortCost: Double = (1_000 * 2.0 + 9_000 * 0.1 + 100 * 10.0) / 1e6
        #expect(Self.near(Pricing.cost(of: solShort, model: "gpt-6.1-sol"), shortCost))
    }

    @Test func idsResolveToTheirFamilyOrProvider() {
        #expect(Pricing.pricing(for: "gpt-6.1-sol-2026-09-01") == Pricing.models["gpt-6.1-sol"], "a dated snapshot")
        #expect(Pricing.pricing(for: "openai/gpt-oss-120b") == Pricing.models["openai/gpt-oss-120b"], "Groq's id")
        // OpenRouter: its own listed price where it differs, else the provider's.
        #expect(Pricing.pricing(for: "google/gemini-3.8-flash")?.inputPerMTok == 0.825)
        #expect(Pricing.pricing(for: "openai/gpt-6.1-sol") == Pricing.models["gpt-6.1-sol"])
        #expect(Pricing.pricing(for: "anthropic/claude-haiku-5.5")?.longPromptMultiplier == 5)
        #expect(Pricing.pricing(for: "meta/some-model") == nil)
        #expect(Pricing.pricing(for: "llama-3.3-70b-versatile") == nil, "contact sales")
    }

    @Test func theLedgerPricesACallOnItsDay() {
        var ledger = UsageLedger()
        ledger.record(Usage(inputTokens: 1_000_000), model: "gemini-4-argon", purpose: .report, at: Self.date("2026-12-05T00:00:00Z"))
        #expect(Self.near(ledger.totalCostUSD, 4))
        ledger.record(Usage(inputTokens: 10), model: "qwen3-4b", purpose: .talker)
        #expect(ledger.unpricedModels == ["qwen3-4b"])
    }
}
