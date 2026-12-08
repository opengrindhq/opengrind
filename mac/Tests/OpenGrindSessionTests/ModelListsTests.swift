import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// What the Models pane's effort list offers per role, read from the clients' own tables. The
/// first list offered every Claude effort to the talker and the provider's levels to a talker
/// that never sends them.
@Suite("Effort per role")
struct EffortSettingTests {
    static func levels(_ role: ModelRole, _ provider: ModelProvider, _ model: String) -> [String] {
        ModelCatalog.effortSetting(for: role, provider: provider, model: model).levels.map(\.wireValue)
    }

    /// The talker runs with thinking off, which Haiku and Sonnet refuse above high: the session
    /// clamps `xhigh` and `max` to high, so offering them chose nothing.
    @Test func claudesTalkerStopsWhereThinkingOffDoes() {
        #expect(Self.levels(.talker, .anthropic, "claude-haiku-5-5") == ["low", "medium", "high"])
        #expect(Self.levels(.talker, .anthropic, "claude-sonnet-5-5") == ["low", "medium", "high"])
        #expect(Self.levels(.talker, .anthropic, "claude-opus-5-5") == ["low", "medium", "high", "xhigh", "max"],
                "Opus always thinks, at any effort")
        #expect(Self.levels(.thinker, .anthropic, "claude-haiku-5-5") == ["low", "medium", "high", "xhigh", "max"],
                "a thinking role takes every effort")
    }

    /// With thinking off, a model with named levels is sent `off` or its lowest level whatever
    /// effort is saved (`ReasoningLevels.value`): there is nothing to choose.
    @Test func aTalkerOnNamedLevelsIsFixed() {
        let cases: [(ModelProvider, String, EffortSetting)] = [
            (.openai, "gpt-6.1-terra", .fixed(wireValue: "none", isOff: true)),
            (.openai, "gpt-6-astra", .fixed(wireValue: "low", isOff: false)),
            (.gemini, "gemini-3.5-flash-lite", .fixed(wireValue: "minimal", isOff: false)),
            (.gemini, "gemini-3.8-flash", .fixed(wireValue: "low", isOff: false)),
            (.gemini, "gemini-2.5-flash", .fixed(wireValue: "budget 0", isOff: true)),
            (.gemini, "gemini-2.5-pro", .fixed(wireValue: nil, isOff: false)),
            (.groq, "qwen/qwen3.8-27b", .fixed(wireValue: "none", isOff: true)),
            (.openrouter, "anthropic/claude-haiku-5.5", .fixed(wireValue: "none", isOff: true)),
            (.groq, "llama-3.3-70b-versatile", .none),
            (.ollama, "qwen3:4b", .none),
        ]
        for (provider, model, expected) in cases {
            #expect(ModelCatalog.effortSetting(for: .talker, provider: provider, model: model) == expected, "\(model)")
        }
        // What is shown is what the client sends.
        for (provider, model) in [(ModelProvider.openai, "gpt-6.1-terra"), (.openai, "gpt-6-astra")] {
            let sent = OpenAIModelProfile.forModel(model).value(thinking: .disabled, effort: .max)
            #expect(ModelCatalog.effortSetting(for: .talker, provider: provider, model: model)
                    == .fixed(wireValue: sent, isOff: sent == "none"))
        }
    }

    @Test func otherRolesGetTheLevelsTheModelTakes() {
        #expect(Self.levels(.thinker, .gemini, "gemini-3.8-flash") == ["low", "medium", "high"])
        #expect(Self.levels(.thinker, .gemini, "gemini-3.5-flash-lite") == ["low", "medium", "high"],
                "minimal is below every effort; only the talker reaches it")
        #expect(Self.levels(.report, .openai, "gpt-6-astra") == ["low", "medium", "high", "xhigh", "max"])
        #expect(Self.levels(.report, .groq, "openai/gpt-oss-120b") == ["low", "medium", "high"])
        #expect(Self.levels(.thinker, .openrouter, "google/gemini-3.8-flash") == ["low", "medium", "high", "xhigh", "max"])
        #expect(ModelCatalog.effortSetting(for: .thinker, provider: .gemini, model: "gemini-2.5-flash") == .none,
                "efforts aren't mapped onto budgets")
        #expect(ModelCatalog.effortSetting(for: .report, provider: .lmStudio, model: "qwen3-8b") == .none)
    }

    /// The roles' thinking modes are the ones their requests are sent with.
    @Test func eachRoleThinksAsItsRequestsDo() throws {
        let engine = EngineSettings()
        #expect(ModelCatalog.thinking(for: .talker) == engine.talkerThinking)
        #expect(ModelCatalog.thinking(for: .thinker) == engine.thinkerThinking)
        let report = try ReportGenerator(model: "claude-opus-5-5", maxTokens: 1000, effort: .high)
        #expect(ModelCatalog.thinking(for: .report) == report.thinking)
    }

    /// The list's selected row is the level the model runs at.
    @Test func theEffectiveEffortIsWhatTheClientSends() {
        #expect(ModelCatalog.effectiveEffort(RoleModel(model: "claude-haiku-5-5", effort: .xhigh), in: .talker) == .high)
        #expect(ModelCatalog.effectiveEffort(RoleModel(model: "claude-haiku-5-5", effort: .xhigh), in: .thinker) == .xhigh)
        #expect(ModelCatalog.effectiveEffort(RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .max), in: .thinker) == .high)
        #expect(ModelCatalog.effectiveEffort(RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .max), in: .talker) == nil)
        // The engine clamps the Claude talker the same way.
        var settings = OpenGrindSettings()
        settings.models.talker.effort = .max
        #expect(settings.engineSettings().talkerEffort == ModelCatalog.effectiveEffort(settings.models.talker, in: .talker))
    }

    @Test func everyRecommendedEffortIsOfferedInItsRole() {
        for provider in ModelProvider.allCases {
            for role in ModelRole.allCases {
                let pick = ModelCatalog.recommendation(for: role, on: provider).choice
                let levels = ModelCatalog.effortSetting(for: role, provider: provider, model: pick.model).levels.map(\.effort)
                #expect(levels.isEmpty || levels.contains(pick.effort), "\(provider) \(role): \(pick.model) at \(pick.effort)")
            }
        }
    }
}

