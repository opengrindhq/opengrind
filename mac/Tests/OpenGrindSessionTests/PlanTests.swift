import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// The paid plan's app side, against a mocked plan server. The real server doesn't exist yet: none of this has run
/// against it.
@Suite("Plan state")
struct PlanStateTests {
    static let active = #"""
    {"status":"active","used":37,"resets":"2026-12-17T09:30:00Z","roles":{
      "talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},
      "thinker":{"format":"chat","model":"deepseek/deepseek-v4.1-flash-1017","effort":"medium"},
      "report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},
      "teacher":{"format":"gemini","model":"gemini-3.8-flash","effort":"low"}}}
    """#

    private func decode(_ json: String) throws -> PlanState { try JSONDecoder().decode(PlanState.self, from: Data(json.utf8)) }

    @Test func anActivePlanReadsWithItsRolesAndPercentage() throws {
        let plan = try decode(Self.active)
        #expect(plan.status == .active)
        #expect(plan.allowsCalls)
        #expect(plan.percentUsed == 37)
        #expect(plan.roles?.thinker.format == .chat)
        #expect(plan.roles?.talker.effort == nil)
        #expect(plan.resetsDate == ISO8601DateFormatter().date(from: "2026-12-17T09:30:00Z"))
    }

    @Test func theResetDateIsSaidInThePersonsOwnTimeZone() throws {
        let plan = try decode(Self.active)
        let us = Locale(identifier: "en_US")
        #expect(plan.resetsText(timeZone: TimeZone(identifier: "UTC")!, locale: us) == "Dec 17, 2026")
        // 09:30 UTC is already the 17th in Kolkata and still the 17th in Los Angeles' early hours.
        #expect(plan.resetsText(timeZone: TimeZone(identifier: "Asia/Kolkata")!, locale: us) == "Dec 17, 2026")
        #expect(plan.resetsText(timeZone: TimeZone(identifier: "Pacific/Kiritimati")!, locale: us) == "Dec 17, 2026")
        #expect(PlanState(status: .active, used: 1, resets: "2026-12-17T23:30:00Z").resetsText(timeZone: TimeZone(identifier: "Asia/Kolkata")!, locale: us) == "Dec 18, 2026")
    }

    @Test func thePercentageIsClampedAndNeverAnAmount() throws {
        #expect(PlanState(status: .active, used: 140).percentUsed == 100)
        #expect(PlanState(status: .active, used: -5).percentUsed == 0)
        #expect(PlanState(status: .active).percentUsed == 0)
        // Fields the contract doesn't have are ignored: the app can't show what it is never given.
        let plan = try decode(#"{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","dollars":12.5,"tokens":9000}"#)
        #expect(plan.percentUsed == 5)
    }

    @Test func eachStatusReads() throws {
        #expect(try decode(#"{"status":"none"}"#).status == .noPlan)
        #expect(try decode(#"{"status":"none"}"#).allowsCalls == false)
        let ending = try decode(#"{"status":"ending","used":80,"resets":"2026-12-17T09:30:00Z"}"#)
        #expect(ending.status == .ending && ending.allowsCalls)
        let hold = try decode(#"{"status":"on_hold","used":10,"resets":"2026-12-17T09:30:00Z"}"#)
        #expect(hold.status == .onHold && !hold.allowsCalls)
        #expect(try decode(#"{"status":"paused_for_review"}"#).status == .noPlan, "a status this build doesn't know promises nothing")
    }

    @Test func rolesInAFormatThisBuildCannotCallDontCostTheAnswer() throws {
        let plan = try decode(#"{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"smoke-signals","model":"x"}}}"#)
        #expect(plan.percentUsed == 5)
        #expect(plan.roles == nil)
    }

    @Test func theRolesFillASessionsSettingsAndLeaveTheOwnChoicesAlone() throws {
        let plan = try decode(Self.active)
        let own = OpenGrindSettings()
        let session = own.applying(try #require(plan.roles))
        #expect(session.models.talker == RoleModel(provider: .anthropic, model: "claude-haiku-5-5", effort: .low, plan: PlanRoute(format: .claude, role: .talker)),
                "a null effort runs at the role's default")
        #expect(session.models.thinker.provider == .openrouter, "the catalogue that describes a chat route's model")
        #expect(session.models.thinker.effort == .medium)
        #expect(session.models.teacher.provider == .gemini)
        #expect(session.models.teacher.plan == PlanRoute(format: .gemini, role: .teacher))
        #expect(session.runsOnPlan)
        #expect(session.requiredKeys.isEmpty, "no key is needed on the plan")
        #expect(!own.runsOnPlan)
        #expect(own.models.talker.plan == nil)
    }
}

@Suite("Plan start check")
struct PlanStartCheckTests {
    @Test func aPlanLastSeenActiveOrEndingStartsWithoutAKey() {
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .active, used: 3)) == .ready)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .ending, used: 3)) == .ready)
    }

    @Test func aMissingPlanOffersSignInOrBuyOrFixingThePayment() {
        #expect(PlanStartCheck.evaluate(signedIn: false, plan: PlanState(status: .active)) == .signIn, "signed out first, whatever was cached")
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: nil) == .unknown, "never fetched: nothing is sold on a guess")
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: .empty) == .buy)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .onHold)) == .fixPayment)
    }

    @Test func theCacheKeepsWhatWasLastSeenBetweenLaunches() throws {
        let file = FileManager.default.temporaryDirectory.appending(path: "plan-\(UUID().uuidString)/plan.json")
        let cache = PlanCache(fileURL: file)
        #expect(cache.load() == nil)
        let seen = PlanState(status: .ending, used: 62, resets: "2026-12-17T09:30:00Z")
        cache.save(seen)
        #expect(PlanCache(fileURL: file).load() == seen)
        cache.delete()
        #expect(cache.load() == nil)
        try? FileManager.default.removeItem(at: file.deletingLastPathComponent())
    }
}

@Suite("Plan client")
struct PlanClientTests {
    private func client(_ server: RecordingServer) -> PlanClient {
        PlanClient(planBase: server.baseURL, session: "sess-1", clientVersion: "mac/1.2.3", urlSession: server.session())
    }

    @Test func theStateIsAskedForWithTheSessionAndTheClient() async throws {
        let server = RecordingServer(reply: .json(200, PlanStateTests.active))
        let plan = try await client(server).plan()
        #expect(plan.percentUsed == 37)
        let request = try #require(server.requests.first)
        #expect(request.method == "GET")
        #expect(request.path == "/v1/plan")
        #expect(request.header("authorization") == "Bearer sess-1")
        #expect(request.header("OpenGrind-Client") == "mac/1.2.3")
    }

    @Test func checkoutAndManageGiveABrowserPageAndNothingInsecure() async throws {
        let server = RecordingServer { request, _ in
            request.path == "/v1/plan/checkout" ? .json(200, #"{"page":"https://pay.example/c/1"}"#)
                : request.path == "/v1/plan/manage" ? .json(200, #"{"page":"http://pay.example/m/1"}"#) : .json(404, "{}")
        }
        let plan = client(server)
        #expect(try await plan.checkout().absoluteString == "https://pay.example/c/1")
        #expect(server.requests.last?.method == "POST")
        await #expect(throws: PlanFailure.self) { try await plan.manage() }
    }

    @Test(arguments: [
        (402, "no_plan", PlanFailure.noPlan),
        (402, "used_up", PlanFailure.usedUp),
        (429, "daily_limit", PlanFailure.dailyLimit),
        (409, "wrong_model", PlanFailure.wrongModel),
        (401, "unauthorized", PlanFailure.unauthorized),
        (426, "update_required", PlanFailure.updateRequired),
    ])
    func eachErrorCodeIsRead(status: Int, code: String, expected: PlanFailure) async throws {
        let server = RecordingServer(reply: .json(status, #"{"error":{"code":"\#(code)","message":"msg"}}"#))
        do {
            _ = try await client(server).plan()
            Issue.record("expected \(expected)")
        } catch let failure as PlanFailure {
            #expect(failure == expected)
        }
    }

    @Test func aConflictOnCheckoutCarriesTheServersWords() async throws {
        let server = RecordingServer(reply: .json(409, #"{"error":{"code":"conflict","message":"You already have a plan."}}"#))
        await #expect(throws: PlanFailure.conflict("You already have a plan.")) { try await client(server).checkout() }
    }

    @Test func anUnreachableServerIsOfflineNotABrokenPlan() async {
        let server = RecordingServer(reply: .json(200, "{}"))
        let plan = PlanClient(planBase: URL(string: "https://nobody-\(UUID().uuidString.lowercased()).test")!, session: "s", urlSession: server.session())
        do {
            _ = try await plan.plan()
            Issue.record("expected an offline failure")
        } catch let failure as PlanFailure {
            if case .offline = failure {} else { Issue.record("not offline: \(failure)") }
        } catch {
            Issue.record("\(error)")
        }
    }
}

@Suite("Plan failure words")
struct PlanFailureWordsTests {
    private let utc = TimeZone(identifier: "UTC")!
    private let us = Locale(identifier: "en_US")
    private let now = ISO8601DateFormatter().date(from: "2026-11-17T10:00:00Z")!
    private let resets = ISO8601DateFormatter().date(from: "2026-12-17T09:30:00Z")!

    /// macOS puts a narrow no-break space before AM and PM.
    private func plain(_ text: String) -> String { text.replacingOccurrences(of: "\u{202F}", with: " ") }

    private func words(_ failure: PlanFailure, resets: Date? = nil, in zone: TimeZone? = nil) -> String {
        let s = failure.sentences(resets: resets, now: now, timeZone: zone ?? utc, locale: us)
        return plain(s.reason + (s.advice.map { " " + $0 } ?? ""))
    }

    @Test func usedUpSaysWhenItResetsAndPointsToTheOwnKey() {
        #expect(words(.usedUp, resets: resets) == "This month's plan is used up. It resets on Dec 17, 2026. You can buy a pack, or use your own key.")
        #expect(words(.usedUp) == "This month's plan is used up. You can buy a pack, or use your own key.", "no date is better than a made-up one")
    }

    @Test func noPlanIsAShortLine() {
        #expect(words(.noPlan).hasPrefix("You have no plan yet."))
    }

    @Test func theDailyLimitIsBackAtMidnightUTCInLocalTime() {
        #expect(words(.dailyLimit).hasPrefix("Today's limit on the plan is reached. It's back tomorrow at 12:00 AM."))
        #expect(words(.dailyLimit, in: TimeZone(identifier: "Asia/Kolkata")!).hasPrefix("Today's limit on the plan is reached. It's back tomorrow at 5:30 AM."))
        #expect(words(.dailyLimit, in: TimeZone(identifier: "America/New_York")!).hasPrefix("Today's limit on the plan is reached. It's back today at 7:00 PM."))
    }

    @Test func aRejectedSessionAsksToSignInAgain() {
        #expect(words(.unauthorized).hasPrefix("Your sign-in has expired."))
        #expect(words(.unauthorized).contains("Sign in again"))
    }

    @Test func aFailureInARoomIsReadFromItsDetailAndShownWithThePlansDate() {
        let failure = ModelFailure(
            purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "claude-haiku-5-5",
            detail: "HTTP 402 used_up: This month is done.")
        #expect(ModelFailureText.isPlan(failure))
        let text = ModelFailureText(failure, plan: PlanState(status: .active, used: 100, resets: "2026-12-17T09:30:00Z"), now: now, timeZone: utc, locale: us)
        #expect(text.title == "This month's plan is used up", "the headline is the cause")
        #expect(plain(text.reason) == "It resets on Dec 17, 2026.")
        #expect(text.advice == "You can buy a pack, or use your own key.")

        let daily = ModelFailure(purpose: .talker, kind: .temporary, providerName: "plan-teacher", model: "m", detail: "HTTP 429 daily_limit: Come back tomorrow.")
        #expect(plain(ModelFailureText(daily, now: now, timeZone: utc, locale: us).reason) == "The plan is back tomorrow at 12:00 AM.")

        let expired = ModelFailure(purpose: .thinker, kind: .keyRejected, providerName: "plan-thinker", model: "m", detail: "HTTP 401 unauthorized: Sign in.")
        #expect(ModelFailureText(expired, now: now, timeZone: utc, locale: us).title == "Your sign-in has expired")
    }
}

// MARK: - Routing

extension ChatRequest {
    /// A short talker-sized request for the wire tests.
    static func talker(model: String, messages: [ChatMessage]) -> ChatRequest {
        ChatRequest(model: model, system: [SystemBlock("You are Sam.", cache: true)], messages: messages, maxTokens: 250,
                    thinking: .disabled, effort: .low, purpose: .talker)
    }
}

@Suite("Plan routing")
struct PlanRoutingTests {
    static let roles = PlanRoles(
        talker: PlanRoleModel(format: .claude, model: "claude-haiku-5-5", effort: nil),
        thinker: PlanRoleModel(format: .chat, model: "deepseek/deepseek-v4.1-flash-1017", effort: "medium"),
        report: PlanRoleModel(format: .gemini, model: "gemini-3.8-flash", effort: "high"),
        teacher: PlanRoleModel(format: .claude, model: "claude-sonnet-5-5", effort: "low"))

    private func models(_ server: RecordingServer, settings: OpenGrindSettings? = nil) throws -> ChatModels {
        let session = settings ?? OpenGrindSettings().applying(Self.roles)
        let plan = PlanAccess(planBase: server.baseURL, session: "sess-1", clientVersion: "mac/1.2.3", urlSession: server.session())
        // No keys at all: nothing may be read from the Keychain or the environment.
        let keys = APIKeyStore(backend: InMemorySecretBackend([:]), environment: [:])
        return try ChatModelFactory(settings: session, keys: keys, transport: server.transport(), plan: plan).makeModels()
    }

    private func call(_ model: any ChatModel, role: ChatRequest.Purpose = .talker, name: String) async -> Error? {
        let request = ChatRequest.talker(model: name, messages: [.user("Hi.")])
        do {
            for try await _ in model.stream(request) {}
            return nil
        } catch {
            return error
        }
    }

    private static let usedUp = SeenReply.json(402, #"{"error":{"code":"used_up","message":"Used up."}}"#)

    @Test func aClaudeRoleGoesToTheClaudeRouteWithTheSessionInTheKeyHeader() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        let error = await call(try models(server).talker, name: "claude-haiku-5-5")
        #expect(error as? ChatModelError == .http(status: 402, type: "used_up", message: "Used up."))
        let request = try #require(server.requests.first)
        #expect(request.path == "/v1/ai/claude/v1/messages")
        #expect(request.header("x-api-key") == "sess-1")
        #expect(request.header("OpenGrind-Role") == "talker")
        #expect(request.header("OpenGrind-Client") == "mac/1.2.3")
        #expect(request.json["model"] as? String == "claude-haiku-5-5")
    }

    @Test func aChatRoleGoesToTheChatRouteWithTheSessionAsTheBearerKey() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        _ = await call(try models(server).thinker, name: "ignored")
        let request = try #require(server.requests.first)
        #expect(request.path == "/v1/ai/chat/chat/completions")
        #expect(request.header("authorization") == "Bearer sess-1")
        #expect(request.header("OpenGrind-Role") == "thinker")
        #expect(request.header("OpenGrind-Client") == "mac/1.2.3")
        #expect(request.json["model"] as? String == "deepseek/deepseek-v4.1-flash-1017")
    }

    @Test func aGeminiRoleGoesToTheGeminiRouteWithTheSessionInTheGoogleKeyHeader() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        _ = await call(try models(server).report, name: "gemini-3.8-flash")
        let request = try #require(server.requests.first)
        #expect(request.path == "/v1/ai/gemini/v1beta/models/gemini-3.8-flash:streamGenerateContent")
        #expect(request.header("x-goog-api-key") == "sess-1")
        #expect(request.header("OpenGrind-Role") == "report")
        #expect(request.header("OpenGrind-Client") == "mac/1.2.3")
    }

    @Test func learnsTeacherSpeaksInTheTalkersPlaceButCallsItselfTheTeacher() async throws {
        var settings = OpenGrindSettings().applying(Self.roles)
        settings.models.talker = settings.models.teacher  // what InterviewSession does for a Learn session
        let server = RecordingServer(reply: Self.usedUp)
        let built = try models(server, settings: settings)
        _ = await call(built.talker, name: "claude-sonnet-5-5")
        #expect(server.requests.first?.header("OpenGrind-Role") == "teacher")
        #expect(server.requests.first?.json["model"] as? String == "claude-sonnet-5-5")
    }

    @Test func aPlanTalkerOnClaudeStillKeepsItsPromptCacheButHasNoConnectionToWarm() throws {
        let built = try models(RecordingServer(reply: Self.usedUp))
        #expect(built.talkerIsClaude, "priming still goes through the plan's Claude route")
        #expect(!built.talkerWarmsUp, "the plan has no model-list route to warm a connection with")
    }

    @Test func aPlanRoleWithNoSessionCannotBeBuiltAndSaysToSignIn() throws {
        let keys = APIKeyStore(backend: InMemorySecretBackend([:]), environment: [:])
        #expect(throws: ChatModelFactoryError.planUnavailable) {
            try ChatModelFactory(settings: OpenGrindSettings().applying(Self.roles), keys: keys).makeModels()
        }
    }

    @Test func aWrongModelAsksThePlanAgainOnceAndRepeatsTheCallWithTheNewModel() async throws {
        let reply = #"data: {"choices":[{"delta":{"content":"Hello."},"finish_reason":null}]}"# + "\n\n"
            + #"data: {"choices":[{"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":3,"completion_tokens":1}}"# + "\n\n"
            + "data: [DONE]\n\n"
        let newPlan = #"{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},"thinker":{"format":"chat","model":"deepseek/deepseek-v4.1-flash-1018","effort":"medium"},"report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},"teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}}}"#
        let server = RecordingServer { request, index in
            if request.path == "/v1/plan" { return .json(200, newPlan) }
            return request.json["model"] as? String == "deepseek/deepseek-v4.1-flash-1017"
                ? .json(409, #"{"error":{"code":"wrong_model","message":"Not this role's model."}}"#) : .sse(reply)
        }
        let built = try models(server)
        let request = ChatRequest.talker(model: "deepseek/deepseek-v4.1-flash-1017", messages: [.user("Hi.")])
        var text = ""
        for try await event in built.thinker.stream(request) {
            if case .textDelta(let piece) = event { text += piece }
        }
        #expect(text == "Hello.")
        let paths = server.requests.map(\.path)
        #expect(paths == ["/v1/ai/chat/chat/completions", "/v1/plan", "/v1/ai/chat/chat/completions"])
        #expect(server.requests[2].json["model"] as? String == "deepseek/deepseek-v4.1-flash-1018")
        #expect(server.requests[2].header("OpenGrind-Role") == "thinker")
    }

    @Test func aWrongModelThatStaysWrongIsTriedOnceNotForever() async throws {
        let server = RecordingServer { request, _ in
            request.path == "/v1/plan"
                ? .json(200, #"{"status":"active","used":1,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":"a","effort":null},"thinker":{"format":"chat","model":"b","effort":null},"report":{"format":"claude","model":"c","effort":null},"teacher":{"format":"claude","model":"d","effort":null}}}"#)
                : .json(409, #"{"error":{"code":"wrong_model","message":"No."}}"#)
        }
        let error = await call(try models(server).thinker, name: "x")
        #expect(error as? ChatModelError == .http(status: 409, type: "wrong_model", message: "No."))
        #expect(server.requests.filter { $0.path != "/v1/plan" }.count == 2, "the first call and one repeat")
    }

    @Test func aUsedUpMonthIsNotRepeated() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        _ = await call(try models(server).thinker, name: "x")
        #expect(server.requests.count == 1)
    }

    @Test func aProviderErrorPassesThroughInItsOwnShape() async throws {
        let server = RecordingServer(reply: .json(400, #"{"type":"error","error":{"type":"invalid_request_error","message":"max_tokens too big"}}"#))
        let error = await call(try models(server).talker, name: "claude-haiku-5-5")
        #expect(error as? ChatModelError == .http(status: 400, type: "invalid_request_error", message: "max_tokens too big"))
    }
}
