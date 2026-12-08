import Foundation
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// The outbox against a stub API (formats/api.yaml): which route each write takes, what each answer does to the row, and that
/// a write lost on its way back goes again with the same client id and adds nothing.
@Suite("Outbox sender", .serialized)
struct OutboxSenderTests {
    final class Stub: URLProtocol, @unchecked Sendable {
        nonisolated(unsafe) static var script: [(status: Int, body: String, headers: [String: String])] = []
        nonisolated(unsafe) static var seen: [(method: String, path: String, headers: [String: String], body: String)] = []
        nonisolated(unsafe) static var drop = false

        override class func canInit(with request: URLRequest) -> Bool { true }
        override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
        override func stopLoading() {}
        override func startLoading() {
            var body = request.httpBody
            if body == nil, let stream = request.httpBodyStream {
                stream.open()
                var collected = Data()
                var buffer = [UInt8](repeating: 0, count: 2048)
                while stream.hasBytesAvailable {
                    let n = stream.read(&buffer, maxLength: buffer.count)
                    if n <= 0 { break }
                    collected.append(buffer, count: n)
                }
                body = collected
            }
            Self.seen.append((request.httpMethod ?? "", request.url?.path ?? "", request.allHTTPHeaderFields ?? [:], body.map { String(decoding: $0, as: UTF8.self) } ?? ""))
            if Self.drop { client?.urlProtocol(self, didFailWithError: URLError(.networkConnectionLost)); return }
            let next = Self.script.isEmpty ? (status: 200, body: "{\"ok\":true}", headers: [:]) : Self.script.removeFirst()
            let response = HTTPURLResponse(url: request.url!, statusCode: next.status, httpVersion: "HTTP/2", headerFields: next.headers)!
            client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
            client?.urlProtocol(self, didLoad: Data(next.body.utf8))
            client?.urlProtocolDidFinishLoading(self)
        }
    }

    static func sender(session: String? = "s3ss10n") -> OutboxSender {
        Stub.script = []; Stub.seen = []; Stub.drop = false
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [Stub.self]
        return OutboxSender(apiBase: URL(string: "https://api.example.invalid")!, session: session, client: "mac/1.0.0", urlSession: URLSession(configuration: configuration))
    }

