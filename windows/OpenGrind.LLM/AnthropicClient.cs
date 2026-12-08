using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// `ChatModel` for the Claude Messages API: SSE streaming, prompt caching, mid-conversation
/// system messages with a fallback, structured output, retries, cache priming and
/// connection warm-up. The wire format is documented in docs/mac/modules/llm.md.
public sealed class AnthropicClient : IChatModel
{
    public sealed record ConfigurationType
    {
        /// Returns the API key. Called once per request, so a key changed in the Keychain
        /// takes effect without rebuilding the client.
        public Func<Task<string>> ApiKey { get; set; }
        public Uri BaseURL { get; set; }
        /// Sent as `anthropic-version`.
        public string ApiVersion { get; set; }
        /// Longest silence allowed between bytes of a response (the request's timeout interval).
        /// The API sends `ping` events while a model thinks, so this bounds a stall, not a
        /// long answer.
        public double IdleTimeout { get; set; }
        public RetryPolicy RetryPolicy { get; set; }
        /// Where mid-conversation system messages start. The client moves further along
        /// `SystemMessageMode` by itself when the API rejects the current shape.
        public SystemMessageMode InitialSystemMessageMode { get; set; }
        /// Sent on every request besides the client's own headers (the plan's server asks for
        /// `OpenGrind-Client` and `OpenGrind-Role`). Never overrides a header the client sets.
        public Dictionary<string, string> ExtraHeaders { get; set; }

        public ConfigurationType(
            Func<Task<string>> apiKey,
            Uri? baseURL = null,
            string? apiVersion = null,
            double idleTimeout = 60,
            RetryPolicy? retryPolicy = null,
            SystemMessageMode initialSystemMessageMode = SystemMessageMode.Native,
            Dictionary<string, string>? extraHeaders = null)
        {
            ApiKey = apiKey; BaseURL = baseURL ?? new Uri("https://api.anthropic.com"); ApiVersion = apiVersion ?? DefaultAPIVersion;
            IdleTimeout = idleTimeout; RetryPolicy = retryPolicy ?? RetryPolicy.Standard;
            InitialSystemMessageMode = initialSystemMessageMode;
            ExtraHeaders = extraHeaders ?? [];
        }
    }

    /// The API version this client's wire format was written against.
    public const string DefaultAPIVersion = "2026-10-21";

    public string ProviderName { get; }
    public ConfigurationType Configuration { get; }
    private readonly HTTPTransport transport;
    private readonly Lock gate = new();
    private SystemMessageMode mode;

    public AnthropicClient(ConfigurationType configuration, HTTPTransport? transport = null, string providerName = "anthropic")
    {
        Configuration = configuration;
        this.transport = transport ?? HTTPTransport.Shared;
        ProviderName = providerName;
        mode = configuration.InitialSystemMessageMode;
    }

    /// How this instance currently sends system messages. Moves forward (never back) when
    /// the API rejects the native form; worth logging once per session.
    public SystemMessageMode SystemMessageMode
    {
        get
        {
            lock (gate) return mode;
        }
    }

    /// Every Claude model takes pictures; only the ones the profile table knows are promised. (Swift's static `acceptsImages(model:)`,
    /// which C# can't name like the instance method.)
    public static bool AcceptsImagesFor(string model) => AnthropicModelProfile.Known.ContainsKey(model);
    public bool AcceptsImages(string model) => AcceptsImagesFor(model);

