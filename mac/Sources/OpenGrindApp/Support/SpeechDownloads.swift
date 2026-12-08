import Foundation
import Observation
import OpenGrindAudio
import OpenGrindSession

/// What is on disk and what is downloading, for Settings → Voice and the setup screen: speech
/// models (through `ModelManager`, with its progress) and Apple's recogniser (a macOS asset).
/// One for the app (`AppModel.speechDownloads`), so a download started in one place shows its
/// progress everywhere.
///
/// It also owns the voice download: the set of models a voice session needs, fetched in the
/// background with one progress for every screen (`voice`), remembered across launches until
/// it is complete (`resumeIfAsked`).
@MainActor @Observable
final class SpeechDownloads {
    typealias Model = ModelManager.Model

    private(set) var statuses: [Model: ModelManager.Status] = [:]
    private(set) var downloaded: Set<Model> = []
    /// Nil until first checked (it asks macOS, asynchronously).
    private(set) var apple: AppleSpeechTranscriber.Availability?
    /// Set while macOS installs Apple's recogniser for us: 0…1.
    private(set) var appleProgress: Double?
    private(set) var appleProblem: String?

    @ObservationIgnored private let speech: SpeechStack
    @ObservationIgnored private var watcher: Task<Void, Never>?

    init(speech: SpeechStack, defaults: UserDefaults = .standard) {
        self.speech = speech
        self.defaults = defaults
        refreshDownloaded()
        let updates = speech.modelStatusUpdates()
        watcher = Task { [weak self] in
            for await statuses in updates {
                guard let self else { return }
                // Progress ticks come many times a second: the disk is looked at again only when a
                // model moves to another stage (finished, failed, started), not on every fraction.
                let stageChanged = Self.stagesDiffer(self.statuses, statuses)
                if statuses != self.statuses { self.statuses = statuses }
                if stageChanged { self.refreshDownloaded() }
                self.updateVoiceProgress()
            }
        }
    }

    func status(of model: Model) -> ModelManager.Status { statuses[model] ?? .idle }
    func isDownloaded(_ model: Model) -> Bool { downloaded.contains(model) }

    var isAppleInstalled: Bool {
        if case .installed = apple { true } else { false }
    }

    /// Whether Apple's recogniser is installed, or nil while macOS hasn't been asked yet.
    var appleInstalledIfKnown: Bool? { apple == nil ? nil : isAppleInstalled }

    /// Whether some model went to another stage between `old` and `new` (a fraction alone isn't one).
    nonisolated static func stagesDiffer(_ old: [Model: ModelManager.Status], _ new: [Model: ModelManager.Status]) -> Bool {
        func stage(_ status: ModelManager.Status?) -> Int {
            switch status ?? .idle {
            case .idle: 0
            case .downloading: 1
            case .loading: 2
            case .ready: 3
            case .failed: 4
            }
        }
        return Set(old.keys).union(new.keys).contains { stage(old[$0]) != stage(new[$0]) }
    }

    /// Whether `recognizer` can transcribe an interview now.
    func canRun(_ recognizer: TurnRecognizer) -> Bool {
        recognizer.model.map(isDownloaded) ?? isAppleInstalled
    }

    /// The recogniser an interview would use with `settings` now (`SpeechStack.recognizer(for:)`
    /// decides for real when one starts).
    func expectedRecognizer(for settings: RecognitionSettings) -> RecognizerChoice {
        RecognizerChoice.resolve(settings.model, canRun: canRun)
    }

    func refreshDownloaded() {
        let now = Set(Model.allCases.filter { speech.isDownloaded($0) })
        if now != downloaded { downloaded = now }
    }

    /// Re-reads the disk and asks macOS about Apple's recogniser.
    func refresh() async {
        refreshDownloaded()
        let now = await speech.appleSpeechAvailability()
        if now != apple { apple = now }
    }