/// Switching provider, picking a model and the saved effort, as the Models pane does them.
@Suite("Model choices")
struct ModelChoiceTests {
    /// A remembered choice is restored, but its effort is the level it would run at, so the
    /// list never shows a selection it doesn't have.
    @Test func aRememberedEffortTheModelDoesntTakeIsSettled() {
        var models = ModelSettings()
        models.thinker = RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .max)
        models.switchProvider(of: .thinker, to: .anthropic)
        #expect(models.thinker == ModelSettings().thinker)
        models.switchProvider(of: .thinker, to: .gemini)
        #expect(models.thinker == RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .high))
    }

    @Test func pickingAModelSettlesTheEffort() {
        var models = ModelSettings()
        models.talker = RoleModel(model: "claude-opus-5-5", effort: .max)
        models.setModel("claude-haiku-5-5", for: .talker)
        #expect(models.talker == RoleModel(model: "claude-haiku-5-5", effort: .high), "Haiku's talker stops at high")
        models.setModel("claude-opus-5-5", for: .talker)
        #expect(models.talker.effort == .high, "nothing is raised back")
        models.setModel("my-own-claude", for: .talker)
        #expect(models.talker.model == "my-own-claude")
    }

    /// A cleared model can't run; switching back to that provider takes its recommendation.
    @Test func aClearedModelIsNotRestored() {
        var models = ModelSettings()
        models.switchProvider(of: .talker, to: .gemini)
        models.talker.model = ""
        models.switchProvider(of: .talker, to: .anthropic)
        models.switchProvider(of: .talker, to: .gemini)
        #expect(models.talker == ModelCatalog.recommendation(for: .talker, on: .gemini).choice)
    }

    /// Each model's "Recommended for" badge comes from the recommendation table; every
    /// recommended model is one the provider's list shows.
    @Test func everyRecommendedModelIsInItsProvidersList() {
        for provider in ModelProvider.allCases where !provider.usesConfiguredServer {
            let listed = ModelCatalog.models(for: provider).map(\.model)
            for role in ModelRole.allCases {
                #expect(listed.contains(ModelCatalog.recommendation(for: role, on: provider).choice.model), "\(provider) \(role)")
            }
        }
        #expect(ModelCatalog.models.allSatisfy { !$0.goodFor.isEmpty && $0.goodFor.count <= 50 }, "one short line each")
    }
}

