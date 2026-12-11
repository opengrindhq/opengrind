using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Help on a card or a story: the page joins through the same seam as a practice room, but makes no
/// attempt. Talk only: no code, no board, no tests, no hints. The help room shows the card or the story's fields in place of the
/// editor; Back, Turn off help and Finish all just show the page again, and the help session is kept for next time.
public abstract record TalkPlace
{
    private TalkPlace() { }
    public sealed record Card(CardHelp Help) : TalkPlace;
    public sealed record Story(StoryHelp Help) : TalkPlace;
}

/// A card under help: its question, its answer hidden until Reveal, and its marks as they were. The help room's Reveal is the card's
/// own: it is told to the teacher as the solution shown, and the panel opens revealed when help leaves. Help never marks the card.
public sealed class CardHelp : Observable, IHelpedAttempt
{
    public OpenGrind.Session.Card Card { get; }
    private bool isRevealed;
    public bool IsRevealed
    {
        get => isRevealed;
        private set => Set(ref isRevealed, value);
    }
    private readonly AppModel? app;
    private HelpLink? link;
    private bool isHelpOn;

    public CardHelp(OpenGrind.Session.Card card, bool revealed, AppModel app)
    {
        Card = card;
        isRevealed = revealed;
        this.app = app;
    }

    public string HelpQuestionID => Card.Id;
    public bool HelpIsRandom => false;
    public ProblemDossier? HelpDossier => ProblemDossier.CardOf(Card, app?.Entry(Card.Id)?.Topics ?? []);
    public CodeLanguage HelpLanguage => app?.Settings.Interview.Language ?? CodeLanguage.Python;
    public bool AcceptsHelp => !isHelpOn;

    public Task<HelpSeed> HelpSeed(List<HelpSeed.EarlierHelp> earlier, List<HelpSeed.PastAttempt> past)
    {
        var mark = app?.Rooms.Marks.GetValueOrDefault(Card.Id);
        return Task.FromResult(new OpenGrind.Core.HelpSeed("", solutionShownAt: IsRevealed ? 0 : null, earlier: earlier, past: past,
            talk: new OpenGrind.Core.HelpSeed.TalkAttempt(lastMark: mark?.Mark.Title, timesMarked: mark?.Seen ?? 0, markedAt: mark?.At)));
    }

    public HelpHandover HelpHandover => new(talk: new TalkPlace.Card(this));

    public void HelpJoined(HelpLink link)
    {
        isHelpOn = true;
        this.link = link;
    }

    public void HintGiven(int level) { }
    public void HelpRun(string code, RunResult result) { }

    public Task HelpEnded(HelpHandback back)
    {
        isHelpOn = false;
        link = null;
        if (IsRevealed && app is not null) app.CardRevealedInHelp = Card.Id;
        return Task.CompletedTask;
    }

    public void HelpSessionSaved(string? id) { }

    /// Reveal in the help room: the answer shows, and the teacher may go over it.
    public void Reveal()
    {
        if (IsRevealed) return;
        IsRevealed = true;
        if (app is not null) app.CardRevealedInHelp = Card.Id;
        link?.SolutionShown();
    }

    /// What heads the card in the room: its subject and its sub-topic, as the catalog names them.
    public string? Eyebrow
    {
        get
        {
            if (app is null || app.Entry(Card.Id) is not { } entry) return null;
            var names = new List<string>();
            foreach (var name in new[] { app.CardEyebrowOf(entry, CardEyebrow.Subject), app.CardEyebrowOf(entry, CardEyebrow.Topic) })
                if (name is not null && !names.Contains(name)) names.Add(name);
            return names.Count == 0 ? null : string.Join(" · ", names);
        }
    }

    /// The mark the card has now, ringed on its button as the panel rings it.
    public CardMark? LastMark => app?.Rooms.Marks.GetValueOrDefault(Card.Id)?.Mark;

