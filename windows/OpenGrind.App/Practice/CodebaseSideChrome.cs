using OpenGrind.Core;
#if !OG_PURE
using System.ComponentModel;
using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

// A With AI Codebase room's right column when it isn't the full panel (the Codebase room's designs, 21 Nov): hidden, a tile in the editor's tab row
// brings it back; dragged or narrowed to the strip, the strip shows the assistant's mark, its state and the newest reply's first words. Both look like
// the Interview room's own (`MiniInterviewerTile`, `SamStrip`). In an Interview both keep the call (2 Dec): the orb, the name, the time, what the
// interviewer is doing and a mute button, the strip the caption too.

/// What the hidden or narrowed column says about itself: whether a reply (or an interviewer's line) is unread, and what is happening.
public sealed record CodebaseSideState(CodebaseInterviewLink? Interview, CodebaseRoom Codebase)
{
    /// The interviewer's lines so far, in an Interview; nought otherwise.
    public static int Said(CodebaseInterviewLink? interview) => interview?.Lines.Count(l => l.Speaker == Speaker.Interviewer) ?? 0;

    public bool IsWriting => Codebase.Session.IsAsking;
    public bool HasUnread => Codebase.HasUnread(Said(Interview));

    /// "writing…" while a reply comes, "New reply" for one not seen yet, else nothing (the tile) or "Ready" (the strip).
    public string? News => IsWriting ? "writing…" : HasUnread ? "New reply" : null;

    /// The Interview's time left, for the tile.
    public string? Clock => Interview is { } link ? OpenGrind.App.Format.Clock(link.Remaining) + " left" : null;

    /// The newest reply's first words, prose only: a code block's text isn't a summary.
    public string? Excerpt
    {
        get
        {
            if (Codebase.Session.Chat.LastOrDefault() is not { } turn) return null;
            foreach (var segment in CodebaseReplySegments.Split(turn.Reply.Text))
            {
                if (segment is not CodebaseReplySegments.Text text) continue;
                var words = string.Join(" ", text.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
                return words.Length == 0 ? null : words;
            }
            return null;
        }
    }
}

#if !OG_PURE

/// The column hidden: the With AI sparkles, the assistant's name, and a dot with "New reply" or "writing…", at the right of the editor's tab row,
/// where the Interview room keeps its interviewer's tile (never over the code). A click brings the column back at its last width.
public sealed partial class MiniAssistantTile : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly Border face = new() { Height = 28, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(8), BorderBrush = Palette.Line, BorderThickness = new Thickness(1) };
    private readonly ContentPresenter words = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentPresenter mute = new() { VerticalAlignment = VerticalAlignment.Center };
    /// The call's orb, moved from row to row so it keeps its motion across a redraw (the clock redraws every second).
    private readonly SamOrb chipOrb = new(SamOrb.MoodType.Listening, 18, showsAura: false) { VerticalAlignment = VerticalAlignment.Center };
    private string? drawnFor;
    private string? muteFor;
    private bool hovering;

