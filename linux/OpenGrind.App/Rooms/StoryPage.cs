using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Behavioural question's page, laid out as a question's: the prompt across the top,
/// then your story for it in three parts, stories written for other questions on the same theme, and the follow-ups and what a strong
/// answer shows, with where you stand and its lists beside them.
public sealed class StoryPage : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private AskedAtRead? askedAt;
    private StoryHelp? help;
    private readonly Grid page = new();
    private readonly ContentControl body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private ContentControl side = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private StoryWorkspace? workspace;
    private string? shown;
    private bool pending;
    private readonly Border glow = new() { IsHitTestVisible = false };
    private ScrollViewer? main;
    private double? writtenAt;
    private StoryWritten? lastWritten;

    public StoryPage(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        Focusable = false;
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        page.Children.Add(glow);
        page.Children.Add(new PageHeader(app, actions: new DeckBar(app, id)));
        Grid.SetRow(body, 1);
        page.Children.Add(body);
        Content = page;
        Build();
        AttachedToVisualTree += async (_, _) =>
        {
            app.Rooms.PropertyChanged -= RoomsChanged;
            app.Rooms.PropertyChanged += RoomsChanged;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            try
            {
                await app.Rooms.OpenStory(id);
                if (!this.IsAttachedToVisualTree()) return;
                Build();
                var read = await app.AskedAt(id);
                if (!this.IsAttachedToVisualTree()) return;
                askedAt = read;
                BuildSide();
            }
            catch (Exception ex) { Log.Error($"Opening story page {id} failed: {ex.Message}"); }
        };
        DetachedFromVisualTree += (_, _) =>
        {
            app.Rooms.PropertyChanged -= RoomsChanged;
            app.PropertyChanged -= AppChanged;
            if (app.Rooms.Written?.QuestionID == id) app.Rooms.DismissWritten();
        };
    }

    private void RoomsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RoomsModel.Written)) WrittenChanged();
        if (pending) return;
        pending = true;
        Dispatcher.UIThread.Post(() =>
        {
            pending = false;
            Build();
        });
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision))
        {
            shown = null;
            Build();
        }
        else if (e.PropertyName is nameof(AppModel.HelpStart) or nameof(AppModel.Interview)) workspace?.Build();
    }

    private async void WrittenChanged()
    {
        try
        {
            var written = app.Rooms.Written;
            if (written == lastWritten) return;
            lastWritten = written;
            writtenAt = null;
            glow.Child = written?.QuestionID == id ? new SolveGlow(Motion.Enabled && !app.Rooms.WrittenDrawn) : null;
            if (written?.QuestionID != id || main is null) return;
            main.Offset = new Vector(main.Offset.X, 0);
            await Task.Delay(500);
            if (this.IsAttachedToVisualTree() && app.Rooms.Written is not null && main is not null) writtenAt = main.Offset.Y;
        }
        catch (Exception ex) { Log.Error($"Story written update failed: {ex.Message}"); }
    }

    private StoryWrittenMoment? WrittenMoment()
    {
        var model = app.Rooms;
        if (model.Written is not { } written || written.QuestionID != id) return null;
        var place = SolveMoment.StoryPlaceOf(app.Deck(id), id);
        var fromList = app.Path.Count > 1 && app.Path[^2] is AppModel.Route.List;
        return new StoryWrittenMoment(
            written, place, Motion.Enabled && !model.WrittenDrawn, fromList ? "Back to list" : $"Back to {app.BackTitle}",
            () => model.WrittenDrawn = true, place?.Next is { } next ? () => app.StepDeck(next) : null, app.Back);
    }

    private void Build()
    {
        var model = app.Rooms;
        if (model.Story is { } story && story.Id == id)
        {
            if (shown != id) BuildPage(story);
            else
            {
                workspace?.Build();
                BuildSide();
            }
        }
        else if (model.MissingStory == id)
        {
            shown = null;
            workspace = null;
            body.Content = new EmptyNote("questionmark.square.dashed", "This question isn't here", "It may have been renamed or removed since this page was opened.")
            {
                Margin = new Thickness(0, 60, 0, 0),
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
        }
        else
        {
            shown = null;
            workspace = null;
            body.Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Page);
        }
    }

    private void BuildPage(StoryQuestion story)
    {
        shown = id;
        var entry = app.Entry(id);
        var column = new Grid();
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        var head = Header(story, entry);
        head.Margin = new Thickness(26, 6, 26, 16);
        column.Children.Add(head);
        var rule = Hairline.Make();
        rule.Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0);
        Grid.SetRow(rule, 1);
        column.Children.Add(rule);

        workspace = new StoryWorkspace(app, story, () =>
        {
            var asked = new StoryHelp(story, app.Rooms, app);
            help = asked;
            app.AskForHelp(asked);
        }, WrittenMoment)
        {
            MaxWidth = Metrics.ReadingWidth,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(Metrics.PageMargin, 22, Metrics.PageMargin, 32),
        };
        var scroll = new ScrollViewer
        {
            Content = workspace,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        scroll.ScrollChanged += (_, _) =>
        {
            if (writtenAt is { } at && Math.Abs(scroll.Offset.Y - at) > 40) app.Rooms.DismissWritten();
        };
        main = scroll;
        side = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch };
        var sideScroll = new ScrollViewer
        {
            Content = side,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        var split = new ResizableSplit(SidePanelWidth.QuestionSideOfReading, scroll, sideScroll, () => app.Defaults.QuestionSideWidth, width =>
        {
            app.Defaults.QuestionSideWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, name: "the side panel", trailing: true, hairline: true);
        Grid.SetRow(split, 2);
        column.Children.Add(split);
        body.Content = column;
        BuildSide();
    }

    private Control Header(StoryQuestion story, CatalogEntry? entry)
    {
        var flag = app.FlagSubject(id);
        var topic = entry?.Topics.FirstOrDefault() is { } first ? app.TopicName(first) : null;
        var top = new Grid();
        top.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        top.Children.Add(new SectionLabel(string.Join(" · ", new[] { "Behavioural", topic }.OfType<string>())) { VerticalAlignment = VerticalAlignment.Center });
        if (flag is not null)
        {
            var button = new QuestionFlagButton(app, flag, flushTrailing: true) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(button, 1);
            top.Children.Add(button);
        }
        var title = new SelectableTextBlock { Text = story.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(title, 30, FontWeight.Bold);
        var words = Ui.Column(7, title, new CardTextView(story.Statement, 15, spacing: 8, lineSpacing: 2));
        if (flag is not null && QuestionFlagLine.Make(app, flag) is { } line) words.Children.Add(line);
        words.MaxWidth = 720;
        words.HorizontalAlignment = HorizontalAlignment.Left;
        return Ui.Column(7, top, words);
    }

    private void BuildSide()
    {
        if (app.Entry(id) is not { } entry)
        {
            side.Content = null;
            return;
        }
        var state = new RoomState.Story(app.Rooms.QuestionsWithStory.Contains(id));
        var stateTitle = Ui.Text(state.Title, 13, Palette.Label, FontWeight.SemiBold);
        stateTitle.VerticalAlignment = VerticalAlignment.Center;
        var status = Ui.Column(8, new SectionLabel("Your status"), Ui.Row(8, new QuestionGlyph(app, id, entry.Domain) { VerticalAlignment = VerticalAlignment.Center }, stateTitle));
        var masonry = new PageMasonry(260, spacing: 32) { Margin = new Thickness(20, 22, 20, 22) };
        masonry.Children.Add(status);
        masonry.Children.Add(new QuestionListsSection(app, entry));
        masonry.Children.Add(new AskedAtSection(app, id, askedAt));
        side.Content = masonry;
    }
}

internal sealed class StoryWorkspace : UserControl
{
    private readonly AppModel app;
    private readonly StoryQuestion story;
    private readonly Action askForHelp;
    private readonly Func<StoryWrittenMoment?> moment;
    private bool showsGuide;
    private readonly Dictionary<string, StoryEditor> editors = [];
    private bool keyboardGiven;
    private StackPanel? mineHost;

    public StoryWorkspace(AppModel app, StoryQuestion story, Action askForHelp, Func<StoryWrittenMoment?> moment)
    {
        this.app = app;
        this.story = story;
        this.askForHelp = askForHelp;
        this.moment = moment;
        Focusable = false;
        Build();
    }

    public void Build()
    {
        var model = app.Rooms;
        var isReadOnly = app.ProgressIsReadOnly;
        var column = new StackPanel { Spacing = 22 };
        var written = moment();
        if (written is not null) column.Children.Add(new StoryWrittenCard(written));

        var heading = new Grid();
        heading.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        heading.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var yours = Ui.Text("Your story", 14, Palette.Label, FontWeight.SemiBold);
        yours.VerticalAlignment = VerticalAlignment.Center;
        heading.Children.Add(yours);
        var stuck = new AskTeacherButton(askForHelp, offered: app.OffersHelp(story.Id));
        Grid.SetColumn(stuck, 1);
        heading.Children.Add(stuck);
        mineHost?.Children.Clear();
        var mine = Ui.Column(10, heading);
        mineHost = mine;
        if (model.Attached.Count == 0)
        {
            editors.Clear();
            mine.Children.Add(new NewStoryForm(model, story.Id, isReadOnly, takesFocus: !keyboardGiven));
            keyboardGiven = true;
        }
        else
        {
            foreach (var gone in editors.Keys.Where(k => model.Attached.All(s => s.Id != k)).ToList()) editors.Remove(gone);
            var first = true;
            foreach (var saved in model.Attached)
            {
                if (editors.TryGetValue(saved.Id, out var editor)) editor.Rebase(saved, isReadOnly);
                else editors[saved.Id] = editor = new StoryEditor(app, model, saved, isReadOnly, takesFocus: first && !keyboardGiven && written is null);
                first = false;
                keyboardGiven = true;
                mine.Children.Add(editor);
            }
        }
        if (written is not null)
        {
            mine.Opacity = 0.45;
            var faded = new Grid();
            faded.Children.Add(mine);
            var catcher = new Border { Background = Brushes.Transparent };
            catcher.PointerPressed += (_, _) => model.DismissWritten();
            faded.Children.Add(catcher);
            column.Children.Add(faded);
        }
        else column.Children.Add(mine);

        if (model.Suggestions.Count > 0) column.Children.Add(Suggestions(model, isReadOnly));
        if (story.FollowUps.Count > 0 || story.Rubric.Count > 0) column.Children.Add(Guide());
        if (model.Problem is { } problem) column.Children.Add(new NoticeBar(NoticeBar.ToneKind.Warning, problem));
        Content = column;
    }

    private static Control Suggestions(RoomsModel model, bool isReadOnly)
    {
        var title = Ui.Text("Stories you could use here", 14, Palette.Label, FontWeight.SemiBold);
        var line = Ui.Text("Written for other questions on the same theme.", 12, Palette.Label3);
        var rows = new StackPanel();
        for (var i = 0; i < model.Suggestions.Count; i++)
        {
            var mine = model.Suggestions[i];
            if (i > 0) rows.Children.Add(Hairline.Make());
            var row = new Grid { Margin = new Thickness(14, 0, 14, 0), Height = 44, ColumnSpacing = 12 };
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var name = Ui.Text(mine.Title.Length == 0 ? "Untitled story" : mine.Title, 13, Palette.Label, FontWeight.Medium);
            name.VerticalAlignment = VerticalAlignment.Center;
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            name.MaxLines = 1;
            row.Children.Add(name);
            var use = new OpenGrindButton(OpenGrindButton.Words("Use here", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { IsEnabled = !isReadOnly, VerticalAlignment = VerticalAlignment.Center };
            use.Click += (_, _) => model.Attach(mine);
            Grid.SetColumn(use, 1);
            row.Children.Add(use);
            rows.Children.Add(row);
        }
        var box = new Border { Child = rows, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10) };
        return Ui.Column(8, title, line, box);
    }

    private Control Guide()
    {
        var chevron = Ui.Image("chevron.right", 10, Palette.Label2);
        chevron.FontWeight = FontWeight.Bold;
        chevron.RenderTransformOrigin = RelativePoint.Center;
        var turn = new RotateTransform { Angle = showsGuide ? 90 : 0 };
        chevron.RenderTransform = turn;
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Text("Follow-ups and what a strong answer shows", 13, Palette.Label2, FontWeight.SemiBold);
        var label = Ui.Row(6, chevron, words);
        var toggle = new PlainButton { Content = label, HorizontalAlignment = HorizontalAlignment.Left };
        AutomationProperties.SetName(toggle, "Follow-ups and what a strong answer shows");
        var cards = new FitsAcross(FollowUps(), Rubric(), 300, 14) { IsVisible = showsGuide, Opacity = showsGuide ? 1 : 0 };
        Motion.Ease(cards, TimeSpan.FromMilliseconds(180));
        toggle.Click += (_, _) =>
        {
            showsGuide = !showsGuide;
            turn.Angle = showsGuide ? 90 : 0;
            cards.IsVisible = showsGuide;
            cards.Opacity = showsGuide ? 1 : 0;
        };
        return Ui.Column(10, toggle, cards);
    }

    private Control FollowUps()
    {
        var rows = new List<Control>();
        foreach (var followUp in story.FollowUps)
        {
            var ask = Ui.Text(followUp.Ask, 13, Palette.Label);
            ask.TextWrapping = TextWrapping.Wrap;
            var listen = Ui.Text($"Listen for: {followUp.ListenFor}", 12, Palette.Label3);
            listen.TextWrapping = TextWrapping.Wrap;
            rows.Add(Ui.Column(2, ask, listen));
        }
        return RailCard("They may ask next", rows);
    }

    private Control Rubric()
    {
        var rows = new List<Control>();
        foreach (var row in story.Rubric)
        {
            var skill = Ui.Text(row.Skill, 13, Palette.Label, FontWeight.SemiBold);
            skill.TextWrapping = TextWrapping.Wrap;
            var strong = Ui.Text($"Strong: {row.Strong}", 12, Palette.Label2);
            strong.TextWrapping = TextWrapping.Wrap;
            var weak = Ui.Text($"Weak: {row.Weak}", 12, Palette.Label3);
            weak.TextWrapping = TextWrapping.Wrap;
            rows.Add(Ui.Column(3, skill, strong, weak));
        }
        return RailCard("What a strong answer shows", rows);
    }

    private static Border RailCard(string eyebrow, List<Control> content)
    {
        var column = Ui.Column(10, new SectionLabel(eyebrow));
        foreach (var item in content) column.Children.Add(item);
        return new Border
        {
            Padding = new Thickness(14),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Child = column,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 300,
        };
    }
}

/// Side by side, top-aligned, when both fit at their least width; else one under the other.
internal sealed class FitsAcross : Panel
{
    private readonly double least, spacing;

    public FitsAcross(Control first, Control second, double least, double spacing)
    {
        this.least = least;
        this.spacing = spacing;
        Children.Add(first);
        Children.Add(second);
    }

    private bool Across(double width) => width >= 2 * least + spacing;

    protected override Size MeasureOverride(Size available)
    {
        var width = double.IsInfinity(available.Width) ? 2 * least + spacing : available.Width;
        if (Across(width))
        {
            var each = (width - spacing) / 2;
            foreach (var child in Children) child.Measure(new Size(each, double.PositiveInfinity));
            return new Size(width, Children.Max(c => c.DesiredSize.Height));
        }
        foreach (var child in Children) child.Measure(new Size(width, double.PositiveInfinity));
        return new Size(width, Children.Sum(c => c.DesiredSize.Height) + spacing);
    }

    protected override Size ArrangeOverride(Size final)
    {
        if (Across(final.Width))
        {
            var each = (final.Width - spacing) / 2;
            Children[0].Arrange(new Rect(0, 0, each, Children[0].DesiredSize.Height));
            Children[1].Arrange(new Rect(each + spacing, 0, each, Children[1].DesiredSize.Height));
        }
        else
        {
            Children[0].Arrange(new Rect(0, 0, final.Width, Children[0].DesiredSize.Height));
            Children[1].Arrange(new Rect(0, Children[0].DesiredSize.Height + spacing, final.Width, Children[1].DesiredSize.Height));
        }
        return final;
    }
}

/// Situation, what you did, what came of it: the three parts of a story, on its page and in a help room.
public sealed class StoryParts : UserControl
{
    private readonly TextBox situationBox, actionBox, resultBox;

    public StoryParts(string situation, string action, string result, Action<string> situationChanged, Action<string> actionChanged, Action<string> resultChanged)
    {
        var (first, second, third) = (Part(StoryPartWords.Situation, situation, situationChanged), Part(StoryPartWords.Action, action, actionChanged),
            Part(StoryPartWords.Result, result, resultChanged));
        (situationBox, actionBox, resultBox) = (first.Box, second.Box, third.Box);
        Content = Ui.Column(12, first.View, second.View, third.View);
        Focusable = false;
    }

    public void Focus(StoryField field)
    {
        var box = field switch { StoryField.Situation => situationBox, StoryField.Action => actionBox, StoryField.Result => resultBox, _ => null };
        box?.Focus();
    }

    private static (Control View, TextBox Box) Part(StoryPartWords.Words words, string text, Action<string> changed)
    {
        var title = Ui.Text(words.Label, 12, Palette.Label2, FontWeight.SemiBold);
        var note = Ui.Text(words.Hint, 11.5, Palette.Label3);
        note.TextTrimming = TextTrimming.CharacterEllipsis;
        var heading = Ui.Row(8, title, note);
        var field = new PromptedField(words.Label, words.Prompt);
        var box = field.Box;
        box.Text = text;
        box.AcceptsReturn = true;
        box.TextWrapping = TextWrapping.Wrap;
        box.FontSize = 13.5;
        box.FontFamily = Typefaces.Ui(13.5);
        box.Margin = new Thickness(0, 6, 0, 6);
        box.MinHeight = 18 * StoryPartWords.LeastLines;
        box.VerticalAlignment = VerticalAlignment.Top;
        box.TextChanged += (_, _) => changed(box.Text ?? "");
        return (Ui.Column(5, heading, field), box);
    }
}

/// The raised card a story is written in, on its page.
internal static class StoryCard
{
    public static Border Make(Control content) => new()
    {
        Padding = new Thickness(16),
        Background = Palette.Raised,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Child = content,
    };
}

/// A story not written yet. What is typed is kept as a draft for the question, so leaving the page loses nothing.
internal sealed class NewStoryForm : UserControl
{
    private readonly RoomsModel model;
    private readonly string questionID;
    private readonly bool isReadOnly;
    private StoryDraft draft;
    private readonly OpenGrindButton save;
    private readonly PromptedField name;
    private readonly StoryParts parts;

    public NewStoryForm(RoomsModel model, string questionID, bool isReadOnly, bool takesFocus = true)
    {
        this.model = model;
        this.questionID = questionID;
        this.isReadOnly = isReadOnly;
        draft = model.Drafts.GetValueOrDefault(questionID) ?? new StoryDraft();
        name = new PromptedField("A name you'll know it by", "A name you'll know it by");
        name.Box.Text = draft.Title;
        name.Box.TextChanged += (_, _) => Change(d => d with { Title = name.Box.Text ?? "" });
        parts = new StoryParts(draft.Situation, draft.Action, draft.Result,
            text => Change(d => d with { Situation = text }), text => Change(d => d with { Action = text }), text => Change(d => d with { Result = text }));
        save = new OpenGrindButton(OpenGrindButton.Words("Save story", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Right };
        save.Help("Save story (Ctrl+S)");
        save.Click += (_, _) => Save();
        var card = StoryCard.Make(Ui.Column(12, name, parts, save));
        card.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key != Key.S || e.KeyModifiers != KeyModifiers.Control) return;
            e.Handled = true;
            Save();
        }, RoutingStrategies.Tunnel);
        Content = card;
        Focusable = false;
        Refresh();
        if (takesFocus) AttachedToVisualTree += FirstLoad;
        DetachedFromVisualTree += (_, _) => model.KeepDraftsNow();
    }

    private bool CanSave => !draft.IsEmpty && !isReadOnly;

    private void Save()
    {
        if (!CanSave) return;
        if (model.SaveNewStory(draft.Title, draft.Situation, draft.Action, draft.Result)) draft = new StoryDraft();
    }

    private void FirstLoad(object? sender, VisualTreeAttachmentEventArgs e)
    {
        AttachedToVisualTree -= FirstLoad;
        TakeFocus();
    }

    private void TakeFocus()
    {
        switch (StoryFields.FirstEmpty(draft.Title, draft.Situation, draft.Action, draft.Result))
        {
            case StoryField.Title: name.Box.Focus(); break;
            case { } field: parts.Focus(field); break;
        }
    }

    private void Change(Func<StoryDraft, StoryDraft> change)
    {
        var next = change(draft);
        if (next == draft) return;
        draft = next;
        if (draft.IsEmpty && draft.Title.Length == 0) model.Drafts.Remove(questionID); else model.Drafts[questionID] = draft;
        model.KeepDraftsSoon();
        Refresh();
    }

    private void Refresh() => save.IsEnabled = CanSave;
}

