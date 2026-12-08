using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session;

/// Why chat models couldn't be built. Each case is something the user can fix in Settings.
public abstract class ChatModelFactoryError : Exception
{
    private ChatModelFactoryError(string message) : base(message) { }

    /// A role's provider needs a key and none is stored or set in the environment.
    public sealed class MissingAPIKey(APIKeyAccount account)
        : ChatModelFactoryError($"No {account.DisplayName}. Add it in Settings → Keys, set {account.EnvironmentVariable}, or choose another provider in Settings → Models.")
    {
        public APIKeyAccount Account { get; } = account;
        public override bool Equals(object? obj) => obj is MissingAPIKey o && o.Account == Account;
        public override int GetHashCode() => HashCode.Combine(1, Account);
    }

    /// The Keychain itself failed (locked, denied).
    public sealed class KeyUnavailable(string reason) : ChatModelFactoryError($"The API key couldn't be read: {reason}")
    {
        public string Reason { get; } = reason;
        public override bool Equals(object? obj) => obj is KeyUnavailable o && o.Reason == Reason;
        public override int GetHashCode() => HashCode.Combine(2, Reason);
    }

    /// A server's URL (Ollama, LM Studio, custom) isn't an http(s) URL.
    public sealed class InvalidLocalServerURL(string text)
        : ChatModelFactoryError($"\"{text}\" isn't a valid server URL. It should look like http://127.0.0.1:8080/v1.")
    {
        public string Text { get; } = text;
        public override bool Equals(object? obj) => obj is InvalidLocalServerURL o && o.Text == Text;
        public override int GetHashCode() => HashCode.Combine(3, Text);
    }

    /// A role has no model id (a server you run has no default to fall back on).
    public sealed class MissingModel(ModelRole role)
        : ChatModelFactoryError($"Choose a model for the {role.DisplayName.ToLowerInvariant()} in Settings → Models (for a server you run, the name it serves, such as mlx-community/Qwen3-4B-4bit).")
    {
        public ModelRole Role { get; } = role;
        public override bool Equals(object? obj) => obj is MissingModel o && o.Role == Role;
        public override int GetHashCode() => HashCode.Combine(4, Role);
    }

    /// A role runs through the plan and there is no signed-in session or plan address to send it by.
    public sealed class PlanUnavailable()
        : ChatModelFactoryError("The plan needs you signed in. Sign in in Settings → Account & data, or choose your own API keys in Settings → Models.")
    {
        public override bool Equals(object? obj) => obj is PlanUnavailable;
        public override int GetHashCode() => 5;
    }
}

/// A client that can open its connection before the first request: the cloud APIs. Servers
/// on this PC have no handshake worth saving.
public interface IConnectionWarming
{
    /// Opens the connection ahead of the first request; the round trip, or null on failure.
    Task<double?> WarmUp();
}

/// What prompt-cache priming needs from the talker's client. `AnthropicClient` is the only
/// one: Gemini and OpenAI cache implicitly, and local servers keep their own prefix cache.
public interface IPromptCacheClient : IConnectionWarming
{
    /// Runs prefill for `request` without generating, writing (or refreshing) the prompt cache
    /// at its breakpoints. Returns the call's usage.
    Task<Usage> PrimeCache(ChatRequest request);
}

/// Swift's `extension AnthropicClient: PromptCacheClient {}`: the client lives below this project, so it is wrapped.
internal sealed class AnthropicPromptCache(AnthropicClient client) : IPromptCacheClient
{
    public AnthropicClient Client { get; } = client;
    public Task<double?> WarmUp() => Client.WarmUp();
    public Task<Usage> PrimeCache(ChatRequest request) => Client.PrimeCache(request);
}

/// Swift's `extension GeminiClient: ConnectionWarming {}`.
internal sealed class GeminiConnection(GeminiClient client) : IConnectionWarming
{
    public Task<double?> WarmUp() => client.WarmUp();
}

/// Swift's `extension OpenAIResponsesClient: ConnectionWarming {}`.
internal sealed class OpenAIConnection(OpenAIResponsesClient client) : IConnectionWarming
{
    public Task<double?> WarmUp() => client.WarmUp();
}

