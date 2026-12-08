using OpenGrind.Core;

namespace OpenGrind.Session;

/// The lines worth rendering into the phrase cache before an interview starts.
///
/// `InterviewEngine.Start()` hands the mouth exactly this list (`ISpeechOutput.Prepare`), but
/// in a background task while the intro is being generated, where rendering competes with
/// the intro's own synthesis. Rendering it during `InterviewSession.Prepare()` instead means
/// every stock line is already cached when the engine asks, and the first "Okay." plays in
/// ~0 ms. The list is the engine's own (`InterviewEngine.StockPhrases`), so the cache keys
/// (the spoken text) can't drift from what the engine says; `InterviewPhrasesTests` still runs
/// a real engine to check that `Start()` asks for the same list.
public static class InterviewPhrases
{
    public static List<string> Phrases(InterviewConfig config, EngineSettings settings) =>
        InterviewEngine.StockPhrases(config, settings);
}
