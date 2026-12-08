import Foundation
import OpenGrindCore
import OpenGrindLLM

/// Why chat models couldn't be built. Each case is something the user can fix in Settings.
public enum ChatModelFactoryError: Error, Sendable, Hashable, LocalizedError {
    /// A role's provider needs a key and none is stored or set in the environment.
    case missingAPIKey(APIKeyAccount)
    /// The Keychain itself failed (locked, denied).
    case keyUnavailable(String)
    /// A server's URL (Ollama, LM Studio, custom) isn't an http(s) URL.
    case invalidLocalServerURL(String)
    /// A role has no model id (a server you run has no default to fall back on).
    case missingModel(ModelRole)
    /// A role runs through the plan and there is no signed-in session or plan address to send it by.
    case planUnavailable

    public var errorDescription: String? {
        switch self {
        case .missingAPIKey(let account):
            "No \(account.displayName). Add it in Settings → Keys, set \(account.environmentVariable), or choose another provider in Settings → Models."
        case .keyUnavailable(let reason):
            "The API key couldn't be read: \(reason)"
        case .invalidLocalServerURL(let text):
            "\"\(text)\" isn't a valid server URL. It should look like http://127.0.0.1:8080/v1."
        case .missingModel(let role):
            "Choose a model for the \(role.displayName.lowercased()) in Settings → Models (for a server you run, the name it serves, such as mlx-community/Qwen3-4B-4bit)."
        case .planUnavailable:
            "The plan needs you signed in. Sign in in Settings → Account & data, or choose your own API keys in Settings → Models."
        }
    }
}

/// A client that can open its connection before the first request: the cloud APIs. Servers
/// on this Mac have no handshake worth saving.
public protocol ConnectionWarming: Sendable {
    /// Opens the connection ahead of the first request; the round trip, or nil on failure.
    func warmUp() async -> TimeInterval?
}

/// What prompt-cache priming needs from the talker's client. `AnthropicClient` is the only
/// one: Gemini and OpenAI cache implicitly, and local servers keep their own prefix cache.
public protocol PromptCacheClient: ConnectionWarming {
    /// Runs prefill for `request` without generating, writing (or refreshing) the prompt cache
    /// at its breakpoints. Returns the call's usage.
    func primeCache(_ request: ChatRequest) async throws -> Usage
}

extension AnthropicClient: PromptCacheClient {}
extension GeminiClient: ConnectionWarming {}
extension OpenAIResponsesClient: ConnectionWarming {}

/// The chat models for one interview (or one dossier generation), one per role.
///
/// Built by `ChatModelFactory` from settings, or assembled directly from any `ChatModel`s
/// (tests and CLI dry runs pass `ScriptedChatModel`s; warm-up and priming are then no-ops
/// unless a `talkerCache` is given too).
public struct ChatModels: Sendable {
    public var talker: any ChatModel
    public var thinker: any ChatModel
    public var report: any ChatModel
    /// The board's drawer when it has a provider and model of its own (`ModelChoices.drawer`); nil asks the thinker.
    public var drawer: (any ChatModel)?
    /// The talker's own client when it has a prompt cache to keep warm (the talker is on
    /// Claude): warm-up and cache priming go through it, never through a wrapper.
    public let talkerCache: (any PromptCacheClient)?
    /// The talker's own client when it can warm its connection (Claude, Gemini, OpenAI).
    public let talkerConnection: (any ConnectionWarming)?

    /// - Parameters:
    ///   - talkerCache: the client behind `talker` that can warm up and prime its cache, if
    ///     any. Pass it when `talker` wraps an `AnthropicClient`.
    ///   - talkerConnection: the client behind `talker` that can only warm its connection;
    ///     defaults to `talkerCache`.
    ///   - warmsConnection: false for a talker whose server has nowhere to warm a connection
    ///     (the plan's), so `warmUp()` does nothing even though a cache client is given.
    public init(
        talker: any ChatModel, thinker: any ChatModel, report: any ChatModel,
        talkerCache: (any PromptCacheClient)? = nil, talkerConnection: (any ConnectionWarming)? = nil,
        warmsConnection: Bool = true, drawer: (any ChatModel)? = nil
    ) {
        self.talker = talker
        self.thinker = thinker
        self.report = report
        self.drawer = drawer
        self.talkerCache = talkerCache
        self.talkerConnection = warmsConnection ? (talkerConnection ?? talkerCache) : nil
    }

    public subscript(role: ModelRole) -> any ChatModel {
        switch role {
        case .talker: talker
        case .thinker: thinker
        case .report: report
        // A Learn session's teacher runs in the talker's place. The Codebase assistant is never one of a session's models: a With AI
        // room builds it alone (`ChatModelFactory.makeModel(for: .assistant)`); asked here, it is the talker.
        case .teacher, .assistant: talker
        }
    }

