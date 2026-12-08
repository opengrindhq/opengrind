using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Google's side of sign-in against a mocked token endpoint and a mocked API. Nothing here reaches Google: no client id exists yet, so
/// the real round trip is untried. (Xunit runs the tests of one class one at a time, as the Mac's `.serialized` suite does.)
public class GoogleSignInTests
{
    public const string ClientID = "123456789012-abcdefg1234567.apps.googleusercontent.com";

    private static GoogleSignIn Google(HttpClient? session = null) => GoogleSignIn.Of(ClientID, session) ?? throw new Xunit.Sdk.XunitException("The client id has Google's shape.");

    private static Dictionary<string, string> Items(Uri url)
    {
        var items = new Dictionary<string, string>();
        foreach (var pair in url.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var equals = pair.IndexOf('=');
            items[Uri.UnescapeDataString(pair[..equals])] = Uri.UnescapeDataString(pair[(equals + 1)..]);
        }
        return items;
    }

    [Fact]
    public void TheCallbackSchemeIsTheReversedClientID()
    {
        var google = Google();
        Assert.Equal("com.googleusercontent.apps.123456789012-abcdefg1234567", google.CallbackScheme);
        Assert.Equal("com.googleusercontent.apps.123456789012-abcdefg1234567:/oauthredirect", google.RedirectURI);
    }

    [Fact]
    public void AClientIDThatIsNotGooglesShapeGivesNoSignIn()
    {
        foreach (var id in new[] { "", "   ", "Ov23liMLxlVweCs8Q0CF", ".apps.googleusercontent.com", "evil.com/x.apps.googleusercontent.com", "a b.apps.googleusercontent.com" })
            Assert.Null(GoogleSignIn.Of(id));
    }

