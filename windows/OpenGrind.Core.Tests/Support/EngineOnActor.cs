// No Swift twin: Swift's `await engine.something(...)` hops onto the actor for any non-public member; C# internal members are
// plain, so a test reaches them with `OnActor`, which runs the call on the engine's scheduler (`Read` is for plain reads).
namespace OpenGrind.Core.Tests;

internal static class EngineOnActor
{
    public static Task OnActor(this InterviewEngine engine, Action<InterviewEngine> work) => engine.Actor.Run(() => work(engine));

    public static Task OnActor(this InterviewEngine engine, Func<InterviewEngine, Task> work) => engine.Actor.Run(() => work(engine));

    public static Task<T> OnActor<T>(this InterviewEngine engine, Func<InterviewEngine, Task<T>> work) => engine.Actor.Run(() => work(engine));
}
