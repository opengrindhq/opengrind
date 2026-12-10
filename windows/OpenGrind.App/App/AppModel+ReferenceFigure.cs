// Ported in full. The question's page comes from the catalog, as `LoadDossier` reads it here (the Mac also reads a `--catalog-dir` folder).
namespace OpenGrind.App;

public sealed partial class AppModel
{
    /// The reference design of a Design or Build interview's question, as the figure its chapter draws (an SVG), for the report's
    /// "Yours | Reference" toggle. Null when the question has none: the page then shows no toggle, never a guess. A tour's sample question has
    /// its own invented figure.
    public async Task<string?> ReferenceFigure(ReportDocument document)
    {
        if (document.IsLearn || global::OpenGrind.App.ReferenceFigure.BoardFigureID(document.Format) is null) return null;
        var id = document.Problem.Id;
        var format = document.Format;
        if (id.StartsWith(ReportLookTour.SamplePrefix, StringComparison.Ordinal)) return ReportLookTour.SampleReferenceFigure(format);
        await PagesReady();
        var repo = Repo;
        return await Task.Run(() => repo?.Page(id) is { } page ? global::OpenGrind.App.ReferenceFigure.Svg(page, format) : null);
    }
}