    /// The same models with each role's wrapped by `transform` (logging, instrumentation, a
    /// schema patch), keeping warm-up and cache priming, which go to the unwrapped talker
    /// client: a priming call isn't a talker turn and shouldn't be counted as one.
    public func mapped(_ transform: (ModelRole, any ChatModel) throws -> any ChatModel) rethrows -> ChatModels {
        ChatModels(
            talker: try transform(.talker, talker), thinker: try transform(.thinker, thinker),
            report: try transform(.report, report), talkerCache: talkerCache,
            talkerConnection: talkerConnection, warmsConnection: talkerConnection != nil,
            drawer: try drawer.map { try transform(.thinker, $0) })
    }

    /// Whether `primeTalkerCache` does anything (the talker is on Claude).
    public var talkerIsClaude: Bool { talkerCache != nil }

    /// Whether `warmUp()` does anything (the talker is on a cloud API with a warm-up).
    public var talkerWarmsUp: Bool { talkerConnection != nil }

    /// How the talker's client sends system messages right now; worth logging once.
    public var talkerSystemMessageMode: SystemMessageMode? { (talkerCache as? AnthropicClient)?.systemMessageMode }

    /// Opens the TLS + HTTP/2 connection to the talker's API so the first talker turn skips
    /// the handshake. Every client built by one factory shares the transport, so this warms
    /// the other roles' connection too when they use the same host.
    ///
    /// - Returns: The round trip in seconds, or nil if it failed or the talker has no warm-up.
    public func warmUp() async -> TimeInterval? {
        await talkerConnection?.warmUp()
    }

    /// Writes the prompt cache for the talker's frozen system prompt, so the intro reads it
    /// instead of paying a cold prefill (docs/mac/modules/llm.md § Cache priming).
    ///
    /// - Returns: The priming call's usage, or nil when the talker isn't on Claude.
    @discardableResult
    public func primeTalkerCache(config: InterviewConfig, settings: EngineSettings) async throws -> Usage? {
        guard let talkerCache else { return nil }
        return try await talkerCache.primeCache(Self.talkerPrimingRequest(config: config, settings: settings))
    }

    /// The priming request: the exact system prompt and settings the engine's talker will
    /// send (same `TalkerPrompt`, same model, thinking and effort, all part of the cache key),
    /// plus a placeholder user turn with no breakpoint. The placeholder is the engine's own
    /// first user content, though only the system prompt's breakpoint is written.
    public static func talkerPrimingRequest(config: InterviewConfig, settings: EngineSettings) throws -> ChatRequest {
        try TalkerPrompt(config: config).request(
            messages: [.user("[the candidate joins the call]")], model: settings.talkerModel,
            maxTokens: settings.talkerMaxTokens, effort: settings.talkerEffort, thinking: settings.talkerThinking)
    }
}

/// Builds `ChatModels` from settings and the key store, a client per role for the role's
/// provider:
///
/// - Claude: `AnthropicClient`; Gemini: `GeminiClient`; OpenAI: `OpenAIResponsesClient`.
/// - OpenRouter and Groq: `OpenAICompatibleClient` at their fixed address with the key, the
///   reasoning parameter they take, no sampling, and the schema only in `response_format`.
/// - Ollama, LM Studio, a custom URL: `OpenAICompatibleClient` at the configured address,
///   sampled as the settings say, schema in the prompt; a custom server's key is optional.
///
/// Every client has its own instance (so each role learns its fallbacks on its own), its own
/// retry policy (`retryPolicy(for:)`), and the shared `HTTPTransport`, so roles on the same
/// host share one warm connection.
///
/// Keys are read once, here, not on every request: a Keychain read can show an access prompt
/// (a rebuilt app, the CLI), which must never happen mid-interview, and it costs time on the
/// talker's critical path. A key changed in Settings applies to the next interview.
public struct ChatModelFactory: Sendable {
    public let settings: OpenGrindSettings
    public let keys: APIKeyStore
    public let transport: HTTPTransport
    /// Where roles that run through the plan go, and as whom; nil when there is no plan address or no session (`planUnavailable`).
    public let plan: PlanAccess?

    public init(settings: OpenGrindSettings, keys: APIKeyStore, transport: HTTPTransport = .shared, plan: PlanAccess? = nil) {
        self.settings = settings
        self.keys = keys
        self.transport = transport
        self.plan = plan
    }

