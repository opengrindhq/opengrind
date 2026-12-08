import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

@Suite("API key store")
struct APIKeyStoreTests {
    /// The app names no outside site: where to get a key is said in words.
    @Test func whereToGetAKeyNamesNoAddress() {
        var said = 0
        for provider in ModelProvider.allCases {
            guard let hint = provider.whereToGetAKey else { continue }
            said += 1
            #expect(!hint.contains("://") && hint.range(of: #"[a-z0-9-]+\.(com|ai|io|org|dev)\b"#, options: .regularExpression) == nil, "\(hint)")
        }
        #expect(said == 5)
    }

    /// An unattended command-line run (simulate, interview, bench) must never stop on a Keychain prompt.
    @Test func aCommandLineRunWithNoKeychainKeepsKeysInMemory() throws {
        let unattended = APIKeyStore.forCommandLine(environment: ["OPENGRIND_NO_KEYCHAIN": "1", "ANTHROPIC_API_KEY": "sk-ant-test-env"])
        #expect(!unattended.usesKeychain)
        #expect(try unattended.key(for: .anthropic) == "sk-ant-test-env", "the environment still comes first")
        #expect(try unattended.key(for: .openai) == nil, "a missing key is missing, not read from the Keychain")
        try unattended.setKey("sk-test-memory", for: .openai)
        #expect(try unattended.key(for: .openai) == "sk-test-memory")
        // Only built here, never read: making the backend touches nothing.
        #expect(APIKeyStore.forCommandLine(environment: [:]).usesKeychain)
        #expect(APIKeyStore.forCommandLine(environment: ["OPENGRIND_NO_KEYCHAIN": "0"]).usesKeychain)
    }

    @Test func storesReadsAndDeletesThroughTheBackend() throws {
        let backend = InMemorySecretBackend()
        let keys = APIKeyStore(backend: backend, environment: [:])
        #expect(try keys.key(for: .anthropic) == nil)
        #expect(!keys.hasKey(for: .anthropic))

        try keys.setKey("  sk-ant-test-0123456789abcdef \n", for: .anthropic)
        #expect(try keys.key(for: .anthropic) == "sk-ant-test-0123456789abcdef", "trimmed")
        #expect(try keys.source(for: .anthropic) == .keychain)
        #expect(try backend.read(service: "com.dev.opengrind", account: "anthropic") == "sk-ant-test-0123456789abcdef")
        #expect(try keys.key(for: .groq) == nil, "accounts are separate")

        try keys.deleteKey(for: .anthropic)
        #expect(try keys.key(for: .anthropic) == nil)
        try keys.deleteKey(for: .anthropic)  // deleting a missing key is fine
    }

    @Test func aBlankKeyDeletesTheStoredOne() throws {
        let keys = APIKeyStore(backend: InMemorySecretBackend([.groq: "gsk-123"]), environment: [:])
        #expect(try keys.key(for: .groq) == "gsk-123")
        try keys.setKey("   ", for: .groq)
        #expect(try keys.key(for: .groq) == nil)
    }

    @Test func theEnvironmentOverridesTheKeychain() throws {
        let backend = InMemorySecretBackend([.anthropic: "stored-key"])
        let keys = APIKeyStore(backend: backend, environment: ["ANTHROPIC_API_KEY": "env-key"])
        #expect(try keys.key(for: .anthropic) == "env-key")
        #expect(try keys.source(for: .anthropic) == .environment)
        #expect(try keys.storedKey(for: .anthropic) == "stored-key")

        let blankEnvironment = APIKeyStore(backend: backend, environment: ["ANTHROPIC_API_KEY": "  "])
        #expect(try blankEnvironment.key(for: .anthropic) == "stored-key", "a blank variable doesn't count")
    }

    @Test func aFailingKeychainIsAnErrorNotAMissingKey() {
        struct Locked: SecretBackend {
            func read(service: String, account: String) throws -> String? {
                throw APIKeyStoreError.keychain(operation: "read", status: -25308, message: "User interaction is not allowed.")
            }
            func write(_ secret: String, service: String, account: String) throws {}
            func delete(service: String, account: String) throws {}
        }
        let keys = APIKeyStore(backend: Locked(), environment: [:])
        #expect(throws: APIKeyStoreError.self) { try keys.key(for: .anthropic) }
        #expect(!keys.hasKey(for: .anthropic))
        #expect(throws: ChatModelFactoryError.self) {
            try ChatModelFactory(settings: OpenGrindSettings(), keys: keys).makeModels()
        }
    }

    @Test func maskedKeysShowOnlyTheEnds() {
        #expect(APIKeyStore.masked("sk-ant-api03-abcdefghijklmnop9f2a") == "sk-ant-…9f2a")
        #expect(APIKeyStore.masked("short") == "•••••")
        #expect(!APIKeyStore.masked("sk-ant-api03-SECRETSECRETSECRET-9f2a").contains("SECRET"))
    }
}

