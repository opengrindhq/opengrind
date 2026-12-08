// Ported whole but for Apple's recogniser, which Windows doesn't have (its row says so), and the models Windows has no files for (their rows say so).
// The pane draws itself again when a model lands, as SwiftUI does for what it reads.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings → Voice & turn-taking: the interviewer's voice (with a sample), cloned voices, which recogniser transcribes your turns, turn-taking, and your
/// words.
public sealed class VoiceSettingsView : SettingsPaneBody
{
    /// This pane's claim on Add a voice.
    private readonly Guid hostID = Guid.NewGuid();

    public VoiceSettingsView(AppModel app) : base(app)
    {
        var downloads = app.SpeechDownloads;
        downloads.PropertyChanged += Changed;
        // The disk may have changed since it was last looked at (`RecognizerSection`'s task on the Mac).
        _ = downloads.Refresh();
    }

    public override void Release() => App.SpeechDownloads.PropertyChanged -= Changed;

    /// A model landed or went: the Live transcript section, and which notes show.
    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SpeechDownloads.Downloaded)) Rebuild();
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        var downloads = App.SpeechDownloads;
        var voice = App.Settings.Voice;
        var interviewer = App.Settings.Interview.InterviewerName;
        var engine = MenuPicker.Make("Engine", voice.Engine, Enum.GetValues<VoiceEngine>(), e => e.DisplayName, picked =>
        {
            App.UpdateSettings(p =>
            {
                p.Voice.Engine = picked;
                p.Voice = VoiceCatalog.KeepingVoice(p.Voice, p.ClonedVoices);
            });
            Rebuild();
        });
        var chooser = new VoiceDropdown(voice, App.Settings.ClonedVoices, id => { App.UpdateSettings(p => p.Voice.Voice = id); Rebuild(); }, () => App.PresentAddVoice(hostID));
        var speed = MenuPicker.Make("Interview speaking speed", App.Settings.SpeakingSpeed, Enum.GetValues<SpeakingSpeed>(), s => s.DisplayName,
            picked => App.UpdateSettings(p => p.SpeakingSpeed = picked));
        var sampleLine = $"“{VoiceSamplePlayer.Sentences(interviewer)[0].TrimEnd('.')}…”";
        // What to know about the voice's sample sits with the footer: a row with nothing to say would be an empty one.
        var footer = new StackPanel { Spacing = 6 };
        footer.Children.Add(new VoiceSampleNotes(App.VoiceSample, downloads, voice));
        footer.Children.Add(SettingsSection.FooterText(
            "PocketTTS starts speaking soonest and can speak in your own voices. The speaking speed is for interviews; a lesson has its own speed control in the room."));
        yield return new SettingsSection("Interviewer voice",
        [
            SettingsRows.Labeled("Engine", engine),
            SettingsRows.Labeled("Voice", chooser),
            SettingsRows.Labeled("Interview speaking speed", speed),
            SettingsRows.Labeled(SettingsRows.Label("Sample", sampleLine),
                new VoiceSampleButton(App.VoiceSample, voice, interviewer, App.CanPlayVoiceSample, "Not during an interview")),
        ], footer);

        yield return ClonedVoices();
        foreach (var section in Recognizer(downloads)) yield return section;

        var steps = Enum.GetValues<TurnTakingSensitivity>();
        var describe = SettingsSection.FooterText($"{App.Settings.TurnTaking.DisplayName}: {App.Settings.TurnTaking.PlainDescription}");
        var slider = new SettingsSlider(steps.Length, Array.IndexOf(steps, App.Settings.TurnTaking), "Patient", "Snappy", index =>
        {
            App.UpdateSettings(p => p.TurnTaking = steps[index]);
            describe.Text = $"{steps[index].DisplayName}: {steps[index].PlainDescription}";
        }, "Sensitivity");
        yield return new SettingsSection("Turn-taking", SettingsRows.Labeled(SettingsRows.Label("Sensitivity"), slider, stretch: true), describe);

        yield return HearingSection.Make(App, Rebuild);

        var count = SettingsSection.FooterText("");
        void Count(int words) => count.Text =
            $"Names, libraries or terms speech recognition gets wrong, one per line. The interviewer is told them, so it reads a near miss as the word you meant. {words} of {SpeechVocabulary.MaximumDictionaryCount}.";
        Count(App.Settings.Recognition.Dictionary.Count);
        yield return new SettingsSection("Your words", new SpeechDictionaryEditor(App.Settings.Recognition.Dictionary, words =>
        {
            App.UpdateSettings(p => p.Recognition.Dictionary = words);
            Count(words.Count);
        }), count);
    }

    // Cloned voices

    /// "Your voices": each cloned voice with Use, Rename and Delete, and Add a voice, whose sheet this section presents.
    private SettingsSection ClonedVoices()
    {
        var rows = new List<UIElement>();
        foreach (var voice in App.Settings.ClonedVoices) rows.Add(ClonedVoiceRow(voice));
        var add = new OpenGrindButton(OpenGrindButton.Label("plus", "Add a voice…", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular), OpenGrindButton.Kind.Secondary) { IsEnabled = App.AddVoice is null };
        add.Click += (_, _) => App.PresentAddVoice(hostID);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (App.Settings.ClonedVoices.Count == 0)
        {
            var none = Ui.Text("None yet", 12.5, Palette.Label3);
            none.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(none);
        }
        Grid.SetColumn(add, 1);
        row.Children.Add(add);
        rows.Add(row);
        return new SettingsSection("Your voices", rows,
            SettingsSection.FooterText("The interviewer can talk in a voice made from 5 to 10 seconds of someone speaking. It is made on this PC and nothing is uploaded. Only use a voice you have permission to use."));
    }

    private UIElement ClonedVoiceRow(ClonedVoice voice)
    {
        var inUse = App.Settings.Voice.CloneID == voice.Id;
        var clipExists = App.ClonedVoiceClipExists(voice);
        var chip = new Border
        {
            Width = 30, Height = 30, CornerRadius = new CornerRadius(8), Background = Palette.AccentTint, Child = Ui.Image("waveform", 13, Palette.AccentText), VerticalAlignment = VerticalAlignment.Center,
        };
        var name = Ui.Text(voice.Name, 13, Palette.Label, FontWeights.Medium);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        var head = Ui.Row(7, name);
        if (inUse)
        {
            var badge = Ui.Text("In use", 10, Palette.AccentText, FontWeights.SemiBold);
            badge.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(new Border { Height = 18, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(9), Background = Palette.AccentTint, Child = badge });
        }
        var text = Ui.Column(2, head);
        if (clipExists)
        {
            var details = new List<string> { $"Cloned {Ago.Day(voice.Created).ToLowerInvariant()}" };
            if (voice.Seconds is { } seconds) details.Add($"{Format.ClipLength(seconds)} of speech");
            text.Children.Add(new MiddotFlow(details, Palette.Label3, 11.5));
        }
        else
        {
            var missing = Ui.Text("Its recording is missing, so interviews use Alba instead. Delete it and add it again.", 11.5, Palette.Warning);
            missing.TextWrapping = TextWrapping.Wrap;
            text.Children.Add(missing);
        }
        text.VerticalAlignment = VerticalAlignment.Center;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        if (!inUse && clipExists)
        {
            var use = new OpenGrindButton(OpenGrindButton.Words("Use", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            use.Help($"Make {voice.Name} the interviewer's voice");
            use.Click += (_, _) => { App.UpdateSettings(p => p.Voice = VoiceSettings.CloneVoice(voice.Id)); Rebuild(); };
            buttons.Children.Add(use);
        }
        var rename = new IconButton("pencil", $"Rename {voice.Name}", () => AskName(voice), help: "Rename", size: 26, iconSize: 12);
        var delete = new IconButton("trash", $"Delete {voice.Name}", () => AskDelete(voice, inUse), help: "Delete", size: 26, iconSize: 12);
        buttons.Children.Add(rename);
        buttons.Children.Add(delete);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(text, 1);
        Grid.SetColumn(buttons, 2);
        row.Children.Add(chip);
        row.Children.Add(text);
        row.Children.Add(buttons);
        return row;
    }

    private async void AskName(ClonedVoice voice)
    {
        if (App.XamlRoot is not { } root) return;
        var field = new TextBox { Text = voice.Name, PlaceholderText = "Name", MinWidth = 260 };
        var dialog = new ContentDialog
        {
            XamlRoot = root, Title = "Rename voice", Content = field, PrimaryButtonText = "Rename", CloseButtonText = "Cancel", DefaultButton = ContentDialogButton.Primary,
            RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            App.RenameClonedVoice(voice.Id, field.Text);
            Rebuild();
        }
    }

    private async void AskDelete(ClonedVoice voice, bool inUse)
    {
        if (App.XamlRoot is not { } root) return;
        var dialog = new ContentDialog
        {
            XamlRoot = root, Title = $"Delete “{voice.Name}”?",
            Content = inUse ? "Its recording is deleted from this PC. The interviewer goes back to Alba, the default voice." : "Its recording is deleted from this PC.",
            PrimaryButtonText = "Delete", CloseButtonText = "Cancel", DefaultButton = ContentDialogButton.Close,
            RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            App.DeleteClonedVoice(voice.Id);
            Rebuild();
        }
    }

    // Speech recognition

    /// Which recogniser transcribes each finished turn: a row per choice with its download size and state. The streaming model that gives live partials isn't
    /// a choice, so it shows only until it is downloaded.
    private IEnumerable<SettingsSection> Recognizer(SpeechDownloads downloads)
    {
        var choice = downloads.ExpectedRecognizer(App.Settings.Recognition);
        var selected = App.Settings.Recognition.Model;
        var rows = new List<UIElement>();
        foreach (var recognizer in Enum.GetValues<TurnRecognizer>())
        {
            rows.Add(RecognizerRow(recognizer, recognizer == selected, downloads));
        }
        if (FallbackReason(choice, downloads) is { } reason)
        {
            var note = Ui.Text(reason, 12, Palette.Label2);
            note.TextWrapping = TextWrapping.Wrap;
            rows.Add(Ui.Row(8, Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning), note));
        }
        yield return new SettingsSection("Speech recognition", rows);
        if (!downloads.IsDownloaded(ModelManager.Model.StreamingASR))
        {
            yield return new SettingsSection("Live transcript",
                SettingsRows.Labeled("Your words as you speak", new ModelDownloadControl(downloads, ModelManager.Model.StreamingASR)));
        }
    }

    /// Why the recogniser in Settings isn't the one that will transcribe: not downloaded (the Mac's words), or not on Windows at all.
    private static string? FallbackReason(RecognizerChoice choice, SpeechDownloads downloads)
    {
        if (choice.FallbackReason is not { } reason) return null;
        var missing = choice.Requested.Model is { } model && !downloads.IsAvailable(model);
        if (choice.Requested != TurnRecognizer.Apple && !missing) return reason;
        return choice.Recognizer is { } stand
            ? $"{choice.Requested.DisplayName} isn't on Windows yet, so {stand.DisplayName} transcribes your turns."
            : $"{choice.Requested.DisplayName} isn't on Windows yet, and no other recogniser is downloaded.";
    }

    private UIElement RecognizerRow(TurnRecognizer recognizer, bool selected, SpeechDownloads downloads)
    {
        var mark = RadioMark(selected);
        mark.VerticalAlignment = VerticalAlignment.Top;
        mark.Margin = new Thickness(0, 1, 0, 0);
        var name = Ui.Text(recognizer.DisplayName, 13, Palette.Label, FontWeights.Medium);
        var title = Ui.Row(7, name);
        if (recognizer == TurnRecognizer.Recommended) title.Children.Add(new RecommendedBadge());
        foreach (var child in title.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        var summary = Ui.Text(recognizer.Summary, 11.5, recognizer == TurnRecognizer.Apple ? Palette.Warning : Palette.Label2);
        summary.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(3, title, summary);
        var choose = new PlainButton { HorizontalContentAlignment = HorizontalAlignment.Stretch };
        var inner = new Grid { ColumnSpacing = 11, Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(column, 1);
        inner.Children.Add(mark);
        inner.Children.Add(column);
        choose.Content = inner;
        choose.Click += (_, _) => { App.UpdateSettings(p => p.Recognition.Model = recognizer); Rebuild(); };
        AutomationProperties.SetName(choose, recognizer.DisplayName);
        choose.Help(selected ? "In use for new interviews" : $"Use {recognizer.DisplayName} for new interviews");
        // Apple's recogniser is macOS's own: Windows has no twin of it.
        var status = recognizer.Model is { } model
            ? (FrameworkElement)new ModelDownloadControl(downloads, model)
            : Ui.Text("Not on this PC", 11.5, Palette.Label3);
        status.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(status, 1);
        row.Children.Add(choose);
        row.Children.Add(status);
        return row;
    }

    /// A radio button's mark: a ring, filled with the accent and a white dot when selected.
    private static FrameworkElement RadioMark(bool selected)
    {
        var grid = new Grid { Width = 16, Height = 16 };
        grid.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse
        {
            Width = 16, Height = 16, Fill = selected ? Palette.AccentGradient : Palette.Sunken, Stroke = selected ? null : Palette.Line2, StrokeThickness = selected ? 0 : 1,
        });
        if (selected) grid.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 6, Height = 6, Fill = Palette.OnAccent });
        return grid;
    }
}

