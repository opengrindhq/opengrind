namespace OpenGrind.Data;

/// Writes waiting to go to the API (posts, taps, votes): saved first, sent when the API answers, oldest first, with the same
/// client id every time so a lost reply duplicates nothing. The rows hold no host: the address comes from the signed pointer
/// when a write is sent.
public sealed record OutboxItem(int Seq, string Id, string Kind, string? Target, string Body, int Tries, DateTimeOffset? NextAt)
{
    /// A write the API refused for good (a 4xx that isn't about sign-in or limits) waits until the person acts; it is never deleted.
    public bool IsStopped => NextAt is { } next && next >= Outbox.StoppedAt;
}

public abstract record OutboxResult
{
    /// The API has it (or already had it). The row goes.
    public sealed record Sent : OutboxResult;
    /// A network error, a 5xx, or an answer that isn't the API's JSON: keep it and try later.
    public sealed record RetryLater : OutboxResult;
    /// A 429: keep it and wait this long.
    public sealed record RateLimited(double After) : OutboxResult;
    /// A 401: keep it, ask the person to sign in, send it afterwards.
    public sealed record SignInNeeded : OutboxResult;
    /// A 426: keep it and show the update screen.
    public sealed record UpdateNeeded : OutboxResult;
    /// Any other 4xx: stop sending this write and show the message. Never deleted.
    public sealed record Rejected(string Message) : OutboxResult;
}

public sealed class Outbox(SQLiteDatabase database, Func<DateTimeOffset>? now = null)
{
    /// The time a stopped write is parked at.
    public static readonly DateTimeOffset StoppedAt = UserTime.Date("9999-01-01T00:00:00Z")!.Value;
    public const double BackoffCap = 6 * 3_600;

    private readonly SQLiteDatabase database = database;
    private readonly Func<DateTimeOffset> now = now ?? (() => DateTimeOffset.UtcNow);

    /// Saves a write. The same `id` again changes nothing, so a repeated enqueue can't send twice.
    /// True when the write is now queued, false when one with this id already was. A write the table refuses throws: it is never
    /// reported as queued, and never swallowed.
    public bool Enqueue(string id, string kind, string? target, string body)
    {
        if (database.ScalarInt("SELECT count(*) FROM outbox WHERE id = ?", SQLValue.T(id)) > 0) return false;
        database.Execute("INSERT INTO outbox (id, kind, target, body) VALUES (?, ?, ?, ?)", SQLValue.T(id), SQLValue.T(kind), SQLValue.T(target), SQLValue.T(body));
        return true;
    }

    public int Count
    {
        get { try { return database.ScalarInt("SELECT count(*) FROM outbox"); } catch { return 0; } }
    }

    public List<OutboxItem> Items(string? kind = null)
    {
        var items = new List<OutboxItem>();
        var sql = "SELECT seq, id, kind, target, body, tries, next_at FROM outbox" + (kind is null ? "" : " WHERE kind = ?") + " ORDER BY seq";
        try
        {
            database.ForEachRow(sql, kind is null ? [] : [new SQLValue.Text(kind)], row =>
                items.Add(new OutboxItem(row.Int(0), row.Text(1), row.Text(2), row.OptionalText(3), row.Text(4), row.Int(5),
                    row.OptionalText(6) is { } next ? UserTime.Date(next) : null)));
        }
        catch { }
        return items;
    }

    /// Writes to send now, oldest first. A write waiting to retry (or stopped) holds back later writes with the same target, so
    /// order on one subject is kept. `kinds` limits to the ones a sender handles.
    public List<OutboxItem> Due(HashSet<string>? kinds = null)
    {
        var all = Items();
        var current = now();
        var held = new HashSet<string>();
        var due = new List<OutboxItem>();
        foreach (var item in all)
        {
            var waiting = item.NextAt is { } next && next > current;
            if (item.Target is { } target && held.Contains(target)) continue;
            if (waiting)
            {
                if (item.Target is { } t) held.Add(t);
                continue;
            }
            if (kinds is null || kinds.Contains(item.Kind)) due.Add(item);
        }
        return due;
    }

    public void Remove(int seq) => database.Execute("DELETE FROM outbox WHERE seq = ?", SQLValue.I(seq));
    public void Remove(string id) => database.Execute("DELETE FROM outbox WHERE id = ?", SQLValue.T(id));

    /// Records a failed try: one more, and the next attempt at an exponential backoff (1 minute, 2, 4, up to 6 hours), or after `wait`.
    public void RetryLater(OutboxItem item, double? after = null)
    {
        var delay = after ?? Math.Min(BackoffCap, 60 * Math.Pow(2, Math.Min(item.Tries, 12)));
        database.Execute("UPDATE outbox SET tries = tries + 1, next_at = ? WHERE seq = ?", SQLValue.T(UserTime.String(now().AddSeconds(delay))), SQLValue.I(item.Seq));
    }

    /// Parks a write the API refused until the person edits or discards it.
    public void Stop(OutboxItem item) =>
        database.Execute("UPDATE outbox SET tries = tries + 1, next_at = ? WHERE seq = ?", SQLValue.T(UserTime.String(StoppedAt)), SQLValue.I(item.Seq));

    /// The person acted (signed in, updated, edited): every write that was waiting on that may go at once.
    public void ReleaseAll(HashSet<string>? kinds = null)
    {
        // Free to go at once, and the backoff starts again.
        var limit = kinds is not null ? $"AND kind IN ({string.Join(",", kinds.Select(_ => "?"))})" : "";
        var args = new List<SQLValue> { SQLValue.T(UserTime.String(StoppedAt)) };
        args.AddRange((kinds ?? []).Order(StringComparer.Ordinal).Select(k => new SQLValue.Text(k)));
        database.Execute($"UPDATE outbox SET next_at = NULL, tries = 0 WHERE next_at IS NOT NULL AND next_at < ? {limit}", args);
    }

    /// Sends what is due, oldest first, until one cannot go (it holds back its own target only). `send` does the request.
    /// Returns what stopped the flush early, if anything the person must act on.
    public async Task<OutboxResult?> Flush(HashSet<string> kinds, Func<OutboxItem, Task<OutboxResult>> send)
    {
        OutboxResult? attention = null;
        var tried = new HashSet<int>();
        while (Due(kinds).FirstOrDefault(i => !tried.Contains(i.Seq)) is { } next)
        {
            tried.Add(next.Seq);
            var result = await send(next).ConfigureAwait(false);
            switch (result)
            {
                case OutboxResult.Sent: Try(() => Remove(next.Seq)); break;
                case OutboxResult.RetryLater: Try(() => RetryLater(next)); break;
                case OutboxResult.RateLimited limited:
                    Try(() => RetryLater(next, limited.After));
                    return result;  // the API said slow down: nothing else goes now
                case OutboxResult.SignInNeeded:
                    // Nothing was tried, so the count of tries doesn't grow: it waits for a session.
                    Try(() => database.Execute("UPDATE outbox SET next_at = ? WHERE seq = ?", SQLValue.T(UserTime.String(now().AddSeconds(30))), SQLValue.I(next.Seq)));
                    attention = result;
                    return attention;  // nothing else will go without a session
                case OutboxResult.UpdateNeeded:
                    Try(() => RetryLater(next, 3_600));
                    attention = result;
                    return attention;
                case OutboxResult.Rejected: Try(() => Stop(next)); attention ??= result; break;
            }
        }
        return attention;
    }

    private static void Try(Action action)
    {
        try { action(); } catch { }
    }
}
