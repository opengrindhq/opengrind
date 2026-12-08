using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// `ChatModel` for servers that speak the OpenAI chat-completions protocol: local ones
/// (`mlx_lm.server`, LM Studio, Ollama) and hosted ones with a key (OpenRouter,
/// Groq, a custom URL).
///
/// These servers know nothing of Claude's request features, so the client maps what has
/// an equivalent and degrades the rest: system blocks become one leading system message,
/// mid-conversation system messages are folded into user turns, provider-native blocks
/// are dropped, cache breakpoints and thinking settings are ignored (the server's own
/// prefix cache works as long as the prompt prefix is byte-identical).
///
/// Structured output: by default the JSON schema goes into the system prompt as well as into
/// `response_format`, because `mlx_lm.server` 0.32 accepts `response_format` and ignores it
/// without an error, so a model that is only sent the field never sees the schema
/// (`ConfigurationType.SchemaInPrompt`).
public sealed class OpenAICompatibleClient : IChatModel
{
    /// Sampling parameters for every request. A null field isn't sent, which leaves the
    /// server's default: for `mlx_lm.server` that is greedy decoding (temperature 0), which
    /// made a small talker repeat itself verbatim.
    public sealed record Sampling
    {
        public double? Temperature { get; set; }
        /// Nucleus sampling, `top_p`.
        public double? TopP { get; set; }
        /// Sent as a top-level `top_k`, the field `extraBody` would otherwise carry: it isn't
        /// in the OpenAI protocol, but servers built for local models (`mlx_lm.server`,
        /// llama.cpp, vLLM) take it there, and the official API is never this client's target.
        public int? TopK { get; set; }

        public Sampling(double? temperature = null, double? topP = null, int? topK = null)
        {
            Temperature = temperature; TopP = topP; TopK = topK;
        }

        /// Send nothing; the server decides.
        public static readonly Sampling ServerDefault = new();
        /// Qwen's recommendation for Qwen3 Instruct models (temperature 0.7, top-p 0.8, top-k 20).
        public static readonly Sampling Qwen3Instruct = new(temperature: 0.7, topP: 0.8, topK: 20);
    }

    /// How a server takes a reasoning setting. Local servers get none (a model's thinking
    /// switch is a chat-template argument there, sent with `extraBody`).
    public sealed record Reasoning
    {
        public enum StyleType
        {
            /// Top-level `reasoning_effort` (Groq).
            ReasoningEffort,
            /// `reasoning: {"effort": …}` (OpenRouter).
            ReasoningObject,
        }

        public StyleType Style { get; set; }
        public ReasoningLevels Levels { get; set; }

        public Reasoning(StyleType style, ReasoningLevels levels)
        {
            Style = style; Levels = levels;
        }

        /// Swift's synthesized `==`: the levels by content.
        public bool Equals(Reasoning? other) => other is not null && Style == other.Style && Levels.Equals(other.Levels);

        public override int GetHashCode() => HashCode.Combine(Style, Levels);
    }

