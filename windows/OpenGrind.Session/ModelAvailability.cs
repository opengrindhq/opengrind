using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Whether a chosen model is one the provider lists for this key, checked before an interview
/// starts so a model the key can't use is caught on the setup screen rather than as a failure
/// card at the first line. Read it with a `switch` on the case.
public abstract record ModelCheckResult
{
    private ModelCheckResult() { }

    /// The provider's list for this key names the model.
    public sealed record Available() : ModelCheckResult;
    /// The list came back and doesn't name it. `Listed` is how many models it did name.
    public sealed record Missing(int Listed) : ModelCheckResult;
    /// The list was refused because of the key (401/403, Gemini's 400 "API key not valid").
    public sealed record KeyRejected(string Message) : ModelCheckResult;
    /// No answer that says either way: a timeout, the network, an error status, a provider
    /// with no list. Never blocks a start.
    public sealed record Unknown(string Why) : ModelCheckResult;

    public bool BlocksStart => this is Missing or KeyRejected;
}

/// One role whose model can't be used, for the setup screen's blocker.
public sealed record ModelProblem
{
    public ModelRole Role { get; set; }
    public RoleModel Choice { get; set; }
    public ModelCheckResult Result { get; set; }

    public ModelProblem(ModelRole role, RoleModel choice, ModelCheckResult result)
    {
        Role = role; Choice = choice; Result = result;
    }

    /// "Claude Haiku 5.5 (the talker) isn't in Claude's model list for this key."
    public string Message
    {
        get
        {
            var name = ModelCatalog.Model(Choice.Model, Choice.Provider)?.Name ?? Choice.Model;
            var provider = Choice.Provider.DisplayName;
            return Result switch
            {
                ModelCheckResult.KeyRejected => $"{provider} rejected the key while checking {name} (the {Role.DisplayName.ToLowerInvariant()}).",
                ModelCheckResult.Missing => Choice.Provider.UsesConfiguredServer
                    ? $"{provider} doesn't have {name} (the {Role.DisplayName.ToLowerInvariant()}). Pull or load it there, or pick another model."
                    : $"{name} (the {Role.DisplayName.ToLowerInvariant()}) isn't in {provider}'s model list for this key. Pick another model.",
                _ => $"{name} can be used.",
            };
        }
    }
}

/// Lists each provider's models with the user's key, the free listing endpoints only:
/// Claude `GET /v1/models`, OpenAI and Groq `GET …/models`, Gemini `models.list`, OpenRouter's
/// public list, Ollama `/api/tags`, LM Studio and custom servers `GET /v1/models`.
///
/// Answers are cached per provider, address and key (a hash of it, never the key) for
/// `CacheLifetime`, and concurrent asks for the same list share one request. A short timeout
/// keeps it off the start's critical path: the check runs beside the connection warm-up, and a
/// list that doesn't come back in time is `Unknown`, which never blocks.
public sealed record ModelAvailabilityChecker
{
    /// How long a list is trusted. A key's model access rarely changes within minutes, and a
    /// retried start shouldn't ask again.
    public const double CacheLifetime = 300;
    /// Long enough for a listing round trip from India (the warm-up's ~0.3–0.9 s), short
    /// enough that the check is done before the cache priming it runs beside.
    public const double CloudTimeout = 2.5;
    public const double LoopbackTimeout = 1.5;

    /// Overrides of the providers' fixed addresses; tests point them at a stub.
    public Dictionary<ModelProvider, Uri> BaseURLs { get; set; }
    private readonly HttpClient session;
    private readonly ModelListCache cache;
    private readonly Func<DateTimeOffset> now;

    public ModelAvailabilityChecker(
        Dictionary<ModelProvider, Uri>? baseURLs = null, HttpClient? session = null, ModelListCache? cache = null, Func<DateTimeOffset>? now = null)
    {
        BaseURLs = baseURLs ?? [];
        this.session = session ?? SessionHttp.Shared;
        this.cache = cache ?? ModelListCache.Shared;
        this.now = now ?? (() => DateTimeOffset.Now);
    }

    /// Checks every role in `roles`, in parallel; providers shared by several roles are asked once.
    public async Task<Dictionary<ModelRole, ModelCheckResult>> Check(IEnumerable<ModelRole> roles, OpenGrindSettings settings, APIKeyStore keys)
    {
        var checks = roles.Select(async role =>
        {
            var choice = settings.Models[role];
            // A role on the plan has no key of its own: skip it before any lookup, since a credential store read can show a prompt.
            string? key = null;
            if (choice.Plan is null && choice.Provider.KeyAccount is { } account)
            {
                try { key = keys.Key(account); } catch { key = null; }
            }
            return (role, await Check(choice, settings.Provider, key).ConfigureAwait(false));
        }).ToList();
        var results = new Dictionary<ModelRole, ModelCheckResult>();
        foreach (var (role, result) in await Task.WhenAll(checks).ConfigureAwait(false)) results[role] = result;
        return results;
    }

