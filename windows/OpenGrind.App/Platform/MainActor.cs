namespace OpenGrind.App;

/// Swift's `@MainActor` for a model that audio threads call back into: work posted from any thread runs on the thread the model was made on
/// (the window's, in the app). Where there is no such thread (a test), it runs where it is posted.
public sealed class MainActor
{
    private readonly SynchronizationContext? context = SynchronizationContext.Current;

    public void Post(Action work)
    {
        if (context is null) work();
        else context.Post(_ => work(), null);
    }
}
