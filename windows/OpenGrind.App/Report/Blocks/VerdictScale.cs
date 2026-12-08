// Ported in full, as code-built controls.
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
#endif

namespace OpenGrind.App;

/// The verdict as five steps (No hire, Lean no hire, Lean hire, Hire, Strong hire): this one lit, the last one on the same question outlined
/// dashed, with a note saying what the dashes are.
///
///     new VerdictScale(report.Overall, earlier?.Overall)
///
/// Strong no hire lights No hire: the scale has five steps, as the skills do.
public sealed partial class VerdictScale
#if !OG_PURE
    : UserControl
#endif
{
    public static readonly string[] Names = ["No hire", "Lean no hire", "Lean hire", "Hire", "Strong hire"];
    public const string EarlierNote = "last time on this question";

    /// Which of the five steps a verdict lights, 0 to 4.
    public static int Step(Report.HireSignal signal) => signal.ScoreOutOfFive - 1;

#if !OG_PURE
    /// `earlier`: the verdict of the last report on this question (`EarlierScores.Overall`); null draws no dashes and no note.
    public VerdictScale(Report.HireSignal current, Report.HireSignal? earlier = null, double width = 430)
    {
        IsTabStop = false;
        var lit = Step(current);
        int? before = earlier is { } e ? Step(e) : null;
        var grid = new Grid { Width = width, ColumnSpacing = 4, RowSpacing = 5 };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        for (var index = 0; index < Names.Length; index++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var bar = new Border { Height = 8, CornerRadius = new CornerRadius(4), Background = index == lit ? Palette.AccentColor : Palette.Line };
            var cell = new Grid { Children = { bar } };
            if (index == before)
            {
                cell.Children.Add(new Rectangle
                {
                    Stroke = Palette.Label3, StrokeThickness = 1.5, StrokeDashArray = [2, 1.7], RadiusX = 6, RadiusY = 6,
                    Margin = new Thickness(-1, -4, -1, -4), IsHitTestVisible = false,
                });
            }
            Grid.SetColumn(cell, index);
            grid.Children.Add(cell);
            var name = Ui.Text(Names[index], 11, index == lit ? Palette.AccentText : Palette.Label3, index == lit ? FontWeights.Bold : FontWeights.Normal);
            name.MaxLines = 1;
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetColumn(name, index);
            Grid.SetRow(name, 1);
            grid.Children.Add(name);
        }
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Margin = new Thickness(0, 4, 0, 0), Children = { grid } };
        if (before is not null)
        {
            var dash = new Line { X1 = 0, Y1 = 1, X2 = 14, Y2 = 1, Stroke = Palette.Label3, StrokeThickness = 1.5, StrokeDashArray = [2, 1.7], VerticalAlignment = VerticalAlignment.Center };
            var note = Ui.Row(5, dash, Ui.Text(EarlierNote, 11, Palette.Label3));
            note.Margin = new Thickness(0, 13, 0, 0);
            note.VerticalAlignment = VerticalAlignment.Top;
            row.Children.Add(note);
        }
        Content = row;
        AutomationProperties.SetName(this, "Verdict");
        AutomationProperties.SetFullDescription(this, current.DisplayName + (earlier is { } last ? $", last time {last.DisplayName}" : ""));
    }
#endif
}
