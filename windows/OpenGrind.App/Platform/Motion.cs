using System.Numerics;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;
using Windows.UI;

namespace OpenGrind.App;

/// The Mac's motion on Windows' compositor: SwiftUI's springs as composition springs, its ease-outs as XAML's own transitions. Both run on
/// the compositor's thread, as the Mac's run in Core Animation, so the UI thread does no work per frame.
public static class Motion
{
    /// Whether motion runs: Windows' animation effects are on (Settings, Accessibility, Animation effects; off is the Mac's Reduce Motion) and
    /// the app's own Reduce animations is off (Settings → Appearance; on by default on a low-end PC).
    public static bool Enabled => !Reduced && new Windows.UI.ViewManagement.UISettings().AnimationsEnabled;

    /// The app's own Reduce animations, as `AppModel` reads it from the settings and the machine. The Mac's root view puts it in the environment.
    public static bool Reduced { get; private set; }
    /// `Reduced` changed: what moves on its own (Home's drawings) stops or starts. Anything else reads `Enabled` when it next draws.
    public static event Action? Changed;

    public static void SetReduced(bool reduced)
    {
        if (Reduced == reduced) return;
        Reduced = reduced;
        Changed?.Invoke();
    }

    /// SwiftUI's `.spring(duration:bounce:)`: the period is the duration, the damping one less the bounce.
    private static SpringVector3NaturalMotionAnimation Spring(Compositor compositor, double duration, double bounce)
    {
        var spring = compositor.CreateSpringVector3Animation();
        spring.Period = TimeSpan.FromSeconds(duration / (2 * Math.PI) * 1.6);
        spring.DampingRatio = (float)Math.Clamp(1 - bounce, 0.1, 1);
        return spring;
    }

    /// Moves an element by `offset` (its Translation) with a spring: a thumb that slides between segments.
    public static void SpringTranslate(UIElement element, Vector3 offset, double duration = 0.3, double bounce = 0.12)
    {
        var visual = ElementCompositionPreview.GetElementVisual(element);
        ElementCompositionPreview.SetIsTranslationEnabled(element, true);
        if (!Enabled)
        {
            visual.Properties.InsertVector3("Translation", offset);
            return;
        }
        var spring = Spring(visual.Compositor, duration, bounce);
        spring.Target = "Translation";
        spring.FinalValue = offset;
        visual.StartAnimation("Translation", spring);
    }

    /// Puts an element at `offset` (its Translation) at once, where a later `SpringTranslate` starts from.
    public static void Place(UIElement element, Vector3 offset)
    {
        ElementCompositionPreview.SetIsTranslationEnabled(element, true);
        ElementCompositionPreview.GetElementVisual(element).Properties.InsertVector3("Translation", offset);
    }

    /// Scales an element about its middle with a spring: a button sinking 3% under a press.
    public static void SpringScale(FrameworkElement element, float scale, double duration = 0.18, double bounce = 0.35)
    {
        var visual = ElementCompositionPreview.GetElementVisual(element);
        visual.CenterPoint = new Vector3((float)element.ActualWidth / 2, (float)element.ActualHeight / 2, 0);
        if (!Enabled)
        {
            visual.Scale = new Vector3(scale, scale, 1);
            return;
        }
        var spring = Spring(visual.Compositor, duration, bounce);
        spring.FinalValue = new Vector3(scale, scale, 1);
        visual.StartAnimation("Scale", spring);
    }

    /// SwiftUI's `.easeOut(duration:)` on an element's opacity and lift: what a hover changes.
    public static void Ease(UIElement element, TimeSpan duration)
    {
        if (!Enabled) return;
        element.OpacityTransition ??= new ScalarTransition { Duration = duration };
        element.TranslationTransition ??= new Vector3Transition { Duration = duration };
    }

    /// A soft drop shadow under a rounded shape, in a colour of its own: the panel's and the thumbs'. `host` is an empty element laid
    /// exactly under `shape`; the shadow follows its size.
    public static void Shadow(FrameworkElement host, Microsoft.UI.Xaml.Shapes.Shape shape, Func<Color> color, float blur, float y)
    {
        var compositor = ElementCompositionPreview.GetElementVisual(host).Compositor;
        var sprite = compositor.CreateSpriteVisual();
        var shadow = compositor.CreateDropShadow();
        shadow.BlurRadius = blur;
        shadow.Offset = new Vector3(0, y, 0);
        shadow.Color = color();
        sprite.Shadow = shadow;
        void Size() => sprite.Size = new Vector2((float)host.ActualWidth, (float)host.ActualHeight);
        host.SizeChanged += (_, _) => { Size(); shadow.Mask = shape.GetAlphaMask(); };
        Palette.Changed += () => shadow.Color = color();
        Size();
        ElementCompositionPreview.SetElementChildVisual(host, sprite);
    }

    /// Fades an element in once, rising `rise` points and growing from `fromScale`, after `delay`: the Accepted moment's check and card. Nothing
    /// moves with animations off.
    public static void AppearOnce(FrameworkElement element, TimeSpan delay, TimeSpan duration, float rise, float fromScale = 1)
    {
        if (!Enabled) return;
        var visual = ElementCompositionPreview.GetElementVisual(element);
        var compositor = visual.Compositor;
        var easing = compositor.CreateCubicBezierEasingFunction(new Vector2(0, 0), new Vector2(0.58f, 1));
        visual.Opacity = 0;
        var fade = compositor.CreateScalarKeyFrameAnimation();
        fade.InsertKeyFrame(0, 0);
        fade.InsertKeyFrame(1, 1, easing);
        fade.Duration = duration;
        fade.DelayTime = delay;
        fade.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
        visual.StartAnimation("Opacity", fade);
        if (rise != 0)
        {
            ElementCompositionPreview.SetIsTranslationEnabled(element, true);
            var lift = compositor.CreateVector3KeyFrameAnimation();
            lift.InsertKeyFrame(0, new Vector3(0, rise, 0));
            lift.InsertKeyFrame(1, Vector3.Zero, easing);
            lift.Duration = duration;
            lift.DelayTime = delay;
            lift.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
            visual.StartAnimation("Translation", lift);
        }
        if (fromScale != 1)
        {
            void Centre() => visual.CenterPoint = new Vector3((float)element.ActualWidth / 2, (float)element.ActualHeight / 2, 0);
            Centre();
            element.SizeChanged += (_, _) => Centre();
            var grow = compositor.CreateVector3KeyFrameAnimation();
            grow.InsertKeyFrame(0, new Vector3(fromScale, fromScale, 1));
            grow.InsertKeyFrame(1, Vector3.One, easing);
            grow.Duration = duration;
            grow.DelayTime = delay;
            grow.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
            visual.StartAnimation("Scale", grow);
        }
    }

    /// One glow: an element brightens over `rise`, then fades out over `fade`, and stays hidden. Hidden from the start with animations off.
    public static void GlowOnce(UIElement element, TimeSpan rise, TimeSpan fade)
    {
        var visual = ElementCompositionPreview.GetElementVisual(element);
        visual.Opacity = 0;
        if (!Enabled) return;
        var compositor = visual.Compositor;
        var glow = compositor.CreateScalarKeyFrameAnimation();
        var total = rise + fade;
        glow.InsertKeyFrame(0, 0);
        glow.InsertKeyFrame((float)(rise / total), 1);
        glow.InsertKeyFrame(1, 0);
        glow.Duration = total;
        visual.StartAnimation("Opacity", glow);
    }
}
