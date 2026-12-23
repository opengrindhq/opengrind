// Ported in part: the pieces the shell, Home, Explore, Companies, the Feed, a question's page and Settings use (the switch, text links, the menu picker and the
// secret field among them), and SignalLabel. Missing: SystemSettings.
using System.Numerics;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI.Text;

namespace OpenGrind.App;

// The pieces every screen shares. Sizes are the design's points. Controls are drawn here rather than
// taken from WinUI's: stock controls were half of what made the Mac's first two builds read as "old", and they would on Windows too.

/// Text and icons made the way every view makes them: SwiftUI's `Text(...).font(.ui(size, weight)).foregroundStyle(...)` in one call.
public static class Ui
{
    public static TextBlock Text(string text, double size, Brush color, FontWeight? weight = null, bool mono = false)
    {
        var block = new TextBlock { Text = text, Foreground = color, TextLineBounds = TextLineBounds.Full };
        if (mono) Font.Mono(block, size, weight); else Font.Ui(block, size, weight);
        return block;
    }

    /// `Image(systemName:)` at a point size: the SF Symbol's Segoe Fluent glyph (`Symbols`).
    public static TextBlock Image(string systemName, double size, Brush color)
    {
        var glyph = new TextBlock
        {
            Text = Symbols.Glyph(systemName),
            FontFamily = Symbols.Family(systemName),
            FontSize = Symbols.Size(size, systemName),
            Foreground = color,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            IsTextScaleFactorEnabled = false,
        };
        if (Symbols.Lift(systemName) is > 0 and var lift) glyph.RenderTransform = new Microsoft.UI.Xaml.Media.TranslateTransform { Y = -lift * glyph.FontSize };
        if (Symbols.Mirrored(systemName))
        {
            glyph.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
            glyph.RenderTransform = new Microsoft.UI.Xaml.Media.ScaleTransform { ScaleX = -1 };
        }
        return glyph;
    }

    public static StackPanel Row(double spacing, params UIElement[] children)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = spacing };
        foreach (var child in children) row.Children.Add(child);
        return row;
    }

    public static StackPanel Column(double spacing, params UIElement[] children)
    {
        var column = new StackPanel { Orientation = Orientation.Vertical, Spacing = spacing };
        foreach (var child in children) column.Children.Add(child);
        return column;
    }

    /// A small waiting ring, as SwiftUI's `ProgressView().controlSize(.mini)`: a whole faint circle with an accent arc turning on it, centred on the line
    /// it sits in. Drawn here rather than WinUI's ring, which below its own minimum draws a clipped arc off its box, and which a picture of the window
    /// catches part-way through its animation.
    public static FrameworkElement Spinner(double size = 16, double thickness = 2)
    {
        var radius = (size - thickness) / 2;
        var arc = new Microsoft.UI.Xaml.Shapes.Path
        {
            Stroke = Palette.AccentColor, StrokeThickness = thickness, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            Data = new PathGeometry
            {
                Figures =
                {
                    new PathFigure
                    {
                        StartPoint = new Point(size / 2, thickness / 2), IsClosed = false,
                        Segments = { new ArcSegment { Point = new Point(size - thickness / 2, size / 2), Size = new Size(radius, radius), SweepDirection = SweepDirection.Clockwise } },
                    },
                },
            },
        };
        var turn = new RotateTransform();
        var ring = new Grid
        {
            Width = size, Height = size, VerticalAlignment = VerticalAlignment.Center, RenderTransformOrigin = new Point(0.5, 0.5), RenderTransform = turn,
        };
        ring.Children.Add(new Ellipse { Stroke = Palette.Line2, StrokeThickness = thickness });
        ring.Children.Add(arc);
        var spin = new Microsoft.UI.Xaml.Media.Animation.DoubleAnimation
        {
            From = 0, To = 360, Duration = new Duration(TimeSpan.FromSeconds(0.9)), RepeatBehavior = Microsoft.UI.Xaml.Media.Animation.RepeatBehavior.Forever,
        };
        var story = new Microsoft.UI.Xaml.Media.Animation.Storyboard();
        Microsoft.UI.Xaml.Media.Animation.Storyboard.SetTarget(spin, turn);
        Microsoft.UI.Xaml.Media.Animation.Storyboard.SetTargetProperty(spin, "Angle");
        story.Children.Add(spin);
        ring.Loaded += (_, _) => story.Begin();
        ring.Unloaded += (_, _) => story.Stop();
        return ring;
    }

    /// The tooltip, as SwiftUI's `.help`.
    public static T Help<T>(this T element, string help) where T : DependencyObject
    {
        ToolTipService.SetToolTip(element, help);
        return element;
    }
}

