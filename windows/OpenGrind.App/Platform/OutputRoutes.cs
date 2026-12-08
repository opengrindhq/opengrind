using NAudio.CoreAudioApi;
using OpenGrind.Core;

namespace OpenGrind.App;

/// Where sound goes now (the Mac's `OutputRouteMonitor`): the form factor of the default speaker endpoint the interview plays on, the same
/// one `WasapiBackend` reads. Reading it opens nothing.
public static class OutputRoutes
{
    /// The route now; unknown when there is no speaker, or no way to ask.
    public static OutputRoute Current()
    {
        if (!OperatingSystem.IsWindows()) return OutputRoute.Unknown;
        try
        {
            using var devices = new MMDeviceEnumerator();
            using var device = devices.GetDefaultAudioEndpoint(DataFlow.Render, Role.Communications);
            return RouteOf(device);
        }
        catch { return OutputRoute.Unknown; }
    }

    private static OutputRoute RouteOf(MMDevice device)
    {
        try
        {
            // PKEY_AudioEndpoint_FormFactor: 1 speakers, 3 headphones, 5 headset (and 6 handset).
            var factor = device.Properties[new PropertyKey(new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"), 0)].Value;
            return factor is uint f ? (f is 3 or 5 or 6 ? OutputRoute.Headphones : f == 1 ? OutputRoute.Speakers : OutputRoute.Unknown) : OutputRoute.Unknown;
        }
        catch { return OutputRoute.Unknown; }
    }

    /// Tells `changed` the route whenever the default speaker or its connection changes, on any thread, until it is disposed.
    public static IDisposable Monitor(Action<OutputRoute> changed)
    {
        if (!OperatingSystem.IsWindows()) return new Nothing();
        try
        {
            var devices = new MMDeviceEnumerator();
            var client = devices.CreateNotificationClient(useSynchronizationContext: false);
            void Report() => changed(Current());
            client.DefaultDeviceChanged += (_, _) => Report();
            client.DeviceStateChanged += (_, _) => Report();
            client.DeviceAdded += (_, _) => Report();
            client.DeviceRemoved += (_, _) => Report();
            return new Subscription(devices, client);
        }
        catch { return new Nothing(); }
    }

    private sealed class Nothing : IDisposable
    {
        public void Dispose() { }
    }

    private sealed class Subscription(MMDeviceEnumerator devices, MMDeviceNotificationClient client) : IDisposable
    {
        public void Dispose()
        {
            try { client.Dispose(); } catch { }
            try { devices.Dispose(); } catch { }
        }
    }
}
