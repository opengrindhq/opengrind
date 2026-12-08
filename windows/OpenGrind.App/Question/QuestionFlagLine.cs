using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The line under a question's summary: where a flag not sent yet stands, or what came of one. Nothing here depends on hovering. Both
/// question pages use it.
public static class QuestionFlagLine
{
    public static FrameworkElement? Make(AppModel app, QuestionFlagSubject subject)
    {
        var state = app.FlagState(subject);
        // While a flush is going, "when it can be reached" isn't known yet.
        if (state.Line is not { } line || (state is QuestionFlagState.Unsent { Waiting: QuestionFlagState.WaitingType.Unreachable } && app.IsSendingFlags)) return null;
        var glyph = Ui.Image(state.IsNotSent ? "exclamationmark.circle" : "info.circle", 12, state.IsNotSent ? Palette.Warning : Palette.Label3);
        var words = Ui.Text(line, 12, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
        words.IsTextSelectionEnabled = true;
        var row = Ui.Row(6, glyph, words);
        if (state is QuestionFlagState.Unsent { Waiting: QuestionFlagState.WaitingType.SignedOut })
        {
            var signIn = new OpenGrindButton(OpenGrindButton.Words("Sign in", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            signIn.Click += (_, _) => app.RequestSignIn("to send your flag");
            row.Children.Add(signIn);
        }
        if (state is QuestionFlagState.Refused refused)
        {
            var discard = new OpenGrindButton(OpenGrindButton.Words("Discard", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            discard.Click += (_, _) => app.DiscardFlag(refused.ClientID);
            discard.Help("Delete this flag and what you wrote");
            row.Children.Add(discard);
        }
        row.Margin = new Thickness(0, 2, 0, 0);
        return row;
    }
}

/// Flag, Not sent or Flagged, in a page's top row. Flagged does nothing: the line under the summary says when something comes of it.
public sealed partial class QuestionFlagButton : UserControl
{
    private readonly AppModel app;
    private readonly QuestionFlagSubject subject;
    /// Told when the sheet opens and closes, for a page whose bare keys must leave its text alone.
    private readonly Action<bool>? presented;

    /// `flushTrailing`: at the end of a row on the page's column, the words stop on it. A bordered Not sent keeps its edge there instead.
    public QuestionFlagButton(AppModel app, QuestionFlagSubject subject, Action<bool>? presented = null, bool flushTrailing = false)
    {
        this.app = app;
        this.subject = subject;
        this.presented = presented;
        var state = app.FlagState(subject);
        if (state is QuestionFlagState.Open)
        {
            var label = Label(state, Palette.Label3);
            var box = new Border { Height = 26, Padding = new Thickness(9, 0, 9, 0), Child = label, Margin = new Thickness(0, 0, flushTrailing ? -OpenGrindButton.Inset(OpenGrindButton.Size.Small) : 0, 0) };
            box.Help(QuestionFlagState.OpenHelp);
            Content = box;
        }
        else
        {
            var kind = state.IsNotSent ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Ghost;
            var button = new OpenGrindButton(Label(state, null, kind), kind, OpenGrindButton.Size.Small)
            {
                Margin = new Thickness(0, 0, flushTrailing && !state.IsNotSent ? -OpenGrindButton.Inset(OpenGrindButton.Size.Small) : 0, 0),
            };
            button.Help(state.IsNotSent ? "Change it, send it or discard it" : "Say this question is wrong");
            button.Click += async (_, _) => await Present();
            Content = button;
        }
        IsTabStop = false;
        // The tour opens the sheet; otherwise the button does.
        QuestionTabRequest.Shared.PropertyChanged += Requested;
        Unloaded += (_, _) => QuestionTabRequest.Shared.PropertyChanged -= Requested;
    }

    private async void Requested(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(QuestionTabRequest.ShowsFlagSheet) && QuestionTabRequest.Shared.ShowsFlagSheet) await Present();
    }

    private async Task Present()
    {
        presented?.Invoke(true);
        var sheet = new QuestionFlagSheet(app, subject) { XamlRoot = XamlRoot };
        await sheet.ShowAsync();
        QuestionTabRequest.Shared.ShowsFlagSheet = false;
        presented?.Invoke(false);
    }

    /// `color` null: the button's own, which follows its hover.
    private static StackPanel Label(QuestionFlagState state, Microsoft.UI.Xaml.Media.SolidColorBrush? color, OpenGrindButton.Kind kind = OpenGrindButton.Kind.Ghost)
    {
        var words = OpenGrindButton.Words(state.ButtonTitle, kind, OpenGrindButton.Size.Small);
        if (color is not null) words.Foreground = color;
        if (state is QuestionFlagState.Open) Font.Ui(words, 12, FontWeights.Medium);
        var row = Ui.Row(5, new QuestionFlagGlyph(state, 11, color ?? (kind == OpenGrindButton.Kind.Ghost ? Palette.Label2 : Palette.Label)), words);
        row.VerticalAlignment = VerticalAlignment.Center;
        return row;
    }
}

/// The flag, filled once the server has it, with a badge while one waits on this PC.
public sealed partial class QuestionFlagGlyph : UserControl
{
    public QuestionFlagGlyph(QuestionFlagState state, double size, Microsoft.UI.Xaml.Media.Brush? color = null)
    {
        var glyph = Ui.Image(state is QuestionFlagState.Open ? "flag.fill" : "flag", size, color ?? Palette.Label2);
        var grid = new Grid();
        grid.Children.Add(glyph);
        if (state.IsNotSent)
        {
            grid.Children.Add(new Ellipse
            {
                Width = size * 0.55, Height = size * 0.55, Fill = Palette.Warning, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, -size * 0.15, -size * 0.22, 0),
            });
        }
        Content = grid;
        IsTabStop = false;
    }
}

/// The room's small flag beside Read. A room has no line under a summary, so the icon carries it.
public sealed partial class QuestionFlagRoomIcon : UserControl
{
    public QuestionFlagRoomIcon(QuestionFlagState state, Action open)
    {
        var glyph = new QuestionFlagGlyph(state, 11) { Width = 22, Height = 22 };
        if (state is QuestionFlagState.Open)
        {
            glyph.Help(QuestionFlagState.OpenHelp);
            AutomationProperties.SetName(glyph, "Flagged");
            Content = glyph;
        }
        else
        {
            var button = new PlainButton { Content = glyph, Width = 22, Height = 22 };
            button.Click += (_, _) => open();
            button.Help(state.IsNotSent ? "Not sent. Change it, send it or discard it" : "Flag this question");
            AutomationProperties.SetName(button, state.IsNotSent ? "Flag not sent" : "Flag this question");
            Content = button;
        }
        IsTabStop = false;
    }
}

/// How the statement pane, which has no `app`, reaches flagging: the screens make this and hand it to the pane.
public sealed record RoomFlagging(Func<QuestionFlagSubject, QuestionFlagState> State, Action<QuestionFlagSubject> Open);

public static class RoomFlaggingExtensions
{
    /// Flag in this room: the sheet over `host`'s window, and `changed` as it opens and closes. SwiftUI's `.roomFlagging(app:subject:changed:)`.
    public static RoomFlagging RoomFlagging(this FrameworkElement host, AppModel app, Func<QuestionFlagSubject?> subject, Action<bool> changed)
    {
        var isOpen = false;
        async void Present(QuestionFlagSubject shown)
        {
            if (isOpen || host.XamlRoot is null) return;
            isOpen = true;
            changed(true);
            var sheet = new QuestionFlagSheet(app, shown, inRoom: true) { XamlRoot = host.XamlRoot };
            try { await sheet.ShowAsync(); } catch (Exception error) { Log.Error($"The flag sheet didn't open: {error.Message}"); }
            QuestionTabRequest.Shared.ShowsFlagSheet = false;
            isOpen = false;
            changed(false);
        }
        // The tour opens the sheet; otherwise the pane's icon does.
        void Requested(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(QuestionTabRequest.ShowsFlagSheet) && QuestionTabRequest.Shared.ShowsFlagSheet && subject() is { } asked) Present(asked);
        }
        QuestionTabRequest.Shared.PropertyChanged += Requested;
        host.Unloaded += (_, _) => QuestionTabRequest.Shared.PropertyChanged -= Requested;
        return new RoomFlagging(app.FlagState, Present);
    }
}
