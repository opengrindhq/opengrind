import Foundation
import Observation
import OpenGrindAudio
import OpenGrindSession
import UniformTypeIdentifiers

/// Settings → Voice → Add a voice: a clip (recorded or uploaded), a name, then the clone and a
/// sample of it before it is saved.
///
/// choosing → cloning (the one-time encoder download, then the encoder's pass) → preview →
/// saved by `finish()`; or failed, with Back to try again. The clip is written and cloned
/// before Save, so the preview plays the real voice; Back, Cancel or closing the sheet
/// deletes it again (`discard`).
@MainActor @Observable
final class AddVoiceModel: Identifiable {
    enum Source: String, CaseIterable, Identifiable, Hashable {
        case record, upload
        var id: String { rawValue }
        var title: String {
            switch self {
            case .record: "Record"
            case .upload: "Upload"
            }
        }
    }

    enum Stage: Equatable {
        case choosing
        case cloning(VoiceCloneStep)
        case preview(ClonedVoice)
        case failed(String)
    }

    /// A file read for upload, as 24 kHz mono.
    struct Upload: Equatable {
        let fileName: String
        let samples: [Float]
        /// For the waveform, worked out once: an upload can be minutes long.
        let peaks: [Float]

        init(fileName: String, samples: [Float]) {
            self.fileName = fileName
            self.samples = samples
            peaks = ClipWaveform.peaks(samples)
        }

        var duration: Double { Double(samples.count) / VoiceClip.sampleRate }
        var isLong: Bool { duration > VoiceClip.maximumSeconds + 0.05 }
    }

    /// Reading files, making the voice, deleting one that wasn't kept: the speech stack, the
    /// demo's stand-in, fakes in tests.
    struct Backend {
        /// Any audio file as 24 kHz mono.
        var read: @Sendable (URL) async throws -> [Float]
        /// Saves the prepared clip for `id` and clones it, reporting each step.
        var clone: @Sendable (_ id: UUID, _ clip: [Float], _ progress: @escaping @Sendable (VoiceCloneStep) async -> Void) async throws -> Void
        /// Deletes what `clone` made for `id`.
        var discard: @Sendable (UUID) async -> Void
    }

    /// What to read aloud: about ten seconds at a natural pace, with most of English's sounds,
    /// a question and a list, in the register Sam speaks in. It doesn't open with a greeting or
    /// any word Sam's lines start with: PocketTTS can carry the start of the reference into what
    /// it says, and a script opening "Hi, thanks for joining" gave the intro a doubled "Hi" (30 Oct).
    static let script = "Picture a row of houses along a quiet street, each holding some gold. You can't take from two neighbours. Walk me through how you'd choose, and think out loud as you go."

    /// What upload accepts. Anything else AVFoundation reads is tried too.
    static let fileTypes: [UTType] = [.wav, .mpeg4Audio, .mp3, .aiff]

    let id = UUID()
    /// The view that opened it, which presents the sheet (Settings shows in two windows); nil:
    /// whichever Voice pane is on screen.
    let host: UUID?
    let recorder: VoiceRecorder

    var source = Source.record {
        didSet { if source != oldValue { stopPlayback() } }
    }
    var name = "My voice"
    private(set) var upload: Upload?
    /// Where the 10 s window starts in a long upload.
    var start: Double = 0 {
        didSet { if start != oldValue { checkWindow() } }
    }
    private(set) var uploadProblem: String?
    private(set) var windowProblem: String?
    private(set) var isReadingFile = false
    private(set) var stage = Stage.choosing
    /// What is playing: the recording, or the upload's window.
    private(set) var playing: Source?

    @ObservationIgnored private let backend: Backend
    @ObservationIgnored private let player: any ClipPlaying
    @ObservationIgnored private var saved = false
    @ObservationIgnored private var cloneGeneration = 0
    @ObservationIgnored private var playbackEnd: Task<Void, Never>?

    init(host: UUID?, backend: Backend, recorder: VoiceRecorder, player: any ClipPlaying) {
        self.host = host
        self.backend = backend
        self.recorder = recorder
        self.player = player
    }

    // MARK: - The clip

    /// The upload's window in seconds, when there is an upload.
    var window: ClosedRange<Double>? {
        upload.map { VoiceClip.window(start: start, duration: $0.duration) }
    }

    /// Why what would be cloned now can't be, if it can't.
    var clipProblem: String? {
        switch source {
        case .record: recorder.problem
        case .upload: uploadProblem ?? windowProblem
        }
    }

    var trimmedName: String { name.trimmingCharacters(in: .whitespacesAndNewlines) }

    /// The clip and where its window starts, if there is one with nothing wrong.
    private var clip: (samples: [Float], start: Double)? {
        switch source {
        case .record:
            guard recorder.isUsable, let recording = recorder.recording else { return nil }
            return (recording, 0)
        case .upload:
            guard let upload, uploadProblem == nil, windowProblem == nil else { return nil }
            return (upload.samples, start)
        }
    }

    var canClone: Bool { stage == .choosing && clip != nil && !trimmedName.isEmpty }