/// `Image(systemName:)` for XAML: `<og:SystemImage SystemName="house" Size="14" />`.
public sealed partial class SystemImage : UserControl
{
    private readonly TextBlock glyph = new() { FontFamily = Typefaces.Icons, IsTextScaleFactorEnabled = false, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

    public SystemImage()
    {
        Content = glyph;
        IsTabStop = false;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }

    public string SystemName
    {
        get => (string)GetValue(SystemNameProperty);
        set => SetValue(SystemNameProperty, value);
    }

    public static readonly DependencyProperty SystemNameProperty = DependencyProperty.Register(nameof(SystemName), typeof(string), typeof(SystemImage),
        new PropertyMetadata("", (d, e) =>
        {
            var glyph = ((SystemImage)d).glyph;
            glyph.Text = Symbols.Glyph((string)e.NewValue);
            glyph.FontFamily = Symbols.Family((string)e.NewValue);
        }));

    public double Size
    {
        get => (double)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(nameof(Size), typeof(double), typeof(SystemImage),
        new PropertyMetadata(14.0, (d, e) => ((SystemImage)d).glyph.FontSize = Symbols.Size((double)e.NewValue)));
}

/// A keyboard shortcut as a keycap beside the action it triggers ("Ctrl+K"): the shortcut is learnt where the action is.
public sealed partial class KeyHint : UserControl
{
    public enum StyleKind { Cap, OnAccent, Plain }

    public KeyHint(string keys, StyleKind style = StyleKind.Cap, Brush? color = null)
    {
        var text = Ui.Text(keys, 10.5, color ?? (style == StyleKind.OnAccent ? Palette.Faded(Palette.OnAccent, 0.9) : Palette.Label3), FontWeights.Medium, mono: true);
        text.VerticalAlignment = VerticalAlignment.Center;
        if (style == StyleKind.Plain)
        {
            Content = text;
        }
        else
        {
            var cap = new Border
            {
                Height = 18,
                Padding = new Thickness(5, 0, 5, 0),
                CornerRadius = new CornerRadius(5),
                Child = text,
            };
            if (style == StyleKind.Cap)
            {
                cap.Background = Palette.Raised2;
                cap.BorderBrush = Palette.Line2;
                cap.BorderThickness = new Thickness(0.5, 0.5, 0.5, 1);
            }
            else
            {
                cap.Background = Palette.Faded(Palette.OnAccent, 0.16);
            }
            Content = cap;
        }
        IsTabStop = false;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }

    /// The Mac's keys in Windows' words: ⌘ is Ctrl, ⌥ is Alt, ⇧ is Shift, ↩ is Enter.
    /// Windows names the modifiers Ctrl, Alt, Shift in that order, whatever order the Mac's glyphs come in (⇧⌘D is Ctrl+Shift+D).
    public static string Windows(string mac)
    {
        static int Rank(char c) => c switch { '⌘' or '⌃' => 0, '⌥' => 1, '⇧' => 2, _ => 3 };
        return string.Join("+", mac.Select((c, i) => (c, i)).OrderBy(p => Rank(p.c)).ThenBy(p => p.i).Select(p => p.c switch
        {
            '⌘' => "Ctrl",
            '⌥' => "Alt",
            '⇧' => "Shift",
            '⌃' => "Ctrl",
            '↩' => "Enter",
            _ => p.c.ToString(),
        }).Distinct());
    }
}

/// A 1 pt rule in the hairline colour.
public static class Hairline
{
    public static Rectangle Make(bool vertical = false)
    {
        var line = new Rectangle { Fill = Palette.Line };
        if (vertical) line.Width = 1; else line.Height = 1;
        return line;
    }
}

/// "RECENT", "EXAMPLE 1", "BY DIMENSION": a small tracked-out eyebrow over a group.
public sealed partial class SectionLabel : UserControl
{
    private readonly TextBlock block;

    public SectionLabel(string text, Brush? color = null)
    {
        block = Ui.Text(text.ToUpperInvariant(), 10, color ?? Palette.Label3, FontWeights.SemiBold);
        block.CharacterSpacing = Font.Tracking(0.8, 10);
        Content = block;
        IsTabStop = false;
    }

    /// The label's colour, changed in place (a heading that lights while the pointer is over it).
    public Brush Tint
    {
        set => block.Foreground = value;
    }

    /// One line, never wrapped: a row that is short drops the label instead.
    public bool SingleLine
    {
        set => block.TextWrapping = value ? TextWrapping.NoWrap : TextWrapping.Wrap;
    }
}

/// How a square icon control looks, for one that isn't a plain button (a dropdown's face).
public sealed partial class IconFace : Grid
{
    private readonly TextBlock glyph;
    private readonly Border back;
    private bool isOn, lit;

    public IconFace(string systemImage, bool isOn = false, double size = 28, double iconSize = 14)
    {
        this.isOn = isOn;
        glyph = Ui.Image(systemImage, iconSize, Palette.Label2);
        back = new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size * 0.26), Child = glyph };
        Children.Add(back);
        Paint();
    }

    /// Under the pointer.
    public bool Lit
    {
        get => lit;
        set { lit = value; Paint(); }
    }

    private void Paint()
    {
        glyph.Foreground = isOn || lit ? Palette.Label : Palette.Label2;
        back.Background = isOn ? Palette.Thumb : lit ? Palette.Fill : null;
    }
}

/// A tab in a row of plain text tabs: the chosen one in the label's colour with an accent line under it. The line is the row's own
/// (`ExploreTabs` slides it); this is the label.
public sealed partial class UnderlineTabButton : PlainButton
{
    private readonly TextBlock words;
    private bool selected, hovering;

    public UnderlineTabButton(string title, bool selected, Action action, int? count = null, double fontSize = 13, double topPadding = 11)
    {
        this.selected = selected;
        // Always as wide as its bold self, so choosing a tab doesn't shift the others.
        var widest = Ui.Text(title, fontSize, Palette.Label, FontWeights.SemiBold);
        widest.Opacity = 0;
        words = Ui.Text(title, fontSize, Palette.Label3, FontWeights.Medium);
        var stack = new Grid();
        stack.Children.Add(widest);
        stack.Children.Add(words);
        var row = Ui.Row(6, stack);
        if (count is > 0)
        {
            var number = Ui.Text(count.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), 11, Palette.Label3, FontWeights.Medium, mono: true);
            number.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(number);
        }
        row.Padding = new Thickness(0, topPadding, 0, 12);
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;
        Click += (_, _) => action();
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        AutomationProperties.SetName(this, title);
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { selected = value; Paint(); }
    }

    private void Paint()
    {
        words.Foreground = selected ? Palette.Label : hovering ? Palette.Label2 : Palette.Label3;
        words.FontWeight = Typefaces.Weight(selected ? FontWeights.SemiBold : FontWeights.Medium);
    }
}

