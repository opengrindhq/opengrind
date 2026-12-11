using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

public abstract record CatalogSyncState
{
    public sealed record Idle : CatalogSyncState;
    public sealed record Syncing : CatalogSyncState;
    public sealed record UpToDate(DateTimeOffset At) : CatalogSyncState;
    public sealed record Offline : CatalogSyncState;
    public sealed record Failed(string Why) : CatalogSyncState;

    public static (CatalogSyncState State, bool Reached) After(SyncOutcome outcome, DateTimeOffset now) => outcome switch
    {
        SyncOutcome.Offline => (new Offline(), false),
        SyncOutcome.Unusable => (new Failed("The update couldn't be verified"), true),
        SyncOutcome.UpToDate or SyncOutcome.Updated or SyncOutcome.Rebuilt => (new UpToDate(now), true),
        SyncOutcome.RetryLater r => (new Failed(r.Reason), true),
        SyncOutcome.ApplyFailed a => (new Failed(a.Reason), true),
        _ => (new Failed("Unknown"), true),
    };

    public static bool IsDue(CatalogSyncState state, DateTimeOffset? lastAttempt, DateTimeOffset now) => state switch
    {
        UpToDate u => now - u.At >= TimeSpan.FromHours(1),
        Offline or Failed => lastAttempt is null || now - lastAttempt.Value >= TimeSpan.FromMinutes(10),
        _ => false,
    };

    public string FooterText(bool checks) => this switch
    {
        Idle => checks ? "Checking…" : "This PC's copy",
        Syncing => "Checking…",
        UpToDate => "Up to date",
        Offline => "Offline copy",
        _ => "Couldn't update",
    };

    public string FooterHelp(bool checks) => this switch
    {
        Idle when !checks => "Questions and counts come from the copy on this PC. This launch doesn't check for updates.",
        Idle or Syncing => "Checking for new questions and counts.",
        UpToDate u => $"Checked {u.At.ToLocalTime():d MMM, HH:mm}. Click to check again.",
        Offline => "Using the copy on this PC. You're offline. Click to try again.",
        Failed f => $"Using the copy on this PC. {Sentence(f.Why)} Click to try again.",
        _ => "",
    };

    public static string Sentence(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.Length == 0) return "";
        var capital = char.ToUpperInvariant(trimmed[0]) + trimmed[1..];
        return ".!?".Contains(capital[^1]) ? capital : capital + ".";
    }
}

public sealed record ListView(CatalogLists.List List, bool IsMine)
{
    public string Id => List.Id;
    public string Name => List.Name;
    public CatalogLists.Kind Kind => IsMine ? CatalogLists.Kind.Mine : List.Kind;
    public List<CatalogLists.Item> Items => List.AllItems;
}

public sealed partial class AppModel
{
    public bool HasMark(string id) => progress.Marks.ContainsKey(id);

    public List<(ListView List, string? Group)> Lists(string containing)
    {
        var found = new List<(ListView, string?)>();
        foreach (var view in AllLists)
        {
            if ((view.List.Groups ?? []).FirstOrDefault(g => g.AllItems.Any(i => i.Id == containing)) is { } group) found.Add((view, group.Name));
            else if (view.Items.Any(i => i.Id == containing)) found.Add((view, null));
        }
        return found;
    }

    public List<CatalogLists.List> MyLists => progress.MyLists;
    public string InterviewerName => "Sam";

    /// The start sheet: up while this is set, for one question or a random pick.
    private SetupModel? setup;
    public SetupModel? Setup
    {
        get => setup;
        private set
        {
            if (ReferenceEquals(setup, value)) return;
            if (setup is { } previous) _ = DiscardSetupAsync(previous);
            setup = value;
            Changed(nameof(Setup));
        }
    }

    private static async Task DiscardSetupAsync(SetupModel discarded)
    {
        try { await discarded.Discard(); }
        catch (Exception e) { Log.Error($"Setup discard failed: {e.Message}"); }
    }

    /// Learn, Practice and Interview wherever they are offered: opens the question's start sheet (or page for design/story/card).
    public void StartSession(string id, SessionKind kind)
    {
        if (!CanStartSomethingNew || Entry(id) is not { } entry || !entry.Supports(kind)) return;
        ShowStartSheet(entry, kind);
    }

