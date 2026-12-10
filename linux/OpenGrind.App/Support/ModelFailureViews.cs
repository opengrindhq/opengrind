using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using OpenGrind.Core;

namespace OpenGrind.App;

/// Warning-tinted circular glyph representing a `ModelFailureKind` (`ModelFailureCard` / `ModelSwitchDropdown` expand in Task 4).
public sealed class ModelFailureGlyph : UserControl
{
    public ModelFailureGlyph(ModelFailureKind kind, double size = 38, string? symbol = null)
    {
        var ring = new Ellipse
        {
            Width = size,
            Height = size,
            Fill = Palette.WarningFill,
            Stroke = Palette.Faded(Palette.Warning, 0.35),
            StrokeThickness = 1,
        };
        var image = Ui.Image(symbol ?? SymbolFor(kind), size * 0.42, Palette.Warning);
        Content = new Grid { Width = size, Height = size, Children = { ring, image } };
        Width = size;
        Height = size;
        Focusable = false;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    public static string SymbolFor(ModelFailureKind kind) => kind switch
    {
        ModelFailureKind.Temporary => "clock.arrow.circlepath",
        ModelFailureKind.OutOfCredit => "creditcard",
        ModelFailureKind.ModelUnavailable => "questionmark.square.dashed",
        ModelFailureKind.KeyRejected => "key",
        ModelFailureKind.TooLarge => "arrow.up.left.and.arrow.down.right",
        ModelFailureKind.Blocked => "hand.raised",
        ModelFailureKind.LocalServerDown => "server.rack",
        _ => "exclamationmark.triangle",
    };
}
