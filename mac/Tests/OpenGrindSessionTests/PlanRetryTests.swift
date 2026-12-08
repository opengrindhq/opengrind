import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// How the plan's 429s, 503 and 403 meet a real plan client (`ChatModelFactory`'s plan path, the talker's retry policy), against a
/// recording stand-in for the plan's server: an ordinary 429 asks for about a second, which the talker's 3-second budget covers;
/// `rate_limited` asks for 30, which a live talker never waits for; a refused account is never retried.
@Suite("Plan retries", .serialized)
struct PlanRetryTests {
    private func models(_ server: RecordingServer) throws -> ChatModels {
        let settings = OpenGrindSettings().applying(PlanRoutingTests.roles)
        let plan = PlanAccess(planBase: server.baseURL, session: "sess-1", clientVersion: "mac/1.2.3", urlSession: server.session())
        let keys = APIKeyStore(backend: InMemorySecretBackend([:]), environment: [:])
        return try ChatModelFactory(settings: settings, keys: keys, transport: server.transport(), plan: plan).makeModels()
    }

    private func talker(_ server: RecordingServer) throws -> any ChatModel { try models(server).talker }

    private func reply(_ status: Int, _ code: String, retryAfter: String?) -> SeenReply {
        var reply = SeenReply.json(status, #"{"error":{"code":"\#(code)","message":"x"}}"#)
        if let retryAfter { reply.headers["retry-after"] = retryAfter }
        return reply
    }

    /// Calls the talker once; how many requests reached the server, and how long it took.
    private func call(_ server: RecordingServer) async throws -> (requests: Int, seconds: Double) {
        let model = try talker(server)
        let start = Date()
        do {
            for try await _ in model.stream(ChatRequest.talker(model: "claude-haiku-5-5", messages: [.user("Hi.")])) {}
        } catch {}
        return (server.requests.filter { $0.path != "/v1/plan" }.count, Date().timeIntervalSince(start))
    }

    @Test func anOrdinaryLimitIsWaitedOutWithinTheTalkersBudget() async throws {
        let server = RecordingServer(reply: reply(429, "rate_limit_error", retryAfter: "1"))
        let (requests, seconds) = try await call(server)
        #expect(requests > 1, "retried after its second")
        withinBudget(seconds < 3.5, "\(seconds) s: the second's wait within the talker's 3 s")
    }

    @Test func aReportNearTheLimitNeverStallsALiveTalker() async throws {
        // A wait far past the talker's budget (the plan's real reply says 30 s), so the ceiling below is far above this Mac's speed.
        let server = RecordingServer(reply: reply(429, "rate_limited", retryAfter: "600"))
        let (requests, seconds) = try await call(server)
        #expect(requests == 1)
        #expect(seconds < 60, "a wait past the talker's budget: it says so at once, not after the 600 s")
    }

    @Test func aReportWaitsOnceOutTheSameLimitThatStopsALiveTalker() async throws {
        let limited = reply(429, "rate_limited", retryAfter: "30")
        let server = RecordingServer { request, index in index == 0 || request.path == "/v1/plan" ? limited : .json(200, "{}") }
        // The report is read only when finished: it waits out the 30 seconds (the background budget) rather than fail.
        let report = try models(server).report
        let finished = Mutex(false)
        let writing = Task {
            do { for try await _ in report.stream(ChatRequest.talker(model: "claude-opus-5-5", messages: [.user("Report.")])) {} } catch {}
            finished.withLock { $0 = true }
        }
        try await eventually("one request has gone out") { server.requests.contains { $0.path != "/v1/plan" } }
        await settle(200)  // quiet: no second request while the report waits out the limit
        let sent = server.requests.filter { $0.path != "/v1/plan" }.count
        #expect(sent == 1, "one request has gone out")
        #expect(!finished.withLock { $0 }, "and the report is waiting to send the next, not failed")
        // Cancelled, so the test doesn't sit out the wait.
        writing.cancel()
        _ = await writing.value
        // A live talker meets the same reply and fails at once, with one request.
        // The live talker's limit far past its budget, so the ceiling below is far above this Mac's speed.
        let live = RecordingServer(reply: reply(429, "rate_limited", retryAfter: "600"))
        let (requests, seconds) = try await call(live)
        #expect(requests == 1 && seconds < 60, "at once, not after the 600 s")
    }

    @Test func anAccountCheckNotDoneIsRetriedBriefly() async throws {
        let server = RecordingServer(reply: reply(503, "unavailable", retryAfter: "1"))
        let (requests, _) = try await call(server)
        #expect(requests > 1)
    }

    @Test func aRefusedAccountAndTheDailyLimitAreNeverRetried() async throws {
        let refused = RecordingServer(reply: reply(403, "forbidden", retryAfter: nil))
        #expect(try await call(refused).requests == 1)
        let daily = RecordingServer(reply: reply(429, "daily_limit", retryAfter: "1"))
        #expect(try await call(daily).requests == 1)
    }
}
