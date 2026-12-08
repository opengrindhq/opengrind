using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OpenGrind.App;

/// SwiftUI's `@Observable`, as compiled `x:Bind` reads it: a property raises `PropertyChanged` when it changes. Written by hand rather
/// than with a source generator: it is short and needs nothing at run time.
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
#if DEBUG && !OG_PURE
        if (PropertyChanged is not null) CheckThread(name);
#endif
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

#if DEBUG && !OG_PURE
    private static readonly HashSet<string> offThread = [];

    /// Views listen on the window's thread, and one touched from another throws (RPC_E_WRONG_THREAD), often inside a task nobody awaits, where it
    /// is only logged when the task is collected. A debug build says so at once, once for each property, with where the change came from.
    private void CheckThread(string name)
    {
        if (Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread() is not null) return;
        var property = $"{GetType().Name}.{name}";
        lock (offThread) { if (!offThread.Add(property)) return; }
        Log.Error($"{property} changed off the window's thread, with views listening:{Environment.NewLine}{Environment.StackTrace}");
    }
#endif
}
