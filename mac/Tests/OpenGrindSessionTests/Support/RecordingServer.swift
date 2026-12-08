import Foundation
import Synchronization
import OpenGrindLLM

/// One request as a recording server saw it.
struct SeenRequest: Sendable {
    var method: String
    var url: URL
    var headers: [String: String]
    var body: Data

    func header(_ name: String) -> String? { headers.first { $0.key.lowercased() == name.lowercased() }?.value }
    var path: String { url.path }
    var bodyText: String { String(decoding: body, as: UTF8.self) }
    var json: [String: Any] { (try? JSONSerialization.jsonObject(with: body)) as? [String: Any] ?? [:] }
    /// A form body as name → value.
    var form: [String: String] {
        var parts: [String: String] = [:]
        for pair in bodyText.split(separator: "&") {
            let kv = pair.split(separator: "=", maxSplits: 1).map(String.init)
            guard kv.count == 2 else { continue }
            parts[kv[0]] = kv[1].removingPercentEncoding?.replacingOccurrences(of: "+", with: " ")
        }
        return parts
    }
}

struct SeenReply: Sendable {
    var status = 200
    var headers: [String: String] = ["content-type": "application/json"]
    var body = ""
    static func json(_ status: Int, _ body: String) -> SeenReply { SeenReply(status: status, body: body) }
    static func sse(_ body: String) -> SeenReply { SeenReply(headers: ["content-type": "text/event-stream"], body: body) }
}

/// A fake server for tests that need the real wire: requests, headers and bodies are recorded, and answered by a closure.
/// Register under any host name; the `URLSession` or `HTTPTransport` made by `session()` / `transport()` reaches only these.
final class RecordingServer: @unchecked Sendable {
    typealias Handler = @Sendable (SeenRequest, Int) -> SeenReply
    /// Held strongly and never cleaned up: a test server lives as long as the process, which is nothing for a test run. Nothing here
    /// touches the lock while an object is being destroyed, and nothing weak is loaded under it. A server replaced under the same
    /// host (the fixed Google host, in a serialized suite) is handed back out of the lock and released there.
    private static let servers = Mutex<[String: RecordingServer]>([:])

    let host: String
    private let handler: Handler
    private let seen = Mutex<[SeenRequest]>([])

    init(host: String = "rec-\(UUID().uuidString.lowercased()).test", _ handler: @escaping Handler) {
        self.host = host
        self.handler = handler
        let replaced = Self.servers.withLock { servers -> RecordingServer? in
            let old = servers[host]
            servers[host] = self
            return old
        }
        withExtendedLifetime(replaced) {}
    }

    convenience init(host: String = "rec-\(UUID().uuidString.lowercased()).test", reply: SeenReply) {
        self.init(host: host) { _, _ in reply }
    }

    var baseURL: URL { URL(string: "https://\(host)")! }
    var requests: [SeenRequest] { seen.withLock { $0 } }

    func session() -> URLSession {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [RecordingProtocol.self]
        return URLSession(configuration: configuration)
    }

    func transport() -> HTTPTransport {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [RecordingProtocol.self]
        return HTTPTransport(configuration: configuration)
    }

    fileprivate func answer(_ request: SeenRequest) -> SeenReply {
        let index = seen.withLock { list -> Int in
            list.append(request)
            return list.count - 1
        }
        return handler(request, index)
    }

    static func server(for host: String) -> RecordingServer? { servers.withLock { $0[host] } }
}

final class RecordingProtocol: URLProtocol, @unchecked Sendable {
    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }

    override func startLoading() {
        guard let url = request.url, let host = url.host(), let server = RecordingServer.server(for: host) else {
            client?.urlProtocol(self, didFailWithError: URLError(.cannotFindHost))
            return
        }
        let seen = SeenRequest(method: request.httpMethod ?? "GET", url: url, headers: request.allHTTPHeaderFields ?? [:], body: Self.body(of: request))
        let reply = server.answer(seen)
        let response = HTTPURLResponse(url: url, statusCode: reply.status, httpVersion: "HTTP/1.1", headerFields: reply.headers)!
        client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
        client?.urlProtocol(self, didLoad: Data(reply.body.utf8))
        client?.urlProtocolDidFinishLoading(self)
    }

    override func stopLoading() {}

    private static func body(of request: URLRequest) -> Data {
        if let body = request.httpBody { return body }
        guard let stream = request.httpBodyStream else { return Data() }
        stream.open()
        defer { stream.close() }
        var data = Data()
        var buffer = [UInt8](repeating: 0, count: 4096)
        while stream.hasBytesAvailable {
            let n = stream.read(&buffer, maxLength: buffer.count)
            if n <= 0 { break }
            data.append(buffer, count: n)
        }
        return data
    }
}
