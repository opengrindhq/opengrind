using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;

namespace OpenGrind.App;

/// SwiftUI's `.onHover` and a button's `isPressed`, for any element: `changed(hovering, pressed)` runs on every change. A button marks its
/// own presses handled, so the press is listened to with handled events too.
public static class Hover
{
    public static void Track(UIElement element, Action<bool, bool> changed)
    {
        bool hovering = false, pressed = false;
        void Set(bool h, bool p)
        {
            if (h == hovering && p == pressed) return;
            hovering = h; pressed = p;
            changed(h, p);
        }
        element.PointerEntered += (_, _) => Set(true, pressed);
        element.PointerExited += (_, _) => Set(false, false);
        element.PointerCanceled += (_, _) => Set(false, false);
        element.PointerCaptureLost += (_, _) => Set(hovering, false);
        element.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler((_, e) =>
        {
            if (e.Pointer.PointerDeviceType != PointerDeviceType.Mouse || e.GetCurrentPoint(element).Properties.IsLeftButtonPressed) Set(true, true);
        }), true);
        element.AddHandler(UIElement.PointerReleasedEvent, new PointerEventHandler((_, _) => Set(hovering, false)), true);
    }
}