    /// Every role a session uses. The teacher isn't built: a Learn session puts the teacher's
    /// choice in the talker's place before it builds its models (`InterviewSession.init`), so an
    /// interview never needs the teacher's key. Throws `ChatModelFactoryError` when a key,
    /// address or model is missing.
    public func makeModels() throws -> ChatModels {
        var cachedKeys: [APIKeyAccount: String?] = [:]
        func key(_ provider: ModelProvider) throws -> String? {
            guard let account = provider.keyAccount else { return nil }
            if let known = cachedKeys[account] { return known }
            let found = try readKey(account, required: provider.requiresKey)
            cachedKeys[account] = found
            return found
        }
        var built: [ModelRole: any ChatModel] = [:]
        var talkerClient: (any ChatModel)?
        // The assistant is built only for a With AI Codebase room (`makeModel(for:)`), so no other session needs its key.
        for role in ModelRole.allCases where role != .teacher && role != .assistant {
            let choice = settings.models[role]
            // A plan role carries the session in the key's place; no key is read for it.
            let client = try makeClient(role: role, choice: choice, key: choice.plan == nil ? try key(choice.provider) : nil)
            if role == .talker { talkerClient = client }
            built[role] = client
        }
        let talkerPlan = settings.models.talker.plan != nil
        return ChatModels(
            talker: routed(built[.talker]!, choice: settings.models.talker, role: .talker),
            thinker: routed(built[.thinker]!, choice: settings.models.thinker, role: .thinker),
            report: routed(built[.report]!, choice: settings.models.report, role: .report),
            talkerCache: talkerClient as? AnthropicClient,
            // The plan's server has no listing route to warm a connection with.
            talkerConnection: talkerPlan ? nil : talkerClient as? any ConnectionWarming,
            warmsConnection: !talkerPlan,
            // A drawer of its own, on its own client; with none set it is the thinker's choice and asks the thinker.
            drawer: try settings.models.drawer.map { choice in
                routed(try makeClient(role: nil, choice: choice, key: choice.plan == nil ? try key(choice.provider) : nil, name: "drawer",
                                      retryPolicy: Self.retryPolicy(for: .thinker)), choice: choice, role: .thinker)
            })
    }

    /// One role's model, e.g. the report model for a report written again.
    public func makeModel(for role: ModelRole) throws -> any ChatModel {
        let choice = settings.models[role]
        let key = choice.plan != nil ? nil : try choice.provider.keyAccount.flatMap { try readKey($0, required: choice.provider.requiresKey) }
        return routed(try makeClient(role: role, choice: choice, key: key), choice: choice, role: role)
    }

    /// A client for a role the factory doesn't know (the CLI's simulated candidate), configured
    /// the way a role on the same provider is, with `.background` retries (it reads only
    /// finished answers) unless `retryPolicy` says otherwise. A paid developer call passes
    /// `.none`: each attempt may be billed, and its ledger records one call.
    public func makeExtraModel(_ choice: RoleModel, name: String, retryPolicy: RetryPolicy? = nil) throws -> any ChatModel {
        let key = choice.plan != nil ? nil : try choice.provider.keyAccount.flatMap { try readKey($0, required: choice.provider.requiresKey) }
        return try makeClient(role: nil, choice: choice, key: key, name: name, retryPolicy: retryPolicy)
    }

    // MARK: - Helpers

    private func readKey(_ account: APIKeyAccount, required: Bool) throws -> String? {
        let key: String?
        do {
            key = try keys.key(for: account)
        } catch {
            throw ChatModelFactoryError.keyUnavailable(error.localizedDescription)
        }
        if key == nil && required { throw ChatModelFactoryError.missingAPIKey(account) }
        return key
    }

