import AppKit
import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Where the downloaded catalog stands. Whatever it says, every page reads the copy on this Mac.
enum CatalogSyncState: Equatable {
    /// Not checked yet this launch.
    case idle
    case syncing
    case upToDate(Date)
    /// The server couldn't be reached.
    case offline
    /// The server answered, but its update couldn't be used: a pointer that didn't verify, a file that was missing or damaged, an
    /// apply that failed. The words say which, for the footer's tooltip.
    case failed(String)

    /// What a sync's outcome leaves, and whether the server answered at all.
    static func after(_ outcome: SyncOutcome, at now: Date) -> (state: CatalogSyncState, reached: Bool) {
        switch outcome {
        case .offline: (.offline, false)
        case .unusable: (.failed("The update couldn't be verified"), true)
        case .upToDate, .updated, .rebuilt: (.upToDate(now), true)
        case .retryLater(let why), .applyFailed(_, let why): (.failed(why), true)
        }
    }

    /// Whether coming back to the app should check again: an hour after a check that worked (the server publishes hourly), ten
    /// minutes after one that didn't. Never while one runs, and never before the launch's own check.
    static func isDue(_ state: CatalogSyncState, lastAttempt: Date?, now: Date) -> Bool {
        switch state {
        case .upToDate(let checked): now.timeIntervalSince(checked) >= 3600
        case .offline, .failed: lastAttempt.map { now.timeIntervalSince($0) >= 600 } ?? true
        case .idle, .syncing: false
        }
    }

    /// The sidebar footer's words. `checks` is false for a launch that never syncs (the demo, a tour, a launch on the bundled
    /// catalog after two that stopped early).
    func footerText(checks: Bool) -> String {
        switch self {
        case .idle: checks ? "Checking…" : "This Mac's copy"
        case .syncing: "Checking…"
        case .upToDate: "Up to date"
        case .offline: "Offline copy"
        case .failed: "Couldn't update"
        }
    }

    /// The footer's tooltip: what the words mean, and what a click does.
    func footerHelp(checks: Bool) -> String {
        switch self {
        case .idle where !checks: return "Questions and counts come from the copy on this Mac. This launch doesn't check for updates."
        case .idle, .syncing: return "Checking for new questions and counts."
        case .upToDate(let date): return "Checked \(Format.dateTime(date)). Click to check again."
        case .offline: return "Using the copy on this Mac. You're offline. Click to try again."
        case .failed(let why): return "Using the copy on this Mac. \(Self.sentence(why)) Click to try again."
        }
    }

    /// A reason as a sentence: a capital first letter and a stop.
    static func sentence(_ text: String) -> String {
        let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
        guard let first = trimmed.first else { return "" }
        let capital = first.uppercased() + trimmed.dropFirst()
        return capital.last.map { ".!?…".contains($0) } == true ? capital : capital + "."
    }
}

/// A list as the Lists screens show it: a catalog list, a company list with its computed
/// members, or one of yours.
struct ListView: Identifiable, Hashable {
    var list: CatalogLists.List
    /// For a company list: the members as of the last rebuild, and what changed then.
    var members: CompanyListMembers?
    var isMine: Bool

    var id: String { list.id }
    var name: String { list.name }
    var kind: CatalogLists.Kind { isMine ? .mine : list.kind }

    /// The tree to draw: a company list's members grouped by topic when its rule says so.
    var items: [CatalogLists.Item] { members.map { $0.items.map { CatalogLists.Item(id: $0.id) } } ?? list.allItems }
}

extension AppModel {
    // MARK: - Catalog files and sync

    /// Whether a question that isn't on this Mac can be fetched now, as far as the app knows.
    var canDownloadQuestions: Bool { hasNetwork && !catalogUnreachable }

    /// Back online: whatever failed for want of a connection may work now.
    func networkChanged(_ available: Bool) {
        guard networkWatch != nil, available != hasNetwork else { return }
        hasNetwork = available
        guard available else { return }
        catalogUnreachable = false
        sendFlags()
        speechDownloadsIfMade?.retryVoiceIfOffline()
        switch catalogSync {
        case .offline, .failed: Task { await syncCatalog() }
        default: break
        }
    }