/// The user's dictionary as text, one word or phrase per line (commas work too). The text is kept as typed; the cleaned list
/// (`SpeechVocabulary.ParseDictionary`) is what's saved.
public sealed partial class SpeechDictionaryEditor : UserControl
{
    public SpeechDictionaryEditor(List<string> words, Action<List<string>> changed)
    {
        var box = new TextBox
        {
            AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 72, MaxHeight = 140, Text = string.Join("\n", words), FontSize = 13,
            FontFamily = Typefaces.Ui(13), PlaceholderText = "Dijkstra\nfunctools\nyour name", BorderThickness = new Thickness(0), Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent),
            Foreground = Palette.Label, PlaceholderForeground = Palette.Prompt, Padding = new Thickness(0),
        };
        foreach (var state in new[] { "", "PointerOver", "Focused", "Disabled" })
        {
            box.Resources[$"TextControlBackground{state}"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            box.Resources[$"TextControlBorderBrush{state}"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            box.Resources[$"TextControlForeground{state}"] = Palette.Label;
            box.Resources[$"TextControlPlaceholderForeground{state}"] = Palette.Prompt;
        }
        box.Resources["TextControlBorderThemeThicknessFocused"] = new Thickness(0);
        AutomationProperties.SetName(box, "Your words, one per line");
        box.TextChanged += (_, _) =>
        {
            var parsed = SpeechVocabulary.ParseDictionary(box.Text);
            if (!parsed.SequenceEqual(words))
            {
                words = parsed;
                changed(parsed);
            }
        };
        Content = box;
        IsTabStop = false;
    }
}