    private bool isMarking;
    /// A mark is being saved and help is ending: the buttons wait.
    public bool IsMarking
    {
        get => isMarking;
        private set => Set(ref isMarking, value);
    }

    /// A mark in the help room, the person's own as on the panel: it is saved, help ends, and the list steps on to the next card.
    public async void Mark(CardMark mark)
    {
        if (!IsRevealed || IsMarking || app is null) return;
        IsMarking = true;
        try { await app.MarkCardInHelp(mark, Card.Id); }
        catch (Exception ex) { Log.Error($"Card mark in help failed: {ex.Message}"); }
        finally { IsMarking = false; }
    }
}

/// A story question under help: the story's own fields, written in the help room as on the page.
public sealed class StoryHelp : Observable, IHelpedAttempt
{
    public StoryQuestion Question { get; }
    private Story? saved;
    /// The saved story being edited; null while the fields are the question's draft.
    public Story? Saved
    {
        get => saved;
        private set => Set(ref saved, value);
    }
    private string title, situation, action, result;
    public string Title { get => title; set { if (Set(ref title, value)) Changed(); } }
    public string Situation { get => situation; set { if (Set(ref situation, value)) Changed(); } }
    public string Action { get => action; set { if (Set(ref action, value)) Changed(); } }
    public string Result { get => result; set { if (Set(ref result, value)) Changed(); } }
    private readonly AppModel? app;
    /// The help room's feed to the session: each change, as `TalkNotes.StoryText` writes the fields. Null while help is off.
    public Action<string>? Fed { get; set; }
    private bool isHelpOn;

    public StoryHelp(StoryQuestion question, RoomsModel rooms, AppModel? app)
    {
        Question = question;
        this.app = app;
        var edited = Edited(rooms);
        saved = edited;
        OthersAttached = rooms.Attached.Count - (edited is null ? 0 : 1);
        if (edited is not null)
        {
            var story = rooms.Edits.GetValueOrDefault(edited.Id) ?? edited;
            title = story.Title; situation = story.Situation; action = story.Action; result = story.Result;
        }
        else
        {
            var draft = rooms.Drafts.GetValueOrDefault(question.Id) ?? new StoryDraft();
            title = draft.Title; situation = draft.Situation; action = draft.Action; result = draft.Result;
        }
    }

    /// The story help edits: the attached one with unsaved changes, else the first; null when none is attached.
    public static Story? Edited(RoomsModel rooms) =>
        rooms.Attached.FirstOrDefault(s => rooms.Edits.ContainsKey(s.Id)) ?? rooms.Attached.FirstOrDefault();

    /// How many other stories the question has, which help leaves alone.
    public int OthersAttached { get; }

    /// What the room says it is editing: the question's draft, the one story, or which of several.
    public string Heading
    {
        get
        {
            if (Saved is not { } story) return "Your story";
            return OthersAttached > 0 ? $"Editing \"{story.Title}\", one of {OthersAttached + 1} stories on this question" : "Your story";
        }
    }

    /// The fields as the engine reads them.
    public string Text => TalkNotes.StoryText(Title, Situation, Action, Result);

    public string HelpQuestionID => Question.Id;
    public bool HelpIsRandom => false;
    public ProblemDossier? HelpDossier => ProblemDossier.StoryOf(Question, app?.Entry(Question.Id)?.Topics ?? []);
    public CodeLanguage HelpLanguage => app?.Settings.Interview.Language ?? CodeLanguage.Python;
    public bool AcceptsHelp => !isHelpOn;

    public Task<HelpSeed> HelpSeed(List<HelpSeed.EarlierHelp> earlier, List<HelpSeed.PastAttempt> past) =>
        Task.FromResult(new OpenGrind.Core.HelpSeed(Text, earlier: earlier, past: past, talk: new OpenGrind.Core.HelpSeed.TalkAttempt(storyAttached: Saved is not null)));

    public HelpHandover HelpHandover => new(code: Text, talk: new TalkPlace.Story(this));

