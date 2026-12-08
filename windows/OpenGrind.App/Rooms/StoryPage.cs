#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;
using Windows.Foundation;
using Windows.System;
#endif

namespace OpenGrind.App;

#if !OG_PURE
/// A Behavioural question's page, laid out as a question's: the prompt across the top,
/// then your story for it in three parts, stories written for other questions on the same theme, and the follow-ups and what a strong
/// answer shows, with where you stand and its lists beside them. It opens from anywhere a question is listed, inside the section it was
/// opened in, and Back returns there.
public sealed partial class StoryPage : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private AskedAtRead? askedAt;
    /// Help on this question, made when Ask Sam is pressed and kept while its sheet is up.
    private StoryHelp? help;
    private readonly Grid page = new();
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private ContentPresenter side = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private StoryWorkspace? workspace;
    /// The question the body was built for: a change to its stories redraws the workspace and the side, not the page.
    private string? shown;
    private bool pending;
    /// The header's soft green while the story's card shows.
    private readonly Border glow = new() { IsHitTestVisible = false };
    /// The story's column, and where it was scrolled to once its card had come: scrolling on from there dismisses the card.
    private ScrollViewer? main;
    private double? writtenAt;
    private StoryWritten? lastWritten;

    public StoryPage(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        IsTabStop = false;
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        page.Children.Add(glow);
        page.Children.Add(new PageHeader(app, actions: new DeckBar(app, id)));
        Grid.SetRow(body, 1);
        page.Children.Add(body);
        Content = page;
        Build();
        Loaded += async (_, _) =>
        {
            app.Rooms.PropertyChanged += RoomsChanged;
            app.PropertyChanged += AppChanged;
            await app.Rooms.OpenStory(id);
            Build();
            var read = await app.AskedAt(id);
            askedAt = read;
            BuildSide();
        };
        Unloaded += (_, _) =>
        {
            app.Rooms.PropertyChanged -= RoomsChanged;
            app.PropertyChanged -= AppChanged;
            // The card is for the save just made: leaving the page dismisses it.
            if (app.Rooms.Written?.QuestionID == id) app.Rooms.DismissWritten();
        };
    }

    private void RoomsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RoomsModel.Written)) WrittenChanged();
        // A save sets several of these at once: the page is drawn again once, after them.
        if (pending) return;
        pending = true;
        DispatcherQueue.TryEnqueue(() =>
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
        // Ask Sam is offered only while no help is starting or on.
        else if (e.PropertyName is nameof(AppModel.HelpStart) or nameof(AppModel.Interview)) workspace?.Build();
    }

    /// The card came or went. It is where the form was, at the top: it comes into sight, and only scrolling on from there dismisses it.
    private async void WrittenChanged()
    {
        var written = app.Rooms.Written;
        if (written == lastWritten) return;
        lastWritten = written;
        writtenAt = null;
        glow.Child = written?.QuestionID == id ? new SolveGlow(Motion.Enabled && !app.Rooms.WrittenDrawn) : null;
        if (written?.QuestionID != id || main is null) return;
        main.ChangeView(null, 0, null, !Motion.Enabled);
        await Task.Delay(500);
        if (app.Rooms.Written is not null && main is not null) writtenAt = main.VerticalOffset;
    }

    /// The card for the first story saved on this question, with where the question is in its list and the way on.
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
                Margin = new Thickness(0, 60, 0, 0), VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Stretch,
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
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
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
            MaxWidth = Metrics.ReadingWidth, HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(Metrics.PageMargin, 22, Metrics.PageMargin, 32),
        };
        var main = new ScrollViewer
        {
            Content = workspace, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        main.ViewChanged += (_, _) =>
        {
            if (writtenAt is { } at && Math.Abs(main.VerticalOffset - at) > 40) app.Rooms.DismissWritten();
        };
        this.main = main;
        side = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Stretch };
        var sideScroll = new ScrollViewer { Content = side, HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var split = new ResizableSplit(SidePanelWidth.QuestionSideOfReading, main, sideScroll, () => app.Defaults.QuestionSideWidth, width =>
        {
            app.Defaults.QuestionSideWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, name: "the side panel", trailing: true, hairline: true);
        Grid.SetRow(split, 2);
        column.Children.Add(split);
        body.Content = column;
        BuildSide();
    }

    private FrameworkElement Header(StoryQuestion story, CatalogEntry? entry)
    {
        var flag = app.FlagSubject(id);
        // "Putting users first": the question's topic, as Explore's column shows it.
        var topic = entry?.Topics.FirstOrDefault() is { } first ? app.TopicName(first) : null;
        var top = new Grid();
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.Children.Add(new SectionLabel(string.Join(" · ", new[] { "Behavioural", topic }.OfType<string>())) { VerticalAlignment = VerticalAlignment.Center });
        if (flag is not null)
        {
            var button = new QuestionFlagButton(app, flag, flushTrailing: true) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(button, 1);
            top.Children.Add(button);
        }
        var title = new TextBlock { Text = story.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true };
        Font.Display(title, 30, FontWeights.Bold);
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
        var stateTitle = Ui.Text(state.Title, 13, Palette.Label, FontWeights.SemiBold);
        stateTitle.VerticalAlignment = VerticalAlignment.Center;
        var status = Ui.Column(8, new SectionLabel("Your status"), Ui.Row(8, new QuestionGlyph(app, id, entry.Domain) { VerticalAlignment = VerticalAlignment.Center }, stateTitle));
        var masonry = new PageMasonry(260, spacing: 32) { Margin = new Thickness(20, 22, 20, 22) };
        masonry.Children.Add(status);
        masonry.Children.Add(new QuestionListsSection(app, entry));
        masonry.Children.Add(new AskedAtSection(app, id, askedAt));
        side.Content = masonry;
    }
}

