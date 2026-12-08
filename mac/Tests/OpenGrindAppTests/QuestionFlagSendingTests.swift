import Foundation
import OpenGrindData
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// The app's own flush against a stub server: what each answer does to the account and the page,
/// and when the app tries. The demo app is told to send here; everywhere else it only stores.
@MainActor
@Suite("Sending question flags from the app", .serialized)
struct QuestionFlagSendingTests {
    private let subject = QuestionFlagSubject(id: "two-sum", title: "Two Sum", reasons: QuestionFlagKind.allCases)
    private let ok = FlagStub.Reply(status: 200, body: #"{"ok":true}"#)

    private func signedInApp(_ stub: FlagStub, root: URL, canPost: Bool = true, since: String = "2016-09-13") -> AppModel {
        let app = RoomFixtures.app(root: root)
        app.flagSending.sendsInDemo = true
        app.communitySession = FlagStub.session
        app.settings.community.serverURL = stub.base
        app.account = CommunityClient.Account(session: "a-session", login: "someone", since: since, canPost: canPost)
        return app
    }

    /// A flag stored, and one flush.
    private func flagAndWait(_ app: AppModel) async throws {
        app.questionFlags.save(question: subject.id, kind: .statement, note: "It says one-based.", failedTest: nil)
        await app.flushFlags()
    }

    @Test("A 200: the button reads Flagged, the note is gone from disk, nothing is left to try")
    func stored() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.flag(subject, kind: .statement, note: "It says one-based.", inRoom: true)
        try await eventually { app.flagState(of: subject) == .open }

        #expect(app.flagState(of: subject).buttonTitle == "Flagged")
        #expect(app.questionFlags[0].note == nil)
        let kept = try #require(app.userStore?.database).scalarInt("SELECT count(*) FROM outbox WHERE body LIKE '%one-based%'")
        #expect(kept == 0, "the note leaves this Mac once the server has it")

        let sent = try #require(stub.posts.first)
        #expect(sent.url?.path() == "/v1/question-flags")
        #expect(sent.value(forHTTPHeaderField: "Authorization") == "Bearer a-session")
    }

    @Test("Signing in sends what was waiting for it, without waiting for the next sync", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func signInSendsTheOutbox() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        let account = try #require(app.account)
        app.account = nil
        try await eventually { app.outbox != nil }
        await app.report(42, reason: "Spam or advertising")
        #expect(app.outbox?.items().count == 1 && stub.posts.isEmpty, "no session yet: it waits")
        #expect(app.isSignInPresented)

        app.finishSignIn(account)
        try await eventually { app.outbox?.items().isEmpty == true }
        #expect(stub.posts.count == 1)
    }

