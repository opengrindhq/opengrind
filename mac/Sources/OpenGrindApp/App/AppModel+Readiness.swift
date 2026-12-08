import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession

/// What a Learn or Interview session still needs (`SessionReadiness`), and the voice download
/// that fixes the speech part of it. Screens call these from their body: every input is
/// observed (settings, the key fields, the downloads), so the answer updates by itself.
extension AppModel {
    /// What a `kind` session in `mode` still needs now. `voice` is the voice the setup chose
    /// (Settings' by default); `speaksWithTeacher` is true for Learn and Build rounds
    /// (`InterviewSetup.speaksWithTeacher`), which is Learn's by default. `microphone` overrides
    /// the app's observed permission (tests).
    ///
    /// Asks no server and reads no key: whether a key is stored is seen once per account and
    /// kept until a key is saved or removed (`APIKeyController.isKeyStored`), so this never shows
    /// a Keychain prompt and costs nothing on a redraw.
    func sessionReadiness(
        kind: SessionKind, mode: IOMode, voice: VoiceSettings? = nil, speaksWithTeacher: Bool? = nil,
        microphone: MicrophoneAuthorization? = nil, chat: SessionReadiness.Chat? = nil
    ) -> SessionReadiness {
        let teacher = speaksWithTeacher ?? kind.speaksWithTeacher
        let voice = voice ?? settings.voice
        guard kind != .practice else {
            return SessionReadiness(.init(
                kind: kind, mode: mode, chat: .ready, recognition: settings.recognition, voice: voice, downloaded: [],
                appleInstalled: false, microphone: .authorized, download: .idle, speaksWithTeacher: teacher))
        }
        // Text mode never makes the speech stack; it needs nothing from it.
        let downloads = mode == .text ? speechDownloadsIfMade : speechDownloads
        if mode.hearsSpeech, settings.recognition.model == .apple { downloads?.checkAppleOnce() }
        return SessionReadiness(.init(
            kind: kind, mode: mode, chat: chat ?? chatReadiness(speaksWithTeacher: teacher), recognition: settings.recognition,
            voice: voice, downloaded: downloads?.downloaded ?? [], appleInstalled: downloads.map { $0.appleInstalledIfKnown } ?? false,
            microphone: microphone ?? self.microphone, download: downloads?.voice ?? .idle,
            speaksWithTeacher: teacher, offersPlan: offersPlan, usedUpTitle: PlanWords.usedUpTitle(plan),
            usedUpReason: PlanChoiceSheet.make(.usedUp, plan: plan).message, planProblem: planFailure?.line))
    }

    /// Whether the chat models a session uses could be built now, and if not, what is missing.
    ///
    /// The same factory a session builds them with, given a stand-in key for every account that
    /// has one: a missing key, a bad server address or an empty model name fails the same way,
    /// and no key is read. A key refused when it was checked this launch counts as missing.
    func chatReadiness(speaksWithTeacher: Bool) -> SessionReadiness.Chat {
        if options.demo { return .ready }
        // On the plan no key is needed: only an account, and a plan last seen active (from the last fetch, so nothing is asked now).
        if usesPlan {
            switch planStartCheck {
            case .ready: return .ready
            case .signIn: return .planSignIn
            case .buy: return .planBuy
            case .fixPayment: return .planFixPayment
            case .usedUp: return .planUsedUp
            case .checking: return .planUnknown(checking: true)
            case .unknown: return .planUnknown(checking: false)
            case .signInAgain: return .planSignInAgain
            case .refused: return .planRefused
            case .updateRequired: return .planUpdateRequired
            }
        }
        return ownKeyReadiness(speaksWithTeacher: speaksWithTeacher)
    }

    /// The start sheet's key check: each of the person's own keys that `roles` use, checked with the provider's
    /// free request as Start is pressed, all at once and at most a few seconds each. A key accepted once is not asked about again
    /// this run, until it is changed. Only a provider's refusal stops Start: the key's field then says so and readiness shows its
    /// row with the fix. An answer that doesn't come (offline, a timeout) lets the session start, and is named in `unreached`.
    /// Nothing is asked on the plan, in the demo, or of a key that isn't stored.
    func checkKeysAtStart(roles: [ModelRole]) async -> (refused: APIKeyAccount?, unreached: [APIKeyAccount]) {
        guard !options.demo, !usesPlan else { return (nil, []) }
        var accounts: [APIKeyAccount] = []
        for role in roles {
            guard let account = settings.models[role].provider.keyAccount, account.provider.requiresKey, !accounts.contains(account) else { continue }
            let controller = keyController(account)
            guard controller.isKeyStored, keysAcceptedThisRun[account] != controller.keyChanges else { continue }
            accounts.append(account)
        }
        let verifier = factories.keyVerifier
        let timeout = keyCheckTimeout
        var results: [(APIKeyAccount, APIKeyController.StartCheck)] = []
        await withTaskGroup(of: (APIKeyAccount, APIKeyController.StartCheck).self) { group in
            for account in accounts {
                let controller = keyController(account)
                group.addTask { @MainActor in (account, await controller.checkAtStart(using: verifier, timeout: timeout)) }
            }
            for await result in group { results.append(result) }
        }
        for (account, check) in results where check == .accepted { keysAcceptedThisRun[account] = keyController(account).keyChanges }
        let refused = accounts.first { account in results.contains { $0.0 == account && $0.1 == .refused } }
        let unreached = accounts.filter { account in results.contains { $0.0 == account && $0.1 == .unreached } }
        return (refused, unreached)
    }

