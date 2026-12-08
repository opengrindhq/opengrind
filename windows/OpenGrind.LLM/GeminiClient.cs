using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// `ChatModel` for the Gemini API (`models/{model}:streamGenerateContent?alt=sse`) with an AI
/// Studio key. System messages are folded into user turns, caching is Gemini's implicit
/// prefix cache, structured output is `responseJsonSchema`, thinking is `thinkingLevel` (or a
/// budget on 2.5). Reasons and unverified points: docs/mac/modules/llm.md § Gemini.
public sealed class GeminiClient : IChatModel
{
    public sealed record ConfigurationType
    {
        /// Called once per request; the factory passes the key it read at session start.
        public Func<Task<string>> ApiKey { get; set; }
        public Uri BaseURL { get; set; }
        /// Longest silence between bytes of a response.
        public double IdleTimeout { get; set; }
        public RetryPolicy RetryPolicy { get; set; }
        /// The model's output limit, when known: requests asking for more are capped to it
        /// rather than refused (4 Argon's streaming limit is 65,536).
        public int? MaxOutputTokens { get; set; }
        /// Sent on every request besides the client's own headers (the plan's server asks for
        /// `OpenGrind-Client` and `OpenGrind-Role`). Never overrides a header the client sets.
        public Dictionary<string, string> ExtraHeaders { get; set; }

        public ConfigurationType(
            Func<Task<string>> apiKey,
            Uri? baseURL = null,
            double idleTimeout = 60, RetryPolicy? retryPolicy = null, int? maxOutputTokens = null,
            Dictionary<string, string>? extraHeaders = null)
        {
            ApiKey = apiKey; BaseURL = baseURL ?? new Uri("https://generativelanguage.googleapis.com"); IdleTimeout = idleTimeout;
            RetryPolicy = retryPolicy ?? RetryPolicy.Standard; MaxOutputTokens = maxOutputTokens;
            ExtraHeaders = extraHeaders ?? [];
        }
    }

    public string ProviderName { get; }
    public ConfigurationType Configuration { get; }
    private readonly HTTPTransport transport;
    private readonly Lock gate = new();
    private readonly GeminiWire.Fallbacks fallbacks = new();

    public GeminiClient(ConfigurationType configuration, HTTPTransport? transport = null, string providerName = "gemini")
    {
        Configuration = configuration;
        this.transport = transport ?? HTTPTransport.Shared;
        ProviderName = providerName;
    }

    /// Gemini models are multimodal; only the ones the profile table knows are promised. (Swift's static
    /// `acceptsImages(model:)`, which C# can't name like the instance method.)
    public static bool AcceptsImagesFor(string model) => GeminiModelProfile.Known.ContainsKey(GeminiWire.ModelPath(model));
    public bool AcceptsImages(string model) => AcceptsImagesFor(model);

    /// True once the API has rejected `responseJsonSchema` and the schema travels in the prompt.
    public bool UsesPromptedJSON
    {
        get
        {
            lock (gate) return fallbacks.PromptedJSON;
        }
    }

