using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Build question's Solutions tab, once it has a chapter: the card that lists the chapter's steps, in the format picked in the page's
/// header, and opens it across the whole window, read a step at a time as the room reads it.
public sealed partial class BuildSolutionsTab : UserControl
{
    public BuildSolutionsTab(AppModel app, CatalogEntry entry, CatalogQuestion question, BuildChapter chapter, SolutionPlace place, bool revealed, Action reveal)
    {
        if (QuestionTabRequest.Shared.RevealsSolutions && !revealed) reveal();
        var solution = new PageSolution(entry.Title, "Build", new PageSolution.Kind.Build(entry, question, chapter), place)
        {
            Practice = QuestionSolutionsTab.Practice(app, entry),
        };
        var language = app.Defaults.SolutionLanguage;
        if (solution.Book(app, language, language, new SolutionPageCache()) is { } book)
        {
            Content = new SolutionCard("Build", book.ThinksFirst ? SystemDesignStoryPage.CardSteps(book.Steps) : book.Steps, place, () =>
            {
                if (!revealed) reveal();
                app.FullSolution = solution;
            });
        }
        else
        {
            Content = NoSolutionYet.Make();
        }
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
    }
}

/// A Codebase question's Solutions tab: the card, as Build's is. The chapter is held back with the room's answers, so it is loaded only once
/// Read is pressed, and then opened. The page keeps what was loaded (`load`), since it draws the tab again on each change, where the Mac's
/// view keeps it in its own state.
public sealed partial class CodebaseSolutionsTab : UserControl
{
    private readonly AppModel app;
    private readonly CatalogEntry entry;
    private readonly SolutionPlace place;
    private readonly bool revealed;
    private readonly Action reveal;
    private readonly Func<Task<CodebaseHeldBack>> load;
    private bool loading;

    public CodebaseSolutionsTab(AppModel app, CatalogEntry entry, SolutionPlace place, bool revealed, Action reveal, Func<Task<CodebaseHeldBack>> load)
    {
        this.app = app;
        this.entry = entry;
        this.place = place;
        this.revealed = revealed;
        this.reveal = reveal;
        this.load = load;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        IsTabStop = false;
        if (QuestionTabRequest.Shared.RevealsSolutions && !revealed) reveal();
        Show(null);
    }

    private void Show(string? failure)
    {
        var card = new SolutionCard("Codebase", [], place, () => _ = Open(), isOpening: loading);
        if (failure is null)
        {
            Content = card;
            return;
        }
        var note = new EmptyNote("exclamationmark.triangle", "The solution couldn't be loaded", failure) { VerticalAlignment = VerticalAlignment.Top };
        var column = new Grid();
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        column.Children.Add(card);
        Grid.SetRow(note, 1);
        column.Children.Add(note);
        Content = column;
    }

    private async Task Open()
    {
        if (loading) return;
        loading = true;
        Show(null);
        try
        {
            var heldBack = await load();
            loading = false;
            Show(null);
            app.FullSolution = new PageSolution(entry.Title, "Codebase", new PageSolution.Kind.Codebase(entry, heldBack), place)
            {
                Practice = QuestionSolutionsTab.Practice(app, entry),
            };
            if (!revealed) reveal();
        }
        catch (Exception error)
        {
            loading = false;
            Show(error.Message);
        }
    }
}
