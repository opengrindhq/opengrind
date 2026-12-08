using System.Globalization;
using System.Text;
using System.Text.Json;
using OpenGrind.Core;
using Status = OpenGrind.Session.PlanState.StatusType;

namespace OpenGrind.Session.Tests;

/// The plan's packs and estimates: decoding with the fields present and absent, the words that use them, and
/// the card and the used-up sheet. Against mock servers only.
public class PlanPackTests
{
    private static readonly TimeZoneInfo Utc = TimeZoneInfo.Utc;
    private static readonly CultureInfo Us = PlanStateTests.Us;
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T10:00:00Z", CultureInfo.InvariantCulture);

    private static PlanState Decode(string json) => PlanStateTests.Decode(json);

    private const string Roles = """
        "roles":{"talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},"thinker":{"format":"claude","model":"claude-sonnet-5-5","effort":"medium"},"report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},"teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}}
        """;

    private static PlanState Month(int used, string resets = "2026-12-17T09:30:00Z", PlanState.PackType? pack = null, PlanState.EstimatesType? estimates = null) =>
        new(Status.Active, used, resets, pack: pack, estimates: estimates);

    private static PlanState.PackType Pack(int left, string until = "2027-01-09T00:00:00Z") => new(left, until);

    private static readonly PlanState.EstimatesType Typical = new(interview: 3, lesson: 2, report: 4, summary: 1);

    // MARK: Decoding

    [Fact]
    public void APackAndEstimatesRead()
    {
        var plan = Decode($$"""{"status":"active","used":37,"resets":"2026-12-17T09:30:00Z","pack":{"left":62,"until":"2027-01-09T00:00:00Z"},"estimates":{"interview":3,"lesson":2,"report":4,"summary":1},{{Roles}}}""");
        Assert.Equal(Pack(62), plan.Pack);
        Assert.Equal(Typical, plan.Estimates);
        Assert.Equal("claude-haiku-5-5", plan.Roles?.Talker.Model);
    }

    [Fact]
    public void WithNoPackAndNoEstimatesTheFieldsAreNil()
    {
        var plan = Decode("""{"status":"active","used":37,"resets":"2026-12-17T09:30:00Z"}""");
        Assert.Null(plan.Pack);
        Assert.Null(plan.Estimates);
        Assert.True(plan.HasMonth);
    }

    [Fact]
    public void APackOnlyPersonCanRunSessions()
    {
        var plan = Decode($$"""{"status":"none","pack":{"left":40,"until":"2027-01-09T00:00:00Z"},{{Roles}}}""");
        Assert.Equal(Status.NoPlan, plan.Status);
        Assert.True(plan.AllowsCalls);
        Assert.NotNull(plan.Roles);
        Assert.False(plan.HasMonth);
        Assert.Equal(PlanStartCheck.Ready, PlanStartCheck.Evaluate(true, plan, now: Now));
    }

    [Fact]
    public void OneBadFieldCostsOnlyItself()
    {
        var plan = Decode("""{"status":"active","used":5,"pack":{"left":"lots"},"estimates":{"interview":"3","lesson":2,"report":250,"summary":-4,"extra":9}}""");
        Assert.Equal(5, plan.PercentUsed);
        Assert.Null(plan.Pack); // a pack that can't be read is no pack, not a made-up one
        Assert.Null(plan.Estimates?.Interview);
        Assert.Equal(2, plan.Estimates?.Lesson);
        Assert.Equal(100, plan.Estimates?.Report); // clamped to 0...100
        Assert.Equal(0, plan.Estimates?.Summary);
    }

    [Fact]
    public void TheCacheKeepsThePackAndEstimates()
    {
        var folder = Path.Combine(Path.GetTempPath(), $"plan-{Guid.NewGuid()}");
        var file = Path.Combine(folder, "plan.json");
        var cache = new PlanCache(file);
        var seen = Month(40, pack: Pack(80), estimates: Typical);
        cache.Save(seen);
        Assert.Equal(seen, new PlanCache(file).Load());
        // A file written before packs existed still reads.
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(file, Encoding.UTF8.GetBytes("""{"status":"active","used":9,"resets":"2026-12-17T09:30:00Z"}"""));
        Assert.Equal(9, cache.Load()?.PercentUsed);
        try { Directory.Delete(folder, recursive: true); } catch { }
    }

