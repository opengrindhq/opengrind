using OpenGrind.Session;

namespace OpenGrind.App;

/// A project room's Markdown files read as formatted text in the editor's place (`MarkdownPreviews` keeps which). The text is rendered here,
/// by the statement page's renderer, and handed to the editor page, which shows it while the file is on screen.
public sealed partial class PracticeModel
{
    /// The project as it opened: its Markdown files as reading text. Called whenever the page is given the project afresh.
    public void StartMarkdownPreviews()
    {
        if (ProjectFiles is not { } files) return;
        MarkdownPreviews = new MarkdownPreviews(files.Project.Files.Keys);
        foreach (var path in MarkdownPreviews.Shown.Order(StringComparer.Ordinal))
            Editor.SetPreview(path, MarkdownHTML.Render(files.Project.Files.GetValueOrDefault(path) ?? ""));
        Changed(nameof(MarkdownPreviews));
    }

    /// Whether the tab row offers the switch: a Markdown file on screen, not covered by the tests view.
    public bool OffersMarkdownPreview =>
        ProjectFiles is { } files && Codebase?.ShowsTests != true && MarkdownPreviews.IsMarkdown(files.ActiveFile);

    /// The file on screen reads as formatted text.
    public bool ShowsMarkdownPreview => ProjectFiles is { } files && MarkdownPreviews.IsShown(files.ActiveFile);

    /// The tab row's Preview / Source switch, for the file on screen. Reading text is rendered from the file as the page has it now, so what
    /// was typed in the source shows.
    public void ToggleMarkdownPreview()
    {
        if (!OffersMarkdownPreview || ProjectFiles?.ActiveFile is not { } path) return;
        if (MarkdownPreviews.Toggle(path))
        {
            Changed(nameof(MarkdownPreviews));
            _ = RenderMarkdownPreview(path);
        }
        else
        {
            Changed(nameof(MarkdownPreviews));
            Editor.SetPreview(path, null);
            Editor.Focus();
        }
    }

    private async Task RenderMarkdownPreview(string path)
    {
        if (Codebase is not null) await SyncCodebaseFromPage(); else await SyncFilesFromPage();
        if (!MarkdownPreviews.IsShown(path) || ProjectFiles?.Project.Files.GetValueOrDefault(path) is not { } text) return;
        Editor.SetPreview(path, MarkdownHTML.Render(text));
    }

    /// The file's text changed from the app's side (Revert): its reading text, if it shows as that, is rendered again.
    public void RenderMarkdownPreviewNow(string path)
    {
        if (!MarkdownPreviews.IsShown(path) || ProjectFiles?.Project.Files.GetValueOrDefault(path) is not { } text) return;
        Editor.SetPreview(path, MarkdownHTML.Render(text));
    }

    /// A line in the file is about to be shown or selected: its source. The page does the same on its side.
    public void ShowMarkdownSource(string path)
    {
        if (MarkdownPreviews.ShowSource(path)) Changed(nameof(MarkdownPreviews));
    }
}