    /// Checks one choice. `key` is the provider's key, if it uses one.
    public async Task<ModelCheckResult> Check(RoleModel choice, ProviderSettings provider, string? key)
    {
        var model = choice.Model.Trim(' ');
        if (model.Length == 0) return new ModelCheckResult.Unknown("No model chosen.");
        // The plan's server holds the keys and refuses any model that isn't the role's: there is no list to ask.
        if (choice.Plan is not null) return new ModelCheckResult.Unknown("The plan chooses the model.");
        if ((BaseURLs.GetValueOrDefault(choice.Provider) ?? provider.BaseURL(choice.Provider)) is not { } @base)
            return new ModelCheckResult.Unknown("No address.");
        if (choice.Provider.RequiresKey && string.IsNullOrEmpty(key)) return new ModelCheckResult.Unknown("No key.");
        var cacheKey = CacheKey(choice.Provider, @base, key);
        var listing = await cache.ListingFor(cacheKey, now(), CacheLifetime, () => Fetch(choice.Provider, @base, key)).ConfigureAwait(false);
        return listing switch
        {
            ModelListCache.Listing.Models m => Matches(model, m.Ids, choice.Provider) ? new ModelCheckResult.Available() : new ModelCheckResult.Missing(m.Ids.Count),
            ModelListCache.Listing.Rejected r => new ModelCheckResult.KeyRejected(r.Message),
            ModelListCache.Listing.Unknown u => new ModelCheckResult.Unknown(u.Why),
            _ => new ModelCheckResult.Unknown("No answer."),
        };
    }

    /// The last answer for `choice` still in the cache, without asking (Settings → Models).
    public Task<ModelCheckResult?> Cached(RoleModel choice, ProviderSettings provider, string? key)
    {
        if ((BaseURLs.GetValueOrDefault(choice.Provider) ?? provider.BaseURL(choice.Provider)) is not { } @base) return Task.FromResult<ModelCheckResult?>(null);
        ModelCheckResult? result = cache.Cached(CacheKey(choice.Provider, @base, key), now(), CacheLifetime) switch
        {
            ModelListCache.Listing.Models m => Matches(choice.Model, m.Ids, choice.Provider) ? new ModelCheckResult.Available() : new ModelCheckResult.Missing(m.Ids.Count),
            ModelListCache.Listing.Rejected r => new ModelCheckResult.KeyRejected(r.Message),
            _ => null,
        };
        return Task.FromResult(result);
    }

    /// Forgets every cached list (a key was changed, or Try again after fixing something).
    public Task ForgetCached()
    {
        cache.RemoveAll();
        return Task.CompletedTask;
    }

    // MARK: - Matching

    /// Whether `model` is in `ids`, allowing for how the lists name models: Gemini prefixes
    /// `models/`; Claude and OpenAI list dated snapshots ("claude-sonnet-4-5-20250929") where
    /// the alias may be what was typed; Ollama's "qwen3" is "qwen3:latest".
    internal static bool Matches(string model, List<string> ids, ModelProvider provider)
    {
        var wanted = Normalise(model);
        return ids.Select(Normalise).Any(id => id == wanted || id == wanted + ":latest" || IsDatedSnapshot(id, wanted));
    }

    /// "claude-sonnet-4-5-20250929" or "gpt-4o-2024-08-06" for "claude-sonnet-4-5" or
    /// "gpt-4o": only a date may follow, so "claude-haiku-5" doesn't pass for
    /// "claude-haiku-5-5-20261001".
    private static bool IsDatedSnapshot(string id, string alias)
    {
        if (!id.StartsWith(alias + "-", StringComparison.Ordinal)) return false;
        var parts = id[(alias.Length + 1)..].Split('-');
        if (!parts.All(part => part.Length > 0 && part.All(char.IsDigit))) return false;
        // 20250929, or 2024-08-06.
        return (parts.Length == 1 && parts[0].Length >= 6) || parts.Select(part => part.Length).SequenceEqual([4, 2, 2]);
    }

    private static string Normalise(string id)
    {
        id = id.Trim(' ').ToLowerInvariant();
        if (id.StartsWith("models/", StringComparison.Ordinal)) id = id["models/".Length..];
        return id;
    }

