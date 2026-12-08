using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// The plan's gaps closed on 18 Nov: the undecided choice, the server's replies the
/// app now reads (an account gone or refused, a moment's limit, a check not done), roles read one by one, the talker's reply cap,
/// and a plan refusal while a session is being prepared. Against stand-ins only: nothing here has met the plan's server.
public class PlanGapsTests
{
    // MARK: The choice

    [Fact]
    public void AFileWithoutTheChoiceReadsAsUndecidedAndOneThatSaysKeepsIt()
    {
        Assert.Null(SettingsTests.Decode("""{"version":2}""").Models.UsePlan);
        Assert.False(SettingsTests.Decode("""{"version":2,"models":{"usePlan":false}}""").Models.UsePlan); // every file the first plan build wrote says false, and stays on keys
        Assert.True(SettingsTests.Decode("""{"version":2,"models":{"usePlan":true}}""").Models.UsePlan);
    }

    [Fact]
    public void AnUndecidedChoiceIsLeftOutOfTheFileAndAMadeOneIsWritten()
    {
        var undecided = Encoding.UTF8.GetString(SettingsStore.Encode(new OpenGrindSettings()));
        Assert.DoesNotContain("usePlan", undecided);
        var chosen = new OpenGrindSettings();
        chosen.Models.UsePlan = false;
        var again = SettingsStore.Decode(SettingsStore.Encode(chosen));
        Assert.False(again.Models.UsePlan);
    }

    // MARK: The server's replies

    [Fact]
    public void EachReplyIsReadByItsCodeOrItsStatus()
    {
        // an account that is gone signs in again, like an expired session
        Assert.Equal(new PlanFailure.Unauthorized(), PlanFailure.Read(401, "unauthorized", "This account no longer exists."));
        Assert.Equal(new PlanFailure.Forbidden(), PlanFailure.Read(403, "forbidden", "No."));
        Assert.Equal(new PlanFailure.Forbidden(), PlanFailure.Read(403, null, null));
        Assert.Equal(new PlanFailure.Unavailable(), PlanFailure.Read(503, "unavailable", "Later."));
        Assert.Equal(new PlanFailure.RateLimited(), PlanFailure.Read(429, "rate_limited", "Wait."));
        Assert.Equal(new PlanFailure.DailyLimit(), PlanFailure.Read(429, "daily_limit", "Tomorrow."));
        Assert.Equal(new PlanFailure.Forbidden(), PlanFailure.Read("HTTP 403 forbidden: Not for this account."));
        Assert.Equal(new PlanFailure.Unauthorized(), PlanFailure.Read("No API key.")); // signed out mid-session: no session to send
        Assert.Equal(new PlanFailure.Offline("The network connection was lost."), PlanFailure.Read("Connection: The network connection was lost."));
    }

    [Fact]
    public void EachReplyIsSortedSoOnlyWhatAMomentFixesIsRetried()
    {
        static ModelFailureKind kind(int status, string code) =>
            ModelFailureKind.Classify(new ChatModelError.Http(status, code, "x"), ProviderFamily.Plan);
        Assert.Equal(ProviderFamily.Plan, ProviderFamily.Of("plan-talker"));
        Assert.Equal(ModelFailureKind.Blocked, kind(403, "forbidden")); // never retried
        Assert.False(kind(403, "forbidden").IsTemporary);
        Assert.Equal(ModelFailureKind.KeyRejected, kind(401, "unauthorized"));
        Assert.Equal(ModelFailureKind.OutOfCredit, kind(429, "daily_limit")); // not temporary: waiting a second won't help
        Assert.True(kind(503, "unavailable").IsTemporary);
        Assert.True(kind(429, "rate_limited").IsTemporary);
        Assert.Equal(ModelFailureKind.OutOfCredit, kind(402, "used_up"));
    }

    [Fact]
    public void TheWordsSayWhatHappenedAndNeverTheNetworksText()
    {
        Assert.Equal(("Sorry, the plan isn't available for this account.", (string?)"Your own key still works for Learn and Interview."), new PlanFailure.Forbidden().Sentences());
        Assert.Equal(("Your report is still being written on the plan.", (string?)"Try again in a moment."), new PlanFailure.RateLimited().Sentences());
        Assert.Equal(("Couldn't check your plan just now.", (string?)"Try again shortly."), new PlanFailure.Unavailable().Sentences());
        var offline = new PlanFailure.Offline("NSURLErrorDomain -1009 The Internet connection appears to be offline.");
        Assert.DoesNotContain("NSURLErrorDomain", offline.Line);
        Assert.DoesNotContain("junk", new PlanFailure.Other(0, "Unreadable answer: junk").Line);
        Assert.StartsWith("Retry", new PlanFailure.WrongModel().Sentences().Advice);
        Assert.Equal("You can use your own key until then.", new PlanFailure.DailyLimit().Sentences().Advice);
    }