    static func outbox() throws -> (Outbox, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let store = UserStore.open(UserStoreConfig(directory: temp.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        return (Outbox(database: store.database!), temp)
    }

    static let experience = Experience(
        id: -1, company: "Acme Corp", role: "Engineer", level: "L4", location: nil, date: EvidenceDate.parse("2026-10")!, precision: "month",
        outcome: "offer", notes: "fine", name: nil, helpful: 0, postedAt: Date(),
        rounds: [.init(position: 1, kind: "coding", minutes: 45, questions: [.init(id: "two-sum")]), .init(position: 2, kind: "online-assessment")])

    @Test func aPostGoesToTheV1RouteWithTheSessionAndTheClientHeader() async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender()
        Stub.script = [(200, #"{"id":77,"client_id":"c","status":"held"}"#, [:])]
        try OutboxQueue(outbox: box).post(Self.experience, clientID: "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa")
        nonisolated(unsafe) var replies: [String] = []
        await box.flush(kinds: OutboxSender.kinds) { item in await sender.send(item) { _, data in replies.append(String(decoding: data, as: UTF8.self)) } }
        let sent = try #require(Stub.seen.first)
        #expect(sent.method == "POST" && sent.path == "/v1/posts")
        #expect(sent.headers["Authorization"] == "Bearer s3ss10n")
        #expect(sent.headers["OpenGrind-Client"] == "mac/1.0.0")
        let body = try #require(try JSONSerialization.jsonObject(with: Data(sent.body.utf8)) as? [String: Any])
        #expect(body["client_id"] as? String == "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa")
        #expect(body["company_id"] as? String == "acme-corp")
        #expect(body["interviewed_on"] as? String == "2026-10")
        let rounds = try #require(body["rounds"] as? [[String: Any]])
        #expect(rounds.map { $0["stage"] as? String } == ["loop", "oa"] && rounds.map { $0["kind"] as? String } == ["dsa", "dsa"])
        #expect(replies == [#"{"id":77,"client_id":"c","status":"held"}"#])
        #expect(box.count == 0)
    }

    @Test func aLostReplyResendsTheSameClientIDAndAddsNothing() async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender()
        try OutboxQueue(outbox: box).post(Self.experience, clientID: "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb")
        Stub.drop = true  // the request reaches the server, the reply never comes back
        await box.flush(kinds: OutboxSender.kinds) { await sender.send($0) }
        #expect(box.count == 1)
        Stub.drop = false
        try box.releaseAll()
        await box.flush(kinds: OutboxSender.kinds) { await sender.send($0) }
        #expect(box.count == 0)
        let ids = Stub.seen.map { (try? JSONSerialization.jsonObject(with: Data($0.body.utf8)) as? [String: Any])?["client_id"] as? String }
        #expect(ids == ["bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb", "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb"])
    }

    @Test func aTapIsSentOncePerQuestionCompanyAndMonth() async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender()
        let queue = OutboxQueue(outbox: box)
        #expect(try queue.tap(question: "two-sum", company: "acme", month: "2026-10", stage: "coding"))
        #expect(try !queue.tap(question: "two-sum", company: "acme", month: "2026-10", stage: "coding"), "a repeat adds nothing")
        Stub.script = [(200, #"{"ok":true,"added":false}"#, [:])]  // the server already had it: 200, not 409
        await box.flush(kinds: OutboxSender.kinds) { await sender.send($0) }
        #expect(box.count == 0)
        let first = try #require(Stub.seen.first)
        let body = try #require(try JSONSerialization.jsonObject(with: Data(first.body.utf8)) as? [String: Any])
        #expect(body["stage"] as? String == "loop")
        #expect(Stub.seen.first?.path == "/v1/taps")
    }

    @Test func votesAndFlagsOnAPostUseThePostsRoutes() async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender()
        let queue = OutboxQueue(outbox: box)
        try queue.vote(post: 12, up: true, nonce: "1"); try queue.vote(post: 12, up: false, nonce: "2"); try queue.flag(post: 12, reason: "spam")
        await box.flush(kinds: OutboxSender.kinds) { await sender.send($0) }
        #expect(Stub.seen.map { "\($0.method) \($0.path)" } == ["POST /v1/posts/12/vote", "DELETE /v1/posts/12/vote", "POST /v1/posts/12/flag"])
        #expect(Stub.seen[2].body == #"{"reason":"spam"}"#)
    }

    @Test(arguments: [
        (401, #"{"error":{"code":"unauthorized","message":"Sign in again."}}"#, OutboxResult.signInNeeded),
        (426, #"{"error":{"code":"update_required","message":"Update."}}"#, OutboxResult.updateNeeded),
        (400, #"{"error":{"code":"bad_request","message":"Too long."}}"#, OutboxResult.rejected(message: "Too long.")),
        (503, "gateway down", OutboxResult.retryLater),
        (200, "<html>captive portal</html>", OutboxResult.retryLater),
        (404, "not found", OutboxResult.retryLater),
    ])
    func eachAnswerMeansWhatTheAPISays(status: Int, body: String, expected: OutboxResult) async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender()
        try OutboxQueue(outbox: box).post(Self.experience, clientID: "cccccccc-cccc-4ccc-8ccc-cccccccccccc")
        Stub.script = [(status, body, [:])]
        let item = try #require(box.items().first)
        #expect(await sender.send(item) == expected)
    }

    @Test func a429WaitsForRetryAfter() async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender()
        try OutboxQueue(outbox: box).post(Self.experience, clientID: "dddddddd-dddd-4ddd-8ddd-dddddddddddd")
        Stub.script = [(429, #"{"error":{"code":"rate_limited","message":"Slow down."}}"#, ["Retry-After": "120"])]
        #expect(await sender.send(try #require(box.items().first)) == .rateLimited(after: 120))
    }

    @Test func signedOutNothingIsSentAndNothingIsLost() async throws {
        let (box, temp) = try Self.outbox()
        withExtendedLifetime(temp) {}
        let sender = Self.sender(session: nil)
        try OutboxQueue(outbox: box).post(Self.experience, clientID: "eeeeeeee-eeee-4eee-8eee-eeeeeeeeeeee")
        let attention = await box.flush(kinds: OutboxSender.kinds) { await sender.send($0) }
        #expect(attention == .signInNeeded)
        #expect(Stub.seen.isEmpty)
        #expect(box.count == 1)
    }
}