    public MiniAssistantTile(PracticeModel model, CodebaseRoom codebase, Action show)
    {
        this.model = model;
        this.codebase = codebase;
        var button = new PlainButton { Content = words, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => show();
        face.Child = Ui.Row(4, button, mute);
        Hover.Track(face, (h, _) =>
        {
            hovering = h;
            face.Background = hovering ? Palette.Raised2 : Palette.Raised;
        });
        face.Background = Palette.Raised;
        Motion.Ease(face, TimeSpan.FromMilliseconds(120));
        button.Help(model.CodebaseInterview is null ? "Show the assistant (Ctrl+Alt+I)" : "Show the call and the assistant (Ctrl+Alt+I)");
        Content = face;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            if (model.CodebaseInterview is { } link) { link.PropertyChanged -= Changed; link.PropertyChanged += Changed; }
            Draw();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            if (model.CodebaseInterview is { } link) link.PropertyChanged -= Changed;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var state = new CodebaseSideState(model.CodebaseInterview, codebase);
        var link = model.CodebaseInterview;
        if (link is not null)
        {
            chipOrb.Mood = SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking);
            chipOrb.Level = link.MicrophoneLevel;
            chipOrb.Voice = link.Interview.VoiceLevel;
        }
        var muted = link is not null && link.UsesMicrophone && link.IsMuted;
        var said = link is null ? null : CodebaseCallWords.State(link.Interviewer, link.Snapshot.CandidateSpeaking, muted, link.Ended);
        var key = $"{state.Clock}|{state.News}|{state.HasUnread}|{said}|{muted}|{link?.Remaining < 5 * 60}";
        if (key != drawnFor)
        {
            drawnFor = key;
            if (words.Content is Panel old) old.Children.Remove(chipOrb);
            var row = Ui.Row(7);
            if (link is not null)
            {
                // The call keeps its place: the orb, the name, the time and what the interviewer is doing.
                row.Children.Add(chipOrb);
                row.Children.Add(Ui.Text(link.Name, 12, Palette.Label, FontWeights.SemiBold));
                row.Children.Add(Ui.Text(Format.Clock(link.Remaining), 11.5, link.Remaining < 5 * 60 ? Palette.Warning : Palette.Label3, FontWeights.Medium, mono: true));
                row.Children.Add(Ui.Text(said!, 11.5, muted ? Palette.End : Palette.Label3));
                if (state.News is { } news)
                {
                    var mark = Ui.Image("sparkles", 11, Palette.Violet);
                    mark.FontWeight = FontWeights.SemiBold;
                    row.Children.Add(mark);
                    row.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 6, Height = 6, Fill = Palette.Violet });
                    row.Children.Add(Ui.Text(news, 11.5, Palette.Violet, FontWeights.Medium));
                }
            }
            else
            {
                var sparkles = Ui.Image("sparkles", 11.5, Palette.Violet);
                sparkles.FontWeight = FontWeights.SemiBold;
                row.Children.Add(sparkles);
                row.Children.Add(Ui.Text("Assistant", 12, Palette.Label, FontWeights.SemiBold));
                if (state.News is { } news)
                {
                    row.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 6, Height = 6, Fill = Palette.Violet });
                    row.Children.Add(Ui.Text(news, 11.5, Palette.Violet, FontWeights.Medium));
                }
            }
            row.Children.Add(Ui.Image("sidebar.right", 11, Palette.Label3));
            foreach (var child in row.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
            words.Content = row;
            AutomationProperties.SetName(this, state.News is { } words2 ? $"Show the assistant, {words2}" : "Show the assistant");
        }
        var muteKey = link is not null && link.UsesMicrophone ? $"{link.IsMuted}|{link.IsLive}|{model.IsFinished}" : null;
        if (muteKey == muteFor) return;
        muteFor = muteKey;
        mute.Content = link is not null && link.UsesMicrophone ? CodebaseMuteButton.Make(link, 22, 10.5, model.IsFinished) : null;
    }
}

