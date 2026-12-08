using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// How a plan role's calls travel: which route of the plan's server and which client (`formats/plan.yaml`).
[JsonConverter(typeof(RawEnum<PlanFormat>))]
public enum PlanFormat { Claude, Chat, Gemini }

public static class PlanFormatExtensions
{
    extension(PlanFormat format)
    {
        /// The provider whose catalogue and reasoning table describe the model: what the plan's route forwards to.
        public ModelProvider Provider => format switch
        {
            PlanFormat.Claude => ModelProvider.Anthropic,
            PlanFormat.Chat => ModelProvider.OpenRouter,
            PlanFormat.Gemini => ModelProvider.Gemini,
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };

        /// The route under the plan's base that this format's client uses as its own base.
        internal string Path => $"v1/ai/{RawEnum.Of(format)}";
    }
}

/// A role that runs through the plan: which format, and which role the plan answered it for. Kept in the role's `RoleModel`, so a
/// session's saved settings say what ran. The role is the plan's, not the slot's: Learn runs the teacher in the talker's slot and its
/// calls still say `teacher`.
public sealed record PlanRoute
{
    [JsonRequired] public PlanFormat Format { get; set; }
    [JsonRequired] public ModelRole Role { get; set; }
    public PlanRoute(PlanFormat format, ModelRole role) { Format = format; Role = role; }

    /// The most output a call of `role` may ask the plan for (`formats/plan.yaml`, the role header); null where the contract sets none.
    /// The server refuses a bigger one, so a talker that thinks gets this, not the larger budget it gets on a key of its own.
    public static int? ReplyCap(ModelRole role) => role == ModelRole.Talker ? 4_000 : null;
}

/// One role of `GET /v1/plan`: what the plan chose for it.
public sealed record PlanRoleModel
{
    [JsonRequired] public PlanFormat Format { get; set; }
    [JsonRequired] public string Model { get; set; }
    /// The app's name for the effort; null is the model's default.
    public string? Effort { get; set; }

    public PlanRoleModel(PlanFormat format, string model, string? effort)
    {
        Format = format; Model = model; Effort = effort;
    }
}

public sealed record PlanRoles
{
    [JsonRequired] public PlanRoleModel Talker { get; set; }
    [JsonRequired] public PlanRoleModel Thinker { get; set; }
    [JsonRequired] public PlanRoleModel Report { get; set; }
    [JsonRequired] public PlanRoleModel Teacher { get; set; }
    /// The Codebase assistant. Optional in the reply, so an older server's still parses; without it a With AI
    /// session can't start on the plan (`hasAssistant`).
    public PlanRoleModel? Assistant { get; set; }

    public PlanRoles(PlanRoleModel talker, PlanRoleModel thinker, PlanRoleModel report, PlanRoleModel teacher, PlanRoleModel? assistant = null)
    {
        Talker = talker; Thinker = thinker; Report = report; Teacher = teacher; Assistant = assistant;
    }

    /// The plan's choice for `role`. With no assistant in the reply, its slot holds the talker's choice so every other session
    /// still runs; a With AI session checks `hasAssistant` before it starts.
    public PlanRoleModel this[ModelRole role] => role switch
    {
        ModelRole.Talker => Talker,
        ModelRole.Thinker => Thinker,
        ModelRole.Report => Report,
        ModelRole.Teacher => Teacher,
        ModelRole.Assistant => Assistant ?? Talker,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    /// Whether the plan's server named the assistant's model.
    [JsonIgnore]
    public bool HasAssistant => Assistant is not null;
}

/// The plan's state as `GET /v1/plan` answers it. The app is never told an amount of money, tokens or allowance: only a whole
/// percentage and dates.
[JsonConverter(typeof(Coding))]
public sealed record PlanState
{
    public enum StatusType
    {
        /// Never bought, or ended. (Not `none`: that reads as `Optional.none` wherever a status is optional.)
        NoPlan,
        Active,
        Ending,
        OnHold,
    }

    /// The raw values: `none`, `active`, `ending`, `on_hold`.
    internal static string RawStatus(StatusType status) => status switch
    {
        StatusType.NoPlan => "none",
        StatusType.Active => "active",
        StatusType.Ending => "ending",
        StatusType.OnHold => "on_hold",
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };

    /// A status this build doesn't know reads as none: nothing is promised that the server didn't say.
    internal static StatusType ReadStatus(string raw) => raw switch
    {
        "active" => StatusType.Active,
        "ending" => StatusType.Ending,
        "on_hold" => StatusType.OnHold,
        _ => StatusType.NoPlan,
    };

    /// What the packs bought on top of the month have left, all together. Present only while some pack has
    /// use left.
    public sealed record PackType
    {
        /// Whole percent of all unexpired packs' use that is left.
        [JsonRequired] public int Left { get; set; }
        /// The latest expiry among the packs with use left; as the server wrote it.
        [JsonRequired] public string Until { get; set; }

        public PackType(int left, string until) { Left = left; Until = until; }

        [JsonIgnore] public int PercentLeft => Math.Min(Math.Max(Left, 0), 100);
        [JsonIgnore] public DateTimeOffset? UntilDate => PlanState.Date(Until);
    }

