import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The app's side of the plan's gaps closed on 18 Nov: the default choice, the plan offered wherever a key is asked, "Use my own
/// key" landing where the key goes, plan sessions that stay on the plan, and the fixes each failure offers. Against stand-ins only.
@MainActor
@Suite("Plan gaps in the app", .serialized)
struct PlanGapsAppTests {
    private func app(_ temp: TemporaryDirectory, offered: Bool = true, signedIn: Bool = true) -> AppModel {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        if offered { app.planBaseOverride = URL(string: "https://plan.example.invalid") }
        if signedIn { app.account = CommunityClient.Account(session: "s", login: "ada-gh", since: "2026-01-01", canPost: true) }
        return app
    }

    private func storeKey(_ app: AppModel, _ account: APIKeyAccount = .anthropic) throws {
        try app.keys.setKey("sk-test-\(account.rawValue)", for: account)
        app.keyController(account).refresh()
    }

    // MARK: The default

    @Test func someoneNewWithNoKeyLandsOnThePlan() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        #expect(app.settings.models.usePlan == nil)
        #expect(app.usesPlan)
        _ = temp
    }

    @Test func someoneWhoseOwnKeysCanRunStaysOnKeys() throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        try storeKey(app, .anthropic)
        #expect(!app.usesPlan, "the default roles are Claude's, and the Claude key is there")
        _ = temp
    }

    @Test func aKeyForSomeOtherProviderChangesNothing() throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        try storeKey(app, .gemini)
        #expect(app.usesPlan, "a Gemini key can't run Claude roles")
        _ = temp
    }

    @Test func aPaidPlanStaysThePlanWhenAKeyIsPastedLater() async throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        let server = GatedPlanServer { _, _ in (PlanStaleReplyTests.plan(used: 10), nil) }
        app.planBaseOverride = server.base
        app.communitySession = server.session()
        await app.refreshPlan()
        #expect(app.settings.models.usePlan == true, "a plan seen with something bought is written down")
        try storeKey(app, .anthropic)
        #expect(app.usesPlan, "the pasted key doesn't move a paying person off the plan")
        _ = temp
    }

    @Test func theUndecidedSideIsWrittenDownAtASessionsStart() async throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        try storeKey(app, .anthropic)
        app.settleChoice()
        #expect(app.settings.models.usePlan == false)
        let other = self.app(TemporaryDirectory())
        other.settleChoice()
        #expect(other.settings.models.usePlan == true)
        other.choosePlan(false)
        other.settleChoice()
        #expect(other.settings.models.usePlan == false, "a choice made is never overwritten")
        _ = temp
    }

    @Test func rolesOnAServerYouRunNeedNoPlan() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        for role in ModelRole.allCases { app.settings.models[role] = RoleModel(provider: .ollama, model: "llama-x", effort: .low) }
        #expect(!app.usesPlan)
        _ = temp
    }

    @Test func anExplicitChoiceAlwaysWins() throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(false)
        #expect(!app.usesPlan, "keys chosen, though there is no key")
        try storeKey(app)
        app.choosePlan(true)
        #expect(app.usesPlan, "the plan chosen, though there is a key")
        _ = temp
    }

    @Test func withNoPlanOfferedNothingIsOnThePlan() {
        let temp = TemporaryDirectory()
        let app = app(temp, offered: false)
        #expect(!app.usesPlan)
        app.choosePlan(true)
        #expect(!app.usesPlan)
        _ = temp
    }

    @Test func theDebugAddressIsHttpsOnlyAndNeverInARelease() {
        let env = ["OPENGRIND_PLAN_BASE": "https://plan.test.example"]
        #expect(LaunchOptions.debugPlanBase(env, debugBuild: true) == URL(string: "https://plan.test.example"))
        #expect(LaunchOptions.debugPlanBase(env, debugBuild: false) == nil)
        #expect(LaunchOptions.debugPlanBase(["OPENGRIND_PLAN_BASE": "http://plan.test.example"], debugBuild: true) == nil)
        #expect(LaunchOptions.debugPlanBase([:], debugBuild: true) == nil)
    }

    // MARK: Wherever a key is asked

    @Test func setupsKeyRowOffersThePlanWhenItIsOffered() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(false)
        let item = try? #require(app.sessionReadiness(kind: .interview, mode: .text).item("chatKey"))
        #expect(item?.title == "Add a key or use the plan")
        #expect(item?.reason.contains("OpenGrind plan") == true)
        #expect(SetupModel.waitingLine(app.sessionReadiness(kind: .interview, mode: .text), downloading: false)
                == "Add a key or use the plan to start.")
        let plain = self.app(TemporaryDirectory(), offered: false)
        #expect(plain.sessionReadiness(kind: .interview, mode: .text).item("chatKey")?.title == "Add your Claude API key")
        _ = temp
    }

    @Test func choosingThePlanInTheKeyRowTurnsItIntoThePlansRow() {
        let temp = TemporaryDirectory()
        let app = app(temp, signedIn: false)
        app.choosePlan(false)
        #expect(app.sessionReadiness(kind: .learn, mode: .text).item("chatKey") != nil)
        app.choosePlan(true)
        let readiness = app.sessionReadiness(kind: .learn, mode: .text)
        #expect(readiness.item("chatKey") == nil)
        #expect(readiness.item("plan")?.fix == .planSignIn)
        _ = temp
    }

    @Test func aUsedUpRowSaysTheSameWordsAsTheSheet() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.plan = PlanState(status: .active, used: 100, resets: "2099-12-17T09:30:00Z")
        let item = app.sessionReadiness(kind: .interview, mode: .text).item("plan")
        #expect(item?.fix == .planUsedUp)
        #expect(item?.title == PlanChoiceSheet.make(.usedUp, plan: app.plan).title)
        _ = temp
    }

    // MARK: Use my own key

    @Test func onTheStartSheetUseMyOwnKeyStaysWhereTheKeyRowAppears() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.settingsPane = .models
        let entry = CatalogEntry(id: "two-sum", title: "Two Sum", difficulty: .easy, topics: [])
        app.replaceSetup(with: SetupModel(app: app, entry: entry, isRandom: false, kind: .interview))
        let section = app.section
        app.useOwnKey()
        #expect(!app.usesPlan)
        #expect(app.section == section && app.setup != nil, "not thrown to Settings → Keys")
        #expect(!app.isKeySheetPresented)
        _ = temp
    }

    @Test func theKeySheetWaitsForThePlanSheetToGo() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.showPlanSheet(.usedUp)
        app.requestKeySheet()
        #expect(!app.isKeySheetPresented, "two sheets can't be up at once")
        app.planSheet = nil
        app.planSheetDismissed()
        #expect(app.isKeySheetPresented)
        _ = temp
    }

    @Test func ownKeysCountLearnsTeacherToo() throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        try storeKey(app)
        #expect(app.ownKeysCanRun)
        app.settings.models.teacher = RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .low)
        #expect(!app.ownKeysCanRun, "a lesson's teacher needs its own key")
        _ = temp
    }

    @Test func signingOutTakesThePlansSheetWithIt() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.showPlanSheet(.noPlan)
        app.signOut()
        #expect(app.planSheet == nil)
        #expect(app.planFailure == nil)
        _ = temp
    }

    @Test func aMissingPlanWhileOnHoldOpensThePaymentSheet() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.plan = PlanState(status: .onHold, used: 10)
        app.showPlanSheet(.noPlan)
        #expect(app.planSheet?.kind == .onHold)
        let failure = ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "m", detail: "HTTP 402 no_plan: None.")
        #expect(app.planSheetKind(for: failure) == .onHold)
        _ = temp
    }

    // MARK: Fixes

    @Test func eachPlanFailureHasItsOneFix() {
        #expect(PlanFailureFix.fix(for: .unauthorized) == .signInAgain)
        #expect(PlanFailureFix.fix(for: .usedUp) == .options(.usedUp))
        #expect(PlanFailureFix.fix(for: .noPlan) == .options(.noPlan))
        #expect(PlanFailureFix.fix(for: .updateRequired) == .update)
        #expect(PlanFailureFix.fix(for: .forbidden) == .ownKey)
        #expect(PlanFailureFix.fix(for: .dailyLimit) == .ownKey)
        #expect(PlanFailureFix.fix(for: .rateLimited) == nil, "Retry in a moment is the way on")
        #expect(PlanFailureFix.fix(for: .unavailable) == nil)
        #expect(PlanFailureFix.fix(for: .offline("x")) == nil)
    }

    @Test func aPlanSessionsRoomKnowsItIsOnThePlanSoItHasNoSwitcher() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text)
        let roles = PlanRoles(
            talker: PlanRoleModel(format: .claude, model: "claude-haiku-5-5", effort: nil),
            thinker: PlanRoleModel(format: .chat, model: "deepseek/deepseek-v4.1-flash-1017", effort: "medium"),
            report: PlanRoleModel(format: .claude, model: "claude-opus-5-5", effort: "high"),
            teacher: PlanRoleModel(format: .claude, model: "claude-sonnet-5-5", effort: "low"))
        for (settings, onPlan) in [(OpenGrindSettings().applying(roles), true), (OpenGrindSettings(), false)] {
            let session = InterviewSession(
                setup: setup, settings: settings,
                services: SessionServices(models: .provided(DemoInterview.models(for: dossier, language: .python)), store: store,
                                          baseEngineSettings: DemoInterview.engineSettings))
            // The room is told Settings' own settings, as the app tells it; what ran is the session's.
            let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true, store: store)
            room.codeReadTimeout = hangLimit
            #expect(room.runsOnPlan == onPlan)
            room.close()
        }
        _ = temp
    }
}