/// The raised thumb of segments and tiles: white (light) or lifted ink (dark), a hairline and a short drop.
public static class ThumbShape
{
    public static Border Make(double radius) => new()
    {
        Background = Palette.Thumb,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(0.5),
        CornerRadius = new CornerRadius(radius),
        Child = new Border
        {
            // The light catching the top edge.
            BorderBrush = Palette.Highlight,
            BorderThickness = new Thickness(0, 1, 0, 0),
            CornerRadius = new CornerRadius(Math.Max(0, radius - 0.5)),
        },
    };
}

/// A status dot (7 pt) in a semantic colour, with a soft ring of its own tint.
public static class StatusDot
{
    public static FrameworkElement Make(SolidColorBrush color, double size = 7, bool ringed = false)
    {
        var grid = new Grid { Width = size + 6, Height = size + 6 };
        if (ringed) grid.Children.Add(new Ellipse { Width = size + 6, Height = size + 6, Fill = Palette.Faded(color, 0.18) });
        grid.Children.Add(new Ellipse { Width = size, Height = size, Fill = color });
        return grid;
    }
}

/// A plain button: the whole face is the content, and the look is drawn by the caller (SwiftUI's `.buttonStyle(.plain)`). Keyboard,
/// focus and accessibility are the system button's.
public partial class PlainButton : Button
{
    public PlainButton()
    {
        Style = (Microsoft.UI.Xaml.Style)Application.Current.Resources["PlainButtonStyle"];
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
    }

    protected override Microsoft.UI.Xaml.Automation.Peers.AutomationPeer OnCreateAutomationPeer() => new Peer(this);

    /// A button drawn from pieces has no name of its own for a screen reader: with none given, it is called by the words on it, as they are
    /// now. A glyph is a character with no letter or digit in it.
    private sealed partial class Peer(PlainButton owner) : Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(owner)
    {
        protected override string GetNameCore()
        {
            var given = base.GetNameCore();
            if (!string.IsNullOrEmpty(given)) return given;
            var words = new List<string>();
            Collect((Owner as PlainButton)?.Content as DependencyObject, words);
            return string.Join(", ", words);
        }

        private static void Collect(DependencyObject? part, List<string> words)
        {
            if (part is null or UIElement { Visibility: Visibility.Collapsed }) return;
            if (part is TextBlock { Text: var text })
            {
                if (text.Any(char.IsLetterOrDigit)) words.Add(text);
                return;
            }
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(part); i++) Collect(VisualTreeHelper.GetChild(part, i), words);
        }
    }
}

/// OpenGrind's buttons. `Primary` is the accent gradient (one per screen: Start, Run, Done); `Secondary` a raised outlined button; `Ghost`
/// text that fills on hover; `Danger` End. Hover brightens, a press sinks by 3%, disabled fades.
public sealed partial class OpenGrindButton : PlainButton
{
    public enum Kind { Primary, Secondary, Ghost, Danger }
    /// `Page` is a page's own tools: Random question, New list, Add questions.
    public enum Size { Small, Regular, Page, Medium, Large }

    /// How a secondary button stands: at rest; lit, because what it names is so (a pinned list, your goal); or held, while its card is open.
    public enum Standing { Rest, Lit, Held }

    /// The sides of a button that is one glyph.
    public const double GlyphInset = 9;

    private readonly Kind kind;
    private readonly Border face;
    private readonly Border hoverLayer;
    private readonly Border? sheen;
    private Standing standing;
    private bool hovering;

