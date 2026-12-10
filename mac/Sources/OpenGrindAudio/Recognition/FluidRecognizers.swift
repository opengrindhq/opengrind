@preconcurrency import AVFoundation
import FluidAudio
import Foundation
import OSLog

private let log = Logger(subsystem: "OpenGrind", category: "Recognition")

/// Silero VAD (FluidAudio's 256 ms CoreML model) on several interleaved streams.
public actor SileroVoiceModel: VoiceProbabilityModel {
    public nonisolated let windowSamples = VadManager.chunkSize
    private let manager: VadManager
    private var states: [Int: VadStreamState] = [:]

    public init(manager: VadManager) {
        self.manager = manager
    }

    public func probability(window: [Float], stream: Int) async throws -> Float {
        let state = states[stream] ?? VadStreamState.initial()
        let result = try await manager.processStreamingChunk(window, state: state)
        states[stream] = result.state
        return result.probability
    }
}

/// Parakeet EOU 120M, streaming, one segment at a time.
///
/// FluidAudio's end-of-utterance flag is sticky until `reset()`, so the pipeline resets this
/// recogniser at the start of every segment of speech after a pause; that re-arms the flag and is
/// harmless for accuracy because segments begin in silence.
public actor ParakeetEOUTranscriber: StreamingTranscriber {
    private let manager: StreamingEouAsrManager
    private let format = AVAudioFormat(commonFormat: .pcmFormatFloat32, sampleRate: 16_000, channels: 1, interleaved: false)!

    /// `manager` must have its models loaded; its `eouDebounceMs` should be 0 so the flag reports
    /// the model's own decision (the pipeline does its own timing).
    public init(manager: StreamingEouAsrManager) {
        self.manager = manager
    }

    public func append(_ samples: [Float]) async throws -> StreamingTranscript {
        if !samples.isEmpty {
            guard let buffer = AVAudioPCMBuffer(pcmFormat: format, frameCapacity: AVAudioFrameCount(samples.count)) else {
                throw ASRError.processingFailed("buffer allocation failed")
            }
            buffer.frameLength = AVAudioFrameCount(samples.count)
            samples.withUnsafeBufferPointer { buffer.floatChannelData![0].update(from: $0.baseAddress!, count: samples.count) }
            _ = try await manager.process(audioBuffer: buffer)
        }
        return StreamingTranscript(
            text: await manager.getPartialTranscript().trimmingCharacters(in: .whitespaces),
            endOfUtterance: await manager.eouDetected
        )
    }

    public func reset() async {
        await manager.reset()
    }
}

/// FluidAudio's CTC vocabulary boosting, as tuned for interview speech
/// (FluidAudio's Documentation/ASR/CustomVocabulary.md; measurements in docs/mac/modules/audio.md).
public struct VocabularyBoost: Sendable, Hashable {
    /// Terms kept, in the caller's order.
    public var maximumTerms = VocabularyTerms.maximumCount
    /// FluidAudio's acoustic rescue: replace words with a term the spotter heard even when the
    /// text looks nothing like it. FluidAudio's own guidance is to turn it off for short terms
    /// that collide with ordinary English, which is what interview vocabulary is.
    public var spotterRescue = false
    /// Context-biasing weight; nil uses FluidAudio's size-aware default (4.5).
    public var cbw: Float?
    /// Minimum string similarity; nil uses FluidAudio's size-aware default (0.50/0.55/0.60).
    public var minSimilarity: Float?
    /// Seconds around a word that the CTC alignment may look.
    public var marginSeconds = ContextBiasingConstants.defaultMarginSeconds
    /// Add known mishearings ("often" for "O of n") as aliases, so text matching finds them.
    public var mishearingAliases = true
    /// Skip the CTC pass when no word of the transcript is close to a term (FluidAudio's
    /// preflight). With `spotterRescue` on it can't skip anything.
    public var skipWithoutCandidates = true
    /// Run the CTC encoder alongside the TDT decode instead of after it.
    public var concurrent = true

    public init() {}
}

