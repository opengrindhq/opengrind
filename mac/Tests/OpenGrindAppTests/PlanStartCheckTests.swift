import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// "Use my plan" in the start check: offline, with no key and no prompt, from the plan last seen.
@MainActor
@Suite("Plan in the start check", .serialized)
struct PlanInTheStartCheckTests {
    private func app(_ temp: TemporaryDirectory) -> AppModel {
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.planBaseOverride = URL(string: "https://plan.example.invalid")
        return app
    }

    private func signIn(_ app: AppModel) {
        app.account = CommunityClient.Account(session: "s", login: "ada-gh", since: "2026-01-01", canPost: true)
    }

    @Test func withTheSwitchOffTheKeyIsStillWhatIsNeeded() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.choosePlan(false)
        #expect(app.chatReadiness(speaksWithTeacher: false) == .missingKey(.anthropic))
        _ = temp
    }

    @Test func aCachedActivePlanStartsWithNoKey() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        signIn(app)
        app.settings.models.usePlan = true
        app.plan = PlanState(status: .active, used: 12, resets: "2026-12-17T09:30:00Z")
        #expect(app.chatReadiness(speaksWithTeacher: false) == .ready)
        #expect(app.chatReadiness(speaksWithTeacher: true) == .ready)
        #expect(app.sessionReadiness(kind: .interview, mode: .text).isReady)
        app.plan = PlanState(status: .ending, used: 90, resets: "2026-12-17T09:30:00Z")
        #expect(app.chatReadiness(speaksWithTeacher: false) == .ready)
        _ = temp
    }

    @Test func noPlanOffersSignInBuyOrFixingThePayment() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.settings.models.usePlan = true
        #expect(app.chatReadiness(speaksWithTeacher: false) == .planSignIn)
        let item = app.sessionReadiness(kind: .learn, mode: .text).items.first
        #expect(item?.fix == .planSignIn)

        signIn(app)
        #expect(app.chatReadiness(speaksWithTeacher: false) == .planUnknown(checking: false), "signed in and never fetched: nothing to buy on a guess")
        app.plan = .empty
        #expect(app.chatReadiness(speaksWithTeacher: false) == .planBuy)
        #expect(app.sessionReadiness(kind: .interview, mode: .text).items.first?.fix == .planBuy)
        app.plan = PlanState(status: .onHold, used: 10, resets: "2026-12-17T09:30:00Z")
        #expect(app.chatReadiness(speaksWithTeacher: false) == .planFixPayment)
        _ = temp
    }

    @Test func practiceNeverNeedsAnything() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        app.settings.models.usePlan = true
        #expect(app.sessionReadiness(kind: .practice, mode: .voice).isReady)
        _ = temp
    }

    @Test func withNoPlanAddressTheSwitchMeansNothing() {
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.settings.models.usePlan = true
        #expect(!app.offersPlan)
        #expect(!app.usesPlan)
        #expect(app.chatReadiness(speaksWithTeacher: false) == .missingKey(.anthropic), "no plan is offered, so the keys decide")
        _ = temp
    }

    @Test func signingOutForgetsThePlan() {
        let temp = TemporaryDirectory()
        let app = app(temp)
        signIn(app)
        app.plan = PlanState(status: .active, used: 1, resets: "2026-12-17T09:30:00Z")
        app.planCache.save(app.plan!)
        app.signOut()
        #expect(app.plan == nil)
        #expect(app.planCache.load() == nil)
        _ = temp
    }

    @Test func aPlanFailureIsNeverFixedInKeys() {
        let expired = ModelFailure(purpose: .thinker, kind: .keyRejected, providerName: "plan-thinker", model: "m", detail: "HTTP 401 unauthorized: Sign in.")
        let used = ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "m", detail: "HTTP 402 used_up: Used up.")
        let own = ModelFailure(purpose: .talker, kind: .keyRejected, providerName: "anthropic-talker", model: "m", detail: "HTTP 401: bad key")
        #expect(SettingsPane.holdingKey(for: expired) == nil, "signing in again is the plan's own fix (PlanFailureFix)")
        #expect(SettingsPane.holdingKey(for: used) == nil, "use has its own sheet (PlanChoiceTests)")
        #expect(SettingsPane.holdingKey(for: own) == .keys)
    }

    @Test func aPlanSessionsSettingsAreTheSessionsOnly() async throws {
        let temp = TemporaryDirectory()
        let app = app(temp)
        signIn(app)
        app.settings.models.usePlan = true
        let roles = PlanRoles(
            talker: PlanRoleModel(format: .claude, model: "claude-haiku-5-5", effort: nil),
            thinker: PlanRoleModel(format: .chat, model: "deepseek/deepseek-v4.1-flash-1017", effort: "medium"),
            report: PlanRoleModel(format: .claude, model: "claude-opus-5-5", effort: "high"),
            teacher: PlanRoleModel(format: .claude, model: "claude-sonnet-5-5", effort: "low"))
        let session = app.settings.applying(roles)
        #expect(session.runsOnPlan)
        #expect(!app.settings.runsOnPlan, "the person's settings keep their own choices")
        _ = temp
    }
}
