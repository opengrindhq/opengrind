// Ported in part: the account (signing in and out), where the catalog's sync stands, a list as the screens show it, the start sheet, pins and
// posting (taps, votes, reports, deleting a post and putting one back in Share's form). Missing: the update checks, plan base, Random and the rest
// of AppModel+Grind.swift.
using OpenGrind.Data;
using OpenGrind.Dossier;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Where the downloaded catalog stands. Whatever it says, every page reads the copy on this PC.
public abstract record CatalogSyncState
{
    /// Not checked yet this launch.
    public sealed record Idle : CatalogSyncState;
    public sealed record Syncing : CatalogSyncState;
    public sealed record UpToDate(DateTimeOffset At) : CatalogSyncState;
    /// The server couldn't be reached.
    public sealed record Offline : CatalogSyncState;
    /// The server answered, but its update couldn't be used. The words say which, for the footer's tooltip.
    public sealed record Failed(string Why) : CatalogSyncState;

    /// What a sync's outcome leaves, and whether the server answered at all.
    public static (CatalogSyncState State, bool Reached) After(SyncOutcome outcome, DateTimeOffset now) => outcome switch
    {
        SyncOutcome.Offline => (new Offline(), false),
        SyncOutcome.Unusable => (new Failed("The update couldn't be verified"), true),
        SyncOutcome.UpToDate or SyncOutcome.Updated or SyncOutcome.Rebuilt => (new UpToDate(now), true),
        SyncOutcome.RetryLater r => (new Failed(r.Reason), true),
        SyncOutcome.ApplyFailed a => (new Failed(a.Reason), true),
        _ => (new Failed("Unknown"), true),
    };

    /// Whether coming back to the app should check again: an hour after a check that worked (the server publishes hourly), ten minutes after
    /// one that didn't. Never while one runs, and never before the launch's own check.
    public static bool IsDue(CatalogSyncState state, DateTimeOffset? lastAttempt, DateTimeOffset now) => state switch
    {
        UpToDate u => now - u.At >= TimeSpan.FromHours(1),
        Offline or Failed => lastAttempt is null || now - lastAttempt.Value >= TimeSpan.FromMinutes(10),
        _ => false,
    };

    /// The sidebar footer's words.
    public string FooterText(bool checks) => this switch
    {
        Idle => checks ? "Checking…" : "This PC's copy",
        Syncing => "Checking…",
        UpToDate => "Up to date",
        Offline => "Offline copy",
        _ => "Couldn't update",
    };

    /// The footer's tooltip: what the words mean, and what a click does.
    public string FooterHelp(bool checks) => this switch
    {
        Idle when !checks => "Questions and counts come from the copy on this PC. This launch doesn't check for updates.",
        Idle or Syncing => "Checking for new questions and counts.",
        UpToDate u => $"Checked {u.At.ToLocalTime():d MMM, HH:mm}. Click to check again.",
        Offline => "Using the copy on this PC. You're offline. Click to try again.",
        Failed f => $"Using the copy on this PC. {Sentence(f.Why)} Click to try again.",
        _ => "",
    };

    /// A reason as a sentence: a capital first letter and a stop.
    public static string Sentence(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.Length == 0) return "";
        var capital = char.ToUpperInvariant(trimmed[0]) + trimmed[1..];
        return ".!?".Contains(capital[^1]) ? capital : capital + ".";
    }
}

/// A list as the Lists screens show it: a catalog list, or one of yours.
public sealed record ListView(CatalogLists.List List, bool IsMine)
{
    public string Id => List.Id;
    public string Name => List.Name;
    public CatalogLists.Kind Kind => IsMine ? CatalogLists.Kind.Mine : List.Kind;
    public List<CatalogLists.Item> Items => List.AllItems;
}

public sealed partial class AppModel
{
    // Lookups

    /// Whether you have marked this question by hand.
    public bool HasMark(string id) => progress.Marks.ContainsKey(id);

    // Lists

    /// Lists that have the question, with the group it sits in.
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

    /// Your own lists, which a question can be added to.
    public List<CatalogLists.List> MyLists => progress.MyLists;

    // Sessions

    /// The interviewer's name, as Settings has it.
    public string InterviewerName => Settings.Interview.InterviewerName;

    /// The start sheet: up while this is set, for one question or a random pick.
    private SetupModel? setup;
    public SetupModel? Setup
    {
        get => setup;
        private set
        {
            if (ReferenceEquals(setup, value)) return;
            setup?.Discard();
            setup = value;
            Changed(nameof(Setup));
        }
    }

    /// Learn, Practice and Interview wherever they are offered: the question page's tiles, right-click menus, the search box. Every one opens
    /// the question's start sheet with that session chosen, over the page it was asked from; nothing moves until Start, when
    /// the room opens with the question's page under it. A system design question's Practice is its board, and a story or a card has no
    /// session at all: those open their pages.
    public void StartSession(string id, OpenGrind.Session.SessionKind kind)
    {
        if (!CanStartSomethingNew || Entry(id) is not { } entry || !entry.Supports(kind)) return;
        ShowStartSheet(entry, kind);
    }

