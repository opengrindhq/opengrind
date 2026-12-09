import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// The paid plan and Google sign-in. The plan's server is found through `planBase` in the signed pointer; with none,
/// or while signed out, the app offers no plan, except the line in Settings → Models that says to sign in.
extension AppModel {
    // MARK: - Where, and whether

    /// Where the plan's server answers: the signed pointer's `planBase` (`pointerPlanBase`, observed). Nil until the plan exists.
    /// `planBaseOverride` is for tests, and `OPENGRIND_PLAN_BASE` for a debug build trying the plan before the pointer has it.
    var planBase: URL? { planBaseOverride ?? options.debugPlanBase ?? pointerPlanBase }

    /// Whether the app offers a plan at all.
    var offersPlan: Bool { planBase != nil }

    /// Reads the pointer's `planBase` again: at launch, once the catalog is open, and after each sync. Only a change is written, so
    /// nothing redraws for nothing; a plan that has just appeared is asked for at once when someone is signed in.
    func refreshPlanBase() {
        notePlanBase(syncClient?.currentPointer()?.payload.planURL)
    }

    /// Keeps the plan's address when it changed, and asks for the plan at once when one has just appeared and someone is signed in.
    func notePlanBase(_ found: URL?) {
        guard found != pointerPlanBase else { return }
        let wasOffered = offersPlan
        pointerPlanBase = found
        if !wasOffered, offersPlan, account != nil { Task { await refreshPlan() } }
    }

    /// Where model calls for the plan go, and as whom; nil when there is no plan address or nobody is signed in.
    var planAccess: PlanAccess? {
        guard let planBase, account != nil else { return nil }
        return PlanAccess(planBase: planBase, session: planSession, clientVersion: CommunityClient.clientVersion, urlSession: communitySession)
    }

    /// Learn and Interview run on the plan: it is offered, and it was chosen, or nothing was chosen yet and the person's own roles
    /// can't run (`ownKeysCanRun`: the keys they need are stored, or the roles are on a server they run). So someone new lands on the
    /// plan, someone whose own setup works stays on it, and a key pasted for some other provider changes nothing. A choice made in
    /// Settings → Models, or by a fix, always wins, and the undecided side is written down the first time it matters (`settleChoice`):
    /// a session's start, a purchase, a plan seen with something bought. The person's own keys and per-role choices are never touched.
    var usesPlan: Bool { offersPlan && (settings.models.usePlan ?? !ownKeysCanRun) }

    /// Writes down the side an undecided choice stands on now, so a key pasted later doesn't move a session, a report retry or a paid
    /// plan to the person's own keys. Nothing changes once a choice is made, or while the plan isn't offered.
    func settleChoice(onPlan: Bool? = nil) {
        guard offersPlan, settings.models.usePlan == nil else { return }
        settings.models.usePlan = onPlan ?? usesPlan
    }

    // MARK: - The plan's state

    /// What a plan request began under: who it asked as and where, and its place in line. Its reply is kept only while all of that
    /// still holds.
    struct PlanStamp {
        var session: String
        /// The OpenGrind account id the session is for, when its token says (`CommunityClient.Account.accountID`).
        var account: String?
        var base: URL
        var generation: Int
    }

    private func beginPlanRequest(_ access: PlanAccess) -> PlanStamp {
        planGeneration &+= 1
        return PlanStamp(session: access.session, account: access.account, base: access.planBase, generation: planGeneration)
    }

    /// The same account and address as when `stamp` began, whatever has been asked since. The account is the id in the session token,
    /// so the same person signing in again (a new token) is still them; a token whose id can't be read is told apart by the token.
    private func isSameAccount(_ stamp: PlanStamp) -> Bool {
        guard let access = planAccess, access.planBase == stamp.base else { return false }
        if let was = stamp.account, let now = access.account { return was == now }
        return access.session == stamp.session
    }

    /// The same account and address, and no newer plan request: the only reply that may be written to memory and disk.
    private func isNewest(_ stamp: PlanStamp) -> Bool { isSameAccount(stamp) && planGeneration == stamp.generation }

    private func planRequestStarted() {
        planInFlight += 1
        isPlanBusy = true
    }

    private func planRequestEnded() {
        planInFlight = max(0, planInFlight - 1)
        isPlanBusy = planInFlight > 0
    }