    public void HelpJoined(HelpLink link) => isHelpOn = true;
    public void HintGiven(int level) { }
    public void HelpRun(string code, RunResult result) { }

    public Task HelpEnded(HelpHandback back)
    {
        isHelpOn = false;
        Fed = null;
        return Task.CompletedTask;
    }

    public void HelpSessionSaved(string? id) { }

    /// Whether the fields differ from what is saved: a draft with anything in it, or a saved story changed.
    public bool HasChanges
    {
        get
        {
            if (Saved is not { } story) return !new StoryDraft(Title, Situation, Action, Result).IsEmpty;
            return (Title, Situation, Action, Result) != (story.Title, story.Situation, story.Action, story.Result);
        }
    }

    /// Save in the help room, as the page's own Save does. True when it was saved.
    public bool Save()
    {
        if (app?.Rooms is not { } rooms) return false;
        if (Saved is { } current)
        {
            var story = current with { Title = Title, Situation = Situation, Action = Action, Result = Result };
            if (!rooms.Update(story)) return false;
            Saved = rooms.Attached.FirstOrDefault(s => s.Id == story.Id) ?? story;
            Changed(nameof(HasChanges));
            return true;
        }
        if (!rooms.SaveNewStory(Title, Situation, Action, Result)) return false;
        Saved = rooms.Attached.FirstOrDefault();
        if (Saved?.Title is { } name && name != Title) Title = name;
        Changed(nameof(HasChanges));
        return true;
    }

    private void Changed()
    {
        if (app?.Rooms is { } rooms)
        {
            if (Saved is { } current)
            {
                var story = current with { Title = Title, Situation = Situation, Action = Action, Result = Result };
                if (HasChanges) rooms.Edits[story.Id] = story; else rooms.Edits.Remove(story.Id);
            }
            else
            {
                var draft = new StoryDraft(Title, Situation, Action, Result);
                if (draft.IsEmpty && draft.Title.Length == 0) rooms.Drafts.Remove(Question.Id); else rooms.Drafts[Question.Id] = draft;
            }
            rooms.KeepDraftsSoon();
        }
        Changed(nameof(Text));
        Changed(nameof(HasChanges));
        Fed?.Invoke(Text);
    }
}

public static class TalkHelpExtensions
{
    extension(SetupModel model)
    {
        /// The help sheet's line under its title: a practice room's attempt, or a card or a story, which have no code, or a drawing.
        public string HelpSubtitle => model.HelpFor switch
        {
            CardHelp or StoryHelp => $"{model.InterviewerName} looks at your work and asks questions to get you moving.",
            _ => model.HelpFor?.HelpDesign is not null
                ? $"{model.InterviewerName} looks at your work and asks questions to get you moving."
                : $"{model.InterviewerName} looks at your code and runs and asks questions to get you moving.",
        };
    }
}

public sealed partial class AppModel
{
    /// The panel opens `opening`: whether it comes back revealed from help. Read once a card that exists has opened.
    public bool TakeCardRevealedInHelp(string? opening, bool exists)
    {
        if (opening is null || !exists) return false;
        try { return CardRevealedInHelp == opening; }
        finally { CardRevealedInHelp = null; }
    }

    /// Whether Ask Sam is offered on a card or a story question: it is in the catalog, and no help is starting or on.
    public bool OffersHelp(string question) => Entry(question) is not null && HelpStart is null && Interview is null && !ProgressIsReadOnly;

    /// A mark given in the card's help room: saved as the panel saves it, the list steps on, and help ends.
    public async Task MarkCardInHelp(CardMark mark, string id)
    {
        if (!Rooms.Mark(mark, id)) return;
        if (OpenCardID == id)
        {
            if (Deck(id, openCard?.Deck).After(id) is { } next) SetMemo(OpenCardKey, next); else CloseCard();
        }
        await TurnOffHelp();
        CardRevealedInHelp = null;
    }
}