    /// Downloads `model` (without loading it where FluidAudio allows), with progress in
    /// `status(of:)`. A failure shows there too. A model the voice download is fetching isn't
    /// fetched twice: `ModelManager` hands both the same download.
    func download(_ model: Model) {
        guard !isDownloaded(model), !isDownloading(model) else { return }
        let speech = speech
        Task {
            do {
                try await speech.download(model)
            } catch {
                Log.error("Downloading \(model.rawValue) failed: \(error.localizedDescription)")
            }
            refreshDownloaded()
        }
    }

    func isDownloading(_ model: Model) -> Bool {
        switch status(of: model) {
        case .downloading, .loading: true
        default: false
        }
    }

    /// Asks macOS to install Apple's recogniser.
    func installApple() {
        guard appleProgress == nil else { return }
        appleProgress = 0
        appleProblem = nil
        let speech = speech
        Task {
            do {
                try await speech.installAppleSpeech { fraction in
                    Task { @MainActor in
                        if self.appleProgress != nil { self.appleProgress = fraction }
                    }
                }
            } catch {
                appleProblem = "macOS couldn't install it: \(error.localizedDescription)"
            }
            appleProgress = nil
            apple = await speech.appleSpeechAvailability()
        }
    }

    /// "443 MB", for a Download button.
    static func size(of model: Model) -> String {
        ByteCountFormatter.string(fromByteCount: model.approximateBytes, countStyle: .file)
    }
    // MARK: - The voice download

    /// The voice download as screens show it.
    enum VoiceState: Equatable {
        /// Nothing to show: never asked for, or finished a while ago.
        case idle
        case downloading(VoiceProgress)
        /// Just finished; back to `idle` after `finishedLinger`.
        case finished
        /// Stopped; `retryVoice()` carries on.
        case failed(DownloadProblem)
    }

    /// The voice download's progress, weighted by each model's size.
    struct VoiceProgress: Equatable {
        /// 0…1. Never goes back during a launch.
        var fraction: Double
        var bytesDone: Int64
        var bytesTotal: Int64

        /// "412 MB of 1.2 GB".
        var bytesText: String {
            "\(ByteCountFormatter.string(fromByteCount: bytesDone, countStyle: .file)) of \(ByteCountFormatter.string(fromByteCount: bytesTotal, countStyle: .file))"
        }

        /// "34%".
        var percentText: String { "\(Int((fraction * 100).rounded(.down)))%" }
    }

    private(set) var voice = VoiceState.idle
    /// The models in the voice download under way or last run, in the order they are fetched.
    private(set) var voiceModels: [Model] = []
    /// How far each model got this launch, so progress never goes back (a model that reports
    /// none, a retry that starts over).
    @ObservationIgnored private var voiceFractions: [Model: Double] = [:]
    /// The highest overall fraction shown this run: models added mid-run grow the total, and the
    /// bar mustn't go back for it.
    @ObservationIgnored private var voiceHighWater = 0.0
    /// Models this run fetches because an earlier launch asked, not the person now: their failures
    /// count towards giving up on resuming them (`resumeFailuresKey`).
    @ObservationIgnored private var resumedModels: Set<Model> = []
    @ObservationIgnored private var voiceTask: Task<Void, Never>?
    @ObservationIgnored private var lingerTask: Task<Void, Never>?
    @ObservationIgnored private var appleChecked = false
    /// How long `finished` shows before going back to `idle`.
    @ObservationIgnored var finishedLinger: Duration = .seconds(6)
    @ObservationIgnored let defaults: UserDefaults

    /// Where the models asked for are remembered until they are all on disk.
    static let askedDefaultsKey = "voiceDownloadAsked"
    /// How many launches in a row each model failed to resume for a reason other than being
    /// offline. At `resumeGiveUp` it isn't resumed again; the person can still Retry or ask.
    static let resumeFailuresKey = "voiceDownloadResumeFailures"
    static let resumeGiveUp = 2

    var isDownloadingVoice: Bool {
        if case .downloading = voice { true } else { false }
    }

