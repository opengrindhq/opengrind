// The Mac's waveform ripples while held (`.symbolEffect(.variableColor.iterative)`); here it is still.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Push-to-talk in the control dock: a button to hold while speaking, which also shows when the talk key is held. Idle it reads "Hold to talk"
/// with the key; held it fills with the accent and says who is listening; muted it steps back, since mute wins over a held key. The interview
/// room's dock and a Codebase room's call both use it: `read` gives whether it is held, muted and live, `source` says when that may change.
public sealed partial class HoldToTalkControl : UserControl
{
    private readonly TalkKey key;
    /// Who is listening.
    private readonly string name;
    private readonly Func<(bool Held, bool Muted, bool Live)> read;
    private readonly Action<bool> setHeld;
    private readonly INotifyPropertyChanged source;
    private bool pressing;
    private bool observing;
    private readonly Border face = new() { Width = 184, Height = 40, CornerRadius = new CornerRadius(9), BorderThickness = new Thickness(1), Padding = new Thickness(8, 0, 10, 0) };
    private readonly Ellipse disc = new() { Width = 22, Height = 22 };
    private readonly TextBlock glyph = new();
    private readonly TextBlock title = Ui.Text("", 12.5, Palette.Label, FontWeights.SemiBold);
    private readonly ContentPresenter detail = new();
    private (bool Held, bool Muted, bool Live)? drawn;

    /// The interview room's dock.
    public HoldToTalkControl(InterviewModel model, TalkKey key)
        : this(key, model.Setup.InterviewerName, () => (model.IsTalkHeld, model.State.IsMicrophoneMuted, model.IsLive), model.SetTalkHeld, model)
    {
    }

    public HoldToTalkControl(TalkKey key, string name, Func<(bool Held, bool Muted, bool Live)> read, Action<bool> setHeld, INotifyPropertyChanged source)
    {
        this.key = key;
        this.name = name;
        this.read = read;
        this.setHeld = setHeld;
        this.source = source;
        var badge = new Grid { Width = 22, Height = 22, VerticalAlignment = VerticalAlignment.Center };
        badge.Children.Add(disc);
        badge.Children.Add(glyph);
        var words = Ui.Column(1, title, detail);
        words.VerticalAlignment = VerticalAlignment.Center;
        face.Child = Ui.Row(9, badge, words);
        Content = face;
        IsTabStop = false;
        this.Help($"Hold to talk: hold {key.DisplayName} or this button while you speak; let go to hand {name} the turn.");
        AutomationProperties.SetHelpText(this, $"Hold {key.DisplayName} while you speak");
        PointerPressed += (_, e) =>
        {
            if (!CapturePointer(e.Pointer)) return;
            e.Handled = true;
            if (pressing) return;
            pressing = true;
            setHeld(true);
        };
        PointerReleased += (_, e) => { Release(); ReleasePointerCapture(e.Pointer); };
        PointerCaptureLost += (_, _) => Release();
        PointerCanceled += (_, _) => Release();
        Draw();
        Observe(true);
        Loaded += (_, _) => { Observe(true); Draw(); };
        Unloaded += (_, _) => { Observe(false); Release(); };
    }

    private void Release()
    {
        if (!pressing) return;
        pressing = false;
        setHeld(false);
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on) source.PropertyChanged += Changed; else source.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var (isHeld, muted, live) = read();
        var held = isHeld && !muted;
        var now = (held, muted, live);
        if (drawn == now) return;
        drawn = now;
        disc.Fill = held ? Palette.Faded(Palette.OnAccent, 0.22) : Palette.AccentTint;
        var symbol = held ? "waveform" : "hand.point.up.left.fill";
        glyph.Text = Symbols.Glyph(symbol);
        glyph.FontFamily = Symbols.Family(symbol);
        glyph.FontSize = Symbols.Size(10.5, symbol);
        glyph.FontWeight = FontWeights.SemiBold;
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        glyph.IsTextScaleFactorEnabled = false;
        glyph.Foreground = held ? Palette.OnAccent : Palette.AccentText;
        title.Text = muted ? "Muted" : held ? $"{name} hears you" : "Hold to talk";
        title.Foreground = held ? Palette.OnAccent : muted ? Palette.Label3 : Palette.Label;
        var ink = held ? Palette.Faded(Palette.OnAccent, 0.8) : Palette.Label3;
        if (muted) detail.Content = Ui.Text("Unmute to talk", 11, ink);
        else if (held) detail.Content = Ui.Text("Let go to send", 11, ink);
        else
        {
            var or = Ui.Text("or hold here", 11, ink);
            or.VerticalAlignment = VerticalAlignment.Center;
            detail.Content = Ui.Row(5, new KeyHint(key.Symbol) { VerticalAlignment = VerticalAlignment.Center }, or);
        }
        face.Background = held ? Palette.AccentGradient : Palette.Panel;
        face.BorderBrush = held ? new SolidColorBrush(Microsoft.UI.Colors.Transparent) : Palette.Line;
        Opacity = muted || !live ? 0.6 : 1;
        AutomationProperties.SetName(this, held ? "Talking" : "Hold to talk");
    }
}