    /// What one typical interview, lesson, report or summary uses, as a whole percent of the month's share (of one pack's, with no
    /// month). Each is absent when the server doesn't say, and nothing is shown for it then.
    [JsonConverter(typeof(EstimatesCoding))]
    public sealed record EstimatesType
    {
        public int? Interview { get; set; }
        public int? Lesson { get; set; }
        public int? Report { get; set; }
        public int? Summary { get; set; }
        /// A help session's; optional in `formats/plan.yaml`, so an older server's reply has none.
        public int? Help { get; set; }
        /// A With AI practice's and interview's; sent only once measured, so most replies have neither.
        public int? Assisted { get; set; }
        public int? AssistedInterview { get; set; }

        public EstimatesType(
            int? interview = null, int? lesson = null, int? report = null, int? summary = null, int? help = null, int? assisted = null,
            int? assistedInterview = null)
        {
            Interview = interview; Lesson = lesson; Report = report; Summary = summary; Help = help;
            Assisted = assisted; AssistedInterview = assistedInterview;
        }

        /// Read from an object: one field that isn't a whole number costs only itself.
        internal static EstimatesType Read(JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Object) throw new JsonException("estimates is not an object.");
            int? read(string key) =>
                element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
                    ? Math.Min(Math.Max(number, 0), 100)
                    : null;
            return new EstimatesType(read("interview"), read("lesson"), read("report"), read("summary"), read("help"), read("assisted"),
                read("assistedInterview"));
        }

        internal void Write(Utf8JsonWriter writer)
        {
            writer.WriteStartObject();
            void write(string key, int? value) { if (value is { } v) writer.WriteNumber(key, v); }
            write("interview", Interview); write("lesson", Lesson); write("report", Report); write("summary", Summary); write("help", Help);
            write("assisted", Assisted); write("assistedInterview", AssistedInterview);
            writer.WriteEndObject();
        }
    }

    public StatusType Status { get; set; }
    /// Percent of this month's use, rounded down.
    public int? Used { get; set; }
    /// When use goes back to 0, or the plan ends if `ending`; as the server wrote it.
    public string? Resets { get; set; }
    public PlanRoles? Roles { get; set; }
    /// The answer named roles, and some role was in a form this build can't call (a format added after it): the plan is there,
    /// but this version can't run on it. Not kept in the cache: the next fetch says again.
    public bool RolesUnreadable { get; set; }
    public PackType? Pack { get; set; }
    public EstimatesType? Estimates { get; set; }

    public PlanState(
        StatusType status, int? used = null, string? resets = null, PlanRoles? roles = null, PackType? pack = null, EstimatesType? estimates = null)
    {
        Status = status; Used = used; Resets = resets; Roles = roles; Pack = pack; Estimates = estimates;
    }

    /// The hand-written `Codable`: read field by field, so one this build can't read costs only itself.
    internal sealed class Coding : JsonConverter<PlanState>
    {
        public override PlanState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new JsonException("The plan is not an object.");
            if (!root.TryGetProperty("status", out var status) || status.ValueKind != JsonValueKind.String) throw new JsonException("status is missing.");
            var state = new PlanState(ReadStatus(status.GetString()!));
            if (root.TryGetProperty("used", out var used) && used.ValueKind == JsonValueKind.Number && used.TryGetInt32(out var percent)) state.Used = percent;
            if (root.TryGetProperty("resets", out var resets) && resets.ValueKind == JsonValueKind.String) state.Resets = resets.GetString();
            // Each role on its own: one this build can't call must not cost the answer the others, nor how much of the month is left.
            if (root.TryGetProperty("roles", out var roles) && roles.ValueKind == JsonValueKind.Object)
            {
                var chosen = new Dictionary<string, PlanRoleModel>();
                foreach (var role in roles.EnumerateObject())
                {
                    try
                    {
                        if (role.Value.Deserialize(SessionJson.Default.PlanRoleModel) is { } model) chosen[role.Name] = model;
                    }
                    catch (JsonException) { }
                }
                if (chosen.TryGetValue("talker", out var talker) && chosen.TryGetValue("thinker", out var thinker)
                    && chosen.TryGetValue("report", out var report) && chosen.TryGetValue("teacher", out var teacher))
                {
                    state.Roles = new PlanRoles(talker, thinker, report, teacher, chosen.GetValueOrDefault("assistant"));
                }
                else
                {
                    state.RolesUnreadable = true;
                }
            }
            if (root.TryGetProperty("pack", out var pack))
            {
                try { state.Pack = pack.Deserialize(SessionJson.Default.PackType); }
                catch (JsonException) { }
            }
            if (root.TryGetProperty("estimates", out var estimates))
            {
                try { state.Estimates = EstimatesType.Read(estimates); }
                catch (JsonException) { }
            }
            return state;
        }

