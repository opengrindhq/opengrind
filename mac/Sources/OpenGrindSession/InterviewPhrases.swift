import Foundation
import OpenGrindCore

/// The lines worth rendering into the phrase cache before an interview starts.
///
/// `InterviewEngine.start()` hands the mouth exactly this list (`SpeechOutput.prepare`), but
/// in a background task while the intro is being generated, where rendering competes with
/// the intro's own synthesis. Rendering it during `InterviewSession.prepare()` instead means
/// every stock line is already cached when the engine asks, and the first "Okay." plays in
/// ~0 ms. The list is the engine's own (`InterviewEngine.stockPhrases`), so the cache keys
/// (the spoken text) can't drift from what the engine says; `InterviewPhrasesTests` still runs
/// a real engine to check that `start()` asks for the same list.
public enum InterviewPhrases {
    public static func phrases(for config: InterviewConfig, settings: EngineSettings) -> [String] {
        InterviewEngine.stockPhrases(config: config, settings: settings)
    }
}