/// The chat models for one interview (or one dossier generation), one per role.
///
/// Built by `ChatModelFactory` from settings, or assembled directly from any `IChatModel`s
/// (tests and CLI dry runs pass `ScriptedChatModel`s; warm-up and priming are then no-ops
/// unless a `TalkerCache` is given too).
public sealed class ChatModels
{
    public IChatModel Talker { get; set; }
    public IChatModel Thinker { get; set; }
    public IChatModel Report { get; set; }
    /// The board's drawer when it has a provider and model of its own (`ModelChoices.Drawer`); null asks the thinker.
    public IChatModel? Drawer { get; set; }
    /// The talker's own client when it has a prompt cache to keep warm (the talker is on
    /// Claude): warm-up and cache priming go through it, never through a wrapper.
    public IPromptCacheClient? TalkerCache { get; }
    /// The talker's own client when it can warm its connection (Claude, Gemini, OpenAI).
    public IConnectionWarming? TalkerConnection { get; }

    /// - Parameters:
    ///   - talkerCache: the client behind `talker` that can warm up and prime its cache, if
    ///     any. Pass it when `talker` wraps an `AnthropicClient`.
    ///   - talkerConnection: the client behind `talker` that can only warm its connection;
    ///     defaults to `talkerCache`.
    ///   - warmsConnection: false for a talker whose server has nowhere to warm a connection
    ///     (the plan's), so `WarmUp()` does nothing even though a cache client is given.
    public ChatModels(
        IChatModel talker, IChatModel thinker, IChatModel report, IPromptCacheClient? talkerCache = null,
        IConnectionWarming? talkerConnection = null, bool warmsConnection = true, IChatModel? drawer = null)
    {
        Talker = talker;
        Thinker = thinker;
        Report = report;
        Drawer = drawer;
        TalkerCache = talkerCache;
        TalkerConnection = warmsConnection ? (talkerConnection ?? talkerCache) : null;
    }

    public IChatModel this[ModelRole role] => role switch
    {
        ModelRole.Talker => Talker,
        ModelRole.Thinker => Thinker,
        ModelRole.Report => Report,
        // A Learn session's teacher runs in the talker's place. The Codebase assistant is never one of a session's models: a With AI
        // room builds it alone (`ChatModelFactory.MakeModel(ModelRole.Assistant)`); asked here, it is the talker.
        ModelRole.Teacher or ModelRole.Assistant => Talker,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    /// The same models with each role's wrapped by `transform` (logging, instrumentation, a
    /// schema patch), keeping warm-up and cache priming, which go to the unwrapped talker
    /// client: a priming call isn't a talker turn and shouldn't be counted as one.
    public ChatModels Mapped(Func<ModelRole, IChatModel, IChatModel> transform) => new(
        transform(ModelRole.Talker, Talker), transform(ModelRole.Thinker, Thinker), transform(ModelRole.Report, Report), TalkerCache,
        TalkerConnection, warmsConnection: TalkerConnection is not null,
        drawer: Drawer is { } drawer ? transform(ModelRole.Thinker, drawer) : null);

    /// Whether `PrimeTalkerCache` does anything (the talker is on Claude).
    public bool TalkerIsClaude => TalkerCache is not null;

    /// Whether `WarmUp()` does anything (the talker is on a cloud API with a warm-up).
    public bool TalkerWarmsUp => TalkerConnection is not null;

    /// How the talker's client sends system messages right now; worth logging once.
    public SystemMessageMode? TalkerSystemMessageMode => (TalkerCache as AnthropicPromptCache)?.Client.SystemMessageMode;

    /// Opens the TLS + HTTP/2 connection to the talker's API so the first talker turn skips
    /// the handshake. Every client built by one factory shares the transport, so this warms
    /// the other roles' connection too when they use the same host.
    ///
    /// Returns the round trip in seconds, or null if it failed or the talker has no warm-up.
    public async Task<double?> WarmUp() => TalkerConnection is { } connection ? await connection.WarmUp().ConfigureAwait(false) : null;

    /// Writes the prompt cache for the talker's frozen system prompt, so the intro reads it
    /// instead of paying a cold prefill (docs/mac/modules/llm.md § Cache priming).
    ///
    /// Returns the priming call's usage, or null when the talker isn't on Claude.
    public async Task<Usage?> PrimeTalkerCache(InterviewConfig config, EngineSettings settings)
    {
        if (TalkerCache is not { } cache) return null;
        return await cache.PrimeCache(TalkerPrimingRequest(config, settings)).ConfigureAwait(false);
    }

    /// The priming request: the exact system prompt and settings the engine's talker will
    /// send (same `TalkerPrompt`, same model, thinking and effort, all part of the cache key),
    /// plus a placeholder user turn with no breakpoint. The placeholder is the engine's own
    /// first user content, though only the system prompt's breakpoint is written.
    public static ChatRequest TalkerPrimingRequest(InterviewConfig config, EngineSettings settings) =>
        new TalkerPrompt(config).Request(
            [ChatMessage.User("[the candidate joins the call]")], settings.TalkerModel,
            settings.TalkerMaxTokens, settings.TalkerEffort, settings.TalkerThinking);
}

/// Builds `ChatModels` from settings and the key store, a client per role for the role's
/// provider:
///
/// - Claude: `AnthropicClient`; Gemini: `GeminiClient`; OpenAI: `OpenAIResponsesClient`.
/// - OpenRouter and Groq: `OpenAICompatibleClient` at their fixed address with the key, the
///   reasoning parameter they take, no sampling, and the schema only in `response_format`.
/// - Ollama, LM Studio, a custom URL: `OpenAICompatibleClient` at the configured address,
///   sampled as the settings say, schema in the prompt; a custom server's key is optional.
///
/// Every client has its own instance (so each role learns its fallbacks on its own), its own
/// retry policy (`RetryPolicy(for:)`), and the shared `HTTPTransport`, so roles on the same
/// host share one warm connection.
///
/// Keys are read once, here, not on every request: a Keychain read can show an access prompt
/// (a rebuilt app, the CLI), which must never happen mid-interview, and it costs time on the
/// talker's critical path. A key changed in Settings applies to the next interview.
public sealed partial class ChatModelFactory
{
    public OpenGrindSettings Settings { get; }
    public APIKeyStore Keys { get; }
    public HTTPTransport Transport { get; }
    /// Where roles that run through the plan go, and as whom; null when there is no plan address or no session (`PlanUnavailable`).
    public PlanAccess? Plan { get; }

