import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// Cloned voices in the app: the pickers' list, rename and delete, the recorder (with a fake
/// microphone) and Add a voice (with a fake cloner). Nothing here opens the microphone.
@Suite("Voice cloning", .serialized)
@MainActor
struct VoiceCloneTests {
    static let priya = ClonedVoice(id: UUID(), name: "Priya", created: Date(timeIntervalSince1970: 1_793_000_000), seconds: 9.4)
    static let sam = ClonedVoice(id: UUID(), name: "Sam's voice", created: Date(timeIntervalSince1970: 1_793_100_000), seconds: 7.1)

    // MARK: - The list

    @Test func clonesAreListedAfterPocketTTSsOwnVoices() {
        let options = VoiceCatalog.options(for: .pocket, clones: [Self.priya, Self.sam])
        #expect(options.first?.id == nil && options.first?.name == "Michael")
        #expect(options.dropFirst().first?.name == "Eve")
        #expect(options.filter { !$0.isClone }.count == 16)
        let clones = options.filter(\.isClone)
        #expect(clones.map(\.name) == ["Priya", "Sam's voice"])
        #expect(clones.map(\.id) == [VoiceSettings.clone(Self.priya.id).voice, VoiceSettings.clone(Self.sam.id).voice])
        #expect(Array(options.suffix(2)) == clones, "after the bundled ones")
        #expect(!VoiceCatalog.options(for: .kokoro, clones: [Self.priya]).contains { $0.isClone }, "only PocketTTS clones")
    }

    /// Choosing a clone while Kokoro is the engine (Use, or Save in Add a voice) switches the
    /// engine to PocketTTS, and the pickers' engine-change handler used to clear the voice.
    @Test func aCloneChosenFromAnotherEngineStaysChosen() {
        let chosen = VoiceSettings.clone(Self.priya.id)
        #expect(VoiceCatalog.keepingVoice(chosen, clones: [Self.priya]) == chosen)
        var kokoroName = VoiceSettings()
        kokoroName.voice = "af_bella"
        #expect(VoiceCatalog.keepingVoice(kokoroName, clones: [Self.priya]).voice == nil, "a Kokoro voice on PocketTTS goes")
        var cloneOnKokoro = chosen
        cloneOnKokoro.engine = .kokoro
        #expect(VoiceCatalog.keepingVoice(cloneOnKokoro, clones: [Self.priya]).voice == nil, "and a clone on Kokoro")
    }

    @Test func aPickerNamesTheCloneOrSaysItIsGone() {
        #expect(VoiceCatalog.name(of: .clone(Self.priya.id), clones: [Self.priya]) == "Priya")
        #expect(VoiceCatalog.name(of: .clone(Self.priya.id), clones: []) == "Deleted voice")
        #expect(VoiceCatalog.name(of: VoiceSettings(), clones: []) == "Michael")
    }

    // MARK: - Rename and delete

    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first")) func deletingTheChosenVoiceGoesBackToTheDefault() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try app.clonedVoiceFiles.write(VoiceClipFixtures.speech(seconds: 6), for: Self.priya.id)
        app.addClonedVoice(Self.sam)
        app.addClonedVoice(Self.priya)
        #expect(app.settings.voice == .clone(Self.priya.id), "a new voice becomes the interviewer's")
        #expect(app.settings.clonedVoices.map(\.name) == ["Sam's voice", "Priya"])

        try await eventually { app.repo != nil }
        app.selectedProblemID = app.allEntries(limit: 1).first?.id
        let setup = try #require(app.setup)
        #expect(setup.voice == .clone(Self.priya.id), "the setup starts with it too")

        app.deleteClonedVoice(Self.priya.id)
        #expect(app.settings.clonedVoices.map(\.name) == ["Sam's voice"])
        #expect(app.settings.voice == VoiceSettings(), "back to Alba")
        #expect(setup.voice == VoiceSettings(), "and so is an open setup")
        #expect(!app.clonedVoiceFiles.clipExists(for: Self.priya), "its recording is gone")
        let saved = try SettingsStore(paths: app.paths).load()
        #expect(saved.clonedVoices.map(\.id) == [Self.sam.id] && saved.voice == VoiceSettings())

