import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// Version 1 had one provider for every role; version 2 has one per role.
@Suite("Settings migration to a provider per role")
struct SettingsMigrationTests {
    static func decode(_ json: String) throws -> OpenGrindSettings { try SettingsStore.decode(Data(json.utf8)) }

    @Test func aLocalSetupKeepsItsServerModelAndRemembersClaude() throws {
        let settings = try Self.decode("""
            {"version": 1, "provider": {"kind": "localOpenAICompatible", "localBaseURL": "http://127.0.0.1:8091/v1",
             "localModel": " mlx-community/Qwen3-4B-Instruct-2507-4bit ", "localRoles": ["talker", "thinker"]},
             "models": {"talker": {"model": "claude-haiku-5-5", "effort": "medium"}, "report": {"model": "claude-opus-5-5", "effort": "xhigh"}}}
            """)
        #expect(settings.version == 2)
        #expect(settings.models.talker == RoleModel(provider: .custom, model: "mlx-community/Qwen3-4B-Instruct-2507-4bit", effort: .medium))
        #expect(settings.models.thinker == RoleModel(provider: .custom, model: "mlx-community/Qwen3-4B-Instruct-2507-4bit", effort: .medium))
        #expect(settings.models.report == RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .xhigh),
                "a role that wasn't local stays Claude, as it was")
        #expect(settings.provider.localServerURL?.absoluteString == "http://127.0.0.1:8091/v1")