/// Parakeet TDT (0.6B, batch) for the accurate transcript of a whole turn, optionally with
/// FluidAudio's CTC keyword boosting for interview vocabulary.
public actor ParakeetTDTTranscriber: TurnTranscriber {
    private let manager: AsrManager
    private let decoderLayers: Int
    private let ctcModels: CtcModels?
    private let boost: VocabularyBoost
    private var booster: Booster?
    private var vocabulary: [String] = []
    /// What the last `transcribe` did with the vocabulary, for the bench.
    public private(set) var lastBoost: BoostReport?

    public struct BoostReport: Sendable {
        /// The plain TDT text.
        public var decoded: String
        /// Whether the CTC pass ran (and was waited for).
        public var rescored: Bool
        /// "original → term" for every replacement made.
        public var replacements: [String]
    }

    private struct Booster: Sendable {
        let spotter: CtcKeywordSpotter
        let rescorer: VocabularyRescorer
        let context: CustomVocabularyContext
        let cbw: Float
        let minSimilarity: Float
    }

    /// - Parameters:
    ///   - ctcModels: Parakeet CTC 110M for vocabulary boosting; `nil` disables it.
    ///   - boost: how boosting behaves when `ctcModels` is set.
    public init(models: AsrModels, ctcModels: CtcModels? = nil, boost: VocabularyBoost = VocabularyBoost()) {
        manager = AsrManager(models: models)
        decoderLayers = models.version.decoderLayers
        self.ctcModels = ctcModels
        self.boost = boost
    }

    public func transcribe(_ samples: [Float]) async throws -> String {
        try await recognize(samples).text
    }

    /// The text, with TDT's mean token probability (FluidAudio's `ASRResult.confidence`: the
    /// average softmax of the emitted tokens). The confidence is the plain decode's; boosting
    /// can only change words, not how sure the decoder was of what it heard.
    public func recognize(_ samples: [Float]) async throws -> RecognizedTurn {
        // A re-decode whose turn ended before it got here is skipped; once it is on the Neural
        // Engine it runs to the end.
        try Task.checkCancellation()
        // The decoder rejects < 0.3 s; a one-word "yes" can be that short once trimmed.
        let minimum = ASRConstants.minimumRequiredSamples(forSampleRate: 16_000)
        let audio = samples.count >= minimum ? samples : samples + [Float](repeating: 0, count: minimum - samples.count)
        let (text, result): (String, ASRResult)
        if let booster {
            (text, result) = try await boosted(audio, booster: booster)
        } else {
            lastBoost = nil
            result = try await decode(audio)
            text = result.text
        }
        // FluidAudio reports 0.1 for an empty decode; that is "no words", not "unsure words".
        return RecognizedTurn(text: text, confidence: result.text.isEmpty ? nil : result.confidence)
    }

    private func boosted(_ audio: [Float], booster: Booster) async throws -> (text: String, result: ASRResult) {
        let spot: Task<CtcKeywordSpotter.SpotKeywordsResult, Error>? = boost.concurrent
            ? Task { try await booster.spotter.spotKeywordsWithLogProbs(audioSamples: audio, customVocabulary: booster.context) }
            : nil
        let result = try await decode(audio)
        guard let timings = result.tokenTimings, !timings.isEmpty,
              !boost.skipWithoutCandidates || boost.spotterRescue
                || booster.rescorer.hasCTCRescoringCandidates(
                    transcript: result.text, tokenTimings: timings, minSimilarity: booster.minSimilarity)
        else {
            spot?.cancel()
            lastBoost = BoostReport(decoded: result.text, rescored: false, replacements: [])
            return (result.text, result)
        }
        do {
            let spotted: CtcKeywordSpotter.SpotKeywordsResult
            if let spot {
                spotted = try await spot.value
            } else {
                spotted = try await booster.spotter.spotKeywordsWithLogProbs(audioSamples: audio, customVocabulary: booster.context)
            }
            guard !spotted.logProbs.isEmpty else { return (result.text, result) }
            let output = booster.rescorer.ctcTokenRescore(
                transcript: result.text, tokenTimings: timings, logProbs: spotted.logProbs,
                frameDuration: spotted.frameDuration, cbw: booster.cbw, marginSeconds: boost.marginSeconds,
                minSimilarity: booster.minSimilarity)
            let replacements = output.replacements.filter(\.shouldReplace).map { "\($0.originalWord) → \($0.replacementWord ?? "")" }
            lastBoost = BoostReport(decoded: result.text, rescored: true, replacements: replacements)
            return (output.wasModified ? output.text : result.text, result)
        } catch {
            // Boosting must never cost the transcript.
            log.error("Vocabulary rescoring failed: \(error.localizedDescription, privacy: .public)")
            lastBoost = BoostReport(decoded: result.text, rescored: false, replacements: [])
            return (result.text, result)
        }
    }

    private func decode(_ audio: [Float]) async throws -> ASRResult {
        var state = try TdtDecoderState(decoderLayers: decoderLayers)
        return try await manager.transcribe(audio, decoderState: &state)
    }

    public func setVocabulary(_ terms: [String]) async {
        let cleaned = VocabularyTerms.prepare(terms, limit: boost.maximumTerms)
        guard cleaned != vocabulary else { return }
        vocabulary = cleaned
        guard let ctcModels, !cleaned.isEmpty else {
            booster = nil
            return
        }
        do {
            booster = try await Self.makeBooster(terms: cleaned, ctcModels: ctcModels, boost: boost)
        } catch {
            log.error("Vocabulary boosting unavailable: \(error.localizedDescription, privacy: .public)")
            booster = nil
        }
    }

    private static func makeBooster(terms: [String], ctcModels: CtcModels, boost: VocabularyBoost) async throws -> Booster {
        let directory = CtcModels.defaultCacheDirectory(for: ctcModels.variant)
        let tokenizer = try await CtcTokenizer.load(from: directory)
        let vocabularyTerms: [CustomVocabularyTerm] = terms.compactMap { term in
            // The CTC model scores the canonical text, so it is the spoken form; the identifier
            // and known mishearings are aliases, which only text matching uses.
            let spoken = VocabularyTerms.spokenForm(of: term)
            let ids = tokenizer.encode(spoken)
            guard !ids.isEmpty else { return nil }
            var aliases = spoken == term ? [] : [term]
            if boost.mishearingAliases { aliases += VocabularyTerms.mishearings(of: spoken) }
            return CustomVocabularyTerm(text: spoken, aliases: aliases.isEmpty ? nil : aliases, ctcTokenIds: ids)
        }
        let context = CustomVocabularyContext(terms: vocabularyTerms)
        let spotter = CtcKeywordSpotter(models: ctcModels, blankId: ctcModels.vocabulary.count)
        let config = VocabularyRescorer.Config(spotterRescueEnabled: boost.spotterRescue)
        let rescorer = try await VocabularyRescorer.create(
            spotter: spotter, vocabulary: context, config: config, ctcModelDirectory: directory)
        let sized = ContextBiasingConstants.rescorerConfig(forVocabSize: vocabularyTerms.count)
        return Booster(
            spotter: spotter, rescorer: rescorer, context: context, cbw: boost.cbw ?? sized.cbw,
            minSimilarity: boost.minSimilarity ?? max(sized.minSimilarity, context.minSimilarity))
    }
}

