import CryptoKit
import Foundation

/// Google's side of "Sign in with Google": the authorization-code flow with PKCE for a native client, run in macOS's
/// own sign-in sheet (`ASWebAuthenticationSession`, which the app layer opens). There is no client secret: an iOS-type client has
/// none, so none ships. The code is exchanged here for Google's ID token, which `CommunityClient.exchange(googleIDToken:)` sends
/// to the API once; the token is never stored.
public struct GoogleSignIn: Sendable {
    public enum SignInError: Error, LocalizedError, Sendable, Equatable {
        /// The callback didn't carry a code, or its `state` wasn't ours.
        case badCallback
        case denied
        case google(String)
        case offline(String)

        public var errorDescription: String? {
            switch self {
            case .badCallback: "Google's answer couldn't be checked, so nothing was signed in. Try again."
            case .denied: "Sign-in was cancelled on Google."
            case .google(let message): message
            case .offline(let detail): "Couldn't reach Google: \(detail)"
            }
        }
    }

    /// A sign-in in progress: the page to open, and what the answer must match.
    public struct Attempt: Sendable, Hashable {
        public var url: URL
        public var state: String
        public var verifier: String
    }

    public static let authorizationURL = URL(string: "https://accounts.google.com/o/oauth2/v2/auth")!
    public static let tokenURL = URL(string: "https://oauth2.googleapis.com/token")!
    static let clientIDSuffix = ".apps.googleusercontent.com"

    /// The client id as Google issued it: `<number>-<random>.apps.googleusercontent.com`.
    public let clientID: String
    private let session: URLSession

    /// Nil unless `clientID` has Google's shape: the callback scheme is built from it, so a malformed id must not get this far.
    public init?(clientID: String, session: URLSession = .shared) {
        let id = clientID.trimmingCharacters(in: .whitespaces)
        guard id.hasSuffix(Self.clientIDSuffix), id.count > Self.clientIDSuffix.count,
              id.allSatisfy({ $0.isASCII && ($0.isLetter || $0.isNumber || $0 == "-" || $0 == "_" || $0 == ".") })
        else { return nil }
        self.clientID = id
        self.session = session
    }

    /// Google's reversed client id: the scheme its sign-in answer comes back on. For `NUM-abc.apps.googleusercontent.com` it is
    /// `com.googleusercontent.apps.NUM-abc`.
    public var callbackScheme: String {
        "com.googleusercontent.apps." + clientID.dropLast(Self.clientIDSuffix.count)
    }

    public var redirectURI: String { callbackScheme + ":/oauthredirect" }

    // MARK: - The request

    /// A new attempt: its own state and verifier, and the page to open. Scope `openid email`, nothing else.
    public func attempt() -> Attempt {
        let state = Self.randomToken(bytes: 24)
        let verifier = Self.randomToken(bytes: 48)
        var components = URLComponents(url: Self.authorizationURL, resolvingAgainstBaseURL: false)!
        components.queryItems = [
            URLQueryItem(name: "client_id", value: clientID),
            URLQueryItem(name: "redirect_uri", value: redirectURI),
            URLQueryItem(name: "response_type", value: "code"),
            URLQueryItem(name: "scope", value: "openid email"),
            URLQueryItem(name: "code_challenge", value: Self.challenge(for: verifier)),
            URLQueryItem(name: "code_challenge_method", value: "S256"),
            URLQueryItem(name: "state", value: state),
        ]
        return Attempt(url: components.url!, state: state, verifier: verifier)
    }

    /// The code in Google's answer, once its `state` is the attempt's.
    public func code(from callback: URL, for attempt: Attempt) throws -> String {
        let items = URLComponents(url: callback, resolvingAgainstBaseURL: false)?.queryItems ?? []
        func value(_ name: String) -> String? { items.first { $0.name == name }?.value }
        guard callback.scheme == callbackScheme else { throw SignInError.badCallback }
        if let error = value("error") {
            // A state that doesn't match is refused before anything else is believed, a refusal included.
            guard value("state") == attempt.state else { throw SignInError.badCallback }
            throw error == "access_denied" ? SignInError.denied : SignInError.google(value("error_description") ?? error)
        }
        guard value("state") == attempt.state, let code = value("code"), !code.isEmpty else { throw SignInError.badCallback }
        return code
    }

    // MARK: - The token

    /// Trades the code for Google's ID token, proving it with the attempt's verifier.
    public func idToken(code: String, for attempt: Attempt) async throws -> String {
        var request = URLRequest(url: Self.tokenURL, timeoutInterval: 30)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.setValue("application/x-www-form-urlencoded", forHTTPHeaderField: "Content-Type")
        var form = URLComponents()
        form.queryItems = [
            URLQueryItem(name: "client_id", value: clientID),
            URLQueryItem(name: "code", value: code),
            URLQueryItem(name: "code_verifier", value: attempt.verifier),
            URLQueryItem(name: "grant_type", value: "authorization_code"),
            URLQueryItem(name: "redirect_uri", value: redirectURI),
        ]
        request.httpBody = Data((form.percentEncodedQuery ?? "").utf8)
        let data: Data
        do {
            data = try await session.data(for: request).0
        } catch {
            throw SignInError.offline(error.localizedDescription)
        }
        let reply = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any] ?? [:]
        if let token = reply["id_token"] as? String, !token.isEmpty { return token }
        throw SignInError.google((reply["error_description"] as? String) ?? (reply["error"] as? String) ?? "Google didn't sign you in.")
    }

    // MARK: - PKCE

    /// `base64url(SHA-256(verifier))` without padding, as RFC 7636 asks for S256.
    public static func challenge(for verifier: String) -> String {
        base64URL(Data(SHA256.hash(data: Data(verifier.utf8))))
    }

    /// From the system's secure generator.
    static func randomToken(bytes count: Int) -> String {
        var generator = SystemRandomNumberGenerator()
        return base64URL(Data((0..<count).map { _ in UInt8.random(in: 0...255, using: &generator) }))
    }

    static func base64URL(_ data: Data) -> String {
        data.base64EncodedString().replacingOccurrences(of: "+", with: "-").replacingOccurrences(of: "/", with: "_")
            .replacingOccurrences(of: "=", with: "")
    }
}
