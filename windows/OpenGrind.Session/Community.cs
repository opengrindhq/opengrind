// Ported in part: all but `AccountKeychain`, the Mac's Keychain store of the signed-in account. The Windows twin is a platform file, an `IAccountStoring`
// over the Credential Manager in OpenGrind.App/Platform (it keeps `Account.ToJson()` under `Account.AccountService`).
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// The write side: signing in with GitHub or Google, sharing an interview, "I was asked this too", helpful votes, reports and flags. Reads never
/// come here; they are static files.
///
/// Sign-in is GitHub's device flow: the app shows a short code, the user enters it on GitHub, and the app receives a token. No client
/// secret exists anywhere, so none ships in the app. The token is sent once to the API, which reads the account's id and creation date from GitHub,
/// stores a salted hash of the id, and answers with its own session token. Only the session token is kept, in the credential store; the GitHub token is
/// dropped. Google's sign-in is `GoogleSignIn`; its ID token goes to the API the same way. Either login can be added to a signed-in
/// account by sending the current session along.
public sealed partial record CommunityClient
{
    public Uri ApiBase { get; set; }
    /// The OpenGrind GitHub OAuth app's client id (public by design); empty when this build has none.
    public string GithubClientID { get; set; }
    /// The HTTP client every call goes through: the shared one, or a test's over a stub handler.
    public HttpClient Session { get; set; }

    /// The Mac's `init(apiBase:githubClientID:session:)`; `apiBase` is `ServerFile.DefaultBaseURL` when null.
    public CommunityClient(string githubClientID, Uri? apiBase = null, HttpClient? session = null)
    {
        ApiBase = apiBase ?? ServerFile.DefaultBaseURL;
        GithubClientID = githubClientID;
        Session = session ?? SessionHttp.Shared;
    }

    /// The two logins an account can hold.
    [JsonConverter(typeof(RawEnum<Login>))]
    public enum Login { Github, Google }

    public abstract class CommunityError : Exception
    {
        private CommunityError(string message) : base(message) { }

        public sealed class NotConfigured() : CommunityError("Sign-in isn't set up in this build: it has no GitHub client id.")
        {
            public override bool Equals(object? obj) => obj is NotConfigured;
            public override int GetHashCode() => 1;
        }

        public sealed class SignInExpired() : CommunityError("The code expired before it was entered. Start again for a new one.")
        {
            public override bool Equals(object? obj) => obj is SignInExpired;
            public override int GetHashCode() => 2;
        }

        public sealed class SignInDenied() : CommunityError("Sign-in was cancelled on GitHub.")
        {
            public override bool Equals(object? obj) => obj is SignInDenied;
            public override int GetHashCode() => 3;
        }

        public sealed class Server(int status, string errorMessage) : CommunityError(errorMessage)
        {
            public int Status { get; } = status;
            public string ErrorMessage { get; } = errorMessage;
            public override bool Equals(object? obj) => obj is Server o && o.Status == Status && o.ErrorMessage == ErrorMessage;
            public override int GetHashCode() => HashCode.Combine(4, Status, ErrorMessage);
        }

        public sealed class Offline(string detail) : CommunityError($"Couldn't reach OpenGrind: {detail}")
        {
            public string Detail { get; } = detail;
            public override bool Equals(object? obj) => obj is Offline o && o.Detail == Detail;
            public override int GetHashCode() => HashCode.Combine(5, Detail);
        }

        /// The login already belongs to another account (a 409 `conflict` when adding one).
        public sealed class LoginBelongsElsewhere(Login login)
            : CommunityError($"That {login.DisplayName} login already belongs to another OpenGrind account. Sign out, then sign in with it instead.")
        {
            public Login Login { get; } = login;
            public override bool Equals(object? obj) => obj is LoginBelongsElsewhere o && o.Login == Login;
            public override int GetHashCode() => HashCode.Combine(6, Login);
        }
    }

    // MARK: - GitHub device flow

    /// GitHub's answer to a request for a device code (`deviceCode` is `DeviceCodeValue`: a member can't be named as its type).
    public sealed record DeviceCode(
        [property: JsonPropertyName("device_code")] string DeviceCodeValue,
        [property: JsonPropertyName("user_code")] string UserCode,
        [property: JsonPropertyName("verification_uri")] Uri VerificationURI,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        int Interval);