    public void ShowStartSheet(CatalogEntry entry, SessionKind? kind, StartPrefill? prefill = null)
    {
        if (!CanStartSomethingNew) return;
        switch (PageRoute(entry.Id))
        {
            case Route.SystemDesignQuestion:
            case Route.Story:
                OpenQuestion(entry.Id);
                return;
        }
        Setup = new SetupModel(this, entry, false, kind: kind, prefill: prefill);
    }

    public void CloseStartSheet()
    {
        if (Setup is not { } sheet || sheet.Codebase?.IsStarting == true) return;
        Setup = null;
    }

    public void ReplaceSetup(SetupModel? model) => Setup = model;

    public void TogglePin(string company) => UpdateProgress(p =>
        p with { PinnedCompanies = p.PinnedCompanies.Contains(company) ? [.. p.PinnedCompanies.Where(c => c != company)] : [.. p.PinnedCompanies, company] });

    public async Task Tap(string question, string company, string month, string? round, string? level, string? location, string? variant)
    {
        _ = level; _ = location; _ = variant;
        if (OutboxQueue is not { } queue) throw new UserProgressError.SavingPaused();
        queue.Tap(question, company, month, round);
        UpdateProgress(p => p with { Taps = [.. p.Taps, new LocalProgress.Tap(question, company, month, round, DateTimeOffset.UtcNow)] });
        if (Account is null) RequestSignIn("to send what you were asked");
        await FlushOutbox();
    }

    public async Task SetHelpful(int experience, bool helpful)
    {
        if (OutboxQueue is not { } queue) return;
        try { queue.Vote(experience, helpful); }
        catch (Exception error) { AppProblem = $"Your vote couldn't be saved: {error.Message}"; return; }
        UpdateProgress(p => p with
        {
            HelpfulExperiences = helpful
                ? p.HelpfulExperiences.Contains(experience) ? p.HelpfulExperiences : [.. p.HelpfulExperiences, experience]
                : [.. p.HelpfulExperiences.Where(id => id != experience)],
        });
        if (Account is null) RequestSignIn("to mark posts helpful");
        await FlushOutbox();
    }

    public async Task Report(int experience, string reason)
    {
        if (OutboxQueue is not { } queue) return;
        try { queue.Flag(experience, reason); }
        catch (Exception error) { AppProblem = $"Your report couldn't be saved: {error.Message}"; return; }
        if (!progress.ReportedExperiences.Contains(experience)) UpdateProgress(p => p with { ReportedExperiences = [.. p.ReportedExperiences, experience] });
        if (Account is null) RequestSignIn("to report a post");
        await FlushOutbox();
    }

    public void ReopenAsDraft(Experience post)
    {
        UpdateProgress(p => p with { Draft = new ShareDraft(post, Account?.GithubName ?? "") });
        Show(Section.Share);
    }

    public void ToggleSaved(int post) => UpdateProgress(p =>
        p with { SavedExperiences = p.SavedExperiences.Contains(post) ? [.. p.SavedExperiences.Where(id => id != post)] : [.. p.SavedExperiences, post] });

    public bool IsMine(int experience) => progress.MyPosts.Any(p => p.Experience.Id == experience);
    public bool DeleteNeedsAccount(int id) => Account is null && id >= 0;

    public async Task DeletePost(int id)
    {
        if (OutboxQueue is null) return;
        RemovePost(id);
        await FlushOutbox();
    }

    private void RemovePost(int id)
    {
        var outbox = OutboxQueue?.Outbox;
        try
        {
            if (progress.MyPosts.FirstOrDefault(p => p.Experience.Id == id) is { ClientID: { } clientID } && id < 0) outbox?.Remove(clientID);
            else outbox?.Enqueue($"remove:{id}", "removePost", $"post-remove:{id}", $"{{\"id\":{id}}}");
        }
        catch (Exception error) { Log.Error($"Removing post {id}: {error.Message}"); }
        UpdateProgress(p => p with { MyPosts = [.. p.MyPosts.Where(m => m.Experience.Id != id)] });
        if (Path.Count > 0 && Path[^1] is Route.Experience open && open.Id == id) Back();
        Forget(new Route.Experience(id));
    }

