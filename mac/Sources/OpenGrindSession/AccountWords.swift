import Foundation

/// Who is signed in, in the words Account, the sidebar's row and the sign-in sheet show. No avatar or real name exists: the name is
/// the GitHub username, or the part of the Google email before the @, and the monogram is its initials.
public enum AccountWords {
    /// The login the account was signed in with last, the one marked "Signed in with this".
    public static func signedInWith(_ account: CommunityClient.Account) -> CommunityClient.Login {
        if let email = account.googleEmail, email == account.login, account.githubName != account.login { return .google }
        return account.logins.contains(.github) || account.logins.isEmpty ? .github : .google
    }

    /// "priyash", or "priya.sharma" for priya.sharma@gmail.com.
    public static func name(_ account: CommunityClient.Account) -> String {
        switch signedInWith(account) {
        case .github: account.githubName ?? account.login
        case .google: (account.googleEmail ?? account.login).split(separator: "@").first.map(String.init) ?? account.login
        }
    }

    /// The name's first part, for the sidebar's row: "priya" from "priya.sharma".
    public static func firstName(_ account: CommunityClient.Account) -> String {
        parts(of: name(account)).first ?? name(account)
    }

    /// One or two letters for the monogram: the first part's first letter, and the last part's when there are two or more.
    public static func initials(_ account: CommunityClient.Account) -> String {
        let pieces = parts(of: name(account))
        guard let first = pieces.first?.first else { return "?" }
        guard pieces.count > 1, let last = pieces.last?.first else { return String(first).uppercased() }
        return (String(first) + String(last)).uppercased()
    }

    /// How a login appears: "@priyash" for GitHub, the email for Google. Nil when the account doesn't hold it or its name isn't known.
    public static func loginName(_ account: CommunityClient.Account, _ login: CommunityClient.Login) -> String? {
        guard account.logins.contains(login) else { return nil }
        switch login {
        case .github: return account.githubName.map { "@\($0)" }
        case .google: return account.googleEmail
        }
    }

    /// Under the name: "@priyash · GitHub".
    public static func handleLine(_ account: CommunityClient.Account) -> String {
        let login = signedInWith(account)
        return [loginName(account, login), login.displayName].compactMap { $0 }.joined(separator: " · ")
    }

    private static func parts(of name: String) -> [String] {
        name.split(whereSeparator: { $0 == " " || $0 == "." || $0 == "_" || $0 == "-" }).map(String.init)
    }
}
