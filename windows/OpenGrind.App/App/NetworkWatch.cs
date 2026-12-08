using System.Net.NetworkInformation;
using Microsoft.UI.Dispatching;

namespace OpenGrind.App;

/// Tells the app when this PC gains or loses a network, as the system sees it. A network isn't proof the catalog server answers;
/// `AppModel.CatalogUnreachable` covers that.
public sealed class NetworkWatch : IDisposable
{
    private readonly Action<bool> changed;
    private readonly DispatcherQueue? main = DispatcherQueue.GetForCurrentThread();
    private bool stopped;

    /// `changed` gets true or false on the UI thread whenever the network's status changes, and once at the start with how things stand.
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
        if (main is null || !main.TryEnqueue(Run)) Run();
    }

    public void Dispose()
    {
        stopped = true;
        NetworkChange.NetworkAvailabilityChanged -= Changed;
    }
}
