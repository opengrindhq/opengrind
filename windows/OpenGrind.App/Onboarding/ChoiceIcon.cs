using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

namespace OpenGrind.App;

/// The six drawings on the first screen, in one line weight on a 24-point square. The system's symbols for these come in different weights
/// and one is shaded, so they are drawn.
public sealed partial class ChoiceIcon : Grid
{
    private readonly Microsoft.UI.Xaml.Shapes.Path line;

    /// `id` is one of `HomeFile.Choices`.
    public ChoiceIcon(string id, Brush ink)
    {
        Width = Height = 24;
        line = new Microsoft.UI.Xaml.Shapes.Path
        {
            Data = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), Drawing(id)), Stroke = ink, StrokeThickness = 1.6,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
        };
        Children.Add(line);
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    public Brush Ink { set => line.Stroke = value; }

    private static string Drawing(string id) => id switch
    {
        "swe" => "M8,7 L3,12 L8,17 M16,7 L21,12 L16,17 M13.5,5 L10.5,19",
        "frontend" => Box(3, 4.5, 18, 15) + " M3,9 L21,9 M6.2,6.8 L6.21,6.8 M8.7,6.8 L8.71,6.8",
        "mobile" => Box(7, 2.5, 10, 19) + " M10.8,18.5 L13.2,18.5",
        "data" => "M4.5,5.5 A7.5,2.8 0 1 1 19.5,5.5 A7.5,2.8 0 1 1 4.5,5.5 Z M4.5,5.5 L4.5,18.5 M19.5,5.5 L19.5,18.5 " + DrumRim(12) + " " + DrumRim(18.5),
        "ml" => string.Join(" ", Circle(5, 7), Circle(5, 17), Circle(12.5, 12), Circle(19.5, 7), Circle(19.5, 17))
            + " M6.8,8.2 L10.8,10.9 M6.8,15.8 L10.8,13.1 M14.3,10.9 L17.8,8.2 M14.3,13.1 L17.8,15.8",
        _ => "M10,4 L11.7,9.3 L17,11 L11.7,12.7 L10,18 L8.3,12.7 L3,11 L8.3,9.3 Z M18,15 L18.9,17.6 L21.5,18.5 L18.9,19.4 L18,22 L17.1,19.4 L14.5,18.5 L17.1,17.6 Z",
    };

    private static string Box(double x, double y, double width, double height)
    {
        const double r = 2.5;
        var (right, bottom) = (x + width, y + height);
        return FormattableString.Invariant(
            $"M{x + r},{y} L{right - r},{y} A{r},{r} 0 0 1 {right},{y + r} L{right},{bottom - r} A{r},{r} 0 0 1 {right - r},{bottom} L{x + r},{bottom} A{r},{r} 0 0 1 {x},{bottom - r} L{x},{y + r} A{r},{r} 0 0 1 {x + r},{y} Z");
    }

    private static string Circle(double x, double y) => FormattableString.Invariant($"M{x - 2},{y} A2,2 0 1 1 {x + 2},{y} A2,2 0 1 1 {x - 2},{y} Z");

    /// The front half of a drum's rim.
    private static string DrumRim(double y) =>
        FormattableString.Invariant($"M4.5,{y} C4.5,{y + 1.55} 7.85,{y + 2.8} 12,{y + 2.8} C16.15,{y + 2.8} 19.5,{y + 1.55} 19.5,{y}");
}
