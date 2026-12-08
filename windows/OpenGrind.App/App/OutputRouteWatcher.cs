using OpenGrind.Core;

namespace OpenGrind.App;

/// The current audio output (speakers or headphones) for the setup screen's audio check, kept up to date while the screen is open. Reading the
/// route opens nothing.
public sealed class OutputRouteWatcher : Observable
{
    private OutputRoute route = OutputRoutes.Current();
    public OutputRoute Route { get => route; private set => Set(ref route, value); }
    private IDisposable? monitor;
    private readonly MainActor main = new();

    public void Start()
    {
        if (monitor is not null) return;
        Route = OutputRoutes.Current();
        monitor = OutputRoutes.Monitor(changed => main.Post(() => { if (monitor is not null) Route = changed; }));
    }

    public void Stop()
    {
        monitor?.Dispose();
        monitor = null;
    }

    /// The advice in a few words, for the setup's one-line audio row.
    public static string ShortAdvice(OutputRoute route) => route switch
    {
        OutputRoute.Headphones => "You can interrupt quickly.",
        _ => "Use headphones for the best experience.",
    };

    /// The note under the route, about barge-in and echo on speakers.
    public static string Advice(OutputRoute route) => route switch
    {
        OutputRoute.Headphones => "Headphones: the microphone hears only you, and you can interrupt the interviewer quickly.",
        OutputRoute.Speakers => "Speakers work, but the microphone can hear the interviewer, and an echo can be taken for you. "
            + "Use headphones for the best experience.",
        _ => "Couldn't tell where audio is going. Use headphones for the best experience.",
    };

    /// The room's hint while the voice plays on speakers.
    public const string RoomHint = "On speakers the mic can hear the interviewer. Headphones work best.";
}
