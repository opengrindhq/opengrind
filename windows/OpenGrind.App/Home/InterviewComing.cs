using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// An interview coming up: find the company, and its page has the rounds and makes the goal. Or a goal with no company.
public sealed partial class InterviewComing : UserControl
{
    private readonly AppModel app;
    private readonly PromptedField prompt = new("Find a company", "Find a company", well: false);
    private readonly FieldChrome field;
    private readonly ChipFlow chips = new(6) { Margin = new Thickness(0, 11, 0, 0) };
    private readonly PlainButton without;
    private CardPopover? card;
    private List<CompanyBrowse.Entry> found = [];
    private readonly List<CompanyLine> lines = [];
    /// The name Enter opens.
    private int lit;

    public InterviewComing(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        var title = Ui.Text("Interview coming up?", 15, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.22, 15);
        AutomationProperties.SetHeadingLevel(title, AutomationHeadingLevel.Level2);
        var line = Ui.Text("See any company's rounds and set a goal.", 13, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        title.LineHeight = 20;
        line.LineHeight = 19;
        line.Margin = new Thickness(0, 3, 0, 0);

        var inner = new Grid { ColumnSpacing = 8 };
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(prompt, 1);
        inner.Children.Add(Ui.Image("magnifyingglass", 12, Palette.Label3));
        inner.Children.Add(prompt);
        field = new FieldChrome(inner, height: 34, onPage: true) { Margin = new Thickness(0, 14, 0, 0) };
        prompt.Box.TextChanged += (_, _) => Find();
        // The field itself takes the arrow keys on their way up.
        prompt.Box.PreviewKeyDown += (_, e) =>
        {
            if (card is not { IsOpen: true } || found.Count == 0) return;
            switch (e.Key)
            {
                case VirtualKey.Down: Light(lit + 1); break;
                case VirtualKey.Up: Light(lit - 1); break;
                case VirtualKey.Enter: Open(found[lit]); break;
                default: return;
            }
            e.Handled = true;
        };

        without = new TextLink("Set a goal without a company", () => app.ListSheet = new ListSheet.SetGoal(), 12.5) { Margin = new Thickness(0, 14, 0, 0) };
        Content = new Border
        {
            Padding = new Thickness(15, 17, 15, 15), CornerRadius = new CornerRadius(14), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = Ui.Column(0, title, line, field, chips, without),
        };
        WhileShown.Attach(this, app, (_, e) =>
        {
            if (e.PropertyName == nameof(AppModel.CatalogRevision)) ShowChips();
            if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Progress)) without.IsEnabled = !app.ProgressIsReadOnly;
        });
        // The first screen covers the page while a new install's companies come ready.
        Loaded += (_, _) => { if (chips.Children.Count == 0) ShowChips(); without.IsEnabled = !app.ProgressIsReadOnly; };
        HomeTourRequest.Shared.Follow(this, box =>
        {
            var asked = (box as HomeTourRequest.BoxType.Company)?.Text ?? "";
            if (prompt.Box.Text != asked) prompt.Box.Text = asked;
            if (asked.Length > 0) prompt.Box.Focus(FocusState.Programmatic);
        });
        without.IsEnabled = !app.ProgressIsReadOnly;
        ShowChips();
    }

    private void ShowChips()
    {
        chips.Children.Clear();
        foreach (var company in CompanyShortcuts.Of(app)) chips.Children.Add(new CompanyChip(company.Name, () => app.OpenCompany(company.Id)));
        chips.Visibility = chips.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Find()
    {
        var typed = prompt.Box.Text.Trim();
        if (typed.Length == 0) { card?.Close(); return; }
        found = [.. (app.CompanyMatches(typed) ?? []).Take(5)];
        lines.Clear();
        var column = new StackPanel { Padding = new Thickness(6) };
        if (found.Count == 0)
        {
            var none = Ui.Text("No company by that name", 13, Palette.Label2);
            none.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(new Border { Height = 38, Padding = new Thickness(9, 0, 9, 0), Child = none });
        }
        for (var i = 0; i < found.Count; i++)
        {
            var (at, company) = (i, found[i]);
            var line = new CompanyLine(company.Name, () => Light(at), () => Open(company));
            lines.Add(line);
            column.Children.Add(line);
        }
        Light(0);
        if (card is { IsOpen: true }) card.Body = column;
        else card = CardPopover.Open(field, column, gap: 8, matchesWidth: true, takesKeyboard: false);
    }

    private void Light(int index)
    {
        lit = Math.Clamp(index, 0, Math.Max(0, found.Count - 1));
        for (var i = 0; i < lines.Count; i++) lines[i].IsLit = i == lit;
    }

    private void Open(CompanyBrowse.Entry company)
    {
        prompt.Box.Text = "";
        card?.Close();
        app.OpenCompany(company.Id);
    }
}

/// The companies a chip opens: the four most people ask about, that the catalog has.
public static class CompanyShortcuts
{
    public static readonly string[] Ids = ["amazon", "google", "microsoft", "meta"];

    public static List<CompanyBrowse.Entry> Of(AppModel app)
    {
        var known = app.Companies(CompanyBrowse.Order.MostAsked);
        return [.. Ids.Select(id => known.FirstOrDefault(c => c.Id == id)).OfType<CompanyBrowse.Entry>()];
    }
}

internal sealed partial class CompanyChip : PlainButton
{
    public CompanyChip(string name, Action action)
    {
        var words = Ui.Text(name, 12.5, Palette.Label, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 28, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(14), Background = Palette.Panel, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = words,
        };
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, name);
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Raised2 : Palette.Panel;
            face.BorderBrush = hovering ? Palette.AccentRing : Palette.Line2;
        });
    }
}

internal sealed partial class CompanyLine : PlainButton
{
    private readonly Border face;

    public CompanyLine(string name, Action enter, Action action)
    {
        var words = Ui.Text(name, 13.5, Palette.Label, FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(words, 1);
        row.Children.Add(new CompanyTile(name, 24));
        row.Children.Add(words);
        face = new Border { Height = 38, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(8), Child = row };
        Content = face;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, name);
        Hover.Track(this, (hovering, _) => { if (hovering) enter(); });
    }

    public bool IsLit
    {
        set
        {
            face.Background = value ? Palette.Fill : null;
            AutomationProperties.SetItemStatus(this, value ? "Selected" : "");
        }
    }
}
