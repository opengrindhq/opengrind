import Foundation
import OpenGrindCore
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// A plan server whose replies can be held back, so a test decides which one lands last.
final class GatedPlanServer: @unchecked Sendable {
    private static let servers = Mutex<[String: GatedPlanServer]>([:])
    let host = "gated-\(UUID().uuidString.lowercased()).test"
    /// Answers request number `index` (from 0) with a plan body; a gate holds the reply until it is signalled.
    private let answer: @Sendable (Int, String) -> (body: String, gate: DispatchSemaphore?)
    private let seen = Mutex<[String]>([])

    init(_ answer: @escaping @Sendable (Int, String) -> (body: String, gate: DispatchSemaphore?)) {
        self.answer = answer
        Self.servers.withLock { $0[host] = self }
    }

    var base: URL { URL(string: "https://\(host)")! }
    var requestCount: Int { seen.withLock { $0.count } }

    func session() -> URLSession {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [GatedProtocol.self]
        return URLSession(configuration: configuration)
    }

    fileprivate func next(_ token: String) -> (body: String, gate: DispatchSemaphore?) {
        let index = seen.withLock { list -> Int in list.append(token); return list.count - 1 }
        return answer(index, token)
    }

    fileprivate static func server(_ host: String) -> GatedPlanServer? { servers.withLock { $0[host] } }

    final class GatedProtocol: URLProtocol, @unchecked Sendable {
        override class func canInit(with request: URLRequest) -> Bool { true }
        override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
        override func startLoading() {
            guard let url = request.url, let server = GatedPlanServer.server(url.host() ?? "") else {
                client?.urlProtocol(self, didFailWithError: URLError(.cannotFindHost))
                return
            }
            let token = request.value(forHTTPHeaderField: "Authorization") ?? ""
            let reply = server.next(token)
            // A thread of its own: with every core busy, the shared queue can keep a reply past the request's 30 s limit.
            Thread.detachNewThread {
                reply.gate?.wait()
                let response = HTTPURLResponse(url: url, statusCode: 200, httpVersion: "HTTP/1.1", headerFields: ["content-type": "application/json"])!
                self.client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
                self.client?.urlProtocol(self, didLoad: Data(reply.body.utf8))
                self.client?.urlProtocolDidFinishLoading(self)
            }
        }
        override func stopLoading() {}
    }
}

/// A late plan reply must never write another account's plan, or an older answer over a newer one, into memory and onto disk (the
/// review of 17 Nov).
@MainActor
@Suite("Plan: stale replies", .serialized)
struct PlanStaleReplyTests {
    nonisolated static func plan(used: Int) -> String {
        #"{"status":"active","used":\#(used),"resets":"2099-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},"thinker":{"format":"claude","model":"claude-sonnet-5-5","effort":"medium"},"report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},"teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}}}"#
    }

    private func app(_ temp: TemporaryDirectory, _ server: GatedPlanServer) -> AppModel {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.planBaseOverride = server.base
        app.communitySession = server.session()
        return app
    }

    private func account(_ session: String, logins: [CommunityClient.Login] = [.github]) -> CommunityClient.Account {
        CommunityClient.Account(session: session, login: "ada", since: "2026-01-01", canPost: true, logins: logins)
    }

    /// Waits until `count` requests have reached the server. False only when the wait looked hung: a test then fails on it.
    private func requestsReach(_ server: GatedPlanServer, _ count: Int) async -> Bool {
        (try? await eventually("\(count) requests at the server") { server.requestCount >= count }) != nil
    }

    @Test func aReplyThatLandsAfterASignOutIsDropped() async {
        let temp = TemporaryDirectory()
        let gate = DispatchSemaphore(value: 0)
        let server = GatedPlanServer { _, _ in (Self.plan(used: 90), gate) }
        let app = app(temp, server)
        app.account = account("token-a")
        let refresh = Task { await app.refreshPlan() }
        #expect(await requestsReach(server, 1), "the held request arrived")
        app.signOut()
        gate.signal()
        await refresh.value
        #expect(app.plan == nil, "another person could sign in next; this plan was never theirs")
        #expect(app.planCache.load() == nil)
        _ = temp
    }

    @Test func theOlderOfTwoRefreshesCannotLandLast() async {
        let temp = TemporaryDirectory()
        let gate = DispatchSemaphore(value: 0)
        let server = GatedPlanServer { index, _ in index == 0 ? (Self.plan(used: 10), gate) : (Self.plan(used: 50), nil) }
        let app = app(temp, server)
        app.account = account("token-a")
        let older = Task { await app.refreshPlan() }
        #expect(await requestsReach(server, 1), "the held request arrived")
        await app.refreshPlan()  // the newer one answers at once
        #expect(app.plan?.used == 50)
        gate.signal()
        await older.value
        #expect(app.plan?.used == 50, "the older answer arrived last and was dropped")
        #expect(app.planCache.load()?.used == 50)
        _ = temp
    }

