import CryptoKit
import Foundation
import OpenGrindCore
import OpenGrindLLM

/// Whether a chosen model is one the provider lists for this key, checked before an interview
/// starts so a model the key can't use is caught on the setup screen rather than as a failure
/// card at the first line.
public enum ModelCheckResult: Sendable, Hashable {
    /// The provider's list for this key names the model.
    case available
    /// The list came back and doesn't name it. `listed` is how many models it did name.
    case missing(listed: Int)
    /// The list was refused because of the key (401/403, Gemini's 400 "API key not valid").
    case keyRejected(String)
    /// No answer that says either way: a timeout, the network, an error status, a provider
    /// with no list. Never blocks a start.
    case unknown(String)

    public var blocksStart: Bool {
        switch self {
        case .missing, .keyRejected: true
        case .available, .unknown: false
        }
    }
}

/// One role whose model can't be used, for the setup screen's blocker.
public struct ModelProblem: Sendable, Hashable {
    public var role: ModelRole
    public var choice: RoleModel
    public var result: ModelCheckResult

    public init(role: ModelRole, choice: RoleModel, result: ModelCheckResult) {
        self.role = role; self.choice = choice; self.result = result
    }

    /// "Claude Haiku 5.5 (the talker) isn't in Claude's model list for this key."
    public var message: String {
        let name = ModelCatalog.model(choice.model, provider: choice.provider)?.name ?? choice.model
        let provider = choice.provider.displayName
        switch result {
        case .keyRejected:
            return "\(provider) rejected the key while checking \(name) (the \(role.displayName.lowercased()))."
        case .missing:
            return choice.provider.usesConfiguredServer
                ? "\(provider) doesn't have \(name) (the \(role.displayName.lowercased())). Pull or load it there, or pick another model."
                : "\(name) (the \(role.displayName.lowercased())) isn't in \(provider)'s model list for this key. Pick another model."
        case .available, .unknown:
            return "\(name) can be used."
        }
    }
}

/// Lists each provider's models with the user's key, the free listing endpoints only:
/// Claude `GET /v1/models`, OpenAI and Groq `GET …/models`, Gemini `models.list`, OpenRouter's
/// public list, Ollama `/api/tags`, LM Studio and custom servers `GET /v1/models`.
///
/// Answers are cached per provider, address and key (a hash of it, never the key) for
/// `cacheLifetime`, and concurrent asks for the same list share one request. A short timeout
/// keeps it off the start's critical path: the check runs beside the connection warm-up, and a
/// list that doesn't come back in time is `unknown`, which never blocks.
public struct ModelAvailabilityChecker: Sendable {
    /// How long a list is trusted. A key's model access rarely changes within minutes, and a
    /// retried start shouldn't ask again.
    public static let cacheLifetime: TimeInterval = 300
    /// Long enough for a listing round trip from India (the warm-up's ~0.3–0.9 s), short
    /// enough that the check is done before the cache priming it runs beside.
    public static let cloudTimeout: TimeInterval = 2.5
    public static let loopbackTimeout: TimeInterval = 1.5

    /// Overrides of the providers' fixed addresses; tests point them at a stub.
    public var baseURLs: [ModelProvider: URL]
    private let session: URLSession
    private let cache: ModelListCache
    private let now: @Sendable () -> Date

    public init(
        baseURLs: [ModelProvider: URL] = [:], session: URLSession = .shared, cache: ModelListCache = .shared,
        now: @escaping @Sendable () -> Date = { Date() }
    ) {
        self.baseURLs = baseURLs; self.session = session; self.cache = cache; self.now = now
    }

    /// Checks every role in `roles`, in parallel; providers shared by several roles are asked once.
    public func check(
        _ roles: [ModelRole], settings: OpenGrindSettings, keys: APIKeyStore
    ) async -> [ModelRole: ModelCheckResult] {
        await withTaskGroup(of: (ModelRole, ModelCheckResult).self) { group in
            for role in roles {
                let choice = settings.models[role]
                // A role on the plan has no key of its own: skip it before any lookup, since a Keychain read can show a prompt.
                let key = choice.plan != nil ? nil : choice.provider.keyAccount.flatMap { try? keys.key(for: $0) } ?? nil
                group.addTask { (role, await check(choice, provider: settings.provider, key: key)) }
            }
            var results: [ModelRole: ModelCheckResult] = [:]
            for await (role, result) in group { results[role] = result }
            return results
        }
    }