    private func makeClient(
        role: ModelRole?, choice: RoleModel, key: String?, name: String? = nil, retryPolicy: RetryPolicy? = nil
    ) throws -> any ChatModel {
        let provider = choice.provider
        let model = choice.model.trimmingCharacters(in: .whitespaces)
        guard !model.isEmpty else { throw ChatModelFactoryError.missingModel(role ?? .talker) }
        let retry = retryPolicy ?? role.map(Self.retryPolicy(for:)) ?? .background
        if let route = choice.plan {
            guard let plan else { throw ChatModelFactoryError.planUnavailable }
            return makePlanClient(route: route, provider: provider, model: model, retry: retry, plan: plan)
        }
        let providerName = "\(provider.rawValue)-\(name ?? role?.rawValue ?? "extra")"
        let maxOutput = ModelCatalog.maxOutputTokens(provider: provider, model: model)
        let apiKey: @Sendable () async throws -> String = { key ?? "" }
        switch provider {
        case .anthropic:
            return AnthropicClient(configuration: .init(apiKey: apiKey, retryPolicy: retry), transport: transport, providerName: providerName)
        case .gemini:
            return GeminiClient(
                configuration: .init(apiKey: apiKey, retryPolicy: retry, maxOutputTokens: maxOutput),
                transport: transport, providerName: providerName)
        case .openai:
            return OpenAIResponsesClient(
                configuration: .init(apiKey: apiKey, retryPolicy: retry, maxOutputTokens: maxOutput),
                transport: transport, providerName: providerName)
        case .openrouter, .groq:
            let levels: ReasoningLevels?
            switch ModelCatalog.reasoning(provider: provider, model: model) {
            case .levels(let l): levels = l
            default: levels = nil
            }
            return OpenAICompatibleClient(
                configuration: .init(
                    baseURL: provider.fixedBaseURL!, apiKey: apiKey, model: model, idleTimeout: 60, retryPolicy: retry,
                    schemaInPrompt: false,
                    reasoning: levels.map { .init(style: provider == .groq ? .reasoningEffort : .reasoningObject, levels: $0) },
                    maxOutputTokens: maxOutput),
                transport: transport, providerName: providerName)
        case .ollama, .lmStudio, .custom:
            guard let url = settings.provider.baseURL(for: provider) else {
                throw ChatModelFactoryError.invalidLocalServerURL(settings.provider.baseURLText(for: provider) ?? "")
            }
            let local = settings.provider
            let optionalKey: (@Sendable () async throws -> String)? = key == nil ? nil : apiKey
            return OpenAICompatibleClient(
                configuration: .init(
                    baseURL: url, apiKey: optionalKey, model: model,
                    sampling: local.localSampling.clientSampling, schemaInPrompt: local.localSchemaInPrompt),
                transport: transport, providerName: providerName)
        }
    }

    /// A role's client at the plan's server: the format's own client, its base the plan's route for that format, the session in the
    /// key's place and in that client's own key header, and the two headers the server asks for on every call.
    private func makePlanClient(route: PlanRoute, provider: ModelProvider, model: String, retry: RetryPolicy, plan: PlanAccess) -> any ChatModel {
        // The session is read on every request, not copied: a sign-in after a 401 reaches this client's next Retry.
        let key: @Sendable () async throws -> String = { plan.session }
        let headers = plan.headers(for: route.role)
        let base = plan.base(for: route.format)
        let name = "plan-\(route.role.rawValue)"
        let maxOutput = ModelCatalog.maxOutputTokens(provider: provider, model: model)
        switch route.format {
        case .claude:
            return AnthropicClient(configuration: .init(apiKey: key, baseURL: base, retryPolicy: retry, extraHeaders: headers),
                                   transport: transport, providerName: name)
        case .gemini:
            return GeminiClient(configuration: .init(apiKey: key, baseURL: base, retryPolicy: retry, maxOutputTokens: maxOutput, extraHeaders: headers),
                                transport: transport, providerName: name)
        case .chat:
            let levels: ReasoningLevels?
            if case .levels(let l) = ModelCatalog.reasoning(provider: provider, model: model) { levels = l } else { levels = nil }
            return OpenAICompatibleClient(
                configuration: .init(
                    baseURL: base, apiKey: key, model: model, idleTimeout: 60, retryPolicy: retry, schemaInPrompt: false,
                    reasoning: levels.map { .init(style: .reasoningObject, levels: $0) }, maxOutputTokens: maxOutput, extraHeaders: headers),
                transport: transport, providerName: name)
        }
    }

    /// A plan role's client wrapped so a `wrong_model` answer asks the plan again once; any other client as it is.
    private func routed(_ client: any ChatModel, choice: RoleModel, role: ModelRole) -> any ChatModel {
        guard let route = choice.plan, let plan else { return client }
        let retry = Self.retryPolicy(for: route.role == .talker || route.role == .teacher ? .talker : .thinker)
        let factory = self
        return PlanRoutedModel(
            providerName: client.providerName, role: route.role, client: client, model: choice.model,
            build: { chosen in
                factory.makePlanClient(route: PlanRoute(format: chosen.format, role: route.role), provider: chosen.format.provider,
                                       model: chosen.model, retry: retry, plan: plan)
            },
            refetch: {
                let state = try await plan.client.plan()
                guard state.allowsCalls else { throw PlanFailure.noPlan }
                guard let roles = state.roles, route.role != .assistant || roles.hasAssistant else {
                    throw PlanFailure.other(status: 200, message: "The plan didn't say which model this role uses.")
                }
                return roles[route.role]
            })
    }

    /// The talker's text is spoken as it streams, so it is retried quickly and only before any
    /// text. The thinker and the report are only read when finished, so a failure part-way
    /// through is retried.
    static func retryPolicy(for role: ModelRole) -> RetryPolicy {
        switch role {
        // The assistant's reply streams into its chat, like a spoken line: retried quickly, before any text.
        case .talker, .teacher, .assistant: .lowLatency
        case .thinker, .report: .background
        }
    }
}