    @Test func aReplyForOneAccountNeverOverwritesTheNextAccountsPlan() async {
        let temp = TemporaryDirectory()
        let gate = DispatchSemaphore(value: 0)
        // Account A's request is held; B's is answered at once, and says something else.
        let server = GatedPlanServer { _, token in token.hasSuffix("token-a") ? (Self.plan(used: 90), gate) : (Self.plan(used: 5), nil) }
        let app = app(temp, server)
        app.account = account("token-a")
        let a = Task { await app.refreshPlan() }
        #expect(await requestsReach(server, 1), "the held request arrived")
        app.signOut()
        app.account = account("token-b")
        await app.refreshPlan()
        gate.signal()
        await a.value
        #expect(app.plan?.used == 5)
        #expect(app.planCache.load()?.used == 5)
        _ = temp
    }

    @Test func sessionRolesAskedForByOneAccountAreNotRunByAnother() async throws {
        let temp = TemporaryDirectory()
        let gate = DispatchSemaphore(value: 0)
        let server = GatedPlanServer { _, _ in (Self.plan(used: 90), gate) }
        let app = app(temp, server)
        app.account = account("token-a")
        let roles = Task { () -> Error? in
            do { _ = try await app.planRolesForSession(); return nil } catch { return error }
        }
        #expect(await requestsReach(server, 1), "the held request arrived")
        app.signOut()
        app.account = account("token-b")
        gate.signal()
        let error = await roles.value
        #expect(error as? PlanSessionError == .accountChanged, "not a network failure, and not any other refusal")
        #expect(app.plan == nil, "nothing of A's answer was kept for B")
        #expect(app.planCache.load() == nil)
        _ = temp
    }