    /// Keeps a failed plan request's words and kind, for the card's and the sheet's buttons.
    func notePlanFailure(_ failure: PlanFailure?) {
        planFailure = failure
        planProblem = failure?.line
    }

    /// Asks for the plan's state and keeps it, for Settings and the start check. A failure leaves what was last seen. A reply that
    /// comes back after a sign-out, after another account's sign-in, or after a newer request began is dropped: it would write the
    /// wrong account's plan into memory and onto disk, or an older answer over a newer one.
    func refreshPlan() async {
        guard !planIsSample, let access = planAccess else { return }
        let stamp = beginPlanRequest(access)
        planRequestStarted()
        defer { planRequestEnded() }
        do {
            let state = try await access.client.plan()
            guard isNewest(stamp) else { return }
            plan = state
            notePlanFailure(nil)
            planCache.save(state)
            // Something bought, seen while undecided: this person is on the plan, whatever key they paste later.
            if state.hasMonth || state.pack != nil { settleChoice(onPlan: true) }
        } catch let failure as PlanFailure {
            guard isNewest(stamp) else { return }
            notePlanFailure(failure)
        } catch {
            guard isNewest(stamp) else { return }
            notePlanFailure(.other(status: 0, message: error.localizedDescription))
        }
    }

    /// Opens the checkout page for the monthly plan in the browser. The purchase lands on this account whatever email is typed there.
    func buyPlan() async { await openPlanPage(.getMonthly) { try await $0.checkout(.monthly) } }

    /// Opens the checkout page for a pack, used after the month runs out.
    func buyPack() async { await openPlanPage(.buyPack) { try await $0.checkout(.pack) } }

    /// Opens the payment company's page for this customer: cancel, the card, receipts, a failed payment.
    func managePlan() async { await openPlanPage(.fixPayment) { try await $0.manage() } }

    private func openPlanPage(_ choice: PlanChoiceSheet.Choice, _ page: (PlanClient) async throws -> URL) async {
        guard let access = planAccess, planPageOpening == nil else { return }
        planPageOpening = choice
        planRequestStarted()
        defer {
            planRequestEnded()
            planPageOpening = nil
        }
        do {
            let url = try await page(access.client)
            notePlanFailure(nil)
            openPlanURL(url)
        } catch let failure as PlanFailure {
            notePlanFailure(failure)
            // A plan that is already active, or none to manage, is news: say it and look again.
            if case .conflict = failure { await refreshPlan(); planProblem = failure.line }
            if case .noPlan = failure { await refreshPlan(); planProblem = failure.line }
        } catch {
            notePlanFailure(.other(status: 0, message: error.localizedDescription))
        }
    }

    /// What the plan chose for each role, asked for at the start of a Learn or Interview session or a report written later. Throws a
    /// sentence for a person when there is no plan to use, so nothing starts on a plan that can't answer.
    /// - Parameter forReport: a report or summary, whose words say "write it again", not "start again", and which raises the plan's
    ///   sheet when there is nothing to run on. A session's start doesn't: Setup's blocked card has the same choices.
    func planRolesForSession(forReport: Bool = false) async throws -> PlanRoles {
        guard let access = planAccess else { throw ChatModelFactoryError.planUnavailable }
        let stamp = beginPlanRequest(access)
        planRequestStarted()
        defer { planRequestEnded() }
        let again = forReport ? "then write it again" : "then start again"
        let state: PlanState
        do {
            state = try await access.client.plan()
        } catch let failure as PlanFailure {
            if isNewest(stamp) { notePlanFailure(failure) }
            throw PlanSessionError(failure.line, failure: failure)
        }
        // Another account signed in meanwhile: this one's roles aren't theirs to run on, and nothing of them is kept.
        guard isSameAccount(stamp) else {
            throw PlanSessionError.accountChanged
        }
        // Only the newest answer is kept as what was last seen; this session still runs on the roles it was told.
        if isNewest(stamp) {
            plan = state
            notePlanFailure(nil)
            planCache.save(state)
        }
        if state.hasMonth || state.pack != nil { settleChoice(onPlan: true) }
        if state.isUsedUp() {
            if forReport { showPlanSheet(.usedUp) }
            throw PlanSessionError("\(PlanWords.usedUpTitle(state)). Buy a pack or use your own key, \(again).", failure: .usedUp)
        }
        if state.status == .onHold, !state.allowsCalls {
            if forReport { showPlanSheet(.onHold) }
            throw PlanSessionError("\(PlanWords.onHoldTitle), so the plan can't be used yet. Fix the payment or use your own key, \(again).",
                                   failure: .noPlan)
        }
        guard state.allowsCalls else {
            if forReport { showPlanSheet(.noPlan) }
            throw PlanSessionError("\(PlanWords.noPlanTitle). Get one or use your own key, \(again).", failure: .noPlan)
        }
        guard let roles = state.roles else {
            // The plan is there, but names its models in a form this version can't call.
            if isNewest(stamp) { notePlanFailure(.updateRequired) }
            throw PlanSessionError(PlanFailure.updateRequired.line, failure: .updateRequired)
        }
        return roles
    }

