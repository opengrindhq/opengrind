using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using ShapePath = Avalonia.Controls.Shapes.Path;

namespace OpenGrind.App;

/// Text and icon factories matching the Signal design system across macOS, Windows, and Linux.
public static class Ui
{
    public static TextBlock Text(string text, double size, IBrush color, FontWeight? weight = null, bool mono = false)
    {
        var block = new TextBlock { Text = text, Foreground = color };
        if (mono) Font.Mono(block, size, weight); else Font.Ui(block, size, weight);
        return block;
    }

    public static TextBlock Image(string systemName, double size, IBrush color)
    {
        var glyph = new TextBlock
        {
            Text = Symbols.Glyph(systemName),
            FontFamily = Symbols.Family(systemName),
            FontSize = Symbols.Size(size, systemName),
            Foreground = color,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        if (Symbols.Mirrored(systemName))
        {
            glyph.RenderTransformOrigin = RelativePoint.Center;
            glyph.RenderTransform = new ScaleTransform(-1, 1);
        }
        return glyph;
    }

    public static StackPanel Row(double spacing, params Control[] children)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = spacing };
        foreach (var child in children) row.Children.Add(child);
        return row;
    }

    public static StackPanel Column(double spacing, params Control[] children)
    {
        var column = new StackPanel { Orientation = Orientation.Vertical, Spacing = spacing };
        foreach (var child in children) column.Children.Add(child);
        return column;
    }

    public static Control Spinner(double size = 16, double thickness = 2)
    {
        var radius = (size - thickness) / 2;
        var figure = new PathFigure
        {
            StartPoint = new Point(size / 2, thickness / 2),
            IsClosed = false,
            Segments =
            [
                new ArcSegment
                {
                    Point = new Point(size - thickness / 2, size / 2),
                    Size = new Size(radius, radius),
                    SweepDirection = SweepDirection.Clockwise,
                },
            ],
        };
        var arc = new ShapePath
        {
            Stroke = Palette.AccentColor,
            StrokeThickness = thickness,
            StrokeLineCap = PenLineCap.Round,
            Data = new PathGeometry { Figures = [figure] },
        };
        var turn = new RotateTransform();
        var ring = new Grid
        {
            Width = size,
            Height = size,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransformOrigin = RelativePoint.Center,
            RenderTransform = turn,
            Children =
            {
                new Ellipse { Width = size, Height = size, Stroke = Palette.Line2, StrokeThickness = thickness },
                arc,
            },
        };
        DispatcherTimer? timer = null;
        var started = DateTime.UtcNow;
        ring.AttachedToVisualTree += (_, _) =>
        {
            if (!Motion.Enabled) return;
            started = DateTime.UtcNow;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (_, _) => turn.Angle = ((DateTime.UtcNow - started).TotalSeconds / 0.9 * 360.0) % 360.0;
            timer.Start();
        };
        ring.DetachedFromVisualTree += (_, _) =>
        {
            timer?.Stop();
            timer = null;
        };
        return ring;
    }

    public static T Help<T>(this T element, string help) where T : Control
    {
        ToolTip.SetTip(element, help);
        return element;
    }
}

/// Declarative SF-Symbol glyph control.
public sealed class SystemImage : UserControl
{
    private readonly TextBlock glyph = new()
    {
        FontFamily = Typefaces.Icons,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
    };

    public static readonly StyledProperty<string> SystemNameProperty =
        AvaloniaProperty.Register<SystemImage, string>(nameof(SystemName), "");

    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<SystemImage, double>(nameof(Size), 14.0);

    public SystemImage()
    {
        Content = glyph;
        Focusable = false;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    public string SystemName { get => GetValue(SystemNameProperty); set => SetValue(SystemNameProperty, value); }
    public double Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SystemNameProperty || change.Property == SizeProperty)
        {
            var name = SystemName ?? "";
            glyph.Text = Symbols.Glyph(name);
            glyph.FontFamily = Symbols.Family(name);
            glyph.FontSize = Symbols.Size(Size, name);
        }
        else if (change.Property == ForegroundProperty)
        {
            glyph.Foreground = Foreground;
        }
    }
}

