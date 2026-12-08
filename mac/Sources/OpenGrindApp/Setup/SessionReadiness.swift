import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession

/// What a Learn or Interview session still needs before it can start, worked out before Start
/// from what is known without a network call or a Keychain prompt: the models' keys and
/// settings, the speech models on disk, the microphone permission. A pure value: the app makes
/// one with `AppModel.sessionReadiness(kind:mode:voice:speaksWithTeacher:)`, which screens read
/// in their body so it updates when a key is saved or a download finishes.
///
/// It asks for no more than the session would refuse to start without, plus the voice models
/// the session would load: a session never starts in a voice mode without its voice.
struct SessionReadiness: Equatable {
    typealias Model = ModelManager.Model

    /// Whether the chat models could be built now (`ChatModelFactory`, with the keys only seen,
    /// never read).
    enum Chat: Equatable {
        case ready
        /// No key for `account`, which a chosen provider needs.
        case missingKey(APIKeyAccount)
        /// The key was checked this launch and refused.
        case rejectedKey(APIKeyAccount)
        /// Settings → Models can't work as set: a server address, a model name. The words are
        /// the factory's, which say where to fix it.
        case settings(String)
        /// "Use my plan" is on and nobody is signed in.
        case planSignIn
        /// "Use my plan" is on and no plan was seen active.
        case planBuy
        /// "Use my plan" is on and the plan's last payment failed.
        case planFixPayment
        /// The plan is chosen and nothing is left of the month or the packs.
        case planUsedUp
        /// The plan is chosen and nothing is known of it yet: `checking` while a check runs, else it failed or hasn't run.
        case planUnknown(checking: Bool)
        /// The sign-in the plan was asked with has expired.
        case planSignInAgain
        /// The plan isn't available to this account.
        case planRefused
        /// This version of the app is too old for the plan.
        case planUpdateRequired
        /// The plan's server named no model for the Codebase assistant, so With AI can't run on it yet.
        case planNoAssistant
    }

    /// An app task's framework, as the start sheet knows it: its packages on this Mac, and whether its runtime can run it.
    struct Framework: Equatable {
        enum Packages: Hashable {
            case ready
            /// Not here; `bytes` is what fetching them downloads.
            case missing(bytes: Int64)
            case downloading(received: Int64, total: Int64)
            /// The last try failed, in plain words.
            case failed(String)
        }

        /// The framework's name: "Spring Boot".
        var name: String
        var packages: Packages
        /// What is needed to run it, when this computer can't: no runtime, or one too old. Nil when it can.
        var runtime: String?
    }

    /// What fixes an item.
    enum Fix: Hashable {
        /// Paste a key for `account` (the shared `APIKeyField`).
        case chatKey(APIKeyAccount)
        /// Something in Settings → Models that a key won't fix.
        case modelSettings
        /// Download these models (`AppModel.startVoiceDownload`), about `bytes` in all.
        case voiceDownload(models: [Model], bytes: Int64)
        /// Allow the microphone in System Settings, or pick a typed mode.
        case microphoneDenied
        /// Sign in, so the plan can be used; or paste a key instead.
        case planSignIn
        /// Buy the plan, or paste a key instead.
        case planBuy
        /// Fix the plan's payment on the payment company's page, or paste a key instead.
        case planFixPayment
        /// Nothing is left on the plan: buy a pack, or use your own key.
        case planUsedUp
        /// Nothing is known of the plan: try again, or use your own key. Never a purchase.
        case planUnknown(checking: Bool)
        /// Sign in again, or use your own key.
        case planSignInAgain
        /// Use your own key: the plan isn't this account's.
        case planRefused
        /// Update the app, or use your own key: the plan can't be used by this version.
        case planUpdateRequired
        /// Use your own key: the plan has no assistant yet.
        case planNoAssistant
        /// Install or update the runtime an app task's framework runs on.
        case frameworkRuntime
        /// Download an app task's framework packages, or wait for them.
        case frameworkPackages(Framework.Packages)
        /// An online assessment's coding language has no toolchain here: install it, or pick another.
        case toolchain(CodeLanguage)
        /// An online assessment's tests: still coming down (`checking`), or they couldn't be.
        case assessmentTests(checking: Bool)

