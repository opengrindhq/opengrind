// The Mac has no twin: a sheet there holds the window while it closes, so nothing behind it hears the second click.
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;

namespace OpenGrind.App;

/// The second click of a double one on a button that closes its sheet or card: it would land on whatever stands behind, a row that opens. The
/// window hears no click until it is over.
internal static class SecondClick
{
    private static UIElement? window;
    private static long pressed;

    /// The window's content behind sheets and cards.
    public static void Guard(UIElement behind) => window = behind;

    /// A press on `front` may be the first of two.
    public static void Watch(UIElement front) =>
        front.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler((_, _) => pressed = Environment.TickCount64), handledEventsToo: true);

    /// What was pressed goes away now.
    public static async void Swallow()
    {
        var left = DoubleClick.Milliseconds - (Environment.TickCount64 - pressed);
        if (window is not { IsHitTestVisible: true } behind || left <= 0) return;
        behind.IsHitTestVisible = false;
        await Task.Delay((int)left);
        behind.IsHitTestVisible = true;
    }
}
