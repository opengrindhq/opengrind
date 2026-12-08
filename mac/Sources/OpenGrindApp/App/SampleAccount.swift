import Foundation
import OpenGrindSession

/// The tours' sample account and plan, for looking at every plan and account screen: `account:<state>` in a tour file of our own.
/// Held in memory only: nothing is saved to the Keychain or the plan's cache, and nothing asks the plan's server (`planIsSample`).
/// The data is invented and only ever shown in a tour's pictures.
@MainActor
enum SampleAccount {
    static let account = CommunityClient.Account(
        session: "sample-session", login: "priyash", since: "2026-01-01", canPost: true, logins: [.github], githubName: "priyash")

    /// Every state, in the order of the screens they picture: the welcome sheet (`welcome`, `welcome-key`), the sign-in sheet
    /// (`sign-in`, `sign-in-code`, `sign-in-done`), Account (`signed-out`, `no-plan`), the buy sheet (`buy`, `buy-paying`,
    /// `buy-done`), Account on the plan (`plan`) and its other states (`checking`, `ending`, `on-hold`, `used-up-pack`, `used-up`,
    /// `pack-only`, `daily-limit`, `couldnt-check`), the sidebar's popover (`popover`, `popover-low`), Models and Keys (`models`,
    /// `models-own`, `keys`, `keys-plan`), the start sheet (`start`, `start-key`, `start-signed-out`, `start-used-up`), the run-out
    /// sheet (`run-out`), Sign out (`sign-out`, `sign-out-busy`) and a sign-in that belongs to another account (`link-conflict`).
    static let states = [
        "welcome", "welcome-key", "sign-in", "sign-in-code", "sign-in-done", "signed-out", "no-plan", "buy", "buy-paying", "buy-done",
        "plan", "checking", "ending", "on-hold", "used-up-pack", "used-up", "pack-only", "daily-limit", "couldnt-check", "popover",
        "popover-low", "models", "models-own", "keys", "keys-plan", "start", "start-key", "start-signed-out", "start-used-up",
        "run-out", "sign-out", "sign-out-busy", "link-conflict",
    ]

    /// Where each state's screen is.
    private enum Place { case account, home, settings(SettingsPane), welcome, start }

    /// The stage a sheet opens on, taken once by the sheet (`takeStage`).
    private static var sheetStage: String?
    /// The choice of plan or own keys as it was before the first sample, put back by `clear`.
    private static var keptChoice: Bool??
    /// Stand-in keys kept in memory for `start-key`, removed again before the next stop.
    private static var standInKeys: [APIKeyAccount] = []

    static func show(_ state: String, _ app: AppModel) -> Bool {
        guard states.contains(state) else { return false }
        let resets = "2027-01-08T05:30:00Z"
        let until = "2027-06-02T00:00:00Z"
        let estimates = PlanState.Estimates(interview: 6, lesson: 6, report: 1, summary: 1, help: 2)
        let onPlan = PlanState(status: .active, used: 37, resets: resets, pack: .init(left: 80, until: until), estimates: estimates)
        let usedUp = PlanState(status: .active, used: 100, resets: resets, estimates: estimates)
        var signedIn = true
        var plan: PlanState? = onPlan
        var failure: PlanFailure?
        var usePlan: Bool? = keptChoice ?? app.settings.models.usePlan
        var place = Place.account
        switch state {
        case "welcome", "welcome-key":
            signedIn = false
            plan = nil
            usePlan = state == "welcome" ? true : false
            place = .welcome
        case "sign-in", "signed-out":
            signedIn = false
            plan = nil
        case "sign-in-code":
            signedIn = false
            plan = nil
            sheetStage = "code"
        case "sign-in-done": sheetStage = "welcome"
        case "no-plan", "buy": plan = PlanState(status: .noPlan)
        case "buy-paying":
            plan = PlanState(status: .noPlan)
            sheetStage = "paying"
        case "buy-done":
            plan = PlanState(status: .active, used: 0, resets: resets)
            sheetStage = "done"
        case "checking": plan = nil
        case "ending": plan = PlanState(status: .ending, used: 37, resets: resets)
        case "on-hold": plan = PlanState(status: .onHold, used: 37, resets: resets)
        case "used-up-pack": plan = PlanState(status: .active, used: 100, resets: resets, pack: .init(left: 62, until: until))
        case "used-up", "run-out": plan = usedUp
        case "pack-only": plan = PlanState(status: .noPlan, pack: .init(left: 41, until: until))
        case "daily-limit": failure = .dailyLimit
        case "couldnt-check":
            plan = nil
            failure = .offline("Check your connection.")
        case "popover": place = .home
        case "popover-low":
            plan = PlanState(status: .active, used: 92, resets: resets)
            place = .home
        case "models": usePlan = true; place = .settings(.models)
        case "models-own": usePlan = false; place = .settings(.models)
        case "keys":
            signedIn = false
            plan = nil
            usePlan = true
            place = .settings(.keys)
        case "keys-plan": usePlan = true; place = .settings(.keys)
        case "start": usePlan = true; place = .start
        case "start-key": usePlan = false; place = .start
        case "start-signed-out":
            signedIn = false
            plan = nil
            usePlan = nil
            place = .start
        case "start-used-up": plan = usedUp; usePlan = true; place = .start
        default: break
        }
        if keptChoice == nil { keptChoice = .some(app.settings.models.usePlan) }
        app.planIsSample = true
        if !app.offersPlan { app.planBaseOverride = URL(string: "https://plan.sample.invalid") }
        app.account = signedIn ? account : nil
        app.plan = plan
        app.notePlanFailure(failure)
        if app.settings.models.usePlan != usePlan { app.settings.models.usePlan = usePlan }
        app.samplePlanSessionRunning = state == "sign-out-busy"
        if state == "start-key" { storeStandInKeys(app) }
        app.isAccountPopoverPresented = false
        switch place {
        case .account: app.showSettings(.account)
        case .settings(let pane): app.showSettings(pane)
        case .home:
            app.go(.home)
            app.isAccountPopoverPresented = true
        case .welcome:
            app.go(.home)
            app.isOnboardingPresented = true
        case .start:
            app.go(.explore)
            app.openQuestion("two-sum")
            app.startSession(on: "two-sum", kind: .interview)
            guard app.setup != nil else { return false }
        }
        // The sheets and alerts, over the screen.
        switch state {
        case "sign-in", "sign-in-code", "sign-in-done": app.isSignInPresented = true
        case "buy", "buy-paying", "buy-done": app.planBuy = PlanBuyRequest(kind: nil)
        case "run-out": app.showPlanSheet(.usedUp, inSession: true)
        case "sign-out": app.isSignOutConfirmPresented = true
        case "link-conflict": app.linkConflict = .google
        default: break
        }
        return true
    }