    /// The start sheet for `entry`, with `kind` (null: an "again" whose `prefill` says) chosen.
    public void ShowStartSheet(CatalogEntry entry, OpenGrind.Session.SessionKind? kind, StartPrefill? prefill = null)
    {
        if (!CanStartSomethingNew) return;
        // A category with rooms of its own goes there; a story or a card has no session at all.
        switch (PageRoute(entry.Id))
        {
            case Route.SystemDesignQuestion:
                var wanted = prefill?.Kind ?? kind ?? OpenGrind.Session.SessionKind.Practice;
                if (wanted == OpenGrind.Session.SessionKind.Practice) OpenSystemDesign(entry.Id); else StartSystemDesignSession(entry.Id, wanted);
                return;
            case Route.Story:
                OpenQuestion(entry.Id);
                return;
        }
        Setup = new SetupModel(this, entry, false, kind: kind, prefill: prefill);
    }

    /// The sheet's Cancel, or Esc: the sheet goes, and anything it was preparing with it. Not while a Codebase room is being opened from it,
    /// which has its own way back.
    public void CloseStartSheet()
    {
        if (Setup is not { } sheet || sheet.Codebase?.IsStarting == true) return;
        Setup = null;
    }

    /// Puts `model` (or no sheet) on screen as the start sheet, and lets go of the one it replaces.
    public void ReplaceSetup(SetupModel? model) => Setup = model;
    // Pins

    public void TogglePin(string company) => UpdateProgress(p =>
        p with { PinnedCompanies = p.PinnedCompanies.Contains(company) ? [.. p.PinnedCompanies.Where(c => c != company)] : [.. p.PinnedCompanies, company] });

    // Posting

    /// "I was asked this too". Saved first and sent from the outbox with the same client id every time, so a lost reply or a missing connection
    /// loses nothing and sends nothing twice. It shows as added only once the outbox has it.
    public async Task Tap(string question, string company, string month, string? round, string? level, string? location, string? variant)
    {
        if (OutboxQueue is not { } queue) throw new UserProgressError.SavingPaused();
        queue.Tap(question, company, month, round);
        UpdateProgress(p => p with { Taps = [.. p.Taps, new LocalProgress.Tap(question, company, month, round, DateTimeOffset.UtcNow)] });
        if (Account is null) RequestSignIn("to send what you were asked");
        await FlushOutbox();
    }

    /// A helpful vote, or taking it back. Like a report, it shows only once the outbox has it.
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

    /// Puts a post that wasn't published back in Share's form, to change and send again.
    public void ReopenAsDraft(Experience post)
    {
        UpdateProgress(p => p with { Draft = new ShareDraft(post, Account?.GithubName ?? "") });
        Show(Section.Share);
    }

    /// Keeps a post to read again, or lets it go.
    public void ToggleSaved(int post) => UpdateProgress(p =>
        p with { SavedExperiences = p.SavedExperiences.Contains(post) ? [.. p.SavedExperiences.Where(id => id != post)] : [.. p.SavedExperiences, post] });

    public bool IsMine(int experience) => progress.MyPosts.Any(p => p.Experience.Id == experience);

    /// Only a post the server has needs an account to delete. One that never left this PC has a negative id.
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
        // A post that never left this PC is simply forgotten; one the server has is removed there too.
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

    // Account

    /// The GitHub OAuth app's client id (public by design): a fork's own from Settings → Advanced, else `OPENGRIND_GITHUB_CLIENT_ID`, else the
    /// one in `formats/server.json`, which the Mac's build puts in its Info.plist.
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

    /// Where the API is: the signed pointer's `apiBase`, else the host in server.json.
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

    /// Opens the sign-in sheet; `reason` says why ("to share your interview").
    /// `again`: sign in with a login the account already holds, because the session ran out (a 401): no account is linked, and the answer is the
    /// same account with a new session.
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
        try { AccountStore.Save(account); } catch (Exception e) { Log.Error($"Credential Manager: {e.Message}"); }
        // Only a GitHub username is offered as a name: a Google email must never land on a public post.
        if (progress.Draft is { ShownName.Length: 0 } draft && account.GithubName is { } name)
            UpdateProgress(p => p with { Draft = ShareDraftCopy(draft, name) });
    }

    /// The draft with `name` offered, as a copy: the progress is a value.
    private static ShareDraft ShareDraftCopy(ShareDraft draft, string name)
    {
        var copy = draft.Copy();
        copy.ShownName = name;
        return copy;
    }

    /// A sign-in just finished: what was waiting for it goes now, not at the next sync.
    /// `sameAccount`: the login was added to the account that was signed in. Otherwise the sign-in may be another account, and the plan last seen
    /// isn't known to be this one's: it is forgotten, and asked for again.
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
        // A write tried without a session waits half a minute; the session it waited for is here.
        try { OutboxQueue?.Outbox.ReleaseAll(OutboxSender.Kinds); } catch (Exception e) { Log.Error($"Outbox: {e.Message}"); }
        _ = FlushOutbox();
    }

    /// Signs out. The plan goes with the account: what was seen of it, its sheet, and any key sheet waiting behind that. Held while a session runs
    /// on the plan, as a switch to another account is: its calls send this account's sign-in. Returns false when it was held.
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

    /// Refreshes whether the account may post (the 30-day rule), what the review made of your posts, and what came of your flags.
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
            // What changed since the app last asked is said once, as the app's own notice.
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
            // Not reached: the next sync asks again.
            LastAccountCheck = previous;
            Log.Error($"Account refresh: {e.Message}");
        }
    }

    /// Whether a post or flag of this account waits for the server's answer, so the hourly sync keeps asking.
    public bool AccountIsWaiting => AccountCheck.IsWaiting(progress.MyPosts.Select(p => p.Status), QuestionFlags);
}

