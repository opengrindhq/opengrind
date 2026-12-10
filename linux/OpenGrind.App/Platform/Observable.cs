using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Threading;

namespace OpenGrind.App;

/// SwiftUI's `@Observable`: a property raises `PropertyChanged` only when its value changes.
public abstract class Observable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string name = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        Changed(name);
        return true;
    }

    protected void Changed(string name)
    {
#if DEBUG
        if (PropertyChanged is not null) CheckThread(name);
#endif
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

#if DEBUG
    private static readonly HashSet<string> offThread = [];

    /// Views listen on the UI thread; report once per property if mutated from a background thread while the app is live.
    private void CheckThread(string name)
    {
        if (Application.Current is null || Dispatcher.UIThread.CheckAccess()) return;
        var property = $"{GetType().Name}.{name}";
        lock (offThread) { if (!offThread.Add(property)) return; }
        Log.Error($"{property} changed off the window's thread, with views listening:{Environment.NewLine}{Environment.StackTrace}");
    }
#endif
}