@Suite("Chat model factory")
struct ChatModelFactoryTests {
    static func keys(_ key: String? = "sk-ant-test") -> APIKeyStore {
        APIKeyStore(backend: InMemorySecretBackend(key.map { [.anthropic: $0] } ?? [:]), environment: [:])
    }

    @Test func claudeGetsOneClientPerRoleWithTheRightRetryPolicy() throws {
        let models = try ChatModelFactory(settings: OpenGrindSettings(), keys: Self.keys()).makeModels()
        let talker = try #require(models.talker as? AnthropicClient)
        let thinker = try #require(models.thinker as? AnthropicClient)
        let report = try #require(models.report as? AnthropicClient)
        #expect(talker.configuration.retryPolicy == .lowLatency)
        // Only read when finished, so an overload after their JSON started streaming is retried.
        #expect(thinker.configuration.retryPolicy == .background)
        #expect(report.configuration.retryPolicy == .background)
        #expect(Set([talker, thinker, report].map(ObjectIdentifier.init)).count == 3,
                "separate instances learn the system-message fallback separately")
        #expect(talker.providerName == "anthropic-talker")
        #expect(models.talkerIsClaude)
        #expect(models.talkerSystemMessageMode == .native)
    }

    @Test func aMissingKeyIsATypedError() {
        #expect(throws: ChatModelFactoryError.missingAPIKey(.anthropic)) {
            try ChatModelFactory(settings: OpenGrindSettings(), keys: Self.keys(nil)).makeModels()
        }
        let message = ChatModelFactoryError.missingAPIKey(.anthropic).errorDescription ?? ""
        #expect(message.contains("ANTHROPIC_API_KEY"))
    }

    static func onAll(_ provider: ModelProvider, model: String) -> OpenGrindSettings {
        var settings = OpenGrindSettings()
        for role in ModelRole.allCases { settings.models[role] = RoleModel(provider: provider, model: model, effort: .medium) }
        return settings
    }

    @Test func aLocalServerNeedsNoKey() throws {
        var settings = Self.onAll(.custom, model: " qwen3-4b ")
        settings.provider.localBaseURL = "http://127.0.0.1:1234/v1"
        let models = try ChatModelFactory(settings: settings, keys: Self.keys(nil)).makeModels()
        let talker = try #require(models.talker as? OpenAICompatibleClient)
        #expect(talker.configuration.baseURL.absoluteString == "http://127.0.0.1:1234/v1")
        #expect(talker.configuration.model == "qwen3-4b")
        #expect(talker.configuration.apiKey == nil, "no custom key stored, none sent")
        #expect(talker.configuration.reasoning == nil)
        #expect(models.report is OpenAICompatibleClient)
        #expect(!models.talkerIsClaude)
        #expect(!models.talkerWarmsUp)
    }

    @Test func theLocalTalkerExperimentStillNeedsAKeyForTheRest() throws {
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(provider: .custom, model: "qwen3-4b", effort: .low)
        #expect(throws: ChatModelFactoryError.missingAPIKey(.anthropic)) {
            try ChatModelFactory(settings: settings, keys: Self.keys(nil)).makeModels()
        }
        let models = try ChatModelFactory(settings: settings, keys: Self.keys()).makeModels()
        #expect(models.talker is OpenAICompatibleClient)
        #expect(models.thinker is AnthropicClient)
        #expect(!models.talkerIsClaude)
    }

    @Test func badServerSettingsAreReported() {
        var settings = Self.onAll(.custom, model: "qwen3-4b")
        settings.provider.localBaseURL = "localhost:8080"
        #expect(throws: ChatModelFactoryError.invalidLocalServerURL("localhost:8080")) {
            try ChatModelFactory(settings: settings, keys: Self.keys(nil)).makeModels()
        }
        settings.provider.localBaseURL = "http://127.0.0.1:8080/v1"
        settings.models.thinker.model = "  "
        #expect(throws: ChatModelFactoryError.missingModel(.thinker)) {
            try ChatModelFactory(settings: settings, keys: Self.keys(nil)).makeModels()
        }
    }

    @Test func localRolesAreSampledAndGetTheSchemaInTheirPrompt() throws {
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(provider: .custom, model: "qwen3-4b", effort: .low)
        settings.models.thinker = RoleModel(provider: .ollama, model: "qwen3:4b", effort: .medium)
        let models = try ChatModelFactory(settings: settings, keys: Self.keys()).makeModels()
        let talker = try #require(models.talker as? OpenAICompatibleClient)
        #expect(talker.configuration.sampling == .qwen3Instruct, "greedy decoding looped a local talker")
        #expect(talker.configuration.schemaInPrompt)
        let thinker = try #require(models.thinker as? OpenAICompatibleClient)
        #expect(thinker.configuration.sampling == .qwen3Instruct)
        #expect(thinker.configuration.baseURL.absoluteString == "http://127.0.0.1:11434/v1")

        settings.provider.localSampling = LocalSampling(temperature: 0.5, topP: nil, topK: nil)
        settings.provider.localSchemaInPrompt = false
        let tuned = try #require(try ChatModelFactory(settings: settings, keys: Self.keys()).makeModels().talker
            as? OpenAICompatibleClient)
        #expect(tuned.configuration.sampling == OpenAICompatibleClient.Sampling(temperature: 0.5))
        #expect(!tuned.configuration.schemaInPrompt)
    }

    @Test func eachRoleGetsItsProvidersClientAndKey() async throws {
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(provider: .gemini, model: "gemini-3.5-flash-lite", effort: .low)
        settings.models.thinker = RoleModel(provider: .openai, model: "gpt-6.1-sol", effort: .medium)
        settings.models.report = RoleModel(provider: .openrouter, model: "google/gemini-4-argon", effort: .high)
        let backend = InMemorySecretBackend([.gemini: "g-key", .openai: "o-key", .groq: "q-key", .openrouter: "r-key"])
        let models = try ChatModelFactory(settings: settings, keys: APIKeyStore(backend: backend, environment: [:])).makeModels()

        let talker = try #require(models.talker as? GeminiClient)
        #expect(try await talker.configuration.apiKey() == "g-key")
        #expect(talker.configuration.retryPolicy == .lowLatency)
        #expect(talker.configuration.maxOutputTokens == 65_536)
        #expect(talker.providerName == "gemini-talker")
        #expect(!models.talkerIsClaude, "no priming: Gemini caches implicitly")
        #expect(models.talkerWarmsUp, "but the connection is opened early")

        let thinker = try #require(models.thinker as? OpenAIResponsesClient)
        #expect(try await thinker.configuration.apiKey() == "o-key")
        #expect(thinker.configuration.retryPolicy == .background)
        #expect(thinker.configuration.maxOutputTokens == 128_000)

        let report = try #require(models.report as? OpenAICompatibleClient)
        #expect(report.configuration.baseURL.absoluteString == "https://openrouter.ai/api/v1")
        #expect(report.configuration.reasoning?.style == .reasoningObject)

        settings.models.report = RoleModel(provider: .groq, model: "qwen/qwen3.8-27b", effort: .high)
        let onGroq = try ChatModelFactory(settings: settings, keys: APIKeyStore(backend: backend, environment: [:])).makeModels()
        let groq = try #require(onGroq.report as? OpenAICompatibleClient)
        #expect(groq.configuration.baseURL.absoluteString == "https://api.groq.com/openai/v1")
        #expect(try await groq.configuration.apiKey?() == "q-key")
        #expect(groq.configuration.reasoning == .init(style: .reasoningEffort, levels: ReasoningLevels(["low", "medium", "high"], off: "none")))
        #expect(groq.configuration.maxOutputTokens == 16_384, "Groq's Qwen stops at 16K")
        #expect(groq.configuration.sampling == .serverDefault, "hosted models get no local sampling")
        #expect(!groq.configuration.schemaInPrompt)
        #expect(groq.configuration.retryPolicy == .background)
    }

    @Test func aMissingKeyNamesTheProviderThatNeedsIt() async throws {
        var settings = OpenGrindSettings()
        settings.models.thinker = RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .medium)
        #expect(throws: ChatModelFactoryError.missingAPIKey(.gemini)) {
            try ChatModelFactory(settings: settings, keys: Self.keys()).makeModels()
        }
        let message = ChatModelFactoryError.missingAPIKey(.gemini).errorDescription ?? ""
        #expect(message.contains("GEMINI_API_KEY"))
        #expect(message.contains("Gemini API key"))
        // A custom server's key is optional, and sent when there is one.
        settings.models.thinker = RoleModel(provider: .custom, model: "qwen3", effort: .medium)
        let keys = APIKeyStore(backend: InMemorySecretBackend([.anthropic: "a", .custom: "c-key"]), environment: [:])
        let thinker = try #require(try ChatModelFactory(settings: settings, keys: keys).makeModels().thinker as? OpenAICompatibleClient)
        #expect(try await thinker.configuration.apiKey?() == "c-key")
    }

    /// A wrapper like the CLI's instrumentation.
    struct Tagged: ChatModel {
        let inner: any ChatModel
        let role: ModelRole
        var providerName: String { "tagged-\(role.rawValue)" }
        func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> { inner.stream(request) }
    }

    @Test func mappedModelsKeepWarmUpAndPrimingOnTheTalkersOwnClient() async throws {
        let claude = try ChatModelFactory(settings: OpenGrindSettings(), keys: Self.keys()).makeModels()
        let wrapped = claude.mapped { role, model in Tagged(inner: model, role: role) }
        let slots = ModelRole.allCases.filter { $0 != .teacher && $0 != .assistant }
        #expect(slots.map { wrapped[$0].providerName } == slots.map { "tagged-\($0.rawValue)" })
        // Learn's teacher has no slot of its own: it runs in the talker's. Nor has the Codebase assistant,
        // which a With AI room builds alone.
        #expect(wrapped[.teacher].providerName == "tagged-talker")
        #expect(wrapped[.assistant].providerName == "tagged-talker")
        #expect(wrapped.talkerIsClaude, "a wrapper doesn't lose the cache")
        #expect(wrapped.talkerSystemMessageMode == .native)
        #expect((wrapped.talkerCache as? AnthropicClient) === (claude.talker as? AnthropicClient))

        let scripted = ScriptedChatModel("Okay.")
        let cache = FakeCacheClient()
        let provided = ChatModels(talker: scripted, thinker: scripted, report: scripted, talkerCache: cache)
            .mapped { role, model in Tagged(inner: model, role: role) }
        #expect(await provided.warmUp() == 0.3)
        let config = InterviewSetup(problem: Fixtures.dossier(), mode: .text).engineConfig
        let usage = try await provided.primeTalkerCache(config: config, settings: EngineSettings())
        #expect(usage == cache.usage)
        #expect(cache.warmUps == 1 && cache.primes.count == 1)
        #expect(scripted.requests.isEmpty, "priming isn't a talker turn, so no wrapper sees it")
    }

    @Test func oneRoleCanBeBuiltAlone() throws {
        let reportModel = try ChatModelFactory(settings: OpenGrindSettings(), keys: Self.keys()).makeModel(for: .report)
        #expect(reportModel.providerName == "anthropic-report")
        var settings = OpenGrindSettings()
        settings.models.report = RoleModel(provider: .gemini, model: "gemini-4-argon", effort: .high)
        #expect(throws: ChatModelFactoryError.missingAPIKey(.gemini)) {
            try ChatModelFactory(settings: settings, keys: Self.keys()).makeModel(for: .report)
        }
        let extra = try ChatModelFactory(settings: settings, keys: Self.keys())
            .makeExtraModel(RoleModel(model: "claude-sonnet-5-5", effort: .low), name: "candidate")
        #expect((extra as? AnthropicClient)?.configuration.retryPolicy == .background)
        #expect(extra.providerName == "anthropic-candidate")
    }

    @Test func thePrimingRequestIsTheTalkersFrozenPrefix() throws {
        let config = InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .text).engineConfig
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .medium)
        let engineSettings = settings.engineSettings()
        let request = try ChatModels.talkerPrimingRequest(config: config, settings: engineSettings)
        let prompt = try TalkerPrompt(config: config)
        #expect(request.system.count == 1)
        #expect(request.system.first?.text == prompt.systemPrompt, "byte-identical, or the cache never matches")
        #expect(request.system.first?.cache == true)
        #expect(request.model == "claude-haiku-5-5")
        #expect(request.effort == .medium)
        #expect(request.thinking == .disabled)
        #expect(request.purpose == .talker)
        #expect(request.messages.count == 1)
        #expect(request.messages.first?.role == .user)
        #expect(request.messages.first?.cacheBreakpoint == false, "only the system prompt's breakpoint is written")
    }

    @Test func providedModelsHaveNothingToWarm() async throws {
        let scripted = ScriptedChatModel("Okay.")
        let models = ChatModels(talker: scripted, thinker: scripted, report: scripted)
        #expect(!models.talkerIsClaude)
        #expect(await models.warmUp() == nil)
        let config = InterviewSetup(problem: Fixtures.dossier(), mode: .text).engineConfig
        #expect(try await models.primeTalkerCache(config: config, settings: EngineSettings()) == nil)
        #expect(scripted.requests.isEmpty)
    }
}