/// The models a server you run reports, for the model list.
@Suite("Servers' models")
struct ServerModelListerTests {
    static func lister() -> ServerModelLister {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StubURLProtocol.self]
        return ServerModelLister(session: URLSession(configuration: configuration))
    }

    static func host() -> String { "server-\(UUID().uuidString.lowercased()).test" }

    @Test func ollamaIsAskedForItsTagsFirst() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, path: "/api/tags", status: 200, body: """
            {"models": [{"name": "qwen3:4b", "model": "qwen3:4b", "size": 2600000000,
              "details": {"parameter_size": "4.0B", "quantization_level": "Q4_K_M"}},
             {"name": "llama3.2:latest", "details": {}}]}
            """)
        let answer = await Self.lister().list(.ollama, at: try #require(URL(string: "http://\(host):11434/v1")))
        guard case .models(let models) = answer else {
            Issue.record("expected models, got \(answer)")
            return
        }
        #expect(models.map(\.id) == ["qwen3:4b", "llama3.2:latest"])
        #expect(models[0].detail?.hasPrefix("4.0B · Q4_K_M · ") == true)
        #expect(models[1].detail == nil)
        #expect(StubURLProtocol.requestedPaths(host: host) == ["/api/tags"])
    }

    /// An Ollama behind something that only passes `/v1` still lists its models.
    @Test func ollamaFallsBackToTheOpenAIListing() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, path: "/api/tags", status: 404, body: "404 page not found")
        StubURLProtocol.register(host: host, path: "/v1/models", status: 200, body: #"{"object": "list", "data": [{"id": "qwen3:4b"}]}"#)
        let answer = await Self.lister().list(.ollama, at: try #require(URL(string: "http://\(host)/v1")))
        #expect(answer == .models([ServedModel(id: "qwen3:4b")]))
        #expect(StubURLProtocol.requestedPaths(host: host) == ["/api/tags", "/v1/models"])
    }

    @Test func lmStudioAndACustomServerUseTheOpenAIListingWithTheKey() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, status: 200, body: #"{"data": [{"id": "qwen3-8b"}, {"id": "text-embedding-nomic"}]}"#)
        let answer = await Self.lister().list(.custom, at: try #require(URL(string: "https://\(host)/v1")), key: "sk-local")
        #expect(answer == .models([ServedModel(id: "qwen3-8b"), ServedModel(id: "text-embedding-nomic")]))
        #expect(StubURLProtocol.requestedPaths(host: host) == ["/v1/models"])
        #expect(StubURLProtocol.lastRequest(host: host)?.value(forHTTPHeaderField: "authorization") == "Bearer sk-local")
    }

    @Test func nothingListeningIsUnreachable() async throws {
        let answer = await Self.lister().list(.lmStudio, at: try #require(URL(string: "http://\(Self.host()):1234/v1")))
        guard case .unreachable(let why) = answer else {
            Issue.record("expected unreachable, got \(answer)")
            return
        }
        #expect(why.contains(":1234"))
    }

    @Test func somethingElseAtTheAddressIsAFailure() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, status: 200, body: "<html>router login</html>")
        guard case .failed = await Self.lister().list(.custom, at: try #require(URL(string: "http://\(host)/v1"))) else {
            Issue.record("expected a failure")
            return
        }
        StubURLProtocol.register(host: host, status: 401, body: #"{"error": {"message": "bad key"}}"#)
        #expect(await Self.lister().list(.custom, at: try #require(URL(string: "http://\(host)/v1"))) == .failed("The server answered 401: bad key"))
    }

    @Test func addresses() throws {
        #expect(ServerModelLister.ollamaTagsURL(try #require(URL(string: "http://127.0.0.1:11434/v1")))?.absoluteString
                == "http://127.0.0.1:11434/api/tags")
        #expect(ServerModelLister.ollamaTagsURL(try #require(URL(string: "http://box.lan:11434/v1/")))?.absoluteString
                == "http://box.lan:11434/api/tags")
        #expect(ServerModelLister.hostAndPort(try #require(URL(string: "http://127.0.0.1:8080/v1"))) == "127.0.0.1:8080")
    }
}
