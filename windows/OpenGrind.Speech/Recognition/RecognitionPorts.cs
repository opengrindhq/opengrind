namespace OpenGrind.Speech;

/// Speech probability for 256 ms windows of 16 kHz audio. `SpeechPipeline` asks for one every `WindowSamples / VadStreams` samples (64 ms),
/// so a window overlaps the one before; `end` is the sample the window ends at, so the model can score only the audio it hasn't seen.
public interface IVoiceProbabilityModel
{
    /// Samples per window (4096).
    int WindowSamples { get; }
    Task<float> Probability(float[] window, int end);
}

public sealed record StreamingTranscript(string Text, bool EndOfUtterance);

/// A streaming recogniser for one segment of speech: partial text and an end-of-utterance flag.
public interface IStreamingTranscriber
{
    /// Feeds 16 kHz mono samples; returns the segment's text so far and whether the model has signalled end of utterance since the segment began.
    Task<StreamingTranscript> Append(float[] samples);
    /// Starts a new segment: clears text, decoder and encoder state.
    Task Reset();
    /// Terms to bias recognition toward; Parakeet EOU has no biasing.
    Task SetVocabulary(List<string> terms) => Task.CompletedTask;
}

public sealed record RecognizedTurn(string Text, float? Confidence);

/// An accurate (batch) recogniser for a whole turn.
public interface ITurnTranscriber
{
    Task<string> Transcribe(float[] samples);
    /// The text and how sure the recogniser was of it (mean token probability, 0…1), when it says.
    Task<RecognizedTurn> Recognize(float[] samples);
    /// The same, given up (OperationCanceledException) once `cancel` fires, where the recogniser can stop.
    Task<RecognizedTurn> Recognize(float[] samples, CancellationToken cancel) => Recognize(samples);
    /// Terms to bias recognition toward. Parakeet TDT keeps the list but doesn't boost (measured worse on the Mac).
    Task SetVocabulary(List<string> terms) => Task.CompletedTask;
}

/// End-of-turn probability from audio.
public interface ITurnEndModel
{
    Task<double> Probability(float[] turnAudio);
}

/// The models the pipeline composes. Everything but `Voice` is optional so the ears degrade gracefully while models download: no Smart Turn →
/// a neutral score; no batch recogniser → the streaming text becomes the transcript.
public sealed record SpeechModels(IVoiceProbabilityModel Voice, IStreamingTranscriber? Streaming, ITurnEndModel? TurnEnd, ITurnTranscriber? Transcriber);
