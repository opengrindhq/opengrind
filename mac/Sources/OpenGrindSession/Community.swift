import Foundation
import OpenGrindData
import Security

/// The write side: signing in with GitHub or Google, sharing an interview, "I was asked this too",
/// helpful votes, reports and flags. Reads never come here; they are static files.
///
/// Sign-in is GitHub's device flow: the app shows a short code, the user enters
/// it on GitHub, and the app receives a token. No client secret exists anywhere, so none ships
/// in the app. The token is sent once to the API, which reads the account's id and creation date
/// from GitHub, stores a salted hash of the id, and answers with its own session token. Only the
/// session token is kept, in the Keychain; the GitHub token is dropped. Google's sign-in is `GoogleSignIn`; its ID token goes to
/// the API the same way. Either login can be added to a signed-in account by sending the current session along.
public struct CommunityClient: Sendable {
    public var apiBase: URL
    /// The OpenGrind GitHub OAuth app's client id (public by design); empty when this build has none.
    public var githubClientID: String
    public var session: URLSession

    public init(apiBase: URL = ServerFile.defaultBaseURL, githubClientID: String, session: URLSession = .shared) {
        self.apiBase = apiBase
        self.githubClientID = githubClientID
        self.session = session
    }

    /// The two logins an account can hold.
    public enum Login: String, Codable, Sendable, Hashable, CaseIterable {
        case github, google

        public var displayName: String { self == .github ? "GitHub" : "Google" }
    }

    public enum CommunityError: Error, LocalizedError, Sendable, Equatable {
        case notConfigured
        case signInExpired
        case signInDenied
        case server(status: Int, message: String)
        case offline(String)
        /// The login already belongs to another account (a 409 `conflict` when adding one).
        case loginBelongsElsewhere(Login)

        public var errorDescription: String? {
            switch self {
            case .notConfigured: "Sign-in isn't set up in this build: it has no GitHub client id."
            case .signInExpired: "The code expired before it was entered. Start again for a new one."
            case .signInDenied: "Sign-in was cancelled on GitHub."
            case .server(_, let message): message
            case .offline(let detail): "Couldn't reach OpenGrind: \(detail)"
            case .loginBelongsElsewhere(let login):
                "That \(login.displayName) login already belongs to another OpenGrind account. Sign out, then sign in with it instead."
            }
        }
    }

    // MARK: - GitHub device flow

    public struct DeviceCode: Sendable, Hashable, Decodable {
        public var deviceCode: String
        public var userCode: String
        public var verificationURI: URL
        public var expiresIn: Int
        public var interval: Int

        enum CodingKeys: String, CodingKey {
            case deviceCode = "device_code", userCode = "user_code", verificationURI = "verification_uri"
            case expiresIn = "expires_in", interval
        }
    }

    public func startSignIn() async throws -> DeviceCode {
        guard !githubClientID.isEmpty else { throw CommunityError.notConfigured }
        let data = try await postForm(URL(string: "https://github.com/login/device/code")!, ["client_id": githubClientID, "scope": ""])
        do {
            return try JSONDecoder().decode(DeviceCode.self, from: data)
        } catch {
            throw CommunityError.server(status: 0, message: Self.githubError(data) ?? "GitHub didn't start sign-in.")
        }
    }

