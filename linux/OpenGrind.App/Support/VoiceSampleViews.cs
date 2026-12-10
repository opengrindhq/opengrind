using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Play sample" -> "Loading voice…" -> "Stop": the interviewer's opening line in `voice`.
public sealed class VoiceSampleButton : UserControl
{
    private readonly VoiceSamplePlayer player;
    private readonly VoiceSettings voice;
    private readonly string interviewer;
    private readonly bool enabled;
    private readonly string? disabledReason;
    private VoiceSamplePlayer.PhaseType? drawn;
    private static readonly Dictionary<VoiceSamplePlayer, List<VoiceSampleButton>> onScreen = [];

    public VoiceSampleButton(VoiceSamplePlayer player, VoiceSettings voice, string interviewer, bool enabled = true, string? disabledReason = null)
    {
        this.player = player;
        this.voice = voice;
        this.interviewer = interviewer;
        this.enabled = enabled;
        this.disabledReason = disabledReason;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            player.PropertyChanged -= Changed;
            player.PropertyChanged += Changed;
            if (!onScreen.TryGetValue(player, out var buttons)) onScreen[player] = buttons = [];
            if (!buttons.Contains(this)) buttons.Add(this);
            if (!enabled && player.IsBusy(voice)) player.Stop();
            Draw();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            player.PropertyChanged -= Changed;
            if (onScreen.TryGetValue(player, out var buttons))
            {
                buttons.Remove(this);
                if (buttons.Count == 0) onScreen.Remove(player);
            }
            Dispatcher.UIThread.Post(() =>
            {
                if (player.IsBusy(voice) && !(onScreen.GetValueOrDefault(player)?.Any(b => b.voice == voice && b.enabled) ?? false)) player.Stop();
            });
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(VoiceSamplePlayer.Phase) or nameof(VoiceSamplePlayer.Current))) return;
        if (Dispatcher.UIThread.CheckAccess()) Draw();
        else Dispatcher.UIThread.Post(Draw);
    }

    private void Draw()
    {
        var phase = player.PhaseFor(voice);
        if (drawn == phase) return;
        drawn = phase;
        Control icon;
        string words;
        switch (phase)
        {
            case VoiceSamplePlayer.PhaseType.Loading:
                icon = new ProgressRing(0.65) { Width = 12, Height = 12 };
                words = "Loading voice…";
                break;
            case VoiceSamplePlayer.PhaseType.Playing:
                var speaker = Ui.Image("speaker.wave.2.fill", 11, Palette.AccentText);
                speaker.FontWeight = FontWeight.SemiBold;
                icon = speaker;
                words = "Stop";
                break;
            default:
                var play = Ui.Image("play.fill", 9.5, OpenGrindButton.InkFor(OpenGrindButton.Kind.Secondary));
                play.FontWeight = FontWeight.Bold;
                icon = play;
                words = "Play sample";
                break;
        }
        var label = Ui.Row(5, icon, OpenGrindButton.Words(words, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small));
        label.MinWidth = 108;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { IsEnabled = enabled };
        var help = enabled ? Help(phase) : disabledReason ?? "";
        if (help.Length > 0) button.Help(help);
        AutomationProperties.SetName(button, phase == VoiceSamplePlayer.PhaseType.Idle ? "Play a sample of the interviewer's voice" : "Stop the sample");
        button.Click += (_, _) => player.Toggle(voice, interviewer);
        Content = button;
    }

    private string Help(VoiceSamplePlayer.PhaseType phase) => phase switch
    {
        VoiceSamplePlayer.PhaseType.Idle => $"Hear how {(interviewer.Length == 0 ? "the interviewer" : interviewer)} opens an interview in this voice",
        VoiceSamplePlayer.PhaseType.Loading => "Loading the voice; press to cancel",
        _ => "Stop the sample",
    };
}

/// What to know about a voice before trusting its sample: its model isn't downloaded, the latest sample fell back or failed, or demo silence.
public sealed class VoiceSampleNotes : UserControl
{
    private readonly VoiceSamplePlayer player;
    private readonly SpeechDownloads? downloads;
    private readonly VoiceSettings voice;
    private readonly bool offersDownload;

