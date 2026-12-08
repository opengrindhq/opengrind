using System.Globalization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// A failed model call in words: what failed, why, and what to do. One sentence each, plain,
/// no codes; the server's own text goes under "Details" (`ModelFailure.detail`).
///
/// The words name the provider and the model, because the fix lives there: credit is added in
/// that provider's console, a model is pulled into that server. The app never fixes anything by
/// switching model itself; the advice says what the person can do.
public sealed record ModelFailureText
{
    /// "The interviewer stopped answering".
    public string Title { get; set; } = "";
    /// "Claude Haiku 5.5 on Claude says this key is out of credit."
    public string Reason { get; set; } = "";
    /// "Add credit in the Claude Console under Billing, or pick another model."
    public string Advice { get; set; } = "";
    /// Whether Retry can help. False where the answer stands for now: the plan refused this account, or today's limit is reached.
    public bool OffersRetry { get; set; } = true;
    /// Retry is the way on (a moment's trouble), so it leads; otherwise the failure's own fix does.
    public bool RetryLeads { get; set; } = true;
    /// Retry's words, when not "Retry".
    public string? RetryTitle { get; set; }
    /// Nothing is wrong with the session, it only has to wait: no way out (practice) is offered, and nothing is red or loud.
    public bool IsCalm { get; set; } = false;
    /// An SF Symbol for the cause, when it says more than the kind's.
    public string? Symbol { get; set; }

    public ModelFailureText() { }

    /// - Parameters:
    ///   - plan: the plan as last seen, for the date a used-up month resets.
    public ModelFailureText(
        ModelFailure failure, ProviderSettings? settings = null, PlanState? plan = null, DateTimeOffset? now = null, TimeZoneInfo? timeZone = null,
        CultureInfo? locale = null)
    {
        settings ??= new ProviderSettings();
        if (IsPlan(failure))
        {
            // The headline is the cause, in the plan's own words; the room's and the report's own line says what stopped.
            var planFailure = PlanFailure.Read(failure.Detail);
            var words = planFailure.Headline(plan?.ResetsDate, plan?.HasMonth == false, now, timeZone, locale);
            Title = words.Title;
            Reason = words.Reason;
            Advice = words.Advice;
            Symbol = words.Symbol;
            // The plan refused this account, or today's limit is reached: Retry can't help until something else changes.
            OffersRetry = planFailure is not (PlanFailure.Forbidden or PlanFailure.DailyLimit);
            RetryLeads = failure.Kind.IsTemporary;
            IsCalm = planFailure is PlanFailure.RateLimited;
            RetryTitle = IsCalm ? "Try again in a moment" : null;
            return;
        }
        var provider = ProviderOf(failure);
        var model = ModelName(failure.Model, provider);
        var providerName = provider?.DisplayName ?? "The provider";
        var subject = $"{model} on {providerName}";
        Title = TitleFor(failure.Purpose);
        var address = provider is { } p && settings.BaseURL(p) is { } url ? ServerModelLister.HostAndPort(url) : null;
        switch (failure.Kind)
        {
            case ModelFailureKind.Temporary:
                Reason = $"{subject} is busy or out of reach right now: a rate limit, an overload or the network.";
                Advice = "Retry in a moment, or pick another model.";
                break;
            case ModelFailureKind.OutOfCredit:
                Reason = $"{providerName} says this key is out of credit or over its quota.";
                Advice = CreditAdvice(provider);
                break;
            case ModelFailureKind.ModelUnavailable:
                Reason = $"{providerName} says {model} isn't available to this key: it doesn't exist there, was retired, or isn't allowed.";
                Advice = ModelAdvice(provider, failure.Model);
                break;
            case ModelFailureKind.KeyRejected:
                Reason = failure.Detail == "No API key." ? $"There is no {providerName} key." : $"{providerName} rejected the API key.";
                // A custom server's key sits with its address, in Advanced.
                Advice = $"Check the {providerName} key in Settings → {(provider == ModelProvider.Custom ? "Advanced" : "Keys")}, or pick a model from another provider.";
                break;
            case ModelFailureKind.TooLarge:
                Reason = $"The request is too large for {model}.";
                Advice = "Pick a model with a larger context window.";
                break;
            case ModelFailureKind.Blocked:
                Reason = $"{providerName}'s safety filter blocked the request, or {model} refused it.";
                Advice = "Retry, or pick another model.";
                break;
            case ModelFailureKind.LocalServerDown:
                var at = address is null ? "" : $" at {address}";
                Reason = $"{providerName}{at} isn't answering, or has no model loaded.";
                Advice = ServerAdvice(provider, failure.Model);
                break;
            default:
                Reason = $"{subject} failed with an error OpenGrind doesn't recognise.";
                Advice = "Retry, or pick another model. Details has what the server sent.";
                break;
        }
    }