    /// Back in the app: a window left open for days would otherwise show the list and counts
    /// from launch. Checks again once the last check is an hour old (the server publishes
    /// hourly), or ten minutes after one that failed, never during a session. Flags are tried
    /// whatever the catalog's state, so they never wait on it.
    func becameActive() {
        sendFlags()
        checkShareNotices()
        guard canStartSomethingNew, CatalogSyncState.isDue(catalogSync, lastAttempt: lastSyncAttempt, now: Date()) else { return }
        Task { await syncCatalog() }
    }

    /// Takes the system's network status out of the picture, as if always connected; a change
    /// reported after this is ignored.
    func stopWatchingNetwork() {
        networkWatch = nil
        hasNetwork = true
    }

    func saveProgress() {
        guard let progressStore else { return }
        guard progressStore.canSave else {
            // Saving waits (a newer app made user.db, or an upgrade failed): say why once, and go on with what is in memory.
            if userNotice == nil { userNotice = userStore?.noticeText() ?? UserProgressError.savingPaused.localizedDescription }
            return
        }
        do {
            try progressStore.save(progress, replacing: lastSavedProgress)
            let changed = Set(progress.marks.keys).union(lastSavedProgress.marks.keys).filter { progress.marks[$0] != lastSavedProgress.marks[$0] }
            lastSavedProgress = progress
            if !changed.isEmpty {
                progressStore.refreshStatuses(history: history, marks: progress.marks, only: changed)
                statusRevision += 1
            }
        } catch {
            appProblem = "Your progress couldn't be saved: \(error.localizedDescription)"
        }
    }

    // MARK: - Lookups

    /// Your status on a question, from History and any mark you set.
    func status(of id: String) -> QuestionStatus {
        workFacts.status(of: id)
    }

    func setMark(_ status: QuestionStatus?, on id: String) {
        if let status { progress.marks[id] = .init(status: status) } else { progress.marks[id] = nil }
    }

    // MARK: - Lists

    /// Done and total, over the questions in the catalog (`tally(of:tier:)`).
    func progress(of list: ListView, tier: CatalogLists.Tier? = nil) -> (solved: Int, total: Int) {
        let tally = tally(of: list, tier: tier)
        return (tally.done, tally.total)
    }

    /// Lists that have the question, with the group it sits in.
    func lists(containing id: String) -> [(list: ListView, group: String?)] {
        allLists.compactMap { view in
            if let group = (view.list.groups ?? []).first(where: { $0.allItems.contains { $0.id == id } }) {
                return (view, group.name)
            }
            return view.items.contains { $0.id == id } ? (view, nil) : nil
        }
    }

    /// One question into a list of yours, on the rules Add more lists follows, so either way of adding gives the list the same shape
    ///.
    func addToMyList(_ listID: String, question: String) {
        guard let index = progress.myLists.firstIndex(where: { $0.id == listID }) else { return }
        guard !progress.myLists[index].allItems.contains(where: { $0.id == question }) else { return }
        progress.myLists[index] = ListMaking.adding([ListMaking.question(question)], to: progress.myLists[index], categoryOf: questionCategoryName())
    }

    func removeFromMyList(_ listID: String, question: String) {
        guard let index = progress.myLists.firstIndex(where: { $0.id == listID }) else { return }
        progress.myLists[index] = ListMaking.removing(question, from: progress.myLists[index])
    }

    /// A new empty list of yours. A name already taken gets a number.
    @discardableResult
    func createList(named name: String) -> String {
        let name = uniqueListName(name)
        let id = newListID(for: name)
        progress.myLists.append(.init(id: id, name: name, kind: .mine, description: "", items: []))
        return id
    }

