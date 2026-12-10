using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The companies read for one question.
public sealed record AskedAtRead(string Question, List<CatalogRepository.CompanyFact> Companies);

/// Which companies asked a story or a card, which have no Asked at tab.
public sealed class AskedAtSection : UserControl
{
    public enum Place { Side, Card }

    private readonly AppModel app;
    private readonly string id;
    private readonly AskedAtRead? read;
    private readonly Place place;
    private string? showsAllOf;

    public AskedAtSection(AppModel app, string id, AskedAtRead? read, Place place = Place.Side)
    {
        this.app = app;
        this.id = id;
        this.read = read;
        this.place = place;
        Focusable = false;
        Build();
    }

    private void Build()
    {
        var companies = read?.Question == id ? read.Companies : [];
        if (companies.Count == 0)
        {
            Content = null;
            return;
        }
        var shortList = companies.Take(ShortList.Count(companies.Count, QuestionListOrder.ShortCount)).ToList();
        var rows = new StackPanel();
        foreach (var company in showsAllOf == id ? companies : shortList) rows.Children.Add(Row(company));
        if (shortList.Count < companies.Count)
        {
            var more = new PlainButton
            {
                Content = Ui.Text(showsAllOf == id ? "Show fewer" : $"Show all {companies.Count}", 12, Palette.AccentText, FontWeight.Medium),
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 5, 0, 0),
            };
            more.Click += (_, _) =>
            {
                showsAllOf = showsAllOf == id ? null : id;
                Build();
            };
            rows.Children.Add(more);
        }
        Content = Ui.Column(8, Heading(), rows);
    }

    private Control Heading()
    {
        if (place == Place.Side) return new SectionLabel("Asked at");
        var text = Ui.Text("ASKED AT", 10, Palette.Label3, FontWeight.Medium, mono: true);
        text.LetterSpacing = Font.Tracking(0.8, 10);
        return text;
    }

    private SideLink Row(CatalogRepository.CompanyFact company)
    {
        var name = Ui.Text(company.Name, place == Place.Card ? 13.5 : 12.5, Palette.Label);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.Help(company.Name);
        return new SideLink(() => app.OpenCompany(company.Id), name);
    }
}