    /// The settings a session runs with: Settings', or with every role from the plan when the plan is chosen. The demo's models are
    /// scripted and never leave the app, so it never runs on the plan, whatever the pointer that came with the app says about one
    /// (`chatReadiness` and `checkKeysAtStart` leave the demo alone the same way). The shared tour's rooms run on the demo's scripted models too.
    func sessionSettings(from base: OpenGrindSettings, forReport: Bool = false) async throws -> OpenGrindSettings {
        guard usesPlan, !options.demo, options.sharedTour == nil else { return base }
        return base.applying(try await planRolesForSession(forReport: forReport))
    }

    /// Whether Learn and Interview could start on the plan from what this Mac last saw: signed in, and a plan last seen active or
    /// ending. Offline and prompt-free: it reads nothing from the network or the Keychain.
    var planStartCheck: PlanStartCheck {
        PlanStartCheck.evaluate(signedIn: account != nil, plan: plan, checking: isPlanBusy, failure: planFailure)
    }

    // MARK: - Plan or own keys

    /// The segmented choice in Settings → Models, and the fixes that switch it. Choosing the plan fills every role from the plan at
    /// each session's start; choosing keys goes back to the person's own per-role choices, which were never changed, with their keys.
    func choosePlan(_ on: Bool) { settings.models.usePlan = on }

    /// Whether the person's own roles could run now, for an interview and for a lesson (whose teacher may be on another provider).
    /// Read from view bodies (through `usesPlan`), so it is kept until the roles, the servers or a key's presence or verdict changes.
    /// Nothing here reads a key or shows a Keychain prompt (`APIKeyController.isKeyStored`).
    var ownKeysCanRun: Bool {
        let accounts = APIKeyAccount.allCases.map { account -> String in
            let controller = keyController(account)
            let rejected = if case .rejected = controller.status { true } else { false }
            return "\(account.rawValue):\(controller.isKeyStored):\(rejected)"
        }
        var hasher = Hasher()
        hasher.combine(settings.models)
        hasher.combine(settings.provider)
        hasher.combine(accounts)
        let key = hasher.finalize()
        if let memo = ownKeysMemo, memo.key == key { return memo.value }
        let value = ownKeyReadiness(speaksWithTeacher: false) == .ready && ownKeyReadiness(speaksWithTeacher: true) == .ready
        ownKeysMemo = (key, value)
        return value
    }

    /// "Use my own key": switches to the keys side. Without a key to run on it shows where one goes: on the start sheet, nowhere,
    /// since its key row appears in place of the plan's, inside the sheet; over a room, which holds Settings, Keys as a sheet; anywhere
    /// else, Settings → Keys.
    func useOwnKey() {
        choosePlan(false)
        guard !ownKeysCanRun else { return }
        // The start sheet stays where it is, whatever is under it: its own key field takes the plan row's place.
        if let setup, !setup.isHelp { return }
        if !canStartSomethingNew {
            requestKeySheet()
        } else {
            showSettings(.keys)
        }
    }

    /// Keys as a sheet, once no other sheet is up.
    func requestKeySheet() {
        if planSheet != nil { keySheetAfterPlanSheet = true } else { isKeySheetPresented = true }
    }

    /// Onboarding's sheet has gone: the plan's sign-in it asked for comes up.
    func onboardingDismissed() {
        guard signInAfterOnboarding else { return }
        signInAfterOnboarding = false
        if account == nil { requestSignIn("to use your plan") } else { signInAgainForPlan() }
    }