    /// A list of yours made from a company's questions: a section for each category, in the order given. The whole list is
    /// built first and added once, so it is one change to your lists and one save, however many questions it holds.
    @discardableResult
    func createList(named name: String, sections: [(name: String, questions: [String])]) -> String {
        let name = uniqueListName(name)
        let id = newListID(for: name)
        let source = ListMaking.Source(name: name, groups: sections.map { .init(name: $0.name, items: $0.questions.map { .init(id: $0) }) })
        progress.myLists.append(ListMaking.adding([source], to: .init(id: id, name: name, kind: .mine, description: "")))
        return id
    }

    /// False, and nothing changes, when the name is empty or another list has it.
    @discardableResult
    func renameMyList(_ id: String, to name: String) -> Bool {
        let name = name.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !name.isEmpty, !isListNameTaken(name, except: id), let index = progress.myLists.firstIndex(where: { $0.id == id }) else { return false }
        let old = progress.myLists[index].name
        progress.myLists[index].name = name
        // A goal titled after its list follows it. One you named yourself stays.
        if progress.goal?.list == id, progress.goal?.title == old { progress.goal?.title = name }
        return true
    }

    func deleteMyList(_ id: String) {
        // From its own page: back to where it was opened from, before the page has nothing to show. The goal's page goes to Home: the goal
        // goes with its list, and Back must not find a page for it.
        // The goal goes first, so Home is there to go to.
        if path.last == .list(id) {
            if progress.goal?.list == id { progress.goal = nil; show(.home) } else { back() }
        }
        forget(.list(id))
        ListFoldMemory.list(id).forget()
        progress.myLists.removeAll { $0.id == id }
        progress.pinnedLists.removeAll { $0 == id }
        // Not `clearGoal`: that would keep this list, now gone, as the last one worked in.
        if progress.goal?.list == id { progress.goal = nil }
        if progress.lastList == id { progress.lastList = nil }
    }

    func togglePin(_ id: String) {
        if progress.pinnedLists.contains(id) { progress.pinnedLists.removeAll { $0 == id } } else { progress.pinnedLists.append(id) }
    }

    func togglePin(company: String) {
        if progress.pinnedCompanies.contains(company) { progress.pinnedCompanies.removeAll { $0 == company } } else { progress.pinnedCompanies.append(company) }
    }

    // MARK: - Navigation

    /// Learn, Practice and Interview wherever they are offered: the question page's tiles, right-click menus, the search box,
    /// Random. Every one opens the question's start sheet with that session chosen, over the page it was asked
    /// from; nothing moves until Start, when the room opens with the question's page under it. A system design question's
    /// Practice is its board, and a story or a card has no session at all: those open their pages.
    func startSession(on id: String, kind: SessionKind) {
        guard canStartSomethingNew, let entry = entry(id), entry.supports(kind) else { return }
        showStartSheet(for: entry, kind: kind)
    }

    /// The start sheet for `entry`, with `kind` (nil: an "again" whose `prefill` says) chosen.
    func showStartSheet(for entry: CatalogEntry, kind: SessionKind?, prefill: StartPrefill? = nil) {
        guard canStartSomethingNew, !isSheetUp || setup != nil else { return }
        let id = entry.id
        // A category with rooms of its own goes there; a story or a card has no session at all.
        switch pageRoute(forQuestion: id) {
        case .systemDesignQuestion?:
            let wanted = prefill?.kind ?? kind ?? .practice
            if wanted == .practice { openSystemDesign(id) } else { startSystemDesignSession(id, kind: wanted) }
            return
        case .story?, nil:
            openQuestion(id)
            return
        default:
            break
        }
        selectedProblemID = nil
        replaceSetup(with: makeSetup(for: entry, isRandom: false, kind: kind, prefill: prefill))
    }

    /// A question chosen at random from `ids` (or every playable question), opened on its page.
    func surpriseMe(from ids: [String]? = nil) {
        let playable = (ids ?? visibleProblems.map(\.id)).compactMap { entry($0) }.filter(\.isPlayable)
        guard let pick = openableNow(playable)?.randomElement() else { return }
        open(.question(pick.id))
    }

    // MARK: - Account