/// Keyboard shortcut keycap ("Ctrl+K", "Ctrl+Shift+D").
public sealed class KeyHint : UserControl
{
    public enum StyleKind { Cap, OnAccent, Plain }

    public KeyHint(string keys, StyleKind style = StyleKind.Cap, IBrush? color = null)
    {
        var text = Ui.Text(keys, 10.5, color ?? (style == StyleKind.OnAccent ? Palette.Faded(Palette.OnAccent, 0.9) : Palette.Label3), FontWeight.Medium, mono: true);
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
        Focusable = false;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    /// Translates macOS shortcut glyphs (`⌘`, `⌥`, `⇧`, `⌃`, `↩`) into Linux/Windows labels (`Ctrl+Alt+Shift+...`).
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

public static class Hairline
{
    public static Rectangle Make(bool vertical = false)
    {
        var line = new Rectangle { Fill = Palette.Line };
        if (vertical) line.Width = 1; else line.Height = 1;
        return line;
    }
}

public sealed class SectionLabel : UserControl
{
    private readonly TextBlock block;

    public SectionLabel(string text, IBrush? color = null)
    {
        block = Ui.Text(text.ToUpperInvariant(), 10, color ?? Palette.Label3, FontWeight.SemiBold);
        block.LetterSpacing = Font.Tracking(0.8, 10);
        Content = block;
        Focusable = false;
    }

    public IBrush Tint { set => block.Foreground = value; }

    public bool SingleLine { set => block.TextWrapping = value ? TextWrapping.NoWrap : TextWrapping.Wrap; }
}

public sealed class IconFace : Grid
{
    private readonly TextBlock glyph;
    private readonly Border back;
    private readonly bool isOn;
    private bool lit;

    public IconFace(string systemImage, bool isOn = false, double size = 28, double iconSize = 14)
    {
        this.isOn = isOn;
        glyph = Ui.Image(systemImage, iconSize, Palette.Label2);
        back = new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size * 0.26), Child = glyph };
        Children.Add(back);
        Paint();
    }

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

/// Unstyled button (`PlainButton`) where the caller draws the Signal chrome while Avalonia handles keyboard, focus, and accessibility.
public class PlainButton : Button
{
    private static readonly FuncControlTemplate<PlainButton> plainTemplate = new((btn, _) =>
        new ContentPresenter
        {
            Name = "PART_ContentPresenter",
            [!ContentPresenter.BackgroundProperty] = btn[!BackgroundProperty],
            [!ContentPresenter.PaddingProperty] = btn[!PaddingProperty],
            [!ContentPresenter.ContentProperty] = btn[!ContentProperty],
            [!ContentPresenter.ContentTemplateProperty] = btn[!ContentTemplateProperty],
            [!ContentPresenter.HorizontalContentAlignmentProperty] = btn[!HorizontalContentAlignmentProperty],
            [!ContentPresenter.VerticalContentAlignmentProperty] = btn[!VerticalContentAlignmentProperty],
        });

    public PlainButton()
    {
        Template = plainTemplate;
        Background = Brushes.Transparent;
        BorderThickness = new Thickness(0);
        Padding = new Thickness(0);
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        Cursor = new Cursor(StandardCursorType.Hand);
    }
}

public sealed class UnderlineTabButton : PlainButton
{
    private readonly TextBlock words;
    private bool selected, hovering;

    public UnderlineTabButton(string title, bool selected, Action action, int? count = null, double fontSize = 13, double topPadding = 11)
    {
        this.selected = selected;
        var widest = Ui.Text(title, fontSize, Palette.Label, FontWeight.SemiBold);
        widest.Opacity = 0;
        words = Ui.Text(title, fontSize, Palette.Label3, FontWeight.Medium);
        var stack = new Grid { Children = { widest, words } };
        var row = Ui.Row(6, stack);
        if (count is > 0)
        {
            var number = Ui.Text(count.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), 11, Palette.Label3, FontWeight.Medium, mono: true);
            number.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(number);
        }
        Content = new Border { Padding = new Thickness(0, topPadding, 0, 12), Child = row };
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
        words.FontWeight = Typefaces.Weight(selected ? FontWeight.SemiBold : FontWeight.Medium);
    }
}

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
            BorderBrush = Palette.Highlight,
            BorderThickness = new Thickness(0, 1, 0, 0),
            CornerRadius = new CornerRadius(Math.Max(0, radius - 0.5)),
        },
    };
}

