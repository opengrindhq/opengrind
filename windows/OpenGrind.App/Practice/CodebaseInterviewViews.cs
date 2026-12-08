using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// The Codebase room's right column: the assistant in a With AI format; in an Interview the interviewer's call (the call's designs, 2 Dec), which
/// shares the column with the assistant With AI: the call open with the assistant folded to its header (the default), both open with a grip
/// between them, or the assistant open with the call folded to a bar. The call never goes away. On your own's interviewer and help's teacher take
/// the column whole. While it is on screen it marks what it shows as seen, so the hidden column's tile and the strip know what is new.
public sealed partial class CodebaseSidePanel : UserControl
{
    public const string CallShareKey = "room.codebaseCallShare";

    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly AppModel app;
    private readonly Action relayout;
    private readonly Grid grid = new();
    private CodebaseAssistantPanel? assistant;
    private string? drawnFor;
    private CodebaseInterviewLink? watching;

    public CodebaseSidePanel(PracticeModel model, CodebaseRoom codebase, AppModel app, Action relayout)
    {
        this.model = model;
        this.codebase = codebase;
        this.app = app;
        this.relayout = relayout;
        Content = grid;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) =>
        {
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            codebase.PropertyChanged -= RoomChanged;
            codebase.PropertyChanged += RoomChanged;
            Watch();
            Draw();
            MarkSeen();
        };
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= ModelChanged;
            codebase.PropertyChanged -= RoomChanged;
            if (watching is not null) watching.PropertyChanged -= LinkChanged;
            watching = null;
        };
    }

    /// An Interview With AI: the call and the assistant in one column.
    private bool TwoSections => model.CodebaseInterview is not null && model.CodebaseHelp is null && codebase.Format.WithAI;

    private CodebaseColumnState Column => TwoSections ? model.CodebaseInterview!.Column : CodebaseColumnState.Call;

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PracticeModel.CodebaseHelp) or nameof(PracticeModel.IsFinished))
        {
            Watch();
            Draw();
        }
    }

    private void RoomChanged(object? sender, PropertyChangedEventArgs e) => MarkSeen();

    private void LinkChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CodebaseInterviewLink.Transcript)) MarkSeen();
        if (e.PropertyName == nameof(CodebaseInterviewLink.Column))
        {
            Draw();
            MarkSeen();
        }
    }

    /// The link whose lines this column shows: help's teacher, else the Interview's interviewer.
    private void Watch()
    {
        var link = model.CodebaseHelp ?? model.CodebaseInterview;
        if (ReferenceEquals(link, watching)) return;
        if (watching is not null) watching.PropertyChanged -= LinkChanged;
        watching = link;
        if (watching is not null) watching.PropertyChanged += LinkChanged;
    }

    /// Both open: the call's share of the column's height, as the grip left it.
    private double CallShare =>
        CodebaseColumnState.CallShare(double.TryParse(app.Defaults.Get(CallShareKey), NumberStyles.Float, CultureInfo.InvariantCulture, out var share)
            ? share : CodebaseColumnStateExtensions.DefaultCallShare);

    private void Draw()
    {
        var link = model.CodebaseHelp ?? model.CodebaseInterview;
        var key = $"{link is null}|{model.CodebaseHelp is not null}|{TwoSections}|{Column}|{codebase.Format.WithAI}|{model.IsFinished}";
        if (key == drawnFor) return;
        drawnFor = key;
        grid.Children.Clear();
        grid.RowDefinitions.Clear();
        if (codebase.Format.WithAI && assistant is null)
        {
            // Only an Interview's assistant folds, and its fold moves the column; where it is the whole column, its header narrows it to the strip.
            assistant = TwoSections && model.CodebaseInterview is { } interview
                ? new CodebaseAssistantPanel(model, codebase, app, relayout, () => interview.Column.AssistantFolded,
                    folded => interview.Column = folded ? interview.Column.FoldingAssistant : interview.Column.OpeningAssistant)
                : new CodebaseAssistantPanel(model, codebase, app, relayout);
        }
        if (model.CodebaseHelp is { } help)
        {
            Add(new CodebaseInterviewerPane(help, app, model.IsFinished, () => _ = app.TurnOffCodebaseHelp(model)), new GridLength(1, GridUnitType.Star));
        }
        else if (model.CodebaseInterview is { } link2 && TwoSections && assistant is not null)
        {
            switch (link2.Column)
            {
                case CodebaseColumnState.Call:
                    Add(new CodebaseInterviewerPane(link2, app, model.IsFinished), new GridLength(1, GridUnitType.Star));
                    Add(Hairline.Make(), GridLength.Auto);
                    Add(assistant, GridLength.Auto);
                    break;
                case CodebaseColumnState.Assistant:
                    Add(new CodebaseCallBar(link2, model.IsFinished), GridLength.Auto);
                    Add(assistant, new GridLength(1, GridUnitType.Star));
                    break;
                case CodebaseColumnState.Both:
                    var share = CallShare;
                    var callRow = Add(new CodebaseInterviewerPane(link2, app, model.IsFinished, beside: true), new GridLength(share, GridUnitType.Star));
                    var restRow = new RowDefinition { Height = new GridLength(1 - share, GridUnitType.Star) };
                    Add(new CodebaseSplitGrip(this, callRow, restRow, stored => Remember(stored)), GridLength.Auto);
                    grid.RowDefinitions.Add(restRow);
                    Grid.SetRow(assistant, grid.RowDefinitions.Count - 1);
                    grid.Children.Add(assistant);
                    break;
            }
            assistant.FoldChanged();
        }
        else if (model.CodebaseInterview is { } alone)
        {
            Add(new CodebaseInterviewerPane(alone, app, model.IsFinished), new GridLength(1, GridUnitType.Star));
        }
        else if (assistant is not null)
        {
            Add(assistant, new GridLength(1, GridUnitType.Star));
            assistant.FoldChanged();
        }
        MarkSeen();
    }

    private RowDefinition Add(FrameworkElement element, GridLength height)
    {
        var row = new RowDefinition { Height = height };
        grid.RowDefinitions.Add(row);
        Grid.SetRow(element, grid.RowDefinitions.Count - 1);
        grid.Children.Add(element);
        return row;
    }

    private void Remember(double share)
    {
        app.Defaults.Set(CallShareKey, CodebaseColumnState.CallShare(share).ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    /// What the open sections show is seen. The call is always on screen, as a bar at least, so its lines are.
    private void MarkSeen()
    {
        if (!(TwoSections && Column.AssistantFolded)) codebase.RepliesSeen();
        codebase.SaidSeen(CodebaseSideState.Said(model.CodebaseHelp ?? model.CodebaseInterview));
    }
}

/// Both open: the grip between the call and the assistant shares the column's height, and the split is remembered.
internal sealed partial class CodebaseSplitGrip : UserControl
{
    private readonly Border pill = new() { Width = 32, Height = 4, CornerRadius = new CornerRadius(2), Background = Palette.Line2, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 4, 0, 0) };
    private double? from;
    private double startY;

    public CodebaseSplitGrip(FrameworkElement column, RowDefinition call, RowDefinition rest, Action<double> remember)
    {
        var face = new Grid { Height = 10, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Top;
        face.Children.Add(rule);
        face.Children.Add(pill);
        Content = face;
        IsTabStop = false;
        ProtectedCursor = Microsoft.UI.Input.InputSystemCursor.Create(Microsoft.UI.Input.InputSystemCursorShape.SizeNorthSouth);
        this.Help("Drag to share the column between the call and the assistant");
        AutomationProperties.SetName(this, "Drag to share the column");
        Hover.Track(this, (hovering, _) => pill.Background = hovering || from is not null ? Palette.Label3 : Palette.Line2);
        PointerPressed += (_, e) =>
        {
            if (!CapturePointer(e.Pointer)) return;
            e.Handled = true;
            from = CodebaseColumnState.CallShare(call.Height.Value / Math.Max(call.Height.Value + rest.Height.Value, 0.0001));
            startY = e.GetCurrentPoint(column).Position.Y;
        };
        PointerMoved += (_, e) =>
        {
            if (from is not { } start || column.ActualHeight <= 0) return;
            var share = CodebaseColumnState.CallShare(start + (e.GetCurrentPoint(column).Position.Y - startY) / column.ActualHeight);
            call.Height = new GridLength(share, GridUnitType.Star);
            rest.Height = new GridLength(1 - share, GridUnitType.Star);
        };
        void End(PointerRoutedEventArgs e)
        {
            if (from is null) return;
            from = null;
            ReleasePointerCapture(e.Pointer);
            remember(call.Height.Value);
            pill.Background = Palette.Line2;
        }
        PointerReleased += (_, e) => End(e);
        PointerCaptureLost += (_, _) => { if (from is not null) { from = null; remember(call.Height.Value); } };
    }
}

/// The interviewer's call in a Codebase room (2 Dec), the interview room's pieces in the narrow column: the time left with the round's plan, the
/// orb with the name from settings and what they are doing, the live caption, the dock (the microphone, its level, mute with Ctrl+M, hold to talk,
/// captions and the typed line; the reply field in its place in the text modes), and the transcript below, folded with Ctrl+T. Help's teacher has
/// the same call with Turn off help where the time is, and its failure card.
public sealed partial class CodebaseInterviewerPane : UserControl
{
    /// The links whose remembered transcript choice has been read from the app's defaults (the Mac's link reads it itself).
    private static readonly ConditionalWeakTable<CodebaseInterviewLink, object> remembered = [];

    private readonly CodebaseInterviewLink link;
    private readonly AppModel app;
    private readonly bool isFinished;
    /// Help's Turn off help, where an Interview has its time left; null in an Interview.
    private readonly Action? turnOff;
    /// Both open (With AI): the orb beside the caption and no transcript, with a chevron that folds the call to its bar.
    private readonly bool beside;
    private readonly CodebaseCallClock? clock;
    private readonly InterviewerTile? tile;
    private readonly SamOrb? besideOrb;
    private readonly FollowingCaption caption;
    private readonly ContentPresenter card = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter muted = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly CodebaseCallDock dock;
    private readonly ContentPresenter hold = new() { HorizontalAlignment = HorizontalAlignment.Center };
    private readonly ContentPresenter typed = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly SpeakersHint hint = new() { Margin = new Thickness(20, 8, 20, 0) };
    private readonly RowDefinition spacerRow = new();
    private readonly RowDefinition transcriptRow = new();
    private readonly Rectangle rule = Hairline.Make();
    private readonly TranscriptHeader? header;
    private readonly TranscriptView? transcript;
    private readonly OutputRouteWatcher route = new();
    private TalkKeyMonitor? talkMonitor;
    private CodebaseReplyField? typedField;
    private bool typing;
    private string? cardFor;
    private string? holdFor;
    private Guid? captionFor;
    private bool observing;

    public CodebaseInterviewerPane(CodebaseInterviewLink link, AppModel app, bool isFinished, Action? turnOff = null, bool beside = false)
    {
        this.link = link;
        this.app = app;
        this.isFinished = isFinished;
        this.turnOff = turnOff;
        this.beside = beside;
        if (!remembered.TryGetValue(link, out _))
        {
            remembered.Add(link, new object());
            link.ShowTranscript = app.Defaults.Get(RoomDefaults.ShowTranscriptKey) != "false";
        }
        var grid = new Grid();
        for (var i = 0; i < 9; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(spacerRow);
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(transcriptRow);
        void Put(FrameworkElement element, int row)
        {
            Grid.SetRow(element, row);
            grid.Children.Add(element);
        }
        FrameworkElement top;
        if (turnOff is { } off)
        {
            var sparkles = Ui.Image("sparkles", 12, Palette.AccentText);
            sparkles.FontWeight = FontWeights.SemiBold;
            sparkles.VerticalAlignment = VerticalAlignment.Center;
            var help = Ui.Text("Help", 13, Palette.Label, FontWeights.SemiBold);
            help.VerticalAlignment = VerticalAlignment.Center;
            var button = new OpenGrindButton(OpenGrindButton.Words("Turn off help", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            button.Click += (_, _) => off();
            button.Help("The teacher leaves; the practice goes on as yours");
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(Ui.Row(8, sparkles, help));
            Grid.SetColumn(button, 2);
            row.Children.Add(button);
            top = row;
        }
        else
        {
            clock = new CodebaseCallClock(link);
            if (beside)
            {
                var row = new Grid { ColumnSpacing = 4 };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.Children.Add(clock);
                var fold = new IconButton("chevron.up", "Fold the call", () => link.Column = link.Column.FoldingCall, help: "Fold the call to a bar", size: 24, iconSize: 10)
                { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -3, 0, 0) };
                Grid.SetColumn(fold, 1);
                row.Children.Add(fold);
                top = row;
            }
            else
            {
                top = clock;
            }
        }
        top.Margin = new Thickness(16, 14, 16, 0);
        Put(top, 0);
        if (beside)
        {
            besideOrb = new SamOrb(SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking), 46) { VerticalAlignment = VerticalAlignment.Center, Voice = link.Interview.VoiceLevel };
            caption = new FollowingCaption(" ", 13, FontWeights.Medium, 3, 90, alignment: TextAlignment.Left) { VerticalAlignment = VerticalAlignment.Center };
            var row = new Grid { ColumnSpacing = 12, Margin = new Thickness(16, 14, 16, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(besideOrb);
            Grid.SetColumn(caption, 1);
            row.Children.Add(caption);
            Put(row, 1);
        }
        else
        {
            tile = new InterviewerTile(link.Name, link.Interview.Setup.Strictness, link.Interviewer, link.Snapshot.CandidateSpeaking, link.MicrophoneLevel,
                link.Interview.VoiceLevel, isMentor: link.IsHelp, orbSize: 72, status: Capitalised(StateWords), muted: MutedState);
            Put(tile, 1);
            caption = new FollowingCaption(" ", 14, FontWeights.Medium, 3, 130) { Margin = new Thickness(18, 12, 18, 0) };
            Put(caption, 2);
        }
        Motion.Ease(caption, TimeSpan.FromMilliseconds(200));
        card.Margin = new Thickness(12, 12, 12, 0);
        Put(card, 3);
        muted.Margin = new Thickness(12, 12, 12, 0);
        Put(muted, 4);
        dock = new CodebaseCallDock(link, isFinished, () => typing, on => { typing = on; Refresh(); }) { Margin = new Thickness(12, 12, 12, 0) };
        Put(dock, 5);
        hold.Margin = new Thickness(0, 8, 0, 0);
        Put(hold, 6);
        typed.Margin = new Thickness(12, 8, 12, 0);
        Put(typed, 7);
        Put(hint, 8);
        if (!beside)
        {
            rule.Margin = new Thickness(0, 14, 0, 0);
            Put(rule, 10);
            header = new TranscriptHeader(link.ShowTranscript, ToggleTranscript) { Margin = new Thickness(16, 0, 16, 0) };
            Put(header, 11);
            transcript = new TranscriptView(Items, link.Name);
            Motion.Ease(transcript, TimeSpan.FromMilliseconds(250));
            Put(transcript, 12);
        }
        Content = grid;
        IsTabStop = false;
        LayTranscript();
        Refresh();
        Loaded += (_, _) =>
        {
            Observe(true);
            if (link.UsesMicrophone) route.Start();
            InstallTalkKey();
            Refresh();
        };
        Unloaded += (_, _) =>
        {
            Observe(false);
            route.Stop();
            talkMonitor?.Stop();
            talkMonitor = null;
        };
    }

    private List<TranscriptItem> Items => Captions.Transcript(link.Lines, link.Caption).Select(e => (TranscriptItem)new TranscriptItem.Line(e)).ToList();

    /// The transcript's own fold (its header), remembered as the interview room's.
    private void ToggleTranscript()
    {
        link.ToggleTranscript();
        Remember(app, link);
    }

    /// The choice kept in the app's defaults, as the interview room keeps it.
    public static void Remember(AppModel app, CodebaseInterviewLink link)
    {
        app.Defaults.Set(RoomDefaults.ShowTranscriptKey, link.ShowTranscript ? "true" : "false");
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private void LayTranscript()
    {
        if (beside || header is null || transcript is null)
        {
            spacerRow.Height = new GridLength(1, GridUnitType.Star);
            transcriptRow.Height = new GridLength(0);
            return;
        }
        var shown = link.ShowTranscript;
        header.Expanded = shown;
        if (tile is not null) tile.Margin = new Thickness(0, shown ? 20 : 40, 0, 0);
        caption.Limits(shown ? 130 : 320, null);
        spacerRow.Height = shown ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        transcriptRow.Height = shown ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        transcript.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
        transcript.Opacity = shown ? 1 : 0;
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on)
        {
            link.PropertyChanged += Changed;
            route.PropertyChanged += Changed;
        }
        else
        {
            link.PropertyChanged -= Changed;
            route.PropertyChanged -= Changed;
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CodebaseInterviewLink.ShowTranscript)) LayTranscript();
        if (e.PropertyName == nameof(CodebaseInterviewLink.State)) InstallTalkKey();
        Refresh();
    }

    /// Push-to-talk's key for this call while it is on screen, as the interview room's.
    private void InstallTalkKey()
    {
        if (talkMonitor is not null || link.PreviewMode is not null || link.TalkKey is not { } key || !IsLoaded) return;
        talkMonitor = new TalkKeyMonitor(key, null, held => link.SetTalkHeld(held));
    }

    /// The interviewer's state under the name.
    private string StateWords => CodebaseCallWords.State(link.Interviewer, link.Snapshot.CandidateSpeaking, link.UsesMicrophone && link.IsMuted, link.Ended);

    private bool MutedState => link.UsesMicrophone && link.IsMuted && link.Interviewer is not (InterviewerState.Speaking or InterviewerState.Thinking) && !link.Ended;

    public static string Capitalised(string words) => words.Length == 0 ? words : char.ToUpperInvariant(words[0]) + words[1..];

    /// Voice on speakers: the microphone can hear the interviewer.
    private bool ShowsSpeakersHint => link.PreviewMode is null && link.IsLive && link.UsesMicrophone && link.InterviewerSpeaks && route.Route != OutputRoute.Headphones;

    private void Refresh()
    {
        clock?.Update();
        var mood = SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking);
        tile?.Update(link.Interviewer, link.Snapshot.CandidateSpeaking, link.MicrophoneLevel, Capitalised(StateWords), MutedState);
        if (besideOrb is not null)
        {
            besideOrb.Mood = mood;
            besideOrb.Level = link.MicrophoneLevel;
        }
        var line = link.Caption;
        caption.Update(line?.Text ?? " ", link.Interviewer != InterviewerState.Speaking, link.Snapshot.HeardOfLine);
        caption.Opacity = line is null ? 0 : 1;
        if (line?.Id != captionFor)
        {
            captionFor = line?.Id;
            AutomationProperties.SetName(caption, line is { } l ? $"Caption: {l.Text}" : "");
        }
        AutomationProperties.SetAccessibilityView(caption, link.CaptionsShown ? Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Content : Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        DrawCard();
        muted.Content = link.UsesMicrophone && link.IsMuted ? MutedLine() : null;
        muted.Visibility = muted.Content is null ? Visibility.Collapsed : Visibility.Visible;
        dock.Refresh();
        var holdKey = link.UsesMicrophone && link.TalkKey is { } talk ? talk.ToString() : null;
        if (holdKey != holdFor)
        {
            holdFor = holdKey;
            hold.Content = link.UsesMicrophone && link.TalkKey is { } key
                ? new HoldToTalkControl(key, link.Name, () => (link.IsTalkHeld, link.IsMuted, link.IsLive), link.SetTalkHeld, link)
                : null;
        }
        hold.Visibility = hold.Content is null ? Visibility.Collapsed : Visibility.Visible;
        if (link.UsesMicrophone && typing)
        {
            typedField ??= new CodebaseReplyField(link);
            if (!ReferenceEquals(typed.Content, typedField))
            {
                typed.Content = typedField;
                typedField.FocusSoon();
            }
            typedField.IsEnabled = !isFinished;
        }
        else
        {
            typed.Content = null;
        }
        typed.Visibility = typed.Content is null ? Visibility.Collapsed : Visibility.Visible;
        hint.Visibility = ShowsSpeakersHint ? Visibility.Visible : Visibility.Collapsed;
        if (transcript is not null && link.ShowTranscript) transcript.Update(Items);
    }

    private FrameworkElement MutedLine()
    {
        var glyph = Ui.Image("mic.slash", 12, Palette.End);
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Text(CodebaseCallWords.MutedLine(link.Name), 12, Palette.End, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.TextWrapping = TextWrapping.Wrap;
        var row = Ui.Row(6, glyph, words);
        row.HorizontalAlignment = HorizontalAlignment.Center;
        var line = new Border { MinHeight = 30, Padding = new Thickness(10, 5, 10, 5), CornerRadius = new CornerRadius(9), Background = Palette.EndFill, Child = row };
        AutomationProperties.SetLiveSetting(line, Microsoft.UI.Xaml.Automation.Peers.AutomationLiveSetting.Polite);
        return line;
    }

    /// Help paused: the voice's model failed. Try again, or go back to the practice, which is still theirs.
    private void DrawCard()
    {
        var cardKey = $"{link.IsHelp}|{link.TalkerFailure?.ProviderName}|{link.IsRetrying}";
        if (cardKey == cardFor) return;
        cardFor = cardKey;
        card.Content = null;
        if (link.IsHelp && link.TalkerFailure is { } failure && turnOff is { } off)
        {
            var title = Ui.Text("Help paused", 13, Palette.Label, FontWeights.SemiBold);
            var reason = Ui.Text($"The teacher's model didn't answer ({failure.ProviderName}). Your work is untouched.", 12.5, Palette.Label2);
            reason.TextWrapping = TextWrapping.Wrap;
            var retry = new OpenGrindButton(OpenGrindButton.Words("Try again", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            retry.Click += (_, _) => link.RetryTalker();
            Sheet.Enable(retry, !link.IsRetrying);
            var back = new OpenGrindButton(OpenGrindButton.Words("Back to practice", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            back.Click += (_, _) => off();
            card.Content = new Border { Padding = new Thickness(14), CornerRadius = new CornerRadius(10), Background = Palette.Raised, Child = Ui.Column(8, title, reason, Ui.Row(8, retry, back)) };
        }
        card.Visibility = card.Content is null ? Visibility.Collapsed : Visibility.Visible;
    }
}

/// "52:10 left of 60 min" in mono with the step's line at the right ("Explain · 4 of 10 min"), and under it the plan's bar. The last five minutes
/// are in the warning colour, as the Codebase Interview's clock always was; a step past its plan says so in it too. Never red.
public sealed partial class CodebaseCallClock : UserControl
{
    private readonly CodebaseInterviewLink link;
    private readonly TextBlock time = Ui.Text("", 15, Palette.Label, FontWeights.SemiBold, mono: true);
    private readonly TextBlock left = Ui.Text("", 12, Palette.Label3);
    private readonly TextBlock step = Ui.Text("", 11.5, Palette.Label2);
    private readonly CodebasePlanBar bar = new(4) { Margin = new Thickness(0, 8, 0, 0) };

    public CodebaseCallClock(CodebaseInterviewLink link)
    {
        this.link = link;
        left.MaxLines = 1;
        step.MaxLines = 1;
        step.TextTrimming = TextTrimming.CharacterEllipsis;
        var row = new Grid { ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foreach (var text in new[] { time, left, step }) text.VerticalAlignment = VerticalAlignment.Bottom;
        row.Children.Add(time);
        Grid.SetColumn(left, 1);
        row.Children.Add(left);
        Grid.SetColumn(step, 2);
        row.Children.Add(step);
        Content = Ui.Column(0, row, bar);
        IsTabStop = false;
        this.Help($"The interview runs {(int)link.Interview.Setup.DurationMinutes} minutes; the bar is its plan");
        Update();
    }

    public void Update()
    {
        var plan = link.Plan;
        time.Text = Format.Clock(link.Remaining);
        time.Foreground = link.Remaining < 5 * 60 ? Palette.Warning : Palette.Label;
        left.Text = $"left of {(int)link.Interview.Setup.DurationMinutes} min";
        step.Text = plan?.StepLine ?? "";
        step.Foreground = plan?.IsOver == true ? Palette.Warning : Palette.Label2;
        step.FontWeight = plan?.IsOver == true ? FontWeights.Medium : FontWeights.Normal;
        bar.Visibility = plan is null ? Visibility.Collapsed : Visibility.Visible;
        if (plan is not null) bar.Update(plan);
        AutomationProperties.SetName(this, $"{Format.Clock(link.Remaining)} left{(plan?.StepLine is { } line ? $", {line}" : "")}");
    }
}

/// The round's plan as a thin bar: a segment per step, as wide as its minutes, filled with the brand gradient as time passes, with a pale amber end
/// on a step past its plan.
public sealed partial class CodebasePlanBar : UserControl
{
    private readonly double height;
    private readonly Grid row = new() { ColumnSpacing = 3 };
    private List<CodebaseCallPlan.Segment> segments = [];

    public CodebasePlanBar(double height)
    {
        this.height = height;
        Height = height;
        row.Height = height;
        Content = row;
        IsTabStop = false;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        row.SizeChanged += (_, _) => Paint();
    }

    public void Update(CodebaseCallPlan plan)
    {
        var now = plan.Segments;
        if (now.SequenceEqual(segments)) return;
        segments = now;
        Paint();
    }

    private void Paint()
    {
        row.Children.Clear();
        row.ColumnDefinitions.Clear();
        var total = Math.Max(segments.Sum(s => s.Weight), 1);
        var room = Math.Max(0, row.ActualWidth - Math.Max(segments.Count - 1, 0) * 3);
        var radius = new CornerRadius(height / 2);
        for (var i = 0; i < segments.Count; i++)
        {
            var segment = segments[i];
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(segment.Weight, 0.0001), GridUnitType.Star) });
            var width = room * segment.Weight / total;
            var cell = new Grid { Height = height };
            cell.Children.Add(new Border { CornerRadius = radius, Background = Palette.Fill });
            if (segment.Filled > 0)
                cell.Children.Add(new Border { CornerRadius = radius, Background = Palette.BrandGradient, HorizontalAlignment = HorizontalAlignment.Left, Width = width * segment.Filled });
            if (segment.Over > 0)
                cell.Children.Add(new Border { CornerRadius = radius, Background = Palette.Faded(Palette.Warning, 0.35), HorizontalAlignment = HorizontalAlignment.Right, Width = width * segment.Over });
            Grid.SetColumn(cell, i);
            row.Children.Add(cell);
        }
    }
}

/// The call's dock: in a spoken round the microphone (mute, red while muted), its level and what the interviewer is doing with "Mute Ctrl+M";
/// captions; and a keyboard button that opens the typed line. In the text modes the reply field is in the microphone's place.
internal sealed partial class CodebaseCallDock : UserControl
{
    private readonly CodebaseInterviewLink link;
    private readonly bool isFinished;
    private readonly Func<bool> typing;
    private readonly Action<bool> setTyping;
    private readonly ContentPresenter input = new() { VerticalAlignment = VerticalAlignment.Center, HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter tools = new() { VerticalAlignment = VerticalAlignment.Center };
    private CodebaseReplyField? reply;
    private string? inputFor;
    private string? toolsFor;

    public CodebaseCallDock(CodebaseInterviewLink link, bool isFinished, Func<bool> typing, Action<bool> setTyping)
    {
        this.link = link;
        this.isFinished = isFinished;
        this.typing = typing;
        this.setTyping = setTyping;
        var row = new Grid { ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(input);
        Grid.SetColumn(tools, 1);
        row.Children.Add(tools);
        Content = new Border
        {
            Padding = new Thickness(6), CornerRadius = new CornerRadius(13), Background = Palette.Raised, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1),
            Child = row,
        };
        IsTabStop = false;
        Refresh();
    }

    public void Refresh()
    {
        if (link.UsesTypedInput)
        {
            // The one reply field for the call's life: drawn again it would lose what is typed and the keyboard.
            reply ??= new CodebaseReplyField(link);
            if (!ReferenceEquals(input.Content, reply)) input.Content = reply;
            reply.IsEnabled = !isFinished;
            inputFor = null;
        }
        else
        {
            var muted = link.IsMuted;
            var line = CodebaseCallWords.DockLine(link.Name, link.Interviewer, link.Snapshot.CandidateSpeaking, muted);
            var key = $"{muted}|{link.IsLive}|{line}|{Math.Round(link.MicrophoneLevel, 2)}";
            if (key != inputFor)
            {
                inputFor = key;
                input.Content = Microphone(muted, line);
            }
        }
        var toolsKey = $"{link.ReadsReplies}|{link.ShowCaptions}|{link.UsesMicrophone}|{typing()}";
        if (toolsKey == toolsFor) return;
        toolsFor = toolsKey;
        var row = Ui.Row(6);
        row.VerticalAlignment = VerticalAlignment.Center;
        // Without a voice the captions are the replies, so there is nothing to switch off.
        if (!link.ReadsReplies)
        {
            row.Children.Add(new Rectangle { Width = 1, Height = 22, Fill = Palette.Line2, Margin = new Thickness(2, 0, 2, 0), VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(new IconButton("captions.bubble", "Captions", () => link.ShowCaptions = !link.ShowCaptions,
                help: link.ShowCaptions ? "Hide captions (Ctrl+Shift+C)" : "Show captions (Ctrl+Shift+C)", isOn: link.ShowCaptions, size: 34, iconSize: 15));
        }
        if (link.UsesMicrophone)
        {
            var on = typing();
            row.Children.Add(new IconButton("keyboard", on ? "Hide the typed line" : $"Type to {link.Name}", () => setTyping(!typing()), help: "Type instead", isOn: on, size: 34, iconSize: 15));
        }
        tools.Content = row;
    }

    private FrameworkElement Microphone(bool muted, string line)
    {
        var mute = CodebaseMuteButton.Make(link, 34, 14, isFinished);
        var meter = new LevelMeterBars(link.MicrophoneLevel, Palette.AccentText, 5) { VerticalAlignment = VerticalAlignment.Center };
        var state = Ui.Text(line, 12.5, muted ? Palette.End : Palette.Label, FontWeights.SemiBold);
        state.MaxLines = 1;
        state.TextTrimming = TextTrimming.CharacterEllipsis;
        var word = Ui.Text(muted ? "Unmute" : "Mute", 11, muted ? Palette.End : Palette.Label3);
        word.VerticalAlignment = VerticalAlignment.Center;
        var hint = new KeyHint("Ctrl+M", KeyHint.StyleKind.Plain, muted ? Palette.End : Palette.Label3) { VerticalAlignment = VerticalAlignment.Center };
        var block = Ui.Column(1, state, Ui.Row(5, word, hint));
        block.VerticalAlignment = VerticalAlignment.Center;
        block.Margin = new Thickness(2, 0, 0, 0);
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(mute);
        Grid.SetColumn(meter, 1);
        row.Children.Add(meter);
        Grid.SetColumn(block, 2);
        row.Children.Add(block);
        return row;
    }
}

/// The line typed to the interviewer: Enter sends, Shift+Enter starts a new line; up to four lines before it scrolls.
internal sealed partial class CodebaseReplyField : UserControl
{
    private readonly CodebaseInterviewLink link;
    private readonly TextBox box;
    private readonly Border well;

    public CodebaseReplyField(CodebaseInterviewLink link)
    {
        this.link = link;
        var prompt = $"Reply to {link.Name}…";
        var field = new PromptedField(prompt, prompt, well: false) { VerticalAlignment = VerticalAlignment.Center };
        box = field.Box;
        box.AcceptsReturn = true;
        box.TextWrapping = TextWrapping.Wrap;
        box.MaxHeight = 4 * Math.Round(13 * 1.19) + 4;
        box.Text = link.Draft;
        box.TextChanged += (_, _) =>
        {
            if (link.Draft == box.Text) return;
            link.Draft = box.Text;
            link.DraftChanged();
        };
        box.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != VirtualKey.Enter) return;
            var shift = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
            if (shift) return;
            e.Handled = true;
            link.Send();
            box.Text = link.Draft;
        };
        var hint = new KeyHint("Enter") { VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(field);
        Grid.SetColumn(hint, 1);
        row.Children.Add(hint);
        well = new Border
        {
            Padding = new Thickness(12, 8, 8, 8), MinHeight = 34, CornerRadius = new CornerRadius(9), Background = Palette.Panel, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = row, VerticalAlignment = VerticalAlignment.Center,
        };
        box.GotFocus += (_, _) => { well.BorderBrush = Palette.AccentColor; well.BorderThickness = new Thickness(1.5); };
        box.LostFocus += (_, _) => { well.BorderBrush = Palette.Line; well.BorderThickness = new Thickness(1); };
        Content = well;
        IsTabStop = false;
        Loaded += (_, _) => { link.PropertyChanged -= Changed; link.PropertyChanged += Changed; Changed(null, new PropertyChangedEventArgs(null)); };
        Unloaded += (_, _) => link.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(CodebaseInterviewLink.Draft) && box.Text != link.Draft) box.Text = link.Draft;
        box.IsEnabled = IsEnabled && link.IsLive;
    }

    /// Opened from the dock's keyboard button: the cursor goes in once it is on screen.
    public async void FocusSoon()
    {
        await Task.Delay(120);
        box.Focus(FocusState.Programmatic);
    }
}

/// The call's mute button wherever the call is: red while muted, as the dock's.
internal static class CodebaseMuteButton
{
    public static FrameworkElement Make(CodebaseInterviewLink link, double size, double iconSize, bool isFinished)
    {
        var muted = link.IsMuted;
        var glyph = Ui.Image(muted ? "mic.slash.fill" : "mic.fill", iconSize, muted ? Palette.End : Palette.Label);
        glyph.FontWeight = FontWeights.Medium;
        var face = new Border
        {
            Width = size, Height = size, CornerRadius = new CornerRadius(size * 0.27), Background = muted ? Palette.EndFill : Palette.Panel,
            BorderBrush = muted ? Palette.Faded(Palette.End, 0.25) : Palette.Line, BorderThickness = new Thickness(1), Child = glyph,
        };
        var mute = new PlainButton { Content = face, Width = size, Height = size, IsEnabled = link.IsLive && !isFinished, VerticalAlignment = VerticalAlignment.Center };
        mute.Opacity = mute.IsEnabled ? 1 : 0.45;
        mute.Click += (_, _) => link.ToggleMute();
        mute.Help(muted ? "Unmute (Ctrl+M)" : "Mute (Ctrl+M)");
        AutomationProperties.SetName(mute, muted ? "Unmute microphone" : "Mute microphone");
        return mute;
    }
}

/// The call folded to a bar while the assistant has the column: a small orb, the name and what they are doing, the clock and the step's line, mute,
/// captions and a chevron that opens the call, the plan's bar, and the last line said on one line. While the interviewer speaks the bar grows to
/// show the whole caption, then settles back to one line; it never takes the column or the keyboard.
public sealed partial class CodebaseCallBar : UserControl
{
    private readonly CodebaseInterviewLink link;
    private readonly bool isFinished;
    private readonly SamOrb orb;
    private readonly TextBlock name;
    private readonly TextBlock state = Ui.Text("", 11, Palette.Label3);
    private readonly TextBlock time = Ui.Text("", 12.5, Palette.Label, FontWeights.SemiBold, mono: true);
    private readonly TextBlock step = Ui.Text("", 11, Palette.Label3);
    private readonly ContentPresenter buttons = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly CodebasePlanBar bar = new(3);
    private readonly FollowingCaption caption = new(" ", 13, FontWeights.Normal, 3, 120, alignment: TextAlignment.Left);
    private readonly TextBlock last = new() { MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly Border face = new() { Padding = new Thickness(14, 9, 10, 9) };
    private string? buttonsFor;
    private bool observing;

    public CodebaseCallBar(CodebaseInterviewLink link, bool isFinished)
    {
        this.link = link;
        this.isFinished = isFinished;
        orb = new SamOrb(SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking), 26, showsAura: false) { VerticalAlignment = VerticalAlignment.Center, Voice = link.Interview.VoiceLevel };
        name = Ui.Text(link.Name, 12.5, Palette.Label, FontWeights.SemiBold);
        name.MaxLines = 1;
        state.MaxLines = 1;
        var who = Ui.Column(0, name, state);
        who.VerticalAlignment = VerticalAlignment.Center;
        time.HorizontalAlignment = HorizontalAlignment.Right;
        step.HorizontalAlignment = HorizontalAlignment.Right;
        var when = Ui.Column(0, time, step);
        when.VerticalAlignment = VerticalAlignment.Center;
        var top = new Grid { ColumnSpacing = 9 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.Children.Add(orb);
        Grid.SetColumn(who, 1);
        top.Children.Add(who);
        Grid.SetColumn(when, 2);
        top.Children.Add(when);
        Grid.SetColumn(buttons, 3);
        top.Children.Add(buttons);
        Font.Ui(last, 12);
        caption.Visibility = Visibility.Collapsed;
        face.Child = Ui.Column(7, top, bar, caption, last);
        var layers = new Grid();
        layers.Children.Add(face);
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Bottom;
        layers.Children.Add(rule);
        Content = layers;
        IsTabStop = false;
        Motion.Ease(face, TimeSpan.FromMilliseconds(250));
        Refresh();
        Loaded += (_, _) => { Observe(true); Refresh(); };
        Unloaded += (_, _) => Observe(false);
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on) link.PropertyChanged += Changed; else link.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Refresh();

    private bool Speaking => link.Interviewer == InterviewerState.Speaking && link.Caption is not null;

    private void Refresh()
    {
        var muted = link.UsesMicrophone && link.IsMuted;
        var speaking = Speaking;
        orb.Mood = SamOrb.MoodOf(link.Interviewer, link.Snapshot.CandidateSpeaking);
        orb.Level = link.MicrophoneLevel;
        state.Text = CodebaseCallWords.State(link.Interviewer, link.Snapshot.CandidateSpeaking, muted, link.Ended);
        state.Foreground = speaking ? Palette.AccentText : muted ? Palette.End : Palette.Label3;
        state.FontWeight = speaking ? FontWeights.SemiBold : FontWeights.Normal;
        var plan = link.Plan;
        time.Text = Format.Clock(link.Remaining);
        time.Foreground = link.Remaining < 5 * 60 ? Palette.Warning : Palette.Label;
        time.Visibility = step.Visibility = bar.Visibility = plan is null ? Visibility.Collapsed : Visibility.Visible;
        step.Text = plan?.ShortStepLine ?? "";
        step.Foreground = plan?.IsOver == true ? Palette.Warning : Palette.Label3;
        if (plan is not null) bar.Update(plan);
        face.Background = speaking ? Palette.AccentTint : Palette.Raised;
        if (speaking && link.Caption is { } line)
        {
            caption.Update(line.Text, false, link.Snapshot.HeardOfLine);
            caption.Visibility = Visibility.Visible;
            last.Visibility = Visibility.Collapsed;
            AutomationProperties.SetName(caption, $"Caption: {line.Text}");
        }
        else
        {
            caption.Visibility = Visibility.Collapsed;
            last.Inlines.Clear();
            if (link.LastSaid is { } said)
            {
                last.Inlines.Add(new Run { Text = $"{link.Name}: ", Foreground = Palette.AccentText, FontWeight = FontWeights.SemiBold });
                last.Inlines.Add(new Run { Text = said.Text, Foreground = Palette.Label2 });
            }
            last.Visibility = link.LastSaid is null ? Visibility.Collapsed : Visibility.Visible;
        }
        var key = $"{link.UsesMicrophone}|{link.IsMuted}|{link.IsLive}|{link.ReadsReplies}|{link.ShowCaptions}";
        if (key == buttonsFor) return;
        buttonsFor = key;
        var row = Ui.Row(6);
        if (link.UsesMicrophone) row.Children.Add(CodebaseMuteButton.Make(link, 30, 13, isFinished));
        if (!link.ReadsReplies)
        {
            row.Children.Add(new IconButton("captions.bubble", "Captions", () => link.ShowCaptions = !link.ShowCaptions,
                help: link.ShowCaptions ? "Hide captions (Ctrl+Shift+C)" : "Show captions (Ctrl+Shift+C)", isOn: link.ShowCaptions, size: 30, iconSize: 13));
        }
        row.Children.Add(new IconButton("chevron.down", "Open the call", () => link.Column = link.Column.OpeningCall, help: "Open the call (Ctrl+T)", size: 24, iconSize: 10)
        { VerticalAlignment = VerticalAlignment.Center });
        buttons.Content = row;
    }
}