    // MARK: Nothing left

    [Fact]
    public void TheMonthAndEveryPackUsedUpIsUsedUp()
    {
        Assert.True(Month(100).IsUsedUp(Now));
        Assert.False(Month(99).IsUsedUp(Now));
        Assert.False(Month(100, pack: Pack(10)).IsUsedUp(Now)); // the pack runs after the month
        Assert.True(Month(100, pack: Pack(0)).IsUsedUp(Now));
        Assert.True(Month(100, pack: Pack(50, "2026-11-01T00:00:00Z")).IsUsedUp(Now)); // an expired pack has nothing
        Assert.False(PlanState.Empty.IsUsedUp(Now)); // never having a plan is no_plan, not used_up
    }

    [Fact]
    public void AFullMonthPastItsResetDayIsAskedAboutNotTrusted()
    {
        var seen = Month(100, resets: "2026-11-10T09:30:00Z");
        Assert.False(seen.IsUsedUp(Now));
        Assert.Equal(PlanStartCheck.Ready, PlanStartCheck.Evaluate(true, seen, now: Now));
    }

    [Fact]
    public void TheStartCheckSaysUsedUpOnlyWhenSignedInAndEmpty()
    {
        var empty = Month(100);
        Assert.Equal(PlanStartCheck.UsedUp, PlanStartCheck.Evaluate(true, empty, now: Now));
        Assert.Equal(PlanStartCheck.SignIn, PlanStartCheck.Evaluate(false, empty, now: Now));
        Assert.Equal(PlanStartCheck.Buy, PlanStartCheck.Evaluate(true, PlanState.Empty, now: Now));
        Assert.Equal(PlanStartCheck.FixPayment, PlanStartCheck.Evaluate(true, new PlanState(Status.OnHold, used: 10), now: Now));
        Assert.Equal(PlanStartCheck.Ready, PlanStartCheck.Evaluate(true, Month(100, pack: Pack(5)), now: Now));
    }

    // MARK: Words under Start