    // MARK: - Streaming

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request) =>
        // Ending the consumer (break, cancel, drop) cancels the work, whose HTTP stream
        // cancels the request: it stops within one read.
        ChatStream.Run((continuation, cancellationToken) => Run(request, continuation, cancellationToken));

    private async Task Run(ChatRequest request, ChatContinuation continuation, CancellationToken cancellationToken)
    {
        var clock = new Stopwatch();
        var key = await ApiKey();
        var firstByteSent = false;
        double? timeToFirstToken = null;

        await RetryPolicyRunner.WithRetries(Configuration.RetryPolicy, async () =>
        {
            var rendered = AnthropicWire.Render(request, SystemMessageMode, new AnthropicWire.Shape.Streaming());
            var parser = new SSEParser();
            var accumulator = new AnthropicStreamAccumulator();
            var status = 0;
            var errorBody = new MemoryStream();
            double? retryAfter = null;

            void Consume(List<SSEParser.Event> events)
            {
                foreach (var @event in events)
                {
                    try
                    {
                        if (accumulator.Handle(@event) is { } text)
                        {
                            timeToFirstToken ??= clock.Elapsed;
                            continuation.Yield(new ChatEvent.TextDelta(text));
                        }
                    }
                    catch (AnthropicStreamAccumulator.StreamError error)
                    {
                        throw new AttemptFailure(
                            new AttemptFailure.KindType.Http(StatusForErrorType(error.Type), error.Type, error.ErrorMessage, null),
                            beforeOutput: timeToFirstToken is null);
                    }
                }
            }

            try
            {
                await foreach (var chunk in transport.Stream(MakeRequest(rendered, key), cancellationToken))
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
            // A cancelled consumer ends the HTTP stream quietly; don't mistake that for a
            // truncated response worth retrying.
            cancellationToken.ThrowIfCancellationRequested();

            if (!(status is >= 200 and < 300)) throw HttpFailure(status, errorBody.ToArray(), retryAfter);
            Consume(parser.Finish());
            if (!(accumulator.Finished || accumulator.StopReason is not null))
                throw new AttemptFailure(new AttemptFailure.KindType.Transport("stream ended before message_stop"), beforeOutput: timeToFirstToken is null);
            continuation.Yield(new ChatEvent.Completed(new ChatCompletion(
                accumulator.Text, accumulator.StopReason ?? ChatCompletion.StopReasonType.Other, accumulator.Usage,
                totalTime: clock.Elapsed, model: accumulator.Model ?? request.Model, rawContent: accumulator.Content,
                timeToFirstToken: timeToFirstToken)));
            return true;
        }, ProviderFamily.Of(ProviderName), failure => Escalate(request, failure), cancellationToken);
    }

    // MARK: - Cache priming and warm-up

    /// Writes the prompt cache for `request`'s prefix before it is needed, so the first
    /// real talker turn reads it instead of paying the cold prefill.
    ///
    /// Sends the request without streaming and with `max_tokens: 0`, which runs prefill and
    /// returns no output (the documented pre-warm). Keep `thinking` and `effort` the same as
    /// the real traffic: both are part of what the cache matches. Structured output is
    /// dropped because `max_tokens: 0` rejects it. Put the breakpoint on the last block the
    /// real requests share (normally the system prompt), not on a placeholder user turn.
    ///
    /// - Returns: The usage of the priming call; `CacheWriteTokens` shows what was written.
    public async Task<Usage> PrimeCache(ChatRequest request, CancellationToken cancellationToken = default)
    {
        var key = await ApiKey();
        var maxTokens = 0;
        return await RetryPolicyRunner.WithRetries(Configuration.RetryPolicy, async () =>
        {
            var rendered = AnthropicWire.Render(request, SystemMessageMode, new AnthropicWire.Shape.PrimeCache(maxTokens));
            var (response, body) = await Send(MakeRequest(rendered, key), cancellationToken);
            var status = (int)response.StatusCode;
            if (!(status is >= 200 and < 300)) throw HttpFailure(status, body, RetryPolicy.RetryAfter(response));
            JSONValue? usage = null;
            try
            {
                usage = JSONValue.Parse(Encoding.UTF8.GetString(body))["usage"];
            }
            catch (System.Text.Json.JsonException)
            {
            }
            if (usage is null) throw new ChatModelError.Decoding("cache priming response has no usage");
            return new Usage(
                inputTokens: (int)(usage["input_tokens"]?.IntValue ?? 0),
                outputTokens: (int)(usage["output_tokens"]?.IntValue ?? 0),
                cacheReadTokens: (int)(usage["cache_read_input_tokens"]?.IntValue ?? 0),
                cacheWriteTokens: (int)(usage["cache_creation_input_tokens"]?.IntValue ?? 0));
        }, ProviderFamily.Of(ProviderName), failure =>
        {
            if (Escalate(request, failure)) return true;
            // `max_tokens: 0` is documented, but if some deployment refuses it, the older
            // workaround (one output token) still writes the cache.
            if (maxTokens == 0 && failure.Status == 400 && failure.ErrorMessage.Contains("max_tokens", StringComparison.Ordinal))
            {
                maxTokens = 1;
                return true;
            }
            return false;
        }, cancellationToken);
    }

    /// Opens the TLS + HTTP/2 connection to the API host ahead of the first real request by
    /// listing one model (free, no tokens). The response is ignored; the connection stays in
    /// the shared client's pool for the talker to reuse.
    ///
    /// - Returns: How long the round trip took, or null if it failed (offline, bad key).
    ///   Useful as a network baseline for latency logs.
    public async Task<double?> WarmUp()
    {
        var clock = new Stopwatch();
        var url = new UriBuilder(Endpoint("v1/models")) { Query = "limit=1" }.Uri;
        var request = HTTPTransport.Request(HttpMethod.Get, url, Configuration.IdleTimeout);
        HTTPTransport.SetValue(request, "anthropic-version", Configuration.ApiVersion);
        try
        {
            HTTPTransport.SetValue(request, "x-api-key", await Configuration.ApiKey());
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

    private Uri Endpoint(string path) => Configuration.BaseURL.AppendingPath(path);

    private HttpRequestMessage MakeRequest(AnthropicWire.Rendered rendered, string key)
    {
        var request = HTTPTransport.Request(HttpMethod.Post, Endpoint("v1/messages"), Configuration.IdleTimeout);
        HTTPTransport.SetValue(request, "content-type", "application/json");
        HTTPTransport.SetValue(request, "x-api-key", key);
        HTTPTransport.SetValue(request, "anthropic-version", Configuration.ApiVersion);
        foreach (var (name, value) in Configuration.ExtraHeaders)
        {
            if (HTTPTransport.Value(request, name) is null) HTTPTransport.SetValue(request, name, value);
        }
        if (rendered.Betas.Count > 0) HTTPTransport.SetValue(request, "anthropic-beta", string.Join(",", rendered.Betas));
        HTTPTransport.SetBody(request, rendered.Data);
        return request;
    }

    private async Task<(HttpResponseMessage, byte[])> Send(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await transport.Send(request, cancellationToken);
        }
        catch (Exception error)
        {
            if (error.IsCancellation || cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
            throw new AttemptFailure(new AttemptFailure.KindType.Transport(error.Message), beforeOutput: true);
        }
    }

    /// Moves to a more conservative system-message shape when a 400 says the current one
    /// isn't supported. Returns true if the request should be repeated in the new shape.
    private bool Escalate(ChatRequest request, AttemptFailure failure)
    {
        if (failure.Status != 400) return false;
        var message = failure.ErrorMessage.ToLowerInvariant();
        var hasSystem = request.Messages.Any(m => m.Role == ChatMessage.RoleType.System);
        var hasTurnScoped = request.Messages.Any(m => m.Role == ChatMessage.RoleType.System && m.TurnScoped);

        SystemMessageMode target;
        if (hasSystem && message.Contains("system") && message.Contains("role"))
        {
            // e.g. "role 'system' is not supported on this model"
            target = SystemMessageMode.FoldAll;
        }
        else if (hasTurnScoped && (message.Contains("clear_at") || message.Contains(AnthropicWire.ClearAtBeta)))
        {
            // e.g. "Unexpected value(s) `mid-conversation-system-clear-at-2026-08-21` for the
            // `anthropic-beta` header." when the beta isn't enabled for the organization.
            target = SystemMessageMode.FoldTurnScoped;
        }
        else
        {
            return false;
        }
        lock (gate)
        {
            if (!(mode < target)) return false;
            mode = target;
            return true;
        }
    }

    /// The HTTP status matching an error type, for errors that arrive inside a 200 stream.
    internal static int StatusForErrorType(string? type) => type switch
    {
        "invalid_request_error" => 400,
        "authentication_error" => 401,
        "billing_error" => 402,
        "permission_error" => 403,
        "not_found_error" => 404,
        "request_too_large" => 413,
        "rate_limit_error" => 429,
        "overloaded_error" => 529,
        _ => 500,
    };

    /// Maps an error response (`{"type":"error","error":{"type","message"}}`) to a failure.
    internal static AttemptFailure HttpFailure(int status, byte[] body, double? retryAfter)
    {
        var text = Encoding.UTF8.GetString(body);
        JSONValue? json = null;
        try
        {
            json = JSONValue.Parse(text);
        }
        catch (System.Text.Json.JsonException)
        {
        }
        // The plan's server sends `{error: {code, message}}` with no type: its code stands in.
        var type = json?["error"]?["type"]?.StringValue ?? json?["error"]?["code"]?.StringValue;
        var message = json?["error"]?["message"]?.StringValue
            ?? (text.Length == 0 ? HttpStatusText.Localized(status) : TextElements.Prefix(text, 500));
        // The monthly spend cap is a `rate_limit_error` 429 like any rate limit; only
        // `details.error_code` tells it apart, and retrying it fails until next month.
        if (json?["error"]?["details"]?["error_code"]?.StringValue is { } code && !message.Contains(code, StringComparison.Ordinal))
            message += $" ({code})";
        return new AttemptFailure(new AttemptFailure.KindType.Http(status, type, message, retryAfter), beforeOutput: true);
    }
}
