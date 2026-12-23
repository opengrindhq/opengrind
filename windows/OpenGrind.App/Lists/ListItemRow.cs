using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A question in a list: whether you've done it, its name, what it is about, who asks it and how hard it is. The whole row opens it. In a
/// list of yours a cross at its end takes it out.
public sealed partial class ListItemRow : Grid
{
    public const double RowHeight = 44, Inset = 12;
    private readonly AppModel app;
    private readonly string id;
    private readonly string? domain;
    private readonly RowButton button;
    private readonly Border face = new() { CornerRadius = new CornerRadius(10) };
    private readonly FrameworkElement rule = Hairline.Make();
    private readonly ContentPresenter glyph = new() { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly ContentPresenter mark = new() { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly TextBlock title;
    private readonly PlainButton? cross;
    private bool hovering;
    private (QuestionStatus Status, RoomState? State, bool Done)? shown;

    /// `open` is told whether a click on the open card's row closes it. `remove` is for a list of yours.
    public ListItemRow(AppModel app, CatalogEntry entry, string topic, ListPageLayout layout, bool isFirst, bool isStretch, Action<bool> open, Action? remove)
    {
        this.app = app;
        id = entry.Id;
        domain = entry.Domain;
        Height = RowHeight;
        title = Ui.Text(entry.Title, 14.5, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.17, 14.5);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        var titles = new AdjacentRow { Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        titles.Children.Add(title);
        // Core is what most questions are; only a Stretch one is marked.
        if (isStretch) titles.Children.Add(TierTag.Make(CatalogLists.Tier.Stretch));
        if (entry.OffersAI) titles.Children.Add(new WithAIMark(compact: true));
        if (!entry.IsPlayable && QuestionStatusTag.Make(entry.Status) is { } tag) titles.Children.Add(tag);

        var line = new Grid { ColumnSpacing = 14, Padding = new Thickness(Inset, 0, Inset, 0) };
        void Add(FrameworkElement view, GridLength width)
        {
            SetColumn(view, line.ColumnDefinitions.Count);
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
            line.Children.Add(view);
        }
        TextBlock Quiet(string text)
        {
            var words = Ui.Text(text, 13, Palette.Label2);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            return words;
        }
        Add(glyph, new GridLength(20));
        Add(titles, new GridLength(1, GridUnitType.Star));
        if (layout.TopicWidth > 0) Add(Quiet(topic), new GridLength(layout.TopicWidth));
        var names = app.TopCompanies(id) ?? "";
        if (layout.CompanyWidth > 0) Add(Quiet(ExploreLayout.WholeNames(names, layout.CompanyWidth, t => DropdownMetrics.TextWidth(t, 13))), new GridLength(layout.CompanyWidth));
        Add(mark, new GridLength(70));
        if (remove is not null) line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });

        rule.VerticalAlignment = VerticalAlignment.Top;
        rule.Margin = new Thickness(46, 0, Inset, 0);
        rule.IsHitTestVisible = false;
        rule.Visibility = isFirst ? Visibility.Collapsed : Visibility.Visible;
        face.Child = line;
        button = new RowButton { Content = face };
        button.Click += (_, _) => RowClick.OnFirst(() => open(true));
        if (QuestionContextMenu.Make(app, id, () => open(false), beforeSession: () => open(false), remove) is { } menu) button.ContextFlyout = menu;
        Children.Add(button);
        Children.Add(rule);
        if (remove is not null)
        {
            var hole = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(7), Background = Sheet.Clear, Child = Ui.Image("xmark", 11, Palette.Label2) };
            cross = new PlainButton
            {
                Content = hole, Width = 26, Height = 26, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 5, 0), Opacity = 0,
            };
            cross.Click += (_, _) => RowClick.OnFirst(remove);
            cross.Help("Take it out of this list");
            AutomationProperties.SetName(cross, $"Take {entry.Title} out of this list");
            Hover.Track(cross, (over, _) => hole.Background = over ? Palette.Fill : Sheet.Clear);
            cross.GotFocus += (_, _) => Paint();
            cross.LostFocus += (_, _) => Paint();
            Children.Add(cross);
        }
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        WhileShown.Attach(this, app, (_, e) => { if (e.PropertyName == nameof(AppModel.OpenCardID)) Paint(); });
        name = string.Join(", ", new[] { entry.Title, isStretch ? "Stretch" : "", topic, names.Length == 0 ? "" : $"asked at {names}" }.Where(t => t.Length > 0));
        level = entry.Difficulty;
        ShowStatus();
        Paint();
    }

    private readonly string name;
    private readonly Core.Difficulty level;

    /// What the keyboard and a card's panel know the row by.
    public Control Button => button;

    public void ShowStatus()
    {
        var done = app.IsDone(id);
        var status = app.Status(id);
        if (done && !status.IsSolved) status = QuestionStatus.Solved;
        var state = app.RoomStateOf(id, domain);
        if (shown == (status, state, done)) return;
        shown = (status, state, done);
        glyph.Content = new QuestionGlyph(app, id, domain, status, reported: false, size: 18);
        mark.Content = state is not null ? new RoomStateLabel(state) : new DifficultyPill(level);
        title.Foreground = done ? Palette.Label3 : Palette.Label;
        title.FontWeight = Typefaces.Weight(done ? FontWeights.Medium : FontWeights.SemiBold);
        AutomationProperties.SetName(button, $"{name}, {state?.Title ?? level.ToString()}, {(done ? "Done" : status.Title)}");
    }

    private void Paint()
    {
        var isOpen = app.OpenCardID == id;
        face.Background = isOpen ? Palette.AccentTint : hovering ? Palette.Raised : null;
        rule.Opacity = isOpen || hovering ? 0 : 1;
        if (cross is not null) cross.Opacity = hovering || cross.FocusState == FocusState.Keyboard ? 1 : 0;
    }

    private sealed partial class RowButton : PlainButton;
}