    public ChatModelFactory(OpenGrindSettings settings, APIKeyStore keys, HTTPTransport? transport = null, PlanAccess? plan = null)
    {
        Settings = settings;
        Keys = keys;
        Transport = transport ?? HTTPTransport.Shared;
        Plan = plan;
    }

    /// Every role a session uses. The teacher isn't built: a Learn session puts the teacher's
    /// choice in the talker's place before it builds its models (`InterviewSession`'s constructor), so an
    /// interview never needs the teacher's key. Throws `ChatModelFactoryError` when a key,
    /// address or model is missing.
    public ChatModels MakeModels()
    {
        var cachedKeys = new Dictionary<APIKeyAccount, string?>();
        string? Key(ModelProvider provider)
        {
            if (provider.KeyAccount is not { } account) return null;
            if (cachedKeys.TryGetValue(account, out var known)) return known;
            var found = ReadKey(account, provider.RequiresKey);
            cachedKeys[account] = found;
            return found;
        }
        var built = new Dictionary<ModelRole, IChatModel>();
        IChatModel? talkerClient = null;
        // The assistant is built only for a With AI Codebase room (`MakeModel`), so no other session needs its key.
        foreach (var role in RawEnum.AllCases<ModelRole>())
        {
            if (role is ModelRole.Teacher or ModelRole.Assistant) continue;
            var choice = Settings.Models[role];
            // A plan role carries the session in the key's place; no key is read for it.
            var client = MakeClient(role, choice, choice.Plan is null ? Key(choice.Provider) : null);
            if (role == ModelRole.Talker) talkerClient = client;
            built[role] = client;
        }
        var talkerPlan = Settings.Models.Talker.Plan is not null;
        IChatModel? drawer = null;
        if (Settings.Models.Drawer is { } drawerChoice)
        {
            // A drawer of its own, on its own client; with none set it is the thinker's choice and asks the thinker.
            drawer = Routed(MakeClient(null, drawerChoice, drawerChoice.Plan is null ? Key(drawerChoice.Provider) : null, "drawer", RetryPolicyFor(ModelRole.Thinker)),
                drawerChoice, ModelRole.Thinker);
        }
        return new ChatModels(
            Routed(built[ModelRole.Talker], Settings.Models.Talker, ModelRole.Talker),
            Routed(built[ModelRole.Thinker], Settings.Models.Thinker, ModelRole.Thinker),
            Routed(built[ModelRole.Report], Settings.Models.Report, ModelRole.Report),
            talkerCache: talkerClient is AnthropicClient anthropic ? new AnthropicPromptCache(anthropic) : null,
            // The plan's server has no listing route to warm a connection with.
            talkerConnection: talkerPlan ? null : talkerClient switch
            {
                AnthropicClient a => new AnthropicPromptCache(a),
                GeminiClient g => new GeminiConnection(g),
                OpenAIResponsesClient o => new OpenAIConnection(o),
                _ => null,
            },
            warmsConnection: !talkerPlan,
            drawer: drawer);
    }

