import Foundation
import Observation
import OpenGrindSession

/// One API key's field on the first-run and Settings screens: what is stored (masked), where it
/// came from, paste → Keychain → verify, and remove.
///
/// The key's value never leaves this object except into the Keychain and the verification
/// request; the screen only ever shows `APIKeyStore.masked(_:)`.
@MainActor @Observable
final class APIKeyController {
    enum Status: Equatable {
        case unknown
        case missing
        /// A key is available; `masked` is safe to show.
        case present(masked: String, source: APIKeySource)
        case verifying
        case valid(masked: String, source: APIKeySource)
        case rejected(String)
        /// Couldn't tell (offline, an outage); the key is stored and may be fine.
        case inconclusive(String)
        case failed(String)
    }

    let account: APIKeyAccount
    private(set) var status = Status.unknown
    /// The paste field. Cleared after saving.
    var draft = ""

    /// Whether a key was known to be stored when the last step failed. A failed save or Remove leaves it where it was.
    private var keyOutlivedFailure = false

    @ObservationIgnored private let keys: APIKeyStore
    /// Whether a key is stored, as last seen; nil until looked at, and again after a save or a
    /// remove. Kept so screens that ask on every redraw (`AppModel.chatReadiness`) don't go to the
    /// Keychain each time.
    @ObservationIgnored private var storedCache: Bool?
    @ObservationIgnored private let verifier: APIKeyVerifier?

    init(account: APIKeyAccount, keys: APIKeyStore, verifier: APIKeyVerifier? = APIKeyVerifier()) {
        self.account = account
        self.keys = keys
        // Every model provider's key can be checked; a custom server is checked with Test
        // connection, at its own address.
        self.verifier = APIKeyVerifier.canVerify(account) ? verifier : nil
    }

    var canVerify: Bool { verifier != nil }

    /// Shows what is stored without reading the key itself, so opening Settings shows no
    /// Keychain prompt. A key saved before masks were kept beside it shows as dots until it's
    /// read (an interview, or Check).
    func refresh() {
        storedCache = nil
        do {
            let summary = try keys.summary(for: account)
            storedCache = summary != nil
            if let found = summary {
                status = .present(masked: found.masked ?? "••••••••", source: found.source)
            } else {
                status = .missing
            }
        } catch {
            fail(error)
        }
    }

    /// Stores the pasted key in the Keychain, then checks it with one free request.
    func save() async {
        let pasted = draft.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !pasted.isEmpty else { return }
        do {
            try keys.setKey(pasted, for: account)
            keyChanges += 1
            storedCache = nil
            draft = ""
        } catch {
            fail(error)
            return
        }
        refresh()
        await verify()
    }

    /// Checks the key in use (environment or Keychain).
    func verify() async {
        guard let verifier else { return }
        let key: String
        let source: APIKeySource
        do {
            guard let found = try keys.key(for: account), let from = try keys.source(for: account) else {
                status = .missing
                return
            }
            key = found
            source = from
        } catch {
            fail(error)
            return
        }
        status = .verifying
        switch await verifier.verify(key, for: account) {
        case .valid: status = .valid(masked: APIKeyStore.masked(key), source: source)
        case .rejected(let code, let message): status = .rejected(code == 0 ? message : "HTTP \(code): \(message)")
        case .inconclusive(let why): status = .inconclusive(why)
        }
    }

    /// What Start's check found.
    enum StartCheck: Equatable { case accepted, refused, unreached, unchecked }

    /// Start's check: the provider's free request, given `timeout`. A key the provider refuses (401 or 403) is marked rejected; a
    /// key it accepts is marked valid. An answer that never comes, or one that settles nothing, leaves the status as it was, so a
    /// key known to be good this run never turns into "couldn't verify" on a slow network.
    func checkAtStart(using other: APIKeyVerifier? = nil, timeout: Duration = .seconds(5)) async -> StartCheck {
        guard canVerify, let verifier = other ?? verifier else { return .unchecked }
        let account = account
        guard let key = try? keys.key(for: account), let source = try? keys.source(for: account) else { return .unchecked }
        let answer: APIKeyVerifier.Result? = await withTaskGroup(of: APIKeyVerifier.Result?.self) { group in
            group.addTask { await verifier.verify(key, for: account) }
            group.addTask {
                try? await Task.sleep(for: timeout)
                return nil
            }
            let first = await group.next() ?? nil
            group.cancelAll()
            return first
        }
        switch answer {
        case .valid?:
            status = .valid(masked: APIKeyStore.masked(key), source: source)
            return .accepted
        case .rejected(let code, let message)?:
            status = .rejected(code == 0 ? message : "HTTP \(code): \(message)")
            return .refused
        case .inconclusive?, nil:
            return .unreached
        }
    }

