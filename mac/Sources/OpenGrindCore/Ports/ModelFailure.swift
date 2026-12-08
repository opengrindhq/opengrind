import Foundation

/// Why a model call failed, in the few kinds a person can act on. What to do differs by kind,
/// not by status code: wait, add credit, pick another model, fix the key, shorten the request,
/// rephrase, or start the server. The wording lives with the providers (OpenGrindSession's
/// `ModelFailureText`); this is only the sorting.
///
/// Only `temporary` is ever retried, and only on the same model.
public enum ModelFailureKind: String, Sendable, Codable, Hashable, CaseIterable {
    /// Rate-limited, overloaded, a 5xx, a timeout or the network: worth trying again soon.
    case temporary
    /// The account is out of credit, over a spend limit or out of its daily quota.
    case outOfCredit
    /// This key can't use this model: it doesn't exist, was retired, or isn't allowed.
    case modelUnavailable
    /// The key is missing, malformed, revoked or not valid for this provider.
    case keyRejected
    /// The request is bigger than the model's context or the API's size limit.
    case tooLarge
    /// The provider's safety filter blocked the request or the model refused it.
    case blocked
    /// A server you run isn't answering, or has no model loaded.
    case localServerDown
    /// None of the above, or nothing recognisable was sent.
    case unknown

    /// Whether trying the same model again soon can help.
    public var isTemporary: Bool { self == .temporary }
}

/// The provider behind a client, as far as error bodies differ: the same status means
/// different things at different providers (a Gemini 429 can be a daily quota; a refused
/// connection to a server on this Mac means it isn't running).
public enum ProviderFamily: String, Sendable, Hashable, Codable {
    case anthropic, gemini, openai, openrouter, groq
    /// Ollama, LM Studio or a custom OpenAI-compatible server.
    case local
    /// The OpenGrind plan's server (`formats/plan.yaml`), whose own refusals carry an `error.code`.
    case plan
    case unknown

    /// From a client's `providerName` ("anthropic-talker", "ollama-report", "local").
    public init(providerName: String) {
        let prefix = providerName.split(separator: "-").first.map(String.init)?.lowercased() ?? ""
        switch prefix {
        case "anthropic", "claude": self = .anthropic
        case "gemini", "google": self = .gemini
        case "openai": self = .openai
        case "openrouter": self = .openrouter
        case "groq": self = .groq
        case "ollama", "lmstudio", "custom", "local", "mlx": self = .local
        case "plan": self = .plan
        default: self = .unknown
        }
    }
}

/// A failed model call, kept for the screen that has to explain it: which role, which provider
/// and model, what kind of failure, and the server's own words for the "Details" disclosure.
public struct ModelFailure: Error, Sendable, Codable, Hashable {
    public var purpose: ChatRequest.Purpose
    public var kind: ModelFailureKind
    /// The client's `providerName` ("anthropic-talker"); the session maps it to a provider.
    public var providerName: String
    /// The model id that failed.
    public var model: String
    /// What the server or the network said, as plain as it came ("HTTP 400
    /// invalid_request_error: Your credit balance is too low…"). Shown only under "Details".
    public var detail: String

    public init(purpose: ChatRequest.Purpose, kind: ModelFailureKind, providerName: String, model: String, detail: String) {
        self.purpose = purpose; self.kind = kind; self.providerName = providerName; self.model = model; self.detail = detail
    }

    /// Sorts `error` (see `ModelFailureKind.classify`) and keeps its text.
    public init(_ error: Error, purpose: ChatRequest.Purpose, providerName: String, model: String) {
        let family = ProviderFamily(providerName: providerName)
        self.init(
            purpose: purpose, kind: ModelFailureKind.classify(error, family: family), providerName: providerName,
            model: model, detail: ModelFailure.detail(of: error))
    }

    public var family: ProviderFamily { ProviderFamily(providerName: providerName) }

    /// The raw text of an error: HTTP status, type and message for a server's answer.
    public static func detail(of error: Error) -> String {
        if let failure = error as? ModelFailure { return failure.detail }
        if let chat = error as? ChatModelError {
            switch chat {
            case .http(let status, let type, let message):
                return "HTTP \(status)\(type.map { " \($0)" } ?? ""): \(message)"
            case .transport(let message):
                return "Connection: \(message)"
            case .decoding(let message):
                return "Unreadable answer: \(message)"
            case .unsupportedFeature(let message):
                return "Not supported: \(message)"
            case .noCompletion:
                return "The answer ended before it was complete."
            case .missingAPIKey:
                return "No API key."
            }
        }
        if let structured = error as? StructuredReplyError { return structured.description }
        return (error as? LocalizedError)?.errorDescription ?? String(describing: error)
    }
}