    /// `label` is the words, or a row of a glyph and words (`Ui.Row`). `inset`: from its edge to them, where that isn't the size's own.
    public OpenGrindButton(UIElement label, Kind kind = Kind.Secondary, Size size = Size.Regular, double? inset = null)
    {
        this.kind = kind;
        var radius = size switch { Size.Small => 7, Size.Regular => 8, Size.Page or Size.Medium => 9, _ => 10 };
        var side = inset ?? Inset(size);
        // A button with no rim is as wide as one with it.
        if ((kind is Kind.Primary or Kind.Ghost) && (size is Size.Page or Size.Large)) side += 1;
        var shape = new CornerRadius(radius);
        hoverLayer = new Border { CornerRadius = shape };
        var content = new Grid { Padding = new Thickness(side, 0, side, 0) };
        content.Children.Add(label);
        if (label is FrameworkElement fe) { fe.VerticalAlignment = VerticalAlignment.Center; fe.HorizontalAlignment = HorizontalAlignment.Center; }
        var layers = new Grid();
        layers.Children.Add(hoverLayer);
        face = new Border { CornerRadius = shape, Height = size switch { Size.Small => 26, Size.Regular => 30, Size.Page => 32, Size.Medium => 36, _ => 40 }, Child = layers };
        switch (kind)
        {
            case Kind.Primary:
                face.Background = Palette.AccentGradient;
                layers.Children.Add(new Border { CornerRadius = shape, BorderThickness = new Thickness(0, 1, 0, 0), BorderBrush = new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.28)) });
                Foreground = Palette.OnAccent;
                break;
            case Kind.Secondary:
                face.Background = Palette.Raised;
                face.BorderBrush = Palette.Line2;
                face.BorderThickness = new Thickness(1);
                layers.Children.Add(sheen = new Border { CornerRadius = new CornerRadius(radius - 1), BorderThickness = new Thickness(0, 1, 0, 0), BorderBrush = Palette.Highlight });
                Foreground = Palette.Label;
                break;
            case Kind.Ghost:
                Foreground = Palette.Label2;
                break;
            case Kind.Danger:
                face.Background = Palette.EndFill;
                face.BorderBrush = Palette.Faded(Palette.End, 0.22);
                face.BorderThickness = new Thickness(1);
                Foreground = Palette.End;
                break;
        }
        layers.Children.Add(content);
        Grid? glow = null;
        if (kind == Kind.Primary)
        {
            // The glow under the filled button, in the accent's ring colour (PrimarySurface's shadow on the Mac): gone while disabled.
            var host = new Grid();
            glow = new Grid { IsHitTestVisible = false };
            var glowShape = new Microsoft.UI.Xaml.Shapes.Rectangle { RadiusX = radius, RadiusY = radius, Fill = Palette.AccentColor };
            glow.Children.Add(host);
            glow.Children.Add(glowShape);
            Motion.Shadow(host, glowShape, () => Palette.WithAlpha(Palette.AccentRing.Color, 0.75), 18, 4);
            var stack = new Grid();
            stack.Children.Add(glow);
            stack.Children.Add(face);
            Content = stack;
        }
        else
        {
            Content = face;
        }
        Hover.Track(this, (hovering, pressed) => Restyle(hovering && IsEnabled, pressed));
        void Fade()
        {
            Opacity = IsEnabled ? 1 : 0.45;
            if (glow is not null) glow.Opacity = IsEnabled ? 1 : 0;
        }
        IsEnabledChanged += (_, _) => Fade();
        // Set before the button is on screen, `IsEnabled` has not told `IsEnabledChanged` yet.
        Loaded += (_, _) => Fade();
    }

    /// From the button's edge to its words.
    public static double Inset(Size size) => size switch { Size.Small => 9, Size.Regular => 12, Size.Page => 13, Size.Medium => 14, _ => 20 };

    /// A glyph and words: SwiftUI's `Label(text, systemImage:)` in a button. Both take the button's own colour.
    public static StackPanel Label(string systemImage, string text, Kind kind = Kind.Secondary, Size size = Size.Regular)
    {
        var icon = Ui.Image(systemImage, size == Size.Small ? 11 : 12, Palette.Label);
        icon.ClearValue(TextBlock.ForegroundProperty);
        return Ui.Row(size == Size.Small ? 5 : 6, icon, Words(text, kind, size));
    }

    /// The words, set in the button's face for its size: SwiftUI's `.font(.ui(fontSize, weight))` on the label.
    public static TextBlock Words(string text, Kind kind = Kind.Secondary, Size size = Size.Regular)
    {
        var block = new TextBlock { Text = text, TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1 };
        Font.Ui(block, size switch { Size.Small => 12, Size.Regular => 12.5, Size.Page or Size.Medium => 13, _ => 14 }, kind == Kind.Ghost ? FontWeights.Medium : FontWeights.SemiBold);
        return block;
    }

    public Standing Stands
    {
        get => standing;
        set
        {
            if (standing == value) return;
            standing = value;
            Restyle(hovering, false);
        }
    }

    private void Restyle(bool hovering, bool pressed)
    {
        this.hovering = hovering;
        switch (kind)
        {
            case Kind.Primary:
                hoverLayer.Background = pressed ? new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.12)) : hovering ? new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.08)) : null;
                break;
            case Kind.Secondary:
                var isLit = standing == Standing.Lit;
                face.Background = isLit ? Palette.AccentTint : hovering || standing == Standing.Held ? Palette.Raised2 : Palette.Raised;
                face.BorderBrush = isLit ? null : standing == Standing.Held ? Palette.AccentRing : Palette.Line2;
                hoverLayer.Background = isLit && hovering ? Palette.AccentTint : null;
                if (sheen is not null) sheen.Opacity = isLit ? 0 : 1;
                Foreground = isLit ? Palette.AccentText : Palette.Label;
                break;
            case Kind.Ghost:
                hoverLayer.Background = hovering || pressed ? Palette.Fill : null;
                Foreground = hovering ? Palette.Label : Palette.Label2;
                break;
            case Kind.Danger:
                hoverLayer.Background = hovering ? Palette.Faded(Palette.End, 0.08) : null;
                break;
        }
        Motion.SpringScale(this, pressed ? 0.97f : 1f);
    }
}

/// A square icon button for chrome (toggles in the top bar): quiet until hovered, filled when `isOn`.
public sealed partial class IconButton : PlainButton
{
    private readonly TextBlock glyph;
    private readonly Border back;
    private bool isOn;

    public IconButton(string systemImage, string label, Action action, string? help = null, bool isOn = false, double size = 28, double iconSize = 14)
    {
        this.isOn = isOn;
        glyph = Ui.Image(systemImage, iconSize, Palette.Label2);
        back = new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size * 0.26), Child = glyph };
        Content = back;
        Width = size;
        Height = size;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, label);
        this.Help(help ?? label);
        Hover.Track(this, (hovering, _) => Restyle(hovering && IsEnabled));
        Restyle(false);
    }

    public bool IsOn
    {
        get => isOn;
        set { isOn = value; Restyle(false); }
    }

    private void Restyle(bool lit)
    {
        glyph.Foreground = isOn || lit ? Palette.Label : Palette.Label2;
        back.Background = isOn ? Palette.Thumb : lit ? Palette.Fill : null;
    }
}

/// A room's switch between light and dark, in its top row and the solution reader's (Ctrl+Alt+L, the Mac's View → Switch Light and Dark, does
/// the same): a moon while the app is light, a sun while it is dark. The palette says when it changed, and the button is drawn again then.
public sealed partial class ThemeSwitchButton : UserControl
{
    private readonly AppModel app;
    private bool? shownDark;

    public ThemeSwitchButton(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        VerticalAlignment = VerticalAlignment.Center;
        Show();
        Loaded += (_, _) => { Palette.Changed += Show; Show(); };
        Unloaded += (_, _) => Palette.Changed -= Show;
    }

    private void Show()
    {
        var dark = Palette.IsDark;
        if (shownDark == dark) return;
        shownDark = dark;
        Content = new IconButton(dark ? "sun.max" : "moon", dark ? "Light theme" : "Dark theme", app.SwitchTheme,
            help: dark ? "Switch to the light theme (Ctrl+Alt+L)" : "Switch to the dark theme (Ctrl+Alt+L)");
    }
}

