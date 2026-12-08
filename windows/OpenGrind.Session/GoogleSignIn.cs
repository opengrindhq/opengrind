using System.Security.Cryptography;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Google's side of "Sign in with Google": the authorization-code flow with PKCE for a native client, run in a browser window the app
/// layer opens (the Mac's is `ASWebAuthenticationSession`). There is no client secret: an iOS-type client has none, so none ships. The code is
/// exchanged here for Google's ID token, which `CommunityClient.ExchangeGoogleIDToken` sends to the API once; the token is never stored.
public sealed record GoogleSignIn
{
    public abstract class SignInError : Exception
    {
        private SignInError(string message) : base(message) { }

        /// The callback didn't carry a code, or its `state` wasn't ours.
        public sealed class BadCallback() : SignInError("Google's answer couldn't be checked, so nothing was signed in. Try again.")
        {
            public override bool Equals(object? obj) => obj is BadCallback;
            public override int GetHashCode() => 1;
        }

        public sealed class Denied() : SignInError("Sign-in was cancelled on Google.")
        {
            public override bool Equals(object? obj) => obj is Denied;
            public override int GetHashCode() => 2;
        }

        public sealed class Google(string detail) : SignInError(detail)
        {
            public string Detail { get; } = detail;
            public override bool Equals(object? obj) => obj is Google o && o.Detail == Detail;
            public override int GetHashCode() => HashCode.Combine(3, Detail);
        }

        public sealed class Offline(string detail) : SignInError($"Couldn't reach Google: {detail}")
        {
            public string Detail { get; } = detail;
            public override bool Equals(object? obj) => obj is Offline o && o.Detail == Detail;
            public override int GetHashCode() => HashCode.Combine(4, Detail);
        }
    }

    /// A sign-in in progress: the page to open, and what the answer must match. (`Attempt` on the Mac; the method of that name has it here.)
    public sealed record AttemptType(Uri Url, string State, string Verifier);

    public static readonly Uri AuthorizationURL = new("https://accounts.google.com/o/oauth2/v2/auth");
    public static readonly Uri TokenURL = new("https://oauth2.googleapis.com/token");
    internal const string ClientIDSuffix = ".apps.googleusercontent.com";

    /// The client id as Google issued it: `<number>-<random>.apps.googleusercontent.com`.
    public string ClientID { get; }
    private readonly HttpClient session;

    /// Windows only: the Desktop-type client's answer comes back to a loopback address (`LoopbackRedirect`), not to a scheme; null means the
    /// scheme the Mac's iOS-type client uses.
    private readonly string? loopbackRedirect;

    /// Windows only: a Desktop-type client's "secret", which Google's token address asks for even with PKCE and which Google says is no secret for an
    /// installed app. Null for the iOS-type client, which has none.
    private readonly string? clientSecret;

    private GoogleSignIn(string clientID, HttpClient session, string? loopbackRedirect = null, string? clientSecret = null)
    {
        ClientID = clientID;
        this.session = session;
        this.loopbackRedirect = loopbackRedirect;
        this.clientSecret = clientSecret;
    }