    /// True once the API has rejected `thinkingConfig` and it is no longer sent.
    public bool SendsThinkingConfig
    {
        get
        {
            lock (gate) return !fallbacks.NoThinkingConfig;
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
            GeminiWire.Fallbacks current;
            lock (gate) current = fallbacks with { };
            var body = GeminiWire.Render(request, current, Configuration.MaxOutputTokens);
            var parser = new SSEParser();
            var accumulator = new GeminiWire.Accumulator();
            var status = 0;
            var errorBody = new MemoryStream();
            double? retryAfter = null;

            void Consume(List<SSEParser.Event> events)
            {
                foreach (var @event in events)
                {
                    JSONValue json;
                    try
                    {
                        json = JSONValue.Parse(@event.Data);
                    }
                    catch (System.Text.Json.JsonException)
                    {
                        throw new ChatModelError.Decoding($"unparseable stream chunk: {TextElements.Prefix(@event.Data, 200)}");
                    }
                    if (json["error"] is not null)
                    {
                        var failure = GeminiWire.Failure(200, Encoding.UTF8.GetBytes(@event.Data), null);
                        failure.BeforeOutput = timeToFirstToken is null;
                        throw failure;
                    }
                    var text = accumulator.Handle(json);
                    if (text.Length > 0)
                    {
                        timeToFirstToken ??= clock.Elapsed;
                        continuation.Yield(new ChatEvent.TextDelta(text));
                    }
                }
            }

            try
            {
                await foreach (var chunk in transport.Stream(MakeRequest(body, request.Model, key), cancellationToken))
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

            if (!(status is >= 200 and < 300)) throw GeminiWire.Failure(status, errorBody.ToArray(), retryAfter);
            Consume(parser.Finish());
            // The stream has no end marker of its own: the last chunk carries the finish reason.
            if (!accumulator.Finished)
                throw new AttemptFailure(new AttemptFailure.KindType.Transport("stream ended without a finish reason"), beforeOutput: timeToFirstToken is null);
            var text = accumulator.Text;
            if (request.JsonSchema is not null && StructuredReply.FirstJSONObject(text) is { } @object) text = @object;
            continuation.Yield(new ChatEvent.Completed(new ChatCompletion(
                text, accumulator.StopReason, accumulator.Usage,
                totalTime: clock.Elapsed, model: request.Model,
                rawContent: text.Length == 0 ? [] : [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text }],
                timeToFirstToken: timeToFirstToken)));
            return true;
        }, ProviderFamily.Of(ProviderName), failure => FallBack(request, failure), cancellationToken);
    }

    // MARK: - Warm-up

    /// Opens the connection ahead of the first request by listing one model (free). Null if it
    /// failed.
    public async Task<double?> WarmUp()
    {
        var clock = new Stopwatch();
        var url = new UriBuilder(Configuration.BaseURL.AppendingPath("v1beta/models")) { Query = "pageSize=1" }.Uri;
        var request = HTTPTransport.Request(HttpMethod.Get, url, Configuration.IdleTimeout);
        try
        {
            HTTPTransport.SetValue(request, "x-goog-api-key", await Configuration.ApiKey());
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

    private HttpRequestMessage MakeRequest(JSONValue body, string model, string key)
    {
        var path = $"v1beta/models/{GeminiWire.ModelPath(model)}:streamGenerateContent";
        Uri url;
        try
        {
            url = new UriBuilder(Configuration.BaseURL.AppendingPath(path)) { Query = "alt=sse" }.Uri;
        }
        catch (UriFormatException)
        {
            throw new ChatModelError.UnsupportedFeature($"model id \"{model}\" can't be put in a URL");
        }
        var request = HTTPTransport.Request(HttpMethod.Post, url, Configuration.IdleTimeout);
        HTTPTransport.SetValue(request, "content-type", "application/json");
        HTTPTransport.SetValue(request, "x-goog-api-key", key);
        foreach (var (name, value) in Configuration.ExtraHeaders)
        {
            if (HTTPTransport.Value(request, name) is null) HTTPTransport.SetValue(request, name, value);
        }
        HTTPTransport.SetBody(request, Encoding.UTF8.GetBytes(body.CompactText));
        return request;
    }

    /// One step back per kind of 400, each at most once per instance: a rejected schema moves
    /// it into the prompt, a rejected thinking setting stops it being sent. Matched on the
    /// field names the error mentions; an unrelated 400 surfaces.
    private bool FallBack(ChatRequest request, AttemptFailure failure)
    {
        if (failure.Status != 400) return false;
        var message = failure.ErrorMessage.ToLowerInvariant();
        lock (gate)
        {
            if (request.JsonSchema is not null && !fallbacks.PromptedJSON
                && (message.Contains("schema") || message.Contains("response_mime_type") || message.Contains("responsemimetype")))
            {
                fallbacks.PromptedJSON = true;
                return true;
            }
            if (!fallbacks.NoThinkingConfig && message.Contains("thinking") && GeminiWire.ThinkingConfig(request) is not null)
            {
                fallbacks.NoThinkingConfig = true;
                return true;
            }
            return false;
        }
    }
}