    @Test("A 401: signed out, the flag kept, the line says to sign in, and sign-in sends it")
    func signedOutByTheServer() async throws {
        let stub = FlagStub([.init(status: 401, body: #"{"error":{"code":"unauthorized","message":"Sign in again."}}"#), ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        #expect(app.account == nil)
        #expect(app.questionFlags[0].isUnsent && app.questionFlags[0].note == "It says one-based.")
        #expect(app.flagState(of: subject) == .unsent(.signedOut))
        #expect(stub.posts.count == 1, "signed out, there is nothing to send with")

        app.account = CommunityClient.Account(session: "a-new-session", login: "someone", since: "2016-09-13", canPost: true)
        await app.flushFlags()
        #expect(app.flagState(of: subject) == .open)
        #expect(stub.posts.last?.value(forHTTPHeaderField: "Authorization") == "Bearer a-new-session")
    }

    @Test("A 429: kept, and nothing more goes until Retry-After has passed")
    func toldToWait() async throws {
        let stub = FlagStub([.init(status: 429, body: #"{"error":{"code":"rate_limited","message":"Later."}}"#, headers: ["Retry-After": "3600"]), ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        #expect(app.questionFlags[0].isUnsent)
        #expect(app.account != nil, "a 429 says nothing about the session")
        let tries = stub.posts.count
        await app.flushFlags()
        app.becameActive()
        try await Task.sleep(for: .milliseconds(100))  // quiet: still waiting
        #expect(stub.posts.count == tries, "still waiting")

        app.flagSending.waitUntil = Date().addingTimeInterval(-1)
        await app.flushFlags()
        #expect(app.flagState(of: subject) == .open)
    }

    @Test("A 5xx: kept with its note, the line says it sends when it can, and the one loop is running")
    func serverDown() async throws {
        let stub = FlagStub([.init(status: 503, body: "<html>Bad gateway</html>")])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        #expect(app.flagState(of: subject) == .unsent(.unreachable))
        #expect(app.questionFlags[0].note == "It says one-based.")
        #expect(app.flagSending.loop != nil)
        let loop = app.flagSending.loop
        await app.flushFlags()
        #expect(app.flagSending.loop == loop, "one loop, however many flushes")
        app.flagSending.loop?.cancel()
    }

    @Test("Nothing unsent, no loop")
    func noLoopWithNothingUnsent() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        #expect(app.flagState(of: subject) == .open)
        #expect(app.flagSending.loop == nil)
    }

    @Test("A refusal: the server's sentence, the note kept, Discard takes it away")
    func refused() async throws {
        let stub = FlagStub([.init(status: 400, body: #"{"error":{"code":"bad_request","message":"Not that one."}}"#)])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        guard case .refused("Not that one.", let id) = app.flagState(of: subject) else {
            Issue.record("expected a refusal, got \(app.flagState(of: subject))")
            return
        }
        #expect(app.questionFlags[0].note == "It says one-based.")
        let tries = stub.posts.count
        await app.flushFlags()
        #expect(stub.posts.count == tries, "a refused flag isn't sent again by itself")

        // Changed and sent again: the same flag.
        app.flag(subject, kind: .other, note: "Other words.", replacing: id, inRoom: true)
        try await eventually { stub.posts.count > tries }
        app.discardFlag(id)
        #expect(app.flagState(of: subject) == .none)
    }

    @Test("A young account: nothing is sent, and the page says from when")
    func tooNewToSend() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let since = Date().addingTimeInterval(-3 * 86_400).formatted(.iso8601.year().month().day())
        let app = signedInApp(stub, root: temp.url, canPost: false, since: since)
        try await flagAndWait(app)
        #expect(stub.posts.isEmpty)
        guard case .unsent(.accountTooNew) = app.flagState(of: subject) else {
            Issue.record("got \(app.flagState(of: subject))")
            return
        }
    }

    @Test("Coming back to the app tries, whatever the catalog's state")
    func becameActiveTries() async throws {
        let stub = FlagStub([.init(status: 503, body: ""), ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        #expect(app.flagState(of: subject) == .unsent(.unreachable))
        app.catalogSync = .offline
        app.becameActive()
        try await eventually { app.flagState(of: subject) == .open }
    }

    @Test("The network coming back tries")
    func networkBackTries() async throws {
        let stub = FlagStub([.init(status: 503, body: ""), ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        app.networkWatch = NetworkWatch { _ in }
        app.hasNetwork = false
        app.networkChanged(true)
        try await eventually { app.flagState(of: subject) == .open }
    }

    @Test("Two flushes asked for at once are one flush, and each flag goes once")
    func oneFlushAtATime() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.questionFlags = [LocalQuestionFlag(questionID: "a", kind: "other", note: "One."), LocalQuestionFlag(questionID: "b", kind: "other", note: "Two.")]
        async let first: Void = app.flushFlags()
        async let second: Void = app.flushFlags()
        _ = await (first, second)
        #expect(stub.posts.count == 2)
        #expect(app.questionFlags.allSatisfy { $0.status == LocalQuestionFlag.open })
    }

    // MARK: - A flag changing as it goes

    @Test("An open sheet keeps its flag out of a flush, and closing it sends the flag as it then is")
    func aSheetHoldsItsFlag() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.questionFlags.save(question: subject.id, kind: .statement, note: "first words", failedTest: nil)
        let id = app.questionFlags[0].clientID

        // The sheet reopens it, then the person switches apps to copy the input and comes back.
        app.holdFlag(id)
        app.becameActive()
        await app.flushFlags()
        try await Task.sleep(for: .milliseconds(100))  // quiet: a flush doesn't send what the person may be changing
        #expect(stub.posts.isEmpty, "a flush doesn't send what the person may be changing")
        #expect(app.flagSheetStage(of: subject, reopening: id) == .editing)

        // Send: what goes is what they sent, and it goes without waiting for a trigger.
        #expect(app.flag(subject, kind: .statement, note: "first words, and the detail that matters", replacing: id, inRoom: true))
        try await eventually { app.flagState(of: subject) == .open }
        #expect(stub.notes == ["first words, and the detail that matters"])
        app.flagSending.loop?.cancel()
    }

    @Test("Cancel on an open sheet lets the flag go, as it was")
    func cancellingReleasesTheFlag() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.questionFlags.save(question: subject.id, kind: .statement, note: "first words", failedTest: nil)
        let id = app.questionFlags[0].clientID
        app.holdFlag(id)
        await app.flushFlags()
        #expect(stub.posts.isEmpty)
        app.releaseFlag(id)
        try await eventually { app.flagState(of: subject) == .open }
        #expect(stub.notes == ["first words"])
        app.releaseFlag(id)
        #expect(stub.posts.count == 1, "a second close does nothing")
    }

    @Test("A flag on its way can't change: the sheet waits for the reply, and a 200 closes the question to it")
    func nothingChangesDuringAHeldReply() async throws {
        let gate = FlagGate()
        let stub = FlagStub([.init(status: 200, body: #"{"ok":true}"#, hold: gate)])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        #expect(app.flag(subject, kind: .statement, note: "first words", inRoom: true))
        try await eventually { stub.posts.count == 1 && app.flagOnTheWire != nil }
        let id = app.questionFlags[0].clientID

        // "Not sent" reopens it while the request is out.
        #expect(app.flagSheetStage(of: subject, reopening: id) == .sending)
        #expect(!app.flag(subject, kind: .statement, note: "first words, and the detail that matters", replacing: id, inRoom: true), "stored nothing")
        #expect(app.questionFlags[0].note == "first words")

        gate.open()
        try await eventually { app.flagState(of: subject) == .open }
        #expect(app.flagOnTheWire == nil)
        #expect(stub.notes == ["first words"], "one request, with the words it set out with")

        // The sheet stays up and says so. A late Send can't turn it back into a flag that looks unsent.
        #expect(app.flagSheetStage(of: subject, reopening: id) == .alreadyThere)
        #expect(!app.flag(subject, kind: .statement, note: "the detail that matters", replacing: id, inRoom: true))
        #expect(app.flagState(of: subject).buttonTitle == "Flagged")
        try await Task.sleep(for: .milliseconds(100))  // quiet: nothing more happens
        #expect(stub.posts.count == 1)
    }

    @Test("A failed reply opens the flag up again, and what's changed then goes under the same id")
    func aFailedReplyLetsItChange() async throws {
        let gate = FlagGate()
        let stub = FlagStub([.init(status: 503, body: "", hold: gate), ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.flag(subject, kind: .statement, note: "first words", inRoom: true)
        try await eventually { app.flagOnTheWire != nil }
        let id = app.questionFlags[0].clientID
        app.holdFlag(id)
        #expect(app.flagSheetStage(of: subject, reopening: id) == .sending)
        gate.open()
        try await eventually { app.flagOnTheWire == nil && !app.isSendingFlags }
        #expect(stub.posts.count == 1, "held by the sheet, so nothing goes round again yet")
        #expect(app.flagSheetStage(of: subject, reopening: id) == .editing)

        #expect(app.flag(subject, kind: .statement, note: "first words, and more", replacing: id, inRoom: true))
        try await eventually { app.flagState(of: subject) == .open }
        #expect(stub.notes == ["first words", "first words, and more"])
        #expect(stub.clientIDs.allSatisfy { $0 == id })
        app.flagSending.loop?.cancel()
    }

    @Test("Words changed after a flag went can only be discarded: Send is gone and nothing goes out again")
    func wordsChangedAfterItWentCantBeSent() async throws {
        let gate = FlagGate()
        let stub = FlagStub([.init(status: 200, body: #"{"ok":true}"#, hold: gate)])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        #expect(app.flag(subject, kind: .statement, note: "first words", inRoom: true))
        try await eventually { stub.posts.count == 1 && app.flagOnTheWire != nil }
        let id = app.questionFlags[0].clientID
        // The sheet can't do this. The gap before it holds the flag is what's left.
        app.questionFlags.save(question: subject.id, kind: .statement, note: "first words, and the detail", failedTest: nil, replacing: id)
        gate.open()
        try await eventually { app.flagOnTheWire == nil && !app.isSendingFlags }
        #expect(app.questionFlags[0].changedAfterItWent)

        #expect(app.flagSheetStage(of: subject, reopening: id) == .keptHere)
        #expect(!app.flag(subject, kind: .statement, note: "first words, and the detail", replacing: id, inRoom: true), "stored nothing")
        #expect(app.questionFlags[0].note == "first words, and the detail")
        try await Task.sleep(for: .milliseconds(100))  // quiet: the server has it, and another 200 would delete the words
        #expect(stub.posts.count == 1, "the server has it, and another 200 would delete the words")

        app.discardFlag(id)
        #expect(app.questionFlags.isEmpty)
    }

    @Test("A flag another Mac sent, arriving behind a new flag's sheet, stops Send: it would add nothing")
    func anotherMacsFlagArrivesBehindTheSheet() async throws {
        let stub = FlagStub([ok])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        #expect(app.flagSheetStage(of: subject, reopening: nil) == .editing)
        app.questionFlags.merge([CommunityClient.FlagState(clientID: "11111111-1111-4111-8111-111111111111", questionID: subject.id, status: "open", updatedAt: Self.now)])
        #expect(app.flagSheetStage(of: subject, reopening: nil) == .alreadyThere)
        #expect(!app.flag(subject, kind: .statement, note: "my words", inRoom: true))
        #expect(app.questionFlags.count == 1)
        try await Task.sleep(for: .milliseconds(100))  // quiet: nothing more happens
        #expect(stub.posts.isEmpty)
    }

    @Test("Retry-After that isn't whole seconds is no value: the flag is kept and nothing traps", arguments: ["inf", "-inf", "nan", "1e30", "-5", "3.5", "soon"])
    func strangeRetryAfter(_ header: String) async throws {
        let stub = FlagStub([.init(status: 429, body: #"{"error":{"code":"rate_limited","message":"Later."}}"#, headers: ["Retry-After": header])])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        #expect(app.questionFlags[0].isUnsent && app.questionFlags[0].note == "It says one-based.")
        #expect(app.flagSending.waitUntil == nil)
        app.flagSending.loop?.cancel()
    }

    @Test("A huge Retry-After waits as long as the longest the app allows, not longer")
    func hugeRetryAfter() async throws {
        let stub = FlagStub([.init(status: 429, body: #"{"error":{"code":"rate_limited","message":"Later."}}"#, headers: ["Retry-After": "99999999"])])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        try await flagAndWait(app)
        let wait = try #require(app.flagSending.waitUntil).timeIntervalSinceNow
        #expect(wait > 0 && wait <= TimeInterval(FlagOutcome.longestWait))
        app.flagSending.loop?.cancel()
    }

    @Test("/me reports what came of a flag, and signing in again doesn't send anything by itself")
    func whatMeSays() async throws {
        let id = "11111111-1111-4111-8111-111111111111"
        let me = FlagStub.Reply(status: 200, body: """
            {"since":"2016-09-13","canPost":true,"reason":null,"posts":[],"flags":[{"client_id":"\(id)","question_id":"two-sum","status":"fixed","updated_at":"\(Self.now)"}]}
            """)
        let stub = FlagStub([me])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.questionFlags = [
            LocalQuestionFlag(clientID: id, questionID: "two-sum", kind: "statement", status: LocalQuestionFlag.open),
            LocalQuestionFlag(questionID: "lru-cache", kind: "other", note: "Still here."),
        ]
        await app.refreshAccount()
        #expect(app.flagState(of: subject) == .fixed)
        #expect(app.flagState(of: subject).line?.contains("corrected") == true)
        #expect(app.flagState(of: subject).buttonTitle == "Flag")
        #expect(stub.posts.isEmpty, "only the hooks send: not refreshing the account")
        #expect(app.questionFlags.first { $0.questionID == "lru-cache" }?.note == "Still here.")
    }

    @Test("A 401 from /me signs out and keeps every flag")
    func meSignsOut() async throws {
        let stub = FlagStub([.init(status: 401, body: #"{"error":"Sign in again."}"#)])
        let temp = TemporaryDirectory()
        let app = signedInApp(stub, root: temp.url)
        app.questionFlags = [LocalQuestionFlag(questionID: "two-sum", kind: "other", note: "Still here.")]
        await app.refreshAccount()
        #expect(app.account == nil)
        #expect(app.questionFlags[0].note == "Still here.")
    }

    /// Now, as the contract writes a time.
    private static var now: String {
        let formatter = DateFormatter()
        formatter.locale = Locale(identifier: "en_US_POSIX")
        formatter.timeZone = TimeZone(identifier: "UTC")
        formatter.dateFormat = "yyyy-MM-dd HH:mm:ss"
        return formatter.string(from: Date())
    }
}

/// A stub API behind `URLProtocol`. Each has its own host, so tests in parallel never meet.
final class FlagStub: Sendable {
    struct Reply: Sendable {
        var status: Int
        var body: String
        var headers: [String: String] = [:]
        /// The reply waits for this, so a test can act while the request is out.
        var hold: FlagGate?
    }

    let host = "flag-stub-\(UUID().uuidString.lowercased()).test"
    private let replies: [Reply]
    private let seen = Mutex<[URLRequest]>([])
    private let bodies = Mutex<[[String: String]]>([])
    private static let stubs = Mutex<[String: FlagStub]>([:])

    /// Replies in order; the last one repeats.
    init(_ replies: [Reply]) {
        self.replies = replies
        Self.stubs.withLock { $0[host] = self }
    }

    var base: String { "https://\(host)" }
    var posts: [URLRequest] { seen.withLock { $0 }.filter { $0.httpMethod == "POST" } }
    /// What each POST said, in order.
    var notes: [String] { bodies.withLock { $0.compactMap { $0["note"] } } }
    var clientIDs: [String] { bodies.withLock { $0.compactMap { $0["client_id"] } } }

    static func stub(for host: String?) -> FlagStub? { host.flatMap { host in stubs.withLock { $0[host] } } }

    func reply(to request: URLRequest) -> Reply {
        if request.httpMethod == "POST", let object = (try? JSONSerialization.jsonObject(with: Self.body(of: request))) as? [String: Any] {
            bodies.withLock { $0.append(object.compactMapValues { $0 as? String }) }
        }
        let index = seen.withLock { list in
            list.append(request)
            return list.count - 1
        }
        return replies[min(index, replies.count - 1)]
    }

    /// URLSession hands a protocol the body as a stream, not as `httpBody`.
    private static func body(of request: URLRequest) -> Data {
        if let body = request.httpBody { return body }
        guard let stream = request.httpBodyStream else { return Data() }
        var data = Data()
        var buffer = [UInt8](repeating: 0, count: 4096)
        stream.open()
        defer { stream.close() }
        while stream.hasBytesAvailable {
            let count = stream.read(&buffer, maxLength: buffer.count)
            if count <= 0 { break }
            data.append(buffer, count: count)
        }
        return data
    }

    static let session: URLSession = {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [FlagStubProtocol.self]
        return URLSession(configuration: configuration)
    }()
}

/// Holds a stub's reply until the test says.
final class FlagGate: Sendable {
    private let state = Mutex<(isOpen: Bool, waiting: [@Sendable () -> Void])>((false, []))

    func whenOpen(_ action: @escaping @Sendable () -> Void) {
        let now = state.withLock { state -> Bool in
            if !state.isOpen { state.waiting.append(action) }
            return state.isOpen
        }
        if now { action() }
    }

    func open() {
        let waiting = state.withLock { state -> [@Sendable () -> Void] in
            state.isOpen = true
            defer { state.waiting = [] }
            return state.waiting
        }
        for action in waiting { action() }
    }
}

final class FlagStubProtocol: URLProtocol, @unchecked Sendable {
    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
    override func stopLoading() {}

    override func startLoading() {
        guard let url = request.url, let stub = FlagStub.stub(for: url.host()) else {
            client?.urlProtocol(self, didFailWithError: URLError(.notConnectedToInternet))
            return
        }
        let reply = stub.reply(to: request)
        let answer: @Sendable () -> Void = { [self] in
            let response = HTTPURLResponse(url: url, statusCode: reply.status, httpVersion: "HTTP/2", headerFields: reply.headers)!
            client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
            client?.urlProtocol(self, didLoad: Data(reply.body.utf8))
            client?.urlProtocolDidFinishLoading(self)
        }
        if let gate = reply.hold { gate.whenOpen(answer) } else { answer() }
    }
}