    /// RFC 7636, appendix B.
    [Fact]
    public void TheChallengeIsTheS256OfTheVerifier() =>
        Assert.Equal("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", GoogleSignIn.Challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"));

    [Fact]
    public void AnAttemptAsksForCodeWithPKCEStateAndOnlyTheSignInScopes()
    {
        var google = Google();
        var attempt = google.Attempt();
        Assert.Equal("accounts.google.com", attempt.Url.Host);
        Assert.Equal("/o/oauth2/v2/auth", attempt.Url.AbsolutePath);
        var items = Items(attempt.Url);
        Assert.Equal(ClientID, items["client_id"]);
        Assert.Equal(google.RedirectURI, items["redirect_uri"]);
        Assert.Equal("code", items["response_type"]);
        Assert.Equal("openid email", items["scope"]);
        Assert.Equal("S256", items["code_challenge_method"]);
        Assert.Equal(GoogleSignIn.Challenge(attempt.Verifier), items["code_challenge"]);
        Assert.Equal(attempt.State, items["state"]);
        // RFC 7636: a verifier of 43 to 128 URL-safe characters.
        Assert.InRange(attempt.Verifier.Length, 43, 128);
        Assert.All(attempt.Verifier, c => Assert.True(char.IsAsciiLetterOrDigit(c) || c is '-' or '_'));
        Assert.NotEmpty(attempt.State);
    }

    [Fact]
    public void EveryAttemptHasItsOwnStateAndVerifier()
    {
        var google = Google();
        var a = google.Attempt();
        var b = google.Attempt();
        Assert.NotEqual(a.State, b.State);
        Assert.NotEqual(a.Verifier, b.Verifier);
    }

    [Fact]
    public void TheCodeIsTakenOnlyFromAnAnswerWithTheStateWeSent()
    {
        var google = Google();
        var attempt = google.Attempt();
        var good = new Uri($"{google.RedirectURI}?code=4%2Fabc&state={attempt.State}");
        Assert.Equal("4/abc", google.Code(good, attempt));

        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"{google.RedirectURI}?code=4%2Fabc&state=other"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"{google.RedirectURI}?code=4%2Fabc"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"{google.RedirectURI}?state={attempt.State}"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"com.example.other:/oauthredirect?code=x&state={attempt.State}"), attempt));
    }

    [Fact]
    public void ARefusalIsReadOnlyWithTheRightState()
    {
        var google = Google();
        var attempt = google.Attempt();
        Assert.Throws<GoogleSignIn.SignInError.Denied>(() => google.Code(new Uri($"{google.RedirectURI}?error=access_denied&state={attempt.State}"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"{google.RedirectURI}?error=access_denied&state=nope"), attempt));
    }

    [Fact]
    public async Task TheCodeIsTradedWithTheVerifierAndNoSecret()
    {
        var token = new RecordingServer(SeenReply.Json(200, """{"access_token":"a","id_token":"the.id.token","expires_in":3599}"""), host: "oauth2.googleapis.com");
        var google = Google(token.Session());
        var attempt = google.Attempt();
        var idToken = await google.IdToken("4/abc", attempt);
        Assert.Equal("the.id.token", idToken);

        var request = Assert.Single(token.Requests);
        Assert.Equal("POST", request.Method);
        Assert.Equal("/token", request.Path);
        Assert.Equal("application/x-www-form-urlencoded", request.Header("content-type"));
        var form = request.Form;
        Assert.Equal(ClientID, form["client_id"]);
        Assert.Equal("4/abc", form["code"]);
        Assert.Equal(attempt.Verifier, form["code_verifier"]);
        Assert.Equal("authorization_code", form["grant_type"]);
        Assert.Equal(google.RedirectURI, form["redirect_uri"]);
        Assert.False(form.ContainsKey("client_secret"), "an iOS-type client has no secret, so none ships");
    }

    [Fact]
    public async Task ARefusedExchangeSaysWhatGoogleSaid()
    {
        var token = new RecordingServer(SeenReply.Json(400, """{"error":"invalid_grant","error_description":"Bad Request"}"""), host: "oauth2.googleapis.com");
        var google = Google(token.Session());
        var error = await Assert.ThrowsAsync<GoogleSignIn.SignInError.Google>(() => google.IdToken("x", google.Attempt()));
        Assert.Equal(new GoogleSignIn.SignInError.Google("Bad Request"), error);
    }

    [Fact]
    public void NoGoogleClientIDInTheFileMeansNoGoogleButton()
    {
        static string? Read(string? json) => ServerFile.GoogleClientIDFromServerJSON(json is null ? null : System.Text.Encoding.UTF8.GetBytes(json));
        Assert.Null(Read(null));
        Assert.Null(Read("""{"host":"h"}"""));  // an older copy without the key
        Assert.Null(Read("""{"host":"h","googleClientId":null}"""));
        Assert.Null(Read("""{"host":"h","googleClientId":"  "}"""));
        Assert.Equal(ClientID, Read($$"""{"host":"h","googleClientId":"{{ClientID}}"}"""));
    }
}

/// Logins: signing in, linking a second login, and what the Account shows, against a mocked API.
public class LoginTests
{
    private const string SessionJsonText = """{"session":"s-new","login":"ada@example.com","account":{"since":"2026-11-17","canPost":true,"reason":null,"logins":["google"]}}""";

    private static CommunityClient Client(RecordingServer server) => new("gh", server.BaseURL, server.Session());

    [Fact]
    public async Task GoogleSignInSendsTheIDTokenOnceAndKeepsTheSession()
    {
        var api = new RecordingServer(SeenReply.Json(200, SessionJsonText));
        var account = await Client(api).ExchangeGoogleIDToken("the.id.token");
        var request = Assert.Single(api.Requests);
        Assert.Equal("POST", request.Method);
        Assert.Equal("/v1/auth/google", request.Path);
        Assert.Equal("the.id.token", request.Json["idToken"]?.StringValue);
        Assert.Equal(CommunityClient.ClientVersion, request.Header("OpenGrind-Client"));
        Assert.Null(request.Header("authorization"));  // a first sign-in carries no session

        Assert.Equal("s-new", account.Session);
        Assert.Equal([CommunityClient.Login.Google], account.Logins);
        Assert.Equal("ada@example.com", account.GoogleEmail);
        Assert.Null(account.GithubName);  // the email must never be offered as a name on a post
        Assert.Equal(["Google: ada@example.com"], account.LoginLines);
        Assert.Equal([CommunityClient.Login.Github], account.Linkable);
    }

