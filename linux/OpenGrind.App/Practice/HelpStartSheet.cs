using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Ask Sam's start sheet, over a practice room or card/story page.
public sealed class HelpStartSheet : UserControl, ISheetView
{
    private readonly SetupModel model;
    private readonly AppModel app;
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private SessionReadiness? readiness;

    public HelpStartSheet(SetupModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Focusable = false;
        Show();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            foreach (var account in Enum.GetValues<APIKeyAccount>())
            {
                app.KeyController(account).PropertyChanged -= KeyChanged;
                app.KeyController(account).PropertyChanged += KeyChanged;
            }
            Show();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
            foreach (var account in Enum.GetValues<APIKeyAccount>())
                app.KeyController(account).PropertyChanged -= KeyChanged;
        };
    }

    public void Cancel()
    {
        if (!model.IsBusy) _ = app.CloseHelpStart();
    }

    public void Confirm()
    {
        if (model.Stage is SetupModel.StageType.Ready) _ = model.StartAnyway();
        else if (readiness is { } ready && SetupModel.CanStart(model.Kind, ready) && !model.IsBusy) _ = model.Start();
    }

    public void Opened() { }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Show();

    private void KeyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(APIKeyController.Status)) Show();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Settings) or nameof(AppModel.Plan) or nameof(AppModel.PlanProblem) or nameof(AppModel.Microphone) or nameof(AppModel.SpeechDownloads)) Show();
    }

    private void Show()
    {
        var now = app.SessionReadiness(SessionKind.Help, mode: model.Mode, voice: model.Voice, speaksWithTeacher: true);
        var old = readiness;
        readiness = now;
        if (old is not null && old != now) _ = model.ReadinessChanged(old, now);

        var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel"), OpenGrindButton.Kind.Secondary) { IsEnabled = !model.IsBusy };
        cancel.Click += (_, _) => _ = app.CloseHelpStart();
        var column = new Grid { Width = StartSheet.SheetWidth, Background = Palette.Panel };
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.Children.Add(new SheetHeader("Get help", model.HelpSubtitle, cancel));
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        column.Children.Add(rule);

        var tiles = new ModeTiles(model.OfferedModes, model.AvailableModes, NeedsDownload, model.Mode, mode => model.Mode = mode, model.InterviewerName);
        var choices = new Border
        {
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Child = new ChoiceRow("How to talk", tiles, top: true),
            IsHitTestVisible = !model.IsBusy,
        };
        var middle = new StackPanel { Spacing = 22, Margin = new Thickness(22) };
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
