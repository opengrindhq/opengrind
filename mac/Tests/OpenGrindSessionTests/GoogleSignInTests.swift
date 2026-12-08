import Foundation
import Testing
@testable import OpenGrindSession

/// Google's side of sign-in against a mocked token endpoint and a mocked API. Nothing here reaches Google: no client
/// id exists yet, so the real round trip is untried.
@Suite("Google sign-in", .serialized)
struct GoogleSignInTests {
    static let clientID = "123456789012-abcdefg1234567.apps.googleusercontent.com"

    private func google(_ session: URLSession = .shared) throws -> GoogleSignIn {
        try #require(GoogleSignIn(clientID: Self.clientID, session: session))
    }

    @Test func theCallbackSchemeIsTheReversedClientID() throws {
        let google = try google()
        #expect(google.callbackScheme == "com.googleusercontent.apps.123456789012-abcdefg1234567")
        #expect(google.redirectURI == "com.googleusercontent.apps.123456789012-abcdefg1234567:/oauthredirect")
    }

    @Test func aClientIDThatIsNotGooglesShapeGivesNoSignIn() {
        for id in ["", "   ", "Ov23liMLxlVweCs8Q0CF", ".apps.googleusercontent.com", "evil.com/x.apps.googleusercontent.com", "a b.apps.googleusercontent.com"] {
            #expect(GoogleSignIn(clientID: id) == nil, "\(id)")
        }
    }

    /// RFC 7636, appendix B.
    @Test func theChallengeIsTheS256OfTheVerifier() {
        #expect(GoogleSignIn.challenge(for: "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk") == "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM")
    }

    @Test func anAttemptAsksForCodeWithPKCEStateAndOnlyTheSignInScopes() throws {
        let google = try google()
        let attempt = google.attempt()
        let components = try #require(URLComponents(url: attempt.url, resolvingAgainstBaseURL: false))
        #expect(components.host == "accounts.google.com")
        #expect(components.path == "/o/oauth2/v2/auth")
        let items = Dictionary(uniqueKeysWithValues: (components.queryItems ?? []).map { ($0.name, $0.value ?? "") })
        #expect(items["client_id"] == Self.clientID)
        #expect(items["redirect_uri"] == google.redirectURI)
        #expect(items["response_type"] == "code")
        #expect(items["scope"] == "openid email")
        #expect(items["code_challenge_method"] == "S256")
        #expect(items["code_challenge"] == GoogleSignIn.challenge(for: attempt.verifier))
        #expect(items["state"] == attempt.state)
        // RFC 7636: a verifier of 43 to 128 URL-safe characters.
        #expect((43...128).contains(attempt.verifier.count))
        #expect(attempt.verifier.allSatisfy { $0.isLetter || $0.isNumber || $0 == "-" || $0 == "_" })
        #expect(!attempt.state.isEmpty)
    }

    @Test func everyAttemptHasItsOwnStateAndVerifier() throws {
        let google = try google()
        let a = google.attempt(), b = google.attempt()
        #expect(a.state != b.state)
        #expect(a.verifier != b.verifier)
    }

    @Test func theCodeIsTakenOnlyFromAnAnswerWithTheStateWeSent() throws {
        let google = try google()
        let attempt = google.attempt()
        let good = URL(string: "\(google.redirectURI)?code=4%2Fabc&state=\(attempt.state)")!
        #expect(try google.code(from: good, for: attempt) == "4/abc")

        let wrongState = URL(string: "\(google.redirectURI)?code=4%2Fabc&state=other")!
        #expect(throws: GoogleSignIn.SignInError.badCallback) { try google.code(from: wrongState, for: attempt) }
        let noState = URL(string: "\(google.redirectURI)?code=4%2Fabc")!
        #expect(throws: GoogleSignIn.SignInError.badCallback) { try google.code(from: noState, for: attempt) }
        let noCode = URL(string: "\(google.redirectURI)?state=\(attempt.state)")!
        #expect(throws: GoogleSignIn.SignInError.badCallback) { try google.code(from: noCode, for: attempt) }
        let elsewhere = URL(string: "com.example.other:/oauthredirect?code=x&state=\(attempt.state)")!
        #expect(throws: GoogleSignIn.SignInError.badCallback) { try google.code(from: elsewhere, for: attempt) }
    }

