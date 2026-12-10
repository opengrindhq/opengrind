using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Flag this question": a reason, a line about what's wrong, and what sending means. Send always stores the flag first, so nothing typed
/// here is lost to an error, and a flag not sent yet reopens here with what it said, plus Discard. It shows no topics or tags, and only
/// the words `subject` has for the question's name: a hidden question's are "Today's problem".
public sealed partial class QuestionFlagSheet : ContentDialog
{
    private readonly AppModel app;
    /// The flag not sent yet that this reopens.
    private readonly LocalQuestionFlag? waiting;
    private readonly QuestionFlagSubject subject;
    private readonly bool inRoom;
    private QuestionFlagKind kind;
    private readonly StackPanel reasons = new() { Spacing = 6 };
    private readonly TextBox note = new();
    private readonly TextBlock noteLabel;
    private readonly TextBlock counter;
    private readonly TextBlock smallPrint;
    private OpenGrindButton? send;
    private Border? field;
    /// The stage the sheet was last drawn for: the flag can go out or arrive behind the sheet, and the sheet draws again when that changes it.
    private QuestionFlagSheetStage drawn;

    public QuestionFlagSheet(AppModel app, QuestionFlagSubject subject, bool inRoom = false)
    {
        this.app = app;
        this.inRoom = inRoom;
        var waiting = app.FlagWaiting(subject);
        this.waiting = waiting;
        this.subject = subject with { LastFailedTest = subject.LastFailedTest ?? waiting?.TestID };
        var saved = waiting is null ? (QuestionFlagKind?)null : QuestionFlagKind.AllCases.FirstOrDefault(k => k.RawValue == waiting.Kind);
        kind = saved is { } s && this.subject.Reasons.Contains(s) ? s : this.subject.Reasons.FirstOrDefault(QuestionFlagKind.Other);
        note.Text = waiting?.Note ?? "";

        noteLabel = Ui.Text("", 12.5, Palette.Label2, FontWeights.Medium);
        counter = Ui.Text("", 11, Palette.Label3, mono: true);
        note.AcceptsReturn = true;
        note.TextWrapping = TextWrapping.Wrap;
        note.Height = 84;
        note.FontFamily = Typefaces.Ui(13);
        note.FontSize = 13;
        note.TextChanged += (_, _) => Update();
        smallPrint = Ui.Text("", 11.5, Palette.Label3);
        smallPrint.TextWrapping = TextWrapping.Wrap;
        smallPrint.Margin = new Thickness(0, 12, 0, 0);

        Background = Palette.Panel;
        RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light;
        Padding = new Thickness(26);
        Resources["ContentDialogPadding"] = new Thickness(26);
        Resources["ContentDialogMaxWidth"] = 520.0;
        Opened += (_, _) =>
        {
            note.Focus(FocusState.Programmatic);
            if (waiting is not null) app.HoldFlag(waiting.ClientID);
        };
        Closed += (_, _) =>
        {
            app.PropertyChanged -= FlagsChanged;
            if (waiting is not null) app.ReleaseFlag(waiting.ClientID);
        };
        app.PropertyChanged += FlagsChanged;
        Build();
    }

    /// The flag can go out or arrive behind the sheet, so this reads what's true now.
    private QuestionFlagSheetStage Stage => app.FlagSheetStage(subject, waiting?.ClientID);

    private void FlagsChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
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
            Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, Child = Ui.Image("flag", 17, Palette.AccentText),
        };
        var title = new TextBlock { Text = "Flag this question", Foreground = Palette.Label };
        Font.Display(title, 20, FontWeights.Bold);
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
            words.IsTextSelectionEnabled = true;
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
        labelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        labelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        smallPrint.Visibility = stage is QuestionFlagSheetStage.Editing or QuestionFlagSheetStage.Sending ? Visibility.Visible : Visibility.Collapsed;
        column.Children.Add(smallPrint);

        var buttons = new Grid { Margin = new Thickness(0, 18, 0, 0), ColumnSpacing = 10 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        KeyboardAccelerators.Clear();
        if (stage is QuestionFlagSheetStage.AlreadyThere or QuestionFlagSheetStage.KeptHere)
        {
            if (stage == QuestionFlagSheetStage.KeptHere && waiting is not null)
                buttons.Children.Add(Discard("Delete what you changed. OpenGrind keeps the flag as first sent", enabled: true));
            var close = new OpenGrindButton(OpenGrindButton.Words("Close", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
            close.Click += (_, _) => Hide();
            Grid.SetColumn(close, 3);
            buttons.Children.Add(close);
            send = null;
        }
        else
        {
            if (waiting is not null) buttons.Children.Add(Discard("Delete this flag and what you wrote", enabled: stage != QuestionFlagSheetStage.Sending));
            var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel"));
            cancel.Click += (_, _) => Hide();
            Grid.SetColumn(cancel, 2);
            buttons.Children.Add(cancel);
            var sendButton = new OpenGrindButton(Ui.Row(7, OpenGrindButton.Words("Send", OpenGrindButton.Kind.Primary), new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent)), OpenGrindButton.Kind.Primary);
            sendButton.Click += (_, _) => Send();
            var accelerator = new KeyboardAccelerator { Key = VirtualKey.Enter, Modifiers = VirtualKeyModifiers.Control };
            accelerator.Invoked += (_, e) => { e.Handled = true; if (sendButton.IsEnabled) Send(); };
            KeyboardAccelerators.Add(accelerator);
            Grid.SetColumn(sendButton, 3);
            buttons.Children.Add(sendButton);
            send = sendButton;
        }
        column.Children.Add(buttons);
        column.Width = 520 - 52;
        Content = column;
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
            Hide();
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
            var words = Ui.Text(reason.Title, 12.5, on ? Palette.AccentText : Palette.Label, on ? FontWeights.SemiBold : FontWeights.Normal);
            words.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border
            {
                Height = 32, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(8), Child = Ui.Row(9, glyph, words),
                Background = on ? Palette.AccentTint : null, BorderBrush = on ? Palette.AccentRing : Palette.Line, BorderThickness = new Thickness(1),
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
        noteLabel.Text = QuestionFlagWords.NoteLabel(kind, subject.LastFailedTest);
        AutomationProperties.SetName(note, noteLabel.Text);
        counter.Text = QuestionFlagWords.Counter(note.Text) ?? "";
        counter.Foreground = QuestionFlagWords.IsOverLimit(note.Text) ? Palette.Negative : Palette.Label3;
        smallPrint.Text = QuestionFlagWords.SmallPrint(kind, subject.LastFailedTest, app.Account);
        if (send is not null) send.IsEnabled = Stage == QuestionFlagSheetStage.Editing && QuestionFlagWords.CanSend(kind, note.Text, subject.LastFailedTest);
    }

    private void Send()
    {
        if (app.Flag(subject, kind, note.Text, waiting?.ClientID, inRoom)) Hide();
        // Nothing was stored: the stage moved behind the sheet, and it says why.
        else Build();
    }
}
