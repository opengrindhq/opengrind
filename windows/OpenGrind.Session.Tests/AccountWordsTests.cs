namespace OpenGrind.Session.Tests;

/// Who is signed in, in the words Account, the sidebar and the sign-in sheet show: no avatar or real name exists.
public class AccountWordsTests
{
    [Fact]
    public void AGitHubAccountIsItsUsername()
    {
        var account = new CommunityClient.Account("s", "priyash", "2026-01-01", true, logins: [CommunityClient.Login.Github], githubName: "priyash");
        Assert.Equal(CommunityClient.Login.Github, AccountWords.SignedInWith(account));
        Assert.Equal("priyash", AccountWords.Name(account));
        Assert.Equal("P", AccountWords.Initials(account));
        Assert.Equal("@priyash · GitHub", AccountWords.HandleLine(account));
        Assert.Null(AccountWords.LoginName(account, CommunityClient.Login.Google));
    }

    [Fact]
    public void AGoogleSignInIsTheEmailsName()
    {
        var account = new CommunityClient.Account(
            "s", "priya.sharma@example.com", "2026-01-01", true, logins: [CommunityClient.Login.Github, CommunityClient.Login.Google],
            githubName: "priyash", googleEmail: "priya.sharma@example.com");
        Assert.Equal(CommunityClient.Login.Google, AccountWords.SignedInWith(account));
        Assert.Equal("priya.sharma", AccountWords.Name(account));
        Assert.Equal("priya", AccountWords.FirstName(account));
        Assert.Equal("PS", AccountWords.Initials(account));
        Assert.Equal("priya.sharma@example.com · Google", AccountWords.HandleLine(account));
        Assert.Equal("@priyash", AccountWords.LoginName(account, CommunityClient.Login.Github));
    }
}