    /// Fetches `models` in the background, one at a time, in the order given, without loading
    /// them where FluidAudio allows (`ModelManager.fetchesWithoutLoading`). Asking again while it
    /// runs adds what is new to the run. Remembered until complete, so a quit or a failure
    /// carries on at the next launch (`resumeIfAsked`).
    func downloadVoice(_ models: [Model]) {
        // The person asked: these are theirs now, not an earlier launch's, and get a fresh start.
        resumedModels.subtract(models)
        var failures = Self.resumeFailures(in: defaults)
        for model in models { failures[model.rawValue] = nil }
        defaults.set(failures, forKey: Self.resumeFailuresKey)
        startVoice(models)
    }

    private func startVoice(_ models: [Model]) {
        var wanted: [Model] = []
        for model in models where !wanted.contains(model) { wanted.append(model) }
        remember(wanted)
        refreshDownloaded()
        let missing = wanted.filter { !isDownloaded($0) }
        guard !missing.isEmpty else {
            forgetAskedIfComplete()
            // Only when the stopped run has nothing left either: other models may still be missing.
            if case .failed = voice, voiceModels.allSatisfy(isDownloaded) { voice = .idle }
            return
        }
        if isDownloadingVoice {
            for model in missing where !voiceModels.contains(model) { voiceModels.append(model) }
            updateVoiceProgress()
            return
        }
        lingerTask?.cancel()
        // After a failure the run carries on with what it had, so its total stays the same.
        if case .failed = voice {
            for model in missing where !voiceModels.contains(model) { voiceModels.append(model) }
        } else {
            voiceModels = missing
            voiceFractions = [:]
            voiceHighWater = 0
        }
        voice = .downloading(VoiceProgress(fraction: voiceHighWater, bytesDone: 0, bytesTotal: 0))
        updateVoiceProgress()
        voiceTask = Task { await runVoice() }
    }

    /// Tries the failed voice download again.
    func retryVoice() {
        guard case .failed = voice else { return }
        downloadVoice(voiceModels)
    }

    /// The network came back: a voice download that stopped for want of a connection tries again
    /// by itself. Only on a change in the network path; the words never promise it.
    func retryVoiceIfOffline() {
        guard case .failed(let problem) = voice, problem.kind == .offline else { return }
        startVoice(voiceModels)
    }

    /// Carries on with a voice download asked for at an earlier launch and not finished, for the
    /// models still `needed` with the person's settings now; the rest are forgotten, and so is a
    /// model that failed to resume `resumeGiveUp` launches in a row. The caller decides whether
    /// this launch may (`LaunchOptions.resumesDownloads`).
    @discardableResult
    func resumeIfAsked(needed: [Model]) -> Bool {
        let asked = Self.askedModels(in: defaults)
        guard !asked.isEmpty else { return false }
        refreshDownloaded()
        let failures = Self.resumeFailures(in: defaults)
        let given = asked.filter { (failures[$0.rawValue] ?? 0) >= Self.resumeGiveUp }
        if !given.isEmpty {
            Log.notice("Not resuming after repeated failures: \(given.map(\.rawValue).joined(separator: ", "))")
        }
        let resume = asked.filter { needed.contains($0) && !isDownloaded($0) && !given.contains($0) }
        setAsked(resume)
        guard !resume.isEmpty else { return false }
        Log.notice("Carrying on with the voice download: \(resume.map(\.rawValue).joined(separator: ", "))")
        resumedModels = Set(resume)
        startVoice(resume)
        return true
    }

    /// Settings now need only `needed`: models asked for and no longer needed are forgotten, and
    /// a stopped run drops them, so neither a Retry nor the next launch fetches them. A run under
    /// way finishes as it is.
    func forgetAsked(except needed: [Model]) {
        let asked = Self.askedModels(in: defaults)
        let kept = asked.filter(needed.contains)
        if kept != asked { setAsked(kept) }
        guard case .failed = voice else { return }
        let left = voiceModels.filter { needed.contains($0) && !isDownloaded($0) }
        if left.isEmpty {
            voice = .idle
        } else if left != voiceModels {
            voiceModels = left
        }
    }

    /// The models asked for and not yet known complete.
    static func askedModels(in defaults: UserDefaults) -> [Model] {
        (defaults.stringArray(forKey: askedDefaultsKey) ?? []).compactMap(Model.init(rawValue:))
    }

