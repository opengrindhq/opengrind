import Foundation
import OpenGrindData

/// The Send report button on the recovery screen. It sends the app version, in the header, and the step the launch
/// stopped at, and nothing else: no id, no path, no account. A person has to press the button; nothing is sent on its own.
public struct RecoveryReport: Sendable {
    public var apiBase: URL
    public var version: String
    public var session: URLSession

    public init(apiBase: URL, version: String, session: URLSession = .shared) {
        self.apiBase = apiBase; self.version = version; self.session = session
    }

    /// The step as the API's slug rule wants it.
    static func slug(_ step: String) -> String {
        let cleaned = step.lowercased().map { $0.isASCII && ($0.isLetter || $0.isNumber) ? String($0) : "-" }.joined()
        let squeezed = cleaned.split(separator: "-", omittingEmptySubsequences: true).joined(separator: "-")
        return String((squeezed.isEmpty ? "unknown" : squeezed).prefix(120))
    }

    public func send(step: String) async throws {
        var request = URLRequest(url: apiBase.appending(path: "v1/recovery-reports"))
        request.httpMethod = "POST"
        request.timeoutInterval = 20
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        request.setValue("mac/\(ClientVersion.clean(version))", forHTTPHeaderField: "OpenGrind-Client")
        request.httpBody = try JSONSerialization.data(withJSONObject: ["step": Self.slug(step)])
        let (_, response) = try await session.data(for: request)
        guard let http = response as? HTTPURLResponse, http.statusCode == 200 else {
            throw CommunityClient.CommunityError.server(status: (response as? HTTPURLResponse)?.statusCode ?? 0, message: "The report didn't go through.")
        }
    }
}