    public async Task<DeviceCode> StartSignIn()
    {
        if (GithubClientID.Length == 0) throw new CommunityError.NotConfigured();
        var data = await PostForm(new Uri("https://github.com/login/device/code"), [("client_id", GithubClientID), ("scope", "")]).ConfigureAwait(false);
        try
        {
            return JsonSerializer.Deserialize(data, SessionJson.Default.DeviceCode) ?? throw new JsonException("null");
        }
        catch (JsonException)
        {
            throw new CommunityError.Server(0, GithubError(data) ?? "GitHub didn't start sign-in.");
        }
    }

    /// Polls GitHub until the code is entered, then signs in to OpenGrind with the token.
    public async Task<Account> FinishSignIn(DeviceCode code, Account? linkingTo = null, CancellationToken cancellationToken = default)
    {
        var interval = Math.Max(code.Interval, 5);
        var deadline = DateTimeOffset.UtcNow.AddSeconds(code.ExpiresIn);
        while (DateTimeOffset.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromSeconds(interval), cancellationToken).ConfigureAwait(false);
            var data = await PostForm(new Uri("https://github.com/login/oauth/access_token"),
            [
                ("client_id", GithubClientID), ("device_code", code.DeviceCodeValue), ("grant_type", "urn:ietf:params:oauth:grant-type:device_code"),
            ]).ConfigureAwait(false);
            var reply = ParseObject(data);
            if (reply?["access_token"]?.StringValue is { } token) return await ExchangeGithubToken(token, linkingTo).ConfigureAwait(false);
            var error = reply?["error"]?.StringValue;
            switch (error)
            {
                case "authorization_pending": continue;
                case "slow_down": interval += 5; break;
                case "expired_token": throw new CommunityError.SignInExpired();
                case "access_denied": throw new CommunityError.SignInDenied();
                default: throw new CommunityError.Server(0, reply?["error_description"]?.StringValue ?? error ?? "GitHub refused sign-in.");
            }
        }
        throw new CommunityError.SignInExpired();
    }

    /// An OpenGrind session for a GitHub token (`exchange(githubToken:linkingTo:)`). With `linkingTo`, the login is added to that account instead of making a new one.
    public Task<Account> ExchangeGithubToken(string githubToken, Account? linkingTo = null) =>
        SignIn(Login.Github, new Dictionary<string, string> { ["githubToken"] = githubToken }, linkingTo);

    /// An OpenGrind session for Google's ID token (`GoogleSignIn.IdToken`; `exchange(googleIDToken:linkingTo:)`). With `linkingTo`, the login is added to that account.
    public Task<Account> ExchangeGoogleIDToken(string googleIDToken, Account? linkingTo = null) =>
        SignIn(Login.Google, new Dictionary<string, string> { ["idToken"] = googleIDToken }, linkingTo);

    private async Task<Account> SignIn(Login login, Dictionary<string, string> body, Account? account)
    {
        SignInReply reply;
        try
        {
            reply = await Call("POST", $"v1/auth/{RawEnum.Of(login)}", JsonSerializer.Serialize(body, SessionJson.Default.DictionaryStringString), account?.Session, SessionJson.Default.SignInReply).ConfigureAwait(false);
        }
        catch (CommunityError.Server error) when (error.Status == 409)
        {
            throw new CommunityError.LoginBelongsElsewhere(login);
        }
        return Account.Of(reply, login, account);
    }

    [JsonConverter(typeof(Coding))]
    public sealed record Account
    {
        /// The Credential Manager target the Windows store keeps the account under (`AccountKeychain.service`).
        public const string AccountService = "com.dev.opengrind.account";

        public string Session { get; set; }
        /// The login last signed in with: a GitHub username, or the Google email, shown to the person and never sent anywhere else.
        public string Login { get; set; }
        /// When the account was made: kept from the GitHub-only days; nothing reads it for a rule any more.
        public string Since { get; set; }
        public bool CanPost { get; set; }
        public string? WaitReason { get; set; }
        /// Which logins the account holds. An account saved before Google existed is a GitHub one.
        public List<CommunityClient.Login> Logins { get; set; } = [CommunityClient.Login.Github];
        /// The GitHub username, kept on this PC only to offer it as a name on a post. Never the Google email: that would put an address on a public post.
        public string? GithubName { get; set; }
        /// The Google email, kept on this PC only to show which Google account is signed in.
        public string? GoogleEmail { get; set; }

        /// Why this account can't share yet, in the word the share button uses. The server writes one reason for every kind of post, flags included.
        public string? ShareWaitReason => WaitReason?.Replace("can't post", "can't share");

        public Account(
            string session, string login, string since, bool canPost, string? waitReason = null,
            List<CommunityClient.Login>? logins = null, string? githubName = null, string? googleEmail = null)
        {
            logins ??= [CommunityClient.Login.Github];
            Session = session; Login = login; Since = since; CanPost = canPost; WaitReason = waitReason;
            Logins = logins;
            GithubName = githubName ?? (logins.SequenceEqual([CommunityClient.Login.Github]) && googleEmail is null ? login : null);
            GoogleEmail = googleEmail;
        }

        /// The account the API answered with. `Login` is the one just used; the other's name is kept from `previous`, so adding Google to a GitHub
        /// account doesn't lose the username a post can show. (The Mac's `init(reply:login:previous:)`.)
        internal static Account Of(SignInReply reply, CommunityClient.Login used, Account? previous)
        {
            var known = (reply.Account.Logins ?? [used, .. previous?.Logins ?? []]).ToHashSet();
            return new Account(
                reply.Session, reply.Login, reply.Account.Since, reply.Account.CanPost, reply.Account.Reason,
                [.. Enum.GetValues<CommunityClient.Login>().Where(known.Contains)])
            {
                // Set whatever the names come to, null included: the constructor's own default for a GitHub-only account isn't wanted here.
                GithubName = used == CommunityClient.Login.Github ? reply.Login : (known.Contains(CommunityClient.Login.Github) ? previous?.GithubName : null),
                GoogleEmail = used == CommunityClient.Login.Google ? reply.Login : (known.Contains(CommunityClient.Login.Google) ? previous?.GoogleEmail : null),
            };
        }

        /// What the Account pane says for each login the account holds: "GitHub: name", "Google: email".
        public List<string> LoginLines => [.. Logins.Select(login => login switch
        {
            CommunityClient.Login.Github => GithubName is { } name ? $"GitHub: {name}" : "GitHub",
            CommunityClient.Login.Google => GoogleEmail is { } email ? $"Google: {email}" : "Google",
            _ => throw new ArgumentOutOfRangeException(nameof(login)),
        })];

        /// Who the session belongs to: the account id (`u`) in the session token's payload. The token is `payload.signature`, the payload base64url JSON.
        /// Read only to tell whether two sessions are one account; null when the token isn't that shape, which is never taken to mean the same.
        public string? AccountID => AccountIDInSession(Session);

        public static string? AccountIDInSession(string token)
        {
            var payload = token.Split('.')[0];
            if (payload.Length == 0) return null;
            var base64 = payload.Replace('-', '+').Replace('_', '/');
            base64 += new string('=', (4 - base64.Length % 4) % 4);
            JSONValue claims;
            try { claims = JSONValue.Parse(Convert.FromBase64String(base64)); }
            catch (Exception error) when (error is FormatException or JsonException) { return null; }
            return claims["u"] switch
            {
                JSONValue.String { Value: { Length: > 0 } text } => text,
                JSONValue.Int number => number.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                JSONValue.Double number => number.Value.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
                JSONValue.Bool flag => flag.Value ? "1" : "0",
                _ => null,
            };
        }

        /// The login not held yet, which the Account pane offers to add.
        public List<CommunityClient.Login> Linkable => [.. Enum.GetValues<CommunityClient.Login>().Where(login => !Logins.Contains(login))];

        public bool Equals(Account? other) =>
            other is not null && Session == other.Session && Login == other.Login && Since == other.Since && CanPost == other.CanPost
            && WaitReason == other.WaitReason && Logins.SequenceEqual(other.Logins) && GithubName == other.GithubName && GoogleEmail == other.GoogleEmail;

        public override int GetHashCode() => HashCode.Combine(Session, Login, Since, CanPost, WaitReason, GithubName, GoogleEmail);

        /// What the credential store keeps: the account as JSON, as the Mac's `JSONEncoder` writes it.
        public string ToJson() => JsonSerializer.Serialize(this, SessionJson.Default.Account);

        /// The account kept by `ToJson`, or null when the text isn't one.
        public static Account? FromJson(string json)
        {
            try { return JsonSerializer.Deserialize(json, SessionJson.Default.Account); }
            catch (JsonException) { return null; }
        }

        /// Reads what an earlier build kept in the credential store: no logins, no names. Such an account is a GitHub one whose `Login` is the
        /// username. Only such a record, one with no `logins` at all, may take `Login` as the GitHub name: in a record that has them, `Login` is
        /// whatever was signed in with last, which for Google is an email, and a missing `githubName` means there is none.
        public sealed class Coding : JsonConverter<Account>
        {
            public override Account Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var root = document.RootElement;
                if (root.ValueKind != JsonValueKind.Object) throw new JsonException("An account is an object.");
                var session = RequiredString(root, "session");
                var login = RequiredString(root, "login");
                var since = RequiredString(root, "since");
                if (!root.TryGetProperty("canPost", out var canPost) || canPost.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                    throw new JsonException("canPost is missing.");
                var waitReason = OptionalString(root, "waitReason");
                var has = root.TryGetProperty("logins", out var loginsElement);
                List<CommunityClient.Login>? saved = null;
                if (has && loginsElement.ValueKind == JsonValueKind.Array)
                {
                    saved = [];
                    foreach (var item in loginsElement.EnumerateArray())
                    {
                        if (item.ValueKind != JsonValueKind.String || RawEnum.Parse<CommunityClient.Login>(item.GetString()) is not { } parsed) { saved = null; break; }
                        saved.Add(parsed);
                    }
                }
                var legacy = !has;
                return new Account(session, login, since, canPost.GetBoolean(), waitReason, saved ?? [CommunityClient.Login.Github])
                {
                    GithubName = OptionalString(root, "githubName") ?? (legacy ? login : null),
                    GoogleEmail = OptionalString(root, "googleEmail"),
                };
            }

            public override void Write(Utf8JsonWriter writer, Account value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("session", value.Session);
                writer.WriteString("login", value.Login);
                writer.WriteString("since", value.Since);
                writer.WriteBoolean("canPost", value.CanPost);
                if (value.WaitReason is { } reason) writer.WriteString("waitReason", reason);
                writer.WriteStartArray("logins");
                foreach (var login in value.Logins) writer.WriteStringValue(RawEnum.Of(login));
                writer.WriteEndArray();
                if (value.GithubName is { } githubName) writer.WriteString("githubName", githubName);
                if (value.GoogleEmail is { } googleEmail) writer.WriteString("googleEmail", googleEmail);
                writer.WriteEndObject();
            }
        }
    }

    internal sealed record SignInReply(string Session, string Login, AccountState Account);

    [JsonConverter(typeof(Coding))]
    public sealed record AccountState
    {
        public string Since { get; set; } = "";
        public bool CanPost { get; set; }
        public string? Reason { get; set; }
        /// Which logins the account holds; null from a server that doesn't say.
        public List<CommunityClient.Login>? Logins { get; set; }
        /// The account's own recent posts: still being checked, live, or not published and why.
        public List<PostState>? Posts { get; set; }
        /// The account's newest flags. Null when the server didn't say, which isn't the same as none.
        public List<FlagState>? Flags { get; set; }

        public bool Equals(AccountState? other) =>
            other is not null && Since == other.Since && CanPost == other.CanPost && Reason == other.Reason
            && Same(Logins, other.Logins) && Same(Posts, other.Posts) && Same(Flags, other.Flags);

        public override int GetHashCode() => HashCode.Combine(Since, CanPost, Reason);

        private static bool Same<T>(List<T>? a, List<T>? b) => a is null ? b is null : b is not null && a.SequenceEqual(b);

        public sealed class Coding : JsonConverter<AccountState>
        {
            public override AccountState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var root = document.RootElement;
                if (root.ValueKind != JsonValueKind.Object) throw new JsonException("An account state is an object.");
                var state = new AccountState { Since = RequiredString(root, "since") };
                if (!root.TryGetProperty("canPost", out var canPost) || canPost.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                    throw new JsonException("canPost is missing.");
                state.CanPost = canPost.GetBoolean();
                state.Reason = OptionalString(root, "reason");
                // A login this version doesn't know must not cost the answer whether the account may post.
                if (root.TryGetProperty("logins", out var logins) && logins.ValueKind == JsonValueKind.Array && logins.EnumerateArray().All(item => item.ValueKind == JsonValueKind.String))
                {
                    state.Logins = [.. logins.EnumerateArray().Select(item => RawEnum.Parse<CommunityClient.Login>(item.GetString())).OfType<CommunityClient.Login>()];
                }
                if (root.TryGetProperty("posts", out var posts) && posts.ValueKind != JsonValueKind.Null)
                    state.Posts = JsonSerializer.Deserialize(posts, SessionJson.Default.ListPostState);
                // A flag this version can't read must not cost the answer whether the account may post.
                if (root.TryGetProperty("flags", out var flags) && flags.ValueKind != JsonValueKind.Null)
                {
                    try { state.Flags = JsonSerializer.Deserialize(flags, SessionJson.Default.ListFlagState); }
                    catch (JsonException) { state.Flags = null; }
                }
                return state;
            }

            public override void Write(Utf8JsonWriter writer, AccountState value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("since", value.Since);
                writer.WriteBoolean("canPost", value.CanPost);
                if (value.Reason is { } reason) writer.WriteString("reason", reason);
                if (value.Logins is { } logins)
                {
                    writer.WriteStartArray("logins");
                    foreach (var login in logins) writer.WriteStringValue(RawEnum.Of(login));
                    writer.WriteEndArray();
                }
                if (value.Posts is { } posts)
                {
                    writer.WritePropertyName("posts");
                    JsonSerializer.Serialize(writer, posts, SessionJson.Default.ListPostState);
                }
                if (value.Flags is { } flags)
                {
                    writer.WritePropertyName("flags");
                    JsonSerializer.Serialize(writer, flags, SessionJson.Default.ListFlagState);
                }
                writer.WriteEndObject();
            }
        }
    }

    private static string RequiredString(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : throw new JsonException($"{name} is missing.");

    /// A string, or null when the key is absent or null; any other kind of value is an error, as `decodeIfPresent` reads it.
    private static string? OptionalString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
        return value.ValueKind == JsonValueKind.String ? value.GetString() : throw new JsonException($"{name} is not a string.");
    }

    /// `Status` is `held` until the hourly review reads it, then `live`, or `hidden` with a `Reason`.
    public sealed record PostState(int Id, string Status, string? Reason = null);

    /// `Status` is `open`, `fixed` or `declined`. A value not known here counts as open.
    public sealed record FlagState(
        [property: JsonPropertyName("client_id")] string ClientID,
        [property: JsonPropertyName("question_id")] string QuestionID,
        string Status,
        [property: JsonPropertyName("updated_at")] string UpdatedAt);

    public async Task<AccountState> Me(string session) =>
        await Call("GET", "v1/me", null, session, SessionJson.Default.AccountState).ConfigureAwait(false);

    // MARK: - Flagging a question

    public sealed record NewQuestionFlag(
        [property: JsonPropertyName("client_id")] string ClientID,
        [property: JsonPropertyName("question_id")] string QuestionID,
        string Kind,
        [property: JsonPropertyName("test_id")] string? TestID,
        string? Note)
    {
        /// A note or a test is left out when there isn't one, and a test goes only with kind `test`. (QuestionFlags.swift's
        /// `init(_ flag:)`: a record's constructor can't live in another file.)
        public NewQuestionFlag(LocalQuestionFlag flag)
            : this(flag.ClientID, flag.QuestionID, flag.Kind, flag.Kind == QuestionFlagKind.Test.RawValue ? flag.TestID : null, flag.Note) { }
    }

    /// An answer as it came, for `FlagOutcome.Classify` to read.
    public sealed record RawReply(int Status, byte[] Body, string? RetryAfter);

    /// Throws only when no answer came. Any answer at all goes back as it is: what it means for a queued flag is the outbox's call, not the
    /// transport's.
    public async Task<RawReply> SendFlag(NewQuestionFlag flag, string session)
    {
        using var request = BuildRequest("POST", "v1/question-flags", JsonSerializer.Serialize(flag, SessionJson.Default.NewQuestionFlag), session);
        var reply = await Perform(request).ConfigureAwait(false);
        return new RawReply(reply.Status, reply.Body, reply.Header("Retry-After"));
    }

    // MARK: - Transport

    /// Sent on every call: which client this is, and which version.
    public static string ClientVersion => OpenGrind.Data.ClientVersion.Header;

    internal HttpRequestMessage BuildRequest(string method, string path, string? body, string? token)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), SessionHttp.Appending(ApiBase, path));
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation("OpenGrind-Client", ClientVersion);
        if (token is not null) request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {token}");
        if (body is not null)
        {
            request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
            request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json");
        }
        return request;
    }

    internal async Task<HttpReply> Perform(HttpRequestMessage request)
    {
        try
        {
            return await SessionHttp.Send(Session, request, TimeSpan.FromSeconds(30)).ConfigureAwait(false);
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            throw new CommunityError.Offline(error.Message);
        }
    }

    internal async Task<TReply> Call<TReply>(string method, string path, string? body, string? token, System.Text.Json.Serialization.Metadata.JsonTypeInfo<TReply> reply)
    {
        using var request = BuildRequest(method, path, body, token);
        var answer = await Perform(request).ConfigureAwait(false);
        if (answer.Status is < 200 or >= 300)
            throw new CommunityError.Server(answer.Status, ErrorMessage(answer.Body) ?? $"OpenGrind answered {answer.Status}.");
        return JsonSerializer.Deserialize(answer.Body, reply) ?? throw new JsonException("The answer was null.");
    }

    /// The sentence in an error answer: `/api/` says `{error: "..."}`, `/v1/` `{error: {code, message}}`. Null when the answer isn't one of those,
    /// so it didn't come from the Worker's own code.
    internal static string? ErrorMessage(byte[] data)
    {
        var error = ParseObject(data)?["error"];
        var message = error?.StringValue ?? error?["message"]?.StringValue;
        return message is { Length: > 0 } ? message : null;
    }

    /// A JSON object as `JSONSerialization` reads it, or null for anything else (text that isn't JSON, an array, a number).
    internal static JSONValue? ParseObject(byte[] data)
    {
        try { return JSONValue.Parse(data) is JSONValue.Object @object ? @object : null; }
        catch (JsonException) { return null; }
    }

    private async Task<byte[]> PostForm(Uri url, (string Name, string Value)[] fields)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(string.Join("&", fields.Select(f => $"{Uri.EscapeDataString(f.Name)}={Uri.EscapeDataString(f.Value)}"))));
        request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/x-www-form-urlencoded");
        return (await Perform(request).ConfigureAwait(false)).Body;
    }

    private static string? GithubError(byte[] data)
    {
        var reply = ParseObject(data);
        return reply?["error_description"]?.StringValue ?? reply?["error"]?.StringValue;
    }
}

public static class CommunityExtensions
{
    extension(CommunityClient.Login login)
    {
        public string DisplayName => login == CommunityClient.Login.Github ? "GitHub" : "Google";
    }
}

/// Where the signed-in account is kept: the credential store for a person's launch, memory for one that must never touch it.
public interface IAccountStoring
{
    CommunityClient.Account? Load();
    void Save(CommunityClient.Account value);
    void Delete();
}

/// Holds the account for this launch only: tests, tours and the demo sign in here.
public sealed class InMemoryAccountStore : IAccountStoring
{
    private readonly Lock gate = new();
    private CommunityClient.Account? value;
    public InMemoryAccountStore() { }
    public CommunityClient.Account? Load() { lock (gate) return value; }
    public void Save(CommunityClient.Account value) { lock (gate) this.value = value; }
    public void Delete() { lock (gate) value = null; }
}
