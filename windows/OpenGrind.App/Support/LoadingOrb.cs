using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace OpenGrind.App;

/// A long wait, said by Sam's orb breathing over a line of what is happening and, muted under it, how far along it is or how long it takes:
/// the first launch while the question library is made, a session connecting. The orb is the shader's settled picture (`SamOrb`,
/// `animated: false`), breathing in scale and light; with Windows' animation effects off it stays still. The lines come from what the code is
/// really doing, never from steps made up for the screen.
public sealed partial class LoadingOrb : UserControl
{
    private readonly FrameworkElement orb;
    private readonly ScaleTransform breath = new();
    private readonly DateTime started = DateTime.UtcNow;

    /// `compact` lays the lines beside the orb in a row (a card's header) instead of centring both in the space given.
    public LoadingOrb(string status, string? detail = null, double size = 64, bool compact = false, double delay = LoadingTiming.AppearsAfter)
    {
        IsTabStop = false;
        orb = new SamOrb(SamOrb.MoodType.Thinking, size, showsAura: !compact, animated: false)
        {
            RenderTransform = breath,
            RenderTransformOrigin = new Point(0.5, 0.5),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var lines = new StackPanel { Spacing = 5, VerticalAlignment = VerticalAlignment.Center };
        var title = Ui.Text(status, compact ? 15 : 16, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.2, compact ? 15 : 16);
        title.TextWrapping = TextWrapping.Wrap;
        lines.Children.Add(title);
        if (detail is not null)
        {
            var under = Ui.Text(detail, 12.5, Palette.Label3);
            under.TextWrapping = TextWrapping.Wrap;
            lines.Children.Add(under);
        }
        if (compact)
        {
            Content = Ui.Row(12, orb, lines);
        }
        else
        {
            title.TextAlignment = TextAlignment.Center;
            if (lines.Children.Count > 1) ((TextBlock)lines.Children[1]).TextAlignment = TextAlignment.Center;
            lines.HorizontalAlignment = HorizontalAlignment.Center;
            orb.HorizontalAlignment = HorizontalAlignment.Center;
            Content = new StackPanel { Spacing = 22, Children = { orb, lines }, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        }
        Opacity = delay > 0 ? 0 : 1;
        Motion.Ease(this, TimeSpan.FromMilliseconds(300));
        Loaded += async (_, _) =>
        {
            if (Motion.Enabled) CompositionTarget.Rendering += Breathe;
            if (delay > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(delay));
                Opacity = 1;
            }
        };
        Unloaded += (_, _) => CompositionTarget.Rendering -= Breathe;
    }

    private void Breathe(object? sender, object e)
    {
        var level = LoadingTiming.BreathLevel((DateTime.UtcNow - started).TotalSeconds);
        breath.ScaleX = breath.ScaleY = 0.88 + 0.12 * level;
        orb.Opacity = 0.72 + 0.28 * level;
    }
}
