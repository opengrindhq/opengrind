import Foundation
import OpenGrindCore

/// A failed model call in words: what failed, why, and what to do. One sentence each, plain,
/// no codes; the server's own text goes under "Details" (`ModelFailure.detail`).
///
/// The words name the provider and the model, because the fix lives there: credit is added in
/// that provider's console, a model is pulled into that server. The app never fixes anything by
/// switching model itself; the advice says what the person can do.
public struct ModelFailureText: Sendable, Hashable {
    /// "The interviewer stopped answering".
    public var title: String
    /// "Claude Haiku 5.5 on Claude says this key is out of credit."
    public var reason: String
    /// "Add credit in the Claude Console under Billing, or pick another model."
    public var advice: String
    /// Whether Retry can help. False where the answer stands for now: the plan refused this account, or today's limit is reached.
    public var offersRetry = true
    /// Retry is the way on (a moment's trouble), so it leads; otherwise the failure's own fix does.
    public var retryLeads = true
    /// Retry's words, when not "Retry".
    public var retryTitle: String?
    /// Nothing is wrong with the session, it only has to wait: no way out (practice) is offered, and nothing is red or loud.
    public var isCalm = false
    /// An SF Symbol for the cause, when it says more than the kind's.
    public var symbol: String?

    /// - Parameters:
    ///   - plan: the plan as last seen, for the date a used-up month resets.
    public init(
        _ failure: ModelFailure, settings: ProviderSettings = ProviderSettings(), plan: PlanState? = nil,
        now: Date = Date(), timeZone: TimeZone = .current, locale: Locale = .current
    ) {
        if Self.isPlan(failure) {
            // The headline is the cause, in the plan's own words; the room's and the report's own line says what stopped.
            let planFailure = PlanFailure.read(detail: failure.detail)
            let words = planFailure.headline(resets: plan?.resetsDate, packOnly: plan?.hasMonth == false, now: now, timeZone: timeZone, locale: locale)
            title = words.title
            reason = words.reason
            advice = words.advice
            symbol = words.symbol
            // The plan refused this account, or today's limit is reached: Retry can't help until something else changes.
            offersRetry = planFailure != .forbidden && planFailure != .dailyLimit
            retryLeads = failure.kind.isTemporary
            isCalm = planFailure == .rateLimited
            retryTitle = isCalm ? "Try again in a moment" : nil
            return
        }
        let provider = Self.provider(of: failure)
        let model = Self.modelName(failure.model, provider: provider)
        let providerName = provider?.displayName ?? "The provider"
        let subject = "\(model) on \(providerName)"
        title = Self.title(failure.purpose)
        let address = provider.flatMap { settings.baseURL(for: $0) }.map(ServerModelLister.hostAndPort)
        switch failure.kind {
        case .temporary:
            reason = "\(subject) is busy or out of reach right now: a rate limit, an overload or the network."
            advice = "Retry in a moment, or pick another model."
        case .outOfCredit:
            reason = "\(providerName) says this key is out of credit or over its quota."
            advice = Self.creditAdvice(provider)
        case .modelUnavailable:
            reason = "\(providerName) says \(model) isn't available to this key: it doesn't exist there, was retired, or isn't allowed."
            advice = Self.modelAdvice(provider, model: failure.model)
        case .keyRejected:
            reason = failure.detail == "No API key." ? "There is no \(providerName) key." : "\(providerName) rejected the API key."
            // A custom server's key sits with its address, in Advanced.
            advice = "Check the \(providerName) key in Settings → \(provider == .custom ? "Advanced" : "Keys"), or pick a model from another provider."
        case .tooLarge:
            reason = "The request is too large for \(model)."
            advice = "Pick a model with a larger context window."
        case .blocked:
            reason = "\(providerName)'s safety filter blocked the request, or \(model) refused it."
            advice = "Retry, or pick another model."
        case .localServerDown:
            let at = address.map { " at \($0)" } ?? ""
            reason = "\(providerName)\(at) isn't answering, or has no model loaded."
            advice = Self.serverAdvice(provider, model: failure.model)
        case .unknown:
            reason = "\(subject) failed with an error OpenGrind doesn't recognise."
            advice = "Retry, or pick another model. Details has what the server sent."
        }
    }

    /// Whether the call went through the plan (`ChatModelFactory` names its clients `plan-<role>`).
    public static func isPlan(_ failure: ModelFailure) -> Bool {
        failure.providerName == "plan" || failure.providerName.hasPrefix("plan-")
    }

    /// The provider a client name stands for ("anthropic-talker" → Claude).
    public static func provider(of failure: ModelFailure) -> ModelProvider? {
        let prefix = failure.providerName.split(separator: "-").first.map(String.init) ?? failure.providerName
        return ModelProvider(rawValue: prefix) ?? ModelProvider(name: prefix)
    }

    static func modelName(_ id: String, provider: ModelProvider?) -> String {
        guard let provider, let known = ModelCatalog.model(id, provider: provider) else { return id.isEmpty ? "The model" : id }
        return known.name
    }

    static func title(_ purpose: ChatRequest.Purpose) -> String {
        switch purpose {
        case .talker: "The interviewer stopped answering"
        case .thinker: "The background analysis stopped"
        case .report: "The report couldn't be written"
        default: "A model call failed"
        }
    }

    static func creditAdvice(_ provider: ModelProvider?) -> String {
        switch provider {
        case .anthropic: "Add credit (or raise the spend limit) in the Claude Console under Billing, or pick another model."
        case .openai: "Add credit or raise the limit in the OpenAI platform's Billing settings, or pick another model."
        case .gemini: "Wait for the daily quota to reset or turn on billing in Google AI Studio, or pick another model."
        case .openrouter: "Buy credits in your OpenRouter account, or pick another model."
        case .groq: "Wait for the limit to reset or upgrade in the Groq console, or pick another model."
        default: "Check the account behind this key, or pick another model."
        }
    }

    static func modelAdvice(_ provider: ModelProvider?, model: String) -> String {
        switch provider {
        case .ollama: "Pull it with “ollama pull \(model)”, or pick another model."
        case .lmStudio: "Download and load it in LM Studio, or pick another model."
        default: "Pick another model, or check the model id in Settings → Models."
        }
    }

    static func serverAdvice(_ provider: ModelProvider?, model: String) -> String {
        switch provider {
        case .ollama: "Start Ollama (or run “ollama serve”), then Retry."
        case .lmStudio: "Start LM Studio's server and load \(model.isEmpty ? "the model" : model), then Retry."
        default: "Start the server and load the model, then Retry, or pick another model."
        }
    }
}

extension ModelFailure {
    /// A failure of `role`'s model as the settings name it.
    public init(_ error: Error, role: ModelRole, choice: RoleModel) {
        let name = choice.plan == nil ? choice.provider.rawValue : "plan"
        self.init(error, purpose: role.purpose, providerName: "\(name)-\(role.rawValue)", model: choice.model)
    }
}

extension ModelRole {
    /// The request purpose this role's calls carry.
    public var purpose: ChatRequest.Purpose {
        switch self {
        case .talker: .talker
        case .thinker: .thinker
        case .report: .report
        case .teacher: .talker
        case .assistant: .assistant
        }
    }

    public init?(purpose: ChatRequest.Purpose) {
        switch purpose {
        case .talker: self = .talker
        case .thinker: self = .thinker
        case .report: self = .report
        case .assistant: self = .assistant
        default: return nil
        }
    }
}
