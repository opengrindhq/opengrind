// What Share needs of the app model, until the model itself carries it: the form's draft, saving a post to the outbox and sending what waits, and
// the companies a post can be about. Windows only: it has no Mac twin.
using System.Text.Json;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    private Outbox? outbox;

    /// The writes waiting to go to the API; null while user.db can't be written.
    internal OutboxQueue? OutboxQueue
    {
        get
        {
            if (outbox is null && UserStore is { CanWrite: true, Database: { } db }) outbox = new Outbox(db);
            return outbox is null ? null : new OutboxQueue(outbox);
        }
    }

    /// Every company, for pickers.
    public List<(string Id, string Name)> CompanyDirectory => [.. AllCompanyEntries.Select(c => (c.Id, c.Name))];

    /// Share's form, blank, offering the account's name.
    public void StartBlankDraft() => UpdateProgress(p => p with { Draft = new ShareDraft { ShownName = Account?.GithubName ?? "" } });

    /// A post from Share's form, saved and waiting to go, and the draft gone. If it can't be saved the draft stays. One made from a post that
    /// wasn't published takes that post's place, or the feed would list both and still offer the old one again.
    public void SavePost(Experience post, string clientID)
    {
        if (OutboxQueue is not { } queue) throw new UserProgressError.SavingPaused();
        queue.Post(post, clientID);
        if (progress.Draft?.Reopened is { } old && progress.MyPosts.Any(m => m.Experience.Id == old && m.Status == "hidden")) RemovePost(old);
        UpdateProgress(p => p with { MyPosts = [.. p.MyPosts, new LocalProgress.MyPost(post, "unsent", ClientID: clientID)], Draft = null });
    }

    /// Sends what is waiting: posts, taps, votes and post flags, oldest first, with the API host from the pointer. A write that can't go stays, and the
    /// next sync or launch tries again. Question flags are sent by their own flush.
    public async Task FlushOutbox()
    {
        if (OutboxQueue is not { } queue || (Options.Demo && !FlagSendingState.SendsInDemo)) return;
        var sender = new OutboxSender(ApiBase, Account?.Session, CommunityClient.ClientVersion, CommunitySession);
        var replies = new List<(OutboxItem Item, byte[] Data)>();
        var attention = await queue.Outbox.Flush(OutboxSender.Kinds, item => sender.Send(item, (sent, data) => { lock (replies) replies.Add((sent, data)); }));
        foreach (var (item, data) in replies) OutboxReceived(item, data);
        if (attention is OutboxResult.SignInNeeded && !IsSignInPresented) RequestSignIn("to send what is waiting");
        if (attention is OutboxResult.Rejected rejected) AppProblem = rejected.Message;
    }

    /// The API took a post: its server id and review status go on the record.
    private void OutboxReceived(OutboxItem item, byte[] data)
    {
        if (item.Kind != "createPost") return;
        int id;
        string status, reason;
        try
        {
            using var json = JsonDocument.Parse(data);
            if (!json.RootElement.TryGetProperty("id", out var idValue) || !idValue.TryGetInt32(out id)) return;
            if (!json.RootElement.TryGetProperty("status", out var statusValue) || statusValue.GetString() is not { } text) return;
            status = text;
            reason = json.RootElement.TryGetProperty("reason", out var reasonValue) ? reasonValue.GetString() ?? "" : "";
        }
        catch (JsonException) { return; }
        var index = progress.MyPosts.FindIndex(m => m.ClientID == item.Id);
        if (index < 0) return;
        var old = progress.MyPosts[index].Experience.Id;
        UpdateProgress(p =>
        {
            var mine = p.MyPosts[index];
            var posts = new List<LocalProgress.MyPost>(p.MyPosts) { [index] = mine with { Experience = mine.Experience with { Id = id }, Status = status, Reason = reason.Length == 0 ? null : reason } };
            return p with
            {
                MyPosts = posts,
                SavedExperiences = [.. p.SavedExperiences.Select(s => s == old ? id : s)],
                HelpfulExperiences = [.. p.HelpfulExperiences.Select(s => s == old ? id : s)],
            };
        });
    }
}
