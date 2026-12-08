namespace OpenGrind.Session;

/// Who is signed in, in the words Account, the sidebar's row and the sign-in sheet show. No avatar or real name exists: the name is
/// the GitHub username, or the part of the Google email before the @, and the monogram is its initials.
public static class AccountWords
{
    /// The login the account was signed in with last, the one marked "Signed in with this".
    public static CommunityClient.Login SignedInWith(CommunityClient.Account account)
    {
        if (account.GoogleEmail is { } email && email == account.Login && account.GithubName != account.Login) return CommunityClient.Login.Google;
        return account.Logins.Contains(CommunityClient.Login.Github) || account.Logins.Count == 0 ? CommunityClient.Login.Github : CommunityClient.Login.Google;
    }

    /// "priyash", or "priya.sharma" for priya.sharma@gmail.com.
    public static string Name(CommunityClient.Account account) => SignedInWith(account) switch
    {
        CommunityClient.Login.Github => account.GithubName ?? account.Login,
        _ => (account.GoogleEmail ?? account.Login).Split('@', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? account.Login,
    };

    /// The name's first part, for the sidebar's row: "priya" from "priya.sharma".
    public static string FirstName(CommunityClient.Account account) => Parts(Name(account)).FirstOrDefault() ?? Name(account);

    /// One or two letters for the monogram: the first part's first letter, and the last part's when there are two or more.
    public static string Initials(CommunityClient.Account account)
    {
        var pieces = Parts(Name(account));
        if (pieces.Count == 0) return "?";
        var first = char.ToUpperInvariant(pieces[0][0]).ToString();
        return pieces.Count > 1 ? first + char.ToUpperInvariant(pieces[^1][0]) : first;
    }

    /// How a login appears: "@priyash" for GitHub, the email for Google. Null when the account doesn't hold it or its name isn't known.
    public static string? LoginName(CommunityClient.Account account, CommunityClient.Login login)
    {
        if (!account.Logins.Contains(login)) return null;
        return login == CommunityClient.Login.Github ? (account.GithubName is { } name ? $"@{name}" : null) : account.GoogleEmail;
    }

    /// Under the name: "@priyash · GitHub".
    public static string HandleLine(CommunityClient.Account account)
    {
        var login = SignedInWith(account);
        return string.Join(" · ", new[] { LoginName(account, login), login.DisplayName }.OfType<string>());
    }

    private static List<string> Parts(string name) =>
        [.. name.Split([' ', '.', '_', '-'], StringSplitOptions.RemoveEmptyEntries)];
}
