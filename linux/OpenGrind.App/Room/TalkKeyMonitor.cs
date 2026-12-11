using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Push-to-talk's key: watches the chosen key while the room is open and the app is in front.
/// Delegates to Linux `TalkKeyWatch` (X11 `XQueryKeymap` + Wayland tunnelled key fallback).
public sealed class TalkKeyMonitor
{
    private TalkKeyWatch? watch;
    private bool held;
    private readonly TalkKey key;
    private readonly Func<bool> isIgnored;
    private readonly Action<bool> onChange;

    public TalkKeyMonitor(TalkKey key, Func<bool>? isIgnored, Action<bool> onChange, Window? window = null)
    {
        this.key = key;
        this.isIgnored = isIgnored ?? (() => false);
        this.onChange = onChange;
        if (MappedKey(key) is { } mapped) watch = new TalkKeyWatch(mapped, Handle, window);
    }

    public void Stop()
    {
        Set(false);
        watch?.Stop();
        watch = null;
    }

    public void Handle(bool down) => Set(!isIgnored() && down);

    private void Set(bool down)
    {
        if (down == held) return;
        held = down;
        onChange(down);
    }

    public static Key? MappedKey(TalkKey key) => key switch
    {
        TalkKey.RightOption => Key.RightAlt,
        TalkKey.RightCommand => Key.RightCtrl,
        _ => null,
    };

    public static int? Flag(TalkKey key) => key switch
    {
        TalkKey.RightOption => 0xA5,
        TalkKey.RightCommand => 0xA3,
        _ => null,
    };
}

public static class TalkKeyMonitorExtensions
{
    extension(Control view)
    {
        public void TalkKey(InterviewModel model)
        {
            TalkKeyMonitor? monitor = null;
            void Install()
            {
                if (monitor is not null || model.IsDemo || model.State.TalkKey is not { } key) return;
                monitor = new TalkKeyMonitor(key, () => model.IsRoomCovered, held => model.SetTalkHeld(held), TopLevel.GetTopLevel(view) as Window);
            }
            view.AttachedToVisualTree += (_, _) => Install();
            view.DetachedFromVisualTree += (_, _) =>
            {
                monitor?.Stop();
                monitor = null;
            };
            if (view.IsAttachedToVisualTree()) Install();
        }
    }
}
