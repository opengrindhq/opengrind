import FluidAudio
import Foundation

/// What each speech model needs on disk to load without the network, and a cheap check for it.
///
/// A model's folder existing proves little: FluidAudio fetches a model's files in parallel, so a
/// quit mid-download leaves some files and compiled bundles half there. The lists below are the
/// files FluidAudio's own loaders open (its `ModelNames` sets, the same ones its downloaders and
/// `loadWithRecovery` judge a cache by); a compiled bundle must also hold the files CoreML reads
/// from it. Nothing is loaded or hashed, so this is safe to call from a view body.
enum ModelFiles {
    /// Files (paths relative to `directory`) that must all be present.
    struct Requirement: Equatable {
        let directory: URL
        let names: [String]
    }

    /// FluidAudio's folder for the streaming recogniser, which holds one repo per chunk size.
    static func streamingRoot(support: URL) -> URL {
        support.appendingPathComponent("parakeet-eou-streaming", isDirectory: true)
    }

    /// - Parameters:
    ///   - support: FluidAudio's `Application Support/FluidAudio/Models` (ASR, VAD, CTC).
    ///   - ttsCache: FluidAudio's `~/.cache/fluidaudio/Models` (PocketTTS, Kokoro).
    static func requirements(
        for model: ModelManager.Model, streamingChunk: StreamingChunkSize,
        support: URL, ttsCache: URL
    ) -> [Requirement] {
        switch model {
        case .vad:
            return [Requirement(
                directory: support.appendingPathComponent(Repo.vad.folderName, isDirectory: true),
                names: ModelNames.VAD.requiredModels.sorted())]

        case .streamingASR:
            // FluidAudio's default root already ends in parakeet-eou-streaming and the repo folder
            // adds it again, hence the doubled path.
            let repo = Self.streamingRepo(streamingChunk)
            return [Requirement(
                directory: streamingRoot(support: support).appendingPathComponent(repo.folderName, isDirectory: true),
                names: ModelNames.ParakeetEOU.requiredModels.sorted())]

        case .batchASR, .batchASRv3, .batchASRUltra:
            // The same files `AsrModels.modelsExist` looks for, but each bundle must be whole.
            let version = model.asrVersion!
            let folder = AsrModels.defaultCacheDirectory(for: version).lastPathComponent
            let bundles = version == .v2 ? ModelNames.ASR.requiredModels : ModelNames.ASR.requiredModelsV3()
            return [Requirement(
                directory: support.appendingPathComponent(folder, isDirectory: true),
                names: bundles.sorted() + [ModelNames.ASR.vocabularyFile])]

        case .vocabularyBoost:
            let folder = CtcModels.defaultCacheDirectory(for: .ctc110m).lastPathComponent
            return [Requirement(
                directory: support.appendingPathComponent(folder, isDirectory: true),
                names: ModelNames.CTC.requiredModels.sorted() + [ModelNames.CTC.vocabularyPath])]

        case .pocketTTS:
            // The English pack PocketTtsManager() loads: its models and the constants and default
            // voice its synthesiser reads (PocketTtsConstantsLoader).
            let constants = ModelNames.PocketTTS.constantsBinDir
            let pack = ttsCache
                .appendingPathComponent(Repo.pocketTts.folderName, isDirectory: true)
                .appendingPathComponent(PocketTtsLanguage.english.repoSubdirectory, isDirectory: true)
            return [Requirement(
                directory: pack,
                names: ModelNames.PocketTTS.requiredModels.sorted() + [
                    "\(constants)/bos_emb.bin", "\(constants)/text_embed_table.bin", "\(constants)/tokenizer.model",
                    "\(constants)/\(PocketTtsConstants.defaultVoice).safetensors",
                ])]

        case .kokoro:
            // KokoroAneManager.initialize: the seven-stage chain with its vocabulary and default
            // voice, and the English G2P model that sits in the shared `kokoro` folder.
            return [
                Requirement(
                    directory: ttsCache.appendingPathComponent(Repo.kokoroAne.folderName, isDirectory: true),
                    names: ModelNames.KokoroAne.requiredModels.sorted()),
                Requirement(
                    directory: ttsCache.appendingPathComponent(Repo.kokoro.folderName, isDirectory: true),
                    names: ModelNames.G2P.requiredModels.sorted()),
            ]

        case .voiceEncoder:
            return [Requirement(
                directory: ttsCache.appendingPathComponent(Repo.pocketTts.folderName, isDirectory: true),
                names: [ModelNames.PocketTTS.mimiEncoderFile])]
        }
    }

    static func isComplete(_ requirements: [Requirement]) -> Bool {
        requirements.allSatisfy { requirement in
            requirement.names.allSatisfy { name in
                let url = requirement.directory.appendingPathComponent(name)
                return name.hasSuffix(".mlmodelc") ? isCompleteBundle(url) : FileManager.default.fileExists(atPath: url.path)
            }
        }
    }

    /// A compiled CoreML bundle holds `coremldata.bin`, `model.mil` and `weights/weight.bin` (every
    /// bundle FluidAudio ships does; `metadata.json` and `analytics/` are optional and unused by
    /// loading). A download cut short leaves some of them missing, or a `*.partial` staging file.
    static func isCompleteBundle(_ bundle: URL) -> Bool {
        let fm = FileManager.default
        for file in ["coremldata.bin", "model.mil", "weights/weight.bin"]
        where !fm.fileExists(atPath: bundle.appendingPathComponent(file).path) {
            return false
        }
        guard let walker = fm.enumerator(at: bundle, includingPropertiesForKeys: nil) else { return false }
        for case let item as URL in walker where item.pathExtension == "partial" {
            return false
        }
        return true
    }

    static func streamingRepo(_ chunk: StreamingChunkSize) -> Repo {
        switch chunk {
        case .ms160: .parakeetEou160
        case .ms320: .parakeetEou320
        case .ms1280: .parakeetEou1280
        }
    }
}
