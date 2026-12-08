// Ported in part: `ModelFailure`'s `Codable` isn't registered in CoreJson (nothing reads or writes one yet).
using System.Net.Http;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Why a model call failed, in the few kinds a person can act on. What to do differs by kind, not by status code: wait, add credit, pick
/// another model, fix the key, shorten the request, rephrase, or start the server. The wording lives with the providers (OpenGrindSession's
/// `ModelFailureText`); this is only the sorting.
///
/// Only `Temporary` is ever retried, and only on the same model.
[JsonConverter(typeof(RawEnum<ModelFailureKind>))]
public enum ModelFailureKind
{
    /// Rate-limited, overloaded, a 5xx, a timeout or the network: worth trying again soon.
    Temporary,
    /// The account is out of credit, over a spend limit or out of its daily quota.
    OutOfCredit,
    /// This key can't use this model: it doesn't exist, was retired, or isn't allowed.
    ModelUnavailable,
    /// The key is missing, malformed, revoked or not valid for this provider.
    KeyRejected,
    /// The request is bigger than the model's context or the API's size limit.
    TooLarge,
    /// The provider's safety filter blocked the request or the model refused it.
    Blocked,
    /// A server you run isn't answering, or has no model loaded.
    LocalServerDown,
    /// None of the above, or nothing recognisable was sent.
    Unknown,
}

/// The provider behind a client, as far as error bodies differ: the same status means different things at different providers (a Gemini
/// 429 can be a daily quota; a refused connection to a server on this PC means it isn't running).
[JsonConverter(typeof(RawEnum<ProviderFamily>))]
public enum ProviderFamily
{
    Anthropic,
    Gemini,
    [JsonStringEnumMemberName("openai")] OpenAI,
    [JsonStringEnumMemberName("openrouter")] OpenRouter,
    Groq,
    /// Ollama, LM Studio or a custom OpenAI-compatible server.
    Local,
    /// The OpenGrind plan's server (`formats/plan.yaml`), whose own refusals carry an `error.code`.
    Plan,
    Unknown,
}

public static class ProviderFamilyExtensions
{
    extension(ProviderFamily)
    {
        /// From a client's `providerName` ("anthropic-talker", "ollama-report", "local").
        public static ProviderFamily Of(string providerName)
        {
            var prefix = providerName.Split('-', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant() ?? "";
            return prefix switch
            {
                "anthropic" or "claude" => ProviderFamily.Anthropic,
                "gemini" or "google" => ProviderFamily.Gemini,
                "openai" => ProviderFamily.OpenAI,
                "openrouter" => ProviderFamily.OpenRouter,
                "groq" => ProviderFamily.Groq,
                "ollama" or "lmstudio" or "custom" or "local" or "mlx" => ProviderFamily.Local,
                "plan" => ProviderFamily.Plan,
                _ => ProviderFamily.Unknown,
            };
        }
    }
}

/// A failed model call, kept for the screen that has to explain it: which role, which provider and model, what kind of failure, and the
/// server's own words for the "Details" disclosure.
public sealed class ModelFailure : Exception, IEquatable<ModelFailure>
{
    public ChatRequest.PurposeType Purpose { get; set; }
    public ModelFailureKind Kind { get; set; }
    /// The client's `providerName` ("anthropic-talker"); the session maps it to a provider.
    public string ProviderName { get; set; }
    /// The model id that failed.
    public string Model { get; set; }
    /// What the server or the network said, as plain as it came ("HTTP 400 invalid_request_error: Your credit balance is too low…").
    /// Shown only under "Details".
    public string Detail { get; set; }

    /// A class, not a record: a record can't be an `Exception`. Equality is by the five fields, as the Mac's `Hashable` struct has it.
    public ModelFailure(ChatRequest.PurposeType purpose, ModelFailureKind kind, string providerName, string model, string detail) : base(detail)
    {
        Purpose = purpose; Kind = kind; ProviderName = providerName; Model = model; Detail = detail;
    }

    /// Sorts `error` (see `ModelFailureKind.Classify`) and keeps its text.
    public static ModelFailure Of(Exception error, ChatRequest.PurposeType purpose, string providerName, string model) =>
        new(purpose, ModelFailureKind.Classify(error, ProviderFamily.Of(providerName)), providerName, model, DetailOf(error));