        public override void Write(Utf8JsonWriter writer, PlanState value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("status", RawStatus(value.Status));
            if (value.Used is { } used) writer.WriteNumber("used", used);
            if (value.Resets is { } resets) writer.WriteString("resets", resets);
            if (value.Roles is { } roles)
            {
                writer.WritePropertyName("roles");
                JsonSerializer.Serialize(writer, roles, SessionJson.Default.PlanRoles);
            }
            if (value.Pack is { } pack)
            {
                writer.WritePropertyName("pack");
                JsonSerializer.Serialize(writer, pack, SessionJson.Default.PackType);
            }
            if (value.Estimates is { } estimates)
            {
                writer.WritePropertyName("estimates");
                estimates.Write(writer);
            }
            writer.WriteEndObject();
        }
    }

    internal sealed class EstimatesCoding : JsonConverter<EstimatesType>
    {
        public override EstimatesType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            return EstimatesType.Read(document.RootElement);
        }

        public override void Write(Utf8JsonWriter writer, EstimatesType value, JsonSerializerOptions options) => value.Write(writer);
    }

    public static readonly PlanState Empty = new(StatusType.NoPlan);

    /// The monthly plan is running: active, or cancelled but still running.
    public bool HasMonth => Status is StatusType.Active or StatusType.Ending;

    /// Whether calls are allowed now: the month is running, or a pack has use left.
    public bool AllowsCalls => HasMonth || Pack is not null;

    /// "N% used", clamped to 0...100.
    public int PercentUsed => Math.Min(Math.Max(Used ?? 0, 0), 100);

    /// "N% left" of the month, clamped; null with no month.
    public int? MonthPercentLeft => HasMonth ? 100 - PercentUsed : null;

    public DateTimeOffset? ResetsDate => Resets is { } text ? Date(text) : null;

    /// The month still has use in it. A month last seen full whose reset day has passed counts as having some: the server knows, and
    /// asks again at a session's start.
    public bool MonthIsUsable(DateTimeOffset? now = null)
    {
        if (!HasMonth) return false;
        var at = now ?? DateTimeOffset.Now;
        return PercentUsed < 100 || (ResetsDate is { } resets && resets <= at);
    }

    /// A pack has use left. A pack past its expiry has none.
    public bool PackIsUsable(DateTimeOffset? now = null)
    {
        if (Pack is not { } pack || pack.PercentLeft <= 0) return false;
        return pack.UntilDate is not { } until || until > (now ?? DateTimeOffset.Now);
    }

    /// Something could be run on, from what was last seen.
    public bool HasUse(DateTimeOffset? now = null) => MonthIsUsable(now) || PackIsUsable(now);

    /// There was a month or a pack, and none of it has use left: calls answer 402 `used_up`. Not the same as having nothing: that is
    /// `no_plan`.
    public bool IsUsedUp(DateTimeOffset? now = null) => (HasMonth || Pack is not null) && !HasUse(now);

    /// The reset (or end) date as the person reads it, in their own time zone: "Dec 17, 2026".
    public string? ResetsText(TimeZoneInfo? timeZone = null, CultureInfo? locale = null) =>
        ResetsDate is { } date ? PlanFailure.DayText(date, timeZone, locale) : null;

    /// When the packs run out, as the person reads it.
    public string? PackUntilText(TimeZoneInfo? timeZone = null, CultureInfo? locale = null) =>
        Pack?.UntilDate is { } date ? PlanFailure.DayText(date, timeZone, locale) : null;

    /// An internet date-time with no fractional seconds, as `ISO8601DateFormatter` with `.withInternetDateTime` reads it.
    internal static DateTimeOffset? Date(string text)
    {
        if (text.Length < 20 || !(text.EndsWith('Z') || text[^6] is '+' or '-')) return null;
        return DateTimeOffset.TryParseExact(text, "yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
    }
}

/// The signed-in session as the app holds it now. Clients built for a session read it on every request instead of keeping a copy, so
/// after a 401 and a fresh sign-in the same client's Retry sends the new token.
public sealed class PlanSession
{
    private readonly Lock gate = new();
    private string token;
    private string? account;

    /// `account`: the OpenGrind account id the token is for; null when it isn't known.
    public PlanSession(string token, string? account = null) { this.token = token; this.account = account; }

    public string Current { get { lock (gate) return token; } }
    /// The account the token is for now.
    public string? Account { get { lock (gate) return account; } }

    public void Set(string newToken, string? account = null)
    {
        lock (gate) { token = newToken; this.account = account; }
    }

    /// The token, only while it is still `account`'s: after a sign-out and a sign-in as someone else, a session that began as
    /// `account` sends nothing rather than the other account's token (Swift's `current(for:)`).
    public string CurrentFor(string? account)
    {
        lock (gate) return account is null || this.account == account ? token : "";
    }
}

/// Everything a model call through the plan needs: where, and as whom.
public sealed record PlanAccess
{
    public Uri PlanBase { get; set; }
    public PlanSession Source { get; set; }
    /// The account this access began as (`PlanSession.Account` when it was made); calls send no token for any other.
    public string? Account { get; set; }
    public string ClientVersion { get; set; }
    public HttpClient UrlSession { get; set; }

    /// `clientVersion` is `CommunityClient.ClientVersion` when null; `urlSession` the shared client.
    public PlanAccess(Uri planBase, PlanSession session, string? clientVersion = null, HttpClient? urlSession = null)
    {
        PlanBase = planBase; Source = session; ClientVersion = clientVersion ?? CommunityClient.ClientVersion; UrlSession = urlSession ?? SessionHttp.Shared;
        Account = session.Account;
    }

