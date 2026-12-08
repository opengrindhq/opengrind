using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// `ChatModel` for OpenAI's Responses API (`POST /v1/responses`, SSE) with an API key.
/// Durable system messages are developer messages, turn-scoped ones are folded, cache
/// breakpoints become `prompt_cache_breakpoint`s, effort is `reasoning.effort`, structured
/// output is a strict `text.format` json_schema, and nothing is stored (`store: false`).
/// Reasons and unverified points: docs/mac/modules/llm.md § OpenAI.
public sealed class OpenAIResponsesClient : IChatModel
{
    public sealed record ConfigurationType
    {
        public Func<Task<string>> ApiKey { get; set; }
        /// The API root including `/v1`; `responses` is appended.
        public Uri BaseURL { get; set; }
        public double IdleTimeout { get; set; }
        public RetryPolicy RetryPolicy { get; set; }
        /// The model's output limit when known (128K for the GPT-6 family); larger requests are
        /// capped to it.
        public int? MaxOutputTokens { get; set; }

        public ConfigurationType(
            Func<Task<string>> apiKey,
            Uri? baseURL = null,
            double idleTimeout = 60, RetryPolicy? retryPolicy = null, int? maxOutputTokens = null)
        {
            ApiKey = apiKey; BaseURL = baseURL ?? new Uri("https://api.openai.com/v1"); IdleTimeout = idleTimeout;
            RetryPolicy = retryPolicy ?? RetryPolicy.Standard; MaxOutputTokens = maxOutputTokens;
        }
    }

    public string ProviderName { get; }
    public ConfigurationType Configuration { get; }
    private readonly HTTPTransport transport;
    private readonly Lock gate = new();
    private readonly OpenAIResponsesWire.Fallbacks fallbacks = new();

    public OpenAIResponsesClient(ConfigurationType configuration, HTTPTransport? transport = null, string providerName = "openai")
    {
        Configuration = configuration;
        this.transport = transport ?? HTTPTransport.Shared;
        ProviderName = providerName;
    }

    /// The GPT-6 models the profile table knows (and their dated snapshots) take pictures. (Swift's static
    /// `acceptsImages(model:)`, which C# can't name like the instance method.)
    public static bool AcceptsImagesFor(string model) => OpenAIModelProfile.IsKnown(model);
    public bool AcceptsImages(string model) => AcceptsImagesFor(model);

