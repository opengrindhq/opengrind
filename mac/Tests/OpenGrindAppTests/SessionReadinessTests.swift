import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// What a Learn or Interview session still needs before Start, worked out from its inputs.
@Suite("Session readiness")
struct SessionReadinessTests {
    typealias Model = ModelManager.Model

    /// Everything a voice session with the default settings loads.
    static let everything: Set<Model> = [.vad, .batchASR, .streamingASR, .pocketTTS]

    static func inputs(
        _ kind: SessionKind = .interview, _ mode: IOMode = .voice, chat: SessionReadiness.Chat = .ready,
        recognizer: TurnRecognizer = .recommended, engine: VoiceEngine = .pocket, downloaded: Set<Model> = everything,
        apple: Bool = false, microphone: MicrophoneAuthorization = .authorized,
        download: SpeechDownloads.VoiceState = .idle, teacher: Bool = false
    ) -> SessionReadiness.Inputs {
        var recognition = RecognitionSettings()
        recognition.model = recognizer
        var voice = VoiceSettings()
        voice.engine = engine
        return .init(
            kind: kind, mode: mode, chat: chat, recognition: recognition, voice: voice, downloaded: downloaded,
            appleInstalled: apple, microphone: microphone, download: download, speaksWithTeacher: teacher)
    }

    static func readiness(_ inputs: SessionReadiness.Inputs) -> SessionReadiness { SessionReadiness(inputs) }

    @Test func practiceNeedsNothing() {
        let r = Self.readiness(Self.inputs(.practice, .voice, chat: .missingKey(.anthropic), downloaded: [], microphone: .denied))
        #expect(r.isReady)
        #expect(r.missingModels.isEmpty)
    }

    @Test func anAppTasksFrameworkRowsComeFirstAndHoldEveryStart() {
        typealias Framework = SessionReadiness.Framework
        let practice = Self.readiness(Self.inputs(.practice))
        let missing = practice.adding(Framework(name: "Spring Boot", packages: .missing(bytes: 66_000_000)))
        #expect(missing.items.map(\.id) == ["frameworkPackages"])
        #expect(missing.items.first?.title == "Download the Spring Boot packages")
        #expect(missing.items.first?.reason == "Spring Boot packages, 66 MB, downloaded once.")
        #expect(missing.blocksEveryStart)
        #expect(!SetupModel.canStart(needsModels: false, readiness: missing), "On your own waits for the packages too")
        #expect(SetupModel.waitingLine(missing, downloading: false) == "Download the packages to start.")

        let going = practice.adding(Framework(name: "Django", packages: .downloading(received: 3_000_000, total: 12_000_000)))
        #expect(going.items.first?.reason == "Downloading 3 MB of 12 MB.")
        #expect(SetupModel.waitingLine(going, downloading: false) == "Wait for the packages to start.")

        let failed = practice.adding(Framework(name: "Express", packages: .failed("the registry answered 503")))
        #expect(failed.items.first?.reason == "the registry answered 503")

        let old = Self.readiness(Self.inputs(.interview, .text, chat: .missingKey(.anthropic)))
            .adding(Framework(name: "Spring Boot", packages: .ready, runtime: "Spring Boot needs Java 17 or later; this Mac has 11.0.2."))
        #expect(old.items.map(\.id) == ["frameworkRuntime", "chatKey"])
        #expect(old.items.first?.title == "Install what Spring Boot runs on")

        let ready = practice.adding(Framework(name: "Django", packages: .ready))
        #expect(ready.isReady && !ready.blocksEveryStart)
        #expect(SetupModel.canStart(needsModels: false, readiness: ready))
        #expect(!SetupModel.canStart(needsModels: false, readiness: ready, waitsForFramework: true), "nothing known yet holds Start too")
        #expect(practice.adding(nil).items.isEmpty)
    }

