import Foundation
import OpenGrindCore
import Synchronization
@testable import OpenGrindLLM

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with
/// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
let hangLimit: Duration = .seconds(240)

/// One scripted HTTP response.
struct MockReply: Sendable {
    var status = 200
    var headers: [String: String] = ["content-type": "text/event-stream"]
    var chunks: [Data] = []
    /// Waited before each chunk.
    var chunkDelay: Duration = .zero
    /// Keep the response open after the last chunk until the client cancels.
    var holdOpen = false
    /// End with this network error instead of finishing normally.
    var failure: URLError.Code?

    static func json(_ status: Int, _ body: String, headers: [String: String] = [:]) -> MockReply {
        MockReply(status: status, headers: ["content-type": "application/json"].merging(headers) { $1 },
                  chunks: [Data(body.utf8)])
    }

    /// An SSE body cut into chunks of the given sizes (cycled), so events, lines, UTF-8
    /// sequences and CRLF pairs are split at awkward places.
    static func sse(_ text: String, chunkSizes: [Int] = [Int.max], delay: Duration = .zero) -> MockReply {
        MockReply(chunks: split(Data(text.utf8), sizes: chunkSizes), chunkDelay: delay)
    }

    static func split(_ data: Data, sizes: [Int]) -> [Data] {
        var chunks: [Data] = []
        var offset = 0
        var i = 0
        while offset < data.count {
            let size = min(sizes[i % sizes.count], data.count - offset)
            chunks.append(data.subdata(in: offset..<(offset + size)))
            offset += size
            i += 1
        }
        return chunks
    }
}

/// A request as the mock server saw it.
struct RecordedRequest: Sendable {
    var method: String
    var url: URL
    var headers: [String: String]
    var body: Data

    var json: JSONValue { (try? JSONValue.parse(String(decoding: body, as: UTF8.self))) ?? .null }

    func header(_ name: String) -> String? {
        headers.first { $0.key.lowercased() == name.lowercased() }?.value
    }
}

/// A fake API server reachable only through its own `HTTPTransport`. Each server has a
/// unique host, so tests running in parallel never see each other's traffic.
final class MockServer: Sendable {
    let host = "mock-\(UUID().uuidString.lowercased()).test"
    let transport: HTTPTransport
    private let respond: @Sendable (RecordedRequest, Int) -> MockReply
    private struct State {
        var requests: [RecordedRequest] = []
        var cancellations = 0
    }
    private let state = Mutex(State())

    var baseURL: URL { URL(string: "https://\(host)")! }

    init(_ respond: @escaping @Sendable (RecordedRequest, Int) -> MockReply) {
        self.respond = respond
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [MockURLProtocol.self]
        transport = HTTPTransport(configuration: configuration)
        MockURLProtocol.register(self)
    }

    /// Replies in order; the last one repeats.
    convenience init(replies: [MockReply]) {
        self.init { _, index in replies[min(index, replies.count - 1)] }
    }

    var requests: [RecordedRequest] { state.withLock { $0.requests } }
    var cancellations: Int { state.withLock { $0.cancellations } }

    fileprivate func handle(_ request: RecordedRequest) -> MockReply {
        let index = state.withLock { state in
            state.requests.append(request)
            return state.requests.count - 1
        }
        return respond(request, index)
    }

    fileprivate func noteCancelled() { state.withLock { $0.cancellations += 1 } }

    /// Waits for `condition`; false only when the wait looks hung (`hangLimit`).
    func waitUntil(_ condition: @Sendable (MockServer) -> Bool) async -> Bool {
        let deadline = ContinuousClock.now + hangLimit
        while ContinuousClock.now < deadline {
            if condition(self) { return true }
            try? await Task.sleep(for: .milliseconds(5))
        }
        return condition(self)
    }
}

private struct Unchecked<T>: @unchecked Sendable { let value: T }

final class MockURLProtocol: URLProtocol, @unchecked Sendable {
    private static let servers = Mutex<[String: MockServer]>([:])

    static func register(_ server: MockServer) {
        servers.withLock { $0[server.host] = server }
    }

    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }

    private struct Delivery {
        var task: Task<Void, Never>?
        var server: MockServer?
        var finished = false
    }
    private let delivery = Mutex(Delivery())

    override func startLoading() {
        guard let url = request.url, let host = url.host(), let server = Self.servers.withLock({ $0[host] }) else {
            client?.urlProtocol(self, didFailWithError: URLError(.cannotFindHost))
            return
        }
        let recorded = RecordedRequest(
            method: request.httpMethod ?? "GET", url: url,
            headers: request.allHTTPHeaderFields ?? [:], body: Self.body(of: request))
        let reply = server.handle(recorded)
        let this = Unchecked(value: self)
        let task = Task {
            let proto = this.value
            guard let client = proto.client else { return }
            let response = HTTPURLResponse(url: url, statusCode: reply.status, httpVersion: "HTTP/2", headerFields: reply.headers)!
            client.urlProtocol(proto, didReceive: response, cacheStoragePolicy: .notAllowed)
            for chunk in reply.chunks {
                if reply.chunkDelay > .zero { try? await Task.sleep(for: reply.chunkDelay) }
                if Task.isCancelled { return }
                client.urlProtocol(proto, didLoad: chunk)
            }
            if reply.holdOpen {
                while !Task.isCancelled { try? await Task.sleep(for: .milliseconds(10)) }
                return
            }
            proto.delivery.withLock { $0.finished = true }
            if let code = reply.failure {
                client.urlProtocol(proto, didFailWithError: URLError(code))
            } else {
                client.urlProtocolDidFinishLoading(proto)
            }
        }
        delivery.withLock { $0.task = task; $0.server = server }
    }

    override func stopLoading() {
        let (server, finished) = delivery.withLock { d -> (MockServer?, Bool) in
            d.task?.cancel()
            return (d.server, d.finished)
        }
        if !finished { server?.noteCancelled() }
    }

    /// URLSession hands a protocol the body as a stream, not as `httpBody`.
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