    /// Checks one choice. `key` is the provider's key, if it uses one.
    public func check(_ choice: RoleModel, provider settings: ProviderSettings, key: String?) async -> ModelCheckResult {
        let model = choice.model.trimmingCharacters(in: .whitespaces)
        guard !model.isEmpty else { return .unknown("No model chosen.") }
        // The plan's server holds the keys and refuses any model that isn't the role's: there is no list to ask.
        if choice.plan != nil { return .unknown("The plan chooses the model.") }
        guard let base = baseURLs[choice.provider] ?? settings.baseURL(for: choice.provider) else {
            return .unknown("No address.")
        }
        if choice.provider.requiresKey, key?.isEmpty ?? true { return .unknown("No key.") }
        let cacheKey = Self.cacheKey(choice.provider, base: base, key: key)
        let listing = await cache.listing(for: cacheKey, now: now(), lifetime: Self.cacheLifetime) {
            await fetch(choice.provider, base: base, key: key)
        }
        switch listing {
        case .models(let ids):
            return Self.matches(model, in: ids, provider: choice.provider) ? .available : .missing(listed: ids.count)
        case .rejected(let message):
            return .keyRejected(message)
        case .unknown(let why):
            return .unknown(why)
        }
    }

    /// The last answer for `choice` still in the cache, without asking (Settings → Models).
    public func cached(_ choice: RoleModel, provider settings: ProviderSettings, key: String?) async -> ModelCheckResult? {
        guard let base = baseURLs[choice.provider] ?? settings.baseURL(for: choice.provider) else { return nil }
        guard let listing = await cache.cached(Self.cacheKey(choice.provider, base: base, key: key), now: now(),
                                               lifetime: Self.cacheLifetime) else { return nil }
        switch listing {
        case .models(let ids): return Self.matches(choice.model, in: ids, provider: choice.provider) ? .available : .missing(listed: ids.count)
        case .rejected(let message): return .keyRejected(message)
        case .unknown: return nil
        }
    }

    /// Forgets every cached list (a key was changed, or Try again after fixing something).
    public func forgetCached() async { await cache.removeAll() }

    // MARK: - Matching

    /// Whether `model` is in `ids`, allowing for how the lists name models: Gemini prefixes
    /// `models/`; Claude and OpenAI list dated snapshots ("claude-sonnet-4-5-20250929") where
    /// the alias may be what was typed; Ollama's "qwen3" is "qwen3:latest".
    static func matches(_ model: String, in ids: [String], provider: ModelProvider) -> Bool {
        let wanted = normalise(model)
        return ids.map(normalise).contains { id in
            id == wanted
                || id == wanted + ":latest"
                || Self.isDatedSnapshot(id, of: wanted)
        }
    }

    /// "claude-sonnet-4-5-20250929" or "gpt-4o-2024-08-06" for "claude-sonnet-4-5" or
    /// "gpt-4o": only a date may follow, so "claude-haiku-5" doesn't pass for
    /// "claude-haiku-5-5-20261001".
    private static func isDatedSnapshot(_ id: String, of alias: String) -> Bool {
        guard id.hasPrefix(alias + "-") else { return false }
        let suffix = id.dropFirst(alias.count + 1)
        let parts = suffix.split(separator: "-", omittingEmptySubsequences: false)
        guard parts.allSatisfy({ !$0.isEmpty && $0.allSatisfy(\.isNumber) }) else { return false }
        // 20250929, or 2024-08-06.
        return (parts.count == 1 && parts[0].count >= 6) || parts.map(\.count) == [4, 2, 2]
    }

    private static func normalise(_ id: String) -> String {
        var id = id.trimmingCharacters(in: .whitespaces).lowercased()
        if id.hasPrefix("models/") { id.removeFirst("models/".count) }
        return id
    }

    static func cacheKey(_ provider: ModelProvider, base: URL, key: String?) -> String {
        let digest = SHA256.hash(data: Data((key ?? "").utf8)).prefix(8).map { String(format: "%02x", $0) }.joined()
        return "\(provider.rawValue)|\(base.absoluteString)|\(digest)"
    }

    // MARK: - Fetching