    public PlanAccess(Uri planBase, string session, string? clientVersion = null, HttpClient? urlSession = null)
        : this(planBase, new PlanSession(session), clientVersion, urlSession) { }

    /// The token right now, if it is still the account this access began as.
    public string Session => Source.CurrentFor(Account);

    public PlanClient Client => new(PlanBase, Session, ClientVersion, UrlSession);

    /// The base address a format's client is given.
    public Uri Base(PlanFormat format) => SessionHttp.Appending(PlanBase, format.Path);

    /// What the plan's server asks of every model call besides the session.
    public Dictionary<string, string> Headers(ModelRole role) =>
        new() { ["OpenGrind-Client"] = ClientVersion, ["OpenGrind-Role"] = role.Id };
}

/// Why a call to the plan's server failed, from its `{error: {code, message}}`. Each case is a nested class; match with `is`
/// (`failure is PlanFailure.UsedUp`). `Message` is `Line`.
public abstract class PlanFailure : Exception
{
    private PlanFailure() { }

    /// A 401: the session expired, or the account no longer exists. Either way, sign in again.
    public sealed class Unauthorized() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is Unauthorized;
        public override int GetHashCode() => 1;
    }

    /// A 403 `forbidden`: the plan isn't available to this account. Never retried.
    public sealed class Forbidden() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is Forbidden;
        public override int GetHashCode() => 2;
    }

    public sealed class NoPlan() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is NoPlan;
        public override int GetHashCode() => 3;
    }

    public sealed class UsedUp() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is UsedUp;
        public override int GetHashCode() => 4;
    }

    public sealed class DailyLimit() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is DailyLimit;
        public override int GetHashCode() => 5;
    }

    public sealed class WrongModel() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is WrongModel;
        public override int GetHashCode() => 6;
    }

    /// A 409 `conflict`: a checkout while a plan is active. `ErrorMessage` is the server's words.
    public sealed class Conflict(string message) : PlanFailure
    {
        public string ErrorMessage { get; } = message;
        public override bool Equals(object? obj) => obj is Conflict o && o.ErrorMessage == ErrorMessage;
        public override int GetHashCode() => HashCode.Combine(7, ErrorMessage);
    }

    public sealed class UpdateRequired() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is UpdateRequired;
        public override int GetHashCode() => 8;
    }

    /// A 429 `rate_limited`: another call of this account, a report, is running close to the limit.
    public sealed class RateLimited() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is RateLimited;
        public override int GetHashCode() => 9;
    }

    /// A 503 `unavailable`: the account couldn't be checked just now. Temporary.
    public sealed class Unavailable() : PlanFailure
    {
        public override bool Equals(object? obj) => obj is Unavailable;
        public override int GetHashCode() => 10;
    }

    public sealed class Other(int status, string message) : PlanFailure
    {
        public int Status { get; } = status;
        public string ErrorMessage { get; } = message;
        public override bool Equals(object? obj) => obj is Other o && o.Status == Status && o.ErrorMessage == ErrorMessage;
        public override int GetHashCode() => HashCode.Combine(11, Status, ErrorMessage);
    }

    public sealed class Offline(string detail) : PlanFailure
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is Offline o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(12, Detail);
    }

    /// Sorts an answer by its `error.code`; the status stands in for a body that isn't the server's.
    public static PlanFailure Read(int status, string? code, string? message) => (code ?? "", status) switch
    {
        ("unauthorized", _) or (_, 401) => new Unauthorized(),
        ("forbidden", _) or (_, 403) => new Forbidden(),
        ("rate_limited", _) => new RateLimited(),
        ("unavailable", _) or (_, 503) => new Unavailable(),
        ("used_up", _) => new UsedUp(),
        ("no_plan", _) => new NoPlan(),
        ("daily_limit", _) => new DailyLimit(),
        ("wrong_model", _) => new WrongModel(),
        ("conflict", _) => new Conflict(message ?? "That isn't possible now."),
        ("update_required", _) or (_, 426) => new UpdateRequired(),
        _ => new Other(status, message ?? $"The plan's server answered {status}."),
    };

    public static PlanFailure Read(int status, byte[] body)
    {
        var error = CommunityClient.ParseObject(body)?["error"];
        var message = error?["message"]?.StringValue;
        return Read(status, error?["code"]?.StringValue, message is { Length: > 0 } ? message : null);
    }

    /// From a model failure's detail ("HTTP 402 used_up: …", `ModelFailure.Detail`).
    public static PlanFailure Read(string detail)
    {
        // Signed out mid-session: the client had no session to send in the key's place.
        if (detail == "No API key.") return new Unauthorized();
        if (detail.StartsWith("Connection: ", StringComparison.Ordinal)) return new Offline(detail["Connection: ".Length..]);
        if (!detail.StartsWith("HTTP ", StringComparison.Ordinal)) return new Other(0, detail);
        var head = detail[5..];
        var colon = head.IndexOf(':');
        var first = colon < 0 ? head : head[..colon];
        var words = first.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var message = colon < 0 ? null : head[(colon + 1)..].Trim(' ');
        return Read(words.Length > 0 && int.TryParse(words[0], NumberStyles.None, CultureInfo.InvariantCulture, out var status) ? status : 0,
            words.Length > 1 ? words[1] : null, message);
    }

    /// The failure as a model call's own error, so a failure met while recovering reads the same in a room as one from the call.
    public ChatModelError ChatError => this switch
    {
        Unauthorized => new ChatModelError.Http(401, "unauthorized", Sentences().Reason),
        Forbidden => new ChatModelError.Http(403, "forbidden", Sentences().Reason),
        RateLimited => new ChatModelError.Http(429, "rate_limited", Sentences().Reason),
        Unavailable => new ChatModelError.Http(503, "unavailable", Sentences().Reason),
        NoPlan => new ChatModelError.Http(402, "no_plan", Sentences().Reason),
        UsedUp => new ChatModelError.Http(402, "used_up", Sentences().Reason),
        DailyLimit => new ChatModelError.Http(429, "daily_limit", Sentences().Reason),
        WrongModel => new ChatModelError.Http(409, "wrong_model", Sentences().Reason),
        Conflict c => new ChatModelError.Http(409, "conflict", c.ErrorMessage),
        UpdateRequired => new ChatModelError.Http(426, "update_required", Sentences().Reason),
        Other o => new ChatModelError.Http(o.Status, null, o.ErrorMessage),
        Offline o => new ChatModelError.Transport(o.Detail),
        _ => throw new InvalidOperationException(),
    };

    /// Swift's `errorDescription`.
    public override string Message => Line;

    /// The words for a person, in the same words as the plan's sheet and card (`PlanWords`). `resets` is the plan's reset date from
    /// the last fetch, and `packOnly` says the use was a pack's, with no month; `now` and the time zone read the daily limit's hour:
    /// it is back at 00:00 UTC, said in the person's own time. Never the network's own text: that is under Details.
    public (string Reason, string? Advice) Sentences(
        DateTimeOffset? resets = null, bool packOnly = false, DateTimeOffset? now = null, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        switch (this)
        {
            case Unauthorized:
                return ("Your sign-in has expired.", "Sign in again to go on with the plan.");
            case Forbidden:
                return ("Sorry, the plan isn't available for this account.", "Your own key still works for Learn and Interview.");
            case RateLimited:
                return ("Your report is still being written on the plan.", "Try again in a moment.");
            case Unavailable:
                return ("Couldn't check your plan just now.", "Try again shortly.");
            case NoPlan:
                return ($"{PlanWords.NoPlanTitle}.", "Get the monthly plan or buy a pack, or use your own key.");
            case UsedUp:
            {
                if (packOnly) return ($"{PlanWords.PacksUsedUpTitle}.", "You can buy another pack, or use your own key.");
                var when = resets is { } r ? $" It resets on {DayText(r, timeZone, locale)}." : "";
                return ($"{PlanWords.MonthUsedUpTitle}.{when}", "You can buy a pack, or use your own key.");
            }
            case DailyLimit:
                return ($"Today's limit on the plan is reached. It's back {BackText(now ?? DateTimeOffset.Now, timeZone ?? TimeZoneInfo.Local, locale ?? CultureInfo.InvariantCulture)}.",
                    "You can use your own key until then.");
            case WrongModel:
                return ("The plan changed its models during the session.", "Retry, and it goes on with the plan's new model.");
            case Conflict c:
                return (c.ErrorMessage, null);
            case UpdateRequired:
                return ("This version of OpenGrind is too old for the plan.", "Update the app.");
            case Other o:
                if (o.Status == 0) return ("The call through the plan didn't finish.", "Retry in a moment.");
                if (o.Status >= 500) return ("The plan's server is having trouble right now.", "Retry in a moment.");
                return (o.ErrorMessage, null);
            case Offline:
                return ("Couldn't reach the plan's server.", "Check the connection, then try again.");
            default:
                throw new InvalidOperationException();
        }
    }

    /// When the daily limit lifts, with its day: "today at 7:00 PM", "tomorrow at 5:30 AM".
    internal static string BackText(DateTimeOffset now, TimeZoneInfo timeZone, CultureInfo locale)
    {
        var back = NextMidnightUTC(now);
        var day = TimeZoneInfo.ConvertTime(back, timeZone).Date == TimeZoneInfo.ConvertTime(now, timeZone).Date ? "today" : "tomorrow";
        return $"{day} at {TimeText(back, timeZone, locale)}";
    }

    /// A failed call in a room or a report, headed by its cause: the title is what happened ("This month's plan is used up"), the
    /// reason what follows from it, and the advice what to do. The same words as the sheet, Setup's row and the card.
    public (string Title, string Reason, string Advice, string? Symbol) Headline(
        DateTimeOffset? resets = null, bool packOnly = false, DateTimeOffset? now = null, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        switch (this)
        {
            case Unauthorized:
                return (PlanWords.SignInAgainTitle, "Sign in again and the session carries on where it stopped.", "", "person.badge.key");
            case Forbidden:
                return (PlanWords.RefusedTitle, "Sorry: this account can't use the OpenGrind plan.",
                    "Your own key still works for Learn and Interview.", "hand.raised");
            case RateLimited:
                return ("The report is still being written", "Your plan is busy with it for a moment.", "Try again in a moment.", "hourglass");
            case Unavailable:
                return (PlanWords.CouldntCheckTitle, "The plan's server couldn't check your account just now.", "Try again shortly.", null);
            case NoPlan:
                return (PlanWords.NoPlanTitle, "Learn and Interview need the monthly plan or a pack.", "Get one, or use your own key.", "sparkles");
            case UsedUp:
            {
                if (packOnly) return (PlanWords.PacksUsedUpTitle, "Nothing is left on them.", "You can buy another pack, or use your own key.", "gauge.with.dots.needle.100percent");
                var when = resets is { } r ? $"It resets on {DayText(r, timeZone, locale)}." : "Nothing is left of this month.";
                return (PlanWords.MonthUsedUpTitle, when, "You can buy a pack, or use your own key.", "gauge.with.dots.needle.100percent");
            }
            case DailyLimit:
                return ("Today's limit is reached", $"The plan is back {BackText(now ?? DateTimeOffset.Now, timeZone ?? TimeZoneInfo.Local, locale ?? CultureInfo.InvariantCulture)}.",
                    "You can use your own key until then.", "clock");
            case UpdateRequired:
                return ("This version is too old for the plan", "The plan needs a newer OpenGrind.", "Update the app.", "arrow.down.circle");
            case WrongModel:
                return ("The plan changed its models", "The plan chose a new model during the session.", "Retry, and it goes on with the new one.", null);
            case Offline:
                return ("Couldn't reach the plan's server", "The network may be down.", "Check the connection, then try again.", null);
            case Conflict c:
                return ("The plan said no", c.ErrorMessage, "", null);
            case Other:
            {
                var words = Sentences();
                return ("The call through the plan failed", words.Reason, words.Advice ?? "Retry in a moment.", null);
            }
            default:
                throw new InvalidOperationException();
        }
    }

    /// The reason and the advice as one line.
    public string Line
    {
        get
        {
            var words = Sentences();
            return words.Reason + (words.Advice is { } advice ? $" {advice}" : "");
        }
    }

    /// The day as en-US's medium style writes it ("Dec 17, 2026"), in `timeZone`. The app runs with invariant globalization (`InvariantGlobalization`),
    /// so the pattern is fixed; `locale` gives the month names, the invariant culture's when null.
    public static string DayText(DateTimeOffset date, TimeZoneInfo? timeZone = null, CultureInfo? locale = null) =>
        TimeZoneInfo.ConvertTime(date, timeZone ?? TimeZoneInfo.Local).ToString("MMM d, yyyy", locale ?? CultureInfo.InvariantCulture);

    /// The time as en-US's short style writes it ("7:00 PM"), in `timeZone`.
    public static string TimeText(DateTimeOffset date, TimeZoneInfo? timeZone = null, CultureInfo? locale = null) =>
        TimeZoneInfo.ConvertTime(date, timeZone ?? TimeZoneInfo.Local).ToString("h:mm tt", locale ?? CultureInfo.InvariantCulture);

    /// The next 00:00 UTC after `date`, when the daily limit lifts.
    public static DateTimeOffset NextMidnightUTC(DateTimeOffset date) =>
        new(date.UtcDateTime.Date.AddDays(1), TimeSpan.Zero);
}

