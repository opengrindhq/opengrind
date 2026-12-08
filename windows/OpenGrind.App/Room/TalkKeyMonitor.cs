using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Xaml;
#endif

namespace OpenGrind.App;

/// Push-to-talk's key: watches the chosen key while the room is open and the app is in front. The Mac's local monitor sees modifier changes in
/// every window of the app; here `TalkKeyWatch` (Platform) reads the key's state, which the editor's web view can't hide, and passes nothing
/// on or stops anything, so a held Alt still does what Alt does.
///
/// Switching away from the app while holding releases it: the key's own release goes to the other app.
public sealed class TalkKeyMonitor
{
#if !OG_PURE
    private TalkKeyWatch? watch;
#endif
    private bool held;
    private readonly TalkKey key;
    private readonly Func<bool> isIgnored;
    private readonly Action<bool> onChange;

    /// `isIgnored`: while this says so (a sheet is over the room) the key is up as far as the room can tell, whatever it does.
    public TalkKeyMonitor(TalkKey key, Func<bool>? isIgnored, Action<bool> onChange)
    {
        this.key = key;
        this.isIgnored = isIgnored ?? (() => false);
        this.onChange = onChange;
#if !OG_PURE
        if (Flag(key) is { } virtualKey) watch = new TalkKeyWatch(virtualKey, Handle);
#endif
    }

    public void Stop()
    {
        Set(false);
#if !OG_PURE
        watch?.Stop();
        watch = null;
#endif
    }

    /// The key went down or up (or the app went to the back, which is up).
    public void Handle(bool down) => Set(!isIgnored() && down);

    private void Set(bool down)
    {
        if (down == held) return;
        held = down;
        onChange(down);
    }

    /// The Windows virtual key watched: right Alt (VK_RMENU) and right Ctrl (VK_RCONTROL), the left ones left alone. fn never reaches Windows
    /// (the keyboard handles it itself), so it has none: the dock's hold button is the way to talk.
    public static int? Flag(TalkKey key) => key switch
    {
        TalkKey.RightOption => 0xA5,
        TalkKey.RightCommand => 0xA3,
        _ => null,
    };
}

#if !OG_PURE
public static class TalkKeyMonitorExtensions
{
    extension(FrameworkElement view)
    {
        /// Push-to-talk's key for this room, while it is on screen.
        public void TalkKey(InterviewModel model)
        {
            TalkKeyMonitor? monitor = null;
            void Install()
            {
                if (monitor is not null || model.IsDemo || model.State.TalkKey is not { } key) return;
                monitor = new TalkKeyMonitor(key, () => model.IsRoomCovered, held => model.SetTalkHeld(held));
            }
            view.Loaded += (_, _) => Install();
            view.Unloaded += (_, _) =>
            {
                monitor?.Stop();
                monitor = null;
            };
            if (view.IsLoaded) Install();
        }
    }
}
#endif