    private func fetch(_ provider: ModelProvider, base: URL, key: String?) async -> ModelListCache.Listing {
        let timeout = ServerModelLister.isLoopback(base) ? Self.loopbackTimeout : Self.cloudTimeout
        var request: URLRequest
        switch provider {
        case .anthropic:
            var components = URLComponents(url: base.appending(path: "v1/models"), resolvingAgainstBaseURL: false)
            components?.queryItems = [URLQueryItem(name: "limit", value: "1000")]
            guard let url = components?.url else { return .unknown("Bad address.") }
            request = URLRequest(url: url, timeoutInterval: timeout)
            request.setValue(key, forHTTPHeaderField: "x-api-key")
            request.setValue(AnthropicClient.defaultAPIVersion, forHTTPHeaderField: "anthropic-version")
        case .gemini:
            var components = URLComponents(url: base.appending(path: "v1beta/models"), resolvingAgainstBaseURL: false)
            components?.queryItems = [URLQueryItem(name: "pageSize", value: "1000")]
            guard let url = components?.url else { return .unknown("Bad address.") }
            request = URLRequest(url: url, timeoutInterval: timeout)
            request.setValue(key, forHTTPHeaderField: "x-goog-api-key")
        case .ollama:
            guard let tags = ServerModelLister.ollamaTagsURL(base) else { return .unknown("Bad address.") }
            request = URLRequest(url: tags, timeoutInterval: timeout)
        case .openai, .openrouter, .groq, .lmStudio, .custom:
            request = URLRequest(url: base.appending(path: "models"), timeoutInterval: timeout)
            if let key, !key.isEmpty { request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization") }
        }
        request.httpMethod = "GET"
        do {
            let (data, response) = try await session.data(for: request)
            guard let http = response as? HTTPURLResponse else { return .unknown("No HTTP response.") }
            let message = APIKeyVerifier.errorMessage(data)
            switch http.statusCode {
            case 200..<300:
                guard let ids = Self.parse(data, provider: provider) else { return .unknown("Not a model list.") }
                return .models(ids)
            case 401, 403:
                return .rejected(message ?? "HTTP \(http.statusCode)")
            case 400 where provider == .gemini && (message ?? "").localizedCaseInsensitiveContains("api key"):
                return .rejected(message ?? "HTTP 400")
            default:
                return .unknown("HTTP \(http.statusCode)\(message.map { ": \($0)" } ?? "")")
            }
        } catch {
            return .unknown(error.localizedDescription)
        }
    }

    /// The ids in a listing: `data[].id` (Claude, OpenAI, OpenRouter, Groq, LM Studio),
    /// `models[].name` (Gemini, Ollama).
    static func parse(_ data: Data, provider: ModelProvider) -> [String]? {
        guard let json = try? JSONValue.parse(data) else { return nil }
        if let entries = json["data"]?.arrayValue {
            return entries.compactMap { $0["id"]?.stringValue }
        }
        if let entries = json["models"]?.arrayValue {
            return entries.compactMap { ($0["name"] ?? $0["model"])?.stringValue }
        }
        return nil
    }
}

/// The model lists fetched in this process, shared by the start check and Settings.
public actor ModelListCache {
    public static let shared = ModelListCache()

    enum Listing: Sendable, Hashable {
        case models([String])
        case rejected(String)
        case unknown(String)
    }

    private var entries: [String: (at: Date, listing: Listing)] = [:]
    private var inFlight: [String: Task<Listing, Never>] = [:]

    public init() {}

    func listing(for key: String, now: Date, lifetime: TimeInterval, fetch: @escaping @Sendable () async -> Listing) async -> Listing {
        if let cached = cached(key, now: now, lifetime: lifetime) { return cached }
        if let task = inFlight[key] { return await task.value }
        let task = Task { await fetch() }
        inFlight[key] = task
        let listing = await task.value
        inFlight[key] = nil
        // A list that didn't come back isn't remembered: the next start asks again.
        if case .unknown = listing {} else { entries[key] = (now, listing) }
        return listing
    }

    func cached(_ key: String, now: Date, lifetime: TimeInterval) -> Listing? {
        guard let entry = entries[key], now.timeIntervalSince(entry.at) < lifetime else { return nil }
        return entry.listing
    }

    func removeAll() { entries.removeAll() }
}
