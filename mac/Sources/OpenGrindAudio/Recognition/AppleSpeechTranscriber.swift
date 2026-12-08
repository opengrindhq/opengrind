@preconcurrency import AVFoundation
import Foundation
import Speech

/// Apple's on-device recogniser (`SpeechAnalyzer`, macOS 26) for whole turns, with the
/// vocabulary passed as `AnalysisContext` contextual strings.
///
/// Measured against Parakeet TDT on the interview bench and well behind it (docs/mac/modules/audio.md
/// § Recognition), so never the default: Settings → Voice offers it as the one recogniser with
/// nothing of ours to download, and the bench keeps it to re-run the comparison as Apple's
/// models change.
public actor AppleSpeechTranscriber: TurnTranscriber {
    public enum Module: String, Sendable, CaseIterable {
        /// `SpeechTranscriber`: the general model.
        case speech
        /// `DictationTranscriber`: the keyboard-dictation model, which punctuates itself.
        case dictation
    }

    private let locale: Locale
    private let module: Module
    private let usesContext: Bool
    private var contextualStrings: [String] = []

    /// - Parameter usesContext: pass the vocabulary as contextual strings.
    public init(locale: Locale, module: Module = .speech, usesContext: Bool = true) {
        self.locale = locale
        self.module = module
        self.usesContext = usesContext
    }

    /// The locale `wanted` maps to, after making sure its model is installed (a system download
    /// the first time). Nil when the module doesn't support it.
    public static func prepare(locale wanted: Locale, module: Module) async throws -> Locale? {
        try await install(locale: wanted, module: module)
    }

    /// Whether the module's model for a locale is on this Mac.
    public enum Availability: Sendable, Equatable {
        /// Installed, with the locale it maps to: ready to transcribe.
        case installed(Locale)
        /// macOS can fetch it (`install`).
        case downloadable
        /// macOS is fetching it.
        case downloading
        /// No model for this locale.
        case unsupported
    }

    /// The model's state for `wanted`, without installing anything.
    public static func availability(locale wanted: Locale, module: Module = .speech) async -> Availability {
        let (locale, probe) = await probe(wanted, module)
        guard let locale else { return .unsupported }
        switch await AssetInventory.status(forModules: [probe]) {
        case .installed: return .installed(locale)
        case .downloading: return .downloading
        case .supported: return .downloadable
        default: return .unsupported
        }
    }

    /// Asks macOS to install the model for `wanted` (a system download; nothing happens if it is
    /// there), reporting progress from 0 to 1. Returns the locale it maps to, or nil when the
    /// module doesn't support it.
    @discardableResult
    public static func install(
        locale wanted: Locale, module: Module = .speech, progress: (@Sendable (Double) -> Void)? = nil
    ) async throws -> Locale? {
        let (locale, probe) = await probe(wanted, module)
        guard let locale else { return nil }
        // Reserving the locale asks macOS to keep its assets for this app; harmless if installing
        // reserves it anyway.
        _ = try? await AssetInventory.reserve(locale: locale)
        if let request = try await AssetInventory.assetInstallationRequest(supporting: [probe]) {
            let observation = progress.map { report in
                request.progress.observe(\.fractionCompleted, options: [.initial, .new]) { progress, _ in
                    report(progress.fractionCompleted)
                }
            }
            defer { observation?.invalidate() }
            try await request.downloadAndInstall()
        }
        return locale
    }

    /// The supported locale equivalent to `wanted`, and a module for it to ask the asset
    /// inventory about.
    private static func probe(_ wanted: Locale, _ module: Module) async -> (Locale?, any SpeechModule) {
        switch module {
        case .speech:
            let locale = await SpeechTranscriber.supportedLocale(equivalentTo: wanted)
            return (locale, SpeechTranscriber(locale: locale ?? wanted, preset: .transcription))
        case .dictation:
            let locale = await DictationTranscriber.supportedLocale(equivalentTo: wanted)
            return (locale, DictationTranscriber(locale: locale ?? wanted, preset: .longDictation))
        }
    }

    public func setVocabulary(_ terms: [String]) async {
        // Apple documents no limit; 100 keeps the context in line with the other recognisers.
        contextualStrings = VocabularyTerms.prepare(terms, limit: 100).map(VocabularyTerms.spokenForm(of:))
    }

    public func transcribe(_ samples: [Float]) async throws -> String {
        let speechModule: any SpeechModule
        let results: Task<String, Error>
        switch module {
        case .speech:
            let transcriber = SpeechTranscriber(locale: locale, preset: .transcription)
            speechModule = transcriber
            results = Task {
                var text = ""
                for try await result in transcriber.results where result.isFinal {
                    text += String(result.text.characters)
                }
                return text
            }
        case .dictation:
            let transcriber = DictationTranscriber(locale: locale, preset: .longDictation)
            speechModule = transcriber
            results = Task {
                var text = ""
                for try await result in transcriber.results where result.isFinal {
                    text += String(result.text.characters)
                }
                return text
            }
        }
        let analyzer = SpeechAnalyzer(
            modules: [speechModule], options: .init(priority: .userInitiated, modelRetention: .processLifetime))
        if usesContext, !contextualStrings.isEmpty {
            let context = AnalysisContext()
            context.contextualStrings[.general] = contextualStrings
            try await analyzer.setContext(context)
        }
        let format = await SpeechAnalyzer.bestAvailableAudioFormat(compatibleWith: [speechModule])
        let buffer = try Self.buffer(samples, format: format)
        let (input, continuation) = AsyncStream.makeStream(of: AnalyzerInput.self)
        continuation.yield(AnalyzerInput(buffer: buffer))
        continuation.finish()
        try await analyzer.start(inputSequence: input)
        try await analyzer.finalizeAndFinishThroughEndOfInput()
        return try await results.value.trimmingCharacters(in: .whitespaces)
    }

    /// 16 kHz mono float samples as a buffer in the analyzer's format.
    private static func buffer(_ samples: [Float], format: AVAudioFormat?) throws -> AVAudioPCMBuffer {
        let source = AVAudioFormat(commonFormat: .pcmFormatFloat32, sampleRate: 16_000, channels: 1, interleaved: false)!
        guard let input = AVAudioPCMBuffer(pcmFormat: source, frameCapacity: AVAudioFrameCount(max(samples.count, 1))) else {
            throw RecognitionError.conversion
        }
        input.frameLength = AVAudioFrameCount(samples.count)
        samples.withUnsafeBufferPointer { input.floatChannelData![0].update(from: $0.baseAddress!, count: samples.count) }
        guard let format, format != source else { return input }
        guard let converter = AVAudioConverter(from: source, to: format) else { throw RecognitionError.conversion }
        let capacity = AVAudioFrameCount(Double(samples.count) * format.sampleRate / 16_000) + 1024
        guard let output = AVAudioPCMBuffer(pcmFormat: format, frameCapacity: capacity) else { throw RecognitionError.conversion }
        var fed = false
        var error: NSError?
        converter.convert(to: output, error: &error) { _, status in
            if fed {
                status.pointee = .endOfStream
                return nil
            }
            fed = true
            status.pointee = .haveData
            return input
        }
        if let error { throw error }
        return output
    }

    enum RecognitionError: Error { case conversion }
}
