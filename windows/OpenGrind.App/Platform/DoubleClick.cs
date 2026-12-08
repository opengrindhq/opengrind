using System.Runtime.InteropServices;

namespace OpenGrind.App;

/// Windows' own double-click time, which `RowClick` takes the second click of a double-click by (AppKit says it in the event's click count;
/// WinUI's buttons don't).
public static class DoubleClick
{
    [DllImport("user32.dll")]
    private static extern uint GetDoubleClickTime();

    public static long Milliseconds
    {
        get
        {
            try { return GetDoubleClickTime(); }
            catch { return 500; }
        }
    }
}