        // Deleting one that isn't chosen leaves the choice alone.
        app.settings.voice.voice = "paul"
        app.deleteClonedVoice(Self.sam.id)
        #expect(app.settings.voice.voice == "paul")
        #expect(app.settings.clonedVoices.isEmpty)
    }

    @Test func renamingTrimsAndRefusesAnEmptyName() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.addClonedVoice(Self.priya)
        app.renameClonedVoice(Self.priya.id, to: "  Priya, calm  ")
        #expect(app.settings.clonedVoices.first?.name == "Priya, calm")
        app.renameClonedVoice(Self.priya.id, to: "   ")
        #expect(app.settings.clonedVoices.first?.name == "Priya, calm")
    }

    // MARK: - The recorder

    @Test func aRefusedMicrophoneIsNeverOpened() async {
        let rig = RecorderRig(authorization: .denied)
        await rig.recorder.record()
        #expect(rig.recorder.phase == .failed)
        #expect(rig.recorder.problem == MicrophonePermission.deniedMessage)
        #expect(rig.inputsMade == 0, "no input was made, so nothing opened the microphone")

        let asked = RecorderRig(authorization: .notDetermined, grants: false)
        await asked.recorder.record()
        #expect(asked.asked == 1, "asked once")
        #expect(asked.recorder.problem == MicrophonePermission.refusedMessage)
        #expect(asked.inputsMade == 0)
    }

    @Test(.timeLimit(.minutes(10)))
    func itStopsByItselfAtTenSeconds() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        #expect(rig.recorder.phase == .recording)
        let input = try #require(rig.input)
        #expect(input.isRunning)
        // 48 kHz, as a Mac's microphone delivers it; 10.5 s arrive.
        input.feed(VoiceClipFixtures.speech(seconds: 10.5, rate: 48_000), rate: 48_000)
        try await eventually { rig.recorder.phase != .recording }
        #expect(rig.recorder.phase == .recorded)
        #expect(!input.isRunning, "the microphone is closed at the limit")
        let recording = try #require(rig.recorder.recording)
        #expect(abs(Double(recording.count) / VoiceClip.sampleRate - 10) < 0.01, "cut to 10 s, at 24 kHz")
        #expect(rig.recorder.isUsable)
        #expect(rig.recorder.problem == nil)
        #expect(rig.recorder.level == 0)
    }

    @Test(.timeLimit(.minutes(10)))
    func itShowsTheLevelAndCountdownWhileRecording() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        let input = try #require(rig.input)
        input.feed(VoiceClipFixtures.speech(seconds: 4), rate: VoiceClip.sampleRate)
        try await eventually { rig.recorder.elapsed >= 4 }
        #expect(rig.recorder.phase == .recording)
        #expect(abs(rig.recorder.remaining - 6) < 0.01)
        #expect(rig.recorder.level > 0.3, "speech at about −15 dBFS fills the meter well past a third")
        rig.recorder.stop()
        #expect(!input.isRunning)
        #expect(rig.recorder.phase == .recorded)
    }

    @Test(.timeLimit(.minutes(10)))
    func aShortOrSilentTakeSaysWhyAndCanBeHeard() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        rig.input?.feed(VoiceClipFixtures.speech(seconds: 2), rate: VoiceClip.sampleRate)
        try await eventually { rig.recorder.elapsed >= 2 }
        rig.recorder.stop()
        #expect(rig.recorder.phase == .failed)
        #expect(rig.recorder.problem?.hasPrefix("Only 1.8 s of speech") == true, "\(rig.recorder.problem ?? "nil")")
        #expect(rig.recorder.recording != nil, "kept, to hear what went wrong")
        #expect(!rig.recorder.isUsable)

        await rig.recorder.record()
        #expect(rig.recorder.phase == .recording, "Record again")
        #expect(rig.recorder.recording == nil && rig.recorder.problem == nil)
        rig.input?.feed([Float](repeating: 0, count: 6 * 24_000), rate: VoiceClip.sampleRate)
        try await eventually { rig.recorder.elapsed >= 6 }
        rig.recorder.stop()
        #expect(rig.recorder.problem == VoiceClip.Problem.silent.localizedDescription)
        #expect(rig.inputsMade == 2)
    }

    @Test func discardClosesTheMicrophone() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        let input = try #require(rig.input)
        rig.recorder.discard()
        #expect(!input.isRunning)
        #expect(rig.recorder.phase == .idle)
        input.feed(VoiceClipFixtures.speech(seconds: 1), rate: VoiceClip.sampleRate)
        try await Task.sleep(for: .milliseconds(100))  // quiet: a late block from the closed input is ignored
        #expect(rig.recorder.elapsed == 0, "a late block from the closed input is ignored")
    }

    @Test(.timeLimit(.minutes(10)))
    func aMicrophoneThatGoesQuietMidRecordingEndsItInsteadOfHanging() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        let input = try #require(rig.input)
        input.feed(VoiceClipFixtures.speech(seconds: 1), rate: VoiceClip.sampleRate)
        // Nothing more arrives, as when a device change took the input away.
        try await eventually { rig.recorder.phase != .recording }
        #expect(rig.recorder.phase == .failed)
        #expect(rig.recorder.problem?.hasPrefix("The microphone stopped sending sound") == true, "\(rig.recorder.problem ?? "nil")")
        #expect(!input.isRunning)
    }

    @Test(.timeLimit(.minutes(10)))
    func aMicrophoneLostAfterEnoughSpeechKeepsTheRecording() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        let input = try #require(rig.input)
        input.feed(VoiceClipFixtures.speech(seconds: 8), rate: VoiceClip.sampleRate)
        try await eventually { rig.recorder.elapsed >= 8 }
        input.onProblem?("The microphone stopped after an audio device change: gone")
        try await eventually { rig.recorder.phase != .recording }
        #expect(rig.recorder.phase == .recorded, "\(rig.recorder.problem ?? "nil")")
        #expect(rig.recorder.isUsable)
    }

    @Test(.timeLimit(.minutes(10)))
    func aNewSampleRateMidRecordingKeepsItOnePiece() async throws {
        let rig = RecorderRig()
        await rig.recorder.record()
        let input = try #require(rig.input)
        // A USB microphone at 48 kHz, then AirPods at 24 kHz after a device change.
        input.feed(VoiceClipFixtures.speech(seconds: 4, rate: 48_000), rate: 48_000)
        input.feed(VoiceClipFixtures.speech(seconds: 4, rate: 24_000), rate: 24_000)
        try await eventually { rig.recorder.elapsed >= 7.9 }
        rig.recorder.stop()
        let recording = try #require(rig.recorder.recording)
        #expect(abs(Double(recording.count) / VoiceClip.sampleRate - 8) < 0.05, "8 s, not 4 s of 48 kHz read as 24 kHz")
    }

    @Test func anInputThatWontStartIsAFailure() async {
        let rig = RecorderRig(inputFails: true)
        await rig.recorder.record()
        #expect(rig.recorder.phase == .failed)
        #expect(rig.recorder.problem == "The microphone couldn't start: no input device")
    }

    // MARK: - Add a voice

    @Test(.timeLimit(.minutes(10)))
    func aRecordingIsClonedPreviewedAndSaved() async throws {
        let rig = CloneRig()
        let model = rig.model
        #expect(!model.canClone, "nothing recorded yet")
        await model.recorder.record()
        rig.recorderRig.input?.feed(VoiceClipFixtures.speech(seconds: 8), rate: VoiceClip.sampleRate)
        try await eventually { model.recorder.elapsed >= 8 }
        model.recorder.stop()
        #expect(model.canClone)
        model.name = "  "
        #expect(!model.canClone, "a voice needs a name")
        model.name = " Priya "

        await model.clone()
        let voice = try #require(model.pendingVoice)
        #expect(voice.name == "Priya")
        #expect(abs((voice.seconds ?? 0) - 7.91) < 0.05, "the take, its trailing pause trimmed")
        #expect(rig.cloner.steps == [.downloadingEncoder(fraction: 0.5), .encoding])
        #expect(rig.cloner.seenStages.contains(.cloning(.downloadingEncoder(fraction: 0.5))), "progress reached the sheet")
        #expect(rig.cloner.clones.map(\.id) == [voice.id])
        #expect(abs(rig.cloner.clones[0].peak - 0.89) < 0.01, "levelled before cloning")

        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.closeAddVoice(saving: model.finish())
        await model.cancel()  // the sheet's onDisappear after Save
        #expect(rig.cloner.discarded.isEmpty, "a saved voice is kept")
        #expect(app.settings.clonedVoices == [voice])
        #expect(app.settings.voice == .clone(voice.id))
    }

    @Test(.timeLimit(.minutes(10)))
    func backOrCancelDeletesTheVoiceMade() async throws {
        let rig = CloneRig()
        let model = rig.model
        model.source = .upload
        model.setUpload(.init(fileName: "intro.m4a", samples: VoiceClipFixtures.speech(seconds: 8)))
        #expect(model.name == "intro", "named after the file")
        await model.clone()
        let first = try #require(model.pendingVoice)
        await model.back()
        #expect(model.stage == .choosing)
        #expect(rig.cloner.discarded == [first.id])

        await model.clone()
        let second = try #require(model.pendingVoice)
        await model.cancel()
        #expect(rig.cloner.discarded == [first.id, second.id])
    }

    @Test(.timeLimit(.minutes(10)))
    func aFailedCloneSaysWhyAndCleansUp() async throws {
        let rig = CloneRig(cloneFails: true)
        let model = rig.model
        model.source = .upload
        model.setUpload(.init(fileName: "intro.wav", samples: VoiceClipFixtures.speech(seconds: 6)))
        await model.clone()
        #expect(model.stage == .failed("The voice couldn't be made: the encoder ran out of memory"))
        #expect(rig.cloner.discarded.count == 1)
        await model.back()
        #expect(model.stage == .choosing)
        #expect(model.canClone)
    }

    @Test func aLongUploadIsClonedFromTheChosenTenSeconds() async throws {
        let rig = CloneRig()
        let model = rig.model
        model.source = .upload
        // 12 s of silence, then 14 s of speech.
        let samples = VoiceClipFixtures.silence(seconds: 12) + VoiceClipFixtures.speech(seconds: 14)
        model.setUpload(.init(fileName: "call.mp3", samples: samples))
        let upload = try #require(model.upload)
        #expect(upload.isLong)
        #expect(model.window == 0...10)
        #expect(model.clipProblem?.hasPrefix(VoiceClip.Problem.silent.localizedDescription) == true)
        #expect(model.clipProblem?.hasSuffix("Move the 10 seconds to where the voice speaks.") == true)
        #expect(!model.canClone)

        model.start = 40
        #expect(model.window == 16...26, "clamped to the end")
        #expect(model.clipProblem == nil)
        model.start = 13
        #expect(model.window == 13...23)
        await model.clone()
        // 13–23 s is all speech (from 0 to 10 would have been refused as silent); the last
        // word ends at 22.76 s and 0.15 s is kept after it.
        let voice = try #require(model.pendingVoice)
        #expect(abs((voice.seconds ?? 0) - 9.91) < 0.03, "\(voice.seconds ?? 0) s")
    }

    @Test func anUnreadableFileSaysSo() async {
        let rig = CloneRig(readFails: true)
        let model = rig.model
        model.source = .upload
        await model.choose(URL(fileURLWithPath: "/tmp/notes.txt"))
        #expect(model.upload == nil)
        #expect(model.clipProblem == "OpenGrind couldn't read notes.txt. Use a WAV, M4A, MP3 or AIFF file.")
        #expect(!model.canClone)
    }

    @Test func aShortUploadIsRefused() {
        let rig = CloneRig()
        let model = rig.model
        model.source = .upload
        model.setUpload(.init(fileName: "hi.wav", samples: VoiceClipFixtures.speech(seconds: 2)))
        #expect(model.clipProblem?.hasPrefix("Only") == true)
        #expect(!model.canClone)
    }
}

