using OpenGrind.Data;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A question's solution as the page hands it to the window, without its pages (they are WinUI's reader's).
public sealed record PageSolution(string Title, SolutionPlace Place);

/// A list as the Lists screens show it. The app's own is beside the model (`AppModel+Grind.cs`), which isn't compiled here.
public sealed record ListView(CatalogLists.List List, bool IsMine)
{
    public string Id => List.Id;
    public string Name => List.Name;
    public CatalogLists.Kind Kind => IsMine ? CatalogLists.Kind.Mine : List.Kind;
    public List<CatalogLists.Item> Items => List.AllItems;
}

/// What `AppModel+Flags.cs` and `SolutionOpener.cs` need of the rest of the app model, for the App tests, which compile that file with OG_PURE but can't build the
/// model (it is WinUI's). The Mac's flag tests drive the demo app; these drive the real flag code against this and a stub server.
public sealed partial class AppModel : Observable
{
    public LaunchOptions Options { get; }
    internal UserStore? UserStore { get; }

    /// `root` holds user.db; the demo, as the Mac's tests run it: it stores and never sends unless `FlagSendingState.SendsInDemo`.
    public AppModel(string root)
    {
        Options = LaunchOptions.Parse(["--demo", "--data-root", root]);
        UserStore = OpenGrind.Data.UserStore.Open(new UserStoreConfig(root, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
        LoadQuestionFlags(UserStore);
    }

    private CommunityClient.Account? account;
    public CommunityClient.Account? Account
    {
        get => account;
        set => Set(ref account, value);
    }

    public bool HasNetwork { get; set; } = true;
    public Uri ApiBase { get; set; } = new("https://flag-stub.test");
    public HttpClient CommunitySession { get; set; } = new();
    public CommunityClient Community => new("", ApiBase, CommunitySession);

    public string? SignInReason { get; set; }
    public bool IsSignInPresented { get; set; }

    public void RequestSignIn(string? reason, CommunityClient.Login? start = null, bool again = false)
    {
        SignInReason = reason;
        IsSignInPresented = true;
    }

    public bool SignOut()
    {
        Account = null;
        return true;
    }

    /// The solution across the window, and the page's memo.
    public PageSolution? FullSolution { get; set; }
    /// Whether the search box or a sheet is over the page.
    public bool IsPageCovered { get; set; }
    /// What the start strip follows, by name only (`StartTile.MayHaveChanged`).
    public bool CanStartSomethingNew => true;
    public string? PracticeOpening => null;
    private readonly Dictionary<string, string> memo = [];
    public string? Memo(string key) => memo.GetValueOrDefault(key);

    public void SetMemo(string key, string? value)
    {
        if (value is null) memo.Remove(key);
        else memo[key] = value;
    }

    public string? UserNotice { get; set; }
    public string? AppProblem { get; set; }
}