/// The help button, the same in every place that offers it: "Ask <teacher>", the app's AI mark in its accent colour on a secondary button.
public sealed class AskTeacherButton : UserControl
{
    public AskTeacherButton(Action action, bool offered = true, OpenGrindButton.Size size = OpenGrindButton.Size.Medium)
    {
        Focusable = false;
        if (!offered)
        {
            IsVisible = false;
            return;
        }
        var name = $"Ask {AppModel.Current?.Settings.Interview.InterviewerName ?? "Sam"}";
        var icon = Ui.Image("sparkles", 12, Palette.AccentText);
        var button = new OpenGrindButton(Ui.Row(6, icon, OpenGrindButton.Words(name, OpenGrindButton.Kind.Secondary, size)),
            OpenGrindButton.Kind.Secondary, size)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += (_, _) => action();
        button.Help("An AI teacher looks at your work and helps you find the next step. It won't give you the solution.");
        AutomationProperties.SetName(button, name);
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Content = button;
    }
}

/// The help room's middle on a card or a story: the card or the story at reading width, and the room's ControlDock over its foot.
public sealed class TalkHelpArea : UserControl
{
    public const double DockReserve = 96;

    public TalkHelpArea(TalkPlace place, InterviewModel model)
    {
        Control content = place switch
        {
            TalkPlace.Card card => new CardHelpView(card.Help, model.Setup.InterviewerName),
            TalkPlace.Story story => new StoryHelpView(story.Help),
            _ => new Grid(),
        };
        content.MaxWidth = Metrics.ReadingWidth;
        content.HorizontalAlignment = HorizontalAlignment.Center;
        content.Margin = new Thickness(24, model.IsCardHelp ? 56 : 24, 24, DockReserve);
        var body = new Grid();
        body.Children.Add(new ScrollViewer
        {
            Content = content,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
        });
        body.Children.Add(new ControlDock(model) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 16) });
        Content = new Border { Background = Palette.Panel, CornerRadius = new CornerRadius(12), Child = body };
        Focusable = false;
    }
}

/// The help room's centre on a card or a story, where another room has its stages: what help is on.
public sealed class TalkHelpCapsule : UserControl
{
    public TalkHelpCapsule(TalkPlace place)
    {
        var on = place is TalkPlace.Card ? "on this card" : "on your story";
        var row = Ui.Row(7, Ui.Image("sparkles", 11, Palette.AccentText), Ui.Text("Help", 12.5, Palette.Label, FontWeight.SemiBold),
            Ui.Text(on, 12.5, Palette.Label2));
        row.VerticalAlignment = VerticalAlignment.Center;
        foreach (var child in row.Children) child.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 28,
            Padding = new Thickness(12, 0, 12, 0),
            CornerRadius = new CornerRadius(14),
            Background = Palette.Panel,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = row,
        };
        IsHitTestVisible = false;
        Focusable = false;
    }
}

/// The card in the help room: the question, the answer behind its own Reveal, and once it is seen the marks.
internal sealed class CardHelpView : UserControl
{
    private readonly CardHelp card;
    private readonly string teacher;

