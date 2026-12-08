import AVFoundation
import Foundation
import OpenGrindAudio
import OpenGrindSession

/// Voices the pickers offer for each engine. `VoiceSettings.voice == nil` means the engine's
/// default (PocketTTS `michael`, Kokoro `af_heart`, the best installed system voice).
enum VoiceCatalog {
    struct Option: Hashable, Identifiable {
        /// Nil for the engine's default; `clone:<id>` for a cloned voice.
        var id: String?
        var name: String
        var isClone = false
        /// A bundled voice's description ("Female, warm, middle pitch").
        var subtitle: String?
        /// The picker's group header; nil for none.
        var group: String?
    }

    /// The engine's voices, and for PocketTTS the cloned ones after its own.
    static func options(for engine: VoiceEngine, clones: [ClonedVoice] = []) -> [Option] {
        switch engine {
        case .pocket:
            // The chosen list of PocketTTS's own voices, Michael first and Eve second, then
            // the person's clones. The default is the first, as `nil`. A setting that names one of
            // PocketTTS's other voices keeps speaking with it, except `jean` (non-commercial corpus), which speaks as Michael.
            PocketVoices.all.map {
                Option(id: $0.id == PocketVoices.defaultVoice ? nil : $0.id, name: $0.name, subtitle: $0.description)
            }
                + clones.map { Option(id: VoiceSettings.clone($0.id).voice, name: $0.name, isClone: true, group: "Your voices") }
        case .kokoro:
            // A pick from Kokoro's v1.0 pack (after hearing all 32 that speak
            // English): Heart stays the default, as `nil`. The Hindi voices read English with an
            // Indian accent. FluidAudio fetches a voice pack (~0.5 MB) the first time it's used.
            [Option(id: nil, name: "Heart", subtitle: "American, female")]
                + [("af_alloy", "Alloy", "American, female"), ("af_nova", "Nova", "American, female"),
                   ("af_sky", "Sky", "American, female"),
                   ("am_adam", "Adam", "American, male"), ("am_echo", "Echo", "American, male"),
                   ("am_fenrir", "Fenrir", "American, male"), ("am_onyx", "Onyx", "American, male"),
                   ("am_puck", "Puck", "American, male"),
                   ("bf_alice", "Alice", "British, female"), ("bf_lily", "Lily", "British, female"),
                   ("bm_daniel", "Daniel", "British, male"), ("bm_george", "George", "British, male"),
                   ("hf_beta", "Beta", "Indian, female"), ("hm_omega", "Omega", "Indian, male")]
                .map { Option(id: $0.0, name: $0.1, subtitle: $0.2) }
        case .system:
            [Option(id: nil, name: "Best installed voice")]
                + SystemTTSEngine.voices().map { Option(id: $0.identifier, name: "\($0.name) (\($0.language))") }
        }
    }

    /// `voice` after its engine changed: the voice kept if the engine has it (choosing a
    /// cloned voice switches to PocketTTS and must stay chosen), else the engine's default.
    static func keepingVoice(_ voice: VoiceSettings, clones: [ClonedVoice]) -> VoiceSettings {
        guard voice.voice != nil, !options(for: voice.engine, clones: clones).contains(where: { $0.id == voice.voice }) else { return voice }
        var kept = voice
        kept.voice = nil
        return kept
    }

    /// What a picker shows for `voice`: its name, or that a cloned voice is gone.
    static func name(of voice: VoiceSettings, clones: [ClonedVoice]) -> String {
        if let option = options(for: voice.engine, clones: clones).first(where: { $0.id == voice.voice }) { return option.name }
        return voice.isClone ? "Deleted voice" : "Default"
    }
}