/// The column dragged (or narrowed with the header's button) to the 112 point strip: the assistant's mark with the new-reply dot, its name, its
/// state and the newest reply's first words, and Ask. A click anywhere, or Ask, opens it to its last full width with the field focused.
public sealed partial class CodebaseSideStrip : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly AppModel app;
    private readonly Action relayout;
    private string? drawnFor;

    public CodebaseSideStrip(PracticeModel model, CodebaseRoom codebase, AppModel app, Action relayout)
    {
        this.model = model;
        this.codebase = codebase;
        this.app = app;
        this.relayout = relayout;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
        this.Help("Open the assistant · drag the divider to set its width");
        Draw();
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            if (model.CodebaseInterview is { } link) { link.PropertyChanged -= Changed; link.PropertyChanged += Changed; }
            Draw();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= Changed;
            if (model.CodebaseInterview is { } link) link.PropertyChanged -= Changed;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var state = new CodebaseSideState(model.CodebaseInterview, codebase);
        if (model.CodebaseInterview is { } link)
        {
            DrawCall(link, state);
            return;
        }
        var key = $"{state.Clock}|{state.News}|{state.HasUnread}|{state.Excerpt}|{model.IsFinished}";
        if (key == drawnFor) return;
        drawnFor = key;
        var column = new StackPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        var sparkles = Ui.Image("sparkles", 16, Palette.Violet);
        sparkles.FontWeight = FontWeights.SemiBold;
        sparkles.HorizontalAlignment = HorizontalAlignment.Center;
        sparkles.VerticalAlignment = VerticalAlignment.Center;
        var mark = new Grid { Width = 40, Height = 40, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 20, 0, 0) };
        mark.Children.Add(new Border { CornerRadius = new CornerRadius(11), Background = Palette.VioletFill, Child = sparkles });
        if (state.HasUnread)
        {
            mark.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse
            {
                Width = 8, Height = 8, Fill = Palette.Violet, Stroke = Palette.Panel, StrokeThickness = 1.5, HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -3, -3, 0),
            });
        }
        column.Children.Add(mark);
        var name = Ui.Text("Assistant", 12, Palette.Label, FontWeights.SemiBold);
        name.HorizontalAlignment = HorizontalAlignment.Center;
        name.Margin = new Thickness(0, 12, 0, 0);
        column.Children.Add(name);
        var news = Ui.Text(state.News ?? "Ready", 10.5, state.News is null ? Palette.Label3 : Palette.Violet, FontWeights.SemiBold);
        news.HorizontalAlignment = HorizontalAlignment.Center;
        news.Margin = new Thickness(0, 2, 0, 0);
        column.Children.Add(news);
        if (state.Excerpt is { } excerpt)
        {
            var words = Ui.Text(excerpt, 11.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            words.TextAlignment = TextAlignment.Center;
            words.MaxLines = 3;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Margin = new Thickness(10, 14, 10, 0);
            column.Children.Add(words);
        }
        var ask = new OpenGrindButton(OpenGrindButton.Label("text.bubble", "Ask", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary,
            OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 16, 0, 0) };
        ask.Click += (_, _) => Open();
        Sheet.Enable(ask, !model.IsFinished);
        column.Children.Add(ask);
        var hint = new KeyHint(KeyHint.Windows("⌥⌘I")) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 8, 0, 14) };
        column.Children.Add(hint);
        var tap = new Grid { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        tap.Children.Add(column);
        tap.Tapped += (_, _) => Open();
        Content = tap;
        AutomationProperties.SetName(this, state.News is { } words2 ? $"Assistant, {words2}" : "Assistant");
    }

    private SamOrb? callOrb;
    private FollowingCaption? callCaption;

    /// An Interview's strip: the call first (the time, the orb, the name, what the interviewer is doing, the caption and mute), then the assistant's
    /// mark with its dot and Ask.
    private void DrawCall(CodebaseInterviewLink link, CodebaseSideState state)
    {
        var muted = link.UsesMicrophone && link.IsMuted;
        callOrb ??= new SamOrb(SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking), 48) { HorizontalAlignment = HorizontalAlignment.Center, Voice = link.Interview.VoiceLevel };
        callOrb.Mood = SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking);
        callOrb.Level = link.MicrophoneLevel;
        callCaption ??= new FollowingCaption(" ", 12, FontWeights.Medium, 3, null) { Margin = new Thickness(10, 12, 10, 0) };
        var line = link.Caption;
        callCaption.Update(line?.Text ?? " ", link.Interviewer != InterviewerState.Speaking, link.Snapshot.HeardOfLine);
        callCaption.Opacity = line is null ? 0 : 1;
        var said = CodebaseCallWords.State(link.Interviewer, link.Snapshot.CandidateSpeaking, muted, link.Ended);
        var key = $"call|{Format.Clock(link.Remaining)}|{said}|{muted}|{link.IsLive}|{state.HasUnread}|{model.IsFinished}|{link.UsesMicrophone}";
        if (key == drawnFor) return;
        drawnFor = key;
        if (callOrb.Parent is Panel oldOrb) oldOrb.Children.Remove(callOrb);
        if (callCaption.Parent is Panel oldCaption) oldCaption.Children.Remove(callCaption);
        var grid = new Grid();
        for (var i = 0; i < 4; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        for (var i = 0; i < 3; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var time = Ui.Text(Format.Clock(link.Remaining), 13, link.Remaining < 5 * 60 ? Palette.Warning : Palette.Label, FontWeights.Medium, mono: true);
        time.HorizontalAlignment = HorizontalAlignment.Center;
        time.Margin = new Thickness(0, 16, 0, 0);
        callOrb.Margin = new Thickness(0, 18, 0, 0);
        var name = Ui.Text(link.Name, 12, Palette.Label, FontWeights.SemiBold);
        name.HorizontalAlignment = HorizontalAlignment.Center;
        name.Margin = new Thickness(0, 12, 0, 0);
        var words = Ui.Text(said, 10.5, muted ? Palette.End : Palette.AccentText, FontWeights.SemiBold);
        words.HorizontalAlignment = HorizontalAlignment.Center;
        words.Margin = new Thickness(0, 2, 0, 0);
        var mute = new ContentPresenter { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) };
        if (link.UsesMicrophone) mute.Content = CodebaseMuteButton.Make(link, 30, 13, model.IsFinished);
        var rule = Hairline.Make();
        rule.Margin = new Thickness(0, 12, 0, 0);
        var sparkles = Ui.Image("sparkles", 12.5, Palette.Violet);
        sparkles.FontWeight = FontWeights.SemiBold;
        sparkles.HorizontalAlignment = HorizontalAlignment.Center;
        sparkles.VerticalAlignment = VerticalAlignment.Center;
        var mark = new Grid { Width = 30, Height = 30, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 0) };
        mark.Children.Add(new Border { CornerRadius = new CornerRadius(9), Background = Palette.VioletFill, Child = sparkles });
        if (state.HasUnread)
        {
            mark.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse
            {
                Width = 7, Height = 7, Fill = Palette.Violet, Stroke = Palette.Panel, StrokeThickness = 1.5, HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -3, -3, 0),
            });
        }
        var ask = new OpenGrindButton(OpenGrindButton.Label("text.bubble", "Ask", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary,
            OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 8, 0, 14) };
        ask.Click += (_, _) => Open();
        Sheet.Enable(ask, !model.IsFinished);
        FrameworkElement[] rows = [time, callOrb, name, words, callCaption, mute, rule, Ui.Column(0, mark, ask)];
        for (var i = 0; i < rows.Length; i++)
        {
            Grid.SetRow(rows[i], i);
            grid.Children.Add(rows[i]);
        }
        var tap = new Grid { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        tap.Children.Add(grid);
        // A click on mute stays a click on mute: only the strip itself opens the column.
        tap.Tapped += (_, e) => { if (!OnButton(e.OriginalSource as DependencyObject, tap)) Open(); };
        Content = tap;
        AutomationProperties.SetName(this, state.News is { } news ? $"{link.Name}, {said}; assistant, {news}" : $"{link.Name}, {said}");
    }

    private static bool OnButton(DependencyObject? source, DependencyObject top)
    {
        for (var node = source; node is not null && node != top; node = VisualTreeHelper.GetParent(node))
            if (node is Microsoft.UI.Xaml.Controls.Primitives.ButtonBase) return true;
        return false;
    }

    /// Back to the width it had before it became the strip, the field ready to type in.
    private void Open()
    {
        codebase.WantsPromptFocus = true;
        var open = double.TryParse(app.Defaults.Get(RoomDefaults.OpenWidthKey(RoomDefaults.AssistantWidthKey)), NumberStyles.Float, CultureInfo.InvariantCulture, out var stored)
            ? stored : RoomColumnLayout.InterviewerDefault;
        app.Defaults.Set(RoomDefaults.AssistantWidthKey, Math.Max(open, RoomColumnLayout.InterviewerFullMin).ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
        relayout();
    }
}

#endif
