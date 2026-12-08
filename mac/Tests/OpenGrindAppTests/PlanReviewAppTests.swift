import Foundation
import OpenGrindCore
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// A plan server stand-in that answers every request with one status and body, for the refusals (401, 403) the gated one can't send.
final class StatusPlanServer: @unchecked Sendable {
    private static let servers = Mutex<[String: StatusPlanServer]>([:])
    let host = "status-\(UUID().uuidString.lowercased()).test"
    let status: Int
    let body: String

    init(status: Int, body: String) {
        self.status = status
        self.body = body
        Self.servers.withLock { $0[host] = self }
    }

    var base: URL { URL(string: "https://\(host)")! }

    func session() -> URLSession {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StatusProtocol.self]
        return URLSession(configuration: configuration)
    }

    final class StatusProtocol: URLProtocol, @unchecked Sendable {
        override class func canInit(with request: URLRequest) -> Bool { true }
        override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
        override func startLoading() {
            guard let url = request.url, let server = StatusPlanServer.servers.withLock({ $0[url.host() ?? ""] }) else {
                client?.urlProtocol(self, didFailWithError: URLError(.cannotFindHost))
                return
            }
            let response = HTTPURLResponse(url: url, statusCode: server.status, httpVersion: "HTTP/1.1", headerFields: ["content-type": "application/json"])!
            client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
            client?.urlProtocol(self, didLoad: Data(server.body.utf8))
            client?.urlProtocolDidFinishLoading(self)
        }
        override func stopLoading() {}
    }
}