internal sealed partial class StoryWorkspace : UserControl
{
    private readonly AppModel app;
    private readonly StoryQuestion story;
    private readonly System.Action askForHelp;
    /// The first story was just saved: its card is where the form was, and the story under it is faded until it is dismissed.
    private readonly Func<StoryWrittenMoment?> moment;
    private bool showsGuide;
    /// Each story's editor, kept while it is on the question, so what it holds (and "Saved") outlives the page being drawn again.
    private readonly Dictionary<string, StoryEditor> editors = [];
    /// The page has given the keyboard to a field once: a page drawn again (a save that failed, a story attached or detached, suggestions) never
    /// takes it back from where the person is typing, as the Mac's onAppear fires once.
    private bool keyboardGiven;
    /// The column the editors were last put in: they leave it before they go in the next.
    private StackPanel? mineHost;

    public StoryWorkspace(AppModel app, StoryQuestion story, System.Action askForHelp, Func<StoryWrittenMoment?> moment)
    {
        this.app = app;
        this.story = story;
        this.askForHelp = askForHelp;
        this.moment = moment;
        IsTabStop = false;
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
        heading.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        heading.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var yours = Ui.Text("Your story", 14, Palette.Label, FontWeights.SemiBold);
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
            // Only the first story takes the keyboard on opening: with several, the others would fight it for the focus.
            var first = true;
            foreach (var saved in model.Attached)
            {
                if (editors.TryGetValue(saved.Id, out var editor)) editor.Rebase(saved, isReadOnly);
                // Not under the card: the story is faded there, and a click on it dismisses the card first.
                else editors[saved.Id] = editor = new StoryEditor(model, saved, isReadOnly, takesFocus: first && !keyboardGiven && written is null);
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
            var catcher = new Border { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
            catcher.Tapped += (_, _) => model.DismissWritten();
            AutomationProperties.SetAccessibilityView(catcher, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
            faded.Children.Add(catcher);
            column.Children.Add(faded);
        }
        else column.Children.Add(mine);

        if (model.Suggestions.Count > 0) column.Children.Add(Suggestions(model, isReadOnly));
        if (story.FollowUps.Count > 0 || story.Rubric.Count > 0) column.Children.Add(Guide());
        if (model.Problem is { } problem) column.Children.Add(new NoticeBar(NoticeBar.ToneKind.Warning, problem));
        Content = column;
    }

    private static FrameworkElement Suggestions(RoomsModel model, bool isReadOnly)
    {
        var title = Ui.Text("Stories you could use here", 14, Palette.Label, FontWeights.SemiBold);
        var line = Ui.Text("Written for other questions on the same theme.", 12, Palette.Label3);
        var rows = new StackPanel();
        for (var i = 0; i < model.Suggestions.Count; i++)
        {
            var mine = model.Suggestions[i];
            if (i > 0) rows.Children.Add(Hairline.Make());
            var row = new Grid { Padding = new Thickness(14, 0, 14, 0), Height = 44, ColumnSpacing = 12 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var name = Ui.Text(mine.Title.Length == 0 ? "Untitled story" : mine.Title, 13, Palette.Label, FontWeights.Medium);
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

    private FrameworkElement Guide()
    {
        var chevron = Ui.Image("chevron.right", 10, Palette.Label2);
        chevron.FontWeight = FontWeights.Bold;
        chevron.RenderTransformOrigin = new Point(0.5, 0.5);
        var turn = new RotateTransform { Angle = showsGuide ? 90 : 0 };
        chevron.RenderTransform = turn;
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Text("Follow-ups and what a strong answer shows", 13, Palette.Label2, FontWeights.SemiBold);
        var label = Ui.Row(6, chevron, words);
        var toggle = new PlainButton { Content = label, HorizontalAlignment = HorizontalAlignment.Left };
        AutomationProperties.SetName(toggle, "Follow-ups and what a strong answer shows");
        var cards = new FitsAcross(FollowUps(), Rubric(), 300, 14) { Visibility = showsGuide ? Visibility.Visible : Visibility.Collapsed, Opacity = showsGuide ? 1 : 0 };
        Motion.Ease(cards, TimeSpan.FromMilliseconds(180));
        toggle.Click += (_, _) =>
        {
            showsGuide = !showsGuide;
            turn.Angle = showsGuide ? 90 : 0;
            cards.Visibility = showsGuide ? Visibility.Visible : Visibility.Collapsed;
            cards.Opacity = showsGuide ? 1 : 0;
        };
        return Ui.Column(10, toggle, cards);
    }

    private FrameworkElement FollowUps()
    {
        var rows = new List<FrameworkElement>();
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

    private FrameworkElement Rubric()
    {
        var rows = new List<FrameworkElement>();
        foreach (var row in story.Rubric)
        {
            var skill = Ui.Text(row.Skill, 13, Palette.Label, FontWeights.SemiBold);
            skill.TextWrapping = TextWrapping.Wrap;
            var strong = Ui.Text($"Strong: {row.Strong}", 12, Palette.Label2);
            strong.TextWrapping = TextWrapping.Wrap;
            var weak = Ui.Text($"Weak: {row.Weak}", 12, Palette.Label3);
            weak.TextWrapping = TextWrapping.Wrap;
            rows.Add(Ui.Column(3, skill, strong, weak));
        }
        return RailCard("What a strong answer shows", rows);
    }

    /// A small card on the page's right rail (the Mac's `RailCard`, which the company page shares).
    private static Border RailCard(string eyebrow, List<FrameworkElement> content)
    {
        var column = Ui.Column(10, new SectionLabel(eyebrow));
        foreach (var item in content) column.Children.Add(item);
        return new Border
        {
            Padding = new Thickness(14), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Child = column, HorizontalAlignment = HorizontalAlignment.Stretch, MinWidth = 300,
        };
    }
}

/// SwiftUI's `ViewThatFits` over two blocks: side by side, top-aligned, when both fit at their least width; else one under the other.
internal sealed partial class FitsAcross : Panel
{
    private readonly double least, spacing;

    public FitsAcross(FrameworkElement first, FrameworkElement second, double least, double spacing)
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

/// Situation, what you did, what came of it: the three parts of a story, on its page and in a help room. Each field is a few lines
/// tall and grows with what is typed, so none of it is out of sight.
public sealed partial class StoryParts : UserControl
{
    private readonly TextBox situationBox, actionBox, resultBox;

    public StoryParts(string situation, string action, string result, Action<string> situationChanged, Action<string> actionChanged, Action<string> resultChanged)
    {
        var (first, second, third) = (Part(StoryPartWords.Situation, situation, situationChanged), Part(StoryPartWords.Action, action, actionChanged),
            Part(StoryPartWords.Result, result, resultChanged));
        (situationBox, actionBox, resultBox) = (first.Box, second.Box, third.Box);
        Content = Ui.Column(12, first.View, second.View, third.View);
        IsTabStop = false;
    }

    /// The keyboard to one of the three parts; the name is the page's own field.
    public void Focus(StoryField field)
    {
        var box = field switch { StoryField.Situation => situationBox, StoryField.Action => actionBox, StoryField.Result => resultBox, _ => null };
        box?.Focus(FocusState.Programmatic);
    }

    private static (FrameworkElement View, TextBox Box) Part(StoryPartWords.Words words, string text, Action<string> changed)
    {
        var title = Ui.Text(words.Label, 12, Palette.Label2, FontWeights.SemiBold);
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
        // The least lines to begin with; a TextBox with no height of its own grows with its text.
        box.Margin = new Thickness(0, 6, 0, 6);
        box.MinHeight = 18 * StoryPartWords.LeastLines;
        box.VerticalAlignment = VerticalAlignment.Top;
        box.TextChanged += (_, _) => changed(box.Text);
        return (Ui.Column(5, heading, field), box);
    }
}

/// The raised card a story is written in, on its page.
internal static class StoryCard
{
    public static Border Make(UIElement content) => new()
    {
        Padding = new Thickness(16), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12), Child = content,
    };
}

/// A story not written yet. What is typed is kept as a draft for the question, so leaving the page loses nothing.
internal sealed partial class NewStoryForm : UserControl
{
    private readonly RoomsModel model;
    private readonly string questionID;
    private readonly bool isReadOnly;
    private StoryDraft draft;
    private readonly OpenGrindButton save;
    private readonly PromptedField name;
    private readonly StoryParts parts;

    /// `takesFocus`: the form's first empty field takes the keyboard, once, as it first shows.
    public NewStoryForm(RoomsModel model, string questionID, bool isReadOnly, bool takesFocus = true)
    {
        this.model = model;
        this.questionID = questionID;
        this.isReadOnly = isReadOnly;
        draft = model.Drafts.GetValueOrDefault(questionID) ?? new StoryDraft();
        name = new PromptedField("A name you'll know it by", "A name you'll know it by");
        name.Box.Text = draft.Title;
        name.Box.TextChanged += (_, _) => Change(d => d with { Title = name.Box.Text });
        parts = new StoryParts(draft.Situation, draft.Action, draft.Result,
            text => Change(d => d with { Situation = text }), text => Change(d => d with { Action = text }), text => Change(d => d with { Result = text }));
        save = new OpenGrindButton(OpenGrindButton.Words("Save story", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Right };
        save.Help("Save story (Ctrl+S)");
        save.Click += (_, _) => Save();
        var card = StoryCard.Make(Ui.Column(12, name, parts, save));
        // Ctrl+S while a field here has the keyboard.
        var accelerator = new KeyboardAccelerator { Key = VirtualKey.S, Modifiers = VirtualKeyModifiers.Control, ScopeOwner = card };
        accelerator.Invoked += (_, args) =>
        {
            args.Handled = true;
            Save();
        };
        card.KeyboardAccelerators.Add(accelerator);
        Content = card;
        IsTabStop = false;
        Refresh();
        if (takesFocus) Loaded += FirstLoad;
        Unloaded += (_, _) => model.KeepDraftsNow();
    }

    private bool CanSave => !draft.IsEmpty && !isReadOnly;

    private void Save()
    {
        if (!CanSave) return;
        // Saved, the story is on the question and the page draws its editor in place of this form.
        if (model.SaveNewStory(draft.Title, draft.Situation, draft.Action, draft.Result)) draft = new StoryDraft();
    }

    private void FirstLoad(object sender, RoutedEventArgs e)
    {
        Loaded -= FirstLoad;
        TakeFocus();
    }

    /// The keyboard goes to the first field with nothing in it, so a person opening the page can start writing.
    private void TakeFocus()
    {
        switch (StoryFields.FirstEmpty(draft.Title, draft.Situation, draft.Action, draft.Result))
        {
            case StoryField.Title: name.Box.Focus(FocusState.Programmatic); break;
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
internal sealed partial class StoryEditor : UserControl
{
    private readonly RoomsModel model;
    private Story saved;
    private bool isReadOnly;
    private Story story;
    private bool justSaved;
    private readonly OpenGrindButton remove;
    private readonly DeleteButton delete;
    private readonly OpenGrindButton save;
    private readonly FrameworkElement savedLabel;
    private readonly PromptedField name;
    private readonly StoryParts parts;

    /// `takesFocus`: the first story on the page, whose first empty field takes the keyboard on opening.
    public StoryEditor(RoomsModel model, Story saved, bool isReadOnly, bool takesFocus = false)
    {
        this.model = model;
        this.saved = saved;
        this.isReadOnly = isReadOnly;
        story = model.Edits.GetValueOrDefault(saved.Id) ?? saved;
        name = new PromptedField("A name you'll know it by", "A name you'll know it by");
        name.Box.Text = story.Title;
        name.Box.TextChanged += (_, _) => Change(s => s with { Title = name.Box.Text });
        parts = new StoryParts(story.Situation, story.Action, story.Result,
            text => Change(s => s with { Situation = text }), text => Change(s => s with { Action = text }), text => Change(s => s with { Result = text }));

        remove = new OpenGrindButton(OpenGrindButton.Words("Remove from this question", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        remove.Click += (_, _) => model.Detach(this.saved);
        remove.Help("Takes this story off this question. It stays saved, and questions on the same theme can still use it.");
        delete = new DeleteButton(ConfirmDelete);
        var check = Ui.Image("checkmark", 12, Palette.Positive);
        savedLabel = Ui.Row(5, check, Ui.Text("Saved", 12, Palette.Positive, FontWeights.Medium));
        savedLabel.VerticalAlignment = VerticalAlignment.Center;
        Motion.Ease(savedLabel, TimeSpan.FromMilliseconds(150));
        save = new OpenGrindButton(OpenGrindButton.Words("Save changes", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
        save.Help("Save changes (Ctrl+S)");
        save.Click += (_, _) => Save();

        var buttons = new Grid { ColumnSpacing = 10 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.Children.Add(remove);
        Grid.SetColumn(delete, 1);
        buttons.Children.Add(delete);
        Grid.SetColumn(savedLabel, 3);
        buttons.Children.Add(savedLabel);
        Grid.SetColumn(save, 4);
        buttons.Children.Add(save);
        var card = StoryCard.Make(Ui.Column(12, name, parts, buttons));
        // Ctrl+S while a field here has the keyboard.
        var accelerator = new KeyboardAccelerator { Key = VirtualKey.S, Modifiers = VirtualKeyModifiers.Control, ScopeOwner = card };
        accelerator.Invoked += (_, args) =>
        {
            args.Handled = true;
            Save();
        };
        card.KeyboardAccelerators.Add(accelerator);
        Content = card;
        IsTabStop = false;
        Refresh();
        if (takesFocus) Loaded += FirstLoad;
        Unloaded += (_, _) => model.KeepDraftsNow();
    }

    private bool CanSave => IsChanged && !isReadOnly;

    private void Save()
    {
        if (!CanSave || !model.Update(story)) return;
        justSaved = true;
        Refresh();
    }

    private void FirstLoad(object sender, RoutedEventArgs e)
    {
        Loaded -= FirstLoad;
        TakeFocus();
    }

    private void TakeFocus()
    {
        switch (StoryFields.FirstEmpty(story.Title, story.Situation, story.Action, story.Result))
        {
            case StoryField.Title: name.Box.Focus(FocusState.Programmatic); break;
            case { } field: parts.Focus(field); break;
        }
    }

    private bool IsChanged => (story.Title, story.Situation, story.Action, story.Result) != (saved.Title, saved.Situation, saved.Action, saved.Result);

    /// The story as saved now, after the page was drawn again: what is typed here stays.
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
        if (XamlRoot is not { } root) return;
        var dialog = new ContentDialog
        {
            XamlRoot = root, Title = $"Delete {(saved.Title.Length == 0 ? "this story" : saved.Title)}?",
            Content = StoryDeleteWords.Message(model.Uses(saved)),
            PrimaryButtonText = "Delete", CloseButtonText = "Cancel", DefaultButton = ContentDialogButton.Close,
            RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary) model.Delete(saved);
    }
}
#endif

public static class StoryDeleteWords
{
    /// Deleting takes the story off every question it is on, so the question says how many.
    public static string Message(int uses) =>
        uses > 1 ? $"It's used on {uses} questions and goes from all of them. This can't be undone." : "This can't be undone.";
}

/// A story's four fields, in the order they are written in.
public enum StoryField { Title, Situation, Action, Result }

public static class StoryFields
{
    /// The first field with nothing in it, the one to start typing in; null when every field has something.
    public static StoryField? FirstEmpty(string title, string situation, string action, string result)
    {
        StoryField[] fields = [StoryField.Title, StoryField.Situation, StoryField.Action, StoryField.Result];
        string[] texts = [title, situation, action, result];
        for (var i = 0; i < fields.Length; i++) if (texts[i].Length == 0) return fields[i];
        return null;
    }
}

/// What each part of a story is for: its heading, what it holds, and what the empty field says.
public static class StoryPartWords
{
    public sealed record Words(string Label, string Hint, string Prompt);

    /// A part is this many lines tall at least, and grows with what is typed.
    public const int LeastLines = 3;

    public static readonly Words Situation = new("What was happening", "The team, the goal, what was at stake.",
        "Set the scene: who was involved, what you were trying to do, and what made it hard.");
    public static readonly Words Action = new("What you did", "Your own part, in the order it happened.",
        "Your own steps, one after another. Say \"I\" for what you did, and why you chose it.");
    public static readonly Words Result = new("What came of it", "What changed, and what you'd do again.",
        "What happened because of it, with a number if you have one, and what you would change next time.");
}

/// What the page hands the story's card: the facts, and the way on. `GoNext` is Next prompt, when the list has a question after this one.
public sealed record StoryWrittenMoment(
    StoryWritten Written, StoryPlace? Place, bool Animates, string BackLabel, Action Drawn, Action? GoNext, Action Back);

#if !OG_PURE
/// "Story written": the parts written, with their words, how many stories you have and where the question is in its list, then Next prompt and
/// the way back. The same card as a solve's, smaller.
internal sealed partial class StoryWrittenCard : UserControl
{
    private readonly StoryWrittenMoment moment;
    private readonly Grid body = new();
    private bool? wide;

    public StoryWrittenCard(StoryWrittenMoment moment)
    {
        this.moment = moment;
        IsTabStop = false;
        var card = MomentCard.Wrap(body, new Thickness(20, 18, 20, 16));
        Content = card;
        SizeChanged += (_, e) => Lay(e.NewSize.Width - 40 >= 620);
        Lay(true);
        if (moment.Animates) MomentCard.Rise(card);
        Loaded += (_, _) => moment.Drawn();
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
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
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
            body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            body.Children.Add(Facts());
            var actions = Actions();
            Grid.SetRow(actions, 1);
            body.Children.Add(actions);
        }
    }

    private FrameworkElement Facts()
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
                parts.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var tick = Ui.Image("checkmark", 10.5, Palette.Positive);
                var name = Ui.Text(part.Name, 12.5, Palette.Label, FontWeights.Medium);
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
        flow.Children.Add(Ui.Text(written.StoriesLine, 13, Palette.Positive, FontWeights.SemiBold));
        flow.Children.Add(Ui.Text(written.UsesLine, 13, Palette.Label2));
        if (moment.Place is { } place) flow.Children.Add(Ui.Text(place.Line, 13, Palette.Label2));
        column.Children.Add(flow);
        return column;
    }

    private FrameworkElement Actions()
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
#endif
