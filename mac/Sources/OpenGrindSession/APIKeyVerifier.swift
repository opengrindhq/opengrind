import Foundation
import OpenGrindCore

/// Checks a provider key, or a server's address, with one free request the user asks for
/// (Settings → Keys "Verify", Advanced "Test connection", `opengrind keys check`). Never
/// called on its own: no key is used without the user pressing a button or running a command.
///
/// Each check is a model listing (or OpenRouter's key endpoint): it needs a valid key, costs no
/// tokens and needs no model choice.
public struct APIKeyVerifier: Sendable {
    public typealias Result = ClaudeKeyVerifier.Result

    /// Overrides of the providers' fixed addresses; tests point them at a stub.
    public var baseURLs: [ModelProvider: URL]
    private let session: URLSession
    /// How long one request may take: URLSession's own wait, which the start check's shorter limit is checked against.
    private let requestTimeout: TimeInterval

    public init(baseURLs: [ModelProvider: URL] = [:], session: URLSession = .shared, requestTimeout: TimeInterval = 15) {
        self.baseURLs = baseURLs
        self.requestTimeout = requestTimeout
        self.session = session
    }

    /// Whether `account`'s keys can be checked: every model provider's but a custom server's, which is checked at its own address.
    public static func canVerify(_ account: APIKeyAccount) -> Bool {
        account.provider != .custom
    }

    /// Asks the provider whether `key` works. Never throws; the key never appears in the result.
    public func verify(_ key: String, for account: APIKeyAccount) async -> Result {
        let key = key.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !key.isEmpty else { return .rejected(status: 0, message: "The key is empty.") }
        let provider = account.provider
        guard let base = baseURLs[provider] ?? provider.fixedBaseURL else {
            return .inconclusive("This key can't be checked.")
        }
        switch provider {
        case .anthropic:
            return await ClaudeKeyVerifier(baseURL: base, session: session).verify(key)
        case .gemini:
            var components = URLComponents(url: base.appending(path: "v1beta/models"), resolvingAgainstBaseURL: false)
            components?.queryItems = [URLQueryItem(name: "pageSize", value: "1")]
            guard let url = components?.url else { return .inconclusive("Bad API address.") }
            var request = URLRequest(url: url, timeoutInterval: requestTimeout)
            request.setValue(key, forHTTPHeaderField: "x-goog-api-key")
            // An invalid Gemini key is a 400 ("API key not valid", reason API_KEY_INVALID), not a 401.
            return await check(request, provider: provider) { status, message in
                status == 401 || status == 403 || (status == 400 && message.localizedCaseInsensitiveContains("api key"))
            }
        case .openrouter:
            // Its model list is public, so only the key endpoint proves anything.
            var request = URLRequest(url: base.appending(path: "key"), timeoutInterval: requestTimeout)
            request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization")
            return await check(request, provider: provider)
        case .openai, .groq:
            var request = URLRequest(url: base.appending(path: "models"), timeoutInterval: requestTimeout)
            request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization")
            return await check(request, provider: provider)
        case .ollama, .lmStudio, .custom:
            return .inconclusive("Use Test connection in Settings, under Advanced.")
        }
    }

    /// Whether an OpenAI-compatible server answers `GET {base}/models` (with the key, if any).
    public func checkServer(_ baseURL: URL, key: String?) async -> Result {
        var request = URLRequest(url: baseURL.appending(path: "models"), timeoutInterval: 10)
        if let key, !key.isEmpty { request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization") }
        return await check(request, provider: .custom)
    }

    private func check(
        _ request: URLRequest, provider: ModelProvider,
        rejects: (Int, String) -> Bool = { status, _ in status == 401 || status == 403 }
    ) async -> Result {
        var request = request
        request.httpMethod = "GET"
        do {
            let (data, response) = try await session.data(for: request)
            guard let http = response as? HTTPURLResponse else { return .inconclusive("No HTTP response.") }
            let message = Self.errorMessage(data)
            switch http.statusCode {
            case 200..<300:
                return .valid
            case let status where rejects(status, message ?? ""):
                return .rejected(status: status, message: message ?? "The key was rejected.")
            default:
                return .inconclusive(Self.plain(status: http.statusCode, message: message, provider: provider))
            }
        } catch {
            return .inconclusive(provider.usesConfiguredServer
                ? "Nothing answered: \(error.localizedDescription) Is the server running?"
                : "Couldn't reach \(provider.displayName): \(error.localizedDescription)")
        }
    }

    /// A check's answer that is neither yes nor no, in words, sorted like a model call's
    /// failure: the key may be fine and the account out of credit, or the provider busy.
    static func plain(status: Int, message: String?, provider: ModelProvider) -> String {
        let error = ChatModelError.http(status: status, type: nil, message: message ?? "")
        let detail = " (HTTP \(status)\(message.map { ": \($0)" } ?? ""))"
        let name = provider.displayName
        switch ModelFailureKind.classify(error, family: ProviderFamily(providerName: provider.rawValue)) {
        case .outOfCredit: return "The key works, but \(name) says the account is out of credit or over its quota." + detail
        case .temporary: return "\(name) is busy or out of reach right now; try again in a moment." + detail
        case .keyRejected: return "\(name) rejected the key." + detail
        case .localServerDown: return "The server answered but has no model loaded." + detail
        default: return "\(name) answered something OpenGrind doesn't recognise; the key may still be fine." + detail
        }
    }

    /// `error.message`, `error` as a string, or `message`: the shapes the providers use.
    static func errorMessage(_ data: Data) -> String? {
        guard let json = try? JSONValue.parse(data) else { return nil }
        var target = json
        if let first = json.arrayValue?.first { target = first }
        let message = target["error"]?["message"]?.stringValue ?? target["error"]?.stringValue ?? target["message"]?.stringValue
        return message?.isEmpty == false ? message : nil
    }
}
