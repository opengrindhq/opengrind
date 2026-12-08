import Foundation
import OpenGrindLLM

/// Checks a Claude API key with one free request, for the first-run and Settings screens
/// ("paste → stored in the Keychain → verified with a tiny request", docs/mac/ui.md).
///
/// The request is `GET /v1/models?limit=1`: it needs a valid key, costs no tokens and needs no
/// model choice. `AnthropicClient.warmUp()` sends the same request but ignores the answer
/// (it only wants the connection open), so it can't tell a bad key from a good one.
public struct ClaudeKeyVerifier: Sendable {
    public enum Result: Sendable, Hashable {
        /// The API accepted the key.
        case valid
        /// 401 or 403: the key is wrong, revoked, or not allowed to use the API.
        case rejected(status: Int, message: String)
        /// Anything else (offline, an outage, a proxy page): the key may still be fine.
        case inconclusive(String)
    }

    public var baseURL: URL
    public var apiVersion: String
    private let session: URLSession

    /// - Parameter session: `.shared` normally; tests pass one with a stub `URLProtocol`.
    public init(
        baseURL: URL = URL(string: "https://api.anthropic.com")!, apiVersion: String = AnthropicClient.defaultAPIVersion,
        session: URLSession = .shared
    ) {
        self.baseURL = baseURL
        self.apiVersion = apiVersion
        self.session = session
    }

    /// Asks the API whether `key` works. Never throws; the key never appears in the result.
    public func verify(_ key: String) async -> Result {
        let key = key.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !key.isEmpty else { return .rejected(status: 0, message: "The key is empty.") }
        var components = URLComponents(url: baseURL.appending(path: "v1/models"), resolvingAgainstBaseURL: false)
        components?.queryItems = [URLQueryItem(name: "limit", value: "1")]
        guard let url = components?.url else { return .inconclusive("Bad API address.") }
        var request = URLRequest(url: url, timeoutInterval: 15)
        request.httpMethod = "GET"
        request.setValue(key, forHTTPHeaderField: "x-api-key")
        request.setValue(apiVersion, forHTTPHeaderField: "anthropic-version")
        do {
            let (data, response) = try await session.data(for: request)
            guard let http = response as? HTTPURLResponse else { return .inconclusive("No HTTP response.") }
            switch http.statusCode {
            case 200..<300:
                return .valid
            case 401, 403:
                return .rejected(status: http.statusCode, message: Self.errorMessage(data) ?? "The API rejected the key.")
            default:
                return .inconclusive("The API answered \(http.statusCode)\(Self.errorMessage(data).map { ": \($0)" } ?? ".")")
            }
        } catch {
            return .inconclusive(error.localizedDescription)
        }
    }

    /// `error.message` from a Messages API error body.
    static func errorMessage(_ data: Data) -> String? {
        guard let object = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
              let error = object["error"] as? [String: Any],
              let message = error["message"] as? String, !message.isEmpty
        else { return nil }
        return message
    }
}
