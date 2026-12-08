using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Step 1: one answer a line, mostly by tapping. The company, when, the role and level on the company's own ladder, which parts of the process
/// there were, and how it went.
internal sealed partial class ShareInterviewStep : UserControl, IShareStepView
{
    private readonly AppModel app;
    private readonly Func<ShareDraft> draft;
    private readonly Action<Action<ShareDraft>, bool> edit;

    public ShareInterviewStep(AppModel app, Func<ShareDraft> draft, Action<Action<ShareDraft>, bool> edit)
    {
        this.app = app;
        this.draft = draft;
        this.edit = edit;
        IsTabStop = false;
        Redraw();
    }

    private ShareDraft Draft => draft();

    public void Redraw()
    {
        var column = new StackPanel { Spacing = 22 };
        column.Children.Add(Group("Company", false, Company()));
        column.Children.Add(Group("When", false, When()));
        if (Draft.Company.Length > 0)
            column.Children.Add(Group(Ladder.Count == 0 ? "Role and level" : $"Role and level at {app.CompanyName(Draft.Company)}", true, RoleAndLevel()));
        column.Children.Add(Group("Which parts you did", false, Parts()));
        column.Children.Add(Group("How did it go?", true, Outcome()));
        Content = column;
    }

    private static FrameworkElement Group(string label, bool optional, FrameworkElement content) => Ui.Column(9, new ShareLabel(label, optional), content);

    // Company

    private FrameworkElement Company()
    {
        var name = Draft.Company.Length == 0 ? null : app.CompanyName(Draft.Company);
        var face = new Grid { ColumnSpacing = 9, Width = 340, Height = 36, Padding = new Thickness(10, 0, 10, 0) };
        face.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        face.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        face.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        TextBlock words;
        if (name is not null)
        {
            face.Children.Add(new CompanyTile(name, 22) { VerticalAlignment = VerticalAlignment.Center });
            words = Ui.Text(name, 13, Palette.Label, FontWeights.Medium);
            var change = Ui.Text("Change", 12, Palette.AccentText, FontWeights.Medium);
            change.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(change, 2);
            face.Children.Add(change);
        }
        else
        {
            var glass = Ui.Image("magnifyingglass", 11.5, Palette.Label3);
            glass.FontWeight = FontWeights.Medium;
            face.Children.Add(glass);
            words = Ui.Text("Choose a company", 13, Palette.Prompt);
        }
        words.VerticalAlignment = VerticalAlignment.Center;
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        Grid.SetColumn(words, 1);
        face.Children.Add(words);
        var well = new Border
        {
            CornerRadius = new CornerRadius(8), Background = Palette.Sunken, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = face,
        };
        var directory = app.CompanyDirectory;
        var items = directory.Count == 0
            ? new List<DropdownItem> { new("", "No companies yet", IsNote: true) }
            : directory.Select(c => new DropdownItem(c.Id, c.Name)).ToList();
        return new Dropdown("Share company", items, Draft.Company.Length == 0 ? null : Draft.Company, id => Choose(id as string ?? ""), listWidth: 280,
            filterable: true, searchesNames: true, face: well, chrome: false) { HorizontalAlignment = HorizontalAlignment.Left };
    }

    /// Another company has another ladder: words picked from the old one go, words typed stay.
    private void Choose(string id)
    {
        if (id.Length == 0 || id == Draft.Company) return;
        edit(d => { d.Company = id; d.LeaveLadder(); }, true);
    }

    // When