    @Test func theRunsSheetBlocksStartUntilBothPartsAreReady() {
        typealias Framework = SessionReadiness.Framework
        typealias Run = SessionReadiness.AssessmentReadiness
        // The assistant's key is there; part 2's packages and runtime, part 1's toolchain and both parts' tests are what's left.
        let base = Self.readiness(Self.inputs(.interview, .text))
        let everything = base.adding(Framework(name: "Django", packages: .missing(bytes: 12_000_000), runtime: "Django needs Python 3.10 or later."))
            .adding(run: Run(language: .java, toolchainFound: false, testsHere: nil))
        #expect(everything.items.map(\.id) == ["runToolchain", "runTests", "frameworkRuntime", "frameworkPackages"])
        #expect(everything.items.first?.title == "Install Java")
        #expect(everything.items[1].title == "Getting the tests…")
        #expect(everything.blocksEveryStart)
        #expect(!SetupModel.canStart(needsModels: true, readiness: everything))
        #expect(SetupModel.waitingLine(everything, downloading: false)
            == "Install Java, wait for the tests, install what the framework runs on and download the packages to start.")

        let failed = base.adding(run: Run(language: .python, toolchainFound: true, testsHere: false))
        #expect(failed.items.map(\.id) == ["runTests"])
        #expect(failed.items.first?.title == "Download the tests")
        #expect(!SetupModel.canStart(needsModels: true, readiness: failed))

        // Nobody has looked for the toolchain yet: no row on a guess.
        let unknown = base.adding(run: Run(language: .python, toolchainFound: nil, testsHere: true))
        #expect(unknown.isReady)