/// What a checkout page sells: the monthly plan, or a pack that is used after the month runs out.
[JsonConverter(typeof(RawEnum<PlanCheckoutKind>))]
public enum PlanCheckoutKind { Monthly, Pack }

/// The plan server's three routes the app calls itself (`formats/plan.yaml`): its state, a checkout page, the page to manage it.
public sealed record PlanClient
{
    public Uri PlanBase { get; set; }
    public string Session { get; set; }
    public string ClientVersion { get; set; }
    public HttpClient UrlSession { get; set; }

    /// `clientVersion` is `CommunityClient.ClientVersion` when null; `urlSession` the shared client.
    public PlanClient(Uri planBase, string session, string? clientVersion = null, HttpClient? urlSession = null)
    {
        PlanBase = planBase; Session = session; ClientVersion = clientVersion ?? CommunityClient.ClientVersion; UrlSession = urlSession ?? SessionHttp.Shared;
    }

    /// Throws a `PlanFailure`.
    public async Task<PlanState> Plan()
    {
        var data = await Send("GET", "v1/plan").ConfigureAwait(false);
        try
        {
            return JsonSerializer.Deserialize(data, SessionJson.Default.PlanState) ?? throw new JsonException("null");
        }
        catch (JsonException)
        {
            throw new PlanFailure.Other(200, "The plan's server sent an answer this version can't read.");
        }
    }

