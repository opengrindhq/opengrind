using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A room's top row: Back on the left, optional center control, trailing action on the right keeping clear of CSD caption buttons.
public sealed class RoomTopRow : Panel
{
    public static double CaptionReserve => CaptionArea.ButtonsWidth > 0 ? CaptionArea.ButtonsWidth + CaptionArea.Gap : 14;
    public const double LeadingPastToggle = 52;
    public const double Leading = 24;
    private const double SideMinimum = LeadingPastToggle + 14 + 140;

    private readonly Border left;
    private readonly Control? centre;
    private readonly Border right;

    public RoomTopRow(Control back, Control? centre, Control trailing, bool leadingToggle = true)
    {
        Height = Metrics.ToolbarHeight;
        left = new Border { Padding = new Thickness(leadingToggle ? LeadingPastToggle : Leading, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center, Child = back };
        back.HorizontalAlignment = HorizontalAlignment.Left;
        Children.Add(left);

        this.centre = centre;
        if (centre is not null)
        {
            centre.VerticalAlignment = VerticalAlignment.Center;
            Children.Add(centre);
        }

        right = new Border { Padding = new Thickness(14, 0, CaptionReserve, 0), VerticalAlignment = VerticalAlignment.Center, Child = trailing };
        trailing.HorizontalAlignment = HorizontalAlignment.Right;
        Children.Add(right);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var height = double.IsInfinity(availableSize.Height) ? Metrics.ToolbarHeight : availableSize.Height;
        right.Measure(new Size(double.PositiveInfinity, height));
        if (centre is PhaseCapsule capsule && !double.IsInfinity(availableSize.Width))
        {
            var side = Math.Max(SideMinimum, right.DesiredSize.Width);
            capsule.Room = Math.Max(0, availableSize.Width - 2 * side);
        }
        centre?.Measure(new Size(double.PositiveInfinity, height));
        var width = double.IsInfinity(availableSize.Width)
            ? Math.Max(SideMinimum, right.DesiredSize.Width) * 2 + (centre?.DesiredSize.Width ?? 0)
            : availableSize.Width;
        var rightW = Math.Min(right.DesiredSize.Width, width);
        var centreW = centre?.DesiredSize.Width ?? 0;
        var leftBudget = Math.Max(0, width - rightW - centreW);
        left.Measure(new Size(Math.Max(leftBudget, Math.Min(SideMinimum, width - rightW)), height));
        return new Size(width, Metrics.ToolbarHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var w = finalSize.Width;
        var h = finalSize.Height;
        var rightW = Math.Min(right.DesiredSize.Width, w);
        var rightX = Math.Max(0, w - rightW);
        var centreW = centre?.DesiredSize.Width ?? 0;
        var leftDesired = left.DesiredSize.Width;

        // Place centre dead-center of the window whenever neither side collides; otherwise shift centre cleanly between left and right.
        if (centre is not null && centreW > 0)
        {
            var centeredX = (w - centreW) / 2.0;
            double centreX;
            double leftW;
            if (centeredX + centreW <= rightX && centeredX >= Math.Min(leftDesired, SideMinimum))
            {
                centreX = centeredX;
                leftW = Math.Max(0, centreX);
            }
            else if (rightX >= centreW)
            {
                // Keep centre right next to the trailing block, giving Back whatever stays on the left.
                var slack = Math.Max(0, rightX - centreW);
                leftW = Math.Min(leftDesired, slack);
                centreX = leftW + (slack - leftW) / 2.0;
            }
            else
            {
                // Extremely narrow window: give trailing priority so caption buttons never overlap.
                leftW = 0;
                centreX = 0;
                centreW = 0;
            }
            left.Arrange(new Rect(0, 0, leftW, h));
            centre.Arrange(new Rect(centreX, 0, centreW, h));
        }
        else
        {
            left.Arrange(new Rect(0, 0, Math.Max(0, rightX), h));
        }

        right.Arrange(new Rect(rightX, 0, w - rightX, h));
        return finalSize;
    }
}

public sealed class RoomProblemToggle : UserControl
{
    public RoomProblemToggle(bool showStatement, Action toggle)
    {
        var button = new IconButton("sidebar.left", showStatement ? "Hide the problem" : "Show the problem", toggle,
            help: showStatement ? "Hide the problem (Ctrl+Shift+S)" : "Show the problem (Ctrl+Shift+S)", isOn: showStatement);
        TopRow.Register(button);
        Content = button;
        Focusable = false;
    }
}

/// Back in a room: "‹ Two Sum", the page the room was opened from. Ctrl+[ does the same.
public sealed class RoomBackLink : UserControl
{
    private readonly AppModel app;
    private readonly BackLink link;
    private INotifyPropertyChanged? room;

    public RoomBackLink(AppModel app)
    {
        this.app = app;
        link = new BackLink(app.RoomBackTitle, "Ctrl+[", app.BackFromRoom, compresses: true) { IsEnabled = app.CanGoBackFromRoom };
        Content = link;
        Focusable = false;
        AttachedToVisualTree += (_, _) =>
        {
            Watch(false);
            Watch(true);
            Refresh();
        };
        DetachedFromVisualTree += (_, _) => Watch(false);
    }

    private void Watch(bool on)
    {
        if (on)
        {
            app.PropertyChanged += Changed;
            room = app.LeavableRoom as INotifyPropertyChanged;
            if (room is not null) room.PropertyChanged += Changed;
        }
        else
        {
            app.PropertyChanged -= Changed;
            if (room is not null) room.PropertyChanged -= Changed;
            room = null;
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Refresh();

    private void Refresh()
    {
        var enabled = app.CanGoBackFromRoom;
        if (link.IsEnabled != enabled) link.IsEnabled = enabled;
    }
}

/// The file chip over the editor: the language's colour dot, then the file name.
public sealed class RoomTitle : UserControl
{
    public RoomTitle(CodeLanguage language, string? file = null)
    {
        var color = Color(language);
        var dot = new Rectangle
        {
            Width = 8,
            Height = 8,
            RadiusX = 2,
            RadiusY = 2,
            VerticalAlignment = VerticalAlignment.Center,
            Fill = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(color, 0),
                    new GradientStop(Avalonia.Media.Color.FromArgb(153, color.R, color.G, color.B), 1),
                },
            },
        };
        var name = Ui.Text(file ?? FileName(language), 12, Palette.Label, FontWeight.Medium, mono: true);
        name.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 28,
            Padding = new Thickness(10, 0, 10, 0),
            CornerRadius = new CornerRadius(7),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Row(7, dot, name),
        };
        Focusable = false;
    }

    public static string FileName(CodeLanguage language) => "solution." + SessionDirectory.FileExtension(language);

    public static Color Color(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => Rgb(0.23, 0.48, 0.84),
        CodeLanguage.Cpp => Rgb(0.0, 0.35, 0.61),
        CodeLanguage.Java => Rgb(0.89, 0.45, 0.13),
        CodeLanguage.JavaScript => Rgb(0.94, 0.79, 0.2),
        _ => Rgb(0.2, 0.55, 0.62),
    };

    private static Color Rgb(double r, double g, double b) =>
        Avalonia.Media.Color.FromArgb(255, (byte)Math.Round(r * 255), (byte)Math.Round(g * 255), (byte)Math.Round(b * 255));
}

/// How a room's layer fades in (and optionally rises).
internal static class RoomFade
{
    public static void In(Control element, double milliseconds, double rise = 0)
    {
        if (!Motion.Enabled) return;
        Motion.AppearOnce(element, TimeSpan.Zero, TimeSpan.FromMilliseconds(milliseconds), (float)rise);
    }
}
