import Foundation
import OpenGrindCore

/// A model a server you run says it serves.
public struct ServedModel: Sendable, Hashable, Identifiable {
    /// The name to send as `model`.
    public var id: String
    /// "8.0B · Q4_K_M · 4.9 GB" from Ollama's tags; nil from a plain `/v1/models`.
    public var detail: String?

    public init(id: String, detail: String? = nil) {
        self.id = id; self.detail = detail
    }
}

/// What a server answered when asked for its models.
public enum ServedModels: Sendable, Hashable {
    case models([ServedModel])
    /// Nothing answered at the address: the server isn't running, or the address is wrong.
    case unreachable(String)
    /// Something answered, but not with a model list (an error status, another service).
    case failed(String)
}

/// Lists the models of Ollama, LM Studio or a custom OpenAI-compatible server, for the Models
/// pane's model list. Only reads (`GET`), only when the list is opened or refreshed, and never
/// starts a server.
///
/// Ollama is asked at `/api/tags` first (it names sizes and quantisations), then at the
/// OpenAI-compatible `/v1/models` every server here has.
public struct ServerModelLister: Sendable {
    private let session: URLSession

    public init(session: URLSession = .shared) {
        self.session = session
    }

    /// - Parameters:
    ///   - baseURL: the API root as configured, with `/v1`.
    ///   - key: the custom server's optional key.
    public func list(_ provider: ModelProvider, at baseURL: URL, key: String? = nil) async -> ServedModels {
        let timeout: TimeInterval = Self.isLoopback(baseURL) ? 4 : 10
        if provider == .ollama, let tags = Self.ollamaTagsURL(baseURL) {
            switch await fetch(tags, key: nil, timeout: timeout) {
            case .success(let data):
                if let models = Self.parseOllamaTags(data) { return .models(models) }
            case .failure(.unreachable(let why)):
                return .unreachable(why)
            case .failure:
                break  // An older Ollama, or a proxy that only passes /v1: try the OpenAI listing.
            }
        }
        switch await fetch(baseURL.appending(path: "models"), key: key, timeout: timeout) {
        case .success(let data):
            guard let models = Self.parseOpenAIModels(data) else {
                return .failed("\(Self.hostAndPort(baseURL)) answered, but not with a model list.")
            }
            return .models(models)
        case .failure(.unreachable(let why)):
            return .unreachable(why)
        case .failure(.status(let status, let message)):
            return .failed("The server answered \(status)\(message.map { ": \($0)" } ?? ".")")
        }
    }

    // MARK: - Requests

    private enum FetchError: Error {
        case unreachable(String)
        case status(Int, String?)
    }

    private func fetch(_ url: URL, key: String?, timeout: TimeInterval) async -> Result<Data, FetchError> {
        var request = URLRequest(url: url, timeoutInterval: timeout)
        request.httpMethod = "GET"
        if let key, !key.isEmpty { request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization") }
        do {
            let (data, response) = try await session.data(for: request)
            guard let http = response as? HTTPURLResponse else { return .failure(.status(0, "no HTTP response")) }
            guard (200..<300).contains(http.statusCode) else {
                return .failure(.status(http.statusCode, APIKeyVerifier.errorMessage(data)))
            }
            return .success(data)
        } catch let error as URLError where Self.unreachableCodes.contains(error.code) {
            return .failure(.unreachable("Nothing answered at \(Self.hostAndPort(url))."))
        } catch {
            return .failure(.unreachable(error.localizedDescription))
        }
    }

    private static let unreachableCodes: Set<URLError.Code> = [
        .cannotConnectToHost, .cannotFindHost, .timedOut, .networkConnectionLost, .notConnectedToInternet,
        .dnsLookupFailed, .secureConnectionFailed,
    ]

    // MARK: - Parsing

    /// `{"data": [{"id": "qwen3-4b", …}, …]}`, the OpenAI shape every server here speaks.
    static func parseOpenAIModels(_ data: Data) -> [ServedModel]? {
        guard let json = try? JSONValue.parse(data), let entries = json["data"]?.arrayValue else { return nil }
        return entries.compactMap { $0["id"]?.stringValue }.filter { !$0.isEmpty }.map { ServedModel(id: $0) }
    }

    /// Ollama's `{"models": [{"name": "qwen3:4b", "size": …, "details": {"parameter_size": "4.0B",
    /// "quantization_level": "Q4_K_M"}}]}`.
    static func parseOllamaTags(_ data: Data) -> [ServedModel]? {
        guard let json = try? JSONValue.parse(data), let entries = json["models"]?.arrayValue else { return nil }
        return entries.compactMap { entry -> ServedModel? in
            guard let name = (entry["model"] ?? entry["name"])?.stringValue, !name.isEmpty else { return nil }
            var parts: [String] = []
            if let size = entry["details"]?["parameter_size"]?.stringValue, !size.isEmpty { parts.append(size) }
            if let quant = entry["details"]?["quantization_level"]?.stringValue, !quant.isEmpty { parts.append(quant) }
            if let bytes = entry["size"]?.doubleValue, bytes > 0 {
                parts.append(ByteCountFormatter.string(fromByteCount: Int64(bytes), countStyle: .file))
            }
            return ServedModel(id: name, detail: parts.isEmpty ? nil : parts.joined(separator: " · "))
        }
    }

    // MARK: - Addresses

    /// Ollama's native API sits at the root, beside `/v1`.
    static func ollamaTagsURL(_ baseURL: URL) -> URL? {
        var components = URLComponents(url: baseURL, resolvingAgainstBaseURL: false)
        var path = components?.path ?? ""
        while path.hasSuffix("/") { path.removeLast() }
        if path.hasSuffix("/v1") { path.removeLast(3) }
        components?.path = path + "/api/tags"
        return components?.url
    }

    /// "127.0.0.1:11434": an address as the user reads it.
    public static func hostAndPort(_ url: URL) -> String {
        guard let host = url.host() else { return url.absoluteString }
        return url.port.map { "\(host):\($0)" } ?? host
    }

    static func isLoopback(_ url: URL) -> Bool {
        ["127.0.0.1", "localhost", "::1", "[::1]"].contains(url.host()?.lowercased() ?? "")
    }
}
