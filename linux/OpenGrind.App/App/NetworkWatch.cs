using System.Net.NetworkInformation;
using Avalonia;
using Avalonia.Threading;

namespace OpenGrind.App;

/// Tells the app when network availability changes on Linux, dispatching callbacks to Avalonia's UI thread.
public sealed class NetworkWatch : IDisposable
{
    private readonly Action<bool> changed;
    private bool stopped;

    public NetworkWatch(Action<bool> changed)
    {
        this.changed = changed;
        NetworkChange.NetworkAvailabilityChanged += Changed;
        Report(NetworkInterface.GetIsNetworkAvailable());
    }

    private void Changed(object? sender, NetworkAvailabilityEventArgs e) => Report(e.IsAvailable);

    private void Report(bool available)
    {
        void Run() { if (!stopped) changed(available); }
        if (Application.Current is not null && !Dispatcher.UIThread.CheckAccess())
            Dispatcher.UIThread.Post(Run);
        else
            Run();
    }

    public void Dispose()
    {
        stopped = true;
        NetworkChange.NetworkAvailabilityChanged -= Changed;
    }
}