    private FrameworkElement When()
    {
        var chosen = ShareFlow.WhenOf(Draft.Date);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var option in ShareFlow.Whens)
        {
            row.Children.Add(new ShareChip(option.Title(), chosen == option, () =>
            {
                if (chosen == option) return;
                edit(d =>
                {
                    d.Date = ShareFlow.DateFor(option);
                    if (d.Precision == "day") d.Precision = "month";
                }, true);
            }));
        }
        if (chosen == ShareFlow.When.Earlier)
        {
            var picker = MonthAndYear();
            picker.Margin = new Thickness(6, 0, 0, 0);
            row.Children.Add(picker);
        }
        return row;
    }

    private FrameworkElement MonthAndYear()
    {
        var date = Draft.Date.UtcDateTime;
        var year = date.Year;
        var months = CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12).ToList();
        // Earlier is two months back or more: this month and last month have their own chips.
        var latest = ShareFlow.DateFor(ShareFlow.When.Earlier).UtcDateTime;
        var monthItems = months.Select((name, index) => new DropdownItem(index + 1, name, IsEnabled: year < latest.Year || index + 1 <= latest.Month)).ToList();
        var yearItems = Enumerable.Range(0, 4).Select(back => latest.Year - back).Select(y => new DropdownItem(y, y.ToString(CultureInfo.InvariantCulture))).ToList();
        var month = date.Month;
        return Ui.Row(6,
            new Dropdown("Share month", monthItems, month, picked => SetMonth(year, (int)picked!), listWidth: 150, filterable: false),
            new Dropdown("Share year", yearItems, year, picked => SetMonth((int)picked!, month), listWidth: 90, filterable: false));
    }

    private void SetMonth(int year, int month)
    {
        var picked = new DateTimeOffset(year, month, 1, 0, 0, 0, TimeSpan.Zero);
        var latest = ShareFlow.DateFor(ShareFlow.When.Earlier);
        edit(d =>
        {
            d.Date = picked < latest ? picked : latest;
            d.Precision = "month";
        }, true);
    }

    // Role and level

    private List<(CatalogRepository.Family Family, List<CatalogRepository.Rung> Rungs)> Ladder =>
        Draft.Company.Length == 0 ? [] : app.Repo?.Ladder(Draft.Company) ?? [];

    private FrameworkElement RoleAndLevel()
    {
        var families = Ladder;
        var d = Draft;
        if (families.Count == 0)
        {
            // A company with no ladder: the words, typed.
            var role = ShareUi.Field("Software engineer", d.Role, text => edit(x => x.Role = text, false));
            role.Width = 200;
            var level = ShareUi.Field("SDE II, L4, Senior…", d.Level, text => edit(x => x.Level = text, false));
            level.Width = 160;
            return Ui.Row(10, role, level);
        }
        var current = families.FirstOrDefault(f => f.Family.Id == d.Family);
        if (current.Family is null) current = families[0];
        var column = new StackPanel { Spacing = 8 };
        if (families.Count > 1)
        {
            var roles = new WrappingRow(6);
            foreach (var entry in families)
            {
                var picked = entry;
                roles.Children.Add(new ShareChip(entry.Family.Name, entry.Family.Id == current.Family.Id && d.Family is not null, () => PickFamily(picked)));
            }
            column.Children.Add(roles);
        }
        var rungs = new WrappingRow(6);
        foreach (var rung in current.Rungs)
        {
            var picked = rung;
            rungs.Children.Add(new ShareChip(rung.Label, d.Band == rung.Band && d.Family == current.Family.Id, () => PickBand(picked, current)));
        }
        rungs.Children.Add(new ShareChip("Not sure", d.Family is not null && d.Band is null, () => NotSure(current)));
        column.Children.Add(rungs);
        return column;
    }

    private void PickFamily((CatalogRepository.Family Family, List<CatalogRepository.Rung> Rungs) entry) => edit(d =>
    {
        d.Family = entry.Family.Id;
        d.Role = entry.Family.Name;
        if (!entry.Rungs.Any(r => r.Band == d.Band))
        {
            d.Band = null;
            d.Level = "";
        }
    }, true);

    private void PickBand(CatalogRepository.Rung rung, (CatalogRepository.Family Family, List<CatalogRepository.Rung> Rungs) entry) => edit(d =>
    {
        if (d.Band == rung.Band && d.Family == entry.Family.Id)
        {
            d.Band = null;
            d.Level = "";
            return;
        }
        d.Family = entry.Family.Id;
        d.Role = entry.Family.Name;
        d.Band = rung.Band;
        d.Level = rung.Label;
    }, true);

    private void NotSure((CatalogRepository.Family Family, List<CatalogRepository.Rung> Rungs) entry) => edit(d =>
    {
        d.Family = entry.Family.Id;
        d.Role = entry.Family.Name;
        d.Band = null;
        d.Level = "";
    }, true);

    // Parts and outcome

    private FrameworkElement Parts()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var part in ShareFlow.Parts)
        {
            var on = (Draft.Parts ?? []).Contains(part.Id);
            row.Children.Add(new ShareChip(part.Name, on, () => edit(d =>
            {
                var ticked = new List<string>(d.Parts ?? []);
                if (on) ticked.Remove(part.Id); else ticked.Add(part.Id);
                d.Parts = [.. ShareFlow.Parts.Select(p => p.Id).Where(ticked.Contains)];
                ShareFlow.ApplyStages(d);
            }, true), on ? "checkmark" : null));
        }
        return row;
    }

    private FrameworkElement Outcome()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var option in ShareFlow.Outcomes)
        {
            row.Children.Add(new ShareChip(option.Title, Draft.Outcome == option.Id, () => edit(d => d.Outcome = d.Outcome == option.Id ? null : option.Id, true)));
        }
        return row;
    }
}
