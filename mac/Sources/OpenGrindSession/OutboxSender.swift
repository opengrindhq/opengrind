import Foundation
import OpenGrindData

/// Sends the outbox's writes to the API (formats/api.yaml): posts, taps, votes and post flags. Question flags have their own sender, which reads the same outbox. The address is `apiBase` from the signed pointer, read when a write goes, so a row
/// holds no host.
public struct OutboxSender: Sendable {
    public var apiBase: URL
    /// The signed-in session, or nil: then nothing is sent and the answer is "sign in".
    public var session: String?
    /// `mac/1.2.3`.
    public var client: String
    public var urlSession: URLSession

    public init(apiBase: URL, session: String?, client: String, urlSession: URLSession = .shared) {
        self.apiBase = apiBase; self.session = session; self.client = client; self.urlSession = urlSession
    }

    /// The operations this sender handles.
    public static let kinds: Set<String> = ["createPost", "removePost", "vote", "unvote", "flagPost", "tap"]

    /// The path and method for a write; `id` comes from the body for the ones that act on a post.
    static func route(for item: OutboxItem) -> (method: String, path: String, body: Data?)? {
        guard let data = item.body.data(using: .utf8), var json = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any] else { return nil }
        let id = json.removeValue(forKey: "id") as? Int
        let rest = json.isEmpty ? nil : try? JSONSerialization.data(withJSONObject: json, options: [.sortedKeys])
        switch item.kind {
        case "createPost": return ("POST", "v1/posts", data)
        case "tap": return ("POST", "v1/taps", data)
        case "removePost": return id.map { ("DELETE", "v1/posts/\($0)", nil) }
        case "vote": return id.map { ("POST", "v1/posts/\($0)/vote", nil) }
        case "unvote": return id.map { ("DELETE", "v1/posts/\($0)/vote", nil) }
        case "flagPost": return id.map { ("POST", "v1/posts/\($0)/flag", rest) }
        default: return nil
        }
    }

    /// What the API's answer to a write means for the row.
    static func result(status: Int, body: Data, retryAfter: String?) -> OutboxResult {
        if status == 200, (try? JSONSerialization.jsonObject(with: body)) is [String: Any] { return .sent }
        switch FlagOutcome.classify(status: status, body: body, retryAfter: retryAfter) {
        case .sent: return .sent
        case .tryLater: return .retryLater
        case .wait(let seconds): return .rateLimited(after: TimeInterval(seconds ?? 60))
        case .signIn: return .signInNeeded
        case .updateRequired: return .updateNeeded
        case .refused(let message): return .rejected(message: message)
        }
    }

    /// Sends one write. The reply body (a post's new state, say) goes to `received` when the API has taken it.
    public func send(_ item: OutboxItem, received: (OutboxItem, Data) -> Void = { _, _ in }) async -> OutboxResult {
        guard let session else { return .signInNeeded }
        guard let route = Self.route(for: item) else { return .rejected(message: "This write can't be sent by this version of OpenGrind.") }
        var request = URLRequest(url: apiBase.appending(path: route.path))
        request.httpMethod = route.method
        request.timeoutInterval = 30
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.setValue("Bearer \(session)", forHTTPHeaderField: "Authorization")
        request.setValue(client, forHTTPHeaderField: "OpenGrind-Client")
        if let body = route.body {
            request.httpBody = body
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        }
        do {
            let (data, response) = try await urlSession.data(for: request)
            guard let http = response as? HTTPURLResponse else { return .retryLater }
            let result = Self.result(status: http.statusCode, body: data, retryAfter: http.value(forHTTPHeaderField: "Retry-After"))
            if result == .sent { received(item, data) }
            return result
        } catch {
            return .retryLater
        }
    }
}