// MARK: - Fakes

enum VoiceClipFixtures {
    /// Syllables of a voiced buzz at about −15 dBFS, a pause after every fourth.
    static func speech(seconds: Double, rate: Double = VoiceClip.sampleRate) -> [Float] {
        (0..<Int(seconds * rate)).map { index in
            let t = Double(index) / rate
            let word = t.truncatingRemainder(dividingBy: 1.0)
            let syllable = word.truncatingRemainder(dividingBy: 0.2)
            guard word < 0.8, syllable < 0.16 else { return 0 }
            return 0.3 * Float(sin(Double.pi * syllable / 0.16) * sin(2 * Double.pi * 160 * t))
        }
    }

    static func silence(seconds: Double) -> [Float] {
        [Float](repeating: 0, count: Int(seconds * VoiceClip.sampleRate))
    }
}

/// A microphone the test speaks for.
@MainActor
final class FakeRecordingInput: VoiceRecordingInput {
    private var receive: (@Sendable ([Float], Double) -> Void)?
    private(set) var isRunning = false
    let fails: Bool

    init(fails: Bool = false) {
        self.fails = fails
    }

    enum Failure: Error, LocalizedError {
        case noDevice
        var errorDescription: String? { "no input device" }
    }

    private(set) var onProblem: (@Sendable (String) -> Void)?

