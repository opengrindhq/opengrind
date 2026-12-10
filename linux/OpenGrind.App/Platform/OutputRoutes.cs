using OpenGrind.Core;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Where sound goes now on Linux: delegates to `OpenGrind.Speech.LinuxOutputRoutes` over PipeWire/PulseAudio.
public static class OutputRoutes
{
    public static OutputRoute Current() => LinuxOutputRoutes.TryGetDefaultRoute();

    public static IDisposable Monitor(Action<OutputRoute> changed) => LinuxOutputRoutes.Watch(changed);
}