        let ready = base.adding(Framework(name: "Django", packages: .ready)).adding(run: Run(language: .python, toolchainFound: true, testsHere: true))
        #expect(ready.isReady && !ready.blocksEveryStart)
        #expect(SetupModel.canStart(needsModels: true, readiness: ready))
    }

    @Test func textModeNeedsOnlyTheChatModels() {
        let ready = Self.readiness(Self.inputs(.interview, .text, downloaded: [], microphone: .denied))
        #expect(ready.isReady, "no speech models and no microphone in text mode")
        let noKey = Self.readiness(Self.inputs(.learn, .text, chat: .missingKey(.anthropic), downloaded: [], teacher: true))
        #expect(noKey.items.map(\.fix) == [.chatKey(.anthropic)])
        #expect(noKey.items[0].title == "Add your Claude API key")
        #expect(noKey.items[0].reason.contains("teacher"))
        let settings = Self.readiness(Self.inputs(.interview, .text, chat: .settings("Choose a model for the thinker in Settings → Models.")))
        #expect(settings.items.map(\.fix) == [.modelSettings])
        let rejected = Self.readiness(Self.inputs(.interview, .text, chat: .rejectedKey(.gemini)))
        #expect(rejected.items.map(\.fix) == [.chatKey(.gemini)])
        #expect(rejected.items[0].reason.contains("Gemini"))
    }

    @Test func voiceModeNeedsEveryModelTheSessionLoadsInOrder() {
        let r = Self.readiness(Self.inputs(downloaded: []))
        #expect(r.missingModels == [.vad, .batchASR, .streamingASR, .pocketTTS])
        let bytes = r.missingModels.reduce(Int64(0)) { $0 + $1.approximateBytes }
        #expect(r.items.map(\.fix) == [.voiceDownload(models: r.missingModels, bytes: bytes)])
        // One recommended model missing still blocks: a session never starts without its voice.
        let one = Self.readiness(Self.inputs(downloaded: Self.everything.subtracting([.streamingASR])))
        #expect(one.missingModels == [.streamingASR])
    }

    @Test func aDownloadedStandInRecogniserIsEnough() {
        // Ultra chosen, not downloaded; v2 is, and the session would use it.
        let r = Self.readiness(Self.inputs(recognizer: .parakeetUltra))
        #expect(r.isReady)
        // With no recogniser that can run, the chosen one's model is what is missing.
        let none = Self.readiness(Self.inputs(recognizer: .parakeetUltra, downloaded: [.vad, .streamingASR, .pocketTTS]))
        #expect(none.missingModels == [.batchASRUltra])
    }

    @Test func applesRecogniserNeedsNoParakeetOnceInstalled() {
        let installed = Self.readiness(Self.inputs(recognizer: .apple, downloaded: [.vad, .streamingASR, .pocketTTS], apple: true))
        #expect(installed.isReady)
        let notInstalled = Self.readiness(Self.inputs(recognizer: .apple, downloaded: [.vad, .streamingASR, .pocketTTS]))
        #expect(notInstalled.missingModels == [.batchASR], "v2 stands in, as RecognizerChoice.missingModel says")
        var unknown = Self.inputs(recognizer: .apple, downloaded: [.vad, .streamingASR, .pocketTTS])
        unknown.appleInstalled = nil
        #expect(Self.readiness(unknown).isReady, "not yet asked: no Parakeet download on a guess")
        var otherUnknown = Self.inputs(recognizer: .parakeetUltra, downloaded: [.vad, .streamingASR, .pocketTTS])
        otherUnknown.appleInstalled = nil
        #expect(Self.readiness(otherUnknown).missingModels == [.batchASRUltra], "an unknown Apple stands in for nothing else")
    }

    @Test func typedInSpokenOutNeedsOnlyTheVoice() {
        #expect(Self.readiness(Self.inputs(.interview, .textInVoiceOut, downloaded: [])).missingModels == [.pocketTTS])
        #expect(Self.readiness(Self.inputs(.interview, .textInVoiceOut, engine: .kokoro, downloaded: [])).missingModels == [.kokoro])
        #expect(Self.readiness(Self.inputs(.interview, .textInVoiceOut, engine: .system, downloaded: [])).isReady)
        #expect(Self.readiness(Self.inputs(.interview, .textInVoiceOut, microphone: .denied)).isReady, "no microphone without voice input")
    }

    @Test func onlyARefusedMicrophoneBlocksVoiceMode() {
        #expect(Self.readiness(Self.inputs(microphone: .notDetermined)).isReady, "Start asks")
        #expect(Self.readiness(Self.inputs(microphone: .denied)).items.map(\.fix) == [.microphoneDenied])
        #expect(Self.readiness(Self.inputs(microphone: .restricted)).items.map(\.fix) == [.microphoneDenied])
    }

    @Test func itemsComeKeyThenVoiceThenMicrophone() {
        let r = Self.readiness(Self.inputs(chat: .missingKey(.anthropic), downloaded: [.vad], microphone: .denied))
        #expect(r.items.map(\.id) == ["chatKey", "voiceDownload", "microphone"])
    }

    @Test func theVoiceItemSaysWhereTheDownloadIs() {
        let progress = SpeechDownloads.VoiceProgress(fraction: 0.34, bytesDone: 412_000_000, bytesTotal: 1_200_000_000)
        let running = Self.readiness(Self.inputs(downloaded: [], download: .downloading(progress)))
        #expect(running.item("voiceDownload")?.reason == "Downloading 412 MB of 1.2 GB.")
        let failed = Self.readiness(Self.inputs(downloaded: [], download: .failed(DownloadProblem(kind: .offline, detail: "x"))))
        #expect(failed.item("voiceDownload")?.reason == DownloadProblem(kind: .offline, detail: "x").message)
    }
}

/// The voice download's one progress, weighted by size, that never goes back.
@Suite("Voice download progress")
struct VoiceProgressTests {
    typealias Model = ModelManager.Model