    [Fact]
    public void StartSaysWhatASessionUsuallyUsesAndWhatIsLeft()
    {
        var plan = Month(37, estimates: Typical);
        Assert.Equal("An interview usually uses about 3% of this month. You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Interview, plan, Now));
        Assert.Equal("A lesson usually uses about 2% of this month. You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Lesson, plan, Now));
    }

    /// Help's estimate is optional in formats/plan.yaml: a reply without it shows the lesson's, named as a lesson's.
    [Fact]
    public void HelpShowsItsOwnEstimateOrElseTheLessons()
    {
        Assert.Equal("A lesson usually uses about 2% of this month. You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Help, Month(37, estimates: Typical), Now));
        var withHelp = Typical with { Help = 1 };
        Assert.Equal("Help usually uses about 1% of this month. You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Help, Month(37, estimates: withHelp), Now));
        Assert.Equal("You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Help, Month(37), Now));
        var decoded = JsonSerializer.Deserialize("""{"interview": 3, "lesson": 2, "report": 4, "summary": 1, "help": 1}""", SessionJson.Default.EstimatesType);
        Assert.Equal(withHelp, decoded);
        var older = JsonSerializer.Deserialize("""{"interview": 3, "lesson": 2, "report": 4, "summary": 1}""", SessionJson.Default.EstimatesType);
        Assert.True(older == Typical && older.Help is null);
    }

    [Fact]
    public void WithNoMonthItIsThePack()
    {
        var plan = new PlanState(Status.NoPlan, pack: Pack(40), estimates: Typical);
        Assert.Equal("An interview usually uses about 3% of your pack. You have 40% of your pack left.", PlanUse.StartNote(PlanUse.Kind.Interview, plan, Now));
    }

    [Fact]
    public void AMonthUsedUpWithAPackDrawsOnThePack()
    {
        var plan = Month(100, pack: Pack(55), estimates: Typical);
        Assert.Equal("An interview usually uses about 3% of your pack. You have 55% of your pack left.", PlanUse.StartNote(PlanUse.Kind.Interview, plan, Now));
    }

    [Fact]
    public void BothSourcesAreNamed()
    {
        var plan = Month(20, pack: Pack(70), estimates: Typical);
        Assert.Equal("An interview usually uses about 3% of this month. You have 80% of the month and 70% of your pack left.", PlanUse.StartNote(PlanUse.Kind.Interview, plan, Now));
    }

    [Fact]
    public void NoEstimateMeansNoNumberOfTheirs()
    {
        var plan = Month(37);
        Assert.Equal("You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Interview, plan, Now)); // what is left comes from the use, not from an estimate
        Assert.Null(PlanUse.AfterLine(PlanUse.Kind.Report, plan, Now));
        Assert.Null(PlanUse.StartNote(PlanUse.Kind.Interview, null, Now));
        Assert.Null(PlanUse.StartNote(PlanUse.Kind.Interview, Month(100), Now)); // nothing left, nothing to estimate
        var partial = Month(37, estimates: new PlanState.EstimatesType(report: 4));
        Assert.Equal("You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Interview, partial, Now));
    }

    [Fact]
    public void AUseOfNothingIsLessThanOnePercent()
    {
        var plan = Month(37, estimates: new PlanState.EstimatesType(interview: 0, report: 0));
        Assert.Equal("An interview usually uses less than 1% of this month. You have 63% left.", PlanUse.StartNote(PlanUse.Kind.Interview, plan, Now));
        Assert.Equal("Uses less than 1% of this month", PlanUse.AfterLine(PlanUse.Kind.Report, plan, Now));
    }

    // MARK: Words on the report button

    [Fact]
    public void TheReportButtonSaysFromAndTo()
    {
        var plan = Month(37, estimates: Typical);
        Assert.Equal("Uses about 4% of this month (63% left → 59% left)", PlanUse.AfterLine(PlanUse.Kind.Report, plan, Now));
        Assert.Equal("Uses about 1% of this month (63% left → 62% left)", PlanUse.AfterLine(PlanUse.Kind.Summary, plan, Now));
    }

    [Fact]
    public void TheSecondFigureNeverPassesOneHundred()
    {
        var plan = Month(98, estimates: Typical);
        Assert.Equal("Uses about 4% of this month (2% left → 0% left)", PlanUse.AfterLine(PlanUse.Kind.Report, plan, Now));
    }

    [Fact]
    public void FromAPackItCountsWhatIsLeftAndNeverGoesBelowZero()
    {
        var plan = new PlanState(Status.NoPlan, pack: Pack(3), estimates: Typical);
        Assert.Equal("Uses about 4% of your pack (3% left → 0% left)", PlanUse.AfterLine(PlanUse.Kind.Report, plan, Now));
        var more = new PlanState(Status.NoPlan, pack: Pack(40), estimates: Typical);
        Assert.Equal("Uses about 4% of your pack (40% left → 36% left)", PlanUse.AfterLine(PlanUse.Kind.Report, more, Now));
    }

    [Fact]
    public void AReportEstimateOnThePlanTakesTheWordsAndAnyOtherIsUntouched()
    {
        var choice = new RoleModel("claude-opus-5-5", Effort.High, ModelProvider.Anthropic, new PlanRoute(PlanFormat.Claude, ModelRole.Report));
        var estimate = ReportCostEstimator.Estimate(10_000, choice);
        Assert.IsType<ReportCostEstimate.PriceType.OnPlan>(estimate.Price);
        Assert.Equal("Uses your plan", estimate.Detail); // no estimate from the server: nothing invented
        var plan = Month(37, estimates: Typical);
        Assert.Equal("Uses about 4% of this month (63% left → 59% left)", estimate.OnPlan(plan, learn: false, now: Now).Detail);
        Assert.Equal("Uses about 1% of this month (63% left → 62% left)", estimate.OnPlan(plan, learn: true, now: Now).Detail);
        Assert.Equal("Uses your plan", estimate.OnPlan(null, learn: false, now: Now).Detail);
        var own = ReportCostEstimator.Estimate(10_000, new RoleModel("claude-opus-5-5", Effort.High));
        Assert.Equal(own, own.OnPlan(plan, learn: false, now: Now));
    }

    // MARK: The card

    private static readonly DateTimeOffset Today = DateTimeOffset.Parse("2026-11-18T12:00:00Z", CultureInfo.InvariantCulture);

    private static PlanCardWords Card(PlanState? plan) => PlanCardWords.Make(plan, Today, Utc, Us);

    [Fact]
    public void TheCardSaysTheMonthInPlainWords()
    {
        var words = Card(Month(37));
        Assert.Equal("Monthly plan", words.Title);
        Assert.True(words.Status == "Active" && words.StatusIsGood);
        Assert.Equal("Renews Dec 17, 2026", words.Line);
        Assert.Equal([new PlanCardWords.Bar("This month", "63% left", "resets Dec 17", 0.63, null, false)], words.Bars);
        Assert.Equal([PlanCardWords.Action.Manage, PlanCardWords.Action.BuyPack], words.Actions);
        Assert.Null(words.Primary); // nothing to do: no button leads
        Assert.True(PlanCardWords.Action.Manage.OpensBrowser && !PlanCardWords.Action.BuyPack.OpensBrowser);
    }

    [Fact]
    public void BothBarsCountWhatIsLeft()
    {
        var words = Card(Month(37, pack: Pack(62)));
        Assert.Equal(0.63, words.Bars.First().Fraction);
        Assert.Equal(new PlanCardWords.Bar("Pack", "62% left", "until Jan 9, 2027", 0.62, "Used after the month runs out.", false), words.Bars.Last());
    }

    [Fact]
    public void AUsedUpMonthSaysWhenItResetsAndOffersAPack()
    {
        var words = Card(Month(100));
        Assert.Equal("This month is used up", words.Title); // not "active"
        Assert.Equal("It resets on Dec 17. A pack carries you until then.", words.Line);
        Assert.True(words.Actions.SequenceEqual([PlanCardWords.Action.BuyPack]) && words.ActionBesideTitle);
        Assert.True(words.Bars.First().Left == "0% left" && words.Bars.First().IsLow);
        var withPack = Card(Month(100, pack: Pack(62)));
        Assert.Equal("This month is used up", withPack.Title);
        Assert.Equal("Your pack carries you until Dec 17.", withPack.Bars.Last().Note);
        Assert.Empty(withPack.Actions); // the pack carries on: nothing to buy yet
    }

    [Fact]
    public void EachStateReadsInPlainWords()
    {
        var ending = Card(new PlanState(Status.Ending, 37, "2026-12-17T09:30:00Z"));
        Assert.True(ending.Title == "Monthly plan" && ending.Status == "Cancelled" && !ending.StatusIsGood);
        Assert.Equal("Works until Dec 17, 2026. To keep it, renew under Manage subscription.", ending.Line);
        Assert.Equal([PlanCardWords.Action.Manage], ending.Actions); // the way back: checkout is refused while the month runs
        Assert.Equal("ends Dec 17", ending.Bars.First().Detail);
        var hold = Card(new PlanState(Status.OnHold, 10, "2026-12-17T09:30:00Z"));
        Assert.True(hold.Title == "Your payment didn't go through" && hold.Line == "The plan is paused until it's fixed.");
        Assert.True(hold.IsWarning && hold.Actions.SequenceEqual([PlanCardWords.Action.FixPayment]) && hold.Primary == PlanCardWords.Action.FixPayment);
        Assert.Empty(hold.Bars); // no month is running
        Assert.DoesNotContain(PlanCardWords.Action.GetMonthly, hold.Actions); // a payment to fix, never a second subscription
        var none = Card(PlanState.Empty);
        Assert.True(none.Title == "You have no plan yet." && none.ShowsOffers && none.Actions.Count == 0);
        Assert.Equal(none, Card(null));
    }

    [Fact]
    public void APackAloneIsThePack()
    {
        var words = Card(new PlanState(Status.NoPlan, pack: Pack(41, "2027-06-02T00:00:00Z")));
        Assert.Equal("6-month pack", words.Title);
        Assert.Equal([new PlanCardWords.Bar("Pack", "41% left", "until Jun 2, 2027", 0.41, null, false)], words.Bars);
        Assert.Equal([PlanCardWords.Action.GetMonthly, PlanCardWords.Action.BuyAnotherPack], words.Actions);
        var spent = Card(new PlanState(Status.NoPlan, pack: Pack(0, "2027-06-02T00:00:00Z")));
        Assert.Equal("Your pack is used up", spent.Title);
    }

    [Fact]
    public void TodaysLimitSaysWhenItOpensAndThatTheMonthIsUntouched()
    {
        var words = PlanCardWords.DailyLimit(Month(37), Today, India, Us);
        Assert.Equal("You've reached today's limit", words.Title);
        Assert.Equal("It opens again at 5:30 AM. Your month isn't affected.", words.Line?.Replace("\u202F", " "));
        Assert.True(words.Bars.Count == 1 && words.Actions.Count == 0);
    }

    // India's zone made by hand: the Windows projects build with InvariantGlobalization, which can't look up an IANA id
    // such as Asia/Kolkata, and a Windows id isn't there on every machine.
    private static readonly TimeZoneInfo India = TimeZoneInfo.CreateCustomTimeZone("IST", TimeSpan.FromMinutes(330), "IST", "IST");

    [Fact]
    public void TheCardNeverSaysMoneyTokensOrCounts()
    {
        var plan = Month(37, pack: Pack(62), estimates: Typical);
        var words = Card(plan);
        var bars = words.Bars.Select(bar => string.Join(" ", bar.Label, bar.Left, bar.Detail ?? "", bar.Note ?? ""));
        var everything = string.Join(" ", new[] { words.Title, words.Status ?? "", words.Line ?? "" }.Concat(bars)).ToLowerInvariant();
        foreach (var word in new[] { "$", "dollar", "token", "session", "credit" }) Assert.DoesNotContain(word, everything);
    }

    // MARK: The glance: the sidebar, its popover, Models' line

    [Fact]
    public void TheGlanceShowsTheMonthAndTurnsLowUnderFifteen()
    {
        var glance = PlanGlance.Make(Month(37, pack: Pack(80, "2027-06-02T00:00:00Z")), Today, Utc, Us);
        Assert.NotNull(glance);
        Assert.True(glance.PercentLeft == 63 && !glance.IsLow);
        Assert.Equal("63% left · resets Dec 17", glance.Line);
        Assert.Equal("80% left", glance.PackLeft);
        Assert.Equal("Monthly plan · 63% left this month", glance.ModelsLine);
        var low = PlanGlance.Make(Month(92), Today, Utc, Us);
        Assert.NotNull(low);
        Assert.True(low.IsLow && low.PercentLeft == 8);
        Assert.Equal("8% left this month · resets Dec 17", low.Line);
        var empty = PlanGlance.Make(Month(100), Today, Utc, Us);
        Assert.NotNull(empty);
        Assert.True(empty.PercentLeft == 0 && empty.IsLow);
        Assert.Null(PlanGlance.Make(PlanState.Empty, Today)); // no month, no pack: no meter
        Assert.Null(PlanGlance.Make(null, Today));
    }

    [Fact]
    public void SignedOutModelsNeverSaysAPlanIsThere()
    {
        Assert.Equal(PlanWords.SignInTitle, PlanWords.ModelsLine(Month(37), signedIn: false, checking: false, now: Today));
        Assert.Equal("You have no plan yet", PlanWords.ModelsLine(PlanState.Empty, signedIn: true, checking: false, now: Today));
        Assert.Equal("Checking your plan…", PlanWords.ModelsLine(null, signedIn: true, checking: true, now: Today));
    }

    [Fact]
    public void TheStartLineIsShort()
    {
        var plan = Month(37, estimates: new PlanState.EstimatesType(interview: 3, lesson: 6, report: 4, summary: 1));
        Assert.Equal("Runs on your plan · about 6% · 63% left", PlanUse.StartLine(PlanUse.Kind.Lesson, plan, Now));
        Assert.Equal("Runs on your plan · 63% left", PlanUse.StartLine(PlanUse.Kind.Lesson, Month(37), Now));
        Assert.Equal("Runs on your plan", PlanUse.StartLine(PlanUse.Kind.Lesson, null, Now));
    }

    [Fact]
    public void APurchaseIsSeenOnlyWhenItIsNew()
    {
        var pack = new PlanState(Status.NoPlan, pack: Pack(100, "2027-06-02T00:00:00Z"));
        Assert.True(PlanWords.ShowsPurchase(PlanCheckoutKind.Monthly, PlanState.Empty, Month(0)));
        Assert.False(PlanWords.ShowsPurchase(PlanCheckoutKind.Monthly, Month(10), Month(10)));
        Assert.True(PlanWords.ShowsPurchase(PlanCheckoutKind.Pack, PlanState.Empty, pack));
        Assert.False(PlanWords.ShowsPurchase(PlanCheckoutKind.Pack, pack, pack));
        Assert.Equal("Your monthly plan is here. 63% left this month.", PlanWords.HereLine(Month(37), Today));
        Assert.Null(PlanWords.HereLine(PlanState.Empty, Today)); // nothing bought: the sheet just closes
    }

    // MARK: The used-up sheet

    [Fact]
    public void AMonthUsedUpSaysWhenItResetsAndOffersAPackOrTheOwnKey()
    {
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, Month(100), timeZone: Utc, locale: Us);
        Assert.Equal("This month's plan is used up", sheet.Title);
        Assert.Equal("It resets on Dec 17, 2026. Until then, you can buy a pack or use your own key.", sheet.Message);
        Assert.Equal([PlanChoiceSheet.Choice.BuyPack, PlanChoiceSheet.Choice.UseOwnKey], sheet.Choices);
        Assert.Equal("Buy a pack", PlanChoiceSheet.Label(PlanChoiceSheet.Choice.BuyPack));
        Assert.Equal("Use my own key", PlanChoiceSheet.Label(PlanChoiceSheet.Choice.UseOwnKey));
    }

    [Fact]
    public void WithNoMonthItIsThePacksThatAreUsedUp()
    {
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, new PlanState(Status.NoPlan), timeZone: Utc, locale: Us);
        Assert.Equal("Your packs are used up", sheet.Title);
        Assert.Equal([PlanChoiceSheet.Choice.BuyPack, PlanChoiceSheet.Choice.UseOwnKey], sheet.Choices);
    }

    [Fact]
    public void OneStateHasOneSetOfWordsEverywhere()
    {
        var used = Month(100);
        Assert.Equal(PlanWords.UsedUpTitle(used), PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, used).Title);
        Assert.StartsWith(PlanWords.MonthUsedUpTitle, new PlanFailure.UsedUp().Sentences().Reason);
        Assert.StartsWith(PlanWords.PacksUsedUpTitle, new PlanFailure.UsedUp().Sentences(packOnly: true).Reason);
        Assert.Equal(PlanWords.NoPlanTitle, PlanChoiceSheet.Make(PlanChoiceSheet.KindType.NoPlan, PlanState.Empty).Title);
        Assert.StartsWith(PlanWords.NoPlanTitle, new PlanFailure.NoPlan().Sentences().Reason);
        Assert.Equal(PlanWords.OnHoldTitle, PlanChoiceSheet.Make(PlanChoiceSheet.KindType.OnHold, null).Title);
    }

    [Fact]
    public void ACancelledMonthDoesNotPromiseAReset()
    {
        var ending = new PlanState(Status.Ending, 100, "2026-12-17T09:30:00Z");
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, ending, timeZone: Utc, locale: Us);
        Assert.StartsWith("Your monthly plan ends on Dec 17, 2026, so it won't reset.", sheet.Message);
    }

    [Fact]
    public void NoResetDateIsNotInvented()
    {
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, new PlanState(Status.Active, used: 100), timeZone: Utc, locale: Us);
        Assert.Equal("You can buy a pack or use your own key.", sheet.Message);
    }

    [Fact]
    public void NoPlanOffersTheMonthlyPlanAndAPack()
    {
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.NoPlan, PlanState.Empty);
        Assert.Equal([PlanChoiceSheet.Choice.GetMonthly, PlanChoiceSheet.Choice.BuyPack], sheet.Choices.Take(2));
        Assert.Equal("Get the monthly plan", PlanChoiceSheet.Label(PlanChoiceSheet.Choice.GetMonthly));
    }

    [Fact]
    public void NoPlanWhileOnHoldIsThePaymentNeverASecondSubscription()
    {
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.NoPlan, new PlanState(Status.OnHold, used: 10));
        Assert.Equal(PlanChoiceSheet.KindType.OnHold, sheet.Kind);
        Assert.Equal([PlanChoiceSheet.Choice.FixPayment, PlanChoiceSheet.Choice.BuyPack, PlanChoiceSheet.Choice.UseOwnKey], sheet.Choices);
        Assert.DoesNotContain(PlanChoiceSheet.Choice.GetMonthly, sheet.Choices);
        Assert.Equal("Fix the payment", PlanChoiceSheet.Label(PlanChoiceSheet.Choice.FixPayment));
    }

