using System.Numerics;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Media;
using Avalonia.Threading;

namespace OpenGrind.App;

/// The app's animation layer on Avalonia: respects both the desktop's animation preference (`DesktopSettings.AnimationsEnabled`)
/// and OpenGrind's own `Reduce animations` toggle (`Reduced`), providing spring translation/scale, hover ease, and one-shot transitions.
public static class Motion
{
    public static bool Enabled => !Reduced && DesktopSettings.AnimationsEnabled;

    public static bool Reduced { get; private set; }
    public static event Action? Changed;

    public static void SetReduced(bool reduced)
    {
        if (Reduced == reduced) return;
        Reduced = reduced;
        Changed?.Invoke();
    }

    private static TranslateTransform EnsureTranslate(Visual element)
    {
        if (element.RenderTransform is TranslateTransform t) return t;
        var created = new TranslateTransform();
        element.RenderTransform = created;
        return created;
    }

    private static ScaleTransform EnsureScale(Visual element)
    {
        element.RenderTransformOrigin = RelativePoint.Center;
        if (element.RenderTransform is ScaleTransform s) return s;
        var created = new ScaleTransform(1, 1);
        element.RenderTransform = created;
        return created;
    }

    /// Moves `element` to `offset` with a smooth damped ease (or immediately when animations are off).
    public static void SpringTranslate(Visual element, Vector3 offset, double duration = 0.3, double bounce = 0.12)
    {
        var transform = EnsureTranslate(element);
        if (!Enabled)
        {
            transform.Transitions = null;
            transform.X = offset.X;
            transform.Y = offset.Y;
            return;
        }
        var easing = bounce > 0.2 ? (Easing)new CubicEaseOut() : new QuadraticEaseOut();
        transform.Transitions ??=
        [
            new DoubleTransition { Property = TranslateTransform.XProperty, Duration = TimeSpan.FromSeconds(duration), Easing = easing },
            new DoubleTransition { Property = TranslateTransform.YProperty, Duration = TimeSpan.FromSeconds(duration), Easing = easing },
        ];
        transform.X = offset.X;
        transform.Y = offset.Y;
    }

    /// Places `element` at `offset` immediately without animating.
    public static void Place(Visual element, Vector3 offset)
    {
        var transform = EnsureTranslate(element);
        var saved = transform.Transitions;
        transform.Transitions = null;
        transform.X = offset.X;
        transform.Y = offset.Y;
        transform.Transitions = saved;
    }

    /// Scales `element` about its center (e.g. a button pressing down to 0.97).
    public static void SpringScale(Visual element, float scale, double duration = 0.18, double bounce = 0.35)
    {
        var transform = EnsureScale(element);
        if (!Enabled)
        {
            transform.Transitions = null;
            transform.ScaleX = scale;
            transform.ScaleY = scale;
            return;
        }
        var easing = new CubicEaseOut();
        transform.Transitions ??=
        [
            new DoubleTransition { Property = ScaleTransform.ScaleXProperty, Duration = TimeSpan.FromSeconds(duration), Easing = easing },
            new DoubleTransition { Property = ScaleTransform.ScaleYProperty, Duration = TimeSpan.FromSeconds(duration), Easing = easing },
        ];
        transform.ScaleX = scale;
        transform.ScaleY = scale;
    }

    /// Adds a smooth ease-out transition to `element`'s opacity.
    public static void Ease(Visual element, TimeSpan duration)
    {
        if (!Enabled) return;
        element.Transitions ??= [];
        if (!element.Transitions.OfType<DoubleTransition>().Any(t => t.Property == Visual.OpacityProperty))
        {
            element.Transitions.Add(new DoubleTransition
            {
                Property = Visual.OpacityProperty,
                Duration = duration,
                Easing = new CubicEaseOut(),
            });
        }
    }

    /// Fades `element` in once (optionally rising from `rise` px) after `delay`. Instant when animations are off.
    public static void AppearOnce(Visual element, TimeSpan delay, TimeSpan duration, float rise, float fromScale = 1)
    {
        if (!Enabled)
        {
            element.Opacity = 1;
            return;
        }
        element.Opacity = 0;
        var translate = rise != 0 ? EnsureTranslate(element) : null;
        if (translate is not null) translate.Y = rise;

        _ = RunAppearAsync(element, translate, delay, duration);
    }

    private static async Task RunAppearAsync(Visual element, TranslateTransform? translate, TimeSpan delay, TimeSpan duration)
    {
        if (delay > TimeSpan.Zero) await Task.Delay(delay).ConfigureAwait(false);
        Dispatcher.UIThread.Post(() =>
        {
            Ease(element, duration);
            element.Opacity = 1;
            if (translate is not null)
            {
                translate.Transitions = [new DoubleTransition { Property = TranslateTransform.YProperty, Duration = duration, Easing = new CubicEaseOut() }];
                translate.Y = 0;
            }
        });
    }

    /// One-shot pulse: brightens over `rise`, fades back to 0 over `fade`. Stays hidden when animations are off.
    public static void GlowOnce(Visual element, TimeSpan rise, TimeSpan fade)
    {
        element.Opacity = 0;
        if (!Enabled) return;
        _ = RunGlowAsync(element, rise, fade);
    }

    private static async Task RunGlowAsync(Visual element, TimeSpan rise, TimeSpan fade)
    {
        Dispatcher.UIThread.Post(() =>
        {
            element.Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = rise, Easing = new CubicEaseOut() }];
            element.Opacity = 1;
        });
        await Task.Delay(rise).ConfigureAwait(false);
        Dispatcher.UIThread.Post(() =>
        {
            element.Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = fade, Easing = new CubicEaseOut() }];
            element.Opacity = 0;
        });
    }
}