    static func resumeFailures(in defaults: UserDefaults) -> [String: Int] {
        (defaults.dictionary(forKey: resumeFailuresKey) as? [String: Int]) ?? [:]
    }

    private func setAsked(_ models: [Model]) {
        if models.isEmpty {
            defaults.removeObject(forKey: Self.askedDefaultsKey)
        } else {
            defaults.set(models.map(\.rawValue), forKey: Self.askedDefaultsKey)
        }
    }

    /// Counts a resumed model's failure (not for being offline), or clears its count once it lands.
    private func noteResumeOutcome(_ model: Model, failed kind: DownloadFailureKind?) {
        var failures = Self.resumeFailures(in: defaults)
        if let kind {
            guard resumedModels.contains(model), kind != .offline else { return }
            failures[model.rawValue, default: 0] += 1
        } else {
            guard failures[model.rawValue] != nil else { return }
            failures[model.rawValue] = nil
        }
        defaults.set(failures, forKey: Self.resumeFailuresKey)
    }

    private func remember(_ models: [Model]) {
        var asked = Self.askedModels(in: defaults)
        for model in models where !asked.contains(model) { asked.append(model) }
        defaults.set(asked.map(\.rawValue), forKey: Self.askedDefaultsKey)
    }

    /// Forgets what was asked once all of it is on disk: a call for models already there must not
    /// drop others still on their way.
    private func forgetAskedIfComplete() {
        guard Self.askedModels(in: defaults).allSatisfy(isDownloaded) else { return }
        defaults.removeObject(forKey: Self.askedDefaultsKey)
    }

    /// One model after another. A missing connection, a full disk or a folder that can't be
    /// written stops the run (the next model would fail the same way); another failure moves on
    /// to the next model and is reported at the end.
    private func runVoice() async {
        let speech = speech
        var problem: DownloadProblem?
        var index = 0
        while index < voiceModels.count {
            let model = voiceModels[index]
            index += 1
            do {
                try await speech.download(model)
                voiceFractions[model] = 1
                noteResumeOutcome(model, failed: nil)
            } catch {
                let found = DownloadProblem(error)
                Log.error("Voice download: \(model.rawValue) stopped (\(found.kind.rawValue)): \(found.detail)")
                noteResumeOutcome(model, failed: found.kind)
                if problem == nil { problem = found }
                if found.stopsTheRest { break }
            }
            refreshDownloaded()
            updateVoiceProgress()
        }
        voiceTask = nil
        refreshDownloaded()
        if let problem {
            voice = .failed(problem)
            return
        }
        let left = voiceModels.filter { !isDownloaded($0) }
        guard left.isEmpty else {
            voice = .failed(DownloadProblem(kind: .other, detail: "Still missing: \(left.map(\.displayName).joined(separator: ", "))."))
            return
        }
        forgetAskedIfComplete()
        voice = .finished
        let linger = finishedLinger
        lingerTask = Task { [weak self] in
            try? await Task.sleep(for: linger)
            guard !Task.isCancelled, let self, self.voice == .finished else { return }
            self.voice = .idle
        }
    }

    private func updateVoiceProgress() {
        guard isDownloadingVoice else { return }
        let (progress, fractions) = Self.voiceProgress(
            models: voiceModels, statuses: statuses, downloaded: downloaded, last: voiceFractions, floor: voiceHighWater)
        voiceFractions = fractions
        voiceHighWater = progress.fraction
        // Every screen observing `voice` redraws on an assignment, so only on a change.
        let state = VoiceState.downloading(progress)
        if voice != state { voice = state }
    }

