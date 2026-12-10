using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Add a voice: record or upload a clip, name it, clone it, hear a sample, save.
public sealed class AddVoiceSheet : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly AddVoiceModel model;
    private readonly Action close;
    private readonly Control choosing;

    public AddVoiceSheet(AppModel app, AddVoiceModel model, Action close)
    {
        this.app = app;
        this.model = model;
        this.close = close;
        var title = new TextBlock { Text = "Add a voice", Foreground = Palette.Label };
        Font.Display(title, 24, FontWeight.Bold);
        var lead = Ui.Text("The interviewer can speak in a voice cloned from 5 to 10 seconds of clear speech. PocketTTS makes it on this computer; nothing is uploaded.", 13, Palette.Label2);
        lead.TextWrapping = TextWrapping.Wrap;
        var head = Ui.Column(4, title, lead);
        head.Margin = new Thickness(32, 26, 32, 16);

        choosing = Choosing();
        var body = new Live(Body, [model], name => name == nameof(AddVoiceModel.Stage));
        var grid = new Grid { Width = 620, Height = 680, Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Grid.SetRow(body, 1);
        var foot = new Live(Footer, [model], name => name is nameof(AddVoiceModel.Stage) or nameof(AddVoiceModel.CanClone));
        Grid.SetRow(foot, 2);
        grid.Children.Add(head);
        grid.Children.Add(body);
        grid.Children.Add(foot);
        Content = grid;
        Focusable = false;
    }

    private Control Body() => model.Stage switch
    {
        AddVoiceModel.StageType.Cloning cloning => Scrolled(Cloning(cloning.Step, model.TrimmedName)),
        AddVoiceModel.StageType.Preview preview => Scrolled(Preview(preview.Voice)),
        AddVoiceModel.StageType.Failed failed => Scrolled(Failed(failed.Message)),
        _ => choosing,
    };

    private static Control Scrolled(Control content) =>
        new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalAlignment = VerticalAlignment.Stretch };

    private Control Choosing()
    {
        var column = new StackPanel { Spacing = 16, Margin = new Thickness(32, 0, 32, 20) };
        var track = ChoiceTrack.Make(Enum.GetValues<AddVoiceModel.SourceType>(), model.Source, source => model.Source = source, AddVoiceModel.Title);
        column.Children.Add(track);
        column.Children.Add(Card(new Live(() => model.Source == AddVoiceModel.SourceType.Record ? RecordPane() : UploadPane(), [model],
            name => name == nameof(AddVoiceModel.Source))));
        var tipWords = Ui.Text("Best: one speaker in a quiet room, at a steady, natural pace, 5 to 10 seconds. No music, no echo, no other voices.", 12, Palette.Label3);
        tipWords.TextWrapping = TextWrapping.Wrap;
        tipWords.MaxWidth = 520;
        var tip = Ui.Row(8, Ui.Image("lightbulb", 12, Palette.Label3), tipWords);
        column.Children.Add(tip);
        var name = new PromptedField("Name", "Name") { Width = 260 };
        name.Box.Text = model.Name;
        name.Box.TextChanged += (_, _) => model.Name = name.Box.Text ?? "";
        column.Children.Add(Card(SettingsRows.Labeled("Name", name)));
        return new ScrollViewer { Content = column, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private Control RecordPane()
    {
        var recorder = model.Recorder;
        var script = Ui.Text(AddVoiceModel.Script, 15, Palette.Label);
        script.TextWrapping = TextWrapping.Wrap;
        script.LineHeight = 15 * 1.19 + 4;
        var column = new StackPanel { Spacing = 14 };
        column.Children.Add(new SectionLabel("Read this aloud"));
        column.Children.Add(script);
        column.Children.Add(Hairline.Make());
        column.Children.Add(new Live(() =>
        {
            var controls = RecordControls(recorder);
            controls.MinHeight = 34;
            var rows = new StackPanel { Spacing = 14 };
            rows.Children.Add(controls);
            if (recorder.Phase == VoiceRecorder.PhaseType.Recording)
                rows.Children.Add(new Live(() => new ThinBar(recorder.Elapsed / recorder.Limit, Palette.End), [recorder], name => name == nameof(VoiceRecorder.Elapsed)));
            else if (recorder.Recording is not null) rows.Children.Add(new ThinBar(recorder.Elapsed / recorder.Limit, Palette.AccentColor));
            if (recorder.Problem is { } problem) rows.Children.Add(ProblemLine(problem));
            return rows;
        }, [recorder, model], name => name is nameof(VoiceRecorder.Phase) or nameof(VoiceRecorder.Recording) or nameof(VoiceRecorder.Problem) or nameof(AddVoiceModel.Playing)));
        return column;
    }

    private Control RecordControls(VoiceRecorder recorder)
    {
        var row = new Grid { ColumnSpacing = 12 };
        var items = new List<(Control Item, bool Fill)>();
        switch (recorder.Phase)
        {
            case VoiceRecorder.PhaseType.Idle:
                var record = new OpenGrindButton(OpenGrindButton.Label("mic", "Record", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
                record.Click += async (_, _) => await recorder.Record();
                var how = Ui.Text("Up to 10 seconds; it stops by itself. The microphone is on only while recording.", 12, Palette.Label3);
                how.TextWrapping = TextWrapping.Wrap;
                items.Add((record, false));
                items.Add((how, true));
                break;
            case VoiceRecorder.PhaseType.Asking:
                items.Add((Ui.Spinner(16), false));
                items.Add((Ui.Text("Asking for the microphone…", 12.5, Palette.Label2), true));
                break;
            case VoiceRecorder.PhaseType.Recording:
                items.Add((new RecordingDot(), false));
                items.Add((Ui.Text("Recording", 13, Palette.Label, FontWeight.Medium), false));
                items.Add((new Live(() => new LevelMeterBars(recorder.Level, Palette.AccentText), [recorder], name => name == nameof(VoiceRecorder.Level))
                    { HorizontalAlignment = HorizontalAlignment.Left }, true));
                items.Add((new Live(() => Ui.Text($"{(int)Math.Ceiling(recorder.Remaining)} s left", 12, Palette.Label2, mono: true), [recorder],
                    name => name == nameof(VoiceRecorder.Elapsed)), false));
                var stop = new OpenGrindButton(OpenGrindButton.Words("Stop", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                stop.Click += (_, _) => recorder.Stop();
                items.Add((stop, false));
                break;
            default:
                if (recorder.Recording is not null)
                {
                    items.Add((PlayButton(model.Playing == AddVoiceModel.SourceType.Record, "Play"), false));
                    items.Add((Ui.Text($"{recorder.Elapsed:0.0} s recorded", 12, Palette.Label2, mono: true), false));
                    if (recorder.IsUsable) items.Add((Ui.Image("checkmark.circle.fill", 13, Palette.Positive), false));
                }
                var again = new OpenGrindButton(OpenGrindButton.Label("arrow.clockwise", recorder.Recording is null ? "Try again" : "Record again", OpenGrindButton.Kind.Secondary,
                    OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
                again.Click += async (_, _) =>
                {
                    model.StopPlayback();
                    await recorder.Record();
                };
                items.Add((new Grid { Width = 8 }, true));
                items.Add((again, false));
                break;
        }
        for (var i = 0; i < items.Count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition(items[i].Fill ? new GridLength(1, GridUnitType.Star) : GridLength.Auto));
            items[i].Item.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(items[i].Item, i);
            row.Children.Add(items[i].Item);
        }
        return row;
    }

    private Control UploadPane() => new Live(() =>
    {
        var column = new StackPanel { Spacing = 14 };
        if (model.Upload is { } upload) column.Children.Add(Chosen(upload)); else column.Children.Add(DropZone());
        column.Children.Add(new Live(() => model.ClipProblem is { } problem ? ProblemLine(problem) : new Grid(), [model],
            name => name is nameof(AddVoiceModel.ClipProblem) or nameof(AddVoiceModel.Source)));
        return column;
    }, [model], name => name is nameof(AddVoiceModel.Upload) or nameof(AddVoiceModel.IsReadingFile));

    private Control DropZone()
    {
        var zone = new Border
        {
            MinHeight = 170,
            CornerRadius = new CornerRadius(10),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1.2),
        };
        DragDrop.SetAllowDrop(zone, true);
        var inside = new StackPanel { Spacing = 10, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        if (model.IsReadingFile)
        {
            inside.Children.Add(Ui.Spinner(18));
            inside.Children.Add(Ui.Text("Reading the file…", 12.5, Palette.Label2));
        }
        else
        {
            var glyph = Ui.Image("tray.and.arrow.up", 26, Palette.Label3);
            glyph.HorizontalAlignment = HorizontalAlignment.Center;
            inside.Children.Add(glyph);
            inside.Children.Add(Ui.Text("Drop a recording here", 14, Palette.Label, FontWeight.Medium));
            inside.Children.Add(Ui.Text("A WAV file", 12, Palette.Label3));
            var choose = new OpenGrindButton(OpenGrindButton.Words("Choose file…", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 0),
            };
            choose.Click += async (_, _) => await PickFile();
            inside.Children.Add(choose);
        }
        zone.Child = inside;
        zone.AddHandler(DragDrop.DragEnterEvent, (_, _) => { zone.Background = Palette.AccentTint; zone.BorderBrush = Palette.AccentColor; });
        zone.AddHandler(DragDrop.DragLeaveEvent, (_, _) => { zone.Background = Palette.Sunken; zone.BorderBrush = Palette.Line2; });
        zone.AddHandler(DragDrop.DragOverEvent, (_, e) => e.DragEffects = DragDropEffects.Copy);
        zone.AddHandler(DragDrop.DropEvent, async (_, e) =>
        {
            zone.Background = Palette.Sunken;
            zone.BorderBrush = Palette.Line2;
#pragma warning disable CS0618
            var files = e.Data.GetFiles();
#pragma warning restore CS0618
            if (files?.FirstOrDefault()?.TryGetLocalPath() is { Length: > 0 } path) await model.Choose(path);
        });
        return zone;
    }

    private async Task PickFile()
    {
        try
        {
            var provider = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (provider is null) return;
            var patterns = AddVoiceModel.FileTypes.Select(ext => ext.StartsWith('.') ? "*" + ext : ext).ToArray();
            var picked = await provider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Choose a voice recording",
                AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType("WAV audio") { Patterns = patterns }],
            });
            if (picked.FirstOrDefault()?.TryGetLocalPath() is { Length: > 0 } path) await model.Choose(path);
        }
        catch (Exception error)
        {
            Log.Error($"Add a voice: the file picker failed: {error.Message}");
        }
    }

    private Control Chosen(AddVoiceModel.UploadType upload)
    {
        var column = new StackPanel { Spacing = 14 };
        var name = Ui.Text(upload.FileName, 13, Palette.Label, FontWeight.Medium);
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        var length = Ui.Text(Format.ClipLength(upload.Duration), 12, Palette.Label3, mono: true);
        var another = new OpenGrindButton(OpenGrindButton.Words("Choose another…", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        another.Click += async (_, _) => await PickFile();
        var remove = new OpenGrindButton(Ui.Image("xmark", 11, Palette.Label2), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        remove.Click += (_, _) => model.ClearUpload();
        remove.Help("Remove the file");

        var header = new Grid { ColumnSpacing = 10 };
        foreach (var width in new[] { GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto, GridLength.Auto })
            header.ColumnDefinitions.Add(new ColumnDefinition(width));
        var doc = Ui.Image("doc", 13, Palette.Label2);
        Control[] parts = [doc, name, length, another, remove];
        for (var i = 0; i < parts.Length; i++)
        {
            parts[i].VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(parts[i], i);
            header.Children.Add(parts[i]);
        }
        column.Children.Add(header);
        column.Children.Add(new Live(() =>
            new ClipWaveform(upload.Peaks, upload.Duration, model.Window ?? (0, upload.Duration)) { Height = 64 },
            [model], name => name is nameof(AddVoiceModel.Start) or nameof(AddVoiceModel.Upload)));

        if (upload.IsLong)
        {
            var note = Ui.Text("The voice encoder hears 10 seconds at most, so pick the clearest 10: one voice speaking, no music or applause.", 12, Palette.Label2);
            note.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(note);
            var slider = new Slider
            {
                Minimum = 0,
                Maximum = Math.Max(0.1, VoiceClip.LatestStart(upload.Duration)),
                Value = model.Start,
                SmallChange = 0.1,
                LargeChange = 1.0,
                Foreground = Palette.AccentColor,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            slider.ValueChanged += (_, e) => { if (Math.Abs(model.Start - e.NewValue) > 1e-9) model.Start = e.NewValue; };
            AutomationProperties.SetName(slider, "Start of the 10 seconds");
            var range = new Live(() =>
            {
                var window = model.Window ?? (0, upload.Duration);
                var text = Ui.Text($"{window.Lower:0.0}–{window.Upper:0.0} s", 12, Palette.Label2, mono: true);
                text.TextAlignment = TextAlignment.Right;
                return text;
            }, [model], name => name is nameof(AddVoiceModel.Start) or nameof(AddVoiceModel.Upload)) { Width = 92 };
            var pick = new Grid { ColumnSpacing = 12 };
            pick.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            pick.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            pick.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var start = Ui.Text("Start", 12.5, Palette.Label, FontWeight.Medium);
            start.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(slider, 1);
            Grid.SetColumn(range, 2);
            pick.Children.Add(start);
            pick.Children.Add(slider);
            pick.Children.Add(range);
            column.Children.Add(pick);
        }

        column.Children.Add(new Live(() =>
        {
            var row = Ui.Row(10, PlayButton(model.Playing == AddVoiceModel.SourceType.Upload, upload.IsLong ? "Preview these 10 s" : "Play"));
            if (model.ClipProblem is null)
            {
                row.Children.Add(Ui.Image("checkmark.circle.fill", 13, Palette.Positive));
                row.Children.Add(Ui.Text("Ready to clone", 12, Palette.Label3));
            }
            foreach (var child in row.Children.OfType<Control>()) child.VerticalAlignment = VerticalAlignment.Center;
            return row;
        }, [model], name => name is nameof(AddVoiceModel.Playing) or nameof(AddVoiceModel.ClipProblem) or nameof(AddVoiceModel.Upload)));
        return column;
    }

    private static Control Cloning(VoiceCloneStep step, string name)
    {
        var column = new StackPanel { Spacing = 14, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(32, 80, 32, 40) };
        switch (step)
        {
            case VoiceCloneStep.DownloadingEncoder downloading:
                if (downloading.Fraction is { } fraction) column.Children.Add(new ThinBar(fraction, Palette.AccentColor) { Width = 280 });
                else column.Children.Add(Ui.Spinner(24));
                column.Children.Add(Centered(Ui.Text("Downloading the voice encoder", 15, Palette.Label, FontWeight.SemiBold)));
                var percent = downloading.Fraction is { } done ? $"  {(int)(done * 100)}%" : "";
                column.Children.Add(Centered(Ui.Text($"{SpeechDownloads.Size(ModelManager.Model.VoiceEncoder)}, once. Later voices skip this.{percent}", 12.5, Palette.Label2)));
                break;
            default:
                column.Children.Add(Ui.Spinner(24));
                column.Children.Add(Centered(Ui.Text($"Making “{name}”", 15, Palette.Label, FontWeight.SemiBold)));
                column.Children.Add(Centered(Ui.Text("PocketTTS listens to the clip and warms the new voice up: a few seconds.", 12.5, Palette.Label2)));
                break;
        }
        return column;
    }

    private static TextBlock Centered(TextBlock text)
    {
        text.TextAlignment = TextAlignment.Center;
        text.TextWrapping = TextWrapping.Wrap;
        return text;
    }

    private Control Preview(ClonedVoice voice)
    {
        var settings = VoiceSettings.CloneVoice(voice.Id);
        var interviewer = app.Settings.Interview.InterviewerName;
        var card = new StackPanel { Spacing = 14 };
        var seal = Ui.Image("checkmark.seal.fill", 18, Palette.Positive);
        seal.VerticalAlignment = VerticalAlignment.Top;
        var ready = Ui.Text($"“{voice.Name}” is ready", 15, Palette.Label, FontWeight.SemiBold);
        var about = Ui.Text($"Cloned from {voice.Seconds ?? 0:0.0} s of speech. Hear how the interviewer opens in it before you save.", 12, Palette.Label2);
        about.TextWrapping = TextWrapping.Wrap;
        card.Children.Add(Ui.Row(10, seal, Ui.Column(2, ready, about)));
        var line = Ui.Text($"“{VoiceSamplePlayer.Sentences(interviewer)[0]}”", 12, Palette.Label3);
        line.TextTrimming = TextTrimming.CharacterEllipsis;
        line.VerticalAlignment = VerticalAlignment.Center;
        card.Children.Add(Ui.Row(12, new VoiceSampleButton(app.VoiceSample, settings, interviewer, app.CanPlayVoiceSample, "Not during an interview"), line));
        card.Children.Add(new VoiceSampleNotes(app.VoiceSample, null, settings));

        var column = new StackPanel { Spacing = 16, Margin = new Thickness(32, 0, 32, 20) };
        column.Children.Add(Card(card));
        var again = Ui.Text("Not quite right? A cleaner take or another 10 seconds often helps.", 12, Palette.Label3);
        again.VerticalAlignment = VerticalAlignment.Center;
        var back = new OpenGrindButton(OpenGrindButton.Words("Back", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        back.Click += async (_, _) => await model.Back();
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(back, 1);
        row.Children.Add(again);
        row.Children.Add(back);
        column.Children.Add(row);
        var saving = Ui.Text("Saving makes it the interviewer's voice. Change it any time in Settings → Voice or on the setup screen.", 12, Palette.Label3);
        saving.TextWrapping = TextWrapping.Wrap;
        column.Children.Add(saving);
        return column;
    }

    private Control Failed(string message)
    {
        var problem = ProblemLine(message);
        var back = new OpenGrindButton(OpenGrindButton.Words("Back", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        back.Click += async (_, _) => await model.Back();
        var column = new StackPanel { Margin = new Thickness(32, 0, 32, 20) };
        column.Children.Add(Card(Ui.Column(12, problem, back)));
        return column;
    }

    private static Control ProblemLine(string text)
    {
        var words = Ui.Text(text, 12.5, Palette.Negative);
        words.TextWrapping = TextWrapping.Wrap;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var mark = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative);
        mark.VerticalAlignment = VerticalAlignment.Top;
        mark.Margin = new Thickness(0, 2, 0, 0);
        Grid.SetColumn(words, 1);
        row.Children.Add(mark);
        row.Children.Add(words);
        return row;
    }

    private Control PlayButton(bool isPlaying, string title)
    {
        var button = new OpenGrindButton(OpenGrindButton.Label(isPlaying ? "stop.fill" : "play.fill", isPlaying ? "Stop" : title, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        button.Click += (_, _) => model.TogglePlayback();
        return button;
    }

    private static Border Card(Control content) => new()
    {
        Background = Palette.Card,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Padding = new Thickness(16),
        Child = content,
    };

    private Control Footer()
    {
        var hand = Ui.Image("hand.raised", 12, Palette.Label2);
        var note = Ui.Text("Only use a voice you have permission to use.", 12, Palette.Label2);
        note.VerticalAlignment = VerticalAlignment.Center;
        var left = Ui.Row(7, hand, note);
        var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel"), OpenGrindButton.Kind.Secondary);
        cancel.Click += (_, _) => Cancel();
        var buttons = Ui.Row(10, cancel);
        switch (model.Stage)
        {
            case AddVoiceModel.StageType.Preview:
                var save = new OpenGrindButton(OpenGrindButton.Words("Save voice", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
                save.Click += (_, _) => Confirm();
                buttons.Children.Add(save);
                break;
            case AddVoiceModel.StageType.Cloning:
                buttons.Children.Add(new OpenGrindButton(OpenGrindButton.Words("Cloning…", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary) { IsEnabled = false });
                break;
            default:
                var clone = new OpenGrindButton(OpenGrindButton.Words("Clone voice", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary) { IsEnabled = model.CanClone };
                clone.Click += async (_, _) => await model.Clone();
                buttons.Children.Add(clone);
                break;
        }
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(buttons, 1);
        row.Children.Add(left);
        row.Children.Add(buttons);
        var foot = new Border { Padding = new Thickness(20, 14, 20, 14), Background = Palette.Sunken, Child = row };
        var column = new StackPanel();
        column.Children.Add(Hairline.Make());
        column.Children.Add(foot);
        return column;
    }

    public void Cancel()
    {
        _ = model.Cancel();
        app.CloseAddVoice(null);
        close();
    }

    public void Confirm()
    {
        if (model.Stage is AddVoiceModel.StageType.Preview)
        {
            app.CloseAddVoice(model.Finish());
            close();
        }
        else if (model.CanClone) _ = model.Clone();
    }

    public void Opened() { }

    private sealed class Live : UserControl
    {
        private readonly Func<Control> build;
        private readonly INotifyPropertyChanged[] sources;
        private readonly Func<string, bool>? relevant;

        public Live(Func<Control> build, INotifyPropertyChanged[] sources, Func<string, bool>? relevant)
        {
            this.build = build;
            this.sources = sources;
            this.relevant = relevant;
            Focusable = false;
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
            Content = build();
            var seen = false;
            AttachedToVisualTree += (_, _) =>
            {
                foreach (var source in this.sources) { source.PropertyChanged -= Changed; source.PropertyChanged += Changed; }
                if (seen) Content = this.build();
                seen = true;
            };
            DetachedFromVisualTree += (_, _) =>
            {
                foreach (var source in this.sources) source.PropertyChanged -= Changed;
            };
        }

        private void Changed(object? sender, PropertyChangedEventArgs e)
        {
            if (relevant is not null && !relevant(e.PropertyName ?? "")) return;
            if (Dispatcher.UIThread.CheckAccess()) Content = build();
            else Dispatcher.UIThread.Post(() => Content = build());
        }
    }
}

/// A thin bar, filled to `fraction`.
internal sealed class ThinBar : UserControl
{
    public ThinBar(double fraction, IBrush tint)
    {
        var track = new Border { Height = 4, CornerRadius = new CornerRadius(2), Background = Palette.FillStrong };
        var fill = new Border { Height = 4, CornerRadius = new CornerRadius(2), Background = tint, HorizontalAlignment = HorizontalAlignment.Left };
        var grid = new Grid { Height = 4 };
        grid.Children.Add(track);
        grid.Children.Add(fill);
        grid.SizeChanged += (_, e) => fill.Width = e.NewSize.Width * Math.Min(1, Math.Max(0, fraction));
        Content = grid;
        Focusable = false;
    }
}

/// The red dot of a recording, breathing gently when motion is enabled.
internal sealed class RecordingDot : UserControl
{
    public RecordingDot()
    {
        var dot = new Ellipse { Width = 9, Height = 9, Fill = Palette.End };
        DispatcherTimer? timer = null;
        var started = DateTime.UtcNow;
        AttachedToVisualTree += (_, _) =>
        {
            if (!Motion.Enabled) return;
            started = DateTime.UtcNow;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
            timer.Tick += (_, _) =>
            {
                var phase = (DateTime.UtcNow - started).TotalSeconds / 0.7 * Math.PI;
                dot.Opacity = 0.675 + 0.325 * Math.Cos(phase);
            };
            timer.Start();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            timer?.Stop();
            timer = null;
        };
        Content = dot;
        Focusable = false;
    }
}

/// Ten thin bars lit to the microphone level.
public sealed class LevelMeterBars : UserControl
{
    public LevelMeterBars(double level, SolidColorBrush? color = null, int count = 10)
    {
        var tint = color ?? Palette.Label;
        var bars = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2.5, Height = 22 };
        for (var index = 0; index < count; index++)
        {
            var threshold = (double)index / count;
            var lit = level > threshold;
            bars.Children.Add(new Rectangle
            {
                Width = 3,
                Height = lit ? 6 + 14 * Math.Min(1, (level - threshold) * 2 + 0.3) : 4,
                RadiusX = 1.5,
                RadiusY = 1.5,
                Fill = Palette.Faded(tint, lit ? 0.85 : 0.18),
                VerticalAlignment = VerticalAlignment.Center,
            });
        }
        AutomationProperties.SetName(bars, "Microphone level");
        AutomationProperties.SetHelpText(bars, $"{(int)(level * 100)} percent");
        Content = bars;
        Focusable = false;
    }
}

/// A clip's loudness as bars, the part in `window` (seconds) in the accent and the rest faint.
public sealed class ClipWaveform : UserControl
{
    public static float[] Peaks(float[] samples, int bars = 120)
    {
        if (samples.Length == 0 || bars <= 0) return [];
        var size = Math.Max(1, samples.Length / bars);
        var peaks = new List<float>();
        var index = 0;
        while (index < samples.Length && peaks.Count < bars)
        {
            var end = Math.Min(samples.Length, index + size);
            float peak = 0;
            for (var i = index; i < end; i++) peak = Math.Max(peak, Math.Abs(samples[i]));
            peaks.Add(peak);
            index = end;
        }
        var loudest = peaks.Max();
        return loudest > 0 ? peaks.Select(p => p / loudest).ToArray() : [.. peaks];
    }

    private readonly float[] peaks;
    private readonly double duration;
    private readonly (double Lower, double Upper) window;
    private readonly Canvas canvas = new();

    public ClipWaveform(float[] peaks, double duration, (double Lower, double Upper) window)
    {
        this.peaks = peaks;
        this.duration = duration;
        this.window = window;
        var host = new Grid();
        host.Children.Add(canvas);
        Content = host;
        Focusable = false;
        host.SizeChanged += (_, e) => Draw(e.NewSize.Width, e.NewSize.Height);
        AutomationProperties.SetName(this, $"Waveform; {window.Lower:0.0} to {window.Upper:0.0} seconds chosen");
    }

    private void Draw(double width, double height)
    {
        canvas.Children.Clear();
        if (peaks.Length == 0 || duration <= 0 || width <= 0) return;
        var x = width * (window.Lower / Math.Max(duration, 0.001));
        var span = width * ((window.Upper - window.Lower) / Math.Max(duration, 0.001));
        var chosen = new Rectangle { Width = Math.Max(0, span), Height = height, RadiusX = 6, RadiusY = 6, Fill = Palette.AccentTint };
        Canvas.SetLeft(chosen, x);
        canvas.Children.Add(chosen);
        var step = width / peaks.Length;
        var barWidth = Math.Max(1.5, step * 0.6);
        for (var index = 0; index < peaks.Length; index++)
        {
            var time = (index + 0.5) / peaks.Length * duration;
            var barHeight = Math.Max(2, peaks[index] * height);
            var inside = time >= window.Lower && time <= window.Upper;
            var bar = new Rectangle
            {
                Width = barWidth,
                Height = barHeight,
                RadiusX = barWidth / 2,
                RadiusY = barWidth / 2,
                Fill = inside ? Palette.AccentColor : Palette.Glyph3,
            };
            Canvas.SetLeft(bar, index * step + (step - barWidth) / 2);
            Canvas.SetTop(bar, (height - barHeight) / 2);
            canvas.Children.Add(bar);
        }
    }
}