    func start(_ receive: @escaping @Sendable ([Float], Double) -> Void, onProblem: @escaping @Sendable (String) -> Void) async throws {
        if fails { throw Failure.noDevice }
        self.receive = receive
        self.onProblem = onProblem
        isRunning = true
    }

    func stop() {
        isRunning = false
    }

    /// Delivers `samples` in 0.1 s blocks, as fast as it can (a closed input still delivers a
    /// late block, as a real tap can).
    func feed(_ samples: [Float], rate: Double) {
        let block = Int(rate / 10)
        var start = 0
        while start < samples.count {
            receive?(Array(samples[start..<min(samples.count, start + block)]), rate)
            start += block
        }
    }
}

/// A recorder on fake microphones, counting the inputs made and the permission prompts.
@MainActor
final class RecorderRig {
    @MainActor final class Log {
        var inputs: [FakeRecordingInput] = []
        var asked = 0
    }

    let recorder: VoiceRecorder
    private let log = Log()
    var input: FakeRecordingInput? { log.inputs.last }
    var inputsMade: Int { log.inputs.count }
    var asked: Int { log.asked }

    init(authorization: MicrophoneAuthorization = .authorized, grants: Bool = true, inputFails: Bool = false) {
        let log = log
        recorder = VoiceRecorder(environment: .init(
            authorization: { authorization },
            requestAccess: {
                await MainActor.run { log.asked += 1 }
                return grants
            },
            makeInput: {
                let input = FakeRecordingInput(fails: inputFails)
                log.inputs.append(input)
                return input
            }))
    }
}