    /// The run's progress and each model's fraction, from the statuses `ModelManager` reports.
    ///
    /// Each model counts for its size. A model on disk, or past its download (loading,
    /// ready), counts whole; one downloading counts what it reports. One that reports no
    /// progress (`.downloading(progress: nil)`: FluidAudio's PocketTTS, Kokoro and CTC loaders)
    /// counts what it had and fills when it lands, so the bar waits rather than guesses. A
    /// fraction never drops below `last`: a retry, or a source that starts its count again,
    /// doesn't send the bar back. Nor does the whole drop below `floor`, the highest shown this
    /// run: a model added mid-run grows the total (the bytes say so), the bar holds.
    nonisolated static func voiceProgress(
        models: [Model], statuses: [Model: ModelManager.Status], downloaded: Set<Model>, last: [Model: Double],
        floor: Double = 0
    ) -> (VoiceProgress, [Model: Double]) {
        var fractions: [Model: Double] = [:]
        var done = 0.0
        var total: Int64 = 0
        for model in models {
            let now: Double
            switch statuses[model] ?? .idle {
            case .downloading(let progress): now = progress ?? 0
            case .loading, .ready: now = 1
            case .idle, .failed: now = downloaded.contains(model) ? 1 : 0
            }
            let fraction = min(1, max(now, last[model] ?? 0, 0))
            fractions[model] = fraction
            done += fraction * Double(model.approximateBytes)
            total += model.approximateBytes
        }
        let fraction = max(floor, total > 0 ? done / Double(total) : 1)
        return (VoiceProgress(fraction: fraction, bytesDone: Int64(done.rounded()), bytesTotal: total), fractions)
    }

    /// Asks macOS about Apple's recogniser once, when nothing has yet (a screen that needs to know).
    func checkAppleOnce() {
        guard apple == nil, !appleChecked else { return }
        appleChecked = true
        Task { await refresh() }
    }
}

/// Why a download stopped, in plain words, with the system's own words kept for a tooltip.
struct DownloadProblem: Equatable, Sendable {
    var kind: DownloadFailureKind
    /// The system's description, without addresses or outside names: for a tooltip or the log.
    var detail: String

    init(kind: DownloadFailureKind, detail: String) {
        self.kind = kind
        self.detail = detail
    }

    init(_ error: any Error) {
        self.init(kind: DownloadFailureKind.classify(error), detail: Self.scrubbed(error.localizedDescription))
    }

    /// A sentence or two on what happened and what to do.
    var message: String {
        switch kind {
        case .offline: "No internet connection. Retry when you're online."
        case .diskFull: "There isn't enough free space on this Mac. Free some up, then try again."
        case .cannotSave: "OpenGrind couldn't save the files on this Mac. Try again."
        case .server: "The download server had a problem. Try again in a few minutes."
        case .other: "The download stopped. Try again."
        }
    }

    /// Whether the next model would fail the same way, so the run stops here.
    var stopsTheRest: Bool { [.offline, .diskFull, .cannotSave].contains(kind) }

    /// Error text with web addresses, file paths (each cut to its last part), model repository
    /// names and the model host's name taken out: the app names no outside site, and a tooltip
    /// shows no folders.
    static func scrubbed(_ text: String) -> String {
        var text = text.replacingOccurrences(of: #"(?i)(?:https?|file)://\S+"#, with: "the server", options: .regularExpression)
        // A folder name with a space ("Application Support") would end the path early: join it for now.
        let joiner = "\u{1}"
        for _ in 0..<8 {
            let joined = text.replacingOccurrences(
                of: #"(/[^/\s“”"'’]+) ([^/\s“”"'’]+/)"#, with: "$1\(joiner)$2", options: .regularExpression)
            if joined == text { break }
            text = joined
        }
        text = text.replacingOccurrences(
            of: #"(?<![\w.])~?(?:/[^/\s“”"'’,;()]+)+/([^/\s“”"'’,;()]+)/?"#, with: "$1", options: .regularExpression)
        text = text.replacingOccurrences(of: joiner, with: " ")
        // "owner/model-name-v2": a repository on the model host.
        return text
            .replacingOccurrences(of: #"\b[A-Za-z0-9_.-]+/[A-Za-z0-9_.]*[-0-9][A-Za-z0-9_.-]*"#, with: "the model files", options: .regularExpression)
            .replacingOccurrences(of: #"(?i)hugging\s?face|fluid\s?inference"#, with: "the model host", options: .regularExpression)
    }
}