    public sealed record ConfigurationType
    {
        /// The API root including the version segment, as OpenAI SDKs expect it:
        /// `http://127.0.0.1:8080/v1` (mlx_lm.server), `http://127.0.0.1:1234/v1` (LM Studio),
        /// `http://127.0.0.1:11434/v1` (Ollama). `chat/completions` is appended.
        public Uri BaseURL { get; set; }
        /// Sent as a bearer token when set; local servers usually need none.
        public Func<Task<string>>? ApiKey { get; set; }
        /// Sent instead of `ChatRequest.Model`, which holds a Claude model ID when the
        /// engine is configured for Claude and the local server is swapped in.
        public string? Model { get; set; }
        /// Longest silence between bytes. Generous: a cold local model can take many
        /// seconds to prefill a long system prompt before the first token.
        public double IdleTimeout { get; set; }
        public RetryPolicy RetryPolicy { get; set; }
        /// Ask for a final usage chunk (`stream_options.include_usage`).
        public bool IncludeUsage { get; set; }
        /// The chat template opens `<think>` itself, so the output starts mid-thought.
        public bool OutputStartsInsideThink { get; set; }
        /// Extra top-level request fields for server- or model-specific switches, e.g.
        /// `["chat_template_kwargs": ["enable_thinking": false]]`. Never overrides a field
        /// the client sets.
        public Dictionary<string, JSONValue> ExtraBody { get; set; }
        /// Temperature, top-p and top-k for every request. Nothing by default; OpenGrind's
        /// settings give local roles Qwen3 Instruct's values (`ChatModelFactory`).
        public Sampling Sampling { get; set; }
        /// Describe a structured-output request's JSON schema in the system prompt as well as
        /// sending `response_format`. On by default: a server that ignores `response_format`
        /// (mlx_lm.server 0.32) otherwise leaves the model guessing at the fields. Off trusts
        /// the server's constrained decoding alone and saves the schema's prompt tokens; the
        /// schema still goes into the prompt if the server rejects `response_format`.
        public bool SchemaInPrompt { get; set; }
        /// Sent from the request's thinking mode and effort when set. A 4xx naming
        /// "reasoning" stops it being sent by this instance.
        public Reasoning? Reasoning { get; set; }
        /// The model's output limit when known (Groq's Qwen3.8 27B stops at 16,384); requests
        /// asking for more are capped to it rather than refused.
        public int? MaxOutputTokens { get; set; }
        /// Sent on every request besides the client's own headers (the plan's server asks for
        /// `OpenGrind-Client` and `OpenGrind-Role`). Never overrides a header the client sets.
        public Dictionary<string, string> ExtraHeaders { get; set; }

        public ConfigurationType(
            Uri? baseURL = null,
            Func<Task<string>>? apiKey = null,
            string? model = null,
            double idleTimeout = 120,
            RetryPolicy? retryPolicy = null,
            bool includeUsage = true,
            bool outputStartsInsideThink = false,
            Dictionary<string, JSONValue>? extraBody = null,
            Sampling? sampling = null,
            bool schemaInPrompt = true,
            Reasoning? reasoning = null,
            int? maxOutputTokens = null,
            Dictionary<string, string>? extraHeaders = null)
        {
            BaseURL = baseURL ?? new Uri("http://127.0.0.1:8080/v1"); ApiKey = apiKey; Model = model; IdleTimeout = idleTimeout;
            RetryPolicy = retryPolicy ?? RetryPolicy.None; IncludeUsage = includeUsage;
            OutputStartsInsideThink = outputStartsInsideThink; ExtraBody = extraBody ?? [];
            Sampling = sampling ?? OpenAICompatibleClient.Sampling.ServerDefault; SchemaInPrompt = schemaInPrompt;
            Reasoning = reasoning; MaxOutputTokens = maxOutputTokens;
            ExtraHeaders = extraHeaders ?? [];
        }
    }

    public string ProviderName { get; }
    public ConfigurationType Configuration { get; }
    private readonly HTTPTransport transport;
    private readonly Lock gate = new();
    private bool schemaUnsupported;
    private bool reasoningUnsupported;

    public OpenAICompatibleClient(ConfigurationType configuration, HTTPTransport? transport = null, string providerName = "local")
    {
        Configuration = configuration;
        this.transport = transport ?? HTTPTransport.Shared;
        ProviderName = providerName;
    }

    /// True once the server has rejected `response_format`; from then on this instance stops
    /// sending it and relies on the schema in the system prompt (even with `schemaInPrompt`
    /// off) and on extracting the JSON from the text.
    public bool UsesPromptedJSON
    {
        get
        {
            lock (gate) return schemaUnsupported;
        }
    }