    /// Null unless `clientID` has Google's shape: the callback scheme is built from it, so a malformed id must not get this far. (The Mac's failable
    /// `init?(clientID:session:)`.)
    public static GoogleSignIn? Of(string clientID, HttpClient? session = null)
    {
        var id = clientID.Trim(' ', '\t');
        if (!id.EndsWith(ClientIDSuffix, StringComparison.Ordinal) || id.Length <= ClientIDSuffix.Length
            || !id.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')) return null;
        return new GoogleSignIn(id, session ?? SessionHttp.Shared);
    }

    /// Windows only: a Desktop-type client. Its answer comes back to a loopback address, given to `WithLoopback` once a port is held.
    public static GoogleSignIn? Desktop(string clientID, string? clientSecret, HttpClient? session = null)
    {
        if (Of(clientID, session) is not { } google) return null;
        return new GoogleSignIn(google.ClientID, google.session, loopbackRedirect: "", clientSecret: string.IsNullOrWhiteSpace(clientSecret) ? null : clientSecret.Trim());
    }

    /// Whether this client's answer comes back to a loopback address (a Desktop-type client) and not to a scheme.
    public bool UsesLoopback => loopbackRedirect is not null;

    /// A copy whose answer comes back to `redirectURI`, the address `LoopbackRedirect` listens on.
    public GoogleSignIn WithLoopback(string redirectURI) => new(ClientID, session, redirectURI, clientSecret);

    /// Google's reversed client id: the scheme its sign-in answer comes back on. For `NUM-abc.apps.googleusercontent.com` it is
    /// `com.googleusercontent.apps.NUM-abc`.
    public string CallbackScheme => "com.googleusercontent.apps." + ClientID[..^ClientIDSuffix.Length];

    public string RedirectURI => string.IsNullOrEmpty(loopbackRedirect) ? CallbackScheme + ":/oauthredirect" : loopbackRedirect;

    // MARK: - The request

    /// A new attempt: its own state and verifier, and the page to open. Scope `openid email`, nothing else.
    public AttemptType Attempt()
    {
        var state = RandomToken(24);
        var verifier = RandomToken(48);
        var query = Form(
        [
            ("client_id", ClientID),
            ("redirect_uri", RedirectURI),
            ("response_type", "code"),
            ("scope", "openid email"),
            ("code_challenge", Challenge(verifier)),
            ("code_challenge_method", "S256"),
            ("state", state),
        ]);
        return new AttemptType(new Uri(AuthorizationURL.GetLeftPart(UriPartial.Path) + "?" + query), state, verifier);
    }

    /// The code in Google's answer, once its `state` is the attempt's.
    public string Code(Uri callback, AttemptType attempt)
    {
        var items = QueryItems(callback);
        string? Value(string name) => items.FirstOrDefault(item => item.Name == name).Value;
        if (!IsOurCallback(callback)) throw new SignInError.BadCallback();
        if (Value("error") is { } error)
        {
            // A state that doesn't match is refused before anything else is believed, a refusal included.
            if (Value("state") != attempt.State) throw new SignInError.BadCallback();
            throw error == "access_denied" ? new SignInError.Denied() : new SignInError.Google(Value("error_description") ?? error);
        }
        if (Value("state") != attempt.State || Value("code") is not { Length: > 0 } code) throw new SignInError.BadCallback();
        return code;
    }

    /// The answer came back where this attempt asked: its scheme, or (a Desktop-type client) its own loopback address and port.
    private bool IsOurCallback(Uri callback)
    {
        if (string.IsNullOrEmpty(loopbackRedirect)) return string.Equals(callback.Scheme, CallbackScheme, StringComparison.OrdinalIgnoreCase);
        var ours = new Uri(loopbackRedirect);
        return callback.Scheme == ours.Scheme && callback.Host == ours.Host && callback.Port == ours.Port && callback.AbsolutePath == ours.AbsolutePath;
    }

    // MARK: - The token

    /// Trades the code for Google's ID token, proving it with the attempt's verifier.
    public async Task<string> IdToken(string code, AttemptType attempt)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, TokenURL);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        var fields = new List<(string Name, string Value)>
        {
            ("client_id", ClientID),
            ("code", code),
            ("code_verifier", attempt.Verifier),
            ("grant_type", "authorization_code"),
            ("redirect_uri", RedirectURI),
        };
        if (clientSecret is not null) fields.Add(("client_secret", clientSecret));
        request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(Form(fields.ToArray())));
        request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/x-www-form-urlencoded");
        HttpReply reply;
        try
        {
            reply = await SessionHttp.Send(session, request, TimeSpan.FromSeconds(30)).ConfigureAwait(false);
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            throw new SignInError.Offline(error.Message);
        }
        var json = CommunityClient.ParseObject(reply.Body);
        if (json?["id_token"]?.StringValue is { Length: > 0 } token) return token;
        throw new SignInError.Google(json?["error_description"]?.StringValue ?? json?["error"]?.StringValue ?? "Google didn't sign you in.");
    }

    // MARK: - PKCE

    /// `base64url(SHA-256(verifier))` without padding, as RFC 7636 asks for S256.
    public static string Challenge(string verifier) => Base64URL(SHA256.HashData(Encoding.UTF8.GetBytes(verifier)));

    /// From the system's secure generator.
    internal static string RandomToken(int bytes) => Base64URL(RandomNumberGenerator.GetBytes(bytes));

    internal static string Base64URL(byte[] data) => Convert.ToBase64String(data).Replace('+', '-').Replace('/', '_').Replace("=", "");

    /// `name=value` pairs joined by `&`, percent-encoded (a space is `%20`, a slash `%2F`).
    private static string Form((string Name, string Value)[] items) =>
        string.Join("&", items.Select(item => $"{Uri.EscapeDataString(item.Name)}={Uri.EscapeDataString(item.Value)}"));

    /// The query's items in order, percent-decoded (`URLComponents.queryItems`).
    private static List<(string Name, string? Value)> QueryItems(Uri url)
    {
        var items = new List<(string Name, string? Value)>();
        var query = url.Query.TrimStart('?');
        if (query.Length == 0) return items;
        foreach (var part in query.Split('&'))
        {
            var equals = part.IndexOf('=');
            items.Add(equals < 0 ? (Uri.UnescapeDataString(part), null) : (Uri.UnescapeDataString(part[..equals]), Uri.UnescapeDataString(part[(equals + 1)..])));
        }
        return items;
    }
}
