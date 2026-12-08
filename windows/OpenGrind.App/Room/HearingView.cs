using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The debug drawer's Hearing tab: the room as measured when listening began, and the spoken turns dropped as noise, with the evidence each
/// was judged on.
public sealed partial class HearingView : UserControl
{
    public HearingView(RoomMeasurement? room, List<DroppedFragment> dropped, bool usesMicrophone)
    {
        var c = CultureInfo.InvariantCulture;
        var roomSection = Ui.Column(6, DrawerText.Headline("Room"));
        if (room is not null)
        {
            var stats = Ui.Row(18,
                Stat("Outcome", Outcome(room.Outcome)),
                Stat("Measured", string.Format(c, "{0:F1} s", room.Seconds)),
                Stat("Floor", room.Seconds > 0 ? string.Format(c, "{0:F0} dBFS", room.FloorDB) : "n/a"),
                Stat("Noise peaks", room.Seconds > 0 ? string.Format(c, "{0:F0} dBFS", room.NoiseDB) : "n/a"),
                Stat("Margin", string.Format(c, "{0:F0} dB", room.MarginDB)),
                Stat("Gate opens at", string.Format(c, "{0:F0} dBFS", room.ThresholdDB)),
                Stat("Voice heard", string.Format(c, "{0:F2}", room.PeakVoice)));
            roomSection.Children.Add(stats);
            roomSection.Children.Add(DrawerText.Caption(room.Summary));
        }
        else
        {
            roomSection.Children.Add(DrawerText.Secondary(usesMicrophone
                ? "Not measured yet: it is taken in the first two seconds of listening, before the interviewer speaks."
                : "Typed input: there is no room to measure."));
        }
        var droppedSection = Ui.Column(6, DrawerText.Headline("Dropped as noise"));
        if (dropped.Count == 0)
        {
            droppedSection.Children.Add(DrawerText.Secondary(
                "Nothing yet. A turn of a word or two with little, weak-sounding speech behind it is dropped here instead of being answered."));
        }
        else
        {
            var grid = new Grid { ColumnSpacing = 14, RowSpacing = 6 };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var row = 0;
            foreach (var fragment in Enumerable.Reverse(dropped))
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var at = DrawerText.Digits(DrawerText.Secondary(Format.Clock(fragment.At)));
                var said = DrawerText.Primary($"“{fragment.Text}”");
                var why = Ui.Column(1, DrawerText.Primary(fragment.Reason), DrawerText.Caption(fragment.Evidence.Summary));
                DrawerText.Place(grid, at, row, 0);
                DrawerText.Place(grid, said, row, 1);
                DrawerText.Place(grid, why, row, 2);
                row++;
            }
            droppedSection.Children.Add(grid);
        }
        var divider = Hairline.Make();
        Content = Ui.Column(14, roomSection, divider, droppedSection);
        IsTabStop = false;
    }

    private static string Outcome(RoomMeasurement.OutcomeType outcome) => outcome switch
    {
        RoomMeasurement.OutcomeType.Measured => "Measured",
        RoomMeasurement.OutcomeType.SpeechHeard => "Speech heard: defaults",
        _ => "Too short: defaults",
    };

    private static StackPanel Stat(string label, string value) =>
        Ui.Column(2, DrawerText.Caption(label), DrawerText.Digits(DrawerText.Primary(value)));
}