public static class StatusDot
{
    public static Control Make(SolidColorBrush color, double size = 7, bool ringed = false)
    {
        var grid = new Grid { Width = size + 6, Height = size + 6 };
        if (ringed) grid.Children.Add(new Ellipse { Width = size + 6, Height = size + 6, Fill = Palette.Faded(color, 0.18) });
        grid.Children.Add(new Ellipse { Width = size, Height = size, Fill = color });
        return grid;
    }
}

public sealed class OpenGrindButton : PlainButton
{
    public enum Kind { Primary, Secondary, Ghost, Danger }
    public enum Size { Small, Regular, Medium, Large }

    private readonly Kind kind;
    private readonly Border face;
    private readonly Border hoverLayer;

    public OpenGrindButton(Control label, Kind kind = Kind.Secondary, Size size = Size.Regular)
    {
        this.kind = kind;
        var radius = size switch { Size.Small => 7, Size.Regular => 8, Size.Medium => 9, _ => 10 };
        var inset = Inset(size);
        var shape = new CornerRadius(radius);
        hoverLayer = new Border { CornerRadius = shape };
        label.VerticalAlignment = VerticalAlignment.Center;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        var content = new Border { Padding = new Thickness(inset, 0, inset, 0), Child = label };
        var layers = new Grid { Children = { hoverLayer } };
        face = new Border
        {
            CornerRadius = shape,
            Height = size switch { Size.Small => 26, Size.Regular => 30, Size.Medium => 36, _ => 40 },
            Child = layers,
        };
        switch (kind)
        {
            case Kind.Primary:
                face.Background = Palette.AccentGradient;
                face.BoxShadow = new BoxShadows(new BoxShadow { Blur = 14, OffsetY = 3, Color = Palette.WithAlpha(Palette.AccentRing.Color, 0.75) });
                layers.Children.Add(new Border
                {
                    CornerRadius = shape,
                    BorderThickness = new Thickness(0, 1, 0, 0),
                    BorderBrush = new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.28)),
                });
                Foreground = Palette.OnAccent;
                break;
            case Kind.Secondary:
                face.Background = Palette.Raised;
                face.BorderBrush = Palette.Line2;
                face.BorderThickness = new Thickness(1);
                layers.Children.Add(new Border
                {
                    CornerRadius = new CornerRadius(radius - 1),
                    BorderThickness = new Thickness(0, 1, 0, 0),
                    BorderBrush = Palette.Highlight,
                });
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
        Content = face;

        Hover.Track(this, (hovering, pressed) => Restyle(hovering && IsEnabled, pressed));
        void UpdateShadow()
        {
            if (kind == Kind.Primary)
                face.BoxShadow = IsEnabled
                    ? new BoxShadows(new BoxShadow { Blur = 14, OffsetY = 3, Color = Palette.WithAlpha(Palette.AccentRing.Color, 0.75) })
                    : default;
        }
        void Fade()
        {
            Opacity = IsEnabled ? 1 : 0.45;
            UpdateShadow();
        }
        PropertyChanged += (_, e) => { if (e.Property == IsEnabledProperty) Fade(); };
        AttachedToVisualTree += (_, _) =>
        {
            Palette.Changed += UpdateShadow;
            Fade();
        };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= UpdateShadow;
    }

    public static double Inset(Size size) => size switch { Size.Small => 9, Size.Regular => 12, Size.Medium => 14, _ => 18 };

    public static StackPanel Label(string systemImage, string text, Kind kind = Kind.Secondary, Size size = Size.Regular)
    {
        var icon = Ui.Image(systemImage, size == Size.Small ? 11 : 12, Palette.Label);
        icon.ClearValue(TextBlock.ForegroundProperty);
        return Ui.Row(size == Size.Small ? 5 : 6, icon, Words(text, kind, size));
    }

    public static TextBlock Words(string text, Kind kind = Kind.Secondary, Size size = Size.Regular)
    {
        var block = new TextBlock { Text = text, TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1 };
        Font.Ui(block, size switch { Size.Small => 12, Size.Regular => 12.5, Size.Medium => 13, _ => 14 }, kind == Kind.Ghost ? FontWeight.Medium : FontWeight.SemiBold);
        return block;
    }

    public static IBrush InkFor(Kind kind) => kind switch
    {
        Kind.Primary => Palette.OnAccent,
        Kind.Secondary => Palette.Label,
        Kind.Ghost => Palette.Label2,
        _ => Palette.End,
    };

    private void Restyle(bool hovering, bool pressed)
    {
        switch (kind)
        {
            case Kind.Primary:
                hoverLayer.Background = pressed ? new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.12)) : hovering ? new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.08)) : null;
                break;
            case Kind.Secondary:
                face.Background = hovering ? Palette.Raised2 : Palette.Raised;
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

