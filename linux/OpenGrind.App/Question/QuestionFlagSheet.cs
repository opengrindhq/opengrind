using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Flag this question": a reason, a note about what's wrong, and send/discard actions.
public sealed class QuestionFlagSheet : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly LocalQuestionFlag? waiting;
    private readonly QuestionFlagSubject subject;
    private readonly bool inRoom;
    private readonly Action close;
    private QuestionFlagKind kind;
    private readonly StackPanel reasons = new() { Spacing = 6 };
    private readonly TextBox note = new();
    private readonly TextBlock noteLabel;
    private readonly TextBlock counter;
    private readonly TextBlock smallPrint;
    private OpenGrindButton? send;
    private Border? field;
    private QuestionFlagSheetStage drawn;

    public static async Task Show(AppModel app, QuestionFlagSubject subject, Panel host, bool inRoom = false)
    {
        var dialog = new SheetDialog(host);
        var view = new QuestionFlagSheet(app, subject, inRoom, dialog.Hide);
        dialog.Present(view);
        await dialog.ShowAsync();
        view.Dispose();
    }

    public QuestionFlagSheet(AppModel app, QuestionFlagSubject subject, bool inRoom, Action close)
    {
        this.app = app;
        this.inRoom = inRoom;
        this.close = close;
        var waiting = app.FlagWaiting(subject);
        this.waiting = waiting;
        this.subject = subject with { LastFailedTest = subject.LastFailedTest ?? waiting?.TestID };
        var saved = waiting is null ? (QuestionFlagKind?)null : QuestionFlagKind.AllCases.FirstOrDefault(k => k.RawValue == waiting.Kind);
        kind = saved is { } s && this.subject.Reasons.Contains(s) ? s : this.subject.Reasons.FirstOrDefault(QuestionFlagKind.Other);
        note.Text = waiting?.Note ?? "";

        noteLabel = Ui.Text("", 12.5, Palette.Label2, FontWeight.Medium);
        counter = Ui.Text("", 11, Palette.Label3, mono: true);
        note.AcceptsReturn = true;
        note.TextWrapping = TextWrapping.Wrap;
        note.Height = 84;
        note.FontFamily = Typefaces.Ui(13);
        note.FontSize = 13;
        note.Background = Brushes.Transparent;
        note.BorderThickness = new Thickness(0);
        note.Foreground = Palette.Label;
        note.TextChanged += (_, _) => Update();
        smallPrint = Ui.Text("", 11.5, Palette.Label3);
        smallPrint.TextWrapping = TextWrapping.Wrap;
        smallPrint.Margin = new Thickness(0, 12, 0, 0);

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control && send is { IsEnabled: true })
            {
                e.Handled = true;
                Send();
            }
        };

        app.PropertyChanged += FlagsChanged;
        Focusable = false;
        Build();
    }

    public void Dispose()
    {
        app.PropertyChanged -= FlagsChanged;
        if (waiting is not null) app.ReleaseFlag(waiting.ClientID);
    }

    public void Opened()
    {
        if (waiting is not null) app.HoldFlag(waiting.ClientID);
        Dispatcher.UIThread.Post(() => note.Focus());
    }

    public void Cancel() => close();
    public void Confirm() { }

    private QuestionFlagSheetStage Stage => app.FlagSheetStage(subject, waiting?.ClientID);

    private void FlagsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(AppModel.QuestionFlags) or nameof(AppModel.FlagOnTheWire) or nameof(AppModel.Account))) return;
        if (Stage != drawn) Build();
        else Update();
    }

    private void Build()
    {
        var stage = drawn = Stage;
        var icon = new Border
        {
            Width = 40,
            Height = 40,
            CornerRadius = new CornerRadius(11),
            Background = Palette.AccentTint,
            Child = Ui.Image("flag", 17, Palette.AccentText),
        };
        var title = new TextBlock { Text = "Flag this question", Foreground = Palette.Label };
        Font.Display(title, 20, FontWeight.Bold);
        var line = Ui.Text($"{subject.Title}. What looks wrong?", 12.5, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        line.MaxLines = 2;
        var head = Ui.Row(12, icon, Ui.Column(3, title, line));
        var column = Ui.Column(0, head);
        if ((stage.Line ?? app.FlagWaiting(subject)?.Reason) is { } said)
        {
            var glyph = Ui.Image(stage == QuestionFlagSheetStage.Editing ? "exclamationmark.triangle.fill" : "info.circle", 12.5,
                stage == QuestionFlagSheetStage.Editing ? Palette.Warning : Palette.Label3);
            var words = Ui.Text(said, 12.5, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            var row = Ui.Row(7, glyph, words);
            row.Margin = new Thickness(0, 14, 0, 0);
            column.Children.Add(row);
        }
        (reasons.Parent as Panel)?.Children.Remove(reasons);
        reasons.Margin = new Thickness(0, 18, 0, 0);
        reasons.IsHitTestVisible = stage == QuestionFlagSheetStage.Editing;
        reasons.Opacity = stage == QuestionFlagSheetStage.Editing ? 1 : 0.55;
        column.Children.Add(reasons);

        (noteLabel.Parent as Panel)?.Children.Remove(noteLabel);
        (counter.Parent as Panel)?.Children.Remove(counter);
        var labelRow = new Grid();
        labelRow.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        labelRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        labelRow.Children.Add(noteLabel);
        Grid.SetColumn(counter, 1);
        labelRow.Children.Add(counter);
        note.IsEnabled = stage != QuestionFlagSheetStage.Sending;
        if (field is not null) field.Child = null;
        field = new Border { CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = note };
        var noteColumn = Ui.Column(6, labelRow, field);
        noteColumn.Margin = new Thickness(0, 16, 0, 0);
        column.Children.Add(noteColumn);

        (smallPrint.Parent as Panel)?.Children.Remove(smallPrint);
        smallPrint.IsVisible = stage is QuestionFlagSheetStage.Editing or QuestionFlagSheetStage.Sending;
        column.Children.Add(smallPrint);

        var buttons = new Grid { Margin = new Thickness(0, 18, 0, 0), ColumnSpacing = 10 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        if (stage is QuestionFlagSheetStage.AlreadyThere or QuestionFlagSheetStage.KeptHere)
        {
            if (stage == QuestionFlagSheetStage.KeptHere && waiting is not null)
                buttons.Children.Add(Discard("Delete what you changed. OpenGrind keeps the flag as first sent", enabled: true));
            var closeBtn = new OpenGrindButton(OpenGrindButton.Words("Close", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
            closeBtn.Click += (_, _) => close();
            Grid.SetColumn(closeBtn, 3);
            buttons.Children.Add(closeBtn);
            send = null;
        }
        else
        {
            if (waiting is not null) buttons.Children.Add(Discard("Delete this flag and what you wrote", enabled: stage != QuestionFlagSheetStage.Sending));
            var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel"));
            cancel.Click += (_, _) => close();
            Grid.SetColumn(cancel, 2);
            buttons.Children.Add(cancel);
            var sendButton = new OpenGrindButton(Ui.Row(7, OpenGrindButton.Words("Send", OpenGrindButton.Kind.Primary), new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent)), OpenGrindButton.Kind.Primary);
            sendButton.Click += (_, _) => Send();
            Grid.SetColumn(sendButton, 3);
            buttons.Children.Add(sendButton);
            send = sendButton;
        }
        column.Children.Add(buttons);
        Content = new Border { Width = 520, Padding = new Thickness(26), Child = column };
        Reasons();
        Update();
    }

    private OpenGrindButton Discard(string help, bool enabled)
    {
        var discard = new OpenGrindButton(OpenGrindButton.Words("Discard", OpenGrindButton.Kind.Ghost), OpenGrindButton.Kind.Ghost) { IsEnabled = enabled };
        discard.Help(help);
        discard.Click += (_, _) =>
        {
            if (waiting is not null) app.DiscardFlag(waiting.ClientID);
            close();
        };
        return discard;
    }

    private void Reasons()
    {
        reasons.Children.Clear();
        foreach (var reason in subject.Reasons)
        {
            var on = reason == kind;
            var glyph = Ui.Image(on ? "largecircle.fill.circle" : "circle", 12.5, on ? Palette.AccentText : Palette.Label3);
            var words = Ui.Text(reason.Title, 12.5, on ? Palette.AccentText : Palette.Label, on ? FontWeight.SemiBold : FontWeight.Normal);
            words.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border
            {
                Height = 32,
                Padding = new Thickness(11, 0, 11, 0),
                CornerRadius = new CornerRadius(8),
                Child = Ui.Row(9, glyph, words),
                Background = on ? Palette.AccentTint : Brushes.Transparent,
                BorderBrush = on ? Palette.AccentRing : Palette.Line,
                BorderThickness = new Thickness(1),
            };
            var button = new PlainButton { Content = face };
            button.Click += (_, _) =>
            {
                kind = reason;
                Reasons();
                Update();
            };
            AutomationProperties.SetName(button, reason.Title);
            reasons.Children.Add(button);
        }
    }

    private void Update()
    {
        var text = note.Text ?? "";
        noteLabel.Text = QuestionFlagWords.NoteLabel(kind, subject.LastFailedTest);
        AutomationProperties.SetName(note, noteLabel.Text);
        counter.Text = QuestionFlagWords.Counter(text) ?? "";
        counter.Foreground = QuestionFlagWords.IsOverLimit(text) ? Palette.Negative : Palette.Label3;
        smallPrint.Text = QuestionFlagWords.SmallPrint(kind, subject.LastFailedTest, app.Account);
        if (send is not null) send.IsEnabled = Stage == QuestionFlagSheetStage.Editing && QuestionFlagWords.CanSend(kind, text, subject.LastFailedTest);
    }

    private void Send()
    {
        if (app.Flag(subject, kind, note.Text ?? "", waiting?.ClientID, inRoom)) close();
        else Build();
    }
}
