import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// The plan's packs and estimates (18 Nov): decoding with the fields present and absent, the words that use them, and
/// the card and the used-up sheet. Against mock servers only.
@Suite("Plan packs and estimates")
struct PlanPackTests {
    private let utc = TimeZone(identifier: "UTC")!
    private let us = Locale(identifier: "en_US")
    private let now = ISO8601DateFormatter().date(from: "2026-11-18T10:00:00Z")!

    private func decode(_ json: String) throws -> PlanState { try JSONDecoder().decode(PlanState.self, from: Data(json.utf8)) }

    private static let roles = #""roles":{"talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},"thinker":{"format":"claude","model":"claude-sonnet-5-5","effort":"medium"},"report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},"teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}}"#

    private func month(used: Int, resets: String = "2026-12-17T09:30:00Z", pack: PlanState.Pack? = nil, estimates: PlanState.Estimates? = nil) -> PlanState {
        PlanState(status: .active, used: used, resets: resets, pack: pack, estimates: estimates)
    }

    private let typical = PlanState.Estimates(interview: 3, lesson: 2, report: 4, summary: 1)

    // MARK: Decoding

    @Test func aPackAndEstimatesRead() throws {
        let plan = try decode(#"{"status":"active","used":37,"resets":"2026-12-17T09:30:00Z","pack":{"left":62,"until":"2027-01-09T00:00:00Z"},"estimates":{"interview":3,"lesson":2,"report":4,"summary":1},\#(Self.roles)}"#)
        #expect(plan.pack == PlanState.Pack(left: 62, until: "2027-01-09T00:00:00Z"))
        #expect(plan.estimates == typical)
        #expect(plan.roles?.talker.model == "claude-haiku-5-5")
    }

    @Test func withNoPackAndNoEstimatesTheFieldsAreNil() throws {
        let plan = try decode(#"{"status":"active","used":37,"resets":"2026-12-17T09:30:00Z"}"#)
        #expect(plan.pack == nil)
        #expect(plan.estimates == nil)
        #expect(plan.hasMonth)
    }

    @Test func aPackOnlyPersonCanRunSessions() throws {
        let plan = try decode(#"{"status":"none","pack":{"left":40,"until":"2027-01-09T00:00:00Z"},\#(Self.roles)}"#)
        #expect(plan.status == .noPlan)
        #expect(plan.allowsCalls)
        #expect(plan.roles != nil)
        #expect(!plan.hasMonth)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: plan, now: now) == .ready)
    }

    @Test func oneBadFieldCostsOnlyItself() throws {
        let plan = try decode(#"{"status":"active","used":5,"pack":{"left":"lots"},"estimates":{"interview":"3","lesson":2,"report":250,"summary":-4,"extra":9}}"#)
        #expect(plan.percentUsed == 5)
        #expect(plan.pack == nil, "a pack that can't be read is no pack, not a made-up one")
        #expect(plan.estimates?.interview == nil)
        #expect(plan.estimates?.lesson == 2)
        #expect(plan.estimates?.report == 100, "clamped to 0...100")
        #expect(plan.estimates?.summary == 0)
    }

    @Test func theCacheKeepsThePackAndEstimates() throws {
        let file = FileManager.default.temporaryDirectory.appending(path: "plan-\(UUID().uuidString)/plan.json")
        let cache = PlanCache(fileURL: file)
        let seen = month(used: 40, pack: .init(left: 80, until: "2027-01-09T00:00:00Z"), estimates: typical)
        cache.save(seen)
        #expect(PlanCache(fileURL: file).load() == seen)
        // A file written before packs existed still reads.
        try FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
        try Data(#"{"status":"active","used":9,"resets":"2026-12-17T09:30:00Z"}"#.utf8).write(to: file)
        #expect(cache.load()?.percentUsed == 9)
        try? FileManager.default.removeItem(at: file.deletingLastPathComponent())
    }

    // MARK: Nothing left

    @Test func theMonthAndEveryPackUsedUpIsUsedUp() {
        #expect(month(used: 100).isUsedUp(now: now))
        #expect(!month(used: 99).isUsedUp(now: now))
        #expect(!month(used: 100, pack: .init(left: 10, until: "2027-01-09T00:00:00Z")).isUsedUp(now: now), "the pack runs after the month")
        #expect(month(used: 100, pack: .init(left: 0, until: "2027-01-09T00:00:00Z")).isUsedUp(now: now))
        #expect(month(used: 100, pack: .init(left: 50, until: "2026-11-01T00:00:00Z")).isUsedUp(now: now), "an expired pack has nothing")
        #expect(!PlanState.empty.isUsedUp(now: now), "never having a plan is no_plan, not used_up")
    }

    @Test func aFullMonthPastItsResetDayIsAskedAboutNotTrusted() {
        let seen = month(used: 100, resets: "2026-11-10T09:30:00Z")
        #expect(!seen.isUsedUp(now: now))
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: seen, now: now) == .ready)
    }

    @Test func theStartCheckSaysUsedUpOnlyWhenSignedInAndEmpty() {
        let empty = month(used: 100)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: empty, now: now) == .usedUp)
        #expect(PlanStartCheck.evaluate(signedIn: false, plan: empty, now: now) == .signIn)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: .empty, now: now) == .buy)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: PlanState(status: .onHold, used: 10), now: now) == .fixPayment)
        #expect(PlanStartCheck.evaluate(signedIn: true, plan: month(used: 100, pack: .init(left: 5, until: "2027-01-09T00:00:00Z")), now: now) == .ready)
    }

    // MARK: Words under Start

    @Test func startSaysWhatASessionUsuallyUsesAndWhatIsLeft() {
        let plan = month(used: 37, estimates: typical)
        #expect(PlanUse.startNote(.interview, plan: plan, now: now) == "An interview usually uses about 3% of this month. You have 63% left.")
        #expect(PlanUse.startNote(.lesson, plan: plan, now: now) == "A lesson usually uses about 2% of this month. You have 63% left.")
    }

    /// Help's estimate is optional in formats/plan.yaml: a reply without it shows the lesson's, named as a lesson's.
    @Test func helpShowsItsOwnEstimateOrElseTheLessons() throws {
        #expect(PlanUse.startNote(.help, plan: month(used: 37, estimates: typical), now: now) == "A lesson usually uses about 2% of this month. You have 63% left.")
        var withHelp = typical
        withHelp.help = 1
        #expect(PlanUse.startNote(.help, plan: month(used: 37, estimates: withHelp), now: now) == "Help usually uses about 1% of this month. You have 63% left.")
        #expect(PlanUse.startNote(.help, plan: month(used: 37), now: now) == "You have 63% left.")
        let decoded = try JSONDecoder().decode(PlanState.Estimates.self, from: Data(#"{"interview": 3, "lesson": 2, "report": 4, "summary": 1, "help": 1}"#.utf8))
        #expect(decoded == withHelp)
        let older = try JSONDecoder().decode(PlanState.Estimates.self, from: Data(#"{"interview": 3, "lesson": 2, "report": 4, "summary": 1}"#.utf8))
        #expect(older == typical && older.help == nil)
    }

    @Test func withNoMonthItIsThePack() {
        let plan = PlanState(status: .noPlan, pack: .init(left: 40, until: "2027-01-09T00:00:00Z"), estimates: typical)
        #expect(PlanUse.startNote(.interview, plan: plan, now: now) == "An interview usually uses about 3% of your pack. You have 40% of your pack left.")
    }

    @Test func aMonthUsedUpWithAPackDrawsOnThePack() {
        let plan = month(used: 100, pack: .init(left: 55, until: "2027-01-09T00:00:00Z"), estimates: typical)
        #expect(PlanUse.startNote(.interview, plan: plan, now: now) == "An interview usually uses about 3% of your pack. You have 55% of your pack left.")
    }

    @Test func bothSourcesAreNamed() {
        let plan = month(used: 20, pack: .init(left: 70, until: "2027-01-09T00:00:00Z"), estimates: typical)
        #expect(PlanUse.startNote(.interview, plan: plan, now: now) == "An interview usually uses about 3% of this month. You have 80% of the month and 70% of your pack left.")
    }

    @Test func noEstimateMeansNoNumberOfTheirs() {
        let plan = month(used: 37)
        #expect(PlanUse.startNote(.interview, plan: plan, now: now) == "You have 63% left.", "what is left comes from the use, not from an estimate")
        #expect(PlanUse.afterLine(.report, plan: plan, now: now) == nil)
        #expect(PlanUse.startNote(.interview, plan: nil, now: now) == nil)
        #expect(PlanUse.startNote(.interview, plan: month(used: 100), now: now) == nil, "nothing left, nothing to estimate")
        let partial = month(used: 37, estimates: PlanState.Estimates(report: 4))
        #expect(PlanUse.startNote(.interview, plan: partial, now: now) == "You have 63% left.")
    }

    @Test func aUseOfNothingIsLessThanOnePercent() {
        let plan = month(used: 37, estimates: PlanState.Estimates(interview: 0, report: 0))
        #expect(PlanUse.startNote(.interview, plan: plan, now: now) == "An interview usually uses less than 1% of this month. You have 63% left.")
        #expect(PlanUse.afterLine(.report, plan: plan, now: now) == "Uses less than 1% of this month")
    }

    // MARK: Words on the report button

    @Test func theReportButtonSaysFromAndTo() {
        let plan = month(used: 37, estimates: typical)
        #expect(PlanUse.afterLine(.report, plan: plan, now: now) == "Uses about 4% of this month (63% left → 59% left)")
        #expect(PlanUse.afterLine(.summary, plan: plan, now: now) == "Uses about 1% of this month (63% left → 62% left)")
    }

    @Test func theSecondFigureNeverPassesOneHundred() {
        let plan = month(used: 98, estimates: typical)
        #expect(PlanUse.afterLine(.report, plan: plan, now: now) == "Uses about 4% of this month (2% left → 0% left)")
    }

    @Test func fromAPackItCountsWhatIsLeftAndNeverGoesBelowZero() {
        let plan = PlanState(status: .noPlan, pack: .init(left: 3, until: "2027-01-09T00:00:00Z"), estimates: typical)
        #expect(PlanUse.afterLine(.report, plan: plan, now: now) == "Uses about 4% of your pack (3% left → 0% left)")
        let more = PlanState(status: .noPlan, pack: .init(left: 40, until: "2027-01-09T00:00:00Z"), estimates: typical)
        #expect(PlanUse.afterLine(.report, plan: more, now: now) == "Uses about 4% of your pack (40% left → 36% left)")
    }

    @Test func aReportEstimateOnThePlanTakesTheWordsAndAnyOtherIsUntouched() throws {
        let choice = RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high, plan: PlanRoute(format: .claude, role: .report))
        let estimate = ReportCostEstimator.estimate(inputTokens: 10_000, choice: choice)
        #expect(estimate.price == .onPlan)
        #expect(estimate.detail == "Uses your plan", "no estimate from the server: nothing invented")
        let plan = month(used: 37, estimates: typical)
        #expect(estimate.onPlan(plan, learn: false, now: now).detail == "Uses about 4% of this month (63% left → 59% left)")
        #expect(estimate.onPlan(plan, learn: true, now: now).detail == "Uses about 1% of this month (63% left → 62% left)")
        #expect(estimate.onPlan(nil, learn: false, now: now).detail == "Uses your plan")
        let own = ReportCostEstimator.estimate(inputTokens: 10_000, choice: RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high))
        #expect(own.onPlan(plan, learn: false, now: now) == own)
    }

    // MARK: The card

    private let today = ISO8601DateFormatter().date(from: "2026-11-18T12:00:00Z")!

    @Test func theCardSaysTheMonthInPlainWords() {
        let words = PlanCardWords.make(month(used: 37), now: today, timeZone: utc, locale: us)
        #expect(words.title == "Monthly plan")
        #expect(words.status == "Active" && words.statusIsGood)
        #expect(words.line == "Renews Dec 17, 2026")
        #expect(words.bars == [PlanCardWords.Bar(label: "This month", left: "63% left", detail: "resets Dec 17", fraction: 0.63, note: nil, isLow: false)])
        #expect(words.actions == [.manage, .buyPack])
        #expect(words.primary == nil, "nothing to do: no button leads")
        #expect(PlanCardWords.Action.manage.opensBrowser && !PlanCardWords.Action.buyPack.opensBrowser)
    }

    @Test func bothBarsCountWhatIsLeft() {
        let words = PlanCardWords.make(month(used: 37, pack: .init(left: 62, until: "2027-01-09T00:00:00Z")), now: today, timeZone: utc, locale: us)
        #expect(words.bars.first?.fraction == 0.63)
        #expect(words.bars.last == PlanCardWords.Bar(label: "Pack", left: "62% left", detail: "until Jan 9, 2027", fraction: 0.62,
                                                     note: "Used after the month runs out.", isLow: false))
    }

    @Test func aUsedUpMonthSaysWhenItResetsAndOffersAPack() {
        let words = PlanCardWords.make(month(used: 100), now: today, timeZone: utc, locale: us)
        #expect(words.title == "This month is used up", "not \"active\"")
        #expect(words.line == "It resets on Dec 17. A pack carries you until then.")
        #expect(words.actions == [.buyPack] && words.actionBesideTitle)
        #expect(words.bars.first?.left == "0% left" && words.bars.first?.isLow == true)
        let withPack = PlanCardWords.make(month(used: 100, pack: .init(left: 62, until: "2027-01-09T00:00:00Z")), now: today, timeZone: utc, locale: us)
        #expect(withPack.title == "This month is used up")
        #expect(withPack.bars.last?.note == "Your pack carries you until Dec 17.")
        #expect(withPack.actions.isEmpty, "the pack carries on: nothing to buy yet")
    }

    @Test func eachStateReadsInPlainWords() {
        let ending = PlanCardWords.make(PlanState(status: .ending, used: 37, resets: "2026-12-17T09:30:00Z"), now: today, timeZone: utc, locale: us)
        #expect(ending.title == "Monthly plan" && ending.status == "Cancelled" && !ending.statusIsGood)
        #expect(ending.line == "Works until Dec 17, 2026. To keep it, renew under Manage subscription.")
        #expect(ending.actions == [.manage], "the way back: checkout is refused while the month runs")
        #expect(ending.bars.first?.detail == "ends Dec 17")
        let hold = PlanCardWords.make(PlanState(status: .onHold, used: 10, resets: "2026-12-17T09:30:00Z"), now: today, timeZone: utc, locale: us)
        #expect(hold.title == "Your payment didn't go through" && hold.line == "The plan is paused until it's fixed.")
        #expect(hold.isWarning && hold.actions == [.fixPayment] && hold.primary == .fixPayment)
        #expect(hold.bars.isEmpty, "no month is running")
        #expect(!hold.actions.contains(.getMonthly), "a payment to fix, never a second subscription")
        let none = PlanCardWords.make(.empty, now: today, timeZone: utc, locale: us)
        #expect(none.title == "You have no plan yet." && none.showsOffers && none.actions.isEmpty)
        #expect(PlanCardWords.make(nil, now: today, timeZone: utc, locale: us) == none)
    }

    @Test func aPackAloneIsThePack() {
        let words = PlanCardWords.make(PlanState(status: .noPlan, pack: .init(left: 41, until: "2027-06-02T00:00:00Z")), now: today, timeZone: utc, locale: us)
        #expect(words.title == "6-month pack")
        #expect(words.bars == [PlanCardWords.Bar(label: "Pack", left: "41% left", detail: "until Jun 2, 2027", fraction: 0.41, note: nil, isLow: false)])
        #expect(words.actions == [.getMonthly, .buyAnotherPack])
        let spent = PlanCardWords.make(PlanState(status: .noPlan, pack: .init(left: 0, until: "2027-06-02T00:00:00Z")), now: today, timeZone: utc, locale: us)
        #expect(spent.title == "Your pack is used up")
    }

    @Test func todaysLimitSaysWhenItOpensAndThatTheMonthIsUntouched() {
        let words = PlanCardWords.dailyLimit(month(used: 37), now: today, timeZone: TimeZone(identifier: "Asia/Kolkata")!, locale: us)
        #expect(words.title == "You've reached today's limit")
        // The formatter puts a narrow space before AM.
        #expect(words.line?.replacingOccurrences(of: "\u{202F}", with: " ") == "It opens again at 5:30 AM. Your month isn't affected.")
        #expect(words.bars.count == 1 && words.actions.isEmpty)
    }

    @Test func theCardNeverSaysMoneyTokensOrCounts() {
        let plan = month(used: 37, pack: .init(left: 62, until: "2027-01-09T00:00:00Z"), estimates: typical)
        let words = PlanCardWords.make(plan, now: today, timeZone: utc, locale: us)
        let bars = words.bars.map { [$0.label, $0.left, $0.detail ?? "", $0.note ?? ""].joined(separator: " ") }
        let everything = ([words.title, words.status ?? "", words.line ?? ""] + bars).joined(separator: " ").lowercased()
        for word in ["$", "dollar", "token", "session", "credit"] { #expect(!everything.contains(word), "\(word)") }
    }

    // MARK: The glance: the sidebar, its popover, Models' line

    @Test func theGlanceShowsTheMonthAndTurnsLowUnderFifteen() throws {
        let glance = try #require(PlanGlance.make(month(used: 37, pack: .init(left: 80, until: "2027-06-02T00:00:00Z")), now: today, timeZone: utc, locale: us))
        #expect(glance.percentLeft == 63 && !glance.isLow)
        #expect(glance.line == "63% left · resets Dec 17")
        #expect(glance.packLeft == "80% left")
        #expect(glance.modelsLine == "Monthly plan · 63% left this month")
        let low = try #require(PlanGlance.make(month(used: 92), now: today, timeZone: utc, locale: us))
        #expect(low.isLow && low.percentLeft == 8)
        #expect(low.line == "8% left this month · resets Dec 17")
        let empty = try #require(PlanGlance.make(month(used: 100), now: today, timeZone: utc, locale: us))
        #expect(empty.percentLeft == 0 && empty.isLow)
        #expect(PlanGlance.make(.empty, now: today) == nil, "no month, no pack: no meter")
        #expect(PlanGlance.make(nil, now: today) == nil)
    }

    @Test func signedOutModelsNeverSaysAPlanIsThere() {
        #expect(PlanWords.modelsLine(month(used: 37), signedIn: false, checking: false, now: today) == PlanWords.signInTitle)
        #expect(PlanWords.modelsLine(.empty, signedIn: true, checking: false, now: today) == "You have no plan yet")
        #expect(PlanWords.modelsLine(nil, signedIn: true, checking: true, now: today) == "Checking your plan…")
    }

    @Test func theStartLineIsShort() {
        let plan = month(used: 37, estimates: PlanState.Estimates(interview: 3, lesson: 6, report: 4, summary: 1))
        #expect(PlanUse.startLine(.lesson, plan: plan, now: now) == "Runs on your plan · about 6% · 63% left")
        #expect(PlanUse.startLine(.lesson, plan: month(used: 37), now: now) == "Runs on your plan · 63% left")
        #expect(PlanUse.startLine(.lesson, plan: nil, now: now) == "Runs on your plan")
    }

    @Test func aPurchaseIsSeenOnlyWhenItIsNew() {
        let pack = PlanState(status: .noPlan, pack: .init(left: 100, until: "2027-06-02T00:00:00Z"))
        #expect(PlanWords.showsPurchase(.monthly, before: .empty, now: month(used: 0)))
        #expect(!PlanWords.showsPurchase(.monthly, before: month(used: 10), now: month(used: 10)))
        #expect(PlanWords.showsPurchase(.pack, before: .empty, now: pack))
        #expect(!PlanWords.showsPurchase(.pack, before: pack, now: pack))
        #expect(PlanWords.hereLine(month(used: 37), now: today) == "Your monthly plan is here. 63% left this month.")
        #expect(PlanWords.hereLine(.empty, now: today) == nil, "nothing bought: the sheet just closes")
    }

    // MARK: The used-up sheet

    @Test func aMonthUsedUpSaysWhenItResetsAndOffersAPackOrTheOwnKey() {
        let sheet = PlanChoiceSheet.make(.usedUp, plan: month(used: 100), timeZone: utc, locale: us)
        #expect(sheet.title == "This month's plan is used up")
        #expect(sheet.message == "It resets on Dec 17, 2026. Until then, you can buy a pack or use your own key.")
        #expect(sheet.choices == [.buyPack, .useOwnKey])
        #expect(PlanChoiceSheet.label(.buyPack) == "Buy a pack")
        #expect(PlanChoiceSheet.label(.useOwnKey) == "Use my own key")
    }

    @Test func withNoMonthItIsThePacksThatAreUsedUp() {
        let sheet = PlanChoiceSheet.make(.usedUp, plan: PlanState(status: .noPlan), timeZone: utc, locale: us)
        #expect(sheet.title == "Your packs are used up")
        #expect(sheet.choices == [.buyPack, .useOwnKey])
    }

    @Test func oneStateHasOneSetOfWordsEverywhere() {
        let used = month(used: 100)
        #expect(PlanChoiceSheet.make(.usedUp, plan: used).title == PlanWords.usedUpTitle(used))
        #expect(PlanFailure.usedUp.sentences().reason.hasPrefix(PlanWords.monthUsedUpTitle))
        #expect(PlanFailure.usedUp.sentences(packOnly: true).reason.hasPrefix(PlanWords.packsUsedUpTitle))
        #expect(PlanChoiceSheet.make(.noPlan, plan: .empty).title == PlanWords.noPlanTitle)
        #expect(PlanFailure.noPlan.sentences().reason.hasPrefix(PlanWords.noPlanTitle))
        #expect(PlanChoiceSheet.make(.onHold, plan: nil).title == PlanWords.onHoldTitle)
    }

    @Test func aCancelledMonthDoesNotPromiseAReset() {
        let ending = PlanState(status: .ending, used: 100, resets: "2026-12-17T09:30:00Z")
        let sheet = PlanChoiceSheet.make(.usedUp, plan: ending, timeZone: utc, locale: us)
        #expect(sheet.message.hasPrefix("Your monthly plan ends on Dec 17, 2026, so it won't reset."))
    }

    @Test func noResetDateIsNotInvented() {
        let sheet = PlanChoiceSheet.make(.usedUp, plan: PlanState(status: .active, used: 100), timeZone: utc, locale: us)
        #expect(sheet.message == "You can buy a pack or use your own key.")
    }

    @Test func noPlanOffersTheMonthlyPlanAndAPack() {
        let sheet = PlanChoiceSheet.make(.noPlan, plan: .empty)
        #expect(sheet.choices.starts(with: [.getMonthly, .buyPack]))
        #expect(PlanChoiceSheet.label(.getMonthly) == "Get the monthly plan")
    }

    @Test func noPlanWhileOnHoldIsThePaymentNeverASecondSubscription() {
        let sheet = PlanChoiceSheet.make(.noPlan, plan: PlanState(status: .onHold, used: 10))
        #expect(sheet.kind == .onHold)
        #expect(sheet.choices == [.fixPayment, .buyPack, .useOwnKey])
        #expect(!sheet.choices.contains(.getMonthly))
        #expect(PlanChoiceSheet.label(.fixPayment) == "Fix the payment")
    }

    @Test func aRunningSessionSaysItCanFinish() {
        let sheet = PlanChoiceSheet.make(.usedUp, plan: month(used: 100), inSession: true, timeZone: utc, locale: us)
        #expect(sheet.message == "This session can finish. It resets on Dec 17.")
        #expect(sheet.choices == [.buyPack, .useOwnKey])
        #expect(PlanChoiceSheet.label(.useOwnKey, inSession: true) == "Use my own key from the next session")
    }
}

@Suite("Plan checkout kinds")
struct PlanCheckoutKindTests {
    private func client(_ server: RecordingServer) -> PlanClient {
        PlanClient(planBase: server.baseURL, session: "sess-1", clientVersion: "mac/1.2.3", urlSession: server.session())
    }

    @Test func aPackAndTheMonthlyPlanAreAskedForByKind() async throws {
        let server = RecordingServer(reply: .json(200, #"{"page":"https://pay.example/c/1"}"#))
        let plan = client(server)
        _ = try await plan.checkout(.pack)
        #expect(server.requests.last?.path == "/v1/plan/checkout")
        #expect(server.requests.last?.method == "POST")
        #expect(server.requests.last?.json["kind"] as? String == "pack")
        #expect(server.requests.last?.header("content-type") == "application/json")
        _ = try await plan.checkout()
        #expect(server.requests.last?.json["kind"] as? String == "monthly", "the monthly plan is the default")
    }

    @Test func aMonthlyConflictCarriesTheServersWords() async throws {
        let server = RecordingServer(reply: .json(409, #"{"error":{"code":"conflict","message":"You already have the monthly plan."}}"#))
        await #expect(throws: PlanFailure.conflict("You already have the monthly plan.")) { try await client(server).checkout(.monthly) }
    }
}