    public ProviderFamily Family => ProviderFamily.Of(ProviderName);

    /// The raw text of an error: HTTP status, type and message for a server's answer.
    public static string DetailOf(Exception error)
    {
        if (error is ModelFailure failure) return failure.Detail;
        if (error is ChatModelError chat)
        {
            return chat switch
            {
                ChatModelError.Http http => $"HTTP {http.Status}{(http.Type is { } type ? " " + type : "")}: {http.ErrorMessage}",
                ChatModelError.Transport transport => $"Connection: {transport.Detail}",
                ChatModelError.Decoding decoding => $"Unreadable answer: {decoding.Detail}",
                ChatModelError.UnsupportedFeature unsupported => $"Not supported: {unsupported.Detail}",
                ChatModelError.NoCompletion => "The answer ended before it was complete.",
                ChatModelError.MissingAPIKey => "No API key.",
                _ => error.Message,
            };
        }
        if (error is StructuredReplyError structured) return structured.Description;
        return error.Message;
    }

    public bool Equals(ModelFailure? other) =>
        other is not null && Purpose == other.Purpose && Kind == other.Kind && ProviderName == other.ProviderName && Model == other.Model && Detail == other.Detail;

    public override bool Equals(object? obj) => Equals(obj as ModelFailure);

    public override int GetHashCode() => HashCode.Combine(Purpose, Kind, ProviderName, Model, Detail);
}

public static class ModelFailureKindExtensions
{
    extension(ModelFailureKind kind)
    {
        /// Whether trying the same model again soon can help.
        public bool IsTemporary => kind == ModelFailureKind.Temporary;
    }

    extension(ModelFailureKind)
    {
        /// Sorts an error from a model client into a kind.
        ///
        /// Each provider's documented error shapes (docs/mac/modules/llm.md § Failures): the order matters, because one status covers several
        /// kinds. A 429 is a rate limit, except OpenAI's `insufficient_quota` family, Anthropic's monthly spend cap
        /// (`enforced_spend_limit_reached`) and a Gemini daily quota; a 403 is a missing permission, except an OpenRouter moderation flag and
        /// Gemini's billing and leaked-key answers; a 404 is a missing model, except `mlx_lm.server`'s crashed generation thread.
        ///
        /// The Mac's `URLError` is an `HttpRequestException` here (a timeout is the `TaskCanceledException` HttpClient throws for one;
        /// any other cancellation is `URLError.cancelled`).
        public static ModelFailureKind Classify(Exception error, ProviderFamily family = ProviderFamily.Unknown)
        {
            if (error is ModelFailure failure) return failure.Kind;
            if (error is StructuredReplyError structured) return structured is StructuredReplyError.Refused ? ModelFailureKind.Blocked : ModelFailureKind.Unknown;
            if (error is HttpRequestException) return family == ProviderFamily.Local ? ModelFailureKind.LocalServerDown : ModelFailureKind.Temporary;
            if (error is OperationCanceledException cancelled)
            {
                if (family == ProviderFamily.Local) return ModelFailureKind.LocalServerDown;
                return cancelled.InnerException is TimeoutException ? ModelFailureKind.Temporary : ModelFailureKind.Unknown;
            }
            if (error is not ChatModelError chat) return ModelFailureKind.Unknown;
            return chat switch
            {
                ChatModelError.MissingAPIKey => ModelFailureKind.KeyRejected,
                ChatModelError.NoCompletion => ModelFailureKind.Temporary,
                ChatModelError.Transport => family == ProviderFamily.Local ? ModelFailureKind.LocalServerDown : ModelFailureKind.Temporary,
                ChatModelError.Decoding or ChatModelError.UnsupportedFeature => ModelFailureKind.Unknown,
                ChatModelError.Http http => ClassifyHTTP(http.Status, http.Type, http.ErrorMessage, family),
                _ => ModelFailureKind.Unknown,
            };
        }