    /// The checkout page for the monthly plan or a pack, to open in the browser.
    public Task<Uri> Checkout(PlanCheckoutKind kind = PlanCheckoutKind.Monthly) =>
        Page("v1/plan/checkout", new Dictionary<string, string> { ["kind"] = RawEnum.Of(kind) });

    /// The page for cancelling, the card and receipts, to open in the browser.
    public Task<Uri> Manage() => Page("v1/plan/manage");

    private async Task<Uri> Page(string path, Dictionary<string, string>? body = null)
    {
        var data = await Send("POST", path, body).ConfigureAwait(false);
        var page = CommunityClient.ParseObject(data)?["page"]?.StringValue;
        // A page opens in the browser, so only a secure address is taken.
        if (page is null || !page.StartsWith("https://", StringComparison.Ordinal) || !Uri.TryCreate(page, UriKind.Absolute, out var url))
            throw new PlanFailure.Other(200, "The plan's server didn't send a page to open.");
        return url;
    }

    private async Task<byte[]> Send(string method, string path, Dictionary<string, string>? body = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), SessionHttp.Appending(PlanBase, path));
        if (body is not null)
        {
            var sorted = new JSONValue.Object(body.ToDictionary(pair => pair.Key, pair => (JSONValue)pair.Value));
            request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(sorted.CompactText));
            request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json");
        }
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation("OpenGrind-Client", ClientVersion);
        request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {Session}");
        HttpReply reply;
        try
        {
            reply = await SessionHttp.Send(UrlSession, request, TimeSpan.FromSeconds(30)).ConfigureAwait(false);
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            throw new PlanFailure.Offline(error.Message);
        }
        if (reply.Status is < 200 or >= 300) throw PlanFailure.Read(reply.Status, reply.Body);
        return reply.Body;
    }
}