    /// One role's model, e.g. the report model for a report written again.
    public IChatModel MakeModel(ModelRole role)
    {
        var choice = Settings.Models[role];
        var key = choice.Plan is not null ? null : choice.Provider.KeyAccount is { } account ? ReadKey(account, choice.Provider.RequiresKey) : null;
        return Routed(MakeClient(role, choice, key), choice, role);
    }

    /// A client for a role the factory doesn't know (the CLI's simulated candidate), configured
    /// the way a role on the same provider is, with `Background` retries (it reads only
    /// finished answers) unless `retryPolicy` says otherwise. A paid developer call passes
    /// `None`: each attempt may be billed, and its ledger records one call.
    public IChatModel MakeExtraModel(RoleModel choice, string name, RetryPolicy? retryPolicy = null)
    {
        var key = choice.Plan is not null ? null : choice.Provider.KeyAccount is { } account ? ReadKey(account, choice.Provider.RequiresKey) : null;
        return MakeClient(null, choice, key, name, retryPolicy);
    }

    // MARK: - Helpers

    private string? ReadKey(APIKeyAccount account, bool required)
    {
        string? key;
        try
        {
            key = Keys.Key(account);
        }
        catch (Exception error)
        {
            throw new ChatModelFactoryError.KeyUnavailable(error.Message);
        }
        if (key is null && required) throw new ChatModelFactoryError.MissingAPIKey(account);
        return key;
    }

    private IChatModel MakeClient(ModelRole? role, RoleModel choice, string? key, string? name = null, RetryPolicy? retryPolicy = null)
    {
        var provider = choice.Provider;
        var model = choice.Model.Trim(' ', '\t');
        if (model.Length == 0) throw new ChatModelFactoryError.MissingModel(role ?? ModelRole.Talker);
        var retry = retryPolicy ?? (role is { } r ? RetryPolicyFor(r) : RetryPolicy.Background);
        if (choice.Plan is { } route)
        {
            if (Plan is not { } plan) throw new ChatModelFactoryError.PlanUnavailable();
            return MakePlanClient(route, provider, model, retry, plan);
        }
        var providerName = $"{RawEnum.Of(provider)}-{name ?? (role is { } named ? RawEnum.Of(named) : "extra")}";
        var maxOutput = ModelCatalog.MaxOutputTokens(provider, model);
        Func<Task<string>> apiKey = () => Task.FromResult(key ?? "");
        switch (provider)
        {
            case ModelProvider.Anthropic:
                return new AnthropicClient(new AnthropicClient.ConfigurationType(apiKey, retryPolicy: retry), Transport, providerName);
            case ModelProvider.Gemini:
                return new GeminiClient(new GeminiClient.ConfigurationType(apiKey, retryPolicy: retry, maxOutputTokens: maxOutput), Transport, providerName);
            case ModelProvider.OpenAI:
                return new OpenAIResponsesClient(new OpenAIResponsesClient.ConfigurationType(apiKey, retryPolicy: retry, maxOutputTokens: maxOutput), Transport, providerName);
            case ModelProvider.OpenRouter:
            case ModelProvider.Groq:
            {
                ReasoningLevels? levels = ModelCatalog.Reasoning(provider, model) is ModelReasoning.Levels l ? l.Value : null;
                return new OpenAICompatibleClient(
                    new OpenAICompatibleClient.ConfigurationType(
                        baseURL: provider.FixedBaseURL!, apiKey: apiKey, model: model, idleTimeout: 60, retryPolicy: retry, schemaInPrompt: false,
                        reasoning: levels is null ? null : new OpenAICompatibleClient.Reasoning(
                            provider == ModelProvider.Groq ? OpenAICompatibleClient.Reasoning.StyleType.ReasoningEffort
                                : OpenAICompatibleClient.Reasoning.StyleType.ReasoningObject, levels),
                        maxOutputTokens: maxOutput),
                    Transport, providerName);
            }
            case ModelProvider.Ollama:
            case ModelProvider.LmStudio:
            case ModelProvider.Custom:
            {
                if (Settings.Provider.BaseURL(provider) is not { } url)
                    throw new ChatModelFactoryError.InvalidLocalServerURL(Settings.Provider.BaseURLText(provider) ?? "");
                var local = Settings.Provider;
                Func<Task<string>>? optionalKey = key is null ? null : apiKey;
                return new OpenAICompatibleClient(
                    new OpenAICompatibleClient.ConfigurationType(
                        baseURL: url, apiKey: optionalKey, model: model,
                        sampling: local.LocalSampling.ClientSampling, schemaInPrompt: local.LocalSchemaInPrompt),
                    Transport, providerName);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(choice));
        }
    }