public sealed class IconButton : PlainButton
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

public static class RowBackground
{
    public static void Paint(Border row, bool selected, bool hovering)
    {
        row.Background = selected ? Palette.Raised : hovering ? Palette.Fill2 : null;
        row.BorderBrush = selected ? Palette.Line : null;
        row.BorderThickness = new Thickness(selected ? 1 : 0);
    }
}

internal static class BorderlessTextBox
{
    public static void Style(TextBox box)
    {
        box.Background = Brushes.Transparent;
        box.BorderBrush = Brushes.Transparent;
        box.BorderThickness = new Thickness(0);
        box.Padding = new Thickness(0);
        box.MinHeight = 0;
        box.MinWidth = 0;
        box.VerticalAlignment = VerticalAlignment.Center;
        box.VerticalContentAlignment = VerticalAlignment.Center;
        box.Foreground = Palette.Label;
        box.CaretBrush = Palette.AccentColor;
        box.SelectionBrush = Palette.AccentTint;
        box.FontFamily = Typefaces.Ui(13);
        box.FontSize = 13;

        var baseStyle = new Style(x => x.OfType<TextBox>().Template().Name("PART_BorderElement"));
        baseStyle.Setters.Add(new Setter(Border.BackgroundProperty, Brushes.Transparent));
        baseStyle.Setters.Add(new Setter(Border.BorderThicknessProperty, new Thickness(0)));
        box.Styles.Add(baseStyle);

        foreach (var pseudo in new[] { ":pointerover", ":focus", ":disabled" })
        {
            var style = new Style(x => x.OfType<TextBox>().Class(pseudo).Template().Name("PART_BorderElement"));
            style.Setters.Add(new Setter(Border.BackgroundProperty, Brushes.Transparent));
            style.Setters.Add(new Setter(Border.BorderThicknessProperty, new Thickness(0)));
            box.Styles.Add(style);
        }
    }
}

public sealed class PromptedField : UserControl
{
    public TextBox Box { get; }

    public PromptedField(string title, string prompt, bool well = true)
    {
        Box = new TextBox { Watermark = prompt };
        BorderlessTextBox.Style(Box);
        AutomationProperties.SetName(Box, title);
        Content = well ? new FieldChrome(Box) : Box;
        Focusable = false;
    }
}

public sealed class FieldChrome : UserControl
{
    private readonly Border well;
    private readonly Border glow;

    public FieldChrome(Control content, double height = Metrics.FieldHeight)
    {
        var shape = new CornerRadius(7);
        well = new Border
        {
            CornerRadius = shape,
            Background = Palette.Sunken,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(9, 0, 9, 0),
            MinHeight = height,
            Child = content,
        };
        glow = new Border
        {
            CornerRadius = new CornerRadius(9),
            Margin = new Thickness(-2),
            BorderBrush = Palette.AccentRing,
            BorderThickness = new Thickness(3),
            Opacity = 0,
            IsHitTestVisible = false,
        };
        Motion.Ease(glow, TimeSpan.FromMilliseconds(150));
        Content = new Grid { Children = { glow, well } };
        Focusable = false;
        GotFocus += (_, _) => SetFocused(true);
        LostFocus += (_, _) => SetFocused(false);
    }

    private void SetFocused(bool active)
    {
        glow.Opacity = active ? 1 : 0;
        well.BorderBrush = active ? Palette.AccentColor : Palette.Line2;
    }
}

