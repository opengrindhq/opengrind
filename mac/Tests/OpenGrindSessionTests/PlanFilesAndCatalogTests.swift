import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// Settings and session files from before the plan still load, one made on the plan reads back as it ran, and DeepSeek is reached
/// through OpenRouter with its thinking switchable.
@Suite("Plan files")
struct PlanFilesTests {
    @Test func anOldSettingsFileLoadsWithTheSwitchOffAndNoRoleOnThePlan() throws {
        let old = #"{"version":2,"models":{"talker":{"provider":"gemini","model":"gemini-3.5-flash-lite","effort":"low"}}}"#
        let settings = try SettingsStore.decode(Data(old.utf8))
        #expect(settings.models.usePlan == nil, "undecided: the app decides from the keys stored")
        #expect(settings.models.talker.provider == .gemini)
        #expect(ModelRole.allCases.allSatisfy { settings.models[$0].plan == nil })
        #expect(!settings.runsOnPlan)
    }

    @Test func aSessionConfigFromBeforeThePlanStillLoads() throws {
        let temp = TemporaryDirectory()
        let url = temp.url.appending(path: "config.json")
        try Data(OlderFilesTests.preSamplingConfig.utf8).write(to: url)
        let record = try SessionJSON.read(SessionRecord.self, from: url)
        #expect(record.settings.models.usePlan != true)
        #expect(!record.settings.runsOnPlan)
    }

    @Test func aPlanSessionsSettingsReadBackAsTheyRan() throws {
        var settings = OpenGrindSettings().applying(PlanRoutingTests.roles)
        settings.models.usePlan = true
        let again = try SettingsStore.decode(SettingsStore.encode(settings))
        #expect(again == settings)
        #expect(again.models.thinker.plan == PlanRoute(format: .chat, role: .thinker))
        #expect(again.models.report.plan == PlanRoute(format: .gemini, role: .report))
    }

    @Test func theOwnChoicesInTheSettingsFileAreNeverTheSessionsPlanRoles() throws {
        var own = OpenGrindSettings()
        own.models.usePlan = true
        _ = own.applying(PlanRoutingTests.roles)  // a session's copy
        let file = String(decoding: try SettingsStore.encode(own), as: UTF8.self)
        #expect(!file.contains("\"plan\" :"), "the plan's models are for one session only")
        #expect(own.models.talker.model == "claude-haiku-5-5")
    }

    @Test func aPlanReportEstimateSaysNoAmount() {
        let choice = RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high, plan: PlanRoute(format: .claude, role: .report))
        let estimate = ReportCostEstimator.estimate(inputTokens: 12_000, choice: choice)
        #expect(estimate.price == .onPlan)
        for words in [estimate.short, estimate.detail, estimate.buttonTitle()] {
            #expect(!words.contains("$"), "\(words)")
            #expect(!words.contains("free"))
        }
        #expect(estimate.buttonTitle() == "Write the report")
    }
}

@Suite("DeepSeek through OpenRouter", .serialized)
struct DeepSeekTests {
    static let model = "deepseek/deepseek-v4.1-flash-1017"

    @Test func itIsInTheCatalogueUnderOpenRouterOnly() throws {
        let entry = try #require(ModelCatalog.model(Self.model, provider: .openrouter))
        #expect(entry.goodFor == "A cheap teacher; trails Sonnet as a thinker")
        #expect(ModelProvider.allCases.map(\.rawValue).allSatisfy { !$0.contains("deepseek") }, "no provider of its own")
    }

    @Test func itHasAPriceFromOpenRoutersList() throws {
        let price = try #require(Pricing.pricing(for: Self.model))
        #expect(price.inputPerMTok == 0.036)
        #expect(price.outputPerMTok == 0.50)
        #expect(abs(price.inputPerMTok * price.cacheReadMultiplier - 0.01) < 1e-9)
    }

    @Test func aFastRoleCanTurnItsThinkingOff() throws {
        guard case .levels(let levels) = ModelCatalog.reasoning(provider: .openrouter, model: Self.model) else {
            Issue.record("expected named levels")
            return
        }
        #expect(levels.canTurnOff)
        #expect(levels.value(thinking: .disabled, effort: .low) == "none")
        #expect(levels.value(thinking: .providerDefault, effort: .medium) == "low", "medium isn't one of the model's levels: the one below")
        #expect(levels.value(thinking: .providerDefault, effort: .xhigh) == "high")
        #expect(ModelCatalog.reasoning(provider: .openrouter, model: Self.model).canTurnOff)
    }

    @Test func theRequestAsksOpenRouterForNoReasoning() async throws {
        let server = RecordingServer(host: "openrouter.ai", reply: .json(402, #"{"error":{"message":"x","code":"insufficient_credits"}}"#))
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(provider: .openrouter, model: Self.model, effort: .low)
        let keys = APIKeyStore(backend: InMemorySecretBackend([.anthropic: "a", .openrouter: "or-key"]), environment: [:])
        let models = try ChatModelFactory(settings: settings, keys: keys, transport: server.transport()).makeModels()
        let request = ChatRequest(model: Self.model, system: [SystemBlock("You are Sam.")], messages: [.user("Hi.")], maxTokens: 250,
                                  thinking: .disabled, effort: .low, purpose: .talker)
        do { for try await _ in models.talker.stream(request) {} } catch {}
        let sent = try #require(server.requests.first)
        #expect(sent.path == "/api/v1/chat/completions")
        let reasoning = sent.json["reasoning"] as? [String: Any]
        #expect(reasoning?["effort"] as? String == "none")
    }
}