    /// A role's client at the plan's server: the format's own client, its base the plan's route for that format, the session in the
    /// key's place and in that client's own key header, and the two headers the server asks for on every call.
    private IChatModel MakePlanClient(PlanRoute route, ModelProvider provider, string model, RetryPolicy retry, PlanAccess plan)
    {
        // The session is read on every request, not copied: a sign-in after a 401 reaches this client's next Retry.
        Func<Task<string>> key = () => Task.FromResult(plan.Session);
        var headers = plan.Headers(route.Role);
        var @base = plan.Base(route.Format);
        var name = $"plan-{RawEnum.Of(route.Role)}";
        var maxOutput = ModelCatalog.MaxOutputTokens(provider, model);
        switch (route.Format)
        {
            case PlanFormat.Claude:
                return new AnthropicClient(new AnthropicClient.ConfigurationType(key, baseURL: @base, retryPolicy: retry, extraHeaders: headers), Transport, name);
            case PlanFormat.Gemini:
                return new GeminiClient(new GeminiClient.ConfigurationType(key, baseURL: @base, retryPolicy: retry, maxOutputTokens: maxOutput, extraHeaders: headers), Transport, name);
            case PlanFormat.Chat:
            {
                ReasoningLevels? levels = ModelCatalog.Reasoning(provider, model) is ModelReasoning.Levels l ? l.Value : null;
                return new OpenAICompatibleClient(
                    new OpenAICompatibleClient.ConfigurationType(
                        baseURL: @base, apiKey: key, model: model, idleTimeout: 60, retryPolicy: retry, schemaInPrompt: false,
                        reasoning: levels is null ? null : new OpenAICompatibleClient.Reasoning(OpenAICompatibleClient.Reasoning.StyleType.ReasoningObject, levels),
                        maxOutputTokens: maxOutput, extraHeaders: headers),
                    Transport, name);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(route));
        }
    }

    /// A plan role's client wrapped so a `wrong_model` answer asks the plan again once; any other client as it is.
    private IChatModel Routed(IChatModel client, RoleModel choice, ModelRole role)
    {
        if (choice.Plan is not { } route || Plan is not { } plan) return client;
        var retry = RetryPolicyFor(route.Role is ModelRole.Talker or ModelRole.Teacher ? ModelRole.Talker : ModelRole.Thinker);
        return new PlanRoutedModel(
            client.ProviderName, route.Role, client, choice.Model,
            chosen => MakePlanClient(new PlanRoute(chosen.Format, route.Role), chosen.Format.Provider, chosen.Model, retry, plan),
            async () =>
            {
                var state = await plan.Client.Plan().ConfigureAwait(false);
                if (!state.AllowsCalls) throw new PlanFailure.NoPlan();
                if (state.Roles is not { } roles || (route.Role == ModelRole.Assistant && !roles.HasAssistant))
                    throw new PlanFailure.Other(200, "The plan didn't say which model this role uses.");
                return roles[route.Role];
            });
    }

    /// The talker's text is spoken as it streams, so it is retried quickly and only before any
    /// text. The thinker and the report are only read when finished, so a failure part-way
    /// through is retried.
    internal static RetryPolicy RetryPolicyFor(ModelRole role) => role switch
    {
        // The assistant's reply streams into its chat, like a spoken line: retried quickly, before any text.
        ModelRole.Talker or ModelRole.Teacher or ModelRole.Assistant => RetryPolicy.LowLatency,
        ModelRole.Thinker or ModelRole.Report => RetryPolicy.Background,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };
}