    @Test func modelsCountForTheirSize() {
        let models: [Model] = [.vad, .batchASR]
        let (progress, fractions) = SpeechDownloads.voiceProgress(
            models: models, statuses: [.vad: .idle, .batchASR: .downloading(progress: 0.5)], downloaded: [.vad], last: [:])
        #expect(fractions == [.vad: 1, .batchASR: 0.5])
        #expect(progress.bytesTotal == Model.vad.approximateBytes + Model.batchASR.approximateBytes)
        #expect(progress.bytesDone == Model.vad.approximateBytes + Model.batchASR.approximateBytes / 2)
        #expect(abs(progress.fraction - Double(progress.bytesDone) / Double(progress.bytesTotal)) < 1e-9)
    }

    @Test func aModelWithNoProgressHoldsWhatItHadUntilItLands() {
        let models: [Model] = [.pocketTTS]
        let (start, f1) = SpeechDownloads.voiceProgress(models: models, statuses: [.pocketTTS: .downloading(progress: nil)], downloaded: [], last: [:])
        #expect(start.fraction == 0)
        let (held, _) = SpeechDownloads.voiceProgress(
            models: models, statuses: [.pocketTTS: .downloading(progress: nil)], downloaded: [], last: [.pocketTTS: 0.4])
        #expect(held.fraction == 0.4, "nil progress doesn't send the bar back")
        let (loading, _) = SpeechDownloads.voiceProgress(models: models, statuses: [.pocketTTS: .loading], downloaded: [], last: f1)
        #expect(loading.fraction == 1, "past the download counts whole")
    }

    @Test func neverGoesBack() {
        let (progress, fractions) = SpeechDownloads.voiceProgress(
            models: [.batchASR], statuses: [.batchASR: .downloading(progress: 0.1)], downloaded: [], last: [.batchASR: 0.8])
        #expect(progress.fraction == 0.8)
        #expect(fractions[.batchASR] == 0.8)
        let (failed, _) = SpeechDownloads.voiceProgress(
            models: [.batchASR], statuses: [.batchASR: .failed("x")], downloaded: [], last: [.batchASR: 0.6])
        #expect(failed.fraction == 0.6, "a failure keeps what was fetched; a retry carries on from it")
    }

    @Test func aModelAddedMidRunDoesNotSendTheBarBack() {
        let (first, f1) = SpeechDownloads.voiceProgress(
            models: [.vad], statuses: [.vad: .downloading(progress: 0.8)], downloaded: [], last: [:])
        #expect(first.fraction == 0.8)
        // A much larger model joins the run: the total grows, the bar holds where it was.
        let (grown, _) = SpeechDownloads.voiceProgress(
            models: [.vad, .batchASR], statuses: [.vad: .downloading(progress: 0.9), .batchASR: .idle], downloaded: [],
            last: f1, floor: first.fraction)
        #expect(grown.fraction == first.fraction)
        #expect(grown.bytesTotal == Model.vad.approximateBytes + Model.batchASR.approximateBytes, "the bytes say the total grew")
    }

    @Test func onlyAStageChangeLooksAtTheDiskAgain() {
        #expect(!SpeechDownloads.stagesDiffer([.vad: .downloading(progress: 0.1)], [.vad: .downloading(progress: 0.2)]))
        #expect(SpeechDownloads.stagesDiffer([.vad: .downloading(progress: 0.9)], [.vad: .loading]))
        #expect(SpeechDownloads.stagesDiffer([.vad: .downloading(progress: 0.9)], [.vad: .failed("x")]))
        #expect(SpeechDownloads.stagesDiffer([:], [.vad: .downloading(progress: nil)]))
        #expect(!SpeechDownloads.stagesDiffer([:], [.vad: .idle]))
    }

    @Test func alreadyDownloadedModelsCountWhole() {
        let (progress, _) = SpeechDownloads.voiceProgress(
            models: [.vad, .streamingASR], statuses: [:], downloaded: [.vad, .streamingASR], last: [:])
        #expect(progress.fraction == 1)
        let (empty, _) = SpeechDownloads.voiceProgress(models: [], statuses: [:], downloaded: [], last: [:])
        #expect(empty.fraction == 1 && empty.bytesTotal == 0)
    }

