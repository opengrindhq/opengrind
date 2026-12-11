using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;
using Candidate = OpenGrind.Session.CatalogRepository.MatchCandidate;

namespace OpenGrind.App;

/// Step 2: one box for what you remember, "Is it this one?" under it, and the list of questions it fills: each a row with its round, its name, its
/// category and a twist. A row dragged onto another joins that round; the round's tag changes its stage.
internal sealed class ShareAskedStep : UserControl, IShareStepView
{
    private readonly AppModel app;
    private readonly Func<ShareDraft> draft;
    private readonly Action<Action<ShareDraft>, bool> edit;
    private readonly ShareMatcher matcher;
    private readonly PromptedField field;
    private readonly ContentControl trailingHost = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentControl suggestionsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl listHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private int highlighted;
    private readonly HashSet<string> twisting = [];
    private string? dragging;

    public ShareAskedStep(AppModel app, Func<ShareDraft> draft, Action<Action<ShareDraft>, bool> edit, ShareMatcher matcher)
    {
        this.app = app;
        this.draft = draft;
        this.edit = edit;
        this.matcher = matcher;
        Focusable = false;
        var heading = Ui.Text("What did they ask?", 17, Palette.Label, FontWeight.SemiBold);
        var line = Ui.Text("The name if you know it, or whatever you remember about it.", 13, Palette.Label2);
        line.Margin = new Thickness(0, 4, 0, 0);
        line.TextWrapping = TextWrapping.Wrap;

        field = new PromptedField(Prompt, Prompt, well: false);
        field.Box.FontSize = 13.5;
        field.Box.Text = matcher.Text;
        field.Box.TextChanged += (_, _) =>
        {
            var current = field.Box.Text ?? "";
            if (current != matcher.Text) matcher.Type(current);
        };
        field.Box.KeyDown += BoxKey;
        var glass = Ui.Image("magnifyingglass", 12, Palette.Label3);
        glass.FontWeight = FontWeight.Medium;
        var inBox = new Grid { ColumnSpacing = 8 };
        inBox.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inBox.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inBox.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(field, 1);
        Grid.SetColumn(trailingHost, 2);
        inBox.Children.Add(glass);
        inBox.Children.Add(field);
        inBox.Children.Add(trailingHost);
        var box = new FieldChrome(inBox, 38) { Margin = new Thickness(0, 14, 0, 0) };
        suggestionsHost.Margin = new Thickness(0, 8, 0, 0);
        listHost.Margin = new Thickness(0, 18, 0, 0);

        var column = new StackPanel();
        column.Children.Add(heading);
        column.Children.Add(line);
        column.Children.Add(box);
        column.Children.Add(suggestionsHost);
        column.Children.Add(listHost);
        Content = column;
        AttachedToVisualTree += (_, _) => field.Box.Focus();
        WhileShown.Attach(this, matcher, MatcherChanged);
        Redraw();
    }

    private ShareDraft Draft => draft();
    private List<ShareFlow.Row> Rows => ShareFlow.Rows(Draft);
    private string Typed => matcher.Text.Trim();
    private bool ShowsSuggestions => Typed.Length > 0;
    private string Prompt => Rows.Count == 0 ? "Two Sum, or “the cache one that evicts the oldest”" : "Another question…";

    public void Redraw()
    {
        field.Box.Watermark = Prompt;
        RenderTrailing();
        RenderSuggestions();
        RenderList();
    }