    var githubClientID: String {
        let override = settings.community.githubClientID.trimmingCharacters(in: .whitespaces)
        if !override.isEmpty { return override }
        if let env = ProcessInfo.processInfo.environment["OPENGRIND_GITHUB_CLIENT_ID"], !env.isEmpty { return env }
        return (Bundle.main.object(forInfoDictionaryKey: "OpenGrindGitHubClientID") as? String) ?? ""
    }

    /// Opens the sign-in sheet; `reason` says why ("to share your interview").
    /// - Parameter again: sign in with a login the account already holds, because the session ran out (a 401): no account is linked,
    ///   and the answer is the same account with a new session.
    func requestSignIn(_ reason: String?, start login: CommunityClient.Login? = nil, again: Bool = false) {
        signInReason = reason
        signInAutoStart = login
        signInAgain = again
        isSignInPresented = true
    }

    func signedIn(_ account: CommunityClient.Account) {
        self.account = account
        do { try accountStore.save(account) } catch { Log.error("Keychain: \(error.localizedDescription)") }
        // Only a GitHub username is offered as a name: a Google email must never land on a public post.
        if progress.draft?.shownName.isEmpty ?? false, let name = account.githubName { progress.draft?.shownName = name }
    }

    /// A sign-in just finished: what was waiting for it goes now, not at the next sync.
    /// - Parameter sameAccount: the login was added to the account that was signed in. Otherwise the sign-in may be another account,
    ///   and the plan last seen isn't known to be this one's: it is forgotten, and asked for again.
    func finishSignIn(_ account: CommunityClient.Account, sameAccount: Bool = false) {
        let carries = sameAccount && self.account != nil
        signedIn(account)
        if !carries {
            plan = nil
            notePlanFailure(nil)
            planCache.delete()
        }
        Task { await refreshPlan() }
        sendFlags()
        // A write tried without a session waits half a minute; the session it waited for is here.
        try? outbox?.releaseAll(kinds: OutboxSender.kinds)
        Task { await flushOutbox() }
    }

    /// Signs out. The plan goes with the account: what was seen of it, its sheet, and any key sheet waiting behind that. Held while a
    /// session runs on the plan, as a switch to another account is: its calls send this account's sign-in.
    /// - Returns: false when it was held.
    @discardableResult
    func signOut() -> Bool {
        guard canSwitchAccount else { return false }
        account = nil
        accountStore.delete()
        plan = nil
        notePlanFailure(nil)
        planCache.delete()
        keySheetAfterPlanSheet = false
        planSheet = nil
        planBuy = nil
        isAccountPopoverPresented = false
        return true
    }

    /// Refreshes whether the account may post (the 30-day rule), what the review made of your
    /// posts, and what came of your flags.
    func refreshAccount() async {
        guard let account else { return }
        let previous = lastAccountCheck
        lastAccountCheck = Date()
        do {
            let state = try await community.me(account.session)
            var updated = account
            updated.canPost = state.canPost
            updated.waitReason = state.reason
            updated.since = state.since
            if let logins = state.logins, !logins.isEmpty { updated.logins = logins }
            if updated != account { signedIn(updated) }
            // What changed since the app last asked is said once, as the app's own notice.
            noteShare(ShareNoticeRules.fromStatusChanges(mine: progress.myPosts, states: state.posts ?? []))
            for post in state.posts ?? [] {
                guard let i = progress.myPosts.firstIndex(where: { $0.experience.id == post.id }),
                      progress.myPosts[i].status != post.status || progress.myPosts[i].reason != post.reason else { continue }
                progress.myPosts[i].status = post.status
                progress.myPosts[i].reason = post.reason
            }
            questionFlags.merge(state.flags)
            checkShareNotices()
        } catch CommunityClient.CommunityError.server(let status, _) where status == 401 {
            signOut()
        } catch {
            // Not reached: the next sync asks again.
            lastAccountCheck = previous
        }
    }

    /// Whether a post or flag of this account waits for the server's answer, so the hourly sync keeps asking.
    var accountIsWaiting: Bool {
        AccountCheck.isWaiting(postStatuses: progress.myPosts.map(\.status), flags: questionFlags)
    }

