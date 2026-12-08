import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// Each provider's documented error bodies, through its real client against a mock server:
/// what kind of failure each becomes, and whether the client retries it. The bodies follow the
/// providers' error docs (30 Oct 2026), not answers from real calls (docs/mac/modules/llm.md § Failures).
@Suite struct ProviderFailureTests {
    enum Client { case anthropic, gemini, openai, openrouter, groq, ollama, lmStudio }

    struct Case: CustomTestStringConvertible, Sendable {
        var name: String
        var client: Client
        var reply: MockReply
        var kind: ModelFailureKind
        /// Requests the client makes with two quick retries allowed: 3 when it retries, 1 when not.
        var requests: Int
        var testDescription: String { name }
    }

    static func json(_ status: Int, _ body: String, headers: [String: String] = [:]) -> MockReply { .json(status, body, headers: headers) }

    static let cases: [Case] = [
        // Claude: { "type": "error", "error": { "type", "message" }, "request_id" }.
        Case(name: "Claude credit balance too low (400)", client: .anthropic, reply: json(400, #"{"type":"error","error":{"type":"invalid_request_error","message":"Your credit balance is too low to access the Anthropic API. Please go to Plans & Billing to upgrade or purchase credits."},"request_id":"req_1"}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Claude monthly spend cap (429, no retry-after)", client: .anthropic, reply: json(429, #"{"type":"error","error":{"type":"rate_limit_error","message":"You have reached your API usage limits: your organization has crossed its monthly API usage threshold, set based on your organization's API tier. You will regain access on 2026-11-01 at 00:00 UTC.","details":{"error_code":"enforced_spend_limit_reached"}},"request_id":"req_2"}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Claude own spend limit (400)", client: .anthropic, reply: json(400, #"{"type":"error","error":{"type":"invalid_request_error","message":"You have reached your specified API usage limits. You will regain access on 2026-11-01 at 00:00 UTC."}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Claude billing_error (402)", client: .anthropic, reply: json(402, #"{"type":"error","error":{"type":"billing_error","message":"There is an issue with your billing."}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Claude key (401)", client: .anthropic, reply: json(401, #"{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}"#), kind: .keyRejected, requests: 1),
        Case(name: "Claude no permission (403)", client: .anthropic, reply: json(403, #"{"type":"error","error":{"type":"permission_error","message":"Your API key does not have permission to use the specified resource."}}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "Claude unknown model (404)", client: .anthropic, reply: json(404, #"{"type":"error","error":{"type":"not_found_error","message":"model: claude-haiku-9"}}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "Claude request too large (413)", client: .anthropic, reply: json(413, #"{"type":"error","error":{"type":"request_too_large","message":"Request exceeds the maximum allowed number of bytes."}}"#), kind: .tooLarge, requests: 1),
        Case(name: "Claude prompt too long (400)", client: .anthropic, reply: json(400, #"{"type":"error","error":{"type":"invalid_request_error","message":"prompt is too long: 212000 tokens > 200000 maximum"}}"#), kind: .tooLarge, requests: 1),
        Case(name: "Claude rate limit (429)", client: .anthropic, reply: json(429, #"{"type":"error","error":{"type":"rate_limit_error","message":"Number of request tokens has exceeded your per-minute rate limit"}}"#, headers: ["retry-after": "0"]), kind: .temporary, requests: 3),
        Case(name: "Claude overloaded (529)", client: .anthropic, reply: json(529, #"{"type":"error","error":{"type":"overloaded_error","message":"Overloaded"}}"#), kind: .temporary, requests: 3),
        Case(name: "Claude timeout (504)", client: .anthropic, reply: json(504, #"{"type":"error","error":{"type":"timeout_error","message":"Request timed out"}}"#), kind: .temporary, requests: 3),

        // OpenAI: { "error": { "message", "type", "param", "code" } }; `code` decides.
        Case(name: "OpenAI insufficient_quota (429)", client: .openai, reply: json(429, #"{"error":{"message":"You exceeded your current quota, please check your plan and billing details.","type":"insufficient_quota","param":null,"code":"insufficient_quota"}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "OpenAI credit balance exhausted (429)", client: .openai, reply: json(429, #"{"error":{"message":"No credits remain.","type":"insufficient_quota","param":null,"code":"credit_balance_exhausted"}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "OpenAI project spend limit (429)", client: .openai, reply: json(429, #"{"error":{"message":"The project has reached its spend limit.","type":"insufficient_quota","param":null,"code":"project_spend_limit_exceeded"}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "OpenAI rate limit (429)", client: .openai, reply: json(429, #"{"error":{"message":"Rate limit reached for gpt-6-luna on tokens per min (TPM): Limit 30000, Used 30000, Requested 900.","type":"tokens","param":null,"code":"rate_limit_exceeded"}}"#, headers: ["retry-after": "0"]), kind: .temporary, requests: 3),
        Case(name: "OpenAI slow down (429)", client: .openai, reply: json(429, #"{"error":{"message":"Slow down.","type":"rate_limit_error","param":null,"code":"slow_down"}}"#), kind: .temporary, requests: 3),
        Case(name: "OpenAI overloaded (503)", client: .openai, reply: json(503, #"{"error":{"message":"The model is overloaded.","type":"service_unavailable_error","param":null,"code":"server_is_overloaded"}}"#), kind: .temporary, requests: 3),
        Case(name: "OpenAI key (401)", client: .openai, reply: json(401, #"{"error":{"message":"Incorrect API key provided.","type":"invalid_request_error","param":null,"code":"invalid_api_key"}}"#), kind: .keyRejected, requests: 1),
        Case(name: "OpenAI unknown model (404)", client: .openai, reply: json(404, #"{"error":{"message":"The model `gpt-9` does not exist or you do not have access to it.","type":"invalid_request_error","param":null,"code":"model_not_found"}}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "OpenAI context (400)", client: .openai, reply: json(400, #"{"error":{"message":"Your input exceeds the context window of this model.","type":"invalid_request_error","param":"input","code":"context_length_exceeded"}}"#), kind: .tooLarge, requests: 1),

        // Gemini: { "error": { "code", "message", "status", "details" } }.
        Case(name: "Gemini daily quota (429)", client: .gemini, reply: json(429, #"{"error":{"code":429,"message":"You exceeded your current quota, please check your plan and billing details.","status":"RESOURCE_EXHAUSTED","details":[{"@type":"type.googleapis.com/google.rpc.QuotaFailure","violations":[{"quotaMetric":"generativelanguage.googleapis.com/generate_content_free_tier_requests","quotaId":"GenerateRequestsPerDayPerProjectPerModel-FreeTier"}]},{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"0s"}]}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Gemini per-minute limit (429)", client: .gemini, reply: json(429, #"{"error":{"code":429,"message":"You exceeded your current quota, please check your plan and billing details.","status":"RESOURCE_EXHAUSTED","details":[{"@type":"type.googleapis.com/google.rpc.QuotaFailure","violations":[{"quotaId":"GenerateRequestsPerMinutePerProjectPerModel-FreeTier"}]},{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"0s"}]}}"#), kind: .temporary, requests: 3),
        Case(name: "Gemini prepay credits (402)", client: .gemini, reply: json(402, #"{"error":{"code":402,"message":"Insufficient prepaid credit balance.","status":"PAYMENT_REQUIRED"}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Gemini billing precondition (400)", client: .gemini, reply: json(400, #"{"error":{"code":400,"message":"Billing is not enabled for this project.","status":"FAILED_PRECONDITION"}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "Gemini key not valid (400)", client: .gemini, reply: json(400, #"{"error":{"code":400,"message":"API key not valid. Please pass a valid API key.","status":"INVALID_ARGUMENT","details":[{"@type":"type.googleapis.com/google.rpc.ErrorInfo","reason":"API_KEY_INVALID","domain":"googleapis.com"}]}}"#), kind: .keyRejected, requests: 1),
        Case(name: "Gemini leaked key (403)", client: .gemini, reply: json(403, #"{"error":{"code":403,"message":"Your API key was reported as leaked. Please use another API key.","status":"PERMISSION_DENIED"}}"#), kind: .keyRejected, requests: 1),
        Case(name: "Gemini no access (403)", client: .gemini, reply: json(403, #"{"error":{"code":403,"message":"Caller lacks access to this resource.","status":"PERMISSION_DENIED"}}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "Gemini unknown model (404)", client: .gemini, reply: json(404, #"{"error":{"code":404,"message":"models/gemini-9-pro is not found for API version v1beta, or is not supported for generateContent.","status":"NOT_FOUND"}}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "Gemini overloaded (503)", client: .gemini, reply: json(503, #"{"error":{"code":503,"message":"The model is overloaded. Please try again later.","status":"UNAVAILABLE"}}"#), kind: .temporary, requests: 3),

        // OpenRouter: { "error": { "code": <status>, "message", "metadata" } }.
        Case(name: "OpenRouter no credits (402)", client: .openrouter, reply: json(402, #"{"error":{"code":402,"message":"Insufficient credits. Add more using https://openrouter.ai/settings/credits"}}"#), kind: .outOfCredit, requests: 1),
        Case(name: "OpenRouter moderation (403)", client: .openrouter, reply: json(403, #"{"error":{"code":403,"message":"Your input was flagged for moderation.","metadata":{"reasons":["violence"],"flagged_input":"...","provider_name":"OpenAI","model_slug":"openai/gpt-6"}}}"#), kind: .blocked, requests: 1),
        Case(name: "OpenRouter rate limit (429)", client: .openrouter, reply: json(429, #"{"error":{"code":429,"message":"Rate limit exceeded","metadata":{"error_type":"rate_limit_exceeded","provider_code":"rate_limited"}}}"#, headers: ["retry-after": "0"]), kind: .temporary, requests: 3),
        Case(name: "OpenRouter model down (502)", client: .openrouter, reply: json(502, #"{"error":{"code":502,"message":"Provider returned error"}}"#), kind: .temporary, requests: 3),
        Case(name: "OpenRouter error after the 200", client: .openrouter, reply: .sse("data: {\"id\":\"gen-1\",\"object\":\"chat.completion.chunk\",\"error\":{\"code\":402,\"message\":\"Insufficient credits\"},\"choices\":[{\"index\":0,\"delta\":{\"content\":\"\"},\"finish_reason\":\"error\"}]}\n\n"), kind: .outOfCredit, requests: 1),

        // Groq: { "error": { "message", "type", "code" } }.
        Case(name: "Groq unknown model (404)", client: .groq, reply: json(404, #"{"error":{"message":"The model `llama-9` does not exist or you do not have access to it.","type":"invalid_request_error","code":"model_not_found"}}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "Groq too large (413)", client: .groq, reply: json(413, #"{"error":{"message":"Request too large for model.","type":"tokens","code":"rate_limit_exceeded"}}"#), kind: .tooLarge, requests: 1),
        Case(name: "Groq flex at capacity (498)", client: .groq, reply: json(498, #"{"error":{"message":"Flex tier capacity exceeded.","type":"capacity_exceeded"}}"#), kind: .temporary, requests: 3),

        // Ollama: { "error": "message" }; LM Studio speaks OpenAI's shape.
        Case(name: "Ollama model not pulled (404)", client: .ollama, reply: json(404, #"{"error":"model 'qwen3:4b' not found, try pulling it first"}"#), kind: .modelUnavailable, requests: 1),
        Case(name: "Ollama not running", client: .ollama, reply: MockReply(status: 200, failure: .cannotConnectToHost), kind: .localServerDown, requests: 1),
        Case(name: "LM Studio nothing loaded", client: .lmStudio, reply: json(404, #"{"error":{"message":"No models loaded. Please load a model in the developer page or use the `lms load` command.","type":"invalid_request_error","param":"model","code":"model_not_found"}}"#), kind: .localServerDown, requests: 1),
    ]

    static func stream(_ client: Client, _ server: MockServer, retry: RetryPolicy) -> AsyncThrowingStream<ChatEvent, Error> {
        let key: @Sendable () async throws -> String = { "test-key" }
        switch client {
        case .anthropic:
            return AnthropicClient(configuration: .init(apiKey: key, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: retry),
                                   transport: server.transport, providerName: "anthropic-talker").stream(.talker())
        case .gemini:
            return GeminiClient(configuration: .init(apiKey: key, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: retry),
                                transport: server.transport, providerName: "gemini-talker").stream(.talker(model: "gemini-3-flash"))
        case .openai:
            return OpenAIResponsesClient(configuration: .init(apiKey: key, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: retry),
                                         transport: server.transport, providerName: "openai-talker").stream(.talker(model: "gpt-6-luna"))
        case .openrouter, .groq, .ollama, .lmStudio:
            let name = switch client {
            case .openrouter: "openrouter-talker"
            case .groq: "groq-talker"
            case .ollama: "ollama-talker"
            default: "lmStudio-talker"
            }
            let local = client == .ollama || client == .lmStudio
            return OpenAICompatibleClient(
                configuration: .init(baseURL: server.baseURL, apiKey: local ? nil : key, model: "m", idleTimeout: 5,
                                     retryPolicy: local ? .none : retry),
                transport: server.transport, providerName: name).stream(.talker())
        }
    }

    @Test(arguments: cases)
    func eachDocumentedErrorIsSortedAndRetriedOnlyWhenTemporary(_ c: Case) async throws {
        let server = MockServer(replies: [c.reply])
        let (_, error) = await collectUntilError(Self.stream(c.client, server, retry: quickRetry))
        let thrown = try #require(error, "\(c.name) should fail")
        let family = ProviderFamily(providerName: {
            switch c.client {
            case .anthropic: "anthropic"
            case .gemini: "gemini"
            case .openai: "openai"
            case .openrouter: "openrouter"
            case .groq: "groq"
            case .ollama: "ollama"
            case .lmStudio: "lmStudio"
            }
        }())
        #expect(ModelFailureKind.classify(thrown, family: family) == c.kind, "\(c.name): \(thrown)")
        let expected = c.client == .ollama || c.client == .lmStudio ? 1 : c.requests
        #expect(server.requests.count == expected, "\(c.name): \(server.requests.count) requests")
    }

    /// The talker waits at most `RetryPolicy.talkerWaitCap` (3 s) in all: a `retry-after`
    /// beyond it is not waited for, so the room pauses instead of hanging.
    @Test func theTalkerDoesntWaitOutALongRetryAfter() async throws {
        let server = MockServer(replies: [Self.json(429, #"{"type":"error","error":{"type":"rate_limit_error","message":"Slow down"}}"#, headers: ["retry-after": "600"])])
        let clock = ContinuousClock()
        let start = clock.now
        let (_, error) = await collectUntilError(Self.stream(.anthropic, server, retry: .lowLatency))
        #expect(error != nil)
        #expect(server.requests.count == 1)
        #expect(clock.now - start < .seconds(60), "the 600 s retry-after is not waited for")
    }

    @Test func theTalkerRetriesAQuickRateLimitTwice() async throws {
        let server = MockServer(replies: [Self.json(429, #"{"type":"error","error":{"type":"rate_limit_error","message":"Slow down"}}"#, headers: ["retry-after": "0"])])
        _ = await collectUntilError(Self.stream(.anthropic, server, retry: .lowLatency))
        #expect(server.requests.count == 3)
    }

    @Test func theTotalWaitIsCapped() {
        let policy = RetryPolicy(maxRetries: 5, initialBackoff: 1, maxBackoff: 8, maxRetryAfter: 10, maxTotalWait: 3)
        #expect(policy.delay(beforeRetry: 0, retryAfter: 2, waited: 0) == 2)
        #expect(policy.delay(beforeRetry: 1, retryAfter: 2, waited: 2) == nil, "2 + 2 is past the 3 s cap")
        let shortened = policy.delay(beforeRetry: 2, retryAfter: nil, waited: 2.5)
        #expect(shortened.map { $0 <= 0.5 } == true, "a computed backoff is shortened to fit")
        #expect(policy.delay(beforeRetry: 3, retryAfter: nil, waited: 3) == nil)
        #expect(RetryPolicy.lowLatency.maxTotalWait == RetryPolicy.talkerWaitCap)
        #expect(RetryPolicy.talkerWaitCap == 3)
    }
}