    /// After a stop: its sheets and alerts down and its stand-in keys gone, so the next stop opens as it asks.
    static func dismiss(_ app: AppModel) async {
        guard app.planIsSample else { return }
        let wasUp = app.isSignInPresented || app.planBuy != nil || app.planSheet != nil || app.isSignOutConfirmPresented
            || app.linkConflict != nil || app.isAccountPopoverPresented
        app.isSignInPresented = false
        app.planBuy = nil
        app.planSheet = nil
        app.isSignOutConfirmPresented = false
        app.linkConflict = nil
        app.isAccountPopoverPresented = false
        app.samplePlanSessionRunning = false
        sheetStage = nil
        for key in standInKeys {
            try? app.keys.deleteKey(for: key)
            app.keyController(key).refresh()
        }
        standInKeys = []
        // A sheet that is still going would keep the next one, with the same id, from coming up.
        if wasUp { try? await Task.sleep(for: .milliseconds(1500)) }
    }

    /// Takes the sample away again before any other stop.
    static func clear(_ app: AppModel) {
        guard app.planIsSample else { return }
        app.isAccountPopoverPresented = false
        app.account = nil
        app.plan = nil
        app.notePlanFailure(nil)
        app.planBaseOverride = nil
        app.planIsSample = false
        if let kept = keptChoice { app.settings.models.usePlan = kept }
        keptChoice = nil
    }

    /// The stage this stop's sheet opens on, taken once: the sign-in sheet's `code` or `welcome`, the buy sheet's `paying` or `done`.
    static func takeStage(_ app: AppModel) -> String? {
        guard app.planIsSample, let wanted = sheetStage else { return nil }
        sheetStage = nil
        return wanted
    }

    /// GitHub's code as the sign-in sheet shows it while it waits.
    static let deviceCode: CommunityClient.DeviceCode? = {
        let json = #"{"device_code":"sample","user_code":"WDJB-MJHT","verification_uri":"https://sample.invalid/device","expires_in":900,"interval":5}"#
        return try? JSONDecoder().decode(CommunityClient.DeviceCode.self, from: Data(json.utf8))
    }()

    /// Every role's key as a person would have them, in the tour's own memory: the start sheet runs on them. Nothing checks them.
    private static func storeStandInKeys(_ app: AppModel) {
        for account in Set(ModelRole.allCases.compactMap { app.settings.models[$0].provider.keyAccount }) where !app.keyController(account).isKeyStored {
            guard (try? app.keys.setKey("tour-stand-in", for: account)) != nil else { continue }
            app.keyController(account).refresh()
            standInKeys.append(account)
        }
    }
}