    /// Polls GitHub until the code is entered, then signs in to OpenGrind with the token.
    public func finishSignIn(_ code: DeviceCode, linkingTo account: Account? = nil) async throws -> Account {
        var interval = max(code.interval, 5)
        let deadline = Date().addingTimeInterval(TimeInterval(code.expiresIn))
        while Date() < deadline {
            try await Task.sleep(for: .seconds(interval))
            let data = try await postForm(URL(string: "https://github.com/login/oauth/access_token")!, [
                "client_id": githubClientID, "device_code": code.deviceCode,
                "grant_type": "urn:ietf:params:oauth:grant-type:device_code",
            ])
            let reply = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any] ?? [:]
            if let token = reply["access_token"] as? String {
                return try await exchange(githubToken: token, linkingTo: account)
            }
            switch reply["error"] as? String {
            case "authorization_pending": continue
            case "slow_down": interval += 5
            case "expired_token": throw CommunityError.signInExpired
            case "access_denied": throw CommunityError.signInDenied
            case let other: throw CommunityError.server(status: 0, message: (reply["error_description"] as? String) ?? other ?? "GitHub refused sign-in.")
            }
        }
        throw CommunityError.signInExpired
    }

    /// An OpenGrind session for a GitHub token. With `account`, the login is added to that account instead of making a new one.
    public func exchange(githubToken: String, linkingTo account: Account? = nil) async throws -> Account {
        try await signIn(.github, body: ["githubToken": githubToken], linkingTo: account)
    }

    /// An OpenGrind session for Google's ID token (`GoogleSignIn.idToken`). With `account`, the login is added to that account.
    public func exchange(googleIDToken: String, linkingTo account: Account? = nil) async throws -> Account {
        try await signIn(.google, body: ["idToken": googleIDToken], linkingTo: account)
    }

    private func signIn(_ login: Login, body: [String: String], linkingTo account: Account?) async throws -> Account {
        let reply: SignInReply
        do {
            reply = try await call("POST", "v1/auth/\(login.rawValue)", body: body, token: account?.session)
        } catch CommunityError.server(let status, _) where status == 409 {
            throw CommunityError.loginBelongsElsewhere(login)
        }
        return Account(reply: reply, login: login, previous: account)
    }

    public struct Account: Codable, Sendable, Hashable {
        public var session: String
        /// The login last signed in with: a GitHub username, or the Google email, shown to the person and never sent anywhere else.
        public var login: String
        /// When the account was made: kept from the GitHub-only days; nothing reads it for a rule any more (17 Nov).
        public var since: String
        public var canPost: Bool
        public var waitReason: String?
        /// Which logins the account holds. An account saved before Google existed is a GitHub one.
        public var logins: [Login] = [.github]
        /// The GitHub username, kept on this Mac only to offer it as a name on a post. Never the Google email: that would put an
        /// address on a public post.
        public var githubName: String?
        /// The Google email, kept on this Mac only to show which Google account is signed in.
        public var googleEmail: String?

        /// Why this account can't share yet, in the word the share button uses. The server writes one reason for every kind of post, flags included.
        public var shareWaitReason: String? { waitReason?.replacingOccurrences(of: "can't post", with: "can't share") }

        public init(
            session: String, login: String, since: String, canPost: Bool, waitReason: String? = nil,
            logins: [Login] = [.github], githubName: String? = nil, googleEmail: String? = nil
        ) {
            self.session = session; self.login = login; self.since = since; self.canPost = canPost; self.waitReason = waitReason
            self.logins = logins
            self.githubName = githubName ?? (logins == [.github] && googleEmail == nil ? login : nil)
            self.googleEmail = googleEmail
        }

        private enum CodingKeys: String, CodingKey { case session, login, since, canPost, waitReason, logins, githubName, googleEmail }

        /// Reads what an earlier build kept in the Keychain: no logins, no names. Such an account is a GitHub one whose `login` is the
        /// username. Only such a record, one with no `logins` at all, may take `login` as the GitHub name: in a record that has them,
        /// `login` is whatever was signed in with last, which for Google is an email, and a missing `githubName` means there is none.
        public init(from decoder: Decoder) throws {
            let c = try decoder.container(keyedBy: CodingKeys.self)
            session = try c.decode(String.self, forKey: .session)
            login = try c.decode(String.self, forKey: .login)
            since = try c.decode(String.self, forKey: .since)
            canPost = try c.decode(Bool.self, forKey: .canPost)
            waitReason = try c.decodeIfPresent(String.self, forKey: .waitReason)
            let saved = try? c.decodeIfPresent([Login].self, forKey: .logins)
            logins = saved ?? [.github]
            let legacy = !c.contains(.logins)
            githubName = try c.decodeIfPresent(String.self, forKey: .githubName) ?? (legacy ? login : nil)
            googleEmail = try c.decodeIfPresent(String.self, forKey: .googleEmail)
        }

        /// The account the API answered with. `login` is the one just used; the other's name is kept from `previous`, so adding
        /// Google to a GitHub account doesn't lose the username a post can show.
        init(reply: SignInReply, login used: Login, previous: Account?) {
            let known = Set(reply.account.logins ?? ([used] + (previous?.logins ?? [])))
            self.session = reply.session
            self.login = reply.login
            self.since = reply.account.since
            self.canPost = reply.account.canPost
            self.waitReason = reply.account.reason
            self.logins = Login.allCases.filter(known.contains)
            self.githubName = used == .github ? reply.login : (known.contains(.github) ? previous?.githubName : nil)
            self.googleEmail = used == .google ? reply.login : (known.contains(.google) ? previous?.googleEmail : nil)
        }

        /// What the Account pane says for each login the account holds: "GitHub: name", "Google: email".
        public var loginLines: [String] {
            logins.map { login in
                switch login {
                case .github: githubName.map { "GitHub: \($0)" } ?? "GitHub"
                case .google: googleEmail.map { "Google: \($0)" } ?? "Google"
                }
            }
        }

        /// Who the session belongs to: the account id (`u`) in the session token's payload. The token is `payload.signature`, the payload
        /// base64url JSON. Read only to tell whether two sessions are one account; nil when the token isn't that shape, which is never
        /// taken to mean the same.
        public var accountID: String? { Self.accountID(inSession: session) }

        public static func accountID(inSession token: String) -> String? {
            guard let payload = token.split(separator: ".", omittingEmptySubsequences: false).first, !payload.isEmpty else { return nil }
            var base64 = payload.replacingOccurrences(of: "-", with: "+").replacingOccurrences(of: "_", with: "/")
            base64 += String(repeating: "=", count: (4 - base64.count % 4) % 4)
            guard let data = Data(base64Encoded: base64),
                  let claims = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any], let id = claims["u"]
            else { return nil }
            if let text = id as? String, !text.isEmpty { return text }
            if let number = id as? NSNumber { return number.stringValue }
            return nil
        }

        /// The login not held yet, which the Account pane offers to add.
        public var linkable: [Login] { Login.allCases.filter { !logins.contains($0) } }
    }

    struct SignInReply: Decodable {
        var session: String
        var login: String
        var account: AccountState
    }

    public struct AccountState: Codable, Sendable, Hashable {
        public var since: String
        public var canPost: Bool
        public var reason: String?
        /// Which logins the account holds; nil from a server that doesn't say.
        public var logins: [Login]?
        /// The account's own recent posts: still being checked, live, or not published and why.
        public var posts: [PostState]?
        /// The account's newest flags. Nil when the server didn't say, which isn't the same as none.
        public var flags: [FlagState]?

        enum CodingKeys: String, CodingKey { case since, canPost, reason, logins, posts, flags }

        public init(from decoder: Decoder) throws {
            let container = try decoder.container(keyedBy: CodingKeys.self)
            since = try container.decode(String.self, forKey: .since)
            canPost = try container.decode(Bool.self, forKey: .canPost)
            reason = try container.decodeIfPresent(String.self, forKey: .reason)
            // A login this version doesn't know must not cost the answer whether the account may post.
            logins = (try? container.decodeIfPresent([String].self, forKey: .logins))?.compactMap(Login.init(rawValue:))
            posts = try container.decodeIfPresent([PostState].self, forKey: .posts)
            // A flag this version can't read must not cost the answer whether the account may post.
            flags = try? container.decodeIfPresent([FlagState].self, forKey: .flags)
        }
    }

    public struct PostState: Codable, Sendable, Hashable {
        public var id: Int
        /// `held` until the hourly review reads it, then `live`, or `hidden` with a `reason`.
        public var status: String
        public var reason: String?
    }

    public struct FlagState: Codable, Sendable, Hashable {
        public var clientID: String
        public var questionID: String
        /// `open`, `fixed` or `declined`. A value not known here counts as open.
        public var status: String
        public var updatedAt: String

        enum CodingKeys: String, CodingKey {
            case clientID = "client_id", questionID = "question_id", status, updatedAt = "updated_at"
        }

        public init(clientID: String, questionID: String, status: String, updatedAt: String) {
            self.clientID = clientID; self.questionID = questionID; self.status = status; self.updatedAt = updatedAt
        }
    }

    public func me(_ session: String) async throws -> AccountState {
        try await call("GET", "v1/me", body: nil as [String: String]?, token: session)
    }

    // MARK: - Flagging a question

    public struct NewQuestionFlag: Encodable, Sendable, Hashable {
        public var clientID: String
        public var questionID: String
        public var kind: String
        public var testID: String?
        public var note: String?

        enum CodingKeys: String, CodingKey {
            case clientID = "client_id", questionID = "question_id", kind, testID = "test_id", note
        }

        public init(clientID: String, questionID: String, kind: String, testID: String?, note: String?) {
            self.clientID = clientID; self.questionID = questionID; self.kind = kind; self.testID = testID; self.note = note
        }
    }

    /// An answer as it came, for `FlagOutcome.classify` to read.
    public struct RawReply: Sendable, Hashable {
        public var status: Int
        public var body: Data
        public var retryAfter: String?
    }

    /// Throws only when no answer came. Any answer at all goes back as it is: what it means for a
    /// queued flag is the outbox's call, not the transport's.
    public func sendFlag(_ flag: NewQuestionFlag, session: String) async throws -> RawReply {
        let (data, response) = try await perform(try request("POST", "v1/question-flags", body: flag, token: session))
        return RawReply(status: response?.statusCode ?? 0, body: data, retryAfter: response?.value(forHTTPHeaderField: "Retry-After"))
    }

    // MARK: - Transport

    /// Sent on every call: which client this is, and which version.
    public static var clientVersion: String { ClientVersion.header }

    func request<Body: Encodable>(_ method: String, _ path: String, body: Body?, token: String?) throws -> URLRequest {
        var request = URLRequest(url: apiBase.appending(path: path))
        request.httpMethod = method
        request.timeoutInterval = 30
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.setValue(Self.clientVersion, forHTTPHeaderField: "OpenGrind-Client")
        if let token { request.setValue("Bearer \(token)", forHTTPHeaderField: "Authorization") }
        if let body {
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
            request.httpBody = try JSONEncoder().encode(body)
        }
        return request
    }

    func perform(_ request: URLRequest) async throws -> (Data, HTTPURLResponse?) {
        do {
            let (data, response) = try await session.data(for: request)
            return (data, response as? HTTPURLResponse)
        } catch {
            throw CommunityError.offline(error.localizedDescription)
        }
    }

    func call<Body: Encodable, Reply: Decodable>(_ method: String, _ path: String, body: Body?, token: String?) async throws -> Reply {
        let (data, response) = try await perform(try request(method, path, body: body, token: token))
        let status = response?.statusCode ?? 0
        guard (200..<300).contains(status) else {
            throw CommunityError.server(status: status, message: Self.errorMessage(in: data) ?? "OpenGrind answered \(status).")
        }
        return try JSONDecoder().decode(Reply.self, from: data)
    }

    /// The sentence in an error answer: `/api/` says `{error: "..."}`, `/v1/` `{error: {code, message}}`.
    /// Nil when the answer isn't one of those, so it didn't come from the Worker's own code.
    static func errorMessage(in data: Data) -> String? {
        let error = ((try? JSONSerialization.jsonObject(with: data)) as? [String: Any])?["error"]
        let message = (error as? String) ?? ((error as? [String: Any])?["message"] as? String)
        return message?.isEmpty == false ? message : nil
    }

    private func postForm(_ url: URL, _ fields: [String: String]) async throws -> Data {
        var request = URLRequest(url: url)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.setValue("application/x-www-form-urlencoded", forHTTPHeaderField: "Content-Type")
        var components = URLComponents()
        components.queryItems = fields.map { URLQueryItem(name: $0.key, value: $0.value) }
        request.httpBody = Data((components.percentEncodedQuery ?? "").utf8)
        do {
            return try await session.data(for: request).0
        } catch {
            throw CommunityError.offline(error.localizedDescription)
        }
    }

    private static func githubError(_ data: Data) -> String? {
        let reply = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any]
        return (reply?["error_description"] as? String) ?? (reply?["error"] as? String)
    }
}