public sealed class DifficultyPill : UserControl
{
    public DifficultyPill(OpenGrind.Core.Difficulty difficulty) : this(difficulty switch { OpenGrind.Core.Difficulty.Easy => 1, OpenGrind.Core.Difficulty.Medium => 2, _ => 3 }) { }
    public DifficultyPill(OpenGrind.Dossier.SystemDesignDifficulty difficulty) : this((int)difficulty + 1) { }

    public DifficultyPill(int level)
    {
        var word = level switch { 1 => "Easy", 2 => "Medium", 3 => "Hard", _ => "Expert" };
        var block = Ui.Text(word, 11.5, Palette.LevelInk(level), FontWeight.SemiBold);
        block.VerticalAlignment = VerticalAlignment.Center;
        block.MaxLines = 1;
        Content = new Border
        {
            Height = 20,
            Padding = new Thickness(8, 0, 8, 0),
            CornerRadius = new CornerRadius(10),
            Background = Palette.LevelFill(level),
            Child = block,
        };
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Left;
        AutomationProperties.SetName(this, $"Difficulty: {word}");
    }
}

public sealed class MiddotFlow : Panel
{
    private const double Gap = 8;

    public MiddotFlow(IReadOnlyList<string> parts, IBrush? color = null, double size = 12.5)
    {
        for (var index = 0; index < parts.Count; index++)
        {
            if (index > 0)
            {
                var dot = Ui.Text("·", size, Palette.Glyph3);
                dot.Tag = "dot";
                AutomationProperties.SetAccessibilityView(dot, AccessibilityView.Raw);
                Children.Add(dot);
            }
            Children.Add(Ui.Text(parts[index], size, color ?? Palette.Label2));
        }
        AutomationProperties.SetName(this, string.Join(", ", parts));
    }

    private record Placed(double X, double Y, Size Size, bool Hidden);

    private List<Placed> LayoutItems(double width, out Size total)
    {
        var placed = new List<Placed>();
        double x = 0, y = 0, line = 0, widest = 0;
        int? pendingDot = null;
        foreach (var child in Children)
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
        LayoutItems(availableSize.Width, out var total);
        return total;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var placed = LayoutItems(finalSize.Width, out _);
        for (var i = 0; i < Children.Count; i++)
        {
            var item = placed[i];
            Children[i].Arrange(item.Hidden ? new Rect(-10_000, 0, item.Size.Width, item.Size.Height) : new Rect(item.X, item.Y, item.Size.Width, item.Size.Height));
        }
        return finalSize;
    }
}

public sealed class PillChip : UserControl
{
    public PillChip(string name, int? count, bool isOn)
    {
        var words = Ui.Text(name, 12, isOn ? Palette.AccentText : Palette.Label2, isOn ? FontWeight.SemiBold : FontWeight.Medium);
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
        Focusable = false;
    }
}