    /// The plan sheet has gone: the key sheet it was waiting for comes up.
    func planSheetDismissed() {
        guard keySheetAfterPlanSheet else { return }
        keySheetAfterPlanSheet = false
        isKeySheetPresented = true
    }

    /// Opens the used-up, no-plan or on-hold sheet. `inSession` when a running session met it. A missing plan while the subscription
    /// is on hold is the payment to fix, never a second subscription.
    func showPlanSheet(_ kind: PlanChoiceSheet.Kind, inSession: Bool = false) {
        notePlanFailure(nil)
        planSheet = PlanSheetRequest(kind: PlanChoiceSheet.kind(kind, plan: plan), inSession: inSession)
    }

    /// What a button of that sheet does. A page leaves the sheet up until it has opened, so a refusal is said in it.
    func choose(_ choice: PlanChoiceSheet.Choice) {
        switch choice {
        case .buyPack: Task { await buyPack(); if planProblem == nil { planSheet = nil } }
        case .getMonthly: Task { await buyPlan(); if planProblem == nil { planSheet = nil } }
        case .fixPayment: Task { await managePlan(); if planProblem == nil { planSheet = nil } }
        case .useOwnKey:
            // First, so a key sheet it asks for waits for this one to go.
            useOwnKey()
            planSheet = nil
        }
    }

    /// The sheet for a plan failure met in a room or a report, nil for a failure it doesn't speak to.
    func planSheetKind(for failure: ModelFailure) -> PlanChoiceSheet.Kind? {
        guard ModelFailureText.isPlan(failure) else { return nil }
        switch PlanFailure.read(detail: failure.detail) {
        case .usedUp: return .usedUp
        case .noPlan: return PlanChoiceSheet.kind(.noPlan, plan: plan)
        default: return nil
        }
    }

    /// Signs in again with a login the account holds, the fix for an expired session or an account that is gone. A room's Retry then
    /// goes on with the new session (`PlanSession`).
    func signInAgainForPlan() {
        requestSignIn("to go on with your plan", start: account?.logins.first(where: canSignIn), again: account != nil)
    }

    /// Under Start: what a session of `kind` usually uses of the plan, and what is left. Nil off the plan, for practice, and with
    /// nothing known.
    func planStartNote(kind: SessionKind) -> String? {
        guard usesPlan, planStartCheck == .ready, kind != .practice else { return nil }
        // Said quietly, so nobody wonders whose key a session runs on.
        return PlanUse.startLine(kind == .help ? .help : kind == .learn ? .lesson : .interview, plan: plan)
    }

    /// Beside Start on the keys side, while a plan with use is there to go back to: "Runs on your Claude key".
    func ownKeyStartNote(kind: SessionKind) -> String? {
        guard !usesPlan, offersPlan, account != nil, kind != .practice, plan?.hasUse() == true else { return nil }
        let provider = settings.models[kind == .learn || kind == .help ? .teacher : .talker].provider
        return provider == .anthropic ? "Runs on your Claude key" : "Runs on your \(provider.displayName) key"
    }

    /// The plan as the sidebar and Models show it: only signed in, where the plan is offered, and with a month or a pack.
    var planGlance: PlanGlance? {
        guard offersPlan, account != nil else { return nil }
        return PlanGlance.make(plan)
    }

    // MARK: - Buying

    /// Opens the buy sheet: the two offers to choose from, or straight to paying for `kind` (a tile's Choose, Buy a pack).
    func openPlanBuy(_ kind: PlanCheckoutKind? = nil) {
        guard account != nil else { return requestSignIn("to buy the plan") }
        planBuy = PlanBuyRequest(kind: kind)
    }

    /// Opens the checkout page for `kind` in the browser.
    func openCheckout(_ kind: PlanCheckoutKind) async {
        if kind == .monthly { await buyPlan() } else { await buyPack() }
    }

    /// Who answers a session started now, for the Connecting card's row: the plan, or the speaking role's provider.
    func modelsName(speaksWithTeacher: Bool) -> String {
        usesPlan ? "OpenGrind plan" : settings.models[speaksWithTeacher ? .teacher : .talker].provider.displayName
    }

    /// An estimate for a report or summary, with the plan's own words when it runs on the plan.
    func planned(_ estimate: ReportCostEstimate?, learn: Bool) -> ReportCostEstimate? {
        estimate.map { $0.onPlan(plan, learn: learn) }
    }