    // MARK: - Posting

    /// "I was asked this too". Saved first and sent from the outbox with the same client id every time, so a lost reply or a missing
    /// connection loses nothing and sends nothing twice. It shows as added only once the outbox has it.
    func tap(question: String, company: String, month: String, round: String?, level: String?, location: String?, variant: String?) async throws {
        guard let queue = outboxQueue else { throw UserProgressError.savingPaused }
        try queue.tap(question: question, company: company, month: month, stage: round)
        progress.taps.append(.init(question: question, company: company, month: month, round: round))
        if account == nil { requestSignIn("to send what you were asked") }
        await flushOutbox()
    }

    /// A helpful vote, or taking it back. Like a report, it shows only once the outbox has it.
    func setHelpful(_ experience: Int, _ helpful: Bool) async {
        guard let queue = outboxQueue else { return }
        do { try queue.vote(post: experience, up: helpful) } catch { appProblem = "Your vote couldn't be saved: \(error.localizedDescription)"; return }
        if helpful { if !progress.helpfulExperiences.contains(experience) { progress.helpfulExperiences.append(experience) } } else { progress.helpfulExperiences.removeAll { $0 == experience } }
        if account == nil { requestSignIn("to mark posts helpful") }
        await flushOutbox()
    }

    func report(_ experience: Int, reason: String) async {
        guard let queue = outboxQueue else { return }
        do { try queue.flag(post: experience, reason: reason) } catch { appProblem = "Your report couldn't be saved: \(error.localizedDescription)"; return }
        if !progress.reportedExperiences.contains(experience) { progress.reportedExperiences.append(experience) }
        if account == nil { requestSignIn("to report a post") }
        await flushOutbox()
    }

    /// A post from Share's form, saved and waiting to go, and the draft gone. If it can't be saved the draft stays. One made from a post that
    /// wasn't published takes that post's place, or the feed would list both and still offer the old one again.
    func savePost(_ post: Experience, clientID: String) throws {
        guard let queue = outboxQueue else { throw UserProgressError.savingPaused }
        try queue.post(post, clientID: clientID)
        if let old = progress.draft?.reopened, progress.myPosts.contains(where: { $0.experience.id == old && $0.status == "hidden" }) { removePost(old) }
        progress.myPosts.append(.init(experience: post, status: "unsent", clientID: clientID))
        progress.draft = nil
    }

    /// Puts a post that wasn't published back in Share's form, to change and send again.
    func reopenAsDraft(_ post: Experience) {
        progress.draft = ShareDraft(reopening: post, shownName: account?.githubName ?? "")
        show(.share)
    }

    /// Share's form, blank, offering the account's name.
    func startBlankDraft() {
        var fresh = ShareDraft()
        fresh.shownName = account?.githubName ?? ""
        progress.draft = fresh
    }

    func toggleSaved(_ experience: Int) {
        if progress.savedExperiences.contains(experience) { progress.savedExperiences.removeAll { $0 == experience } } else { progress.savedExperiences.append(experience) }
    }

    func isMine(_ experience: Int) -> Bool { progress.myPosts.contains { $0.experience.id == experience } }

    /// Only a post the server has needs an account to delete. One that never left this Mac has a negative id.
    func deleteNeedsAccount(_ id: Int) -> Bool { account == nil && id >= 0 }

    func deletePost(_ id: Int) async {
        guard outboxQueue != nil else { return }
        removePost(id)
        await flushOutbox()
    }

    private func removePost(_ id: Int) {
        // A post that never left this Mac is simply forgotten; one the server has is removed there too.
        if let post = progress.myPosts.first(where: { $0.experience.id == id }), let clientID = post.clientID, id < 0 {
            try? outbox?.remove(id: clientID)
        } else {
            _ = try? outbox?.enqueue(id: "remove:\(id)", kind: "removePost", target: "post-remove:\(id)", body: "{\"id\":\(id)}")
        }
        progress.myPosts.removeAll { $0.experience.id == id }
        if path.last == .experience(id) { back() }
        forget(.experience(id))
    }
}
