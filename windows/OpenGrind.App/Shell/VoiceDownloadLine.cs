using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The voice download at the foot of the sidebar, above the update status: its percentage and a thin bar while it runs, "Voice ready" for a few
/// seconds when it lands, "Voice download stopped" and Retry when it fails, with why in the tooltip. Each fits on one line at the sidebar's
/// narrowest: the sidebar measures the longest (`Widest`) while the line shows. The sidebar shows it only while there is something to say
/// (`SpeechDownloads.Voice` isn't `Idle`). A click opens Settings → Voice, where each model shows on its own.
public sealed partial class VoiceDownloadLine : UserControl
{
    private readonly SpeechDownloads downloads;
    private readonly Action openSettings;

    public VoiceDownloadLine(SpeechDownloads downloads, Action openSettings)
    {
        this.downloads = downloads;
        this.openSettings = openSettings;
        Padding = new Thickness(2, 10, 2, 0);
        IsTabStop = false;
        Show();
        Loaded += (_, _) =>
        {
            downloads.PropertyChanged -= Changed;
            downloads.PropertyChanged += Changed;
            Show();
        };
        Unloaded += (_, _) => downloads.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SpeechDownloads.Voice)) Show();
    }

    private void Show()
    {
        switch (downloads.Voice)
        {
            case SpeechDownloads.VoiceState.Downloading downloading:
                var progress = downloading.Progress;
                var bar = new FillBar(progress.Fraction, 3) { Margin = new Thickness(18, 0, 4, 0) };
                var running = new PlainButton { Content = Ui.Column(5, Label($"Voice download {progress.PercentText}", "arrow.down.circle", Palette.Label3), bar) };
                running.Help($"Downloading {progress.BytesText}. Open Settings → Voice.");
                AutomationProperties.SetName(running, $"Voice download, {progress.PercentText}, {progress.BytesText}");
                running.Click += (_, _) => openSettings();
                Content = running;
                break;
            case SpeechDownloads.VoiceState.Finished:
                var ready = new PlainButton { Content = Label("Voice ready", "checkmark.circle.fill", Palette.Positive) };
                ready.Help("The voice models are on this PC. Open Settings → Voice.");
                AutomationProperties.SetName(ready, "Voice ready");
                ready.Click += (_, _) => openSettings();
                Content = ready;
                break;
            case SpeechDownloads.VoiceState.Failed failed:
                var problem = failed.Problem;
                var stopped = new PlainButton { Content = Label(StoppedText, "exclamationmark.triangle.fill", Palette.Warning) };
                stopped.Help(problem.Detail.Length == 0 ? problem.Message : $"{problem.Message}\n{problem.Detail}");
                AutomationProperties.SetName(stopped, $"{StoppedText}. {problem.Message}");
                stopped.Click += (_, _) => openSettings();
                var retry = Retry(downloads.RetryVoice);
                AutomationProperties.SetHelpText(retry, "Tries the voice download again");
                var line = new Grid { ColumnSpacing = 6 };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.Children.Add(stopped);
                Grid.SetColumn(retry, 1);
                line.Children.Add(retry);
                Content = line;
                break;
            default:
                Content = null;
                break;
        }
    }

    private const string StoppedText = "Voice download stopped";

    /// The longest line it shows, for the sidebar to measure (its narrowest width fits it).
    public static FrameworkElement Widest
    {
        get
        {
            var line = new Grid { ColumnSpacing = 6, Padding = new Thickness(2, 0, 2, 0) };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.Children.Add(Label(StoppedText, "exclamationmark.triangle.fill", Palette.Warning));
            var retry = Retry(() => { });
            Grid.SetColumn(retry, 1);
            line.Children.Add(retry);
            return line;
        }
    }

    private static PlainButton Retry(Action action)
    {
        var words = Ui.Text("Retry", 11.5, Palette.AccentText, FontWeights.SemiBold);
        words.TextWrapping = TextWrapping.NoWrap;
        var button = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, "Retry");
        Hover.Track(button, (hovering, pressed) => words.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
        return button;
    }

    private static FrameworkElement Label(string text, string symbol, Microsoft.UI.Xaml.Media.Brush color)
    {
        var glyph = Ui.Image(symbol, 11, color);
        glyph.FontWeight = FontWeights.SemiBold;
        glyph.Width = 12;
        var words = Ui.Text(text, 11.5, Palette.Label3, FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(6, glyph, words);
        row.Padding = new Thickness(0, 2, 0, 2);
        return row;
    }
}