        /// The start sheet draws these as the compact plan-or-key choice (signed out) or the amber used-up line, which say what Start
        /// waits for themselves.
        var isPlanChoice: Bool {
            switch self {
            case .planSignIn, .planUsedUp: true
            default: false
            }
        }
    }

    struct Item: Identifiable, Equatable {
        var fix: Fix
        /// Sentence case, a few words: "Add your Claude API key".
        var title: String
        /// One line on why, or where it stands ("Downloading 412 MB of 1.2 GB").
        var reason: String

        var id: String {
            switch fix {
            case .chatKey: "chatKey"
            case .modelSettings: "modelSettings"
            case .planSignIn, .planBuy, .planFixPayment, .planUsedUp, .planUnknown, .planSignInAgain, .planRefused, .planUpdateRequired,
                 .planNoAssistant: "plan"
            case .voiceDownload: "voiceDownload"
            case .microphoneDenied: "microphone"
            case .frameworkRuntime: "frameworkRuntime"
            case .frameworkPackages: "frameworkPackages"
            case .toolchain: "runToolchain"
            case .assessmentTests: "runTests"
            }
        }
    }

    struct Inputs {
        var kind: SessionKind
        var mode: IOMode
        var chat: Chat
        var recognition: RecognitionSettings
        /// The voice the setup chose.
        var voice: VoiceSettings
        var downloaded: Set<Model>
        /// Whether Apple's recogniser is installed; nil while macOS hasn't said.
        var appleInstalled: Bool?
        var microphone: MicrophoneAuthorization
        var download: SpeechDownloads.VoiceState
        /// A Learn session, or a Build round: the teacher's model speaks (`InterviewSetup.speaksWithTeacher`).
        var speaksWithTeacher: Bool
        /// The app offers the OpenGrind plan, so a missing key can be swapped for it.
        var offersPlan = false
        /// The used-up words for the plan as last seen: the month's, or the packs'.
        var usedUpTitle = PlanWords.monthUsedUpTitle
        var usedUpReason = "Buy a pack, or use your own key."
        /// Why the plan couldn't be checked, in its words.
        var planProblem: String?
        /// Who the models are for, in the key's reason, when it is neither the interviewer nor the teacher ("assistant").
        var speaker: String?
    }

    /// In order: an app task's framework (`adding(_:)`), the models' key or settings, the voice, the microphone.
    private(set) var items: [Item]
    /// The speech models the session would load that aren't on disk, in download order.
    let missingModels: [Model]

    var isReady: Bool { items.isEmpty }

    /// An app task's framework can't run yet, or an online assessment lacks a part's toolchain or tests: Start waits whatever the
    /// session needs, a practice with no model included.
    var blocksEveryStart: Bool { items.contains { $0.id.hasPrefix("framework") || $0.id.hasPrefix("run") } }

    func item(_ id: String) -> Item? { items.first { $0.id == id } }

    init(_ inputs: Inputs) {
        guard inputs.kind != .practice else {
            items = []
            missingModels = []
            return
        }
        var items: [Item] = []
        if let item = Self.chatItem(inputs) { items.append(item) }
        let missing = Self.speechModels(
            mode: inputs.mode, recognition: inputs.recognition, voice: inputs.voice,
            downloaded: inputs.downloaded, appleInstalled: inputs.appleInstalled
        ).filter { !inputs.downloaded.contains($0) }
        if !missing.isEmpty {
            let bytes = missing.reduce(Int64(0)) { $0 + $1.approximateBytes }
            items.append(Item(
                fix: .voiceDownload(models: missing, bytes: bytes),
                title: inputs.mode == .voice ? "Download the voice models" : inputs.mode == .voiceInTextOut ? "Download the listening models" : "Download the voice",
                reason: Self.downloadReason(inputs, bytes: bytes)))
        }
        if inputs.mode.hearsSpeech, inputs.microphone == .denied || inputs.microphone == .restricted {
            items.append(Item(
                fix: .microphoneDenied, title: "Allow the microphone",
                reason: "\(inputs.mode == .voice ? "Voice mode" : "Talking") needs it. Turn it on in System Settings → Privacy & Security → Microphone, or type instead."))
        }
        self.items = items
        missingModels = missing
    }