/// A cloner that remembers what it was given.
@MainActor
final class FakeCloner {
    struct Clone {
        var id: UUID
        var peak: Float
        var first: Float
    }

    var clones: [Clone] = []
    var steps: [VoiceCloneStep] = []
    var seenStages: [AddVoiceModel.Stage] = []
    var discarded: [UUID] = []
}

@MainActor
final class CloneRig {
    let recorderRig = RecorderRig()
    let cloner = FakeCloner()
    let model: AddVoiceModel

    init(cloneFails: Bool = false, readFails: Bool = false) {
        let cloner = cloner
        let box = ModelBox()
        model = AddVoiceModel(
            host: nil,
            backend: .init(
                read: { _ in
                    if readFails { throw CocoaError(.fileReadCorruptFile) }
                    return VoiceClipFixtures.speech(seconds: 6)
                },
                clone: { id, clip, progress in
                    for step in [VoiceCloneStep.downloadingEncoder(fraction: 0.5), .encoding] {
                        await progress(step)
                        await MainActor.run {
                            cloner.steps.append(step)
                            if let stage = box.model?.stage { cloner.seenStages.append(stage) }
                        }
                    }
                    let peak = clip.map(abs).max() ?? 0
                    await MainActor.run { cloner.clones.append(.init(id: id, peak: peak, first: clip.first ?? 0)) }
                    if cloneFails { throw CloneFailure.memory }
                },
                discard: { id in await MainActor.run { cloner.discarded.append(id) } }),
            recorder: recorderRig.recorder, player: SilentClipPlayer())
        box.model = model
    }
}

@MainActor
private final class ModelBox {
    weak var model: AddVoiceModel?
}

private enum CloneFailure: Error, LocalizedError {
    case memory
    var errorDescription: String? { "the encoder ran out of memory" }
}
