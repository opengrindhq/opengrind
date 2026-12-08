import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// What the review of 17 Nov found in the plan's first build, one test each.
@Suite("Plan: review fixes")
struct PlanReviewFixTests {
    private static let usedUp = SeenReply.json(402, #"{"error":{"code":"used_up","message":"Used up."}}"#)
    private static let wrongModel = SeenReply.json(409, #"{"error":{"code":"wrong_model","message":"No."}}"#)

    private func models(_ server: RecordingServer, session: PlanSession = PlanSession("sess-1"), roles: PlanRoles = PlanRoutingTests.roles) throws -> ChatModels {
        let plan = PlanAccess(planBase: server.baseURL, session: session, clientVersion: "mac/1.2.3", urlSession: server.session())
        let keys = APIKeyStore(backend: InMemorySecretBackend([:]), environment: [:])
        return try ChatModelFactory(settings: OpenGrindSettings().applying(roles), keys: keys, transport: server.transport(), plan: plan).makeModels()
    }

    private func drain(_ model: any ChatModel, _ request: ChatRequest) async -> Error? {
        do { for try await _ in model.stream(request) {}; return nil } catch { return error }
    }

    private func planJSON(talker: String, effort: String?) -> String {
        let e = effort.map { "\"\($0)\"" } ?? "null"
        return #"{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":"\#(talker)","effort":\#(e)},"thinker":{"format":"chat","model":"b","effort":null},"report":{"format":"claude","model":"c","effort":null},"teacher":{"format":"claude","model":"d","effort":null}}}"#
    }

    // MARK: 1. A Google email is never the suggested name

    @Test func aLinkedAccountSignedInThroughGoogleKeepsNoGitHubNameAcrossARelaunch() async throws {
        let api = RecordingServer(reply: .json(200, #"{"session":"s","login":"ada@example.com","account":{"since":"2026-01-01","canPost":true,"reason":null,"logins":["github","google"]}}"#))
        let client = CommunityClient(apiBase: api.baseURL, githubClientID: "gh", session: api.session())
        let account = try await client.exchange(googleIDToken: "t")  // no earlier local account
        #expect(account.logins == [.github, .google])
        #expect(account.githubName == nil)

        // Saved, then read back as a relaunch does.
        let relaunched = try JSONDecoder().decode(CommunityClient.Account.self, from: JSONEncoder().encode(account))
        #expect(relaunched == account)
        #expect(relaunched.githubName == nil, "the email must not come back as a name")
        #expect(relaunched.googleEmail == "ada@example.com")
        #expect(relaunched.login == "ada@example.com")

        // Through the Keychain's own store, which is what a relaunch reads.
        let store = InMemoryAccountStore()
        try store.save(account)
        #expect(store.load()?.githubName == nil)
    }

    @Test func onlyARecordWithNoLoginsAtAllMayTakeItsLoginAsTheGitHubName() throws {
        let legacy = #"{"session":"s","login":"ada-gh","since":"2016-09-13","canPost":true}"#
        #expect(try JSONDecoder().decode(CommunityClient.Account.self, from: Data(legacy.utf8)).githubName == "ada-gh")
        let modern = #"{"session":"s","login":"ada@example.com","since":"2026-01-01","canPost":true,"logins":["github","google"],"googleEmail":"ada@example.com"}"#
        #expect(try JSONDecoder().decode(CommunityClient.Account.self, from: Data(modern.utf8)).githubName == nil)
    }

    // MARK: 2. Signing in again reaches a client that already exists

    @Test func aClientBuiltBeforeASignInAgainSendsTheNewToken() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        let session = PlanSession("old-token")
        let built = try models(server, session: session)
        let request = ChatRequest.talker(model: "claude-haiku-5-5", messages: [.user("Hi.")])
        _ = await drain(built.talker, request)
        session.set("new-token")
        _ = await drain(built.talker, request)
        #expect(server.requests.map { $0.header("x-api-key") } == ["old-token", "new-token"])
    }

    // MARK: 6 and 7. Recovering from a wrong model

    @Test func aWrongModelRecoveryRecomputesTheRolesRequestSettings() async throws {
        let server = RecordingServer { request, _ in
            if request.path == "/v1/plan" { return .json(200, self.planJSON(talker: "claude-opus-5-5", effort: "high")) }
            return request.json["model"] as? String == "claude-haiku-5-5" ? Self.wrongModel : Self.usedUp
        }
        let built = try models(server)
        let request = ChatRequest.talker(model: "claude-haiku-5-5", messages: [.user("Hi.")])
        #expect(request.maxTokens == 250 && request.effort == .low)
        _ = await drain(built.talker, request)

        let calls = server.requests.filter { $0.path != "/v1/plan" }
        #expect(calls.count == 2)
        #expect(calls[0].json["max_tokens"] as? Int == 250)
        #expect(calls[1].json["model"] as? String == "claude-opus-5-5")
        // Opus can't turn thinking off: the budget a thinking talker gets, and the plan's effort.
        #expect(calls[1].json["max_tokens"] as? Int == 4_000, "a 250-token budget could be spent thinking; the plan's cap is the most it takes")
        #expect((calls[1].json["output_config"] as? [String: Any])?["effort"] as? String == "high")
    }

    @Test func adjustingFollowsTheRoleAndNeverShrinksARequest() {
        let request = ChatRequest.talker(model: "claude-haiku-5-5", messages: [.user("Hi.")])
        let opus = PlanRoutedModel.adjusting(request, role: .talker, to: PlanRoleModel(format: .claude, model: "claude-opus-5-5", effort: "high"))
        #expect(opus.model == "claude-opus-5-5" && opus.effort == .high && opus.maxTokens == 4_000, "a thinking talker's budget, but never over the plan's cap")
        let haiku = PlanRoutedModel.adjusting(request, role: .teacher, to: PlanRoleModel(format: .claude, model: "claude-haiku-5-5", effort: nil))
        #expect(haiku.maxTokens == 250, "a model that can turn thinking off keeps the line-sized budget")
        let thinker = PlanRoutedModel.adjusting(request, role: .thinker, to: PlanRoleModel(format: .chat, model: "deepseek/deepseek-v4.1-flash-1017", effort: "medium"))
        #expect(thinker.effort == .medium && thinker.maxTokens == 250, "the thinker's budget is its prompt's, not the plan's")
    }

    @Test func anAuthFailureWhileRecoveringIsSaidAsItself() async throws {
        let server = RecordingServer { request, _ in
            request.path == "/v1/plan" ? .json(401, #"{"error":{"code":"unauthorized","message":"Sign in."}}"#) : Self.wrongModel
        }
        let error = await drain(try models(server).talker, .talker(model: "claude-haiku-5-5", messages: [.user("Hi.")]))
        #expect(error as? ChatModelError == .http(status: 401, type: "unauthorized", message: "Your sign-in has expired."))
        // The room reads it as a plan failure that asks to sign in again.
        let failure = ModelFailure(try #require(error), purpose: .talker, providerName: "plan-talker", model: "m")
        #expect(ModelFailureText(failure).title == "Your sign-in has expired")
    }

    @Test func aPlanThatEndedWhileRecoveringIsSaidAsNoPlan() async throws {
        let server = RecordingServer { request, _ in
            request.path == "/v1/plan" ? .json(200, #"{"status":"none"}"#) : Self.wrongModel
        }
        let error = await drain(try models(server).thinker, .talker(model: "x", messages: [.user("Hi.")]))
        #expect(error as? ChatModelError == PlanFailure.noPlan.chatError)
    }

    // MARK: 8. No key is read for the plan

    final class CountingBackend: SecretBackend {
        private let inner = InMemorySecretBackend([.anthropic: "a", .gemini: "g", .openrouter: "o"])
        private let count = Mutex(0)
        var touches: Int { count.withLock { $0 } }
        func read(service: String, account: String) throws -> String? { count.withLock { $0 += 1 }; return try inner.read(service: service, account: account) }
        func write(_ secret: String, service: String, account: String) throws { try inner.write(secret, service: service, account: account) }
        func delete(service: String, account: String) throws { try inner.delete(service: service, account: account) }
        func presence(service: String, account: String) throws -> SecretPresence? { count.withLock { $0 += 1 }; return try inner.presence(service: service, account: account) }
        func alreadyRead(service: String, account: String) -> String? { inner.alreadyRead(service: service, account: account) }
    }

    @Test func theAvailabilityCheckOfPlanRolesReadsNoKey() async {
        let backend = CountingBackend()
        let keys = APIKeyStore(backend: backend, environment: [:])
        let settings = OpenGrindSettings().applying(PlanRoutingTests.roles)
        let results = await ModelAvailabilityChecker().check([.talker, .thinker, .report], settings: settings, keys: keys)
        #expect(backend.touches == 0, "a Keychain read can show a prompt")
        #expect(results.values.allSatisfy { if case .unknown = $0 { true } else { false } }, "the plan's server refuses a wrong model itself")
        // The same check for the person's own roles still reads the key it needs.
        _ = await ModelAvailabilityChecker(baseURLs: [.anthropic: URL(string: "https://nobody.invalid")!]).check([.talker], settings: OpenGrindSettings(), keys: keys)
        #expect(backend.touches > 0)
    }

    // MARK: 9. A plan Claude talker's prompt cache is primed

    @Test func preparingAPlanSessionPrimesTheClaudeCacheWithoutWarmingAConnectionOrReadingAKey() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        let backend = CountingBackend()
        let plan = PlanAccess(planBase: server.baseURL, session: "sess-1", clientVersion: "mac/1.2.3", urlSession: server.session())
        let temp = TemporaryDirectory()
        let services = SessionServices(
            models: .factory(APIKeyStore(backend: backend, environment: [:]), transport: server.transport()),
            runner: FakeCodeRunner(), store: SessionStore(root: temp.url), plan: plan)
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, durationMinutes: 45, mode: .text),
            settings: OpenGrindSettings().applying(PlanRoutingTests.roles), services: services)
        await session.prepare()

        let preparation = await session.state.preparation
        #expect(preparation[.connection] == .skipped("The talker has no connection to warm up."))
        #expect(preparation[.promptCache] != .skipped("The talker has no prompt cache to prime."), "priming isn't gated on warming")
        let primes = server.requests.filter { $0.method == "POST" && $0.path == "/v1/ai/claude/v1/messages" }
        #expect(primes.count == 1, "one priming request went out")
        #expect(primes.first?.header("OpenGrind-Role") == "talker")
        #expect(primes.first?.header("x-api-key") == "sess-1")
        #expect(primes.first?.json["model"] as? String == "claude-haiku-5-5")
        #expect(!server.requests.contains { $0.method == "GET" }, "no model-list warm-up on the plan")
        #expect(backend.touches == 0)
    }
}