// MARK: - Cache

/// The plan as last seen, kept on this PC so the start check can answer with no network and no prompt. Nothing here
/// is a secret: a status, a percentage and a date.
public sealed record PlanCache
{
    public string FileURL { get; }

    public PlanCache(string fileURL) { FileURL = fileURL; }

    public PlanState? Load()
    {
        try { return JsonSerializer.Deserialize(File.ReadAllBytes(FileURL), SessionJson.Default.PlanState); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }

    public void Save(PlanState state)
    {
        try
        {
            var data = JsonSerializer.SerializeToUtf8Bytes(state, SessionJson.Default.PlanState);
            if (Path.GetDirectoryName(FileURL) is { Length: > 0 } folder) Directory.CreateDirectory(folder);
            AtomicFile.Write(FileURL, data);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    public void Delete()
    {
        try { File.Delete(FileURL); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }
}

// MARK: - The start check

/// What the start check says about "Use my plan", from what was last seen and nothing else: no network, no credential store.
public enum PlanStartCheck
{
    /// Signed in, and the month or a pack has use left.
    Ready,
    /// Nobody is signed in.
    SignIn,
    /// No plan or pack was seen, or it ended: buying one fixes it.
    Buy,
    /// A payment failed: the manage page fixes it.
    FixPayment,
    /// There was a month or a pack and none of it has use left.
    UsedUp,
    /// Nothing is known yet and a check is running. Not ready, and nothing to buy.
    Checking,
    /// Nothing is known: the check failed, or hasn't run. Not ready, and nothing to buy: a subscriber mustn't be sold a pack because
    /// the check didn't answer.
    Unknown,
    /// The sign-in the plan was asked with has expired, or its account is gone: sign in again.
    SignInAgain,
    /// The plan isn't available to this account (403 `forbidden`).
    Refused,
    /// This version can't use the plan (426, or roles it can't read): update the app, or use your own key. Nothing to buy.
    UpdateRequired,
}

public static class PlanStartCheckExtensions
{
    extension(PlanStartCheck)
    {
        /// `checking`: a check of the plan is in flight. `failure`: why the last check failed; null when it answered.
        public static PlanStartCheck Evaluate(
            bool signedIn, PlanState? plan, bool checking = false, PlanFailure? failure = null, DateTimeOffset? now = null)
        {
            if (!signedIn) return PlanStartCheck.SignIn;
            if (failure is PlanFailure.Unauthorized) return PlanStartCheck.SignInAgain;
            if (failure is PlanFailure.Forbidden) return PlanStartCheck.Refused;
            // This version can't call the plan's models: not ready, and nothing to buy. The row says why and offers the person's own key.
            if (failure is PlanFailure.UpdateRequired) return PlanStartCheck.UpdateRequired;
            // Never seen: until the server says, there is no telling whether a plan was bought.
            if (plan is null) return checking ? PlanStartCheck.Checking : PlanStartCheck.Unknown;
            var at = now ?? DateTimeOffset.Now;
            if (plan.HasUse(at)) return PlanStartCheck.Ready;
            if (plan.IsUsedUp(at)) return PlanStartCheck.UsedUp;
            return plan.Status == PlanState.StatusType.OnHold ? PlanStartCheck.FixPayment : PlanStartCheck.Buy;
        }
    }
}

// MARK: - Roles

public sealed partial record ModelSettings
{
    /// These settings with every role set to what the plan chose, for one session only: the person's own choices stay in their
    /// settings file. A role the plan gave no effort runs at the app's default for that role.
    public ModelSettings Applying(PlanRoles roles)
    {
        var result = this with { Drawer = Drawer is null ? null : Drawer with { }, Previous = new(Previous) };
        foreach (var role in Enum.GetValues<ModelRole>()) result[role] = RoleModelFor(role, roles[role]);
        return result;
    }

    /// One role as the plan chose it (Swift's `roleModel(for:from:)`: a method can't be named as its type).
    public RoleModel RoleModelFor(ModelRole role, PlanRoleModel chosen)
    {
        var effort = RawEnum.Parse<Effort>(chosen.Effort) ?? new ModelSettings()[role].Effort;
        return new RoleModel(chosen.Model, effort, chosen.Format.Provider, new PlanRoute(chosen.Format, role));
    }
}

public sealed partial record OpenGrindSettings
{
    /// These settings as one plan session runs them.
    public OpenGrindSettings Applying(PlanRoles roles)
    {
        var copy = Copy();
        copy.Models = Models.Applying(roles);
        return copy;
    }

    /// Whether any role runs through the plan.
    [JsonIgnore]
    public bool RunsOnPlan => Enum.GetValues<ModelRole>().Any(role => Models[role].Plan is not null);
}

// MARK: - A role's model through the plan

/// A role's client through the plan, which asks again for the plan's models once when the server says the model isn't the role's
/// (`wrong_model`, a plan that changed its table mid-session) and repeats the call with the new one. The model sent is always the
/// plan's current choice for the role, and once the choice has changed the request's own settings follow it: its effort, and for the
/// speaking role the thinking and the token budget that a model which can't turn thinking off needs (`Adjusting`).
public sealed class PlanRoutedModel : IChatModel
{
    /// Swift's `Build`: makes a client for the plan's choice.
    public delegate IChatModel Build(PlanRoleModel chosen);
    /// The plan's current choice for the role. Throws the plan's own failure (a 401, no plan) so it reaches the room as itself.
    public delegate Task<PlanRoleModel> Refetch();

    public string ProviderName { get; }
    public ModelRole Role { get; }
    private sealed record Current(IChatModel Client, string Model, PlanRoleModel? Choice);
    private readonly Lock gate = new();
    private Current current;
    private readonly Build build;
    private readonly Refetch refetch;

    public PlanRoutedModel(string providerName, ModelRole role, IChatModel client, string model, Build build, Refetch refetch)
    {
        ProviderName = providerName;
        Role = role;
        current = new Current(client, model, null);
        this.build = build;
        this.refetch = refetch;
    }

    public bool AcceptsImages(string model)
    {
        Current now;
        lock (gate) now = current;
        return now.Client.AcceptsImages(now.Model);
    }

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request) => Run(request);

    private async IAsyncEnumerable<ChatEvent> Run(ChatRequest request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var retried = false;
        while (true)
        {
            Current now;
            lock (gate) now = current;
            var call = now.Choice is { } choice ? Adjusting(request, Role, choice) : request with { Model = now.Model };
            var delivered = false;
            ChatModelError? failed = null;
            var events = now.Client.Stream(call).GetAsyncEnumerator(cancellationToken);
            try
            {
                while (true)
                {
                    ChatEvent next;
                    try
                    {
                        if (!await events.MoveNextAsync().ConfigureAwait(false)) break;
                        next = events.Current;
                    }
                    catch (ChatModelError error)
                    {
                        failed = error;
                        break;
                    }
                    delivered = true;
                    yield return next;
                }
            }
            finally
            {
                await events.DisposeAsync().ConfigureAwait(false);
            }
            if (failed is null) yield break;
            if (delivered || retried || !IsWrongModel(failed) || cancellationToken.IsCancellationRequested)
                ExceptionDispatchInfo.Throw(failed);
            retried = true;
            PlanRoleModel chosen;
            try
            {
                chosen = await refetch().ConfigureAwait(false);
            }
            catch (PlanFailure planFailure)
            {
                // A 401, a month used up, no plan: say that, not the wrong-model answer that led here.
                throw planFailure.ChatError;
            }
            IChatModel client;
            try
            {
                client = build(chosen);
            }
            catch
            {
                ExceptionDispatchInfo.Throw(failed);
                throw;
            }
            lock (gate) current = new Current(client, chosen.Model, chosen);
        }
    }

    internal static bool IsWrongModel(ChatModelError error) => error is ChatModelError.Http { Status: 409, Type: "wrong_model" };

    /// `request` as the plan's new choice for `role` wants it. The engine fixed the request's effort, thinking and token budget at the
    /// session's start from the model the plan gave then; a model that can't turn thinking off needs the larger budget the start would
    /// have given it, and the new effort, or its first answer could be spent thinking and come back empty.
    public static ChatRequest Adjusting(ChatRequest request, ModelRole role, PlanRoleModel chosen)
    {
        var choice = new ModelSettings().RoleModelFor(role, chosen);
        var call = request with { Model = choice.Model };
        switch (role)
        {
            case ModelRole.Talker or ModelRole.Teacher:
            {
                var settings = new OpenGrindSettings();
                settings.Models.Talker = choice;
                var engine = settings.EngineSettings();
                call.Effort = engine.TalkerEffort;
                call.MaxTokens = Math.Max(request.MaxTokens, engine.TalkerMaxTokens);
                if (PlanRoute.ReplyCap(role) is { } cap) call.MaxTokens = Math.Min(call.MaxTokens, cap);
                break;
            }
            default:
                call.Effort = choice.Effort;
                break;
        }
        return call;
    }
}