    /// What this instance has stopped sending after the API rejected it.
    internal OpenAIResponsesWire.Fallbacks CurrentFallbacks
    {
        get
        {
            lock (gate) return fallbacks with { };
        }
    }

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request) =>
        ChatStream.Run((continuation, cancellationToken) => Run(request, continuation, cancellationToken));

    private async Task Run(ChatRequest request, ChatContinuation continuation, CancellationToken cancellationToken)
    {
        var clock = new Stopwatch();
        var key = await ApiKey();
        var firstByteSent = false;
        double? timeToFirstToken = null;

        await RetryPolicyRunner.WithRetries(Configuration.RetryPolicy, async () =>
        {
            var body = OpenAIResponsesWire.Render(request, CurrentFallbacks, Configuration.MaxOutputTokens);
            var parser = new SSEParser();
            var accumulator = new OpenAIResponsesWire.Accumulator();
            var status = 0;
            var errorBody = new MemoryStream();
            double? retryAfter = null;

            void Consume(List<SSEParser.Event> events)
            {
                foreach (var @event in events)
                {
                    if (@event.Data == "[DONE]") continue;
                    JSONValue json;
                    try
                    {
                        json = JSONValue.Parse(@event.Data);
                    }
                    catch (System.Text.Json.JsonException)
                    {
                        throw new ChatModelError.Decoding($"unparseable stream event: {TextElements.Prefix(@event.Data, 200)}");
                    }
                    var text = accumulator.Handle(json, beforeOutput: timeToFirstToken is null);
                    if (text.Length > 0)
                    {
                        timeToFirstToken ??= clock.Elapsed;
                        continuation.Yield(new ChatEvent.TextDelta(text));
                    }
                }
            }

            try
            {
                await foreach (var chunk in transport.Stream(MakeRequest(body, key), cancellationToken))
                {
                    switch (chunk)
                    {
                        case HTTPTransport.Chunk.Response response:
                            status = (int)response.Value.StatusCode;
                            retryAfter = RetryPolicy.RetryAfter(response.Value);
                            break;
                        case HTTPTransport.Chunk.Data data when status is >= 200 and < 300:
                            if (!firstByteSent)
                            {
                                firstByteSent = true;
                                continuation.Yield(new ChatEvent.FirstByte(clock.Elapsed));
                            }
                            Consume(parser.Feed(data.Value));
                            break;
                        case HTTPTransport.Chunk.Data data:
                            errorBody.Write(data.Value);
                            break;
                    }
                }
            }
            catch (AttemptFailure)
            {
                throw;
            }
            catch (ChatModelError)
            {
                throw;
            }
            catch (Exception error)
            {
                if (error.IsCancellation || cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                throw new AttemptFailure(new AttemptFailure.KindType.Transport(error.Message), beforeOutput: timeToFirstToken is null);
            }
            cancellationToken.ThrowIfCancellationRequested();

            if (!(status is >= 200 and < 300)) throw OpenAIResponsesWire.HttpFailure(status, errorBody.ToArray(), retryAfter);
            Consume(parser.Finish());
            if (accumulator.StopReason is not { } stopReason)
                throw new AttemptFailure(new AttemptFailure.KindType.Transport("stream ended before response.completed"), beforeOutput: timeToFirstToken is null);
            var text = accumulator.Text;
            if (request.JsonSchema is not null && StructuredReply.FirstJSONObject(text) is { } @object) text = @object;
            continuation.Yield(new ChatEvent.Completed(new ChatCompletion(
                text, stopReason, accumulator.Usage,
                totalTime: clock.Elapsed, model: request.Model,
                rawContent: text.Length == 0 ? [] : [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text }],
                timeToFirstToken: timeToFirstToken)));
            return true;
        }, ProviderFamily.Of(ProviderName), failure => FallBack(request, failure), cancellationToken);
    }

    // MARK: - Warm-up

    /// Opens the connection ahead of the first request by listing models (free). Null if it failed.
    public async Task<double?> WarmUp()
    {
        var clock = new Stopwatch();
        var request = HTTPTransport.Request(HttpMethod.Get, Configuration.BaseURL.AppendingPath("models"), Configuration.IdleTimeout);
        try
        {
            HTTPTransport.SetValue(request, "authorization", $"Bearer {await Configuration.ApiKey()}");
        }
        catch (Exception)
        {
        }
        try
        {
            await transport.Send(request);
        }
        catch (Exception)
        {
            return null;
        }
        return clock.Elapsed;
    }

    // MARK: - Helpers

    private async Task<string> ApiKey()
    {
        string? key = null;
        try
        {
            key = await Configuration.ApiKey();
        }
        catch (Exception)
        {
        }
        if (string.IsNullOrEmpty(key)) throw new ChatModelError.MissingAPIKey();
        return key;
    }

    private HttpRequestMessage MakeRequest(JSONValue body, string key)
    {
        var request = HTTPTransport.Request(HttpMethod.Post, Configuration.BaseURL.AppendingPath("responses"), Configuration.IdleTimeout);
        HTTPTransport.SetValue(request, "content-type", "application/json");
        HTTPTransport.SetValue(request, "authorization", $"Bearer {key}");
        HTTPTransport.SetBody(request, Encoding.UTF8.GetBytes(body.CompactText));
        return request;
    }

    /// One step back per rejected field, each at most once per instance, matched on the field
    /// the 400 names (the message plus its `param`): explicit cache breakpoints (models before
    /// GPT-5.6), `reasoning` (a model without it), the json_schema format (a schema the strict
    /// decoder won't take). An unrelated 400 surfaces.
    private bool FallBack(ChatRequest request, AttemptFailure failure)
    {
        if (failure.Status != 400) return false;
        var message = failure.ErrorMessage.ToLowerInvariant();
        lock (gate)
        {
            if (!fallbacks.NoCacheBreakpoints && message.Contains("prompt_cache_breakpoint"))
            {
                fallbacks.NoCacheBreakpoints = true;
                return true;
            }
            if (!fallbacks.NoReasoning && message.Contains("reasoning"))
            {
                fallbacks.NoReasoning = true;
                return true;
            }
            if (request.JsonSchema is not null && !fallbacks.PromptedJSON
                && (message.Contains("schema") || message.Contains("text.format") || message.Contains("json_schema")))
            {
                fallbacks.PromptedJSON = true;
                return true;
            }
            return false;
        }
    }
}
