using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// The text every part of the report and failure cards sets: wrapped, at Signal's line spacing.
internal static class ReportText
{
    public static TextBlock Wrapped(string text, double size, IBrush color, FontWeight? weight = null, double lineSpacing = 0, bool selectable = false, bool mono = false)
    {
        TextBlock block = selectable
            ? new SelectableTextBlock { Text = text, Foreground = color }
            : new TextBlock { Text = text, Foreground = color };
        if (mono) Font.Mono(block, size, weight ?? FontWeight.Normal);
        else Font.Ui(block, size, weight ?? FontWeight.Normal);
        block.TextWrapping = TextWrapping.Wrap;
        if (lineSpacing > 0) block.LineHeight = Math.Round(size * 1.19) + lineSpacing;
        block.HorizontalAlignment = HorizontalAlignment.Left;
        return block;
    }

    /// A display heading: bold, tracked in by 3.5% of its size.
    public static TextBlock Display(string text, double size, IBrush color, bool selectable = false)
    {
        TextBlock block = selectable
            ? new SelectableTextBlock { Text = text, Foreground = color }
            : new TextBlock { Text = text, Foreground = color };
        Font.Display(block, size, FontWeight.Bold);
        return block;
    }

    /// A chevron that turns a quarter when its section is open.
    public static (TextBlock Glyph, RotateTransform Turn) Chevron(double size, IBrush color, FontWeight? weight = null)
    {
        var glyph = Ui.Image("chevron.right", size, color);
        glyph.FontWeight = weight ?? FontWeight.Bold;
        glyph.RenderTransformOrigin = RelativePoint.Center;
        var turn = new RotateTransform();
        glyph.RenderTransform = turn;
        return (glyph, turn);
    }
}