    @Test func aSignInThatIsNotALinkForgetsThePlanLastSeen() {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.plan(used: 1), nil) }
        let app = app(temp, server)
        app.account = account("token-a")
        app.plan = PlanState(status: .active, used: 77, resets: "2099-12-17T09:30:00Z")
        app.planCache.save(app.plan!)
        // Added a login to this account: the plan is the same one.
        app.finishSignIn(account("token-a2", logins: [.github, .google]), sameAccount: true)
        #expect(app.plan?.used == 77)
        // Signed in again with a login that may belong to someone else.
        app.finishSignIn(account("token-c"))
        #expect(app.plan == nil)
        #expect(app.planCache.load() == nil)
        _ = temp
    }

    @Test func aGoogleEmailIsNeverOfferedAsTheNameOnAPost() {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.plan(used: 1), nil) }
        let app = app(temp, server)
        let linked = CommunityClient.Account(
            session: "s", login: "ada@example.com", since: "2026-01-01", canPost: true, logins: [.github, .google], githubName: nil,
            googleEmail: "ada@example.com")
        // Signed in, then relaunched: what the Keychain gives back.
        try? app.accountStore.save(linked)
        app.progress.draft = ShareDraft()
        app.signedIn(app.accountStore.load()!)
        #expect(app.progress.draft?.shownName == "")
        app.startBlankDraft()
        #expect(app.progress.draft?.shownName == "")
        #expect(app.account?.githubName == nil)
        _ = temp
    }

    // MARK: - The plan controls are never left disabled

    private func busyAfter(firstIsRoles: Bool, releaseFirstFirst: Bool) async {
        let temp = TemporaryDirectory()
        let gateA = DispatchSemaphore(value: 0), gateB = DispatchSemaphore(value: 0)
        let server = GatedPlanServer { index, _ in (Self.plan(used: 10 + index), index == 0 ? gateA : gateB) }
        let app = app(temp, server)
        app.account = account("token-a")
        let first = Task { () -> Void in
            if firstIsRoles { _ = try? await app.planRolesForSession() } else { await app.refreshPlan() }
        }
        #expect(await requestsReach(server, 1), "the first request arrived")
        let second = Task { () -> Void in
            if firstIsRoles { await app.refreshPlan() } else { _ = try? await app.planRolesForSession() }
        }
        #expect(await requestsReach(server, 2), "the second request arrived")
        #expect(app.isPlanBusy)
        if releaseFirstFirst { gateA.signal(); await first.value; gateB.signal(); await second.value }
        else { gateB.signal(); await second.value; gateA.signal(); await first.value }
        #expect(!app.isPlanBusy, "every request is over, in whatever order, so the controls are back")
        #expect(app.planInFlight == 0)
        _ = temp
    }

    @Test func aRefreshThenARolesCheckLeaveNothingBusyWhicheverEndsFirst() async {
        await busyAfter(firstIsRoles: false, releaseFirstFirst: true)
        await busyAfter(firstIsRoles: false, releaseFirstFirst: false)
    }

    @Test func aRolesCheckThenARefreshLeaveNothingBusyWhicheverEndsFirst() async {
        await busyAfter(firstIsRoles: true, releaseFirstFirst: true)
        await busyAfter(firstIsRoles: true, releaseFirstFirst: false)
    }

    // MARK: - Signing in again must be the same account

    /// A session token as the API makes one: `base64url(JSON claims).signature`.
    static func token(account id: Int) -> String {
        let claims = try! JSONSerialization.data(withJSONObject: ["u": id, "exp": 1_900_000_000_000])
        let payload = claims.base64EncodedString().replacingOccurrences(of: "+", with: "-").replacingOccurrences(of: "/", with: "_")
            .replacingOccurrences(of: "=", with: "")
        return payload + ".sig"
    }

    @Test func theAccountIdIsReadFromTheSessionToken() {
        #expect(CommunityClient.Account.accountID(inSession: Self.token(account: 42)) == "42")
        #expect(CommunityClient.Account.accountID(inSession: "not-a-token") == nil)
        #expect(CommunityClient.Account.accountID(inSession: "") == nil)
        #expect(CommunityClient.Account.accountID(inSession: "e30.sig") == nil, "claims with no u")
    }

    @Test func signingInAgainAsTheSameAccountTakesTheNewSessionAndKeepsThePlan() {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.plan(used: 1), nil) }
        let app = app(temp, server)
        app.account = account(Self.token(account: 7))
        app.plan = PlanState(status: .active, used: 77, resets: "2099-12-17T09:30:00Z")
        let fresh = account(Self.token(account: 7) + "2")  // another token, the same account id
        #expect(app.completeSignIn(fresh, linkedTo: nil, again: true))
        #expect(app.account?.session == fresh.session)
        #expect(app.planSession.current == fresh.session, "plan clients pick the new token up")
        #expect(app.pendingAccountSwitch == nil)
        #expect(app.plan?.used == 77)
        _ = temp
    }

    @Test func signingInAgainAsAnotherAccountChangesNothingUntilTheyChoose() {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.plan(used: 1), nil) }
        let app = app(temp, server)
        let mine = account(Self.token(account: 7))
        app.account = mine
        app.plan = PlanState(status: .active, used: 77, resets: "2099-12-17T09:30:00Z")
        app.planCache.save(app.plan!)
        let other = account(Self.token(account: 8))
        let applied = app.completeSignIn(other, linkedTo: nil, again: true)
        #expect(!applied)
        #expect(app.pendingAccountSwitch == other)
        #expect(app.account == mine, "still the old account")
        #expect(app.accountStore.load() != other, "not saved")
        #expect(app.planSession.current == mine.session, "no plan call goes out as the other account")
        #expect(app.plan?.used == 77)
        #expect(app.planCache.load()?.used == 77)
        app.keepCurrentAccount()
        #expect(app.pendingAccountSwitch == nil && app.account == mine)
        _ = temp
    }

    @Test func switchingOnPurposeSignsTheOldAccountOutFirst() {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.plan(used: 1), nil) }
        let app = app(temp, server)
        app.account = account(Self.token(account: 7))
        app.plan = PlanState(status: .active, used: 77, resets: "2099-12-17T09:30:00Z")
        app.planCache.save(app.plan!)
        let other = account(Self.token(account: 8))
        #expect(!app.completeSignIn(other, linkedTo: nil, again: true))
        app.switchToPendingAccount()
        #expect(app.account == other)
        #expect(app.accountStore.load() == other)
        #expect(app.planSession.current == other.session)
        #expect(app.pendingAccountSwitch == nil)
        #expect(app.plan == nil, "the old account's plan is gone")
        #expect(app.planCache.load() == nil)
        _ = temp
    }

    @Test func aTokenWhoseAccountCantBeReadIsNeverTakenAsTheSame() {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.plan(used: 1), nil) }
        let app = app(temp, server)
        app.account = account("opaque-old")
        #expect(!app.completeSignIn(account("opaque-new"), linkedTo: nil, again: true))
        #expect(app.account?.session == "opaque-old")
        _ = temp
    }
}