    [Fact]
    public void ARunningSessionSaysItCanFinish()
    {
        var sheet = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, Month(100), inSession: true, timeZone: Utc, locale: Us);
        Assert.Equal("This session can finish. It resets on Dec 17.", sheet.Message);
        Assert.Equal([PlanChoiceSheet.Choice.BuyPack, PlanChoiceSheet.Choice.UseOwnKey], sheet.Choices);
        Assert.Equal("Use my own key from the next session", PlanChoiceSheet.Label(PlanChoiceSheet.Choice.UseOwnKey, inSession: true));
    }
}

public class PlanCheckoutKindTests
{
    private static PlanClient Client(RecordingServer server) => new(server.BaseURL, "sess-1", "mac/1.2.3", server.Session());

    [Fact]
    public async Task APackAndTheMonthlyPlanAreAskedForByKind()
    {
        var server = new RecordingServer(SeenReply.Json(200, """{"page":"https://pay.example/c/1"}"""));
        var plan = Client(server);
        await plan.Checkout(PlanCheckoutKind.Pack);
        Assert.Equal("/v1/plan/checkout", server.Requests.Last().Path);
        Assert.Equal("POST", server.Requests.Last().Method);
        Assert.Equal("pack", server.Requests.Last().Json["kind"]?.StringValue);
        Assert.Equal("application/json", server.Requests.Last().Header("content-type"));
        await plan.Checkout();
        Assert.Equal("monthly", server.Requests.Last().Json["kind"]?.StringValue); // the monthly plan is the default
    }

    [Fact]
    public async Task AMonthlyConflictCarriesTheServersWords()
    {
        var server = new RecordingServer(SeenReply.Json(409, """{"error":{"code":"conflict","message":"You already have the monthly plan."}}"""));
        var failure = await Assert.ThrowsAnyAsync<PlanFailure>(() => Client(server).Checkout(PlanCheckoutKind.Monthly));
        Assert.Equal(new PlanFailure.Conflict("You already have the monthly plan."), failure);
    }
}