    @Test func aRefusalIsReadOnlyWithTheRightState() throws {
        let google = try google()
        let attempt = google.attempt()
        let denied = URL(string: "\(google.redirectURI)?error=access_denied&state=\(attempt.state)")!
        #expect(throws: GoogleSignIn.SignInError.denied) { try google.code(from: denied, for: attempt) }
        let forged = URL(string: "\(google.redirectURI)?error=access_denied&state=nope")!
        #expect(throws: GoogleSignIn.SignInError.badCallback) { try google.code(from: forged, for: attempt) }
    }

    @Test func theCodeIsTradedWithTheVerifierAndNoSecret() async throws {
        let token = RecordingServer(host: "oauth2.googleapis.com", reply: .json(200, #"{"access_token":"a","id_token":"the.id.token","expires_in":3599}"#))
        let google = try google(token.session())
        let attempt = google.attempt()
        let idToken = try await google.idToken(code: "4/abc", for: attempt)
        #expect(idToken == "the.id.token")

        let request = try #require(token.requests.first)
        #expect(request.method == "POST")
        #expect(request.path == "/token")
        #expect(request.header("content-type") == "application/x-www-form-urlencoded")
        let form = request.form
        #expect(form["client_id"] == Self.clientID)
        #expect(form["code"] == "4/abc")
        #expect(form["code_verifier"] == attempt.verifier)
        #expect(form["grant_type"] == "authorization_code")
        #expect(form["redirect_uri"] == google.redirectURI)
        #expect(form["client_secret"] == nil, "an iOS-type client has no secret, so none ships")
    }

    @Test func aRefusedExchangeSaysWhatGoogleSaid() async throws {
        let token = RecordingServer(host: "oauth2.googleapis.com", reply: .json(400, #"{"error":"invalid_grant","error_description":"Bad Request"}"#))
        let google = try google(token.session())
        await #expect(throws: GoogleSignIn.SignInError.google("Bad Request")) {
            try await google.idToken(code: "x", for: google.attempt())
        }
    }

    @Test func noGoogleClientIDInTheFileMeansNoGoogleButton() {
        func read(_ json: String?) -> String? { ServerFile.googleClientID(fromServerJSON: json.map { Data($0.utf8) }) }
        #expect(read(nil) == nil)
        #expect(read(#"{"host":"h"}"#) == nil, "an older copy without the key")
        #expect(read(#"{"host":"h","googleClientId":null}"#) == nil)
        #expect(read(#"{"host":"h","googleClientId":"  "}"#) == nil)
        #expect(read(#"{"host":"h","googleClientId":"\#(Self.clientID)"}"#) == Self.clientID)
    }
}

/// Signing in, linking a second login, and what the Account shows, against a mocked API.
@Suite("Logins")
struct LoginTests {
    static let sessionJSON = #"{"session":"s-new","login":"ada@example.com","account":{"since":"2026-11-17","canPost":true,"reason":null,"logins":["google"]}}"#

    private func client(_ server: RecordingServer) -> CommunityClient {
        CommunityClient(apiBase: server.baseURL, githubClientID: "gh", session: server.session())
    }

    @Test func googleSignInSendsTheIDTokenOnceAndKeepsTheSession() async throws {
        let api = RecordingServer(reply: .json(200, Self.sessionJSON))
        let account = try await client(api).exchange(googleIDToken: "the.id.token")
        let request = try #require(api.requests.first)
        #expect(request.method == "POST")
        #expect(request.path == "/v1/auth/google")
        #expect(request.json["idToken"] as? String == "the.id.token")
        #expect(request.header("OpenGrind-Client") == CommunityClient.clientVersion)
        #expect(request.header("authorization") == nil, "a first sign-in carries no session")

        #expect(account.session == "s-new")
        #expect(account.logins == [.google])
        #expect(account.googleEmail == "ada@example.com")
        #expect(account.githubName == nil, "the email must never be offered as a name on a post")
        #expect(account.loginLines == ["Google: ada@example.com"])
        #expect(account.linkable == [.github])
    }

    @Test func addingAGoogleLoginSendsTheCurrentSessionAndKeepsTheGitHubName() async throws {
        let api = RecordingServer(reply: .json(200, #"{"session":"s-2","login":"ada@example.com","account":{"since":"2026-01-01","canPost":true,"reason":null,"logins":["github","google"]}}"#))
        let current = CommunityClient.Account(session: "s-1", login: "ada-gh", since: "2026-01-01", canPost: true)
        let account = try await client(api).exchange(googleIDToken: "t", linkingTo: current)
        #expect(api.requests.first?.header("authorization") == "Bearer s-1")
        #expect(account.session == "s-2")
        #expect(account.logins == [.github, .google])
        #expect(account.githubName == "ada-gh", "kept from before: the name a post can show")
        #expect(account.googleEmail == "ada@example.com")
        #expect(account.linkable.isEmpty)
    }

    @Test func addingGitHubToAGoogleAccountGoesToTheGitHubRouteWithTheSession() async throws {
        let api = RecordingServer(reply: .json(200, #"{"session":"s-2","login":"ada-gh","account":{"since":"2026-01-01","canPost":true,"reason":null,"logins":["google","github"]}}"#))
        let current = CommunityClient.Account(
            session: "s-1", login: "ada@example.com", since: "2026-01-01", canPost: true, logins: [.google], googleEmail: "ada@example.com")
        let account = try await client(api).exchange(githubToken: "gho_x", linkingTo: current)
        let request = try #require(api.requests.first)
        #expect(request.path == "/v1/auth/github")
        #expect(request.json["githubToken"] as? String == "gho_x")
        #expect(request.header("authorization") == "Bearer s-1")
        #expect(account.githubName == "ada-gh")
        #expect(account.googleEmail == "ada@example.com")
    }

    @Test func aLoginThatBelongsToAnotherAccountSaysSoAndSuggestsSigningInWithIt() async throws {
        let api = RecordingServer(reply: .json(409, #"{"error":{"code":"conflict","message":"That login belongs to another account."}}"#))
        let current = CommunityClient.Account(session: "s-1", login: "ada-gh", since: "2026-01-01", canPost: true)
        do {
            _ = try await client(api).exchange(googleIDToken: "t", linkingTo: current)
            Issue.record("expected a conflict")
        } catch let error as CommunityClient.CommunityError {
            #expect(error == .loginBelongsElsewhere(.google))
            let words = try #require(error.errorDescription)
            #expect(words.contains("already belongs to another OpenGrind account"))
            #expect(words.contains("Sign out, then sign in with it instead."))
        }
    }

    @Test func anAccountSavedBeforeGoogleStillReadsAsAGitHubOne() throws {
        let old = #"{"session":"s","login":"ada-gh","since":"2016-09-13","canPost":true}"#
        let account = try JSONDecoder().decode(CommunityClient.Account.self, from: Data(old.utf8))
        #expect(account.logins == [.github])
        #expect(account.githubName == "ada-gh")
        #expect(account.googleEmail == nil)
        // And the new shape survives a round trip.
        let again = try JSONDecoder().decode(CommunityClient.Account.self, from: JSONEncoder().encode(account))
        #expect(again == account)
    }

    @Test func theAccountStateNamesTheLoginsAndIgnoresOnesItDoesNotKnow() throws {
        let json = #"{"since":"2026-01-01","canPost":true,"reason":null,"logins":["github","google","apple"]}"#
        let state = try JSONDecoder().decode(CommunityClient.AccountState.self, from: Data(json.utf8))
        #expect(state.logins == [.github, .google])
        let older = #"{"since":"2026-01-01","canPost":true,"reason":null}"#
        #expect(try JSONDecoder().decode(CommunityClient.AccountState.self, from: Data(older.utf8)).logins == nil)
    }
}
