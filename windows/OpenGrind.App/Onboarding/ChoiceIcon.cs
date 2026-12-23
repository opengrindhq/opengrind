using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace OpenGrind.App;

/// The six drawings on the first screen, in one line weight on a 24-point square. The icon font's symbols for these come in different weights
/// and sizes, so they are drawn.
public sealed partial class ChoiceIcon : UserControl
{
    private readonly Path outline;

    /// `id`: an id of `HomeFile.Choices`.
    public ChoiceIcon(string id)
    {
        Width = Height = 24;
        IsTabStop = false;
        outline = new Path
        {
            Data = Outline(id), Stroke = Palette.Label2, StrokeThickness = 1.6,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
        };
        // In a canvas a path keeps its own coordinates; a panel would move it to its bounds.
        Content = new Canvas { Width = 24, Height = 24, Children = { outline } };
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }

    public Brush Ink
    {
        set => outline.Stroke = value;
    }

    private static GeometryGroup Outline(string id)
    {
        var group = new GeometryGroup();
        var lines = new PathGeometry();
        group.Children.Add(lines);

        PathFigure Start(double x, double y, bool closed = false)
        {
            var figure = new PathFigure { StartPoint = new Point(x, y), IsClosed = closed, IsFilled = false };
            lines.Figures.Add(figure);
            return figure;
        }
        void Closed(bool closed, params (double X, double Y)[] points)
        {
            var figure = Start(points[0].X, points[0].Y, closed);
            foreach (var (x, y) in points.Skip(1)) figure.Segments.Add(new LineSegment { Point = new Point(x, y) });
        }
        void Line(params (double X, double Y)[] points) => Closed(false, points);
        // WinUI's RectangleGeometry has no corner radius.
        void Box(double x, double y, double width, double height)
        {
            const double r = 2.5;
            var (right, bottom) = (x + width, y + height);
            var figure = Start(x + r, y, closed: true);
            foreach (var (to, corner) in new[]
            {
                (new Point(right - r, y), new Point(right, y + r)), (new Point(right, bottom - r), new Point(right - r, bottom)),
                (new Point(x + r, bottom), new Point(x, bottom - r)), (new Point(x, y + r), new Point(x + r, y)),
            })
            {
                figure.Segments.Add(new LineSegment { Point = to });
                figure.Segments.Add(new ArcSegment { Point = corner, Size = new Size(r, r), SweepDirection = SweepDirection.Clockwise });
            }
        }
        void Circle(double x, double y) => group.Children.Add(new EllipseGeometry { Center = new Point(x, y), RadiusX = 2, RadiusY = 2 });
        // The front half of a drum's rim.
        void Rim(double y)
        {
            var figure = Start(4.5, y);
            figure.Segments.Add(new BezierSegment { Point1 = new Point(4.5, y + 1.55), Point2 = new Point(7.85, y + 2.8), Point3 = new Point(12, y + 2.8) });
            figure.Segments.Add(new BezierSegment { Point1 = new Point(16.15, y + 2.8), Point2 = new Point(19.5, y + 1.55), Point3 = new Point(19.5, y) });
        }

        switch (id)
        {
            case "swe":
                Line((8, 7), (3, 12), (8, 17));
                Line((16, 7), (21, 12), (16, 17));
                Line((13.5, 5), (10.5, 19));
                break;
            case "frontend":
                Box(3, 4.5, 18, 15);
                Line((3, 9), (21, 9));
                Line((6.2, 6.8), (6.21, 6.8));
                Line((8.7, 6.8), (8.71, 6.8));
                break;
            case "mobile":
                Box(7, 2.5, 10, 19);
                Line((10.8, 18.5), (13.2, 18.5));
                break;
            case "data":
                group.Children.Add(new EllipseGeometry { Center = new Point(12, 5.5), RadiusX = 7.5, RadiusY = 2.8 });
                Line((4.5, 5.5), (4.5, 18.5));
                Line((19.5, 5.5), (19.5, 18.5));
                Rim(12);
                Rim(18.5);
                break;
            case "ml":
                foreach (var (x, y) in new[] { (5.0, 7.0), (5, 17), (12.5, 12), (19.5, 7), (19.5, 17) }) Circle(x, y);
                Line((6.8, 8.2), (10.8, 10.9));
                Line((6.8, 15.8), (10.8, 13.1));
                Line((14.3, 10.9), (17.8, 8.2));
                Line((14.3, 13.1), (17.8, 15.8));
                break;
            default:
                Closed(true, (10, 4), (11.7, 9.3), (17, 11), (11.7, 12.7), (10, 18), (8.3, 12.7), (3, 11), (8.3, 9.3));
                Closed(true, (18, 15), (18.9, 17.6), (21.5, 18.5), (18.9, 19.4), (18, 22), (17.1, 19.4), (14.5, 18.5), (17.1, 17.6));
                break;
        }
        return group;
    }
}