    /// A plan session is open: its clients send the signed-in session, so the account can't change under it.
    var isPlanSessionRunning: Bool {
        if samplePlanSessionRunning { return true }
        guard let interview, interview.isLive || interview.isFinishing else { return false }
        return interview.runsOnPlan
    }

    // MARK: - Google

    /// The Google sign-in this build can run: a client id in server.json (or the environment, for development) of Google's shape.
    var googleSignIn: GoogleSignIn? {
        let override = ProcessInfo.processInfo.environment["OPENGRIND_GOOGLE_CLIENT_ID"]
        guard let id = override.flatMap({ $0.isEmpty ? nil : $0 }) ?? ServerFile.googleClientID else { return nil }
        return GoogleSignIn(clientID: id, session: communitySession)
    }

    /// Whether this build can run `login`'s sign-in: GitHub needs its client id, Google one in server.json. With none, its button is
    /// hidden everywhere.
    func canSignIn(_ login: CommunityClient.Login) -> Bool {
        login == .github ? !githubClientID.isEmpty : googleSignIn != nil
    }

    /// Signs in with Google, or adds Google to the account that is signed in. Throws a sentence for a person.
    @discardableResult
    func signInWithGoogle() async throws -> Bool {
        guard let google = googleSignIn else { throw CommunityClient.CommunityError.notConfigured }
        let attempt = google.attempt()
        let callback = try await GoogleWebSignIn.run(url: attempt.url, callbackScheme: google.callbackScheme)
        let code = try google.code(from: callback, for: attempt)
        let idToken = try await google.idToken(code: code, for: attempt)
        let linking = signInAgain ? nil : account
        let signedIn = try await community.exchange(googleIDToken: idToken, linkingTo: linking)
        return completeSignIn(signedIn, linkedTo: linking, again: signInAgain)
    }

    // MARK: - Which account

    /// Takes a finished sign-in, if it is the account the person means. Adding a login joins the signed-in account by construction.
    /// Signing in again must come back as the same account (the id in the session token): another one is held in
    /// `pendingAccountSwitch` and nothing changes, no session, no plan, no queued write, until the person says to switch.
    /// - Returns: false when it was held for that choice.
    @discardableResult
    func completeSignIn(_ new: CommunityClient.Account, linkedTo linking: CommunityClient.Account?, again: Bool) -> Bool {
        if again, let current = account {
            guard let was = current.accountID, let now = new.accountID, was == now else {
                pendingAccountSwitch = new
                return false
            }
            pendingAccountSwitch = nil
            finishSignIn(new, sameAccount: true)
            return true
        }
        pendingAccountSwitch = nil
        finishSignIn(new, sameAccount: linking != nil)
        return true
    }

    /// Whether the held account can be switched to now: not while a session runs on the plan, whose calls send this account's
    /// session. It is ended first.
    var canSwitchAccount: Bool { !isPlanSessionRunning }

    /// The person chose the other account: the old one is signed out first (its session, plan and cache go), then the new one is
    /// signed in, which is when anything queued is sent, as the account they chose. Refused while a plan session runs.
    func switchToPendingAccount() {
        guard let new = pendingAccountSwitch, canSwitchAccount else { return }
        pendingAccountSwitch = nil
        signOut()
        finishSignIn(new)
    }

    /// The person kept the account they had.
    func keepCurrentAccount() { pendingAccountSwitch = nil }
}

/// The buy sheet as asked for: `kind` nil shows the two offers first.
struct PlanBuyRequest: Identifiable, Equatable {
    var kind: PlanCheckoutKind?
    var id: String { kind?.rawValue ?? "choose" }
}

/// The used-up, no-plan or on-hold sheet as asked for.
struct PlanSheetRequest: Identifiable, Equatable {
    var kind: PlanChoiceSheet.Kind
    var inSession = false
    var id: String { "\(kind)-\(inSession)" }
}

/// A plan session that can't start, in the words to show, with the plan's failure behind it when there is one.
struct PlanSessionError: LocalizedError, Equatable {
    let message: String
    var failure: PlanFailure?
    init(_ message: String, failure: PlanFailure? = nil) { self.message = message; self.failure = failure }
    var errorDescription: String? { message }

    /// Another account signed in while the plan was being asked: nothing of the answer is used.
    static let accountChanged = PlanSessionError("You signed in as someone else while the plan was being checked. Start again.")
}
