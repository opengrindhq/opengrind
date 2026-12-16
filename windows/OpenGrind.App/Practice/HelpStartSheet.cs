using System.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Ask Sam's start sheet, over the practice room each time: how to talk, the last choice picked; what that mode
/// still needs, each with its fix in place; the plan's estimate for help. The rows, Start and the Connecting card are Learn's own
/// (`StartArea`), driven by a `SetupModel` made for help, so a missing key or plan shows the same rows and sheets.
public sealed partial class HelpStartSheet : UserControl, ISheetView
{
    private readonly SetupModel model;
    private readonly AppModel app;
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly SheetKeyboard keyboard;
    private SessionReadiness? readiness;

    public HelpStartSheet(SetupModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        keyboard = new SheetKeyboard(this);
        IsTabStop = false;
        Show();
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        Unloaded += (_, _) =>
        {
            // Not on the unloading the dialog does as it opens, which leaves the sheet on screen (`StartSheet`).
            if (IsLoaded) return;
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
        };
    }

    // ISheetView

    public void Cancel()
    {
        if (!model.IsBusy) _ = app.CloseHelpStart();
    }

    public void Confirm()
    {
        if (readiness is { } ready && SetupModel.CanStart(model.Kind, ready) && !model.IsBusy) _ = model.Start();
    }

    public void Opened() { }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Show();

    /// A key saved, a model or voice chosen, the plan read: what the rows depend on.
    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Settings) or nameof(AppModel.Plan) or nameof(AppModel.Microphone) or nameof(AppModel.SpeechDownloads)) Show();
    }

    private void Show() => keyboard.Redraw(Draw);

    private void Draw()
    {
        // Read here so every key, download and setting it depends on is seen again on each change.
        var now = app.SessionReadiness(SessionKind.Help, mode: model.Mode, voice: model.Voice, speaksWithTeacher: true);
        var old = readiness;
        readiness = now;
        if (old is not null && old != now) _ = model.ReadinessChanged(old, now);

        var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel"), OpenGrindButton.Kind.Secondary) { IsEnabled = !model.IsBusy };
        cancel.Click += (_, _) => _ = app.CloseHelpStart();
        var column = new Grid { Width = StartSheet.SheetWidth, Background = Palette.Panel };
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.Children.Add(new SheetHeader("Get help", model.HelpSubtitle, cancel));
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        column.Children.Add(rule);

        // Talk and listen, type and listen, type and read, and talk and read: help's alone.
        var tiles = new ModeTiles(model.OfferedModes, model.AvailableModes, NeedsDownload, model.Mode, mode => model.Mode = mode, model.InterviewerName);
        var choices = new Border
        {
            Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
            Child = new ChoiceRow("How to talk", tiles, top: true), IsHitTestVisible = !model.IsBusy,
        };
        var middle = new StackPanel { Spacing = 22, Padding = new Thickness(22) };
        middle.Children.Add(choices);
        middle.Children.Add(new StartArea(model, app, now));
        Grid.SetRow(middle, 2);
        column.Children.Add(middle);
        body.Content = column;
        Content = body;
    }

    private HashSet<IOMode> NeedsDownload
    {
        get
        {
            if (app.Options.Demo) return [];
            return [.. new[] { IOMode.Voice, IOMode.TextInVoiceOut, IOMode.VoiceInTextOut }.Where(mode => (app.MissingVoiceModelsIfKnown(mode, model.Voice) ?? []).Count > 0)];
        }
    }
}