    [Fact]
    public void ARefusedAccountIsNeverOfferedRetry()
    {
        static ModelFailureText Text(string detail) =>
            new(new ModelFailure(ChatRequest.PurposeType.Talker, ModelFailureKind.Blocked, "plan-talker", "m", detail));
        Assert.False(Text("HTTP 403 forbidden: Not for this account.").OffersRetry);
        Assert.False(Text("HTTP 429 daily_limit: Tomorrow.").OffersRetry); // not before midnight UTC
        Assert.True(Text("HTTP 503 unavailable: Later.").OffersRetry);
        Assert.True(Text("HTTP 429 rate_limited: Wait.").OffersRetry);
    }

    [Fact]
    public void ABlockedStartNamesThePlanOnlyWhenItIsOffered()
    {
        var refused = new ModelFailure(ChatRequest.PurposeType.Talker, ModelFailureKind.KeyRejected, "anthropic-talker", "claude-haiku-5-5", "HTTP 401: bad");
        Assert.DoesNotContain("plan", new ModelFailureText(refused).Advice); // a room offers the plan as a button, not a sentence
        Assert.Contains("OpenGrind plan", new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic).MessageOffering(true));
        Assert.Equal(new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic).Message, new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic).MessageOffering(false));
    }

    // MARK: While preparing

    [Fact]
    public void APlanRefusalWhilePreparingIsThePlansNeverTheKeys()
    {
        static SessionBlocker? Blocker(int status, string code) => InterviewSession.PlanBlocker(new ChatModelError.Http(status, code, "x"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.Unauthorized()), Blocker(401, "unauthorized"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.Forbidden()), Blocker(403, "forbidden"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.UsedUp()), Blocker(402, "used_up"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.NoPlan()), Blocker(402, "no_plan"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.DailyLimit()), Blocker(429, "daily_limit"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.UpdateRequired()), Blocker(426, "update_required"));
        Assert.Null(Blocker(429, "rate_limited")); // a moment's limit: the first reply may still work
        Assert.Null(Blocker(503, "unavailable"));
        Assert.Null(Blocker(409, "wrong_model"));
        Assert.Equal(new SessionBlocker.Plan(new PlanFailure.Unauthorized()), InterviewSession.PlanBlocker(new ChatModelError.MissingAPIKey()));
        Assert.StartsWith(PlanWords.MonthUsedUpTitle, new SessionBlocker.Plan(new PlanFailure.UsedUp()).Message);
        Assert.DoesNotContain("key", new SessionBlocker.Plan(new PlanFailure.Unauthorized()).Message);
    }

    // MARK: Roles, and the talker's cap

    [Fact]
    public void OneRoleThisBuildCantCallCostsTheRolesButNotTheRestOfThePlan()
    {
        const string json = """
            {"status":"active","used":20,"resets":"2026-12-17T09:30:00Z","roles":{
              "talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},
              "thinker":{"format":"responses","model":"some-new-model","effort":"medium"},
              "report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},
              "teacher":{"format":"gemini","model":"gemini-3.8-flash","effort":"low"},
              "dossier":{"format":"claude","model":"x","effort":null}}}
            """;
        var plan = PlanStateTests.Decode(json);
        Assert.True(plan.Status == PlanState.StatusType.Active && plan.PercentUsed == 20); // the month still reads
        Assert.Null(plan.Roles);
        Assert.True(plan.RolesUnreadable);
        var fine = json.Replace("\"format\":\"responses\"", "\"format\":\"chat\"");
        var read = PlanStateTests.Decode(fine);
        Assert.Equal(PlanFormat.Chat, read.Roles?.Thinker.Format); // a role this build doesn't know (dossier) is left aside
        Assert.False(read.RolesUnreadable);
    }

    [Fact]
    public void AThinkingTalkerOnThePlanNeverAsksForMoreThanItsCap()
    {
        var opus = new PlanRoleModel(PlanFormat.Claude, "claude-opus-5-5", "high");
        var settings = new OpenGrindSettings();
        settings.Models.Talker = new ModelSettings().RoleModelFor(ModelRole.Talker, opus);
        Assert.Equal(4_000, settings.EngineSettings().TalkerMaxTokens);
        var own = new OpenGrindSettings();
        own.Models.Talker = new RoleModel("claude-opus-5-5", Effort.High);
        Assert.True(own.EngineSettings().TalkerMaxTokens >= 16_000, "on a key of your own the larger budget stays");
        Assert.Equal(4_000, PlanRoute.ReplyCap(ModelRole.Talker));
        Assert.Null(PlanRoute.ReplyCap(ModelRole.Report)); // the contract sets no cap there
    }

    [Fact]
    public void APacksOnlyPersonReadsAboutTheirPacks()
    {
        var failure = new ModelFailure(ChatRequest.PurposeType.Talker, ModelFailureKind.OutOfCredit, "plan-talker", "m", "HTTP 402 used_up: Done.");
        var words = new ModelFailureText(failure, plan: new PlanState(PlanState.StatusType.NoPlan), timeZone: TimeZoneInfo.Utc, locale: PlanStateTests.Us);
        Assert.Equal("Your packs are used up", words.Title);
    }
}
