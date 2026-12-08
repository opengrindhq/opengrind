using OpenGrind.Core;

namespace OpenGrind.LLM.Tests;

/// The plan's server asks for two headers on every call, and answers its own refusals as `{error: {code, message}}` with no type.
public class ExtraHeadersTests
{
    private static readonly Dictionary<string, string> Extra = new() { ["OpenGrind-Client"] = "mac/1.2.3", ["OpenGrind-Role"] = "thinker" };

    private static MockReply Refusal => MockReply.Json(402, """{"error":{"code":"used_up","message":"Used up."}}""");

    private static async Task<Exception?> Drain(IChatModel model, ChatRequest? request = null)
    {
        try
        {
            await foreach (var _ in model.Stream(request ?? ChatRequest.Talker())) { }
            return null;
        }
        catch (Exception error)
        {
            return error;
        }
    }

    [Fact]
    public async Task ClaudeSendsThemAndKeepsItsOwn()
    {
        var server = new MockServer([Refusal]);
        var headers = new Dictionary<string, string>(Extra) { ["x-api-key"] = "must-not-win" };
        var client = new AnthropicClient(
            new AnthropicClient.ConfigurationType(
                () => Task.FromResult("sess"), server.BaseURL, idleTimeout: 5, retryPolicy: RetryPolicy.None, extraHeaders: headers),
            server.Transport);
        var error = await Drain(client);
        var request = Assert.Single(server.Requests);
        Assert.Equal("mac/1.2.3", request.Header("OpenGrind-Client"));
        Assert.Equal("thinker", request.Header("OpenGrind-Role"));
        Assert.Equal("sess", request.Header("x-api-key"));  // a header the client sets is never overridden
        Assert.Equal(new ChatModelError.Http(402, "used_up", "Used up."), error);
    }

    [Fact]
    public async Task ChatSendsThemAndReadsTheCodeAsTheType()
    {
        var server = new MockServer([Refusal]);
        var client = new OpenAICompatibleClient(
            new OpenAICompatibleClient.ConfigurationType(
                server.BaseURL.AppendingPath("v1/ai/chat"), () => Task.FromResult("sess"), model: "m", idleTimeout: 5, extraHeaders: Extra),
            server.Transport);
        var error = await Drain(client);
        var request = Assert.Single(server.Requests);
        Assert.Equal("/v1/ai/chat/chat/completions", request.Url.AbsolutePath);
        Assert.Equal("thinker", request.Header("OpenGrind-Role"));
        Assert.Equal("Bearer sess", request.Header("authorization"));
        Assert.Equal(new ChatModelError.Http(402, "used_up", "Used up."), error);
    }

    [Fact]
    public async Task GeminiSendsThemAndReadsTheCodeAsTheType()
    {
        var server = new MockServer([MockReply.Json(429, """{"error":{"code":"daily_limit","message":"Tomorrow."}}""")]);
        var client = new GeminiClient(
            new GeminiClient.ConfigurationType(
                () => Task.FromResult("sess"), server.BaseURL.AppendingPath("v1/ai/gemini"), idleTimeout: 5, retryPolicy: RetryPolicy.None,
                extraHeaders: Extra),
            server.Transport);
        var error = await Drain(client, ChatRequest.Talker(model: "gemini-3.8-flash"));
        var request = Assert.Single(server.Requests);
        Assert.Equal("/v1/ai/gemini/v1beta/models/gemini-3.8-flash:streamGenerateContent", request.Url.AbsolutePath);
        Assert.Equal("mac/1.2.3", request.Header("OpenGrind-Client"));
        Assert.Equal("sess", request.Header("x-goog-api-key"));
        Assert.Equal(new ChatModelError.Http(429, "daily_limit", "Tomorrow."), error);
    }

    [Fact]
    public async Task NoExtraHeadersChangesNothing()
    {
        var server = new MockServer([Refusal]);
        var client = new AnthropicClient(
            new AnthropicClient.ConfigurationType(() => Task.FromResult("k"), server.BaseURL, idleTimeout: 5, retryPolicy: RetryPolicy.None),
            server.Transport);
        await Drain(client);
        Assert.Null(server.Requests.FirstOrDefault()?.Header("OpenGrind-Client"));
    }
}
