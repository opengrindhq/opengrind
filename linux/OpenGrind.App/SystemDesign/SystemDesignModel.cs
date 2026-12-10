using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// System Design's listing as the build publishes it: what its question page and practice room read.
/// Expanded in Milestone 3 with `SystemDesignPractice` and `BoardController`.
public sealed class SystemDesignModel : Observable
{
    private SystemDesignIndex? index;
    public SystemDesignIndex? Index
    {
        get => index;
        private set => Set(ref index, value);
    }

    public int Total => Index?.Questions.Count ?? 0;

    public async Task Load(CatalogRepository? repo)
    {
        Index = repo is null ? null : await Task.Run(repo.ReadSystemDesignIndex);
    }

    public SystemDesignListing? Listing(string id) => Index?.Questions.FirstOrDefault(q => q.Id == id);
    public string TrackName(string id) => Index?.TrackName(id) ?? id;
    public string ShownTrackName(string id) => CatalogRepository.ShownTrackName(id, TrackName(id));
    public string CategoryName(SystemDesignListing q) => Index?.CategoryName(q.Track, q.Category) ?? q.Category;
}