    @Test func wordsForTheScreens() {
        let progress = SpeechDownloads.VoiceProgress(fraction: 0.349, bytesDone: 412_000_000, bytesTotal: 1_200_000_000)
        #expect(progress.bytesText == "412 MB of 1.2 GB")
        #expect(progress.percentText == "34%")
    }
}

/// A download that stopped, in plain words.
@Suite("Download problems")
struct DownloadProblemTests {
    @Test func offline() {
        for code in [URLError.Code.notConnectedToInternet, .networkConnectionLost, .timedOut, .cannotFindHost] {
            #expect(DownloadProblem(URLError(code)).kind == .offline)
        }
        let problem = DownloadProblem(URLError(.notConnectedToInternet))
        #expect(problem.message == "No internet connection. Retry when you're online.")
        #expect(problem.stopsTheRest)
    }

    @Test func diskFullWinsOverCouldNotSave() {
        #expect(DownloadProblem(CocoaError(.fileWriteOutOfSpace)).kind == .diskFull)
        // "The file “Models” couldn't be saved in the folder “FluidAudio”", because the disk is full.
        let wrapped = NSError(domain: NSCocoaErrorDomain, code: CocoaError.fileWriteUnknown.rawValue, userInfo: [
            NSUnderlyingErrorKey: NSError(domain: NSPOSIXErrorDomain, code: Int(ENOSPC)),
        ])
        #expect(DownloadProblem(wrapped).kind == .diskFull)
    }

    @Test func couldNotSave() {
        #expect(DownloadProblem(CocoaError(.fileWriteNoPermission)).kind == .cannotSave)
        #expect(DownloadProblem(CocoaError(.fileWriteUnknown)).kind == .cannotSave)
        #expect(DownloadProblem(NSError(domain: NSPOSIXErrorDomain, code: Int(EACCES))).kind == .cannotSave)
        #expect(DownloadProblem(URLError(.cannotWriteToFile)).kind == .cannotSave)
    }

    @Test func server() {
        #expect(DownloadProblem(URLError(.badServerResponse)).kind == .server)
        let words = NSError(domain: "Downloader", code: 1, userInfo: [NSLocalizedDescriptionKey: "Download failed with HTTP 503"])
        #expect(DownloadProblem(words).kind == .server)
        #expect(!DownloadProblem(words).stopsTheRest, "another model may still come")
    }

    @Test func anythingElseJustStopped() {
        struct Odd: Error {}
        let problem = DownloadProblem(Odd())
        #expect(problem.kind == .other)
        #expect(problem.message == "The download stopped. Try again.")
    }

    @Test func theDetailNamesNoOutsideSite() {
        let text = DownloadProblem.scrubbed("Hugging Face rate limit at https://example.org/x/y?z=1, HuggingFace said no")
        #expect(!text.lowercased().contains("hugging"))
        #expect(!text.contains("http"))
    }

    @Test func theDetailShowsNoFolderOrRepository() {
        let text = DownloadProblem.scrubbed(
            "The file “/Users/jane/Library/Application Support/FluidAudio/Models/parakeet-tdt-0.6b-v2-coreml/Encoder.mlmodelc” "
                + "couldn't be saved. Fetching FluidInference/parakeet-tdt-0.6b-v2-coreml failed; see ~/.cache/fluidaudio/Models/x.bin.")
        #expect(!text.contains("/Users"))
        #expect(!text.contains("jane"))
        #expect(!text.contains("Application Support"))
        #expect(!text.contains("FluidInference"))
        #expect(!text.contains("parakeet-tdt"))
        #expect(!text.contains(".cache"))
        #expect(text.contains("Encoder.mlmodelc"), "the last part of a path is kept: \(text)")
        #expect(text.contains("x.bin"))
        #expect(DownloadProblem.scrubbed("The network connection was lost.") == "The network connection was lost.")
    }

