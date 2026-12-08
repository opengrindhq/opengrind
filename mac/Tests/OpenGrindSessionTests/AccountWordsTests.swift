import Testing
@testable import OpenGrindSession

/// Who is signed in, in the words Account, the sidebar and the sign-in sheet show: no avatar or real name exists.
@Suite("Account words")
struct AccountWordsTests {
    @Test func aGitHubAccountIsItsUsername() {
        let account = CommunityClient.Account(session: "s", login: "priyash", since: "2026-01-01", canPost: true, logins: [.github], githubName: "priyash")
        #expect(AccountWords.signedInWith(account) == .github)
        #expect(AccountWords.name(account) == "priyash")
        #expect(AccountWords.initials(account) == "P")
        #expect(AccountWords.handleLine(account) == "@priyash · GitHub")
        #expect(AccountWords.loginName(account, .google) == nil)
    }

    @Test func aGoogleSignInIsTheEmailsName() {
        let account = CommunityClient.Account(
            session: "s", login: "priya.sharma@example.com", since: "2026-01-01", canPost: true, logins: [.github, .google],
            githubName: "priyash", googleEmail: "priya.sharma@example.com")
        #expect(AccountWords.signedInWith(account) == .google)
        #expect(AccountWords.name(account) == "priya.sharma")
        #expect(AccountWords.firstName(account) == "priya")
        #expect(AccountWords.initials(account) == "PS")
        #expect(AccountWords.handleLine(account) == "priya.sharma@example.com · Google")
        #expect(AccountWords.loginName(account, .github) == "@priyash")
    }
}