    public CardHelpView(CardHelp card, string teacher)
    {
        this.card = card;
        this.teacher = teacher;
        Focusable = false;
        Build();
        DetachedFromVisualTree += (_, _) => card.PropertyChanged -= Changed;
        AttachedToVisualTree += (_, _) =>
        {
            card.PropertyChanged -= Changed;
            card.PropertyChanged += Changed;
            Build();
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CardHelp.IsRevealed) or nameof(CardHelp.IsMarking)) Build();
    }

    private void Build()
    {
        var column = new StackPanel { Spacing = 14 };
        if (card.Eyebrow is { } eyebrow) column.Children.Add(new SectionLabel(eyebrow));
        column.Children.Add(new CardTextView(card.Card.Statement, card.IsRevealed ? 22 : 26, FontWeight.Bold, spacing: 8, lineSpacing: 2, tracking: -0.5));
        if (card.IsRevealed)
        {
            column.Children.Add(Hairline.Make());
            column.Children.Add(new CardTextView(card.Card.Answer));
            column.Children.Add(new CardKeyPoints(card.Card.Points));
            column.Children.Add(Marks());
        }
        else
        {
            var hint = Ui.Text($"Talk it through with {teacher}. Reveal the answer when you want to check yourself.", 13.5, Palette.Label3);
            hint.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(hint);
            var reveal = new OpenGrindButton(OpenGrindButton.Label("eye", "Reveal the answer", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
            reveal.Click += (_, _) => card.Reveal();
            AutomationProperties.SetName(reveal, "Reveal the answer");
            var note = Ui.Text($"{teacher} will know you've seen it.", 12, Palette.Label3);
            note.VerticalAlignment = VerticalAlignment.Center;
            var row = Ui.Row(12, reveal, note);
            row.Margin = new Thickness(0, 10, 0, 0);
            column.Children.Add(row);
        }
        Content = column;
    }

    private Border Marks()
    {
        var marks = new CardMarkRow(card.LastMark, card.Mark, showsKeys: false) { IsEnabled = !card.IsMarking };
        var after = Ui.Text("Marking saves it, ends help and goes on to the next card.", 12, Palette.Label3);
        after.TextWrapping = TextWrapping.Wrap;
        return new Border
        {
            Margin = new Thickness(0, 8, 0, 0),
            Padding = new Thickness(14),
            CornerRadius = new CornerRadius(12),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Column(10, Ui.Text("How well did you know it?", 12.5, Palette.Label2), marks, after),
        };
    }
}

/// The story's own fields in the help room, as its page has them.
internal sealed class StoryHelpView : UserControl
{
    private readonly StoryHelp story;
    private readonly TextBlock heading;
    private readonly OpenGrindButton save;
    private readonly TextBlock saveWords;
    private readonly Control saved;
    private bool justSaved;

    public StoryHelpView(StoryHelp story)
    {
        this.story = story;
        Focusable = false;
        heading = Ui.Text(story.Heading, 14, Palette.Label, FontWeight.SemiBold);
        heading.TextWrapping = TextWrapping.Wrap;
        var name = new PromptedField("A name you'll know it by", "A name you'll know it by");
        name.Box.Text = story.Title;
        name.Box.TextChanged += (_, _) => story.Title = name.Box.Text ?? "";
        var parts = new StoryParts(story.Situation, story.Action, story.Result,
            text => story.Situation = text, text => story.Action = text, text => story.Result = text);
        var check = Ui.Image("checkmark", 12, Palette.Positive);
        saved = Ui.Row(5, check, Ui.Text("Saved", 12, Palette.Positive, FontWeight.Medium));
        saved.VerticalAlignment = VerticalAlignment.Center;
        saveWords = OpenGrindButton.Words(SaveTitle, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
        save = new OpenGrindButton(saveWords, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Right };
        save.Click += (_, _) =>
        {
            justSaved = story.Save();
            Refresh();
        };
        var buttons = Ui.Row(10, saved, save);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        Content = Ui.Column(12, heading, name, parts, buttons);
        Refresh();
        DetachedFromVisualTree += (_, _) => story.PropertyChanged -= Changed;
        AttachedToVisualTree += (_, _) =>
        {
            story.PropertyChanged -= Changed;
            story.PropertyChanged += Changed;
            Refresh();
        };
    }

    private string SaveTitle => story.Saved is null ? "Save story" : "Save changes";

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StoryHelp.Text)) justSaved = false;
        if (e.PropertyName is nameof(StoryHelp.Text) or nameof(StoryHelp.HasChanges) or nameof(StoryHelp.Saved)) Refresh();
    }

    private void Refresh()
    {
        heading.Text = story.Heading;
        saveWords.Text = SaveTitle;
        save.IsEnabled = story.HasChanges;
        saved.Opacity = justSaved ? 1 : 0;
    }
}