@Suite("Claude key verifier")
struct ClaudeKeyVerifierTests {
    static func verifier(status: Int, body: String) -> (ClaudeKeyVerifier, String) {
        let host = "verify-\(UUID().uuidString.lowercased()).test"
        StubURLProtocol.register(host: host, status: status, body: body)
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StubURLProtocol.self]
        let verifier = ClaudeKeyVerifier(baseURL: URL(string: "https://\(host)")!, session: URLSession(configuration: configuration))
        return (verifier, host)
    }

    @Test func aGoodKeyIsValid() async {
        let (verifier, host) = Self.verifier(status: 200, body: #"{"data": [], "has_more": false}"#)
        #expect(await verifier.verify("sk-ant-good") == .valid)
        let request = StubURLProtocol.lastRequest(host: host)
        #expect(request?.url?.path == "/v1/models")
        #expect(request?.url?.query == "limit=1")
        #expect(request?.value(forHTTPHeaderField: "x-api-key") == "sk-ant-good")
        #expect(request?.value(forHTTPHeaderField: "anthropic-version") == AnthropicClient.defaultAPIVersion)
    }

    @Test func aRejectedKeySaysWhyWithoutTheKey() async {
        let (verifier, _) = Self.verifier(
            status: 401, body: #"{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}"#)
        let result = await verifier.verify("sk-ant-bad-secret")
        #expect(result == .rejected(status: 401, message: "invalid x-api-key"))
        #expect(!String(describing: result).contains("sk-ant-bad-secret"))
    }

    @Test func otherAnswersAreInconclusive() async {
        let (verifier, _) = Self.verifier(status: 529, body: #"{"type":"error","error":{"type":"overloaded_error","message":"Overloaded"}}"#)
        guard case .inconclusive(let message) = await verifier.verify("sk-ant-x") else {
            Issue.record("expected inconclusive")
            return
        }
        #expect(message.contains("529"))
        #expect(await verifier.verify("   ") == .rejected(status: 0, message: "The key is empty."))
    }
}

/// Answers requests per host (or per host and path, where one is registered) with a canned
/// status and body, and remembers the last request and every path asked for.
final class StubURLProtocol: URLProtocol, @unchecked Sendable {
    private struct Stub { var status: Int; var body: String; var lastRequest: URLRequest? }
    private static let stubs = Mutex<[String: Stub]>([:])
    private static let paths = Mutex<[String: [String]]>([:])

    static func register(host: String, path: String? = nil, status: Int, body: String) {
        stubs.withLock { $0[path.map { host + $0 } ?? host] = Stub(status: status, body: body) }
    }

    static func lastRequest(host: String) -> URLRequest? {
        stubs.withLock { $0[host]?.lastRequest }
    }

    /// The paths requested from `host`, in order.
    static func requestedPaths(host: String) -> [String] {
        paths.withLock { $0[host] ?? [] }
    }

    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }

    override func startLoading() {
        let host = request.url?.host ?? ""
        let path = request.url?.path ?? ""
        Self.paths.withLock { $0[host, default: []].append(path) }
        let stub = Self.stubs.withLock { stubs -> Stub? in
            let key = stubs[host + path] != nil ? host + path : host
            stubs[key]?.lastRequest = request
            stubs[host]?.lastRequest = request
            return stubs[key]
        }
        guard let stub, let url = request.url,
              let response = HTTPURLResponse(url: url, statusCode: stub.status, httpVersion: "HTTP/1.1", headerFields: nil)
        else {
            client?.urlProtocol(self, didFailWithError: URLError(.cannotFindHost))
            return
        }
        client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
        client?.urlProtocol(self, didLoad: Data(stub.body.utf8))
        client?.urlProtocolDidFinishLoading(self)
    }

    override func stopLoading() {}
}