        internal static ModelFailureKind ClassifyHTTP(int status, string? rawType, string rawMessage, ProviderFamily family)
        {
            var type = rawType?.ToLowerInvariant() ?? "";
            var message = rawMessage.ToLowerInvariant();
            bool Says(params string[] phrases) => phrases.Any(message.Contains);

            // The plan's own refusals, by their code (`formats/plan.yaml`). What a provider sent through it falls to the rules below.
            if (family == ProviderFamily.Plan)
            {
                switch (type)
                {
                    case "unauthorized": return ModelFailureKind.KeyRejected;
                    case "forbidden": return ModelFailureKind.Blocked;
                    case "no_plan" or "used_up" or "daily_limit": return ModelFailureKind.OutOfCredit;
                    case "rate_limited" or "unavailable" or "wrong_model": return ModelFailureKind.Temporary;
                }
            }

            // A server on this PC that is up but can't serve: no model loaded (LM Studio), or a crashed generation thread (mlx_lm.server
            // answers every request with a 404 then).
            if (family == ProviderFamily.Local && Says("no models loaded", "thread died", "model is not loaded", "no model loaded"))
                return ModelFailureKind.LocalServerDown;

            // Out of credit, quota or spend limit. Before rate limits: several share the 429.
            HashSet<string> creditTypes =
            [
                "billing_error", "insufficient_quota", "payment_required", "credit_balance_exhausted",
                "organization_spend_limit_exceeded", "project_spend_limit_exceeded", "organization_usage_limit_exceeded",
                "quota_exceeded",
            ];
            if (status == 402 || creditTypes.Contains(type)
                || Says("credit balance", "insufficient credit", "purchase credits", "enforced_spend_limit_reached",
                        "reached your api usage limits", "reached your specified", "insufficient prepaid",
                        "billing is not enabled", "billing details", "insufficient_quota", "spend limit"))
            {
                // Gemini's free tier says "exceeded your current quota … billing details" for a per-minute limit too; only a daily
                // quota is out of credit there.
                if (family == ProviderFamily.Gemini && status == 429 && !Says("perday", "per day", "daily")) return ModelFailureKind.Temporary;
                return ModelFailureKind.OutOfCredit;
            }
            if (family == ProviderFamily.Gemini && type == "resource_exhausted" && Says("perday", "per day", "daily")) return ModelFailureKind.OutOfCredit;
            if (family == ProviderFamily.Gemini && type == "failed_precondition") return ModelFailureKind.OutOfCredit;

            // The key.
            if (status == 401 || new[] { "authentication_error", "invalid_api_key", "unauthenticated", "authentication" }.Contains(type)
                || Says("api key not valid", "api_key_invalid", "incorrect api key", "invalid x-api-key", "invalid api key",
                        "api key expired", "reported as leaked"))
            {
                return ModelFailureKind.KeyRejected;
            }

            // Safety filters and moderation (OpenRouter's is a 403 with a reason).
            if (new[] { "content_policy_violation", "content_filter", "safety", "prohibited_content", "content_blocked" }.Contains(type)
                || Says("flagged", "moderation", "content policy", "safety system", "violates our usage"))
            {
                return ModelFailureKind.Blocked;
            }

            // Too large for the model or the API.
            if (status == 413 || new[] { "request_too_large", "context_length_exceeded", "string_above_max_length" }.Contains(type)
                || Says("prompt is too long", "context length", "context window", "maximum context", "too many tokens",
                        "input token count", "exceeds the maximum number of tokens", "request too large", "reduce the length"))
            {
                return ModelFailureKind.TooLarge;
            }

            // The model: missing, retired, or not allowed for this key.
            if (status == 404 || status == 403
                || new[] { "not_found_error", "model_not_found", "not_found", "permission_error", "permission_denied", "model_decommissioned" }.Contains(type)
                || Says("does not exist or you do not have access", "model not found", "is not found for api version",
                        "not supported for generatecontent", "has been decommissioned", "try pulling it first"))
            {
                return ModelFailureKind.ModelUnavailable;
            }

            // Worth waiting for.
            HashSet<string> temporaryTypes =
            [
                "overloaded_error", "rate_limit_error", "api_error", "timeout_error", "rate_limit_exceeded", "slow_down",
                "server_is_overloaded", "service_unavailable_error", "server_error", "resource_exhausted", "unavailable",
                "internal", "deadline_exceeded", "tokens", "requests", "too_many_requests", "service_unavailable",
            ];
            if (new[] { 408, 409, 425, 429, 498, 529 }.Contains(status) || (status >= 500 && status < 600) || temporaryTypes.Contains(type))
                return ModelFailureKind.Temporary;
            return ModelFailureKind.Unknown;
        }
    }
}