/// Where the signed-in account is kept: the Keychain for a person's launch, memory for one that must never touch it.
public protocol AccountStoring: Sendable {
    func load() -> CommunityClient.Account?
    func save(_ value: CommunityClient.Account) throws
    func delete()
}

/// Holds the account for this launch only: tests, tours and the demo sign in here.
public final class InMemoryAccountStore: AccountStoring, @unchecked Sendable {
    private let lock = NSLock()
    private var value: CommunityClient.Account?
    public init() {}
    public func load() -> CommunityClient.Account? { lock.withLock { value } }
    public func save(_ value: CommunityClient.Account) throws { lock.withLock { self.value = value } }
    public func delete() { lock.withLock { value = nil } }
}

/// The signed-in account, in the Keychain.
public struct AccountKeychain: AccountStoring {
    public static let service = "com.dev.opengrind.account"
    let account = "github"

    public init() {}

    public func load() -> CommunityClient.Account? {
        let query: [String: Any] = [
            kSecClass as String: kSecClassGenericPassword, kSecAttrService as String: Self.service,
            kSecAttrAccount as String: account, kSecReturnData as String: true, kSecMatchLimit as String: kSecMatchLimitOne,
        ]
        var item: CFTypeRef?
        guard SecItemCopyMatching(query as CFDictionary, &item) == errSecSuccess, let data = item as? Data else { return nil }
        return try? JSONDecoder().decode(CommunityClient.Account.self, from: data)
    }

    public func save(_ value: CommunityClient.Account) throws {
        let data = try JSONEncoder().encode(value)
        delete()
        let item: [String: Any] = [
            kSecClass as String: kSecClassGenericPassword, kSecAttrService as String: Self.service,
            kSecAttrAccount as String: account, kSecValueData as String: data,
            kSecAttrLabel as String: "OpenGrind (sign-in)",
            kSecAttrAccessible as String: kSecAttrAccessibleAfterFirstUnlock,
        ]
        let status = SecItemAdd(item as CFDictionary, nil)
        guard status == errSecSuccess else { throw NSError(domain: NSOSStatusErrorDomain, code: Int(status)) }
    }

    public func delete() {
        let query: [String: Any] = [kSecClass as String: kSecClassGenericPassword, kSecAttrService as String: Self.service, kSecAttrAccount as String: account]
        SecItemDelete(query as CFDictionary)
    }
}