    // MARK: - Speech models

    /// Every speech model a session in `mode` would load (`InterviewSession.prepareSpeech`),
    /// whether on disk or not, in the order to download them: what it can't run without first.
    ///
    /// The recogniser is the one `RecognizerChoice.resolve` would pick now, so a downloaded
    /// stand-in for a missing choice counts, as it does when a session starts; with none that
    /// can run, it is the model the session asks for (`RecognizerChoice.missingModel`).
    ///
    /// With Apple's recogniser chosen and macOS not asked yet (`appleInstalled` nil), it counts
    /// as able to run: nothing blocks and nothing is listed to download on a guess, so a quick
    /// click can't start a Parakeet download Apple's would have made needless. For any other
    /// choice an unknown answer counts as not installed, as before.
    static func speechModels(
        mode: IOMode, recognition: RecognitionSettings, voice: VoiceSettings,
        downloaded: Set<Model>, appleInstalled: Bool?
    ) -> [Model] {
        switch mode {
        case .text:
            return []
        case .textInVoiceOut:
            return SpeechStack.ttsModel(for: voice.engine).map { [$0] } ?? []
        case .voice, .voiceInTextOut:
            let choice = RecognizerChoice.resolve(recognition.model) { recognizer in
                recognizer.model.map(downloaded.contains) ?? appleInstalled ?? (recognition.model == .apple)
            }
            var models: [Model] = [.vad]
            if let recognizer = choice.recognizer {
                if let model = recognizer.model { models.append(model) }
            } else if let model = choice.missingModel {
                models.append(model)
            }
            models.append(.streamingASR)
            // Talk and read speaks nothing: no voice to download.
            if mode.speaksAloud, let tts = SpeechStack.ttsModel(for: voice.engine) { models.append(tts) }
            return models
        }
    }

    // MARK: - Words

    private static func chatItem(_ inputs: Inputs) -> Item? {
        let speaker = inputs.speaker ?? (inputs.speaksWithTeacher ? "teacher" : "interviewer")
        switch inputs.chat {
        case .ready:
            return nil
        case .missingKey(let account):
            return Item(fix: .chatKey(account), title: inputs.offersPlan ? "Add a key or use the plan" : "Add your \(account.displayName)",
                        reason: keyReason(account, speaker, offersPlan: inputs.offersPlan))
        case .rejectedKey(let account):
            // The field's own line says it was refused; this says why the key is needed.
            return Item(fix: .chatKey(account), title: inputs.offersPlan ? "Check your key or use the plan" : "Check your \(account.displayName)",
                        reason: keyReason(account, speaker, offersPlan: inputs.offersPlan))
        case .settings(let words):
            return Item(fix: .modelSettings, title: "Finish the model settings", reason: words)
        case .planSignIn:
            return Item(fix: .planSignIn, title: PlanWords.signInTitle, reason: "The plan belongs to your account. Or use your own key.")
        case .planSignInAgain:
            return Item(fix: .planSignInAgain, title: PlanWords.signInAgainTitle, reason: "Sign in again to use your plan, or use your own key.")
        case .planRefused:
            return Item(fix: .planRefused, title: PlanWords.refusedTitle, reason: "Sorry: this account can't use it. Your own key still works.")
        case .planUpdateRequired:
            return Item(fix: .planUpdateRequired, title: PlanWords.updateRequiredTitle,
                        reason: "\(PlanFailure.updateRequired.sentences().reason) Update the app, or use your own key.")
        case .planUnknown(let checking):
            return Item(fix: .planUnknown(checking: checking), title: checking ? "Checking your plan…" : PlanWords.couldntCheckTitle,
                        reason: checking ? "This takes a moment." : inputs.planProblem ?? "OpenGrind hasn't heard from the plan's server yet.")
        case .planBuy:
            return Item(fix: .planBuy, title: PlanWords.noPlanTitle, reason: "Get the monthly plan, buy a pack, or use your own key.")
        case .planFixPayment:
            return Item(fix: .planFixPayment, title: PlanWords.onHoldTitle, reason: "The monthly plan works again once the payment is fixed. Or use your own key.")
        case .planUsedUp:
            return Item(fix: .planUsedUp, title: inputs.usedUpTitle, reason: inputs.usedUpReason)
        case .planNoAssistant:
            return Item(fix: .planNoAssistant, title: "The plan has no assistant yet",
                        reason: "With AI rounds can't run on the plan yet. Your own key works, or practise On your own.")
        }
    }

