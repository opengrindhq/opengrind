import Foundation

public struct FetchResult: Sendable {
    public var status: Int
    public var body: Data
    public var etag: String?
    public init(status: Int, body: Data, etag: String? = nil) { self.status = status; self.body = body; self.etag = etag }
}

/// Where bytes come from. The app uses URLSession; tests use a stub, so the sync client never meets a network.
public protocol Fetching: Sendable {
    func get(_ url: URL, ifNoneMatch: String?) async throws -> FetchResult
}

public struct URLSessionFetcher: Fetching {
    public var session: URLSession
    /// `OpenGrind-Client`: platform and version, sent on every call (formats/api.yaml).
    public var client: String
    public init(session: URLSession = .shared, client: String) { self.session = session; self.client = client }

    public func get(_ url: URL, ifNoneMatch: String?) async throws -> FetchResult {
        var request = URLRequest(url: url)
        request.cachePolicy = .reloadIgnoringLocalCacheData
        request.timeoutInterval = 30
        request.setValue(client, forHTTPHeaderField: "OpenGrind-Client")
        if let ifNoneMatch { request.setValue(ifNoneMatch, forHTTPHeaderField: "If-None-Match") }
        let (data, response) = try await session.data(for: request)
        guard let http = response as? HTTPURLResponse else { throw URLError(.badServerResponse) }
        return FetchResult(status: http.statusCode, body: data, etag: http.value(forHTTPHeaderField: "ETag"))
    }
}