    @Test func messagesArePlainWords() {
        for kind in DownloadFailureKind.allCases {
            let problem = DownloadProblem(kind: kind, detail: "The file “Models” couldn't be saved in the folder “FluidAudio”.")
            #expect(!problem.message.contains("FluidAudio"))
            #expect(problem.message.hasSuffix("."))
        }
    }
}

/// The voice download carries on at the next launch only on a person's own launch.
@MainActor
@Suite("Voice download resume", .serialized)
struct VoiceDownloadResumeTests {
    @Test func noTestTourDemoOrDataRootLaunchResumes() {
        let launches: [[String]] = [
            ["--data-root=/tmp/x"], ["--demo"], ["--screens-tour", "--data-root=/tmp/x"], ["--snapshots=/tmp/s"],
            ["--click-tour"], ["--autoplay", "--demo"], ["--solution-tour"], [],
        ]
        for arguments in launches {
            let options = LaunchOptions.parse(["/x/OpenGrind"] + arguments, environment: [:])
            #expect(!options.resumesDownloads, "\(arguments)")
            #expect(!AppModel.resumesVoiceDownload(options: options, asked: [.vad]), "\(arguments)")
        }
        let noKeychain = LaunchOptions.parse(["/x/OpenGrind"], environment: ["OPENGRIND_NO_KEYCHAIN": "1"])
        #expect(!noKeychain.resumesDownloads)
        // A person's own launch would, but never inside a test run.
        #expect(LaunchOptions.parse(["/x/OpenGrind"], environment: [:]).usesKeychain)
        #expect(LaunchOptions.isTestProcess)
    }

    @Test func resumeForgetsWhatTodaysSettingsDontNeedAndWhatKeepsFailing() throws {
        let suite = "opengrind.tests.voiceResume.\(UUID().uuidString)"
        let defaults = try #require(UserDefaults(suiteName: suite))
        defer { defaults.removePersistentDomain(forName: suite) }
        let temp = TemporaryDirectory()
        let downloads = SpeechDownloads(speech: SpeechStack(paths: OpenGrindPaths(root: temp.url)), defaults: defaults)
        typealias Model = ModelManager.Model

        // Asked at an earlier launch, then Settings → Voice moved away from it: nothing resumes.
        defaults.set([Model.kokoro.rawValue], forKey: SpeechDownloads.askedDefaultsKey)
        #expect(!downloads.resumeIfAsked(needed: [.pocketTTS]))
        #expect(SpeechDownloads.askedModels(in: defaults).isEmpty)

        // Failed to resume twice in a row, not for being offline: it stops resuming.
        defaults.set([Model.vocabularyBoost.rawValue], forKey: SpeechDownloads.askedDefaultsKey)
        defaults.set([Model.vocabularyBoost.rawValue: SpeechDownloads.resumeGiveUp], forKey: SpeechDownloads.resumeFailuresKey)
        #expect(!downloads.resumeIfAsked(needed: [.vocabularyBoost]))
        #expect(SpeechDownloads.askedModels(in: defaults).isEmpty)
        #expect(downloads.voice == .idle)

        // Settings changed while asked: the unneeded one is forgotten, the needed one kept.
        defaults.set([Model.kokoro.rawValue, Model.vocabularyBoost.rawValue], forKey: SpeechDownloads.askedDefaultsKey)
        downloads.forgetAsked(except: [.vocabularyBoost])
        #expect(SpeechDownloads.askedModels(in: defaults) == [.vocabularyBoost])
        _ = temp
    }

    @Test func aTestLaunchWithTheFlagSetStartsNothing() async {
        let key = SpeechDownloads.askedDefaultsKey
        let defaults = TestApp.defaults()
        defaults.set([ModelManager.Model.vad.rawValue], forKey: key)
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]), defaults: defaults)
        for _ in 0..<5 { await Task.yield() }
        #expect(app.speechDownloadsIfMade == nil, "no speech stack, no download")
        #expect(defaults.stringArray(forKey: key) == [ModelManager.Model.vad.rawValue], "the flag is left for the person's own launch")
        _ = temp
    }
}