/// A list row's background: raised and outlined when selected, a faint fill on hover.
public static class RowBackground
{
    public static void Paint(Border row, bool selected, bool hovering)
    {
        row.Background = selected ? Palette.Raised : hovering ? Palette.Fill2 : null;
        row.BorderBrush = selected ? Palette.Line : null;
        row.BorderThickness = new Thickness(selected ? 1 : 0);
    }
}

/// A text field: a sunken well with a hairline, an accent ring while focused, and a prompt in the prompt colour. `well: false` is for a
/// field inside something that draws its own box (search, the reply bar).
public sealed partial class PromptedField : UserControl
{
    public TextBox Box { get; }

    public PromptedField(string title, string prompt, bool well = true)
    {
        Box = new TextBox
        {
            PlaceholderText = prompt,
            PlaceholderForeground = Palette.Prompt,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            MinHeight = 0,
            MinWidth = 0,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = Palette.Label,
            FontFamily = Typefaces.Ui(13),
            FontSize = 13,
        };
        AutomationProperties.SetName(Box, title);
        // WinUI's field draws its own fill, rim and underline in every state; here they are all clear, and the well is FieldChrome's.
        foreach (var state in new[] { "", "PointerOver", "Focused", "Disabled" })
        {
            Box.Resources[$"TextControlBackground{state}"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            Box.Resources[$"TextControlBorderBrush{state}"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            Box.Resources[$"TextControlForeground{state}"] = Palette.Label;
            Box.Resources[$"TextControlPlaceholderForeground{state}"] = Palette.Prompt;
        }
        Box.Resources["TextControlBorderThemeThicknessFocused"] = new Thickness(0);
        Box.Resources["TextControlThemePadding"] = new Thickness(0);
        Box.Resources["TextControlSelectionHighlightColor"] = Palette.AccentColor;
        // The system's own clear button (an x while the field has text) isn't in the design: where a field clears, the page draws its own.
        Box.Loaded += (_, _) =>
        {
            Box.ApplyTemplate();
            if (FindNamed(Box, "DeleteButton") is { } delete)
            {
                delete.Width = 0;
                delete.MinWidth = 0;
                delete.Opacity = 0;
                delete.IsHitTestVisible = false;
            }
        };
        Content = well ? new FieldChrome(Box) : Box;
    }

    /// A part of a control's template, by name.
    private static FrameworkElement? FindNamed(DependencyObject root, string name)
    {
        for (var i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
            if (child is FrameworkElement element && element.Name == name) return element;
            if (FindNamed(child, name) is { } found) return found;
        }
        return null;
    }
}

/// The well around a field; shared with what isn't a plain field (a search row with its icon).
public sealed partial class FieldChrome : UserControl
{
    private readonly Border well;
    private readonly Border glow;

    /// `onPage`: on a page or a raised card a field is taller, rounder and the panel's colour; in a form it is a sunken well.
    public FieldChrome(UIElement content, double height = Metrics.FieldHeight, bool onPage = false)
    {
        var shape = new CornerRadius(onPage ? 9 : 7);
        well = new Border
        {
            CornerRadius = shape,
            Background = onPage ? Palette.Panel : Palette.Sunken,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(onPage ? 11 : 9, 0, onPage ? 11 : 9, 0),
            MinHeight = height,
            Child = content,
        };
        // The accent ring's soft glow outside the rim while focused.
        glow = new Border { CornerRadius = new CornerRadius(onPage ? 11 : 9), Margin = new Thickness(-2), BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(3), Opacity = 0 };
        Motion.Ease(glow, TimeSpan.FromMilliseconds(150));
        var grid = new Grid();
        grid.Children.Add(glow);
        grid.Children.Add(well);
        Content = grid;
        IsTabStop = false;
        GotFocus += (_, _) => Focus(true);
        LostFocus += (_, _) => Focus(false);
    }

    private void Focus(bool active)
    {
        glow.Opacity = active ? 1 : 0;
        well.BorderBrush = active ? Palette.AccentColor : Palette.Line2;
    }
}

/// Easy / Medium / Hard: tinted text on a quiet capsule, never a saturated block. The one pill wherever questions are listed.
public sealed partial class DifficultyPill : UserControl
{
    public DifficultyPill(OpenGrind.Core.Difficulty difficulty) : this(difficulty switch { OpenGrind.Core.Difficulty.Easy => 1, OpenGrind.Core.Difficulty.Medium => 2, _ => 3 }) { }

    /// A System Design question's, which can also be Expert.
    public DifficultyPill(OpenGrind.Dossier.SystemDesignDifficulty difficulty) : this((int)difficulty + 1) { }

    /// A row that has Explore's level, 1 easy to 4 expert.
    public DifficultyPill(int level)
    {
        var word = ExploreText.Level(level);
        var block = Ui.Text(word, 11.5, Palette.LevelInk(level), FontWeights.SemiBold);
        block.VerticalAlignment = VerticalAlignment.Center;
        block.MaxLines = 1;
        // Never "Med…": in a tight row the title beside it gives way first.
        Content = new Border { Height = 20, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(10), Background = Palette.LevelFill(level), Child = block };
        IsTabStop = false;
        HorizontalAlignment = HorizontalAlignment.Left;
        AutomationProperties.SetName(this, $"Difficulty: {word}");
    }
}

/// Text parts with quiet middots between them that wrap between parts, never inside one: a line never ends with a dot or starts with one, and
/// a date is never cut. For a line that may be longer than its column.
public sealed partial class MiddotFlow : Panel
{
    private const double Gap = 8;

    public MiddotFlow(IReadOnlyList<string> parts, Brush? color = null, double size = 12.5)
    {
        for (var index = 0; index < parts.Count; index++)
        {
            if (index > 0)
            {
                var dot = Ui.Text("·", size, Palette.Glyph3);
                dot.Tag = "dot";
                AutomationProperties.SetAccessibilityView(dot, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
                Children.Add(dot);
            }
            Children.Add(Ui.Text(parts[index], size, color ?? Palette.Label2));
        }
        AutomationProperties.SetName(this, string.Join(", ", parts));
    }

    private record Placed(double X, double Y, Size Size, bool Hidden);

    private List<Placed> Arrange(double width, out Size total)
    {
        var placed = new List<Placed>();
        double x = 0, y = 0, line = 0, widest = 0;
        int? pendingDot = null;
        foreach (var child in Children.Cast<FrameworkElement>())
        {
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            if (child.Tag is "dot")
            {
                pendingDot = placed.Count;
                placed.Add(new Placed(0, 0, child.DesiredSize, true));
                continue;
            }
            var size = child.DesiredSize;
            if (size.Width > width)
            {
                child.Measure(new Size(width, double.PositiveInfinity));
                size = child.DesiredSize;
            }
            var dotWidth = pendingDot is { } d ? placed[d].Size.Width + Gap * 2 : 0;
            if (x > 0 && x + dotWidth + size.Width > width)
            {
                x = 0; y += line + 2; line = 0;
                pendingDot = null;
            }
            if (pendingDot is { } dot && x > 0)
            {
                placed[dot] = placed[dot] with { X = x + Gap, Y = y, Hidden = false };
                x += dotWidth;
            }
            pendingDot = null;
            placed.Add(new Placed(x, y, size, false));
            x += size.Width;
            line = Math.Max(line, size.Height);
            widest = Math.Max(widest, x);
        }
        total = new Size(Math.Min(widest, width), y + line);
        return placed;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Arrange(availableSize.Width, out var total);
        return total;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var placed = Arrange(finalSize.Width, out _);
        var children = Children.Cast<FrameworkElement>().ToList();
        for (var i = 0; i < children.Count; i++)
        {
            var item = placed[i];
            children[i].Arrange(item.Hidden ? new Rect(-10_000, 0, item.Size.Width, item.Size.Height) : new Rect(item.X, item.Y, item.Size.Width, item.Size.Height));
        }
        return finalSize;
    }
}

/// A chip that picks or jumps to one of several: a name, its count, and the choice tinted. The same pill wherever one does that.
public sealed partial class PillChip : UserControl
{
    public PillChip(string name, int? count, bool isOn)
    {
        var words = Ui.Text(name, 12, isOn ? Palette.AccentText : Palette.Label2, isOn ? FontWeights.SemiBold : FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(5, words);
        if (count is > 0)
        {
            var n = Ui.Text(count.Value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture), 10.5, isOn ? Palette.Faded(Palette.AccentText, 0.75) : Palette.Label3, mono: true);
            n.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(n);
        }
        var box = new Border { Height = 26, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(13), Child = row };
        if (isOn) box.Background = Palette.AccentTint;
        else { box.BorderBrush = Palette.Line2; box.BorderThickness = new Thickness(1); }
        Content = box;
        IsTabStop = false;
    }
}

/// A segmented choice: a sunken track with a sliding thumb. Built by hand rather than with a stock segmented control, whose look is the
/// system's, not OpenGrind's. Values are compared with `Equals`; `Make` is the typed way to build one.
public sealed partial class ChoiceTrack : UserControl
{
    private readonly List<object> options;
    private readonly Action<object> changed;
    private readonly Border thumb = ThumbShape.Make(6);
    private readonly Panel row;
    private readonly List<(object Value, PlainButton Button, TextBlock Words, bool Enabled)> segments = [];
    private readonly HashSet<object> hovered = [];
    private object selection;
    private bool placed;

    /// `fills`: the segments share the whole width in equal parts.
    public ChoiceTrack(IReadOnlyList<object> options, object selection, Action<object> changed, Func<object, string> title, Func<object, bool>? isEnabled = null, Func<object, string?>? help = null, bool compact = false, bool fills = false)
    {
        this.options = [.. options];
        row = fills ? new Grid { ColumnSpacing = 2 } : new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        this.selection = selection;
        this.changed = changed;
        thumb.Height = Metrics.FilterHeight - (fills ? 4 : 6);
        thumb.HorizontalAlignment = HorizontalAlignment.Left;
        thumb.IsHitTestVisible = false;
        foreach (var option in options)
        {
            var enabled = isEnabled?.Invoke(option) ?? true;
            var words = Ui.Text(title(option), 12.5, Palette.Label2, FontWeights.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border { Height = Metrics.FilterHeight - (fills ? 4 : 6), Padding = new Thickness(compact || fills ? 10 : 14, 0, compact || fills ? 10 : 14, 0), CornerRadius = new CornerRadius(6), Child = words };
            if (fills) words.HorizontalAlignment = HorizontalAlignment.Center;
            var button = new PlainButton { Content = face, HorizontalAlignment = fills ? HorizontalAlignment.Stretch : HorizontalAlignment.Left, IsEnabled = enabled };
            var value = option;
            button.Click += (_, _) => Select(value, notify: true);
            if (help?.Invoke(option) is { Length: > 0 } text) button.Help(text);
            AutomationProperties.SetName(button, title(option));
            Hover.Track(button, (hovering, _) => { if (hovering) hovered.Add(value); else hovered.Remove(value); Paint(); });
            segments.Add((option, button, words, enabled));
            if (row is Grid shared)
            {
                shared.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(button, segments.Count - 1);
            }
            row.Children.Add(button);
        }
        var inner = new Grid();
        inner.Children.Add(thumb);
        inner.Children.Add(row);
        // On a card, which is darker than a page's well at night, the track is a raised strip with no rim.
        Content = new Border
        {
            Padding = new Thickness(3), Background = fills ? Palette.Raised2 : Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(fills ? 0 : 1),
            CornerRadius = new CornerRadius(9), Child = inner,
        };
        IsTabStop = false;
        row.LayoutUpdated += (_, _) => PlaceThumb(animated: placed);
        Paint();
    }

    /// The typed way: `ChoiceTrack.Make(options, selection, changed, title)`.
    public static ChoiceTrack Make<T>(IReadOnlyList<T> options, T selection, Action<T> changed, Func<T, string> title, Func<T, bool>? isEnabled = null,
        Func<T, string?>? help = null, bool compact = false, bool fills = false) where T : notnull =>
        new([.. options.Cast<object>()], selection, o => changed((T)o), o => title((T)o), isEnabled is null ? null : o => isEnabled((T)o), help is null ? null : o => help((T)o), compact, fills);

    public object Selection => selection;

    /// Changes the choice from outside: no `changed`.
    public void Select(object value, bool notify = false)
    {
        if (Equals(selection, value)) return;
        selection = value;
        Paint();
        PlaceThumb(animated: true);
        if (notify) changed(value);
    }

    private void Paint()
    {
        foreach (var (value, _, words, enabled) in segments)
        {
            var on = Equals(value, selection);
            Font.Ui(words, 12.5, on ? FontWeights.SemiBold : FontWeights.Medium);
            words.Foreground = !enabled ? Palette.Faded(Palette.Label3, 0.6) : on || hovered.Contains(value) ? Palette.Label : Palette.Label2;
        }
    }

    private void PlaceThumb(bool animated)
    {
        var index = options.FindIndex(o => Equals(o, selection));
        if (index < 0 || segments[index].Button.ActualWidth <= 0) return;
        var button = segments[index].Button;
        var x = button.TransformToVisual(row).TransformPoint(new Point(0, 0)).X;
        if (double.IsNaN(thumb.Width) || Math.Abs(thumb.Width - button.ActualWidth) > 0.5) thumb.Width = button.ActualWidth;
        var offset = new System.Numerics.Vector3((float)x, 0, 0);
        if (animated && placed) Motion.SpringTranslate(thumb, offset, 0.3, 0.12); else Motion.Place(thumb, offset);
        placed = true;
    }
}

/// Delete…, on a page where it sits among quieter buttons. It asks first, so the action is whatever brings up that question.
public sealed partial class DeleteButton : UserControl
{
    public DeleteButton(Action action)
    {
        var icon = Ui.Image("trash", 10.5, Palette.End);
        icon.FontWeight = FontWeights.SemiBold;
        icon.ClearValue(TextBlock.ForegroundProperty);
        var button = new OpenGrindButton(Ui.Row(6, icon, OpenGrindButton.Words("Delete…", OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Small)), OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        Content = button;
        IsTabStop = false;
    }
}

/// The secondary button's surface on a shape that isn't a button's: a raised fill, a hairline and a top highlight.
public static class SecondarySurface
{
    public static Border Make(double radius) => new()
    {
        CornerRadius = new CornerRadius(radius),
        Background = Palette.Raised,
        BorderBrush = Palette.Line2,
        BorderThickness = new Thickness(1),
        Child = new Border { CornerRadius = new CornerRadius(Math.Max(0, radius - 1)), BorderBrush = Palette.Highlight, BorderThickness = new Thickness(0, 1, 0, 0) },
    };
}
/// A chip: filter toggles, company names, menus. Outlined; filled and full-contrast when on.
public sealed partial class Chip : UserControl
{
    private readonly Border face;
    private readonly TextBlock text;
    private bool selected, hovering;

    public Chip(string label, bool selected = false, double height = 26)
    {
        this.selected = selected;
        text = Ui.Text(label, 12, Palette.Label2, FontWeights.Medium);
        text.MaxLines = 1;
        text.VerticalAlignment = VerticalAlignment.Center;
        face = new Border
        {
            Height = height, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(7), BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = text,
        };
        Content = face;
        IsTabStop = false;
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { selected = value; Paint(); }
    }

    private void Paint()
    {
        text.Foreground = selected ? Palette.Label : Palette.Label2;
        face.Background = selected ? Palette.Raised2 : hovering ? Palette.Raised : null;
    }
}

/// Words in a line that do something, in the accent colour (SwiftUI's `TextLinkStyle`): a link inside a sentence of a form.
public sealed partial class TextLink : PlainButton
{
    private readonly TextBlock words;

    /// `regular` for a plain button in the accent at the regular weight, where the Mac sets one instead of `TextLinkStyle`.
    public TextLink(string text, Action action, double size = 12, bool regular = false)
    {
        words = Ui.Text(text, size, Palette.AccentText, regular ? FontWeights.Normal : FontWeights.Medium);
        words.TextWrapping = TextWrapping.NoWrap;
        Content = words;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        HorizontalContentAlignment = HorizontalAlignment.Left;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, text);
        Hover.Track(this, (hovering, pressed) => words.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
    }
}

/// The switch: an accent-to-cyan track when on, a knob that slides with a spring: `OnAccent` on the track (white, but dark on Graphite's light
/// dark-mode track), white on the off track. 34 × 20.
public sealed partial class OpenGrindSwitch : UserControl
{
    private readonly Border track = new() { Width = 34, Height = 20, CornerRadius = new CornerRadius(10) };
    private readonly Border knob = new() { Width = 16, Height = 16, CornerRadius = new CornerRadius(8), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 0, 0) };
    private readonly PlainButton button = new();
    private readonly Action<bool> changed;
    private bool isOn;

    public OpenGrindSwitch(bool isOn, Action<bool> changed, string label)
    {
        this.isOn = isOn;
        this.changed = changed;
        var grid = new Grid { Width = 34, Height = 20 };
        grid.Children.Add(track);
        grid.Children.Add(knob);
        button.Content = grid;
        button.Width = 34;
        button.Height = 20;
        button.HorizontalAlignment = HorizontalAlignment.Right;
        button.VerticalAlignment = VerticalAlignment.Center;
        button.Click += (_, _) => Flip();
        AutomationProperties.SetName(button, label);
        Content = button;
        IsTabStop = false;
        IsEnabledChanged += (_, _) => Opacity = IsEnabled ? 1 : 0.45;
        Paint(animated: false);
    }

    public bool IsOn
    {
        get => isOn;
        set { if (isOn == value) return; isOn = value; Paint(animated: true); }
    }

    /// The row around a switch flips it too, as a checkbox's title does.
    public void Flip()
    {
        if (!IsEnabled) return;
        isOn = !isOn;
        Paint(animated: true);
        changed(isOn);
    }

    private void Paint(bool animated)
    {
        track.Background = isOn ? Palette.BrandGradient : Palette.FillStrong;
        track.BorderBrush = isOn ? null : Palette.Line;
        track.BorderThickness = new Thickness(isOn ? 0 : 1);
        knob.Background = isOn ? Palette.OnAccent : new SolidColorBrush(Microsoft.UI.Colors.White);
        var offset = new Vector3(isOn ? 14f : 0f, 0, 0);
        if (animated) Motion.SpringTranslate(knob, offset, 0.25, 0.25); else Motion.Place(knob, offset);
    }
}

/// A choice of one value from a list, as OpenGrind's `Dropdown`: the value and a chevron on a raised button, the options in a list under it.
public static class MenuPicker
{
    public static Dropdown Make<T>(string title, T selection, IReadOnlyList<T> options, Func<T, string> name, Action<T> onChoose) where T : notnull =>
        new(title, [.. options.Select(o => new DropdownItem(o, name(o)))], selection, id => onChoose((T)id!), placeholder: name(selection));
}

/// "PocketTTS ⌄" on a raised, outlined button: the face of every dropdown, for a place that shows one without its list.
public sealed partial class DropdownLabel : UserControl
{
    public DropdownLabel(string text, double height = 28)
    {
        var words = Ui.Text(text, 12.5, Palette.Label, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.up.chevron.down", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.SemiBold;
        Content = new Border
        {
            Height = height, Padding = new Thickness(10, 0, 8, 0), CornerRadius = new CornerRadius(7), Background = Palette.Raised, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = Ui.Row(8, words, chevron),
        };
        IsTabStop = false;
    }
}

/// `PromptedField(secure: true)`: the same well and ring around a password box, for a key. Nothing shows the text, and it can't be revealed.
public sealed partial class SecretField : UserControl
{
    public PasswordBox Box { get; }
    public event Action? Submitted;

    public SecretField(string title, string prompt, bool well = true)
    {
        Box = new PasswordBox
        {
            PlaceholderText = prompt,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            MinHeight = 0,
            MinWidth = 0,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = Palette.Label,
            FontFamily = Typefaces.Ui(13),
            FontSize = 13,
            Height = 20,
            VerticalContentAlignment = VerticalAlignment.Center,
            PasswordRevealMode = PasswordRevealMode.Hidden,
        };
        AutomationProperties.SetName(Box, title);
        foreach (var state in new[] { "", "PointerOver", "Focused", "Disabled" })
        {
            Box.Resources[$"TextControlBackground{state}"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            Box.Resources[$"TextControlBorderBrush{state}"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            Box.Resources[$"TextControlForeground{state}"] = Palette.Label;
            Box.Resources[$"TextControlPlaceholderForeground{state}"] = Palette.Prompt;
        }
        Box.Resources["TextControlBorderThemeThicknessFocused"] = new Thickness(0);
        Box.Resources["TextControlThemePadding"] = new Thickness(0);
        Box.Resources["TextControlSelectionHighlightColor"] = Palette.AccentColor;
        Box.KeyDown += (_, e) =>
        {
            if (e.Key != Windows.System.VirtualKey.Enter) return;
            e.Handled = true;
            Submitted?.Invoke();
        };
        Content = well ? new FieldChrome(Box) : Box;
        IsTabStop = false;
    }

    public string Text
    {
        get => Box.Password;
        set => Box.Password = value;
    }
}

/// A hire signal's name in its colour, as a History row or a solution's score shows it.
public sealed partial class SignalLabel : UserControl
{
    public SignalLabel(OpenGrind.Core.Report.HireSignal signal, double size = 13, FontWeight? weight = null)
    {
        var words = Ui.Text(Name(signal), size, Colour(signal), weight ?? FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        Content = words;
        IsTabStop = false;
    }

    /// `HireSignal.displayName`.
    private static string Name(OpenGrind.Core.Report.HireSignal signal) => signal switch
    {
        OpenGrind.Core.Report.HireSignal.StrongNoHire => "Strong no hire",
        OpenGrind.Core.Report.HireSignal.NoHire => "No hire",
        OpenGrind.Core.Report.HireSignal.LeanNoHire => "Lean no hire",
        OpenGrind.Core.Report.HireSignal.LeanHire => "Lean hire",
        OpenGrind.Core.Report.HireSignal.Hire => "Hire",
        _ => "Strong hire",
    };

    /// Green for hire, neutral for lean hire, red below (`Palette.signal`).
    public static SolidColorBrush Colour(OpenGrind.Core.Report.HireSignal signal) => signal switch
    {
        OpenGrind.Core.Report.HireSignal.StrongHire or OpenGrind.Core.Report.HireSignal.Hire => Palette.Positive,
        OpenGrind.Core.Report.HireSignal.LeanHire => Palette.Label2,
        _ => Palette.Negative,
    };
}

public static class HireSignalScale
{
    extension(OpenGrind.Core.Report.HireSignal)
    {
        /// The five steps the report's scale line names, best last.
        public static List<OpenGrind.Core.Report.HireSignal> Scale =>
            [OpenGrind.Core.Report.HireSignal.NoHire, OpenGrind.Core.Report.HireSignal.LeanNoHire, OpenGrind.Core.Report.HireSignal.LeanHire,
             OpenGrind.Core.Report.HireSignal.Hire, OpenGrind.Core.Report.HireSignal.StrongHire];
    }
}
