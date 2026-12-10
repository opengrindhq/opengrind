using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using ShapePath = Avalonia.Controls.Shapes.Path;

namespace OpenGrind.App;

/// The OpenGrind brand mark: code brackets holding Sam's orb in the active theme's accent gradient.
public sealed class BrandMark : UserControl
{
    private readonly LinearGradientBrush ink;
    private readonly RadialGradientBrush orb;

    public BrandMark(double size = 22)
    {
        Width = size;
        Height = size;
        var unit = size / 24.0;
        var brackets = new PathGeometry();
        foreach (var (a, b, c) in new[] { ((8, 6), (3, 12), (8, 18)), ((16, 6), (21, 12), (16, 18)) })
        {
            var figure = new PathFigure { StartPoint = new Point(a.Item1 * unit, a.Item2 * unit), IsClosed = false };
            figure.Segments?.Add(new LineSegment { Point = new Point(b.Item1 * unit, b.Item2 * unit) });
            figure.Segments?.Add(new LineSegment { Point = new Point(c.Item1 * unit, c.Item2 * unit) });
            brackets.Figures?.Add(figure);
        }
        ink = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Absolute),
            EndPoint = new RelativePoint(size, size, RelativeUnit.Absolute),
        };
        var orbCenter = new RelativePoint((11.3 - 9) / 6.0, (11.0 - 9) / 6.0, RelativeUnit.Relative);
        orb = new RadialGradientBrush
        {
            Center = orbCenter,
            GradientOrigin = orbCenter,
            RadiusX = new RelativeScalar(4.5 / 6.0, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(4.5 / 6.0, RelativeUnit.Relative),
        };

        var canvas = new Canvas { Width = size, Height = size };
        canvas.Children.Add(new ShapePath
        {
            Data = brackets,
            Stroke = ink,
            StrokeThickness = 2.6 * unit,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
        });
        var dot = new Ellipse { Width = 6 * unit, Height = 6 * unit, Fill = orb };
        Canvas.SetLeft(dot, 9 * unit);
        Canvas.SetTop(dot, 9 * unit);
        canvas.Children.Add(dot);

        Content = canvas;
        Focusable = false;
        Paint();
        AttachedToVisualTree += (_, _) => { Palette.Changed -= Paint; Palette.Changed += Paint; Paint(); };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= Paint;
    }

    private void Paint()
    {
        var colors = AccentColors.Current;
        var orbColors = ColorTheme.Current.OrbColors;
        ink.GradientStops.Clear();
        ink.GradientStops.Add(new GradientStop(colors.AccentText, 0));
        ink.GradientStops.Add(new GradientStop(colors.AccentDeep, 0.5));
        ink.GradientStops.Add(new GradientStop(colors.Accent2, 1));
        orb.GradientStops.Clear();
        orb.GradientStops.Add(new GradientStop(orbColors.Ice.Color, 0));
        orb.GradientStops.Add(new GradientStop(orbColors.Highlight.Color, 0.35));
        orb.GradientStops.Add(new GradientStop(orbColors.Body.Color, 1));
    }
}
