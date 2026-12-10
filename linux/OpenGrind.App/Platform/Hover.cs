using Avalonia.Input;
using Avalonia.Interactivity;

namespace OpenGrind.App;

/// Tracks hover and primary-button press state for any Avalonia `InputElement`, including controls that mark pointer events handled.
public static class Hover
{
    public static void Track(InputElement element, Action<bool, bool> changed)
    {
        bool hovering = false, pressed = false;
        void Set(bool h, bool p)
        {
            if (h == hovering && p == pressed) return;
            hovering = h;
            pressed = p;
            changed(h, p);
        }

        element.PointerEntered += (_, _) => Set(true, pressed);
        element.PointerExited += (_, _) => Set(false, false);
        element.PointerCaptureLost += (_, _) => Set(hovering, false);
        element.AddHandler(InputElement.PointerPressedEvent, (_, e) =>
        {
            var props = e.GetCurrentPoint(element).Properties;
            if (e.Pointer.Type != PointerType.Mouse || props.IsLeftButtonPressed) Set(true, true);
        }, RoutingStrategies.Tunnel | RoutingStrategies.Bubble, handledEventsToo: true);
        element.AddHandler(InputElement.PointerReleasedEvent, (_, _) => Set(hovering, false),
            RoutingStrategies.Tunnel | RoutingStrategies.Bubble, handledEventsToo: true);
    }
}