    private void MatcherChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ShareMatcher.Text):
                if ((field.Box.Text ?? "") != matcher.Text) field.Box.Text = matcher.Text;
                highlighted = 0;
                RenderTrailing();
                RenderSuggestions();
                break;
            case nameof(ShareMatcher.Suggestions) or nameof(ShareMatcher.Unsure):
                highlighted = 0;
                RenderSuggestions();
                break;
            case nameof(ShareMatcher.IsAsking) or nameof(ShareMatcher.Settled) or nameof(ShareMatcher.Source):
                RenderTrailing();
                RenderSuggestions();
                break;
        }
    }

    private void RenderTrailing() =>
        trailingHost.Content = matcher.IsAsking ? Ui.Spinner(13) : ShowsSuggestions ? new KeyHint("esc") : null;

    private void BoxKey(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                if (Typed.Length == 0) return;
                e.Handled = true;
                _ = Submit();
                break;
            case Key.Down when ShowsSuggestions:
                e.Handled = true;
                highlighted = Math.Min(highlighted + 1, matcher.Suggestions.Count);
                RenderSuggestions();
                break;
            case Key.Up when ShowsSuggestions:
                e.Handled = true;
                highlighted = Math.Max(highlighted - 1, 0);
                RenderSuggestions();
                break;
            case Key.Escape when ShowsSuggestions:
                e.Handled = true;
                matcher.Clear();
                break;
        }
    }

    private async Task Submit()
    {
        if (Typed.Length == 0) return;
        if (await matcher.Submit()) return;
        if (highlighted < matcher.Suggestions.Count) Add(matcher.Suggestions[highlighted]); else AddNew();
    }

    private void RenderSuggestions()
    {
        if (!ShowsSuggestions)
        {
            suggestionsHost.Content = null;
            return;
        }
        var column = new StackPanel { Spacing = 6 };
        if (matcher.Suggestions.FirstOrDefault() is { } best)
        {
            var head = new Grid { Margin = new Thickness(4, 0, 4, 2) };
            var sparkle = Ui.Image("sparkles", 12, Palette.AccentText);
            sparkle.FontWeight = FontWeight.SemiBold;
            var ask = Ui.Text("Is it this one?", 13, Palette.Label, FontWeight.SemiBold);
            ask.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(Ui.Row(7, sparkle, ask));
            if (matcher.IsAsking)
            {
                var further = Ui.Text("Looking a bit further…", 11.5, Palette.Label3);
                further.HorizontalAlignment = HorizontalAlignment.Right;
                further.VerticalAlignment = VerticalAlignment.Center;
                head.Children.Add(further);
            }
            column.Children.Add(head);
            column.Children.Add(BestRow(best));
            for (var i = 1; i < matcher.Suggestions.Count; i++) column.Children.Add(OtherRow(matcher.Suggestions[i], highlighted == i));
            var none = Ui.Row(4, Ui.Text("None of these?", 12.5, Palette.Label3), AddNewLink("Add it as a new question"));
            none.Margin = new Thickness(4, 2, 4, 0);
            column.Children.Add(none);
            AddUnsureRows(column);
        }
        else if (matcher.IsAsking)
        {
            var looking = Ui.Text("Looking through the catalog…", 12.5, Palette.Label2);
            looking.VerticalAlignment = VerticalAlignment.Center;
            var row = Ui.Row(8, Ui.Spinner(13), looking);
            row.Height = 30;
            row.Margin = new Thickness(4, 0, 4, 0);
            column.Children.Add(row);
        }
        else
        {
            var words = Ui.Text(NoMatchWords, 12.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            var inner = new StackPanel { Spacing = 4, Margin = new Thickness(4, 0, 4, 0) };
            inner.Children.Add(words);
            inner.Children.Add(AddNewLink($"Add “{NewTitle(Typed)}” as a new question"));
            column.Children.Add(inner);
            AddUnsureRows(column);
        }
        suggestionsHost.Content = new Border
        {
            Padding = new Thickness(10),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = column,
        };
    }

    private void AddUnsureRows(StackPanel column)
    {
        foreach (var candidate in matcher.Unsure) column.Children.Add(OtherRow(candidate, false));
    }

    private string NoMatchWords
    {
        get
        {
            if (matcher.Settled) return matcher.Unsure.Count == 0 ? "Nothing in the catalog looks like it." : "Nothing in the catalog is a sure match.";
            return ShareMatcher.Words(Typed).Count < ShareMatcher.MinimumWords
                ? "No question by that name. A few more words help find it."
                : "No question by that name.";
        }
    }

    private Control BestRow(Candidate candidate)
    {
        var title = Ui.Text(candidate.Title, 13.5, Palette.Label, FontWeight.SemiBold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        var top = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7 };
        top.Children.Add(title);
        top.Children.Add(new DifficultyPill(candidate.Difficulty) { VerticalAlignment = VerticalAlignment.Center });
        if (ShareFlow.CategoryName(candidate.Category) is { } category) top.Children.Add(new Tag(category) { VerticalAlignment = VerticalAlignment.Center });
        var words = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
        words.Children.Add(top);
        if (candidate.Summary.Length > 0)
        {
            var summary = Ui.Text(candidate.Summary, 12, Palette.Label3);
            summary.MaxLines = 2;
            summary.TextWrapping = TextWrapping.Wrap;
            summary.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Children.Add(summary);
        }
        var yes = ShareUi.Button("Yes, add it", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small, () => Add(candidate));
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(yes, 1);
        row.Children.Add(words);
        row.Children.Add(yes);
        var lit = highlighted == 0;
        return new Border
        {
            Padding = new Thickness(12, 10, 12, 10),
            CornerRadius = new CornerRadius(8),
            Background = Palette.Panel,
            BorderBrush = lit ? Palette.AccentRing : Palette.Line2,
            BorderThickness = new Thickness(lit ? 1.5 : 1),
            Child = row,
        };
    }

    private Control OtherRow(Candidate candidate, bool lit)
    {
        var title = Ui.Text(candidate.Title, 13, Palette.Label, FontWeight.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(title);
        left.Children.Add(new DifficultyPill(candidate.Difficulty) { VerticalAlignment = VerticalAlignment.Center });
        var pick = ShareUi.Button("This one", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small, () => Add(candidate));
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(pick, 1);
        row.Children.Add(left);
        row.Children.Add(pick);
        return new Border
        {
            Height = 38,
            Padding = new Thickness(12, 0, 10, 0),
            CornerRadius = new CornerRadius(8),
            Background = Palette.Panel,
            BorderBrush = lit ? Palette.AccentRing : Palette.Line2,
            BorderThickness = new Thickness(lit ? 1.5 : 1),
            Child = row,
        };
    }

    private Control AddNewLink(string title)
    {
        var words = Ui.Text(title, 12.5, Palette.AccentText);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        if (highlighted >= matcher.Suggestions.Count && matcher.Suggestions.Count > 0) words.TextDecorations = TextDecorations.Underline;
        var button = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => AddNew();
        AutomationProperties.SetName(button, title);
        return button;
    }

    private void Add(Candidate candidate)
    {
        edit(d => ShareFlow.Add(new Experience.QuestionRef(candidate.Id), candidate.Category, d), true);
        matcher.Clear();
        field.Box.Focus();
    }

    private void AddNew()
    {
        var typed = Typed;
        if (typed.Length == 0) return;
        edit(d => ShareFlow.Add(NewQuestion(typed), null, d), true);
        matcher.Clear();
        field.Box.Focus();
    }

    public const int TitleLimit = 90;

    public static string NewTitle(string text)
    {
        var clean = text.Trim();
        var info = new StringInfo(clean);
        if (info.LengthInTextElements <= TitleLimit) return clean;
        var cut = info.SubstringByTextElements(0, TitleLimit - 1);
        var space = cut.LastIndexOf(' ');
        var atWord = space >= 0 ? cut[..space] : cut;
        return atWord.Trim() + "…";
    }

    public static Experience.QuestionRef NewQuestion(string text)
    {
        var clean = text.Trim();
        var title = NewTitle(clean);
        var info = new StringInfo(clean);
        return new Experience.QuestionRef(Title: title, Description: title == clean ? "" : info.LengthInTextElements <= 400 ? clean : info.SubstringByTextElements(0, 400));
    }

    private void RenderList()
    {
        var rows = Rows;
        if (rows.Count == 0)
        {
            listHost.Content = null;
            return;
        }
        var column = new StackPanel { Spacing = 6 };
        foreach (var row in rows)
        {
            var id = row.Id;
            var view = new ShareQuestionRow(app, row, Draft, edit, twisting.Contains(id),
                toggleTwist: () => { if (!twisting.Remove(id)) twisting.Add(id); RenderList(); },
                remove: () => { twisting.Clear(); edit(d => ShareFlow.Remove(id, d), true); });
            AttachRowDrag(view, id);
            column.Children.Add(view);
        }
        var end = Ui.Text(rows.Count > 1 ? "Drag a question onto another to put them in one round · Drop here for a round of its own" : "Each question you add starts the next round",
            11.5, Palette.Label3);
        end.VerticalAlignment = VerticalAlignment.Center;
        end.TextWrapping = TextWrapping.Wrap;
        var endZone = new Border
        {
            MinHeight = 28,
            Padding = new Thickness(4, 0, 4, 0),
            CornerRadius = new CornerRadius(7),
            Child = end,
            Background = Brushes.Transparent,
        };
        DragDrop.SetAllowDrop(endZone, true);
        endZone.AddHandler(DragDrop.DragOverEvent, (_, e) =>
        {
            if (dragging is null) return;
            e.DragEffects = DragDropEffects.Move;
            endZone.Background = Palette.AccentTint;
            end.Foreground = Palette.AccentText;
        });
        endZone.AddHandler(DragDrop.DragLeaveEvent, (_, _) =>
        {
            endZone.Background = Brushes.Transparent;
            end.Foreground = Palette.Label3;
        });
        endZone.AddHandler(DragDrop.DropEvent, (_, _) =>
        {
            endZone.Background = Brushes.Transparent;
            end.Foreground = Palette.Label3;
            if (dragging is not { } moving) return;
            dragging = null;
            twisting.Clear();
            edit(d => ShareFlow.Move(moving, null, d), true);
        });
        column.Children.Add(endZone);
        listHost.Content = column;
    }

    private void AttachRowDrag(ShareQuestionRow view, string id)
    {
        Point? dragStart = null;
        view.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(view).Properties.IsLeftButtonPressed) dragStart = e.GetPosition(view);
        };
        view.PointerReleased += (_, _) => dragStart = null;
        view.PointerMoved += async (_, e) =>
        {
            if (dragStart is not { } start || !e.GetCurrentPoint(view).Properties.IsLeftButtonPressed) return;
            var pos = e.GetPosition(view);
            if (Math.Abs(pos.X - start.X) < 6 && Math.Abs(pos.Y - start.Y) < 6) return;
            dragStart = null;
            dragging = id;
            var data = new DataTransfer();
            data.Add(DataTransferItem.CreateText(id));
            try { await DragDrop.DoDragDropAsync(e, data, DragDropEffects.Move); }
            catch (Exception ex) { Log.Error($"Question reorder drag failed: {ex.Message}"); }
            finally { if (dragging == id) dragging = null; }
        };
        DragDrop.SetAllowDrop(view, true);
        view.AddHandler(DragDrop.DragOverEvent, (_, e) =>
        {
            if (dragging is null || dragging == id) return;
            e.DragEffects = DragDropEffects.Move;
            view.DropTarget = true;
        });
        view.AddHandler(DragDrop.DragLeaveEvent, (_, _) => view.DropTarget = false);
        view.AddHandler(DragDrop.DropEvent, (_, _) =>
        {
            view.DropTarget = false;
            if (dragging is not { } moving) return;
            dragging = null;
            twisting.Clear();
            edit(d => ShareFlow.Move(moving, id, d), true);
        });
    }
}