    /// Bumped whenever this controller saves or removes the key, so a check remembered for one key is never used for the next.
    private(set) var keyChanges = 0

    func remove() {
        do {
            try keys.deleteKey(for: account)
            keyChanges += 1
            storedCache = nil
        } catch {
            fail(error)
            return
        }
        refresh()
    }

    /// Whether a key is stored (the environment or the Keychain), seen without reading it, so
    /// never a Keychain prompt. Looked up once, then kept until this controller saves, removes or
    /// refreshes: every screen saves and removes through it. Reads `status`, so a view that asks
    /// is redrawn when either changes.
    var isKeyStored: Bool {
        _ = status
        if let storedCache { return storedCache }
        let found = keys.hasKey(for: account)
        storedCache = found
        return found
    }

    private func fail(_ error: Error) {
        keyOutlivedFailure = hasKey
        status = .failed(error.localizedDescription)
    }

    /// Why the last step didn't work, for screens that show the status some other way until something goes wrong.
    var failure: String? {
        if case .failed(let why) = status { why } else { nil }
    }

    /// One line for the screen.
    var summary: String {
        switch status {
        case .unknown: "Checking…"
        case .missing: "No key"
        case .present(let masked, let source): "\(masked) · \(Self.describe(source))"
        case .verifying: "Verifying…"
        case .valid(let masked, let source): "\(masked) · \(Self.describe(source)) · verified"
        case .rejected(let why): "Rejected: \(why)"
        case .inconclusive(let why): "Stored, but couldn't verify it: \(why)"
        case .failed(let why): why
        }
    }

    var hasKey: Bool {
        switch status {
        case .present, .valid, .inconclusive: true
        case .failed: keyOutlivedFailure
        default: false
        }
    }

    /// Where the key stands, for screens that say it in words (`APIKeyEntry`, the start screen).
    enum KeyState: Equatable {
        /// Not looked at yet, or being checked.
        case checking
        case missing
        /// Saved, not checked this launch.
        case saved
        /// Saved and accepted this launch.
        case verified
        /// Saved, but the check couldn't tell (offline, an outage): it may be fine.
        case unverified
        /// Saved, and refused when checked.
        case rejected
        /// The Keychain wouldn't save, read or remove it.
        case failed
    }

    var keyState: KeyState {
        switch status {
        case .unknown, .verifying: .checking
        case .missing: .missing
        case .present: .saved
        case .valid: .verified
        case .inconclusive: .unverified
        case .rejected: .rejected
        case .failed: .failed
        }
    }

    /// A key is there and nothing says it's wrong: accepted, or saved and not checked this launch.
    /// One that couldn't be checked is not shown as done: nothing has said it works.
    var looksGood: Bool { keyState == .verified || keyState == .saved }

    /// The line under a key field, in plain words, with how it should read and the system's
    /// words for a tooltip.
    struct StatusLine: Equatable {
        enum Tone { case neutral, positive, warning, negative }
        var text: String
        var tone: Tone
        var detail: String?
    }

    var statusLine: StatusLine {
        let service = account.provider == .custom ? "The server" : account.provider.displayName
        switch status {
        case .unknown:
            return StatusLine(text: "Checking…", tone: .neutral)
        case .verifying:
            return StatusLine(text: "Checking the key…", tone: .neutral)
        case .missing:
            return StatusLine(text: "No key saved yet.", tone: .neutral)
        case .present(let masked, let source):
            return StatusLine(text: source == .environment ? "\(masked), from the environment." : "Saved: \(masked).", tone: .neutral)
        case .valid(let masked, _):
            return StatusLine(text: "Saved and working: \(masked).", tone: .positive)
        case .inconclusive(let why):
            return StatusLine(text: "Saved. Couldn't check it now; it's checked again when a session starts.", tone: .warning, detail: why)
        case .rejected(let why):
            return StatusLine(
                text: "\(service) didn't accept this key. Check you copied all of it, or make a new one.", tone: .negative, detail: why)
        case .failed(let why):
            return StatusLine(text: "The Keychain didn't let OpenGrind use the key. Try again.", tone: .negative, detail: why)
        }
    }

    var isEnvironmentOverride: Bool {
        switch status {
        case .present(_, .environment), .valid(_, .environment): true
        default: false
        }
    }

    private static func describe(_ source: APIKeySource) -> String {
        switch source {
        case .keychain: "in the Keychain"
        case .environment: "from the environment"
        }
    }
}