    public VoiceSampleNotes(VoiceSamplePlayer player, SpeechDownloads? downloads, VoiceSettings voice, bool offersDownload = true)
    {
        this.player = player;
        this.downloads = downloads;
        this.voice = voice;
        this.offersDownload = offersDownload;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            player.PropertyChanged -= Changed;
            player.PropertyChanged += Changed;
            if (downloads is not null)
            {
                downloads.PropertyChanged -= Changed;
                downloads.PropertyChanged += Changed;
            }
            Draw();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            player.PropertyChanged -= Changed;
            if (downloads is not null) downloads.PropertyChanged -= Changed;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(VoiceSamplePlayer.Phase) or nameof(VoiceSamplePlayer.Current) or nameof(VoiceSamplePlayer.Note)
            or nameof(VoiceSamplePlayer.Last) or nameof(SpeechDownloads.Downloaded))) return;
        if (Dispatcher.UIThread.CheckAccess()) Draw();
        else Dispatcher.UIThread.Post(Draw);
    }

    private ModelManager.Model? MissingModel =>
        downloads is not null && SpeechStack.TtsModel(voice.Engine) is { } model && !downloads.IsDownloaded(model) ? model : null;

    private void Draw()
    {
        var note = player.NoteFor(voice);
        var notice = player.IsBusy(voice) ? player.Notice : null;
        var missing = MissingModel;
        if (missing is null && note is null && notice is null)
        {
            Content = null;
            return;
        }
        var column = Ui.Column(6);
        if (missing is { } model && downloads is not null)
        {
            var available = downloads.IsAvailable(model);
            var words = Wrapped(available
                ? $"{voice.Engine.DisplayName} isn't downloaded yet; samples use the built-in system voice, which sounds flat and robotic, until it is."
                : $"{voice.Engine.DisplayName} isn't on Linux yet; samples use the system voice.");
            if (available && offersDownload)
            {
                var row = new Grid { ColumnSpacing = 10 };
                row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                row.Children.Add(words);
                var control = new ModelDownloadControl(downloads, model) { VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(control, 1);
                row.Children.Add(control);
                column.Children.Add(row);
            }
            else
            {
                column.Children.Add(words);
            }
        }
        else if (note is not null)
        {
            column.Children.Add(Wrapped(note));
        }
        if (notice is not null) column.Children.Add(Ui.Text(notice, 11.5, Palette.Label3));
        Content = column;
    }

    private static TextBlock Wrapped(string text)
    {
        var words = Ui.Text(text, 11.5, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        return words;
    }
}

/// A model's download: a Download button with the size, its progress, or why it failed.
public sealed class ModelDownloadControl : UserControl
{
    private readonly SpeechDownloads downloads;
    private readonly ModelManager.Model model;

    public ModelDownloadControl(SpeechDownloads downloads, ModelManager.Model model)
    {
        this.downloads = downloads;
        this.model = model;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            downloads.PropertyChanged -= Changed;
            downloads.PropertyChanged += Changed;
            Draw();
        };
        DetachedFromVisualTree += (_, _) => downloads.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(SpeechDownloads.Statuses) or nameof(SpeechDownloads.Downloaded))) return;
        if (Dispatcher.UIThread.CheckAccess()) Draw();
        else Dispatcher.UIThread.Post(Draw);
    }

    private void Draw()
    {
        var downloaded = downloads.IsDownloaded(model);
        switch (downloads.StatusOf(model))
        {
            case ModelManager.Status.Downloading downloading:
                Content = downloading.Progress is { } progress
                    ? Ui.Row(8, new FillBar(progress, 4) { Width = 70, VerticalAlignment = VerticalAlignment.Center },
                        Centred(Ui.Text($"{(int)(progress * 100)}%", 11, Palette.Label3, mono: true)))
                    : Ui.Row(8, Ring(), Centred(Ui.Text("Downloading…", 11.5, Palette.Label3)));
                break;
            case ModelManager.Status.Loading:
                Content = Ui.Row(6, Ring(), Centred(Ui.Text("Preparing…", 11.5, Palette.Label3)));
                break;
            case ModelManager.Status.Failed failed when !downloaded:
                var retry = new OpenGrindButton(OpenGrindButton.Words("Retry", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                    OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                retry.Help($"The download failed: {DownloadProblem.Scrubbed(failed.Message)}");
                retry.Click += (_, _) => downloads.Download(model);
                Content = retry;
                break;
            default:
                if (downloaded)
                {
                    var tick = Ui.Image("checkmark", 11, Palette.Label3);
                    tick.FontWeight = FontWeight.Medium;
                    Content = Ui.Row(5, tick, Centred(Ui.Text("Downloaded", 11.5, Palette.Label3, FontWeight.Medium)));
                }
                else if (!downloads.IsAvailable(model))
                {
                    Content = Ui.Text("Not on Linux yet", 11.5, Palette.Label3, FontWeight.Medium);
                }
                else
                {
                    var download = new OpenGrindButton(
                        OpenGrindButton.Words($"Download · {SpeechDownloads.Size(model)}", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                        OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                    download.Click += (_, _) => downloads.Download(model);
                    Content = download;
                }
                break;
        }
    }

    private static Control Ring() => new ProgressRing(0.65) { Width = 12, Height = 12 };

    private static Control Centred(Control element)
    {
        element.VerticalAlignment = VerticalAlignment.Center;
        return element;
    }
}