/// A story you wrote. What is changed and not saved stays with the story while the app runs; Save changes is there only for a change.
internal sealed class StoryEditor : UserControl
{
    private readonly AppModel app;
    private readonly RoomsModel model;
    private Story saved;
    private bool isReadOnly;
    private Story story;
    private bool justSaved;
    private readonly OpenGrindButton remove;
    private readonly DeleteButton delete;
    private readonly OpenGrindButton save;
    private readonly Control savedLabel;
    private readonly PromptedField name;
    private readonly StoryParts parts;

    public StoryEditor(AppModel app, RoomsModel model, Story saved, bool isReadOnly, bool takesFocus = false)
    {
        this.app = app;
        this.model = model;
        this.saved = saved;
        this.isReadOnly = isReadOnly;
        story = model.Edits.GetValueOrDefault(saved.Id) ?? saved;
        name = new PromptedField("A name you'll know it by", "A name you'll know it by");
        name.Box.Text = story.Title;
        name.Box.TextChanged += (_, _) => Change(s => s with { Title = name.Box.Text ?? "" });
        parts = new StoryParts(story.Situation, story.Action, story.Result,
            text => Change(s => s with { Situation = text }), text => Change(s => s with { Action = text }), text => Change(s => s with { Result = text }));

        remove = new OpenGrindButton(OpenGrindButton.Words("Remove from this question", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        remove.Click += (_, _) => model.Detach(this.saved);
        remove.Help("Takes this story off this question. It stays saved, and questions on the same theme can still use it.");
        delete = new DeleteButton(ConfirmDelete);
        var check = Ui.Image("checkmark", 12, Palette.Positive);
        savedLabel = Ui.Row(5, check, Ui.Text("Saved", 12, Palette.Positive, FontWeight.Medium));
        savedLabel.VerticalAlignment = VerticalAlignment.Center;
        Motion.Ease(savedLabel, TimeSpan.FromMilliseconds(150));
        save = new OpenGrindButton(OpenGrindButton.Words("Save changes", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
        save.Help("Save changes (Ctrl+S)");
        save.Click += (_, _) => Save();

        var buttons = new Grid { ColumnSpacing = 10 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.Children.Add(remove);
        Grid.SetColumn(delete, 1);
        buttons.Children.Add(delete);
        Grid.SetColumn(savedLabel, 3);
        buttons.Children.Add(savedLabel);
        Grid.SetColumn(save, 4);
        buttons.Children.Add(save);
        var card = StoryCard.Make(Ui.Column(12, name, parts, buttons));
        card.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key != Key.S || e.KeyModifiers != KeyModifiers.Control) return;
            e.Handled = true;
            Save();
        }, RoutingStrategies.Tunnel);
        Content = card;
        Focusable = false;
        Refresh();
        if (takesFocus) AttachedToVisualTree += FirstLoad;
        DetachedFromVisualTree += (_, _) => model.KeepDraftsNow();
    }

    private bool CanSave => IsChanged && !isReadOnly;

    private void Save()
    {
        if (!CanSave || !model.Update(story)) return;
        justSaved = true;
        Refresh();
    }

    private void FirstLoad(object? sender, VisualTreeAttachmentEventArgs e)
    {
        AttachedToVisualTree -= FirstLoad;
        TakeFocus();
    }

    private void TakeFocus()
    {
        switch (StoryFields.FirstEmpty(story.Title, story.Situation, story.Action, story.Result))
        {
            case StoryField.Title: name.Box.Focus(); break;
            case { } field: parts.Focus(field); break;
        }
    }

    private bool IsChanged => (story.Title, story.Situation, story.Action, story.Result) != (saved.Title, saved.Situation, saved.Action, saved.Result);

    public void Rebase(Story saved, bool isReadOnly)
    {
        this.saved = saved;
        this.isReadOnly = isReadOnly;
        if (!model.Edits.ContainsKey(saved.Id)) story = story with { Id = saved.Id, Themes = saved.Themes, CreatedAt = saved.CreatedAt, UpdatedAt = saved.UpdatedAt };
        Refresh();
    }

    private void Change(Func<Story, Story> change)
    {
        var next = change(story);
        if (next == story) return;
        story = next;
        justSaved = false;
        if (IsChanged) model.Edits[saved.Id] = story; else model.Edits.Remove(saved.Id);
        model.KeepDraftsSoon();
        Refresh();
    }

    private void Refresh()
    {
        remove.IsEnabled = !isReadOnly;
        delete.IsEnabled = !isReadOnly;
        save.IsEnabled = IsChanged && !isReadOnly;
        savedLabel.Opacity = justSaved ? 1 : 0;
    }

    private async void ConfirmDelete()
    {
        try
        {
            if (app.SheetHost is not { } host) return;
            var confirmed = await AccountSheets.ConfirmDialog(
                host,
                $"Delete {(saved.Title.Length == 0 ? "this story" : saved.Title)}?",
                StoryDeleteWords.Message(model.Uses(saved)),
                "Delete",
                "Cancel",
                primaryIsDefault: false,
                danger: true);
            if (confirmed) model.Delete(saved);
        }
        catch (Exception ex) { Log.Error($"Story delete failed: {ex.Message}"); }
    }
}

public static class StoryDeleteWords
{
    public static string Message(int uses) =>
        uses > 1 ? $"It's used on {uses} questions and goes from all of them. This can't be undone." : "This can't be undone.";
}

public enum StoryField { Title, Situation, Action, Result }

public static class StoryFields
{
    public static StoryField? FirstEmpty(string title, string situation, string action, string result)
    {
        StoryField[] fields = [StoryField.Title, StoryField.Situation, StoryField.Action, StoryField.Result];
        string[] texts = [title, situation, action, result];
        for (var i = 0; i < fields.Length; i++) if (texts[i].Length == 0) return fields[i];
        return null;
    }
}

public static class StoryPartWords
{
    public sealed record Words(string Label, string Hint, string Prompt);

    public const int LeastLines = 3;

    public static readonly Words Situation = new("What was happening", "The team, the goal, what was at stake.",
        "Set the scene: who was involved, what you were trying to do, and what made it hard.");
    public static readonly Words Action = new("What you did", "Your own part, in the order it happened.",
        "Your own steps, one after another. Say \"I\" for what you did, and why you chose it.");
    public static readonly Words Result = new("What came of it", "What changed, and what you'd do again.",
        "What happened because of it, with a number if you have one, and what you would change next time.");
}

public sealed record StoryWrittenMoment(
    StoryWritten Written, StoryPlace? Place, bool Animates, string BackLabel, Action Drawn, Action? GoNext, Action Back);

/// "Story written": the parts written, with their words, how many stories you have and where the question is in its list.
internal sealed class StoryWrittenCard : UserControl
{
    private readonly StoryWrittenMoment moment;
    private readonly Grid body = new();
    private bool? wide;

    public StoryWrittenCard(StoryWrittenMoment moment)
    {
        this.moment = moment;
        Focusable = false;
        var card = MomentCard.Wrap(body, new Thickness(20, 18, 20, 16));
        Content = card;
        SizeChanged += (_, e) => Lay(e.NewSize.Width - 40 >= 620);
        Lay(true);
        if (moment.Animates) MomentCard.Rise(card);
        AttachedToVisualTree += (_, _) => moment.Drawn();
    }

    private void Lay(bool isWide)
    {
        if (wide == isWide) return;
        wide = isWide;
        body.Children.Clear();
        body.ColumnDefinitions.Clear();
        body.RowDefinitions.Clear();
        if (isWide)
        {
            body.ColumnSpacing = 22;
            body.RowSpacing = 0;
            body.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            body.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1)));
            body.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(180)));
            var facts = Facts();
            facts.VerticalAlignment = VerticalAlignment.Center;
            body.Children.Add(facts);
            var line = new Border { Background = Palette.Line, Margin = new Thickness(0, -2, 0, -2) };
            Grid.SetColumn(line, 1);
            body.Children.Add(line);
            var actions = Actions();
            actions.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(actions, 2);
            body.Children.Add(actions);
        }
        else
        {
            body.ColumnSpacing = 0;
            body.RowSpacing = 16;
            body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            body.Children.Add(Facts());
            var actions = Actions();
            Grid.SetRow(actions, 1);
            body.Children.Add(actions);
        }
    }

    private Control Facts()
    {
        var written = moment.Written;
        var saved = Ui.Text(written.Saved, 13.5, Palette.Label2);
        saved.TextWrapping = TextWrapping.Wrap;
        saved.Margin = new Thickness(0, -4, 0, 0);
        var column = Ui.Column(12, new SolveHeadline(written.Headline, null, moment.Animates), saved);
        if (written.Parts.Count > 0)
        {
            var parts = new Grid { ColumnSpacing = 14, Margin = new Thickness(0, 2, 0, 0) };
            for (var i = 0; i < written.Parts.Count; i++)
            {
                var part = written.Parts[i];
                parts.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                var tick = Ui.Image("checkmark", 10.5, Palette.Positive);
                var name = Ui.Text(part.Name, 12.5, Palette.Label, FontWeight.Medium);
                name.MaxLines = 2;
                name.TextWrapping = TextWrapping.Wrap;
                var words = Ui.Text(Format.Count(part.Words, "word"), 11.5, Palette.Label3);
                var each = Ui.Column(5, Ui.Row(6, tick, name), new MomentBar(1, 3), words);
                AutomationProperties.SetName(each, $"{part.Name}, {Format.Count(part.Words, "word")}");
                Grid.SetColumn(each, i);
                parts.Children.Add(each);
            }
            column.Children.Add(parts);
        }
        var flow = new ChipFlow(18);
        flow.Children.Add(Ui.Text(written.StoriesLine, 13, Palette.Positive, FontWeight.SemiBold));
        flow.Children.Add(Ui.Text(written.UsesLine, 13, Palette.Label2));
        if (moment.Place is { } place) flow.Children.Add(Ui.Text(place.Line, 13, Palette.Label2));
        column.Children.Add(flow);
        return column;
    }

    private Control Actions()
    {
        var column = Ui.Column(8);
        if (moment.GoNext is { } goNext)
        {
            var next = new OpenGrindButton(OpenGrindButton.Words("Next prompt", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Stretch };
            next.Click += (_, _) => goNext();
            next.Help($"The next question in {moment.Place?.List ?? "the list"}");
            column.Children.Add(next);
        }
        var kind = moment.GoNext is null ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var back = new OpenGrindButton(OpenGrindButton.Words(moment.BackLabel, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        back.Click += (_, _) => moment.Back();
        column.Children.Add(back);
        return column;
    }
}
