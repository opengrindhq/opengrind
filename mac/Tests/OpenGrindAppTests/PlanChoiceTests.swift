import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The plan-or-own-keys choice in Settings → Models and the sheet for a plan with nothing left (18 Nov). Against a
/// mock plan server; nothing here has met the real one.
@MainActor
@Suite("Plan or own keys", .serialized)
struct PlanChoiceTests {
    private func app(_ temp: TemporaryDirectory, server: GatedPlanServer? = nil) -> AppModel {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.planBaseOverride = server?.base ?? URL(string: "https://plan.example.invalid")
        if let server { app.communitySession = server.session() }
        app.account = CommunityClient.Account(session: "s", login: "ada-gh", since: "2026-01-01", canPost: true)
        return app
    }

    nonisolated private static func body(used: Int, pack: String? = nil, estimates: String? = nil) -> String {
        let roles = #""roles":{"talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},"thinker":{"format":"chat","model":"deepseek/deepseek-v4.1-flash-1017","effort":"medium"},"report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},"teacher":{"format":"gemini","model":"gemini-3.8-flash","effort":"low"}}"#
        return #"{"status":"active","used":\#(used),"resets":"2026-12-17T09:30:00Z",\#(pack.map { #""pack":\#($0),"# } ?? "")\#(estimates.map { #""estimates":\#($0),"# } ?? "")\#(roles)}"#
    }

    // MARK: The segmented choice

