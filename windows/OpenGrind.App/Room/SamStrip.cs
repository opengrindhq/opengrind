using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The interviewer's panel dragged down to a thin strip: time left, the orb and the caption, which is what matters while coding. The
/// transcript is a drag (or Ctrl+T on the full panel) away.
public sealed partial class SamStrip : UserControl
{
    private readonly InterviewModel model;
    private readonly SamOrb orb;
    private readonly TextBlock clock = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 18, 0, 0) };
    private readonly TextBlock status = Ui.Text("", 10.5, Palette.AccentText, FontWeights.SemiBold);
    private readonly FollowingCaption caption;
    private Guid? lineID;
    private bool observing;

    public SamStrip(InterviewModel model)
    {
        this.model = model;
        orb = new SamOrb(SamOrb.MoodOf(model.Snapshot.Interviewer, model.Snapshot.CandidateSpeaking), 56)
        {
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 22, 0, 0),
            Level = model.MicrophoneLevel, Voice = model.VoiceLevel,
        };
        var name = Ui.Text(model.Setup.InterviewerName, 12, Palette.Label, FontWeights.SemiBold);
        name.HorizontalAlignment = HorizontalAlignment.Center;
        name.Margin = new Thickness(0, 14, 0, 0);
        status.HorizontalAlignment = HorizontalAlignment.Center;
        status.Margin = new Thickness(0, 2, 0, 0);
        // The whole line, scrolling with it once it's taller than the strip has room for.
        caption = new FollowingCaption(" ", 12.5, FontWeights.Medium, 3, null) { Margin = new Thickness(10, 16, 10, 0) };
        Motion.Ease(caption, TimeSpan.FromMilliseconds(200));
        var grid = new Grid();
        for (var i = 0; i < 4; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        UIElement[] rows = [clock, orb, name, status, caption];
        for (var i = 0; i < rows.Length; i++)
        {
            Grid.SetRow((FrameworkElement)rows[i], i);
            grid.Children.Add(rows[i]);
        }
        Content = grid;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
        this.Help("Drag the divider to the left to bring back the transcript");
        Refresh();
        Observe(true);
        Loaded += (_, _) => { Observe(true); Refresh(); };
        Unloaded += (_, _) => Observe(false);
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on) model.PropertyChanged += Changed; else model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Refresh();

    private void Refresh()
    {
        var text = model.ClockText;
        clock.Text = text ?? LearnStage.Of(model.Snapshot.Phase).Title;
        if (text is null) Font.Ui(clock, 13, FontWeights.SemiBold); else Font.Mono(clock, 14, FontWeights.Medium);
        clock.Foreground = ClockView.Color(model.ClockTone);
        var mood = SamOrb.MoodOf(model.Snapshot.Interviewer, model.Snapshot.CandidateSpeaking);
        orb.Mood = mood;
        orb.Level = model.MicrophoneLevel;
        status.Text = InterviewerTile.Describe(mood);
        var line = model.CaptionsShown ? model.Caption : null;
        caption.Opacity = line is null ? 0 : 1;
        caption.IsHitTestVisible = line is not null;
        if (line is { } l)
        {
            caption.Update(l.Text, model.Snapshot.Interviewer != InterviewerState.Speaking, model.Snapshot.HeardOfLine);
            if (l.Id != lineID) AutomationProperties.SetName(caption, $"Caption: {l.Text}");
        }
        lineID = line?.Id;
    }
}