        // Nothing is lost: switching back restores the Claude model the role had.
        var models = settings.models
        models.switchProvider(of: .talker, to: .anthropic)
        #expect(models.talker == RoleModel(model: "claude-haiku-5-5", effort: .medium))
        models.switchProvider(of: .talker, to: .custom)
        #expect(models.talker.model == "mlx-community/Qwen3-4B-Instruct-2507-4bit", "and the local one comes back too")
    }

    @Test func everyRoleLocalByDefault() throws {
        let settings = try Self.decode(#"{"version": 1, "provider": {"kind": "localOpenAICompatible", "localModel": "qwen3-4b"}}"#)
        #expect(ModelRole.allCases.allSatisfy { settings.models[$0] .provider == .custom && settings.models[$0].model == "qwen3-4b" })
        #expect(settings.requiredKeys.isEmpty)
        #expect(settings.models.previous[ModelSettings.previousKey(.thinker, .anthropic)]?.model == "claude-sonnet-5-5")
    }

    @Test func aClaudeSetupIsUnchanged() throws {
        let older = try #require(try JSONValue.parse(OlderFilesTests.preSamplingConfig)["settings"])
        let settings = try SettingsStore.decode(JSONEncoder().encode(older))
        var expected = ModelSettings()
        expected.previous = [:]
        #expect(settings.models == expected)
        #expect(settings.editor.fontSize == 14, "everything else as before")
    }

    @Test func aVersion2FileIsReadAsItIs() throws {
        var saved = OpenGrindSettings()
        saved.models.choose(RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .medium), for: .thinker)
        let data = try SettingsStore.encode(saved)
        #expect(try SettingsStore.decode(data) == saved)
        // A version 2 file never has `kind`; even one that did would be left alone.
        let odd = try Self.decode(#"{"version": 2, "provider": {"kind": "localOpenAICompatible", "localModel": "x"}}"#)
        #expect(odd.models == ModelSettings())
    }

    /// Each session's config.json embeds the settings it ran with.
    @Test func aSessionRecordWithLocalSettingsIsUpgradedToo() throws {
        let local = OlderFilesTests.preSamplingConfig
            .replacingOccurrences(of: #""kind" : "anthropic""#, with: #""kind" : "localOpenAICompatible""#)
            .replacingOccurrences(of: #""localModel" : """#, with: #""localModel" : "qwen3-4b""#)
        let record = try SessionJSON.decode(SessionRecord.self, from: Data(local.utf8))
        #expect(record.settings.models.talker == RoleModel(provider: .custom, model: "qwen3-4b", effort: .low))
        #expect(record.settings.models.report.provider == .custom)
    }
}

@Suite("Model catalogue and recommendations")
struct ModelCatalogTests {
    @Test func everyProviderHasAPickForEveryRole() {
        for provider in ModelProvider.allCases {
            for role in ModelRole.allCases {
                let pick = ModelCatalog.recommendation(for: role, on: provider)
                #expect(pick.choice.provider == provider)
                #expect(!pick.reason.isEmpty)
                if provider.usesConfiguredServer {
                    #expect(pick.choice.model.isEmpty, "a server you run has no fixed models")
                } else {
                    let model = ModelCatalog.model(pick.choice.model, provider: provider)
                    #expect(model != nil, "\(provider) \(role): \(pick.choice.model) is in the catalogue")
                    let efforts = ModelCatalog.reasoning(provider: provider, model: pick.choice.model).efforts
                    #expect(efforts.isEmpty || efforts.contains(pick.choice.effort), "\(pick.choice.model) takes \(pick.choice.effort)")
                }
            }
        }
    }

    @Test func onlyHaikusTalkerIsCalledMeasured() {
        for provider in ModelProvider.allCases where provider != .anthropic && !provider.usesConfiguredServer {
            #expect(ModelCatalog.recommendation(for: .talker, on: provider).reason.contains("unmeasured"), "\(provider)")
        }
        #expect(ModelCatalog.recommendation(for: .talker, on: .anthropic).reason.contains("0.92 s"))
        #expect(ModelCatalog.recommendation(for: .thinker, on: .anthropic).choice == RoleModel(model: "claude-sonnet-5-5", effort: .medium))
    }

    @Test("A server you run has no model to recommend, so there is nothing to take")
    func aServerHasNoPick() {
        for role in ModelRole.allCases {
            for provider in ModelProvider.allCases {
                #expect(ModelCatalog.recommendation(for: role, on: provider).hasModel == !provider.usesConfiguredServer, "\(provider) \(role)")
            }
        }
    }

    @Test("The provider list says what each one is, not how it was tested or wired")
    func providerListIsPlain() {
        for provider in ModelProvider.allCases {
            for word in ["measured", "Responses API", "hop"] {
                #expect(!provider.detail.contains(word), "\(provider): \(word)")
            }
        }
    }

    @Test func bestClaudeIsTheDefaults() throws {
        let best = try #require(ModelCatalog.presets.first { $0.id == "best-claude" })
        #expect(best.matches(ModelSettings()))
        #expect(best.keyAccounts == [.anthropic])
    }

    @Test func presetsApplyAndRememberWhatTheyReplaced() throws {
        let gemini = try #require(ModelCatalog.presets.first { $0.id == "budget-gemini" })
        var models = ModelSettings()
        gemini.apply(to: &models)
        #expect(gemini.matches(models))
        #expect(models.talker == RoleModel(provider: .gemini, model: "gemini-3.5-flash-lite", effort: .low))
        #expect(models.thinker.model == "gemini-3.8-flash")
        #expect(models.report.model == "gemini-4-argon")
        #expect(gemini.keyAccounts == [.gemini])
        models.switchProvider(of: .thinker, to: .anthropic)
        #expect(models.thinker == ModelSettings().thinker, "the Claude thinker it replaced comes back")

        let mixed = try #require(ModelCatalog.presets.first { $0.id == "mixed" })
        #expect(mixed.keyAccounts == [.anthropic, .gemini])
        #expect(mixed.roles[.talker]?.model == "claude-haiku-5-5", "keeps the measured talker")
    }

    @Test func presetModelsAreInTheCatalogueAndPriced() {
        for preset in ModelCatalog.presets {
            for (role, choice) in preset.roles {
                #expect(ModelCatalog.model(choice.model, provider: choice.provider) != nil, "\(preset.id) \(role)")
                #expect(Pricing.pricing(for: choice.model) != nil, "\(choice.model) has a price")
            }
        }
    }

    @Test func everyCataloguedModelIsPricedExceptWhereTheProviderSaysContactSales() {
        let unpriced = ModelCatalog.models.filter { $0.pricing == nil }.map(\.model)
        #expect(unpriced == ["llama-3.3-70b-versatile"])
    }

    @Test func reasoningComesFromTheClientsOwnTables() {
        #expect(ModelCatalog.reasoning(provider: .openai, model: "gpt-6.1-terra").canTurnOff)
        #expect(!ModelCatalog.reasoning(provider: .openai, model: "gpt-6-astra").canTurnOff)
        #expect(ModelCatalog.reasoning(provider: .openai, model: "gpt-6-astra").efforts == [.low, .medium, .high, .xhigh, .max])
        #expect(ModelCatalog.reasoning(provider: .gemini, model: "gemini-3.8-flash").efforts == [.low, .medium, .high])
        #expect(!ModelCatalog.reasoning(provider: .gemini, model: "gemini-3.5-flash-lite").canTurnOff, "minimal isn't off")
        #expect(ModelCatalog.reasoning(provider: .groq, model: "llama-3.3-70b-versatile") == .none)
        #expect(ModelCatalog.reasoning(provider: .ollama, model: "anything") == .none)
        #expect(ModelCatalog.reasoning(provider: .anthropic, model: "claude-opus-5-5") == .claude(AnthropicModelProfile.forModel("claude-opus-5-5")))
        #expect(ModelCatalog.maxOutputTokens(provider: .groq, model: "qwen/qwen3.8-27b") == 16_384)
        #expect(ModelCatalog.maxOutputTokens(provider: .anthropic, model: "claude-opus-5-5") == nil)
    }

    @Test func switchingToAProviderWithoutAMemoryTakesItsRecommendation() {
        var models = ModelSettings()
        models.switchProvider(of: .talker, to: .openai)
        #expect(models.talker == RoleModel(provider: .openai, model: "gpt-6.1-terra", effort: .low))
        models.switchProvider(of: .report, to: .ollama)
        #expect(models.report.provider == .ollama)
        #expect(models.report.model.isEmpty, "typed by the user")
        models.switchProvider(of: .talker, to: .openai)
        #expect(models.previous.count == 2, "switching to the same provider changes nothing")
    }

    @Test func providerNamesParseForTheCLI() {
        #expect(ModelProvider(name: "local") == .custom)
        #expect(ModelProvider(name: "LMStudio") == .lmStudio)
        #expect(ModelProvider(name: "gemini") == .gemini)
        #expect(ModelProvider(name: "claude") == .anthropic)
        #expect(ModelProvider(name: "nope") == nil)
    }
}

@Suite("Key and server checks")
struct APIKeyVerifierTests {
    static func verifier(_ provider: ModelProvider, status: Int, body: String) -> (APIKeyVerifier, String) {
        let host = "verify-\(UUID().uuidString.lowercased()).test"
        StubURLProtocol.register(host: host, status: status, body: body)
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StubURLProtocol.self]
        let base = URL(string: provider == .gemini || provider == .anthropic ? "https://\(host)" : "https://\(host)/v1")!
        return (APIKeyVerifier(baseURLs: [provider: base], session: URLSession(configuration: configuration)), host)
    }

    @Test func geminiChecksAModelListingWithItsHeader() async {
        let (verifier, host) = Self.verifier(.gemini, status: 200, body: #"{"models": []}"#)
        #expect(await verifier.verify("g-good", for: .gemini) == .valid)
        let request = StubURLProtocol.lastRequest(host: host)
        #expect(request?.url?.path == "/v1beta/models")
        #expect(request?.url?.query == "pageSize=1")
        #expect(request?.value(forHTTPHeaderField: "x-goog-api-key") == "g-good")
    }

    /// Gemini answers a bad key with 400 INVALID_ARGUMENT, not 401.
    @Test func aBadGeminiKeyIsRejectedThoughItIsA400() async {
        let body = #"{"error":{"code":400,"message":"API key not valid. Please pass a valid API key.","status":"INVALID_ARGUMENT"}}"#
        let (verifier, _) = Self.verifier(.gemini, status: 400, body: body)
        let result = await verifier.verify("g-bad-secret", for: .gemini)
        #expect(result == .rejected(status: 400, message: "API key not valid. Please pass a valid API key."))
        #expect(!String(describing: result).contains("g-bad-secret"))
    }

    @Test func openAIAndGroqUseABearerModelListing() async {
        for provider in [ModelProvider.openai, .groq] {
            let (verifier, host) = Self.verifier(provider, status: 401, body: #"{"error":{"message":"Incorrect API key provided."}}"#)
            #expect(await verifier.verify("sk-x", for: provider.keyAccount!) == .rejected(status: 401, message: "Incorrect API key provided."))
            #expect(StubURLProtocol.lastRequest(host: host)?.url?.path == "/v1/models")
            #expect(StubURLProtocol.lastRequest(host: host)?.value(forHTTPHeaderField: "authorization") == "Bearer sk-x")
        }
    }

    /// OpenRouter's model list is public, so only its key endpoint proves a key works.
    @Test func openRouterChecksTheKeyEndpoint() async {
        let (verifier, host) = Self.verifier(.openrouter, status: 200, body: #"{"data": {"limit": null}}"#)
        #expect(await verifier.verify("or-x", for: .openrouter) == .valid)
        #expect(StubURLProtocol.lastRequest(host: host)?.url?.path == "/v1/key")
    }

    @Test func aServerIsCheckedAtItsOwnAddress() async {
        let (verifier, host) = Self.verifier(.custom, status: 200, body: #"{"data": [{"id": "qwen3-4b"}]}"#)
        #expect(await verifier.checkServer(URL(string: "https://\(host)/v1")!, key: nil) == .valid)
        #expect(StubURLProtocol.lastRequest(host: host)?.url?.path == "/v1/models")
        #expect(StubURLProtocol.lastRequest(host: host)?.value(forHTTPHeaderField: "authorization") == nil)
        #expect(!APIKeyVerifier.canVerify(.custom), "a custom key is checked with its server")
        #expect(APIKeyVerifier.canVerify(.gemini))
    }

    @Test func everyProviderKeyHasItsOwnItemAndVariable() throws {
        let accounts = ModelProvider.allCases.compactMap(\.keyAccount)
        #expect(Set(accounts).count == accounts.count)
        #expect(Set(APIKeyAccount.allCases.map(\.environmentVariable)).count == APIKeyAccount.allCases.count)
        let keys = APIKeyStore(backend: InMemorySecretBackend(), environment: ["GEMINI_API_KEY": "from-env"])
        #expect(try keys.key(for: .gemini) == "from-env")
        #expect(try keys.key(for: .openai) == nil)
    }
}