/// One question in step 2's list: its round's tag (whose menu is the round's stage), its name, its category, a twist, and remove.
internal sealed class ShareQuestionRow : UserControl
{
    private readonly Border face;
    private readonly Rectangle dashes;
    private readonly bool isNew;
    private bool hovering, dropTarget;

    public ShareQuestionRow(AppModel app, ShareFlow.Row row, ShareDraft draft, Action<Action<ShareDraft>, bool> edit, bool twisting, Action toggleTwist, Action remove)
    {
        var round = draft.Rounds.FirstOrDefault(r => r.Id == row.Round);
        var entry = row.Question.Id is { } qid ? app.Entry(qid) : null;
        isNew = row.Question.Id is null;

        var grid = new Grid { ColumnSpacing = 10 };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var align = isNew ? VerticalAlignment.Top : VerticalAlignment.Center;

        var tag = RoundTag(row, round, draft, edit);
        tag.VerticalAlignment = align;
        if (isNew) tag.Margin = new Thickness(0, 1, 0, 0);
        grid.Children.Add(tag);

        var words = new StackPanel { Spacing = 2, VerticalAlignment = align };
        var name = entry?.Title ?? row.Question.Id ?? row.Question.Title ?? "New question";
        var title = Ui.Text(name, 13, Palette.Label, FontWeight.Medium);
        title.MaxLines = isNew ? 2 : 1;
        title.TextWrapping = isNew ? TextWrapping.Wrap : TextWrapping.NoWrap;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        if ((entry?.Title ?? row.Question.Title) is { Length: > 0 } help) title.Help(help);
        words.Children.Add(title);
        if (isNew)
        {
            var note = Ui.Text("New to us. We'll look at adding it to the catalog.", 12, Palette.Label3);
            note.TextWrapping = TextWrapping.Wrap;
            words.Children.Add(note);
        }
        else if (row.Question.Variant is { Length: > 0 } variant && !twisting)
        {
            var twist = Ui.Text($"Twist: {variant}", 12, Palette.Label2);
            twist.MaxLines = 1;
            twist.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Children.Add(twist);
        }
        Grid.SetColumn(words, 1);
        grid.Children.Add(words);

        var category = Category(entry, row, round, edit);
        if (category is not null)
        {
            category.VerticalAlignment = align;
            Grid.SetColumn(category, 2);
            grid.Children.Add(category);
        }
        if (!isNew)
        {
            var twistWords = Ui.Text(row.Question.Variant is { Length: > 0 } ? "Edit twist" : "+ twist", 12, twisting ? Palette.AccentText : Palette.Label3, FontWeight.Medium);
            twistWords.MaxLines = 1;
            var twistButton = new PlainButton { Content = twistWords, VerticalAlignment = align, HorizontalAlignment = HorizontalAlignment.Left };
            twistButton.Click += (_, _) => toggleTwist();
            twistButton.Help("How it differed from the usual question, if it did");
            Grid.SetColumn(twistButton, 3);
            grid.Children.Add(twistButton);
        }
        var close = new IconButton("xmark", "Remove the question", remove, size: 22, iconSize: 10) { VerticalAlignment = align };
        Grid.SetColumn(close, 4);
        grid.Children.Add(close);

        var column = new StackPanel { Spacing = 8 };
        column.Children.Add(grid);
        if (twisting)
        {
            var field = ShareUi.Field("How it differed from the usual question", row.Question.Variant ?? "", value => edit(d =>
            {
                if (d.Rounds.FirstOrDefault(r => r.Id == row.Round) is not { } r || row.Index >= r.Questions.Count) return;
                r.Questions[row.Index] = r.Questions[row.Index] with { Variant = value };
            }, false));
            field.Margin = new Thickness(74, 0, 0, 0);
            field.AttachedToVisualTree += (_, _) => field.Box.Focus();
            column.Children.Add(field);
        }
        face = new Border
        {
            Padding = new Thickness(10, 8, 6, 8),
            CornerRadius = new CornerRadius(9),
            Background = Palette.Panel,
            BorderThickness = new Thickness(1),
            Child = column,
        };
        dashes = ShareUi.Dashed(9, Palette.Line);
        var layers = new Grid { Background = Brushes.Transparent };
        layers.Children.Add(face);
        layers.Children.Add(dashes);
        Content = layers;
        Focusable = false;
        PointerEntered += (_, _) => { hovering = true; Paint(); };
        PointerExited += (_, _) => { hovering = false; Paint(); };
        Paint();
    }