    internal static string CacheKey(ModelProvider provider, Uri @base, string? key)
    {
        var digest = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key ?? "")).AsSpan(0, 8));
        return $"{provider.Id}|{@base.AbsoluteUri}|{digest}";
    }

    // MARK: - Fetching

    private async Task<ModelListCache.Listing> Fetch(ModelProvider provider, Uri @base, string? key)
    {
        var timeout = TimeSpan.FromSeconds(ServerModelLister.IsLoopback(@base) ? LoopbackTimeout : CloudTimeout);
        HttpRequestMessage request;
        switch (provider)
        {
            case ModelProvider.Anthropic:
                request = new HttpRequestMessage(HttpMethod.Get, new Uri(SessionHttp.Appending(@base, "v1/models") + "?limit=1000"));
                request.Headers.TryAddWithoutValidation("x-api-key", key);
                request.Headers.TryAddWithoutValidation("anthropic-version", ClaudeKeyVerifier.DefaultAPIVersion);
                break;
            case ModelProvider.Gemini:
                request = new HttpRequestMessage(HttpMethod.Get, new Uri(SessionHttp.Appending(@base, "v1beta/models") + "?pageSize=1000"));
                request.Headers.TryAddWithoutValidation("x-goog-api-key", key);
                break;
            case ModelProvider.Ollama:
                if (ServerModelLister.OllamaTagsURL(@base) is not { } tags) return new ModelListCache.Listing.Unknown("Bad address.");
                request = new HttpRequestMessage(HttpMethod.Get, tags);
                break;
            default:
                request = new HttpRequestMessage(HttpMethod.Get, SessionHttp.Appending(@base, "models"));
                if (!string.IsNullOrEmpty(key)) request.Headers.TryAddWithoutValidation("authorization", $"Bearer {key}");
                break;
        }
        using (request)
        {
            try
            {
                var reply = await SessionHttp.Send(session, request, timeout).ConfigureAwait(false);
                var message = APIKeyVerifier.ErrorMessage(reply.Body);
                switch (reply.Status)
                {
                    case >= 200 and < 300:
                        return Parse(reply.Body, provider) is { } ids ? new ModelListCache.Listing.Models(ids) : new ModelListCache.Listing.Unknown("Not a model list.");
                    case 401 or 403:
                        return new ModelListCache.Listing.Rejected(message ?? $"HTTP {reply.Status}");
                    case 400 when provider == ModelProvider.Gemini && (message ?? "").Contains("api key", StringComparison.OrdinalIgnoreCase):
                        return new ModelListCache.Listing.Rejected(message ?? "HTTP 400");
                    default:
                        return new ModelListCache.Listing.Unknown($"HTTP {reply.Status}{(message is null ? "" : ": " + message)}");
                }
            }
            catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
            {
                return new ModelListCache.Listing.Unknown(error.Message);
            }
        }
    }

    /// The ids in a listing: `data[].id` (Claude, OpenAI, OpenRouter, Groq, LM Studio),
    /// `models[].name` (Gemini, Ollama).
    internal static List<string>? Parse(byte[] data, ModelProvider provider)
    {
        JSONValue json;
        try { json = JSONValue.Parse(data); } catch (JsonException) { return null; }
        if (json["data"]?.ArrayValue is { } entries) return entries.Select(e => e["id"]?.StringValue).OfType<string>().ToList();
        if (json["models"]?.ArrayValue is { } models) return models.Select(e => (e["name"] ?? e["model"])?.StringValue).OfType<string>().ToList();
        return null;
    }
}

/// The model lists fetched in this process, shared by the start check and Settings.
public sealed class ModelListCache
{
    public static readonly ModelListCache Shared = new();

    internal abstract record Listing
    {
        private Listing() { }
        public sealed record Models(List<string> Ids) : Listing
        {
            public bool Equals(Models? other) => other is not null && Ids.SequenceEqual(other.Ids);
            public override int GetHashCode() => Ids.Count;
        }
        public sealed record Rejected(string Message) : Listing;
        public sealed record Unknown(string Why) : Listing;
    }

    private readonly Lock gate = new();
    private readonly Dictionary<string, (DateTimeOffset At, Listing Listing)> entries = [];
    private readonly Dictionary<string, Task<Listing>> inFlight = [];

    public ModelListCache() { }

    /// Swift's `listing(for:now:lifetime:fetch:)`: a method can't be named as its type.
    internal async Task<Listing> ListingFor(string key, DateTimeOffset now, double lifetime, Func<Task<Listing>> fetch)
    {
        Task<Listing> task;
        var started = false;
        lock (gate)
        {
            if (CachedLocked(key, now, lifetime) is { } cached) return cached;
            if (!inFlight.TryGetValue(key, out task!))
            {
                task = Task.Run(fetch);
                inFlight[key] = task;
                started = true;
            }
        }
        var listing = await task.ConfigureAwait(false);
        if (started)
        {
            lock (gate)
            {
                inFlight.Remove(key);
                // A list that didn't come back isn't remembered: the next start asks again.
                if (listing is not Listing.Unknown) entries[key] = (now, listing);
            }
        }
        return listing;
    }

    internal Listing? Cached(string key, DateTimeOffset now, double lifetime)
    {
        lock (gate) return CachedLocked(key, now, lifetime);
    }

    private Listing? CachedLocked(string key, DateTimeOffset now, double lifetime) =>
        entries.TryGetValue(key, out var entry) && (now - entry.At).TotalSeconds < lifetime ? entry.Listing : null;

    internal void RemoveAll()
    {
        lock (gate) entries.Clear();
    }
}