    /// The same readiness with an app task's framework rows first.
    func adding(_ framework: Framework?) -> SessionReadiness {
        var copy = self
        copy.items = Self.frameworkItems(framework) + items
        return copy
    }

    /// The same readiness with an online assessment's own rows first: the coding language's toolchain, then both parts' tests.
    func adding(run: AssessmentReadiness) -> SessionReadiness {
        var copy = self
        copy.items = Self.runItems(run) + items
        return copy
    }

    /// What an online assessment needs beyond part 2's framework and assistant, as the start sheet knows it.
    struct AssessmentReadiness: Equatable {
        var language: CodeLanguage
        /// The language's toolchain is here; nil while nobody has looked.
        var toolchainFound: Bool?
        /// Both parts' tests are on this Mac; nil while they are being fetched.
        var testsHere: Bool?
    }

    /// An online assessment's rows: the toolchain, then the tests.
    static func runItems(_ run: AssessmentReadiness) -> [Item] {
        var items: [Item] = []
        if run.toolchainFound == false {
            items.append(Item(fix: .toolchain(run.language), title: "Install \(run.language.displayName)",
                              reason: "Part 1 is written in \(run.language.displayName), and it isn't on this computer. Or pick another language."))
        }
        switch run.testsHere {
        case nil:
            items.append(Item(fix: .assessmentTests(checking: true), title: "Getting the tests…",
                              reason: "Both parts' tests are downloaded before the clock starts."))
        case false?:
            items.append(Item(fix: .assessmentTests(checking: false), title: "Download the tests",
                              reason: "The tests couldn't be downloaded. Check the connection and try again."))
        case true?:
            break
        }
        return items
    }

    /// An app task's framework rows: the runtime it needs, then its packages.
    static func frameworkItems(_ framework: Framework?) -> [Item] {
        guard let framework else { return [] }
        var items: [Item] = []
        if let runtime = framework.runtime {
            items.append(Item(fix: .frameworkRuntime, title: "Install what \(framework.name) runs on", reason: runtime))
        }
        let size = { (bytes: Int64) in ByteCountFormatter.string(fromByteCount: bytes, countStyle: .file) }
        let reason: String? = switch framework.packages {
        case .ready: nil
        case .missing(let bytes): "\(framework.name) packages, \(size(bytes)), downloaded once."
        case .downloading(let received, let total): "Downloading \(size(received)) of \(size(total))."
        case .failed(let why): why
        }
        if let reason {
            items.append(Item(fix: .frameworkPackages(framework.packages), title: "Download the \(framework.name) packages", reason: reason))
        }
        return items
    }

    private static func keyReason(_ account: APIKeyAccount, _ speaker: String, offersPlan: Bool) -> String {
        let own = account == .anthropic
            ? "The \(speaker) runs on Claude, with your own key."
            : "Settings → Models uses \(account.provider.displayName) for this session."
        return offersPlan ? own + " The OpenGrind plan needs no key." : own
    }

    private static func downloadReason(_ inputs: Inputs, bytes: Int64) -> String {
        switch inputs.download {
        case .downloading(let progress):
            return "Downloading \(progress.bytesText)."
        case .failed(let problem):
            return problem.message
        case .idle, .finished:
            let size = ByteCountFormatter.string(fromByteCount: bytes, countStyle: .file)
            return downloadWhy(mode: inputs.mode, speaker: inputs.speaksWithTeacher ? "teacher" : "interviewer", size: size)
        }
    }

    /// Why the voice models are worth the download, for a session in `mode` that speaks with `speaker` ("teacher").
    static func downloadWhy(mode: IOMode, speaker: String, size: String) -> String {
        let gives = switch mode {
        case .voiceInTextOut: "let the \(speaker) hear you accurately"
        case .textInVoiceOut: "give the \(speaker) a natural voice"
        default: "give the \(speaker) a natural voice and accurate listening"
        }
        return "These \(gives), on this Mac. \(size), downloaded once."
    }
}