    /// Whether the person's own roles could be built now, with their keys and servers and no plan involved.
    func ownKeyReadiness(speaksWithTeacher: Bool) -> SessionReadiness.Chat {
        var settings = settings
        // As `InterviewSession.init` does: the teacher's model speaks in the talker's place.
        if speaksWithTeacher { settings.models.talker = settings.models.teacher }
        var accounts: [APIKeyAccount] = []
        for role in [ModelRole.talker, .thinker, .report] {
            if let account = settings.models[role].provider.keyAccount, !accounts.contains(account) { accounts.append(account) }
        }
        var seen: [APIKeyAccount: String] = [:]
        for account in accounts {
            let controller = keyController(account)
            if case .rejected = controller.status, account.provider.requiresKey { return .rejectedKey(account) }
            if controller.isKeyStored { seen[account] = "stand-in" }
        }
        let standIn = APIKeyStore(backend: InMemorySecretBackend(seen), environment: [:])
        do {
            _ = try ChatModelFactory(settings: settings, keys: standIn).makeModels()
            return .ready
        } catch ChatModelFactoryError.missingAPIKey(let account) {
            return .missingKey(account)
        } catch {
            return .settings(error.localizedDescription)
        }
    }

    /// The speech models a `mode` session would load with Settings' recogniser and `voice`
    /// (Settings' by default) that aren't on disk, in download order.
    func missingVoiceModels(mode: IOMode = .voice, voice: VoiceSettings? = nil) -> [ModelManager.Model] {
        guard mode != .text else { return [] }
        return Self.missingVoiceModels(in: speechDownloads, mode: mode, recognition: settings.recognition, voice: voice ?? settings.voice)
    }

    /// As `missingVoiceModels`, but nil while nothing has made the speech stack, so a screen that
    /// only hints at a download (the mode tiles) never makes it.
    func missingVoiceModelsIfKnown(mode: IOMode, voice: VoiceSettings? = nil) -> [ModelManager.Model]? {
        guard mode != .text else { return [] }
        guard let downloads = speechDownloadsIfMade else { return nil }
        return Self.missingVoiceModels(in: downloads, mode: mode, recognition: settings.recognition, voice: voice ?? settings.voice)
    }

    private static func missingVoiceModels(
        in downloads: SpeechDownloads, mode: IOMode, recognition: RecognitionSettings, voice: VoiceSettings
    ) -> [ModelManager.Model] {
        SessionReadiness.speechModels(
            mode: mode, recognition: recognition, voice: voice,
            downloaded: downloads.downloaded, appleInstalled: downloads.appleInstalledIfKnown
        ).filter { !downloads.isDownloaded($0) }
    }

    /// Starts the voice download for `mode` in the background (`SpeechDownloads.downloadVoice`):
    /// progress in `speechDownloads.voice`, the sidebar's status line, and carried on at the next
    /// launch if it doesn't finish.
    func startVoiceDownload(mode: IOMode = .voice, voice: VoiceSettings? = nil) {
        let models = missingVoiceModels(mode: mode, voice: voice)
        guard !models.isEmpty else { return }
        speechDownloads.downloadVoice(models)
    }

    /// At launch: carries on with a voice download asked for before and not finished, for the
    /// models a voice session still needs with today's settings (`SpeechDownloads.resumeIfAsked`).
    /// Only on a person's own launch (`LaunchOptions.resumesDownloads`); never makes the speech
    /// stack when nothing was asked.
    func resumeVoiceDownloadIfAsked() {
        guard Self.resumesVoiceDownload(options: options, asked: SpeechDownloads.askedModels(in: defaults)),
              launchDecision != .recovery else { return }
        let downloads = speechDownloads
        Task {
            await askAboutAppleIfChosen(downloads)
            downloads.resumeIfAsked(needed: missingVoiceModels(mode: .voice))
        }
    }

    /// Settings → Voice changed the recogniser or the voice: models asked for that a voice
    /// session no longer loads aren't fetched again. Nothing to do while no speech stack is made:
    /// the next launch's resume checks the same.
    func forgetUnneededVoiceModels(in downloads: SpeechDownloads) {
        Task {
            await askAboutAppleIfChosen(downloads)
            downloads.forgetAsked(except: missingVoiceModels(mode: .voice))
        }
    }

    /// With Apple's recogniser chosen, asks macOS whether it is installed before deciding what to
    /// download, so a not-yet-known answer never asks for Parakeet in its place.
    private func askAboutAppleIfChosen(_ downloads: SpeechDownloads) async {
        if settings.recognition.model == .apple, downloads.apple == nil { await downloads.refresh() }
    }

    /// Whether a launch with `options` carries on with the models `asked` at an earlier one.
    nonisolated static func resumesVoiceDownload(options: LaunchOptions, asked: [ModelManager.Model]) -> Bool {
        options.resumesDownloads && !asked.isEmpty
    }
}