    /// Whether the call went through the plan (`ChatModelFactory` names its clients `plan-<role>`).
    public static bool IsPlan(ModelFailure failure) =>
        failure.ProviderName == "plan" || failure.ProviderName.StartsWith("plan-", StringComparison.Ordinal);

    /// The provider a client name stands for ("anthropic-talker" → Claude).
    public static ModelProvider? ProviderOf(ModelFailure failure)
    {
        var prefix = failure.ProviderName.Split('-', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? failure.ProviderName;
        return RawEnum.Parse<ModelProvider>(prefix) ?? ModelProvider.FromName(prefix);
    }

    internal static string ModelName(string id, ModelProvider? provider)
    {
        if (provider is not { } p || ModelCatalog.Model(id, p) is not { } known) return id.Length == 0 ? "The model" : id;
        return known.Name;
    }

    internal static string TitleFor(ChatRequest.PurposeType purpose) => purpose switch
    {
        ChatRequest.PurposeType.Talker => "The interviewer stopped answering",
        ChatRequest.PurposeType.Thinker => "The background analysis stopped",
        ChatRequest.PurposeType.Report => "The report couldn't be written",
        _ => "A model call failed",
    };

    internal static string CreditAdvice(ModelProvider? provider) => provider switch
    {
        ModelProvider.Anthropic => "Add credit (or raise the spend limit) in the Claude Console under Billing, or pick another model.",
        ModelProvider.OpenAI => "Add credit or raise the limit in the OpenAI platform's Billing settings, or pick another model.",
        ModelProvider.Gemini => "Wait for the daily quota to reset or turn on billing in Google AI Studio, or pick another model.",
        ModelProvider.OpenRouter => "Buy credits in your OpenRouter account, or pick another model.",
        ModelProvider.Groq => "Wait for the limit to reset or upgrade in the Groq console, or pick another model.",
        _ => "Check the account behind this key, or pick another model.",
    };

    internal static string ModelAdvice(ModelProvider? provider, string model) => provider switch
    {
        ModelProvider.Ollama => $"Pull it with “ollama pull {model}”, or pick another model.",
        ModelProvider.LmStudio => "Download and load it in LM Studio, or pick another model.",
        _ => "Pick another model, or check the model id in Settings → Models.",
    };

    internal static string ServerAdvice(ModelProvider? provider, string model) => provider switch
    {
        ModelProvider.Ollama => "Start Ollama (or run “ollama serve”), then Retry.",
        ModelProvider.LmStudio => $"Start LM Studio's server and load {(model.Length == 0 ? "the model" : model)}, then Retry.",
        _ => "Start the server and load the model, then Retry, or pick another model.",
    };
}

/// Swift's `extension ModelRole` in ModelFailureText.swift.
public static class ModelFailureTextExtensions
{
    extension(ModelRole)
    {
        /// Swift's `init?(purpose:)`.
        public static ModelRole? FromPurpose(ChatRequest.PurposeType purpose) => purpose switch
        {
            ChatRequest.PurposeType.Talker => ModelRole.Talker,
            ChatRequest.PurposeType.Thinker => ModelRole.Thinker,
            ChatRequest.PurposeType.Report => ModelRole.Report,
            ChatRequest.PurposeType.Assistant => ModelRole.Assistant,
            _ => null,
        };
    }

    extension(ModelFailure)
    {
        /// A failure of `role`'s model as the settings name it. (Swift's `init(_:role:choice:)`.)
        public static ModelFailure Of(Exception error, ModelRole role, RoleModel choice)
        {
            var name = choice.Plan is null ? RawEnum.Of(choice.Provider) : "plan";
            return ModelFailure.Of(error, role.Purpose, $"{name}-{RawEnum.Of(role)}", choice.Model);
        }
    }

    extension(ModelRole role)
    {
        /// The request purpose this role's calls carry.
        public ChatRequest.PurposeType Purpose => role switch
        {
            ModelRole.Talker => ChatRequest.PurposeType.Talker,
            ModelRole.Thinker => ChatRequest.PurposeType.Thinker,
            ModelRole.Report => ChatRequest.PurposeType.Report,
            ModelRole.Teacher => ChatRequest.PurposeType.Talker,
            ModelRole.Assistant => ChatRequest.PurposeType.Assistant,
            _ => throw new ArgumentOutOfRangeException(nameof(role)),
        };
    }
}