    public bool DropTarget
    {
        get => dropTarget;
        set { dropTarget = value; Paint(); }
    }

    private void Paint()
    {
        var edge = dropTarget ? Palette.AccentRing : hovering ? Palette.Line2 : Palette.Line;
        var dashed = isNew && !dropTarget;
        face.BorderBrush = dashed ? null : edge;
        face.BorderThickness = new Thickness(dashed ? 0 : dropTarget ? 1.5 : 1);
        dashes.IsVisible = dashed;
        dashes.Stroke = edge;
    }

    private static Control RoundTag(ShareFlow.Row row, ShareDraft.DraftRound? round, ShareDraft draft, Action<Action<ShareDraft>, bool> edit)
    {
        var stage = round?.RoundStage ?? "loop";
        var words = Ui.Text($"Round {row.RoundNumber}", 11, Palette.Label2, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 7.5, Palette.Label2);
        chevron.FontWeight = FontWeight.Bold;
        chevron.Opacity = 0.45;
        var face = new Border
        {
            Height = 22,
            Padding = new Thickness(7, 0, 7, 0),
            CornerRadius = new CornerRadius(5),
            Background = Palette.Fill,
            Child = Ui.Row(4, words, chevron),
        };
        var items = RoundWords.Stages.Select(s => new DropdownItem(s.Id, s.Name)).ToList();
        var menu = new Dropdown($"Round {row.RoundNumber} stage", items, stage, picked =>
        {
            if (picked is string id) edit(d => ShareFlow.SetStage(id, row.Round, d), true);
        }, listWidth: 200, filterable: false, face: face, chrome: false);
        menu.Help($"Round {row.RoundNumber} · {RoundWords.TitleOfStage(stage)}. Click to change the stage.");
        return menu;
    }