extension ModelFailureKind {
    /// Sorts an error from a model client into a kind.
    ///
    /// Each provider's documented error shapes (docs/mac/modules/llm.md § Failures): the order
    /// matters, because one status covers several kinds. A 429 is a rate limit, except
    /// OpenAI's `insufficient_quota` family, Anthropic's monthly spend cap
    /// (`enforced_spend_limit_reached`) and a Gemini daily quota; a 403 is a missing
    /// permission, except an OpenRouter moderation flag and Gemini's billing and leaked-key
    /// answers; a 404 is a missing model, except `mlx_lm.server`'s crashed generation thread.
    public static func classify(_ error: Error, family: ProviderFamily = .unknown) -> ModelFailureKind {
        if let failure = error as? ModelFailure { return failure.kind }
        if let structured = error as? StructuredReplyError {
            if case .refused = structured { return .blocked }
            return .unknown
        }
        if let url = error as? URLError { return family == .local ? .localServerDown : (url.code == .cancelled ? .unknown : .temporary) }
        guard let chat = error as? ChatModelError else { return .unknown }
        switch chat {
        case .missingAPIKey:
            return .keyRejected
        case .noCompletion:
            return .temporary
        case .transport:
            return family == .local ? .localServerDown : .temporary
        case .decoding, .unsupportedFeature:
            return .unknown
        case .http(let status, let type, let message):
            return classifyHTTP(status: status, type: type, message: message, family: family)
        }
    }

    static func classifyHTTP(status: Int, type rawType: String?, message rawMessage: String, family: ProviderFamily) -> ModelFailureKind {
        let type = rawType?.lowercased() ?? ""
        let message = rawMessage.lowercased()
        func says(_ phrases: String...) -> Bool { phrases.contains { message.contains($0) } }

        // The plan's own refusals, by their code (`formats/plan.yaml`). What a provider sent through it falls to the rules below.
        if family == .plan {
            switch type {
            case "unauthorized": return .keyRejected
            case "forbidden": return .blocked
            case "no_plan", "used_up", "daily_limit": return .outOfCredit
            case "rate_limited", "unavailable", "wrong_model": return .temporary
            default: break
            }
        }

        // A server on this Mac that is up but can't serve: no model loaded (LM Studio), or a
        // crashed generation thread (mlx_lm.server answers every request with a 404 then).
        if family == .local, says("no models loaded", "thread died", "model is not loaded", "no model loaded") {
            return .localServerDown
        }

        // Out of credit, quota or spend limit. Before rate limits: several share the 429.
        let creditTypes: Set<String> = [
            "billing_error", "insufficient_quota", "payment_required", "credit_balance_exhausted",
            "organization_spend_limit_exceeded", "project_spend_limit_exceeded", "organization_usage_limit_exceeded",
            "quota_exceeded",
        ]
        if status == 402 || creditTypes.contains(type)
            || says("credit balance", "insufficient credit", "purchase credits", "enforced_spend_limit_reached",
                    "reached your api usage limits", "reached your specified", "insufficient prepaid",
                    "billing is not enabled", "billing details", "insufficient_quota", "spend limit")
        {
            // Gemini's free tier says "exceeded your current quota … billing details" for a
            // per-minute limit too; only a daily quota is out of credit there.
            if family == .gemini, status == 429, !says("perday", "per day", "daily") { return .temporary }
            return .outOfCredit
        }
        if family == .gemini, type == "resource_exhausted", says("perday", "per day", "daily") { return .outOfCredit }
        if family == .gemini, type == "failed_precondition" { return .outOfCredit }

        // The key.
        if status == 401 || ["authentication_error", "invalid_api_key", "unauthenticated", "authentication"].contains(type)
            || says("api key not valid", "api_key_invalid", "incorrect api key", "invalid x-api-key", "invalid api key",
                    "api key expired", "reported as leaked")
        {
            return .keyRejected
        }

        // Safety filters and moderation (OpenRouter's is a 403 with a reason).
        if ["content_policy_violation", "content_filter", "safety", "prohibited_content", "content_blocked"].contains(type)
            || says("flagged", "moderation", "content policy", "safety system", "violates our usage")
        {
            return .blocked
        }

        // Too large for the model or the API.
        if status == 413 || ["request_too_large", "context_length_exceeded", "string_above_max_length"].contains(type)
            || says("prompt is too long", "context length", "context window", "maximum context", "too many tokens",
                    "input token count", "exceeds the maximum number of tokens", "request too large", "reduce the length")
        {
            return .tooLarge
        }

        // The model: missing, retired, or not allowed for this key.
        if status == 404 || status == 403
            || ["not_found_error", "model_not_found", "not_found", "permission_error", "permission_denied",
                "model_decommissioned"].contains(type)
            || says("does not exist or you do not have access", "model not found", "is not found for api version",
                    "not supported for generatecontent", "has been decommissioned", "try pulling it first")
        {
            return .modelUnavailable
        }

        // Worth waiting for.
        let temporaryTypes: Set<String> = [
            "overloaded_error", "rate_limit_error", "api_error", "timeout_error", "rate_limit_exceeded", "slow_down",
            "server_is_overloaded", "service_unavailable_error", "server_error", "resource_exhausted", "unavailable",
            "internal", "deadline_exceeded", "tokens", "requests", "too_many_requests", "service_unavailable",
        ]
        if [408, 409, 425, 429, 498, 529].contains(status) || (500..<600).contains(status) || temporaryTypes.contains(type) {
            return .temporary
        }
        return .unknown
    }
}
