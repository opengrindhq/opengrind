using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;

namespace OpenGrind.App;

/// One key's state while this app is in front, for push-to-talk (`TalkKeyMonitor`). Read from the system 60 times a second rather than from
/// XAML's key events: the editor and the board are web views, whose keys never reach the page around them, and Alt alone is a system key.
/// Reading a key's state needs no permission on Windows and changes nothing for the app that has the key. While another app is in front the
/// key counts as up, so switching away while holding ends the turn.
public sealed class TalkKeyWatch
{
    private readonly DispatcherQueueTimer timer;
    private readonly int virtualKey;
    private readonly Action<bool> changed;
    private bool down;

    public TalkKeyWatch(int virtualKey, Action<bool> changed)
    {
        this.virtualKey = virtualKey;
        this.changed = changed;
        timer = DispatcherQueue.GetForCurrentThread().CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(16);
        timer.Tick += (_, _) => Poll();
        timer.Start();
    }

    public void Stop() => timer.Stop();

    private void Poll()
    {
        bool now;
        try { now = InFront() && (GetAsyncKeyState(virtualKey) & 0x8000) != 0; }
        catch { now = false; }
        if (now == down) return;
        down = now;
        changed(now);
    }

    private static bool InFront()
    {
        var window = GetForegroundWindow();
        if (window == IntPtr.Zero) return false;
        GetWindowThreadProcessId(window, out var process);
        return process == (uint)Environment.ProcessId;
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
}