    private static Control? Category(CatalogEntry? entry, ShareFlow.Row row, ShareDraft.DraftRound? round, Action<Action<ShareDraft>, bool> edit)
    {
        if (entry is not null) return ShareFlow.CategoryName(entry.Category) is { } name ? new Tag(name, OpenGrind.App.Tag.ToneKind.Accent) : null;
        var current = round?.RoundCategory ?? "dsa";
        var words = Ui.Text(ShareFlow.CategoryName(current) ?? "Other", 10.5, Palette.AccentText, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 7, Palette.AccentText);
        chevron.FontWeight = FontWeight.Bold;
        var face = new Border
        {
            Height = 18,
            Padding = new Thickness(6, 0, 6, 0),
            CornerRadius = new CornerRadius(4),
            Background = Palette.AccentTint,
            Child = Ui.Row(3, words, chevron),
        };
        var items = RoundWords.Categories.Select(c => new DropdownItem(c.Id, ShareFlow.CategoryName(c.Id) ?? c.Name)).ToList();
        var menu = new Dropdown($"New question category {row.RoundNumber}", items, current, picked =>
        {
            if (picked is not string category) return;
            edit(d =>
            {
                if (d.Rounds.FirstOrDefault(r => r.Id == row.Round) is not { } r) return;
                var stage = r.RoundStage;
                r.Stage = stage;
                r.Category = category;
            }, true);
        }, listWidth: 180, filterable: false, face: face, chrome: false);
        menu.Help("Which kind of question it was");
        return menu;
    }
}
