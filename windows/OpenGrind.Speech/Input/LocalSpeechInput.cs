using OpenGrind.Core;

namespace OpenGrind.Speech;

/// The ears on the real microphone: `AudioIO` capture (echo-cancelled by the capture path) into the speech pipeline. Event times are on
/// the engine's clock.
public sealed class LocalSpeechInput : ISpeechInput, IDisposable
{
    private readonly EventStream<SpeechInputEvent> stream = new();
    public IAsyncEnumerable<SpeechInputEvent> Events => stream.Stream;
    private readonly AudioIO audio;
    private readonly SpeechPipeline pipeline;
    private readonly IInterviewClock clock;
    private Guid? observer;
    public bool MeasuresRoom { get; }

    public LocalSpeechInput(AudioIO audio, SpeechModels models, IInterviewClock clock, PipelineConfiguration? configuration = null)
    {
        configuration ??= new PipelineConfiguration();
        MeasuresRoom = configuration.RoomMeasurement is not null;
        pipeline = new SpeechPipeline(models, configuration, stream.Yield);
        this.audio = audio;
        this.clock = clock;
    }

    /// Opens the microphone and starts listening.
    public Task Start()
    {
        observer ??= audio.ObserveEvents(@event =>
        {
            if (@event is AudioIO.Event.Problem problem) stream.Yield(new SpeechInputEvent.Problem(problem.Message));
        });
        try
        {
            // Each block has been fully captured by the time it is delivered, so "now" is a valid upper bound for its last sample;
            // SampleClock turns those bounds into exact times.
            audio.StartCapture((block, afterGap) => pipeline.Ingest(block, clock.Now, afterGap));
        }
        catch (Exception error)
        {
            stream.Yield(new SpeechInputEvent.Problem($"The microphone couldn't start: {error.Message}"));
            throw;
        }
        return Task.CompletedTask;
    }

    public Task Stop()
    {
        audio.StopCapture();
        if (observer is { } id) audio.RemoveObserver(id);
        observer = null;
        return Task.CompletedTask;
    }

    public Task CommitTurn() { pipeline.CommitTurn(); return Task.CompletedTask; }
    public Task EndSpeech() { pipeline.EndSpeech(); return Task.CompletedTask; }
    public Task SetInterviewerSpeaking(bool speaking) { pipeline.SetInterviewerSpeaking(speaking); return Task.CompletedTask; }
    public Task SetVocabulary(List<string> terms) { pipeline.SetVocabulary(terms); return Task.CompletedTask; }

    public void Dispose()
    {
        pipeline.Dispose();
        stream.Finish();
    }
}
