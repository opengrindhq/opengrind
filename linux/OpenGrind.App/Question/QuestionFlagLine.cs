using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class QuestionFlagLine
{
    public static Control? Make(AppModel app, QuestionFlagSubject subject)
    {
        var state = app.FlagState(subject);
        if (state.Line is not { } line || (state is QuestionFlagState.Unsent { Waiting: QuestionFlagState.WaitingType.Unreachable } && app.IsSendingFlags)) return null;
        var glyph = Ui.Image(state.IsNotSent ? "exclamationmark.circle" : "info.circle", 12, state.IsNotSent ? Palette.Warning : Palette.Label3);
        var words = Ui.Text(line, 12, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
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

public sealed class QuestionFlagButton : UserControl
{
    private readonly AppModel app;
    private readonly QuestionFlagSubject subject;
    private readonly Action<bool>? presented;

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
        Focusable = false;
        AttachedToVisualTree += (_, _) =>
        {
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
            QuestionTabRequest.Shared.PropertyChanged += Requested;
        };
        DetachedFromVisualTree += (_, _) => QuestionTabRequest.Shared.PropertyChanged -= Requested;
    }

    private async void Requested(object? sender, PropertyChangedEventArgs e)
    {
        try
        {
            if (e.PropertyName == nameof(QuestionTabRequest.ShowsFlagSheet) && QuestionTabRequest.Shared.ShowsFlagSheet)
                await Present();
        }
        catch (Exception ex) { Log.Error($"Flag sheet request failed: {ex.Message}"); }
    }

    private async Task Present()
    {
        if (app.SheetHost is not { } host) return;
        presented?.Invoke(true);
        await QuestionFlagSheet.Show(app, subject, host);
        QuestionTabRequest.Shared.ShowsFlagSheet = false;
        presented?.Invoke(false);
    }

    private static StackPanel Label(QuestionFlagState state, SolidColorBrush? color, OpenGrindButton.Kind kind = OpenGrindButton.Kind.Ghost)
    {
        var words = OpenGrindButton.Words(state.ButtonTitle, kind, OpenGrindButton.Size.Small);
        if (color is not null) words.Foreground = color;
        if (state is QuestionFlagState.Open) Font.Ui(words, 12, FontWeight.Medium);
        var row = Ui.Row(5, new QuestionFlagGlyph(state, 11, color ?? (kind == OpenGrindButton.Kind.Ghost ? Palette.Label2 : Palette.Label)), words);
        row.VerticalAlignment = VerticalAlignment.Center;
        return row;
    }
}

public sealed class QuestionFlagGlyph : UserControl
{
    public QuestionFlagGlyph(QuestionFlagState state, double size, IBrush? color = null)
    {
        var glyph = Ui.Image(state is QuestionFlagState.Open ? "flag.fill" : "flag", size, color ?? Palette.Label2);
        var grid = new Grid();
        grid.Children.Add(glyph);
        if (state.IsNotSent)
        {
            grid.Children.Add(new Ellipse
            {
                Width = size * 0.55,
                Height = size * 0.55,
                Fill = Palette.Warning,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, -size * 0.15, -size * 0.22, 0),
            });
        }
        Content = grid;
        Focusable = false;
    }
}

public sealed class QuestionFlagRoomIcon : UserControl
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
        Focusable = false;
    }
}

public sealed record RoomFlagging(Func<QuestionFlagSubject, QuestionFlagState> State, Action<QuestionFlagSubject> Open);

public static class RoomFlaggingExtensions
{
    public static RoomFlagging RoomFlagging(this Control host, AppModel app, Func<QuestionFlagSubject?> subject, Action<bool> changed)
    {
        var isOpen = false;
        async void Present(QuestionFlagSubject shown)
        {
            if (isOpen || app.SheetHost is not { } sheetHost) return;
            isOpen = true;
            changed(true);
            try { await QuestionFlagSheet.Show(app, shown, sheetHost, inRoom: true); }
            catch (Exception error) { Log.Error($"The flag sheet didn't open: {error.Message}"); }
            QuestionTabRequest.Shared.ShowsFlagSheet = false;
            isOpen = false;
            changed(false);
        }
        void Requested(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(QuestionTabRequest.ShowsFlagSheet) && QuestionTabRequest.Shared.ShowsFlagSheet && subject() is { } asked) Present(asked);
        }
        QuestionTabRequest.Shared.PropertyChanged += Requested;
        host.DetachedFromVisualTree += (_, _) => QuestionTabRequest.Shared.PropertyChanged -= Requested;
        return new RoomFlagging(app.FlagState, Present);
    }
}