public sealed class ChoiceTrack : UserControl
{
    private readonly List<object> options;
    private readonly Action<object> changed;
    private readonly Border thumb = ThumbShape.Make(6);
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, Spacing = 2 };
    private readonly List<(object Value, PlainButton Button, TextBlock Words, bool Enabled)> segments = [];
    private readonly HashSet<object> hovered = [];
    private object selection;
    private bool placed;

    public ChoiceTrack(IReadOnlyList<object> options, object selection, Action<object> changed, Func<object, string> title, Func<object, bool>? isEnabled = null, Func<object, string?>? help = null, bool compact = false)
    {
        this.options = [.. options];
        this.selection = selection;
        this.changed = changed;
        thumb.Height = Metrics.FilterHeight - 6;
        thumb.HorizontalAlignment = HorizontalAlignment.Left;
        thumb.IsHitTestVisible = false;
        foreach (var option in options)
        {
            var enabled = isEnabled?.Invoke(option) ?? true;
            var words = Ui.Text(title(option), 12.5, Palette.Label2, FontWeight.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border { Height = Metrics.FilterHeight - 6, Padding = new Thickness(compact ? 10 : 14, 0, compact ? 10 : 14, 0), CornerRadius = new CornerRadius(6), Child = words };
            var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left, IsEnabled = enabled };
            var value = option;
            button.Click += (_, _) => Select(value, notify: true);
            if (help?.Invoke(option) is { Length: > 0 } text) button.Help(text);
            AutomationProperties.SetName(button, title(option));
            Hover.Track(button, (hovering, _) => { if (hovering) hovered.Add(value); else hovered.Remove(value); Paint(); });
            segments.Add((option, button, words, enabled));
            row.Children.Add(button);
        }
        Content = new Border
        {
            Padding = new Thickness(3),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Child = new Grid { Children = { thumb, row } },
        };
        Focusable = false;
        row.LayoutUpdated += (_, _) => PlaceThumb(animated: placed);
        Paint();
    }

    public static ChoiceTrack Make<T>(IReadOnlyList<T> options, T selection, Action<T> changed, Func<T, string> title, Func<T, bool>? isEnabled = null,
        Func<T, string?>? help = null, bool compact = false) where T : notnull =>
        new([.. options.Cast<object>()], selection, o => changed((T)o), o => title((T)o), isEnabled is null ? null : o => isEnabled((T)o), help is null ? null : o => help((T)o), compact);

    public object Selection => selection;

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
            Font.Ui(words, 12.5, on ? FontWeight.SemiBold : FontWeight.Medium);
            words.Foreground = !enabled ? Palette.Faded(Palette.Label3, 0.6) : on || hovered.Contains(value) ? Palette.Label : Palette.Label2;
        }
    }

    private void PlaceThumb(bool animated)
    {
        var index = options.FindIndex(o => Equals(o, selection));
        if (index < 0 || segments[index].Button.Bounds.Width <= 0) return;
        var button = segments[index].Button;
        var pos = button.TranslatePoint(new Point(0, 0), row);
        if (pos is not { } p) return;
        if (double.IsNaN(thumb.Width) || Math.Abs(thumb.Width - button.Bounds.Width) > 0.5) thumb.Width = button.Bounds.Width;
        var offset = new Vector3((float)p.X, 0, 0);
        if (animated && placed) Motion.SpringTranslate(thumb, offset, 0.3, 0.12); else Motion.Place(thumb, offset);
        placed = true;
    }
}

public sealed class DeleteButton : UserControl
{
    public DeleteButton(Action action)
    {
        var icon = Ui.Image("trash", 10.5, Palette.End);
        icon.ClearValue(TextBlock.ForegroundProperty);
        var button = new OpenGrindButton(Ui.Row(6, icon, OpenGrindButton.Words("Delete…", OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Small)), OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        Content = button;
        Focusable = false;
    }
}

public static class PrimarySurface
{
    public static Grid Make(double radius, Border hoverLayer)
    {
        var shape = new CornerRadius(radius);
        hoverLayer.CornerRadius = shape;
        return new Grid
        {
            Children =
            {
                new Border { CornerRadius = shape, Background = Palette.AccentGradient },
                hoverLayer,
                new Border
                {
                    CornerRadius = shape,
                    BorderThickness = new Thickness(1),
                    BorderBrush = new LinearGradientBrush
                    {
                        StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
                        EndPoint = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                        GradientStops =
                        {
                            new GradientStop { Color = Palette.Rgba(255, 255, 255, 0.28), Offset = 0 },
                            new GradientStop { Color = Palette.Rgba(255, 255, 255, 0), Offset = 1 },
                        },
                    },
                },
            },
        };
    }
}

public static class SecondarySurface
{
    public static Border Make(double radius) => new()
    {
        CornerRadius = new CornerRadius(radius),
        Background = Palette.Raised,
        BorderBrush = Palette.Line2,
        BorderThickness = new Thickness(1),
        Child = new Border
        {
            CornerRadius = new CornerRadius(Math.Max(0, radius - 1)),
            BorderBrush = Palette.Highlight,
            BorderThickness = new Thickness(0, 1, 0, 0),
        },
    };
}

public sealed class Chip : UserControl
{
    private readonly Border face;
    private readonly TextBlock text;
    private bool selected, hovering;