    [Fact]
    public async Task AddingAGoogleLoginSendsTheCurrentSessionAndKeepsTheGitHubName()
    {
        var api = new RecordingServer(SeenReply.Json(200, """{"session":"s-2","login":"ada@example.com","account":{"since":"2026-01-01","canPost":true,"reason":null,"logins":["github","google"]}}"""));
        var current = new CommunityClient.Account("s-1", "ada-gh", "2026-01-01", true);
        var account = await Client(api).ExchangeGoogleIDToken("t", current);
        Assert.Equal("Bearer s-1", api.Requests.First().Header("authorization"));
        Assert.Equal("s-2", account.Session);
        Assert.Equal([CommunityClient.Login.Github, CommunityClient.Login.Google], account.Logins);
        Assert.Equal("ada-gh", account.GithubName);  // kept from before: the name a post can show
        Assert.Equal("ada@example.com", account.GoogleEmail);
        Assert.Empty(account.Linkable);
    }

    [Fact]
    public async Task AddingGitHubToAGoogleAccountGoesToTheGitHubRouteWithTheSession()
    {
        var api = new RecordingServer(SeenReply.Json(200, """{"session":"s-2","login":"ada-gh","account":{"since":"2026-01-01","canPost":true,"reason":null,"logins":["google","github"]}}"""));
        var current = new CommunityClient.Account("s-1", "ada@example.com", "2026-01-01", true, logins: [CommunityClient.Login.Google], googleEmail: "ada@example.com");
        var account = await Client(api).ExchangeGithubToken("gho_x", current);
        var request = Assert.Single(api.Requests);
        Assert.Equal("/v1/auth/github", request.Path);
        Assert.Equal("gho_x", request.Json["githubToken"]?.StringValue);
        Assert.Equal("Bearer s-1", request.Header("authorization"));
        Assert.Equal("ada-gh", account.GithubName);
        Assert.Equal("ada@example.com", account.GoogleEmail);
    }

    [Fact]
    public async Task ALoginThatBelongsToAnotherAccountSaysSoAndSuggestsSigningInWithIt()
    {
        var api = new RecordingServer(SeenReply.Json(409, """{"error":{"code":"conflict","message":"That login belongs to another account."}}"""));
        var current = new CommunityClient.Account("s-1", "ada-gh", "2026-01-01", true);
        var error = await Assert.ThrowsAsync<CommunityClient.CommunityError.LoginBelongsElsewhere>(() => Client(api).ExchangeGoogleIDToken("t", current));
        Assert.Equal(new CommunityClient.CommunityError.LoginBelongsElsewhere(CommunityClient.Login.Google), error);
        Assert.Contains("already belongs to another OpenGrind account", error.Message);
        Assert.Contains("Sign out, then sign in with it instead.", error.Message);
    }

    [Fact]
    public void AnAccountSavedBeforeGoogleStillReadsAsAGitHubOne()
    {
        var old = """{"session":"s","login":"ada-gh","since":"2016-09-13","canPost":true}""";
        var account = CommunityClient.Account.FromJson(old)!;
        Assert.Equal([CommunityClient.Login.Github], account.Logins);
        Assert.Equal("ada-gh", account.GithubName);
        Assert.Null(account.GoogleEmail);
        // And the new shape survives a round trip.
        var again = CommunityClient.Account.FromJson(account.ToJson());
        Assert.Equal(account, again);
    }

    [Fact]
    public void TheAccountStateNamesTheLoginsAndIgnoresOnesItDoesNotKnow()
    {
        var json = """{"since":"2026-01-01","canPost":true,"reason":null,"logins":["github","google","apple"]}""";
        var state = JsonSerializer.Deserialize(json, SessionJson.Default.AccountState)!;
        Assert.Equal([CommunityClient.Login.Github, CommunityClient.Login.Google], state.Logins);
        var older = """{"since":"2026-01-01","canPost":true,"reason":null}""";
        Assert.Null(JsonSerializer.Deserialize(older, SessionJson.Default.AccountState)!.Logins);
    }
}
