using OpenGrind.Core;
using static OpenGrind.LLM.Tests.Collection;
using static OpenGrind.LLM.Tests.Fixtures;

namespace OpenGrind.LLM.Tests;

/// Each provider's documented error bodies, through its real client against a mock server:
/// what kind of failure each becomes, and whether the client retries it. The bodies follow the
/// providers' error docs (30 Oct 2026), not answers from real calls (docs/mac/modules/llm.md § Failures).
public class ProviderFailureTests
{
    public enum Client { Anthropic, Gemini, OpenAI, OpenRouter, Groq, Ollama, LmStudio }

    internal sealed record Case(
        string Name,
        Client Client,
        MockReply Reply,
        ModelFailureKind Kind,
        /// Requests the client makes with two quick retries allowed: 3 when it retries, 1 when not.
        int Requests);

    private static MockReply Json(int status, string body, Dictionary<string, string>? headers = null) => MockReply.Json(status, body, headers);

    internal static readonly List<Case> Cases =
    [
        // Claude: { "type": "error", "error": { "type", "message" }, "request_id" }.
        new("Claude credit balance too low (400)", Client.Anthropic, MockReply.Json(400, """{"type":"error","error":{"type":"invalid_request_error","message":"Your credit balance is too low to access the Anthropic API. Please go to Plans & Billing to upgrade or purchase credits."},"request_id":"req_1"}"""), ModelFailureKind.OutOfCredit, 1),
        new("Claude monthly spend cap (429, no retry-after)", Client.Anthropic, MockReply.Json(429, """{"type":"error","error":{"type":"rate_limit_error","message":"You have reached your API usage limits: your organization has crossed its monthly API usage threshold, set based on your organization's API tier. You will regain access on 2026-11-01 at 00:00 UTC.","details":{"error_code":"enforced_spend_limit_reached"}},"request_id":"req_2"}"""), ModelFailureKind.OutOfCredit, 1),
        new("Claude own spend limit (400)", Client.Anthropic, MockReply.Json(400, """{"type":"error","error":{"type":"invalid_request_error","message":"You have reached your specified API usage limits. You will regain access on 2026-11-01 at 00:00 UTC."}}"""), ModelFailureKind.OutOfCredit, 1),
        new("Claude billing_error (402)", Client.Anthropic, MockReply.Json(402, """{"type":"error","error":{"type":"billing_error","message":"There is an issue with your billing."}}"""), ModelFailureKind.OutOfCredit, 1),
        new("Claude key (401)", Client.Anthropic, MockReply.Json(401, """{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}"""), ModelFailureKind.KeyRejected, 1),
        new("Claude no permission (403)", Client.Anthropic, MockReply.Json(403, """{"type":"error","error":{"type":"permission_error","message":"Your API key does not have permission to use the specified resource."}}"""), ModelFailureKind.ModelUnavailable, 1),
        new("Claude unknown model (404)", Client.Anthropic, MockReply.Json(404, """{"type":"error","error":{"type":"not_found_error","message":"model: claude-haiku-9"}}"""), ModelFailureKind.ModelUnavailable, 1),
        new("Claude request too large (413)", Client.Anthropic, MockReply.Json(413, """{"type":"error","error":{"type":"request_too_large","message":"Request exceeds the maximum allowed number of bytes."}}"""), ModelFailureKind.TooLarge, 1),
        new("Claude prompt too long (400)", Client.Anthropic, MockReply.Json(400, """{"type":"error","error":{"type":"invalid_request_error","message":"prompt is too long: 212000 tokens > 200000 maximum"}}"""), ModelFailureKind.TooLarge, 1),
        new("Claude rate limit (429)", Client.Anthropic, MockReply.Json(429, """{"type":"error","error":{"type":"rate_limit_error","message":"Number of request tokens has exceeded your per-minute rate limit"}}""", new() { ["retry-after"] = "0" }), ModelFailureKind.Temporary, 3),
        new("Claude overloaded (529)", Client.Anthropic, MockReply.Json(529, """{"type":"error","error":{"type":"overloaded_error","message":"Overloaded"}}"""), ModelFailureKind.Temporary, 3),
        new("Claude timeout (504)", Client.Anthropic, MockReply.Json(504, """{"type":"error","error":{"type":"timeout_error","message":"Request timed out"}}"""), ModelFailureKind.Temporary, 3),
        new("OpenAI insufficient_quota (429)", Client.OpenAI, MockReply.Json(429, """{"error":{"message":"You exceeded your current quota, please check your plan and billing details.","type":"insufficient_quota","param":null,"code":"insufficient_quota"}}"""), ModelFailureKind.OutOfCredit, 1),
        new("OpenAI credit balance exhausted (429)", Client.OpenAI, MockReply.Json(429, """{"error":{"message":"No credits remain.","type":"insufficient_quota","param":null,"code":"credit_balance_exhausted"}}"""), ModelFailureKind.OutOfCredit, 1),
        new("OpenAI project spend limit (429)", Client.OpenAI, MockReply.Json(429, """{"error":{"message":"The project has reached its spend limit.","type":"insufficient_quota","param":null,"code":"project_spend_limit_exceeded"}}"""), ModelFailureKind.OutOfCredit, 1),
        new("OpenAI rate limit (429)", Client.OpenAI, MockReply.Json(429, """{"error":{"message":"Rate limit reached for gpt-6-luna on tokens per min (TPM): Limit 30000, Used 30000, Requested 900.","type":"tokens","param":null,"code":"rate_limit_exceeded"}}""", new() { ["retry-after"] = "0" }), ModelFailureKind.Temporary, 3),
        new("OpenAI slow down (429)", Client.OpenAI, MockReply.Json(429, """{"error":{"message":"Slow down.","type":"rate_limit_error","param":null,"code":"slow_down"}}"""), ModelFailureKind.Temporary, 3),
        new("OpenAI overloaded (503)", Client.OpenAI, MockReply.Json(503, """{"error":{"message":"The model is overloaded.","type":"service_unavailable_error","param":null,"code":"server_is_overloaded"}}"""), ModelFailureKind.Temporary, 3),
        new("OpenAI key (401)", Client.OpenAI, MockReply.Json(401, """{"error":{"message":"Incorrect API key provided.","type":"invalid_request_error","param":null,"code":"invalid_api_key"}}"""), ModelFailureKind.KeyRejected, 1),
        new("OpenAI unknown model (404)", Client.OpenAI, MockReply.Json(404, """{"error":{"message":"The model `gpt-9` does not exist or you do not have access to it.","type":"invalid_request_error","param":null,"code":"model_not_found"}}"""), ModelFailureKind.ModelUnavailable, 1),
        new("OpenAI context (400)", Client.OpenAI, MockReply.Json(400, """{"error":{"message":"Your input exceeds the context window of this model.","type":"invalid_request_error","param":"input","code":"context_length_exceeded"}}"""), ModelFailureKind.TooLarge, 1),
        new("Gemini daily quota (429)", Client.Gemini, MockReply.Json(429, """{"error":{"code":429,"message":"You exceeded your current quota, please check your plan and billing details.","status":"RESOURCE_EXHAUSTED","details":[{"@type":"type.googleapis.com/google.rpc.QuotaFailure","violations":[{"quotaMetric":"generativelanguage.googleapis.com/generate_content_free_tier_requests","quotaId":"GenerateRequestsPerDayPerProjectPerModel-FreeTier"}]},{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"0s"}]}}"""), ModelFailureKind.OutOfCredit, 1),
        new("Gemini per-minute limit (429)", Client.Gemini, MockReply.Json(429, """{"error":{"code":429,"message":"You exceeded your current quota, please check your plan and billing details.","status":"RESOURCE_EXHAUSTED","details":[{"@type":"type.googleapis.com/google.rpc.QuotaFailure","violations":[{"quotaId":"GenerateRequestsPerMinutePerProjectPerModel-FreeTier"}]},{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"0s"}]}}"""), ModelFailureKind.Temporary, 3),
        new("Gemini prepay credits (402)", Client.Gemini, MockReply.Json(402, """{"error":{"code":402,"message":"Insufficient prepaid credit balance.","status":"PAYMENT_REQUIRED"}}"""), ModelFailureKind.OutOfCredit, 1),
        new("Gemini billing precondition (400)", Client.Gemini, MockReply.Json(400, """{"error":{"code":400,"message":"Billing is not enabled for this project.","status":"FAILED_PRECONDITION"}}"""), ModelFailureKind.OutOfCredit, 1),
        new("Gemini key not valid (400)", Client.Gemini, MockReply.Json(400, """{"error":{"code":400,"message":"API key not valid. Please pass a valid API key.","status":"INVALID_ARGUMENT","details":[{"@type":"type.googleapis.com/google.rpc.ErrorInfo","reason":"API_KEY_INVALID","domain":"googleapis.com"}]}}"""), ModelFailureKind.KeyRejected, 1),
        new("Gemini leaked key (403)", Client.Gemini, MockReply.Json(403, """{"error":{"code":403,"message":"Your API key was reported as leaked. Please use another API key.","status":"PERMISSION_DENIED"}}"""), ModelFailureKind.KeyRejected, 1),
        new("Gemini no access (403)", Client.Gemini, MockReply.Json(403, """{"error":{"code":403,"message":"Caller lacks access to this resource.","status":"PERMISSION_DENIED"}}"""), ModelFailureKind.ModelUnavailable, 1),
        new("Gemini unknown model (404)", Client.Gemini, MockReply.Json(404, """{"error":{"code":404,"message":"models/gemini-9-pro is not found for API version v1beta, or is not supported for generateContent.","status":"NOT_FOUND"}}"""), ModelFailureKind.ModelUnavailable, 1),
        new("Gemini overloaded (503)", Client.Gemini, MockReply.Json(503, """{"error":{"code":503,"message":"The model is overloaded. Please try again later.","status":"UNAVAILABLE"}}"""), ModelFailureKind.Temporary, 3),
        new("OpenRouter no credits (402)", Client.OpenRouter, MockReply.Json(402, """{"error":{"code":402,"message":"Insufficient credits. Add more using https://openrouter.ai/settings/credits"}}"""), ModelFailureKind.OutOfCredit, 1),
        new("OpenRouter moderation (403)", Client.OpenRouter, MockReply.Json(403, """{"error":{"code":403,"message":"Your input was flagged for moderation.","metadata":{"reasons":["violence"],"flagged_input":"...","provider_name":"OpenAI","model_slug":"openai/gpt-6"}}}"""), ModelFailureKind.Blocked, 1),
        new("OpenRouter rate limit (429)", Client.OpenRouter, MockReply.Json(429, """{"error":{"code":429,"message":"Rate limit exceeded","metadata":{"error_type":"rate_limit_exceeded","provider_code":"rate_limited"}}}""", new() { ["retry-after"] = "0" }), ModelFailureKind.Temporary, 3),
        new("OpenRouter model down (502)", Client.OpenRouter, MockReply.Json(502, """{"error":{"code":502,"message":"Provider returned error"}}"""), ModelFailureKind.Temporary, 3),
        new("OpenRouter error after the 200", Client.OpenRouter, MockReply.Sse("data: {\"id\":\"gen-1\",\"object\":\"chat.completion.chunk\",\"error\":{\"code\":402,\"message\":\"Insufficient credits\"},\"choices\":[{\"index\":0,\"delta\":{\"content\":\"\"},\"finish_reason\":\"error\"}]}\n\n"), ModelFailureKind.OutOfCredit, 1),
        new("Groq unknown model (404)", Client.Groq, MockReply.Json(404, """{"error":{"message":"The model `llama-9` does not exist or you do not have access to it.","type":"invalid_request_error","code":"model_not_found"}}"""), ModelFailureKind.ModelUnavailable, 1),
        new("Groq too large (413)", Client.Groq, MockReply.Json(413, """{"error":{"message":"Request too large for model.","type":"tokens","code":"rate_limit_exceeded"}}"""), ModelFailureKind.TooLarge, 1),
        new("Groq flex at capacity (498)", Client.Groq, MockReply.Json(498, """{"error":{"message":"Flex tier capacity exceeded.","type":"capacity_exceeded"}}"""), ModelFailureKind.Temporary, 3),
        new("Ollama model not pulled (404)", Client.Ollama, MockReply.Json(404, """{"error":"model 'qwen3:4b' not found, try pulling it first"}"""), ModelFailureKind.ModelUnavailable, 1),
        new("Ollama not running", Client.Ollama, new MockReply(status: 200, failure: new HttpRequestException(HttpRequestError.ConnectionError, "Could not connect to the server.")), ModelFailureKind.LocalServerDown, 1),
        new("LM Studio nothing loaded", Client.LmStudio, MockReply.Json(404, """{"error":{"message":"No models loaded. Please load a model in the developer page or use the `lms load` command.","type":"invalid_request_error","param":"model","code":"model_not_found"}}"""), ModelFailureKind.LocalServerDown, 1),
    ];