/// Whether the chat models could be built, seen without reading a key.
@MainActor
@Suite("Chat readiness", .serialized)
struct ChatReadinessTests {
    @Test func aMissingKeyThenASavedOne() throws {
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        #expect(app.chatReadiness(speaksWithTeacher: false) == .missingKey(.anthropic))
        let text = app.sessionReadiness(kind: .interview, mode: .text)
        #expect(text.items.map(\.fix) == [.chatKey(.anthropic)])
        try app.keys.setKey("sk-ant-a-key-long-enough-to-mask", for: .anthropic)
        #expect(app.chatReadiness(speaksWithTeacher: false) == .missingKey(.anthropic), "presence is kept, not asked on every redraw")
        // Every screen saves through the key's controller, which looks again.
        app.keyController(.anthropic).refresh()
        #expect(app.chatReadiness(speaksWithTeacher: false) == .ready)
        #expect(app.sessionReadiness(kind: .interview, mode: .text).isReady)
        #expect(app.sessionReadiness(kind: .practice, mode: .voice).isReady)
        _ = temp
    }

    @Test func theTeachersProviderCountsForLearn() throws {
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        try app.keys.setKey("sk-ant-a-key-long-enough-to-mask", for: .anthropic)
        app.settings.models.teacher = RoleModel(provider: .gemini, model: "gemini-flash", effort: app.settings.models.teacher.effort)
        #expect(app.chatReadiness(speaksWithTeacher: false) == .ready, "an interview doesn't build the teacher")
        #expect(app.chatReadiness(speaksWithTeacher: true) == .missingKey(.gemini))
        _ = temp
    }

    @Test func aServerWithNoModelNameIsASettingsProblem() throws {
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        try app.keys.setKey("sk-ant-a-key-long-enough-to-mask", for: .anthropic)
        app.settings.models.thinker = RoleModel(provider: .ollama, model: " ", effort: app.settings.models.thinker.effort)
        guard case .settings(let words) = app.chatReadiness(speaksWithTeacher: false) else {
            Issue.record("expected a settings problem")
            return
        }
        #expect(words.contains("Settings → Models"))
        _ = temp
    }
}

/// The key's line under the field: a check that couldn't tell is a warning, not a tick.
@MainActor
@Suite("Key status line")
struct KeyStatusLineTests {
    @Test func anUnverifiableKeyIsAWarning() async {
        let keys = APIKeyStore(backend: InMemorySecretBackend(), environment: [:])
        // Nothing listens on port 1: the check can't reach the server.
        let verifier = APIKeyVerifier(baseURLs: [.anthropic: URL(string: "http://127.0.0.1:1")!])
        let controller = APIKeyController(account: .anthropic, keys: keys, verifier: verifier)
        controller.refresh()
        #expect(controller.keyState == .missing)
        #expect(!controller.looksGood)
        controller.draft = "sk-ant-a-key-long-enough-to-mask"
        await controller.save()
        #expect(controller.keyState == .unverified)
        #expect(!controller.looksGood, "no green tick for a key nothing has accepted")
        #expect(controller.statusLine.tone == .warning)
        #expect(controller.statusLine.text == "Saved. Couldn't check it now; it's checked again when a session starts.")
    }

    @Test func savedAndRejectedRead() {
        let keys = APIKeyStore(backend: InMemorySecretBackend([.anthropic: "sk-ant-a-key-long-enough-to-mask"]), environment: [:])
        let controller = APIKeyController(account: .anthropic, keys: keys, verifier: nil)
        controller.refresh()
        #expect(controller.keyState == .saved)
        #expect(controller.looksGood)
        #expect(controller.statusLine.tone == .neutral)
    }
}