    public Chip(string label, bool selected = false, double height = 26)
    {
        this.selected = selected;
        text = Ui.Text(label, 12, Palette.Label2, FontWeight.Medium);
        text.MaxLines = 1;
        text.VerticalAlignment = VerticalAlignment.Center;
        face = new Border
        {
            Height = height,
            Padding = new Thickness(10, 0, 10, 0),
            CornerRadius = new CornerRadius(7),
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = text,
        };
        Content = face;
        Focusable = false;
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

public sealed class TextLink : PlainButton
{
    private readonly TextBlock words;

    public TextLink(string text, Action action, double size = 12, bool regular = false)
    {
        words = Ui.Text(text, size, Palette.AccentText, regular ? FontWeight.Normal : FontWeight.Medium);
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

public sealed class OpenGrindSwitch : UserControl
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
        button.Content = new Grid { Width = 34, Height = 20, Children = { track, knob } };
        button.Width = 34;
        button.Height = 20;
        button.HorizontalAlignment = HorizontalAlignment.Right;
        button.VerticalAlignment = VerticalAlignment.Center;
        button.Click += (_, _) => Flip();
        AutomationProperties.SetName(button, label);
        Content = button;
        Focusable = false;
        PropertyChanged += (_, e) => { if (e.Property == IsEnabledProperty) Opacity = IsEnabled ? 1 : 0.45; };
        Paint(animated: false);
    }

    public bool IsOn
    {
        get => isOn;
        set { if (isOn == value) return; isOn = value; Paint(animated: true); }
    }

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
        knob.Background = isOn ? Palette.OnAccent : Brushes.White;
        var offset = new Vector3(isOn ? 14f : 0f, 0, 0);
        if (animated) Motion.SpringTranslate(knob, offset, 0.25, 0.25); else Motion.Place(knob, offset);
    }
}

public static class MenuPicker
{
    public static Dropdown Make<T>(string title, T selection, IReadOnlyList<T> options, Func<T, string> name, Action<T> onChoose) where T : notnull =>
        new(title, [.. options.Select(o => new DropdownItem(o, name(o)))], selection, id => onChoose((T)id!), placeholder: name(selection));
}

public sealed class DropdownLabel : UserControl
{
    public DropdownLabel(string text, double height = 28)
    {
        var words = Ui.Text(text, 12.5, Palette.Label, FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.up.chevron.down", 9, Palette.Label3);
        Content = new Border
        {
            Height = height,
            Padding = new Thickness(10, 0, 8, 0),
            CornerRadius = new CornerRadius(7),
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = Ui.Row(8, words, chevron),
        };
        Focusable = false;
    }
}

public sealed class SecretField : UserControl
{
    public TextBox Box { get; }
    public event Action? Submitted;

    public SecretField(string title, string prompt, bool well = true)
    {
        Box = new TextBox
        {
            Watermark = prompt,
            PasswordChar = '•',
            RevealPassword = false,
            Height = 20,
        };
        BorderlessTextBox.Style(Box);
        AutomationProperties.SetName(Box, title);
        Box.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            Submitted?.Invoke();
        };
        Content = well ? new FieldChrome(Box) : Box;
        Focusable = false;
    }

    public string Text
    {
        get => Box.Text ?? "";
        set => Box.Text = value;
    }
}

public sealed class SignalLabel : UserControl
{
    public SignalLabel(OpenGrind.Core.Report.HireSignal signal, double size = 13, FontWeight? weight = null)
    {
        var words = Ui.Text(SignalName(signal), size, Colour(signal), weight ?? FontWeight.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        Content = words;
        Focusable = false;
    }

    private static string SignalName(OpenGrind.Core.Report.HireSignal signal) => signal switch
    {
        OpenGrind.Core.Report.HireSignal.StrongNoHire => "Strong no hire",
        OpenGrind.Core.Report.HireSignal.NoHire => "No hire",
        OpenGrind.Core.Report.HireSignal.LeanNoHire => "Lean no hire",
        OpenGrind.Core.Report.HireSignal.LeanHire => "Lean hire",
        OpenGrind.Core.Report.HireSignal.Hire => "Hire",
        _ => "Strong hire",
    };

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
        public static List<OpenGrind.Core.Report.HireSignal> Scale =>
            [OpenGrind.Core.Report.HireSignal.NoHire, OpenGrind.Core.Report.HireSignal.LeanNoHire, OpenGrind.Core.Report.HireSignal.LeanHire,
             OpenGrind.Core.Report.HireSignal.Hire, OpenGrind.Core.Report.HireSignal.StrongHire];
    }
}