    /// The cases by name, which is what a theory row is (a name shows in the test list; the mock reply doesn't serialize).
    public static TheoryData<string> CaseNames => new(Cases.Select(c => c.Name));

    private static IAsyncEnumerable<ChatEvent> Stream(Client client, MockServer server, RetryPolicy retry)
    {
        Func<Task<string>> key = () => Task.FromResult("test-key");
        switch (client)
        {
            case Client.Anthropic:
                return new AnthropicClient(
                    new AnthropicClient.ConfigurationType(key, server.BaseURL, idleTimeout: 5, retryPolicy: retry),
                    server.Transport, providerName: "anthropic-talker").Stream(ChatRequest.Talker());
            case Client.Gemini:
                return new GeminiClient(
                    new GeminiClient.ConfigurationType(key, server.BaseURL, idleTimeout: 5, retryPolicy: retry),
                    server.Transport, providerName: "gemini-talker").Stream(ChatRequest.Talker(model: "gemini-3-flash"));
            case Client.OpenAI:
                return new OpenAIResponsesClient(
                    new OpenAIResponsesClient.ConfigurationType(key, server.BaseURL, idleTimeout: 5, retryPolicy: retry),
                    server.Transport, providerName: "openai-talker").Stream(ChatRequest.Talker(model: "gpt-6-luna"));
            default:
                var name = client switch
                {
                    Client.OpenRouter => "openrouter-talker",
                    Client.Groq => "groq-talker",
                    Client.Ollama => "ollama-talker",
                    _ => "lmStudio-talker",
                };
                var local = client == Client.Ollama || client == Client.LmStudio;
                return new OpenAICompatibleClient(
                    new OpenAICompatibleClient.ConfigurationType(
                        baseURL: server.BaseURL, apiKey: local ? null : key, model: "m", idleTimeout: 5, retryPolicy: local ? RetryPolicy.None : retry),
                    server.Transport, providerName: name).Stream(ChatRequest.Talker());
        }
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public async Task EachDocumentedErrorIsSortedAndRetriedOnlyWhenTemporary(string caseName)
    {
        var c = Cases.Single(x => x.Name == caseName);
        var server = new MockServer([c.Reply]);
        var (_, error) = await CollectUntilError(Stream(c.Client, server, QuickRetry));
        var thrown = Assert.IsAssignableFrom<Exception>(error);
        var family = ProviderFamily.Of(c.Client switch
        {
            Client.Anthropic => "anthropic",
            Client.Gemini => "gemini",
            Client.OpenAI => "openai",
            Client.OpenRouter => "openrouter",
            Client.Groq => "groq",
            Client.Ollama => "ollama",
            _ => "lmStudio",
        });
        Assert.True(ModelFailureKind.Classify(thrown, family) == c.Kind, $"{c.Name}: {thrown}");
        var expected = c.Client == Client.Ollama || c.Client == Client.LmStudio ? 1 : c.Requests;
        Assert.True(server.Requests.Count == expected, $"{c.Name}: {server.Requests.Count} requests");
    }

    /// The talker waits at most `RetryPolicy.TalkerWaitCap` (3 s) in all: a `retry-after`
    /// beyond it is not waited for, so the room pauses instead of hanging.
    [Fact]
    public async Task TheTalkerDoesntWaitOutALongRetryAfter()
    {
        var server = new MockServer([Json(
            429, """{"type":"error","error":{"type":"rate_limit_error","message":"Slow down"}}""", new() { ["retry-after"] = "600" })]);
        var start = System.Diagnostics.Stopwatch.GetTimestamp();
        var (_, error) = await CollectUntilError(Stream(Client.Anthropic, server, RetryPolicy.LowLatency));
        Assert.NotNull(error);
        Assert.Single(server.Requests);
        Assert.True(System.Diagnostics.Stopwatch.GetElapsedTime(start) < TimeSpan.FromSeconds(60), "the 600 s retry-after is not waited for");
    }

    [Fact]
    public async Task TheTalkerRetriesAQuickRateLimitTwice()
    {
        var server = new MockServer([Json(
            429, """{"type":"error","error":{"type":"rate_limit_error","message":"Slow down"}}""", new() { ["retry-after"] = "0" })]);
        await CollectUntilError(Stream(Client.Anthropic, server, RetryPolicy.LowLatency));
        Assert.Equal(3, server.Requests.Count);
    }

    [Fact]
    public void TheTotalWaitIsCapped()
    {
        var policy = new RetryPolicy(maxRetries: 5, initialBackoff: 1, maxBackoff: 8, maxRetryAfter: 10, maxTotalWait: 3);
        Assert.Equal(2, policy.Delay(beforeRetry: 0, retryAfter: 2, waited: 0));
        Assert.Null(policy.Delay(beforeRetry: 1, retryAfter: 2, waited: 2));  // 2 + 2 is past the 3 s cap
        var shortened = policy.Delay(beforeRetry: 2, retryAfter: null, waited: 2.5);
        Assert.True(shortened <= 0.5, "a computed backoff is shortened to fit");
        Assert.Null(policy.Delay(beforeRetry: 3, retryAfter: null, waited: 3));
        Assert.Equal(RetryPolicy.TalkerWaitCap, RetryPolicy.LowLatency.MaxTotalWait);
        Assert.Equal(3, RetryPolicy.TalkerWaitCap);
    }
}