    @Test func choosingThePlanAndGoingBackLosesNoOwnChoice() async throws {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.body(used: 10), nil) }
        let app = app(temp, server: server)
        app.settings.models.talker = RoleModel(provider: .openai, model: "my-own-talker", effort: .medium)
        app.settings.models.thinker = RoleModel(provider: .gemini, model: "my-own-thinker", effort: .low)
        let own = app.settings.models

        app.choosePlan(true)
        #expect(app.usesPlan)
        let session = try await app.sessionSettings(from: app.settings)
        #expect(session.models.talker.plan == PlanRoute(format: .claude, role: .talker), "every role comes from the plan")
        #expect(session.models.thinker.model == "deepseek/deepseek-v4.1-flash-1017")
        #expect(session.models.teacher.provider == .gemini)
        #expect(app.settings.models.talker == own.talker, "the person's own settings are never rewritten")
        #expect(app.settings.models.thinker == own.thinker)

        app.choosePlan(false)
        #expect(!app.usesPlan)
        #expect(app.settings.models == own.with(usePlan: false), "back to the own per-role choices, as they were")
        let back = try await app.sessionSettings(from: app.settings)
        #expect(back.models.talker == own.talker)
        #expect(!back.runsOnPlan)
        _ = temp
    }

    @Test func theChoiceIsKeptInTheSettingsFile() {
        let temp = TemporaryDirectory()
        let first = app(temp)
        first.choosePlan(true)
        #expect(first.settings.models.usePlan == true)
        let again = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        #expect(again.settings.models.usePlan == true, "saved with the other settings")
        _ = temp
    }

    @Test func withNoPlanOfferedTheChoiceMeansNothing() {
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.choosePlan(true)
        #expect(!app.usesPlan)
        _ = temp
    }

    @Test func useMyOwnKeySwitchesToKeysAndOpensTheKeysSideOnlyWithNoKeyToRunOn() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(true)
        app.settingsPane = .models
        app.useOwnKey()
        #expect(!app.usesPlan)
        #expect(app.settingsPane == .keys, "no key yet: the person is taken to where one is pasted")

        // Roles on a server of the person's own need no key: nothing to open.
        for role in ModelRole.allCases { app.settings.models[role] = RoleModel(provider: .ollama, model: "llama-x", effort: .low) }
        app.choosePlan(true)
        app.settingsPane = .models
        app.useOwnKey()
        #expect(!app.usesPlan)
        #expect(app.settingsPane == .models, "the own roles can already run: just the switch")
        _ = temp
    }

    // MARK: The sheet's choices

    @Test func theSheetsChoicesDoWhatTheyAreCalled() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(true)
        app.showPlanSheet(.usedUp)
        #expect(app.planSheet?.kind == .usedUp)
        app.choose(.useOwnKey)
        #expect(app.planSheet == nil, "the sheet goes")
        #expect(!app.usesPlan)
        _ = temp
    }

    @Test func aFailureOfUseOpensTheSheetAndASignInFailureDoesNot() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        func failure(_ detail: String) -> ModelFailure {
            ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "m", detail: detail)
        }
        #expect(app.planSheetKind(for: failure("HTTP 402 used_up: Used up.")) == .usedUp)
        #expect(app.planSheetKind(for: failure("HTTP 402 no_plan: None.")) == .noPlan)
        #expect(app.planSheetKind(for: failure("HTTP 401 unauthorized: Sign in.")) == nil)
        #expect(app.planSheetKind(for: failure("HTTP 429 daily_limit: Tomorrow.")) == nil)
        let own = ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "anthropic-talker", model: "m", detail: "HTTP 402 used_up: x")
        #expect(app.planSheetKind(for: own) == nil, "a call on the person's own key never meets the plan's sheet")
        _ = temp
    }

    @Test func aFailureOfUseIsNeverFixedInAnAccountOrKeysPane() {
        let used = ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "m", detail: "HTTP 402 used_up: Used up.")
        let none = ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "m", detail: "HTTP 402 no_plan: None.")
        let expired = ModelFailure(purpose: .thinker, kind: .keyRejected, providerName: "plan-thinker", model: "m", detail: "HTTP 401 unauthorized: Sign in.")
        #expect(SettingsPane.holdingKey(for: used) == nil, "its own sheet has the choices")
        #expect(SettingsPane.holdingKey(for: none) == nil)
        #expect(SettingsPane.holdingKey(for: expired) == nil, "signing in again is the plan's own fix (PlanFailureFix)")
    }

    // MARK: The start check

    @Test func aPlanUsedUpIsSaidByTheStartCheckWithItsSheetsRow() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(true)
        app.plan = PlanState(status: .active, used: 100, resets: "2026-12-17T09:30:00Z")
        #expect(app.chatReadiness(speaksWithTeacher: false) == .planUsedUp)
        #expect(app.sessionReadiness(kind: .interview, mode: .text).items.first?.fix == .planUsedUp)
        #expect(!app.sessionReadiness(kind: .interview, mode: .text).isReady)
        app.plan = PlanState(status: .active, used: 100, resets: "2026-12-17T09:30:00Z", pack: .init(left: 30, until: "2027-01-09T00:00:00Z"))
        #expect(app.chatReadiness(speaksWithTeacher: false) == .ready, "a pack carries on after the month")
        app.plan = PlanState(status: .noPlan, pack: .init(left: 30, until: "2027-01-09T00:00:00Z"))
        #expect(app.chatReadiness(speaksWithTeacher: false) == .ready, "a pack alone is enough")
        _ = temp
    }

    @Test func aReportOnAUsedUpPlanRaisesTheSheetAndSaysWhy() async {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (Self.body(used: 100), nil) }
        let app = app(temp, server: server)
        app.choosePlan(true)
        do {
            _ = try await app.sessionSettings(from: app.settings, forReport: true)
            Issue.record("a used-up plan must not write a report")
        } catch let error as PlanSessionError {
            #expect(error.message.contains("used up"))
        } catch {
            Issue.record("\(error)")
        }
        #expect(app.planSheet?.kind == .usedUp)
        _ = temp
    }

    @Test func aReportWithNoPlanRaisesTheNoPlanSheet() async {
        let temp = TemporaryDirectory()
        let server = GatedPlanServer { _, _ in (#"{"status":"none"}"#, nil) }
        let app = app(temp, server: server)
        app.choosePlan(true)
        await #expect(throws: PlanSessionError.self) { try await app.sessionSettings(from: app.settings, forReport: true) }
        #expect(app.planSheet?.kind == .noPlan)
        _ = temp
    }

    @Test func aPackAloneStartsASession() async throws {
        let temp = TemporaryDirectory()
        let body = Self.body(used: 0).replacingOccurrences(of: #""status":"active""#, with: #""status":"none","pack":{"left":40,"until":"2027-01-09T00:00:00Z"}"#)
        let server = GatedPlanServer { _, _ in (body, nil) }
        let app = app(temp, server: server)
        app.choosePlan(true)
        let session = try await app.sessionSettings(from: app.settings)
        #expect(session.runsOnPlan)
        #expect(app.planSheet == nil)
        _ = temp
    }

    // MARK: Signed out, nothing says a plan is there

    @Test func signedOutNoScreenSaysYouAreOnAPlan() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(true)
        app.plan = PlanState(status: .active, used: 37, resets: "2099-12-17T09:30:00Z")
        #expect(app.planGlance != nil)
        app.signOut()
        #expect(app.usesPlan, "the choice stays")
        #expect(app.planGlance == nil, "no meter in the sidebar")
        #expect(app.planStartNote(kind: .learn) == nil)
        #expect(PlanWords.modelsLine(app.plan, signedIn: app.account != nil, checking: false) == PlanWords.signInTitle)
        _ = temp
    }

    // MARK: Under Start, and on the report button

    @Test func theStartNoteIsFromTheEstimatesAndNeverInvented() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(true)
        app.plan = PlanState(status: .active, used: 37, resets: "2026-12-17T09:30:00Z", estimates: .init(interview: 3, lesson: 2, report: 4, summary: 1))
        #expect(app.planStartNote(kind: .interview) == "Runs on your plan · about 3% · 63% left")
        #expect(app.planStartNote(kind: .learn) == "Runs on your plan · about 2% · 63% left")
        #expect(app.planStartNote(kind: .practice) == nil)
        app.plan = PlanState(status: .active, used: 37, resets: "2026-12-17T09:30:00Z")
        #expect(app.planStartNote(kind: .interview) == "Runs on your plan · 63% left")
        app.choosePlan(false)
        #expect(app.planStartNote(kind: .interview) == nil, "on the person's own keys the plan says nothing")
        #expect(app.ownKeyStartNote(kind: .learn) == "Runs on your Claude key", "a plan with use is there to go back to")
        app.plan = PlanState(status: .noPlan)
        #expect(app.ownKeyStartNote(kind: .learn) == nil, "nothing to go back to: nothing said")
        _ = temp
    }

    @Test func aReportOnThePlanSaysItsUseAndAnOwnKeyReportSaysItsPrice() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.plan = PlanState(status: .active, used: 37, resets: "2026-12-17T09:30:00Z", estimates: .init(report: 4, summary: 1))
        let onPlan = ReportCostEstimator.estimate(
            inputTokens: 9_000, choice: RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high, plan: PlanRoute(format: .claude, role: .report)))
        #expect(app.planned(onPlan, learn: false)?.detail == "Uses about 4% of this month (63% left → 59% left)")
        #expect(app.planned(onPlan, learn: true)?.detail == "Uses about 1% of this month (63% left → 62% left)")
        #expect(app.planned(nil, learn: false) == nil)
        app.plan = PlanState(status: .active, used: 37, resets: "2026-12-17T09:30:00Z")
        #expect(app.planned(onPlan, learn: false)?.detail == "Uses your plan", "no estimate, no number")
        let own = ReportCostEstimator.estimate(inputTokens: 9_000, choice: RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high))
        #expect(app.planned(own, learn: false) == own)
        _ = temp
    }
}

private extension ModelSettings {
    func with(usePlan: Bool?) -> ModelSettings {
        var copy = self
        copy.usePlan = usePlan
        return copy
    }
}