/// The review of PRs 188 and 189: a refusal at Start is a blocked card with its fix, an unknown plan sells nothing, the account
/// can't change under a plan session, and onboarding's sign-in waits for onboarding to go.
@MainActor
@Suite("Plan review fixes", .serialized)
struct PlanReviewAppTests {
    /// A real (not demo) app with a playable question on disk, signed in, on the plan, whose server answers `status` and `body`.
    private func setup(_ temp: TemporaryDirectory, status: Int, body: String) throws -> (AppModel, SetupModel) {
        let folder = temp.url.appending(path: "built", directoryHint: .isDirectory)
        try AppFixtures.writeQuestion(id: "add-up", title: "Add Up", to: folder)
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)", "--catalog-dir=\(folder.path)"]))
        app.catalogSession = OfflineURLProtocol.session
        app.stopWatchingNetwork()
        let server = StatusPlanServer(status: status, body: body)
        app.planBaseOverride = server.base
        app.communitySession = server.session()
        app.account = CommunityClient.Account(session: "s", login: "ada-gh", since: "2026-01-01", canPost: true)
        let entry = CatalogEntry(id: "add-up", title: "Add Up", difficulty: .easy, topics: [], modes: [.practice, .interview])
        let model = SetupModel(app: app, entry: entry, isRandom: false)
        model.kind = .interview
        model.mode = .text
        return (app, model)
    }

    @Test(arguments: [
        (401, "unauthorized", PlanFailure.unauthorized), (403, "forbidden", .forbidden), (402, "no_plan", .noPlan),
    ])
    func aRefusalAtStartIsABlockedCardWithItsFix(status: Int, code: String, failure: PlanFailure) async throws {
        let temp = TemporaryDirectory()
        let (app, model) = try setup(temp, status: status, body: #"{"error":{"code":"\#(code)","message":"x"}}"#)
        await model.start()
        #expect(model.stage == .blocked(.plan(failure)), "not a bare failure with only Try again")
        #expect(PlanFailureFix.fix(for: failure) != nil, "the card offers the way on")
        #expect(app.planSheet == nil)
        _ = temp
    }

    @Test func aUsedUpPlanAtStartIsSaidInSetupNotInASheetOverIt() async throws {
        let temp = TemporaryDirectory()
        let used = #"{"status":"active","used":100,"resets":"2099-12-17T09:30:00Z"}"#
        let (app, model) = try setup(temp, status: 200, body: used)
        await model.start()
        #expect(model.stage == .blocked(.plan(.usedUp)))
        #expect(app.planSheet == nil, "Setup's own card has the choices")
        #expect(app.settings.models.usePlan == true, "the session's start wrote the undecided side down")
        _ = temp
    }

    // MARK: Nothing known

    @Test func aPlanNotYetKnownSellsNothing() {
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: nil) == .unknown)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: nil, checking: true) == .checking)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: nil, failure: .offline("x")) == .unknown)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: .empty) == .buy, "only a plan seen as none is offered for sale")
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .active, used: 10), failure: .forbidden) == .refused)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .active, used: 10), failure: .unauthorized) == .signInAgain)
        #expect(PlanStartCheck.evaluate(signedIn: false, plan: nil) == .signIn)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .active, used: 10), failure: .updateRequired) == .updateRequired)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: nil, failure: .updateRequired) == .updateRequired)
    }

    @Test func setupsRowForAPlanNotYetKnownIsCouldntCheck() {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(TemporaryDirectory().url.path)"]))
        app.planBaseOverride = URL(string: "https://plan.example.invalid")
        app.account = CommunityClient.Account(session: "s", login: "ada-gh", since: "2026-01-01", canPost: true)
        app.notePlanFailure(.offline("x"))
        let item = app.sessionReadiness(kind: .interview, mode: .text).item("plan")
        #expect(item?.fix == .planUnknown(checking: false))
        #expect(item?.title == PlanWords.couldntCheckTitle)
        app.notePlanFailure(.forbidden)
        #expect(app.sessionReadiness(kind: .interview, mode: .text).item("plan")?.fix == .planRefused)
        app.notePlanFailure(.updateRequired)
        let update = app.sessionReadiness(kind: .interview, mode: .text).item("plan")
        #expect(update?.fix == .planUpdateRequired, "too old is its own state, not a check that could be tried again")
        #expect(update?.title == PlanWords.updateRequiredTitle)
    }

    // MARK: The account under a plan session

    @Test func aSessionsPlanAccessSendsNoTokenOnceTheAccountChanges() {
        let session = PlanSession("tok-a", account: "acct-a")
        let access = PlanAccess(planBase: URL(string: "https://plan.example.invalid")!, session: session)
        #expect(access.session == "tok-a")
        session.set("tok-a2", account: "acct-a")
        #expect(access.session == "tok-a2", "a fresh sign-in as the same account reaches a running session")
        session.set("tok-b", account: "acct-b")
        #expect(access.session == "", "another account's token is never sent for this session")
        #expect(access.client.session == "")
    }

    @Test func signOutIsHeldWhileAPlanSessionRuns() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.planBaseOverride = URL(string: "https://plan.example.invalid")
        app.account = CommunityClient.Account(session: "s", login: "ada-gh", since: "2026-01-01", canPost: true)
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text)
        let roles = PlanRoles(
            talker: PlanRoleModel(format: .claude, model: "claude-haiku-5-5", effort: nil),
            thinker: PlanRoleModel(format: .claude, model: "claude-sonnet-5-5", effort: "medium"),
            report: PlanRoleModel(format: .claude, model: "claude-opus-5-5", effort: "high"),
            teacher: PlanRoleModel(format: .claude, model: "claude-sonnet-5-5", effort: "low"))
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings().applying(roles),
            services: SessionServices(models: .provided(DemoInterview.models(for: dossier, language: .python)), store: store,
                                      baseEngineSettings: DemoInterview.engineSettings))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true, store: store)
        room.codeReadTimeout = hangLimit
        app.enterRoom(room)
        defer { room.close() }
        #expect(app.isPlanSessionRunning)
        #expect(!app.signOut(), "held, as a switch to another account is")
        #expect(app.account != nil)
        _ = temp
    }

    // MARK: Onboarding

    @Test func onboardingsSignInWaitsForOnboardingToGo() {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(TemporaryDirectory().url.path)"]))
        app.signInAfterOnboarding = true
        #expect(!app.isSignInPresented)
        app.onboardingDismissed()
        #expect(app.isSignInPresented)
        #expect(!app.signInAfterOnboarding)
    }

    // MARK: Fixes

    @Test func aFixLeadsUnlessAMomentIsEnough() {
        func text(_ detail: String, _ kind: ModelFailureKind) -> ModelFailureText {
            ModelFailureText(ModelFailure(purpose: .talker, kind: kind, providerName: "plan-talker", model: "m", detail: detail))
        }
        #expect(!text("HTTP 402 used_up: x", .outOfCredit).retryLeads, "See options leads")
        #expect(!text("HTTP 401 unauthorized: x", .keyRejected).retryLeads, "Sign in again leads")
        #expect(text("HTTP 503 unavailable: x", .temporary).retryLeads)
        let calm = text("HTTP 429 rate_limited: x", .temporary)
        #expect(calm.isCalm && calm.title == "The report is still being written" && calm.retryTitle == "Try again in a moment")
        #expect(text("HTTP 429 daily_limit: x", .outOfCredit).symbol == "clock")
        #expect(text("HTTP 402 used_up: x", .outOfCredit).title == PlanWords.monthUsedUpTitle, "the headline is the cause")
    }

    @Test func aFailureOfYourOwnKeyOffersThePlanAsAButton() {
        let refused = ModelFailure(purpose: .talker, kind: .keyRejected, providerName: "anthropic-talker", model: "m", detail: "HTTP 401: bad")
        #expect(UsePlanInsteadButton.shows(for: refused, offersPlan: true, usesPlan: false))
        #expect(!UsePlanInsteadButton.shows(for: refused, offersPlan: false, usesPlan: false))
        let custom = ModelFailure(purpose: .talker, kind: .keyRejected, providerName: "custom-talker", model: "m", detail: "HTTP 401: bad")
        #expect(!UsePlanInsteadButton.shows(for: custom, offersPlan: true, usesPlan: false), "the plan isn't a fix for a server you run")
        let busy = ModelFailure(purpose: .talker, kind: .temporary, providerName: "anthropic-talker", model: "m", detail: "HTTP 529: busy")
        #expect(!UsePlanInsteadButton.shows(for: busy, offersPlan: true, usesPlan: false))
    }

    // MARK: Follow-ups to the review

    private func token(id: String, _ tag: String) -> String {
        let payload = Data(#"{"u":"\#(id)"}"#.utf8).base64EncodedString()
            .replacingOccurrences(of: "+", with: "-").replacingOccurrences(of: "/", with: "_").replacingOccurrences(of: "=", with: "")
        return "\(payload).\(tag)"
    }

    private func account(_ session: String) -> CommunityClient.Account {
        CommunityClient.Account(session: session, login: "ada", since: "2026-01-01", canPost: true)
    }

    @Test func anAbandonedCheckoutLeavesAKeyUserUndecided() async throws {
        let temp = TemporaryDirectory()
        let (app, _) = try setup(temp, status: 200, body: #"{"page":"https://pay.example/c/1"}"#)
        try app.keys.setKey("sk-test", for: .anthropic)
        app.keyController(.anthropic).refresh()
        var opened: [URL] = []
        app.openPlanURL = { opened.append($0) }
        #expect(app.settings.models.usePlan == nil && !app.usesPlan, "keys that work, nothing chosen")
        await app.buyPlan()
        await app.buyPack()
        #expect(opened.count == 2, "the pages opened")
        #expect(app.settings.models.usePlan == nil, "nothing was bought, so nothing was decided")
        #expect(!app.usesPlan)
        _ = temp
    }

    @Test func aTemporaryPlanFailureOffersTheOwnKeyBesideRetry() {
        for failure in [PlanFailure.unavailable, .rateLimited, .offline("x"), .other(status: 503, message: "x")] {
            #expect(PlanFailureFix.isTemporary(failure), "\(failure)")
        }
        for failure in [PlanFailure.unauthorized, .usedUp, .noPlan, .updateRequired, .forbidden, .dailyLimit] {
            #expect(!PlanFailureFix.isTemporary(failure), "\(failure) has its own fix")
        }
    }

    @Test func rolesThisVersionCantReadBlockTheCardAndOwnKeyClearsIt() async throws {
        let temp = TemporaryDirectory()
        let unreadable = #"{"status":"active","used":20,"resets":"2099-12-17T09:30:00Z","roles":{"thinker":{"format":"responses","model":"x","effort":null}}}"#
        let (app, model) = try setup(temp, status: 200, body: unreadable)
        app.choosePlan(true)
        await model.start()
        #expect(model.stage == .blocked(.plan(.updateRequired)))
        #expect(app.planFailure == .updateRequired, "the plan's card is told too, not left on what it saw before")
        let before = app.sessionReadiness(kind: .interview, mode: .text)
        try app.keys.setKey("sk-test", for: .anthropic)
        app.keyController(.anthropic).refresh()
        app.useOwnKey()
        let after = app.sessionReadiness(kind: .interview, mode: .text)
        await model.readinessChanged(from: before, to: after)
        #expect(model.stage != .blocked(.plan(.updateRequired)), "back to the choices, where Start lights up")
        _ = temp
    }

    @Test func theSameAccountSigningInAgainDuringTheCheckStillStarts() async throws {
        let temp = TemporaryDirectory()
        let gate = DispatchSemaphore(value: 0)
        let server = GatedPlanServer { _, _ in (PlanStaleReplyTests.plan(used: 10), gate) }
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.planBaseOverride = server.base
        app.communitySession = server.session()
        app.account = account(token(id: "42", "first"))
        let roles = Task { () -> Error? in
            do { _ = try await app.planRolesForSession(); return nil } catch { return error }
        }
        try await eventually("the request reached the server") { server.requestCount >= 1 }
        #expect(server.requestCount == 1)
        app.account = account(token(id: "42", "second"))  // the same person, a new token
        gate.signal()
        #expect(await roles.value == nil, "not 'someone else'")
        _ = temp
    }

    @Test func anotherAccountSigningInDuringTheCheckIsStillSomeoneElse() async throws {
        let temp = TemporaryDirectory()
        let gate = DispatchSemaphore(value: 0)
        let server = GatedPlanServer { _, _ in (PlanStaleReplyTests.plan(used: 10), gate) }
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.planBaseOverride = server.base
        app.communitySession = server.session()
        app.account = account(token(id: "42", "first"))
        let roles = Task { () -> Error? in
            do { _ = try await app.planRolesForSession(); return nil } catch { return error }
        }
        try await eventually("the request reached the server") { server.requestCount >= 1 }
        app.account = account(token(id: "43", "first"))
        gate.signal()
        #expect(await roles.value as? PlanSessionError == .accountChanged)
        _ = temp
    }
}
