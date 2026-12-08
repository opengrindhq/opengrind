import Foundation
import OpenGrindSession

/// What a flush needs to remember between flags and between flushes.
struct FlagSending {
    /// The flush under way: one at a time.
    var flush: Task<Void, Never>?
    /// Something changed while a flush was going, so it goes round once more.
    var again = false
    /// A 429 said to wait until then.
    var waitUntil: Date?
    /// The flags a sheet has open: a flush leaves them alone.
    var heldBySheet: Set<String> = []
    /// The one loop that tries again while anything is unsent.
    var loop: Task<Void, Never>?
    /// Sign-in is asked for at most once per app run.
    var askedSignIn = false
    /// The demo stores and never sends. Tests of sending turn this on, against a stub.
    var sendsInDemo = false
}

extension AppModel {
    /// How long the one loop sleeps between tries. There is no retry schedule: a schedule nothing
    /// fires is worse than none.
    static let flagRetryInterval: Duration = .seconds(15 * 60)

    /// A question's flagging as screens need it. Nil hides Flag: a Reported question and your own
    /// have nothing to correct.
    func flagSubject(_ id: String) -> QuestionFlagSubject? {
        if let listing = systemDesign.listing(id) { return QuestionFlagSubject(listing: listing) }
        return entry(id).flatMap(QuestionFlagSubject.init(entry:))
    }

    func flagState(of subject: QuestionFlagSubject) -> QuestionFlagState {
        questionFlags.state(of: subject.id, account: account, since: subject.flagsSince)
    }

    /// The flag not sent yet on this question, which the sheet opens with.
    func flagWaiting(on subject: QuestionFlagSubject) -> LocalQuestionFlag? {
        questionFlags.waiting(on: subject.id, since: subject.flagsSince)
    }

    /// What the sheet can do now, with `reopening` the flag it opened with.
    func flagSheetStage(of subject: QuestionFlagSubject, reopening: String?) -> QuestionFlagSheetStage {
        if let reopening, reopening == flagOnTheWire { return .sending }
        if let reopening, questionFlags.first(where: { $0.clientID == reopening })?.changedAfterItWent == true { return .keptHere }
        return flagState(of: subject) == .open ? .alreadyThere : .editing
    }

    /// The sheet has this flag open, so its words may be about to change: no flush sends it.
    func holdFlag(_ clientID: String) {
        flagSending.heldBySheet.insert(clientID)
    }

    /// The sheet has closed. A flush may have passed it by meanwhile, so it's tried now.
    func releaseFlag(_ clientID: String) {
        guard flagSending.heldBySheet.remove(clientID) != nil else { return }
        sendFlags()
    }

    /// The sheet's Send. The flag is stored first, then tried; `replacing` is the flag being
    /// changed. Signed out on a page, sign-in is asked for once the sheet has gone. Never in a
    /// room: it would take someone out of a live session, and the page's line asks later. Nor with
    /// no network, when it can only fail.
    ///
    /// False stores nothing: the sheet's stage says why, and what was typed stays in the sheet.
    @discardableResult
    func flag(_ subject: QuestionFlagSubject, kind: QuestionFlagKind, note: String, replacing: String? = nil, inRoom: Bool = false) -> Bool {
        guard flagSheetStage(of: subject, reopening: replacing) == .editing else { return false }
        if let replacing { flagSending.heldBySheet.remove(replacing) }
        questionFlags.save(question: subject.id, kind: kind, note: note, failedTest: subject.lastFailedTest, replacing: replacing)
        if account == nil, !inRoom, hasNetwork, !flagSending.askedSignIn {
            flagSending.askedSignIn = true
            Task {
                // After the sheet has gone: one sheet at a time.
                try? await Task.sleep(for: .milliseconds(350))
                requestSignIn("to send your flag")
            }
        }
        sendFlags()
        return true
    }

    /// What the person typed goes only when they say so.
    func discardFlag(_ clientID: String) {
        flagSending.heldBySheet.remove(clientID)
        questionFlags.removeAll { $0.clientID == clientID }
    }

    func saveQuestionFlags() {
        do {
            try questionFlagStore?.save(questionFlags)
        } catch UserProgressError.savingPaused {
            // Saving waits for the next launch (a newer app made user.db, or an upgrade failed): the flag is in memory, and says so.
            if userNotice == nil { userNotice = userStore?.noticeText() ?? UserProgressError.savingPaused.localizedDescription }
        } catch {
            appProblem = "Your flag couldn't be saved: \(error.localizedDescription)"
        }
    }

    /// Tries the outbox now, without waiting for it.
    func sendFlags() {
        Task { await flushFlags() }
    }

    /// Sends what's unsent, one flush at a time. The demo stores and never sends.
    func flushFlags() async {
        guard !options.demo || flagSending.sendsInDemo else { return }
        if let running = flagSending.flush {
            flagSending.again = true
            await running.value
            return
        }
        let flush = Task {
            repeat {
                flagSending.again = false
                await flushOnce()
            } while flagSending.again
            keepTryingFlags()
            flagSending.flush = nil
            isSendingFlags = false
        }
        flagSending.flush = flush
        isSendingFlags = true
        await flush.value
    }

    private func flushOnce() async {
        questionFlags.dropExpired()
        guard let account, flagSending.waitUntil.map({ $0 <= Date() }) ?? true else { return }
        let client = community
        let stopped = await QuestionFlagOutbox.flush(
            canPost: account.canPost,
            pending: { questionFlags.filter { !flagSending.heldBySheet.contains($0.clientID) } },
            send: { flag in
                flagOnTheWire = flag.clientID
                defer { flagOnTheWire = nil }
                return await QuestionFlagOutbox.send(flag, with: client, session: account.session)
            },
            record: { questionFlags.apply($1, to: $0) })
        switch stopped {
        case .signIn:
            // As `refreshAccount` does. The line then says to sign in, and sign-in sends it.
            signOut()
        case .wait(let seconds):
            flagSending.waitUntil = seconds.map { Date().addingTimeInterval(TimeInterval($0)) }
            Log.notice("Flags: the server asked to wait \(seconds.map { "\($0) s" } ?? "a while")")
        case .updateRequired:
            Log.notice("Flags: the server wants a newer version of the app")
        default:
            break
        }
    }

    /// While anything is unsent, one loop sleeps and tries again.
    private func keepTryingFlags() {
        guard flagSending.loop == nil, questionFlags.hasUnsent else { return }
        flagSending.loop = Task { [weak self] in
            while true {
                try? await Task.sleep(for: Self.flagRetryInterval)
                guard let self else { return }
                guard !Task.isCancelled, self.questionFlags.hasUnsent else {
                    self.flagSending.loop = nil
                    return
                }
                await self.flushFlags()
            }
        }
    }
}
