using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace OpenGrind.App;

/// Breathing orb shown during long waits (initial catalog load, session connecting).
/// Renders the active `ColorTheme.OrbColors` radial sphere in Milestone 2; Milestone 4 upgrades it to the SkSL `SamOrb` shader.
public sealed class LoadingOrb : UserControl
{
    private readonly Control orb;
    private readonly ScaleTransform breath = new(1, 1);
    private readonly DateTime started = DateTime.UtcNow;
    private DispatcherTimer? timer;

    public LoadingOrb(string status, string? detail = null, double size = 64, bool compact = false, double delay = LoadingTiming.AppearsAfter)
    {
        Focusable = false;
        orb = BuildOrbVisual(size, showsAura: !compact);
        orb.RenderTransform = breath;
        orb.RenderTransformOrigin = RelativePoint.Center;
        orb.VerticalAlignment = VerticalAlignment.Center;

        var lines = new StackPanel { Spacing = 5, VerticalAlignment = VerticalAlignment.Center };
        var title = Ui.Text(status, compact ? 15 : 16, Palette.Label, FontWeight.SemiBold);
        title.LetterSpacing = Font.Tracking(-0.2, compact ? 15 : 16);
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
            Content = new StackPanel
            {
                Spacing = 22,
                Children = { orb, lines },
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
        }

        Opacity = delay > 0 ? 0 : 1;
        Motion.Ease(this, TimeSpan.FromMilliseconds(300));
        IDisposable? revealTimer = null;
        AttachedToVisualTree += (_, _) =>
        {
            if (Motion.Enabled)
            {
                timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
                timer.Tick += (_, _) => Breathe();
                timer.Start();
            }
            if (delay > 0)
            {
                revealTimer?.Dispose();
                revealTimer = DispatcherTimer.RunOnce(() => Opacity = 1, TimeSpan.FromSeconds(delay));
            }
        };
        DetachedFromVisualTree += (_, _) =>
        {
            revealTimer?.Dispose();
            revealTimer = null;
            timer?.Stop();
            timer = null;
        };
    }

    private static Control BuildOrbVisual(double size, bool showsAura)
    {
        var colors = ColorTheme.Current.OrbColors;
        var deep = Palette.IsDark ? colors.DeepDark.Color : colors.DeepLight.Color;
        var sphere = new Ellipse
        {
            Width = size,
            Height = size,
            Fill = new RadialGradientBrush
            {
                GradientOrigin = new RelativePoint(0.35, 0.30, RelativeUnit.Relative),
                Center = new RelativePoint(0.45, 0.45, RelativeUnit.Relative),
                RadiusX = new RelativeScalar(0.65, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.65, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(colors.Ice.Color, 0.0),
                    new GradientStop(colors.Highlight.Color, 0.25),
                    new GradientStop(colors.Middle.Color, 0.55),
                    new GradientStop(colors.Body.Color, 0.80),
                    new GradientStop(deep, 1.0),
                },
            },
        };
        if (!showsAura) return sphere;
        var auraSize = size * 1.38;
        var aura = new Ellipse
        {
            Width = auraSize,
            Height = auraSize,
            Fill = new RadialGradientBrush
            {
                Center = RelativePoint.Center,
                GradientOrigin = RelativePoint.Center,
                RadiusX = new RelativeScalar(0.5, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.5, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Palette.WithAlpha(colors.Body.Color, 0.28), 0.0),
                    new GradientStop(Palette.WithAlpha(colors.Body.Color, 0.0), 1.0),
                },
            },
        };
        return new Grid { Width = auraSize, Height = auraSize, Children = { aura, sphere } };
    }

    private void Breathe()
    {
        var level = LoadingTiming.BreathLevel((DateTime.UtcNow - started).TotalSeconds);
        breath.ScaleX = breath.ScaleY = 0.88 + 0.12 * level;
        orb.Opacity = 0.72 + 0.28 * level;
    }
}