    public string GithubClientID
    {
        get
        {
            var made = settings.Community.GithubClientID.Trim(' ', '\t');
            if (made.Length > 0) return made;
            if (Environment.GetEnvironmentVariable("OPENGRIND_GITHUB_CLIENT_ID") is { Length: > 0 } env) return env;
            return BundledGithubClientID;
        }
    }

    private static string BundledGithubClientID
    {
        get
        {
            try
            {
                using var stream = typeof(AppModel).Assembly.GetManifestResourceStream("formats/server.json");
                if (stream is null) return "";
                using var document = System.Text.Json.JsonDocument.Parse(stream);
                return document.RootElement.TryGetProperty("githubClientId", out var id) ? id.GetString() ?? "" : "";
            }
            catch { return ""; }
        }
    }

    public Uri ApiBase
    {
        get
        {
            if (settings.Community.ApiOverride is { } made) return made;
            if (SyncClient?.CurrentPointer()?.Payload.ApiBase is { } text && Uri.TryCreate(text, UriKind.Absolute, out var url)) return url;
            return ServerFile.DefaultBaseURL;
        }
    }

    public CommunityClient Community => new(GithubClientID, ApiBase, CommunitySession);

    public void RequestSignIn(string? reason, CommunityClient.Login? start = null, bool again = false)
    {
        SignInReason = reason;
        SignInAutoStart = start;
        SignInAgain = again;
        IsSignInPresented = true;
    }

    public void SignedIn(CommunityClient.Account account)
    {
        Account = account;
        try { AccountStore.Save(account); } catch (Exception e) { Log.Error($"Keyring: {e.Message}"); }
        if (progress.Draft is { ShownName.Length: 0 } draft && account.GithubName is { } name)
            UpdateProgress(p => p with { Draft = ShareDraftCopy(draft, name) });
    }

    private static ShareDraft ShareDraftCopy(ShareDraft draft, string name)
    {
        var copy = draft.Copy();
        copy.ShownName = name;
        return copy;
    }

    public void FinishSignIn(CommunityClient.Account account, bool sameAccount = false)
    {
        var carries = sameAccount && Account is not null;
        SignedIn(account);
        if (!carries)
        {
            Plan = null;
            NotePlanFailure(null);
            planCache.Delete();
        }
        _ = RefreshPlan();
        SendFlags();
        try { OutboxQueue?.Outbox.ReleaseAll(OutboxSender.Kinds); } catch (Exception e) { Log.Error($"Outbox: {e.Message}"); }
        _ = FlushOutbox();
    }

    public bool SignOut()
    {
        if (!CanSwitchAccount) return false;
        Account = null;
        AccountStore.Delete();
        Plan = null;
        NotePlanFailure(null);
        planCache.Delete();
        keySheetAfterPlanSheet = false;
        PlanSheet = null;
        PlanBuy = null;
        IsAccountPopoverPresented = false;
        return true;
    }

    public async Task RefreshAccount()
    {
        if (Account is not { } current) return;
        var previous = LastAccountCheck;
        LastAccountCheck = DateTimeOffset.Now;
        try
        {
            var state = await Community.Me(current.Session);
            var updated = current with { CanPost = state.CanPost, WaitReason = state.Reason, Since = state.Since };
            if (state.Logins is { Count: > 0 } logins) updated.Logins = [.. logins];
            if (!updated.Equals(current)) SignedIn(updated);
            NoteShare(ShareNoticeRules.FromStatusChanges(progress.MyPosts, state.Posts ?? []));
            var posts = new List<LocalProgress.MyPost>(progress.MyPosts);
            var changed = false;
            foreach (var post in state.Posts ?? [])
            {
                var i = posts.FindIndex(m => m.Experience.Id == post.Id);
                if (i < 0 || (posts[i].Status == post.Status && posts[i].Reason == post.Reason)) continue;
                posts[i] = posts[i] with { Status = post.Status, Reason = post.Reason };
                changed = true;
            }
            if (changed) UpdateProgress(p => p with { MyPosts = posts });
            ChangeFlags(flags => flags.Merge(state.Flags));
            CheckShareNotices();
        }
        catch (CommunityClient.CommunityError.Server error) when (error.Status == 401)
        {
            SignOut();
        }
        catch (Exception e)
        {
            LastAccountCheck = previous;
            Log.Error($"Account refresh: {e.Message}");
        }
    }