    /// A local or hosted server's model may be anything, so no picture is ever sent (the protocol's default).
    public bool AcceptsImages(string model) => false;

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request) =>
        ChatStream.Run((continuation, cancellationToken) => Run(request, continuation, cancellationToken));

    private async Task Run(ChatRequest request, ChatContinuation continuation, CancellationToken cancellationToken)
    {
        var clock = new Stopwatch();
        string? key = null;
        if (Configuration.ApiKey is { } provider) key = await provider();
        var firstByteSent = false;
        double? timeToFirstToken = null;

        await RetryPolicyRunner.WithRetries(Configuration.RetryPolicy, async () =>
        {
            bool rejectedSchema;
            bool reasoningOff;
            lock (gate)
            {
                rejectedSchema = schemaUnsupported;
                reasoningOff = reasoningUnsupported;
            }
            var urlRequest = MakeRequest(Render(request, serverRejectedSchema: rejectedSchema, sendReasoning: !reasoningOff), key);
            var parser = new SSEParser();
            var filter = new ThinkTagFilter(startsInside: Configuration.OutputStartsInsideThink);
            var visible = new StringBuilder();
            string? finishReason = null;
            var sawDone = false;
            var usage = new Usage();
            var status = 0;
            var errorBody = new MemoryStream();
            double? retryAfter = null;

            void Deliver(string text)
            {
                if (text.Length == 0) return;
                timeToFirstToken ??= clock.Elapsed;
                visible.Append(text);
                continuation.Yield(new ChatEvent.TextDelta(text));
            }

            void Consume(List<SSEParser.Event> events)
            {
                foreach (var @event in events)
                {
                    if (@event.Data == "[DONE]") { sawDone = true; continue; }
                    JSONValue json;
                    try
                    {
                        json = JSONValue.Parse(@event.Data);
                    }
                    catch (System.Text.Json.JsonException)
                    {
                        throw new ChatModelError.Decoding($"unparseable stream chunk: {TextElements.Prefix(@event.Data, 200)}");
                    }
                    if (json["error"] is { } error)
                    {
                        // OpenRouter reports a failure after the 200 as a chunk whose `error.code`
                        // is the status it stands for.
                        var code = error["code"]?.IntValue;
                        var errorStatus = code is >= 400 and < 600 ? (int)code.Value : 500;
                        throw new AttemptFailure(
                            new AttemptFailure.KindType.Http(errorStatus, ErrorType(error), ErrorMessage(error) ?? @event.Data, null),
                            beforeOutput: timeToFirstToken is null);
                    }
                    var choice = json["choices"]?.ArrayValue?.FirstOrDefault();
                    // `reasoning_content` / `reasoning` deltas (LM Studio, Ollama, vLLM) are
                    // the model's thinking, split out by the server: never spoken.
                    if (choice?["delta"]?["content"]?.StringValue is { } content) Deliver(filter.Feed(content));
                    if (choice?["finish_reason"]?.StringValue is { } reason) finishReason = reason;
                    if (json["usage"] is { } u && u.ObjectValue is not null) usage = ToUsage(u);
                }
            }

            try
            {
                await foreach (var chunk in transport.Stream(urlRequest, cancellationToken))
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

            if (!(status is >= 200 and < 300)) throw HttpFailure(status, errorBody.ToArray(), retryAfter);
            Consume(parser.Finish());
            Deliver(filter.Finish());
            if (!(sawDone || finishReason is not null))
                throw new AttemptFailure(new AttemptFailure.KindType.Transport("stream ended before [DONE]"), beforeOutput: timeToFirstToken is null);

            var text = visible.ToString();
            if (request.JsonSchema is not null && StructuredReply.FirstJSONObject(text) is { } @object) text = @object;
            continuation.Yield(new ChatEvent.Completed(new ChatCompletion(
                text, ToStopReason(finishReason), usage,
                totalTime: clock.Elapsed, model: Configuration.Model ?? request.Model,
                rawContent: text.Length == 0 ? [] : [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text }],
                timeToFirstToken: timeToFirstToken)));
            return true;
        }, ProviderFamily.Of(ProviderName),
        failure => StopSendingReasoning(request, failure) || FallBackToPromptedJSON(request, failure), cancellationToken);
    }

    // MARK: - Request

    internal JSONValue Render(ChatRequest request, bool serverRejectedSchema, bool sendReasoning = true)
    {
        var systemParts = request.System.Select(b => b.Text).Where(t => t.Length > 0).ToList();
        if (request.JsonSchema is { } schema && (Configuration.SchemaInPrompt || serverRejectedSchema))
        {
            var schemaText = schema.CompactText;
            // A caller that already put the schema in the prompt (the CLI did, before this
            // client did it itself) shouldn't pay for it twice.
            if (!systemParts.Any(p => p.Contains(schemaText, StringComparison.Ordinal)))
                systemParts.Add(SchemaInstruction(schemaText));
        }
        var messages = new List<JSONValue>();
        if (systemParts.Count > 0)
        {
            messages.Add(new Dictionary<string, JSONValue> { ["role"] = "system", ["content"] = string.Join("\n\n", systemParts) });
        }
        foreach (var message in SystemMessageFolding.Fold(SystemMessageFolding.WireMessages(request.Messages), SystemMessageMode.FoldAll))
        {
            JSONValue role = message.Role == ChatMessage.RoleType.Assistant ? "assistant" : "user";
            var hasImage = message.Blocks.Any(b => b.Content is ContentBlock.Image);
            if (hasImage && message.Role == ChatMessage.RoleType.User)
            {
                // Content parts only when there is a picture: the vision form, which only a
                // server for a vision model would be sent (`AcceptsImages` is false here).
                var parts = new List<JSONValue>();
                foreach (var block in message.Blocks)
                {
                    if (block.Content is ContentBlock.Image image)
                    {
                        parts.Add(new Dictionary<string, JSONValue>
                        {
                            ["type"] = "image_url",
                            ["image_url"] = new Dictionary<string, JSONValue>
                            {
                                ["url"] = $"data:{image.MediaType};base64,{Convert.ToBase64String(image.Data)}",
                            },
                        });
                        continue;
                    }
                    var blockText = SystemMessageFolding.PlainText([block.Content]);
                    if (blockText.Length > 0) parts.Add(new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = blockText });
                }
                messages.Add(new Dictionary<string, JSONValue> { ["role"] = role, ["content"] = parts });
                continue;
            }
            // Plain string content: several local chat templates can't render content arrays.
            var text = string.Join("\n\n",
                message.Blocks.Select(b => SystemMessageFolding.PlainText([b.Content])).Where(t => t.Length > 0));
            messages.Add(new Dictionary<string, JSONValue> { ["role"] = role, ["content"] = text });
        }

        var body = new Dictionary<string, JSONValue>
        {
            ["model"] = Configuration.Model ?? request.Model,
            ["messages"] = messages,
            ["stream"] = true,
            ["max_tokens"] = (long)(Configuration.MaxOutputTokens is { } cap ? Math.Min(cap, request.MaxTokens) : request.MaxTokens),
        };
        if (sendReasoning && Configuration.Reasoning is { } reasoning
            && reasoning.Levels.Value(request.Thinking, request.Effort) is { } value)
        {
            switch (reasoning.Style)
            {
                case Reasoning.StyleType.ReasoningEffort: body["reasoning_effort"] = value; break;
                case Reasoning.StyleType.ReasoningObject: body["reasoning"] = new Dictionary<string, JSONValue> { ["effort"] = value }; break;
            }
        }
        if (request.StopSequences.Count > 0) body["stop"] = request.StopSequences.Select(s => (JSONValue)s).ToList();
        if (Configuration.IncludeUsage) body["stream_options"] = new Dictionary<string, JSONValue> { ["include_usage"] = true };
        var sampling = Configuration.Sampling;
        if (sampling.Temperature is { } temperature) body["temperature"] = temperature;
        if (sampling.TopP is { } topP) body["top_p"] = topP;
        if (sampling.TopK is { } topK) body["top_k"] = (long)topK;
        if (request.JsonSchema is { } jsonSchema && !serverRejectedSchema)
        {
            body["response_format"] = new Dictionary<string, JSONValue>
            {
                ["type"] = "json_schema",
                ["json_schema"] = new Dictionary<string, JSONValue> { ["name"] = "response", ["schema"] = jsonSchema, ["strict"] = true },
            };
        }
        foreach (var (field, extra) in Configuration.ExtraBody) body.TryAdd(field, extra);
        return body;
    }

    /// The system-prompt paragraph that asks for JSON matching `schemaText`. The thinker and
    /// report prompts don't list their fields (they rely on structured output), so without it
    /// an unconstrained model can only guess them.
    internal static string SchemaInstruction(string schemaText) =>
        "Respond with one JSON object and nothing else: no prose before or after it, no code fences. "
        + "It must conform to this JSON Schema (every property is required; use null where the schema "
        + $"allows it):\n{schemaText}";

    private HttpRequestMessage MakeRequest(JSONValue body, string? key)
    {
        var request = HTTPTransport.Request(HttpMethod.Post, Configuration.BaseURL.AppendingPath("chat/completions"), Configuration.IdleTimeout);
        HTTPTransport.SetValue(request, "content-type", "application/json");
        if (!string.IsNullOrEmpty(key)) HTTPTransport.SetValue(request, "authorization", $"Bearer {key}");
        foreach (var (name, value) in Configuration.ExtraHeaders)
        {
            if (HTTPTransport.Value(request, name) is null) HTTPTransport.SetValue(request, name, value);
        }
        HTTPTransport.SetBody(request, Encoding.UTF8.GetBytes(body.CompactText));
        return request;
    }

    /// Stops sending the reasoning setting once a client error names it (a model that takes
    /// none, or not the level sent). Checked before the schema fallback, whose match is broad.
    private bool StopSendingReasoning(ChatRequest request, AttemptFailure failure)
    {
        if (Configuration.Reasoning is null || failure.Status is not { } status || !(status is >= 400 and < 500)
            || !failure.ErrorMessage.ToLowerInvariant().Contains("reasoning", StringComparison.Ordinal))
            return false;
        lock (gate)
        {
            if (reasoningUnsupported) return false;
            reasoningUnsupported = true;
            return true;
        }
    }

    /// Switches to prompted JSON when a request carrying `response_format` is rejected as
    /// a client error. Servers word this differently (400 or 422, "unsupported",
    /// "unknown field", a grammar error), so any 4xx that isn't about auth, routing or
    /// rate limits counts, as does any error that names the field.
    private bool FallBackToPromptedJSON(ChatRequest request, AttemptFailure failure)
    {
        if (request.JsonSchema is null || failure.Status is not { } status) return false;
        var message = failure.ErrorMessage.ToLowerInvariant();
        var namesField = message.Contains("response_format") || message.Contains("json_schema");
        var clientError = status is >= 400 and < 500 && !new[] { 401, 403, 404, 408, 429 }.Contains(status);
        if (!(namesField || clientError)) return false;
        lock (gate)
        {
            if (schemaUnsupported) return false;
            schemaUnsupported = true;
            return true;
        }
    }

    // MARK: - Response mapping

    internal static ChatCompletion.StopReasonType ToStopReason(string? finishReason) => finishReason switch
    {
        // The protocol reports a matched stop sequence as "stop" too.
        "stop" => ChatCompletion.StopReasonType.EndTurn,
        "length" => ChatCompletion.StopReasonType.MaxTokens,
        "content_filter" => ChatCompletion.StopReasonType.Refusal,
        _ => ChatCompletion.StopReasonType.Other,
    };

    /// `prompt_tokens` includes cached tokens; Claude's `input_tokens` doesn't. Mapped to
    /// Claude's meaning so cost and cache accounting read the same for both providers.
    internal static Usage ToUsage(JSONValue json)
    {
        var prompt = (int)(json["prompt_tokens"]?.IntValue ?? 0);
        var cached = (int)(json["prompt_tokens_details"]?["cached_tokens"]?.IntValue ?? 0);
        return new Usage(inputTokens: Math.Max(0, prompt - cached), outputTokens: (int)(json["completion_tokens"]?.IntValue ?? 0),
                         cacheReadTokens: cached);
    }

    /// Error bodies vary: OpenAI and LM Studio `{"error": {"message", "type", "code"}}`,
    /// Ollama `{"error": "message"}`, FastAPI-based servers `{"detail": …}`.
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
        var error = json?["error"];
        var message = (error is { } e ? ErrorMessage(e) : null) ?? (json?["detail"] is { } detail ? Describe(detail) : null)
            ?? json?["message"]?.StringValue
            ?? (text.Length == 0 ? HttpStatusText.Localized(status) : TextElements.Prefix(text, 500));
        return new AttemptFailure(
            new AttemptFailure.KindType.Http(status, error is { } t ? ErrorType(t) : null, message, retryAfter),
            beforeOutput: true);
    }

    /// The most specific name the body gives the error: OpenAI's and Groq's `code`
    /// (`insufficient_quota`, `rate_limit_exceeded`, `model_not_found`: their `type` is only a
    /// category, "tokens" or "invalid_request_error"), else `type`, else OpenRouter's
    /// `metadata.error_type` (its `code` is the HTTP status, a number).
    private static string? ErrorType(JSONValue error) =>
        error["code"]?.StringValue ?? error["type"]?.StringValue ?? error["metadata"]?["error_type"]?.StringValue;

    private static string? ErrorMessage(JSONValue error) => error.StringValue ?? error["message"]?.StringValue;

    private static string Describe(JSONValue json) => json.StringValue ?? json.CompactText;
}