    /// Reads a chosen or dropped file.
    func choose(_ url: URL) async {
        stopPlayback()
        uploadProblem = nil
        isReadingFile = true
        defer { isReadingFile = false }
        let scoped = url.startAccessingSecurityScopedResource()
        defer { if scoped { url.stopAccessingSecurityScopedResource() } }
        let samples: [Float]
        do {
            samples = try await backend.read(url)
        } catch {
            upload = nil
            uploadProblem = "OpenGrind couldn't read \(url.lastPathComponent). Use a WAV, M4A, MP3 or AIFF file."
            return
        }
        guard !samples.isEmpty else {
            upload = nil
            uploadProblem = "\(url.lastPathComponent) has no audio in it."
            return
        }
        setUpload(Upload(fileName: url.lastPathComponent, samples: samples))
    }

    /// An upload read elsewhere (the demo's).
    func setUpload(_ upload: Upload, start: Double = 0) {
        stopPlayback()
        uploadProblem = nil
        self.upload = upload
        if name == "My voice" || name.trimmingCharacters(in: .whitespaces).isEmpty {
            name = ((upload.fileName as NSString).deletingPathExtension).replacingOccurrences(of: "_", with: " ")
        }
        self.start = min(max(0, start), VoiceClip.latestStart(duration: upload.duration))
        checkWindow()
    }

    func clearUpload() {
        stopPlayback()
        upload = nil
        uploadProblem = nil
        windowProblem = nil
        start = 0
    }

    private func checkWindow() {
        guard let upload, let window else {
            windowProblem = nil
            return
        }
        if upload.duration < VoiceClip.minimumSeconds {
            windowProblem = VoiceClip.Problem.tooShort(seconds: upload.duration).localizedDescription
            return
        }
        let problem = VoiceClip.problem(in: VoiceClip.cut(upload.samples, to: window))
        windowProblem = problem.map { problem in
            upload.isLong && problem != .tooQuiet
                ? "\(problem.localizedDescription) Move the 10 seconds to where the voice speaks." : problem.localizedDescription
        }
    }

    // MARK: - Playback

    /// Plays (or stops) the recording or the upload's window.
    func togglePlayback() {
        if playing != nil {
            stopPlayback()
            return
        }
        let samples: [Float]?
        switch source {
        case .record: samples = recorder.recording
        case .upload: samples = upload.flatMap { upload in window.map { VoiceClip.cut(upload.samples, to: $0) } }
        }
        guard let samples, !samples.isEmpty else { return }
        do {
            try player.play(samples, sampleRate: VoiceClip.sampleRate)
        } catch {
            Log.error("Add a voice: playback failed: \(error.localizedDescription)")
            return
        }
        playing = source
        let seconds = Double(samples.count) / VoiceClip.sampleRate
        playbackEnd = Task { [weak self] in
            try? await Task.sleep(for: .seconds(seconds))
            guard !Task.isCancelled else { return }
            self?.stopPlayback()
        }
    }

    func stopPlayback() {
        playbackEnd?.cancel()
        playbackEnd = nil
        if playing != nil { player.stop() }
        playing = nil
    }

    // MARK: - Cloning

    /// Prepares the clip (`VoiceClip.prepare`) and clones it.
    func clone() async {
        guard canClone, let clip else { return }
        stopPlayback()
        let prepared: [Float]
        do {
            prepared = try VoiceClip.prepare(clip.samples, start: clip.start)
        } catch {
            stage = .failed(error.localizedDescription)
            return
        }
        let voice = ClonedVoice(name: trimmedName, seconds: Double(prepared.count) / VoiceClip.sampleRate)
        cloneGeneration += 1
        let generation = cloneGeneration
        stage = .cloning(.encoding)
        do {
            try await backend.clone(voice.id, prepared) { step in
                await MainActor.run { [weak self] in
                    guard let self, self.cloneGeneration == generation, case .cloning = self.stage else { return }
                    self.stage = .cloning(step)
                }
            }
        } catch {
            await backend.discard(voice.id)
            guard generation == cloneGeneration else { return }
            stage = .failed(Self.describe(error))
            return
        }
        guard generation == cloneGeneration else {
            // Cancelled while it was being made.
            await backend.discard(voice.id)
            return
        }
        stage = .preview(voice)
    }

    /// From the preview or a failure back to the clip, deleting a voice that was made.
    func back() async {
        cloneGeneration += 1
        let pending = pendingVoice
        stage = .choosing
        if let pending { await backend.discard(pending.id) }
    }

    /// Save: the voice made, to be added to the settings. It is no longer deleted on close.
    func finish() -> ClonedVoice? {
        guard let voice = pendingVoice else { return nil }
        saved = true
        return voice
    }

    /// Cancel or close: stops everything, and deletes a voice made but not saved.
    func cancel() async {
        cloneGeneration += 1
        stopPlayback()
        recorder.discard()
        let pending = saved ? nil : pendingVoice
        if case .cloning = stage { stage = .choosing }
        if let pending { await backend.discard(pending.id) }
    }

    var pendingVoice: ClonedVoice? {
        if case .preview(let voice) = stage { voice } else { nil }
    }

    private static func describe(_ error: Error) -> String {
        "The voice couldn't be made: \(error.localizedDescription)"
    }
}