    public bool AccountIsWaiting => AccountCheck.IsWaiting(progress.MyPosts.Select(p => p.Status), QuestionFlags);

    public bool CanDownloadQuestions => HasNetwork && !CatalogUnreachable;

    public void NetworkChanged(bool available)
    {
        if (networkWatch is null || available == HasNetwork) return;
        HasNetwork = available;
        if (!available) return;
        CatalogUnreachable = false;
        SendFlags();
        SpeechDownloadsIfMade?.RetryVoiceIfOffline();
        if (CatalogSync is CatalogSyncState.Offline or CatalogSyncState.Failed) _ = SyncCatalog();
    }

    public void StopWatchingNetwork()
    {
        networkWatch?.Dispose();
        networkWatch = null;
        HasNetwork = true;
    }

    public void SetMark(QuestionStatus? status, string id) => UpdateProgress(p =>
    {
        var marks = new Dictionary<string, LocalProgress.Mark>(p.Marks);
        if (status is { } s) marks[id] = new LocalProgress.Mark(s, DateTimeOffset.UtcNow); else marks.Remove(id);
        return p with { Marks = marks };
    });

    private void ChangeList(string id, Func<CatalogLists.List, CatalogLists.List> change) =>
        UpdateProgress(p => p with { MyLists = [.. p.MyLists.Select(l => l.Id == id ? change(l) : l)] });

    public void AddToMyList(string listID, string question)
    {
        if (progress.MyLists.FirstOrDefault(l => l.Id == listID) is not { } list || list.AllItems.Any(i => i.Id == question)) return;
        var categoryOf = QuestionCategoryName();
        ChangeList(listID, l => ListMaking.Adding([ListMaking.Question(question)], l, categoryOf));
    }

    public void RemoveFromMyList(string listID, string question) => ChangeList(listID, l => ListMaking.Removing(question, l));

    public string CreateList(string name)
    {
        name = UniqueListName(name);
        var id = NewListID(name);
        var made = new CatalogLists.List(id, name, CatalogLists.Kind.Mine, "", null, []);
        UpdateProgress(p => p with { MyLists = [.. p.MyLists, made] });
        return id;
    }

    public string CreateList(string name, List<(string Name, List<string> Questions)> sections)
    {
        name = UniqueListName(name);
        var id = NewListID(name);
        var source = new ListMaking.Source(name, groups: [.. sections.Select(s => new CatalogLists.Group(s.Name, [.. s.Questions.Select(q => new CatalogLists.Item(q))]))]);
        var made = ListMaking.Adding([source], new CatalogLists.List(id, name, CatalogLists.Kind.Mine, ""));
        UpdateProgress(p => p with { MyLists = [.. p.MyLists, made] });
        return id;
    }

    public bool RenameMyList(string id, string name)
    {
        name = name.Trim();
        if (name.Length == 0 || IsListNameTaken(name, id) || progress.MyLists.FirstOrDefault(l => l.Id == id) is not { } list) return false;
        var old = list.Name;
        UpdateProgress(p => p with
        {
            MyLists = [.. p.MyLists.Select(l => l.Id == id ? CatalogListsCopy.Clone(l) with { Name = name } : l)],
            Goal = p.Goal is { } goal && goal.List == id && goal.Title == old ? goal with { Title = name } : p.Goal,
        });
        return true;
    }

    public void DeleteMyList(string id)
    {
        if (Path.Count > 0 && Path[^1] is Route.List last && last.Id == id)
        {
            if (progress.Goal?.List == id) { UpdateProgress(p => p with { Goal = null }); Show(Section.Home); } else Back();
        }
        ListFoldMemory.List(id, Defaults).Forget();
        UpdateProgress(p => p with
        {
            MyLists = [.. p.MyLists.Where(l => l.Id != id)],
            PinnedLists = [.. p.PinnedLists.Where(l => l != id)],
            Goal = p.Goal?.List == id ? null : p.Goal,
            LastList = p.LastList == id ? null : p.LastList,
        });
    }

    public void TogglePinnedList(string id) => UpdateProgress(p =>
        p with { PinnedLists = p.PinnedLists.Contains(id) ? [.. p.PinnedLists.Where(l => l != id)] : [.. p.PinnedLists, id] });
}