public sealed partial class AppModel
{
    // Catalog files and sync

    /// Whether a question that isn't on this PC can be fetched now, as far as the app knows.
    public bool CanDownloadQuestions => HasNetwork && !CatalogUnreachable;

    /// Back online: whatever failed for want of a connection may work now.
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

    /// Takes the system's network status out of the picture, as if always connected; a change reported after this is ignored.
    public void StopWatchingNetwork()
    {
        networkWatch?.Dispose();
        networkWatch = null;
        HasNetwork = true;
    }

    // Marks

    public void SetMark(QuestionStatus? status, string id) => UpdateProgress(p =>
    {
        var marks = new Dictionary<string, LocalProgress.Mark>(p.Marks);
        if (status is { } s) marks[id] = new LocalProgress.Mark(s, DateTimeOffset.UtcNow); else marks.Remove(id);
        return p with { Marks = marks };
    });

    // Lists

    private void ChangeList(string id, Func<CatalogLists.List, CatalogLists.List> change) =>
        UpdateProgress(p => p with { MyLists = [.. p.MyLists.Select(l => l.Id == id ? change(l) : l)] });

    /// One question into a list of yours, on the rules Add more lists follows, so either way of adding gives the list the same shape
    ///.
    public void AddToMyList(string listID, string question)
    {
        if (progress.MyLists.FirstOrDefault(l => l.Id == listID) is not { } list || list.AllItems.Any(i => i.Id == question)) return;
        var categoryOf = QuestionCategoryName();
        ChangeList(listID, l => ListMaking.Adding([ListMaking.Question(question)], l, categoryOf));
    }

    public void RemoveFromMyList(string listID, string question) => ChangeList(listID, l => ListMaking.Removing(question, l));

    /// A new empty list of yours. A name already taken gets a number.
    public string CreateList(string name)
    {
        name = UniqueListName(name);
        var id = NewListID(name);
        var made = new CatalogLists.List(id, name, CatalogLists.Kind.Mine, "", null, []);
        UpdateProgress(p => p with { MyLists = [.. p.MyLists, made] });
        return id;
    }

    /// A list of yours made from a company's questions: a section for each category, in the order given. The whole list is built first and
    /// added once, so it is one change to your lists and one save, however many questions it holds.
    public string CreateList(string name, List<(string Name, List<string> Questions)> sections)
    {
        name = UniqueListName(name);
        var id = NewListID(name);
        var source = new ListMaking.Source(name, groups: [.. sections.Select(s => new CatalogLists.Group(s.Name, [.. s.Questions.Select(q => new CatalogLists.Item(q))]))]);
        var made = ListMaking.Adding([source], new CatalogLists.List(id, name, CatalogLists.Kind.Mine, ""));
        UpdateProgress(p => p with { MyLists = [.. p.MyLists, made] });
        return id;
    }

    /// False, and nothing changes, when the name is empty or another list has it.
    public bool RenameMyList(string id, string name)
    {
        name = name.Trim();
        if (name.Length == 0 || IsListNameTaken(name, id) || progress.MyLists.FirstOrDefault(l => l.Id == id) is not { } list) return false;
        var old = list.Name;
        UpdateProgress(p => p with
        {
            MyLists = [.. p.MyLists.Select(l => l.Id == id ? CatalogListsCopy.Clone(l) with { Name = name } : l)],
            // A goal titled after its list follows it. One you named yourself stays.
            Goal = p.Goal is { } goal && goal.List == id && goal.Title == old ? goal with { Title = name } : p.Goal,
        });
        return true;
    }

    public void DeleteMyList(string id)
    {
        // From its own page: back to where it was opened from, before the page has nothing to show. The goal's page goes to Home: the goal
        // goes with its list, and Back must not find a page for it. The goal goes first, so Home is there to go to.
        if (Path.Count > 0 && Path[^1] is Route.List last && last.Id == id)
        {
            if (progress.Goal?.List == id) { UpdateProgress(p => p with { Goal = null }); Show(Section.Home); } else Back();
        }
        ListFoldMemory.List(id, Defaults).Forget();
        // Not `ClearGoal`: that would keep this list, now gone, as the last one worked in.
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
