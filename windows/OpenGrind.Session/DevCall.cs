using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// One paid model call made by a developer command (`opengrind dev call`), sent through the app's own clients, with a hard
/// cap on what all such calls may spend together. The cap is kept in an append-only ledger file: before a call, the spend
/// the ledger already holds plus the call's worst case must stay within the cap, or the call is never sent. The worst case
/// is written to the ledger before the request goes out and settled after it, so a call that is killed, cut or never
/// settled stays charged at its worst case.
///
/// The key never passes through here as text: `makeModel` builds a client the way the app does, and it reads the key.
public static class DevCall
{
    /// No cap may be set above this: the maintainer's limit for all paid testing (docs/mac/modules/cli.md § dev).
    public const double CeilingUSD = 3.00;
    public const double DefaultCapUSD = 2.50;
    /// Characters a token, for a worst case. The densest prompts the app has measured (report requests: code, JSON schema,
    /// timestamps) came to 2.72; 2 leaves a margin of a third for denser text.
    public const double WorstCharactersPerToken = 2.0;
    /// Tokens the provider adds that the request's text doesn't show (structured-output instructions, message framing).
    public const int WorstOverheadTokens = 500;
    /// The one ledger every paid developer call adds to, whichever worktree or script runs it, so the cap counts all of them.
    public static string StandardLedger => Path.Combine(OpenGrindPaths.Standard.Root, "dev-ledger.jsonl");

    /// What a job file holds. Every field is what the app would put in a `ChatRequest`.
    public sealed record Job
    {
        public string? Id { get; set; }
        /// anthropic (the default), gemini, openai, openrouter or groq.
        public string? Provider { get; set; }
        [JsonRequired] public string Model { get; set; } = "";
        [JsonRequired] public string System { get; set; } = "";
        /// A prompt-cache breakpoint after the system prompt, as the app's calls put one.
        public bool? CacheSystem { get; set; }
        /// The one user message; or `Messages` for a conversation (a retry that shows the model its first answer).
        public string? User { get; set; }
        public List<MessageType>? Messages { get; set; }
        public Effort? Effort { get; set; }
        /// on (adaptive), off (disabled) or default (left to the provider).
        public string? Thinking { get; set; }
        [JsonRequired] public int MaxTokens { get; set; }
        /// A JSON schema for structured output.
        [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? Schema { get; set; }

        public sealed record MessageType
        {
            [JsonRequired] public string Role { get; set; } = "";
            [JsonRequired] public string Text { get; set; } = "";
            public MessageType(string role, string text) { Role = role; Text = text; }
            [JsonConstructor] internal MessageType() { }
        }

        public Job(
            string model, string system, int maxTokens, string? id = null, string? provider = null, bool? cacheSystem = true,
            string? user = null, List<MessageType>? messages = null, Effort? effort = null, string? thinking = null, JSONValue? schema = null)
        {
            Id = id; Provider = provider; Model = model; System = system; CacheSystem = cacheSystem;
            User = user; Messages = messages; Effort = effort; Thinking = thinking;
            MaxTokens = maxTokens; Schema = schema;
        }

        [JsonConstructor] internal Job() { }

        [JsonIgnore] public ModelProvider? ModelProvider => OpenGrind.Session.ModelProvider.FromName(Provider ?? "anthropic");
    }

    public abstract class Failure : Exception
    {
        private Failure(string message) : base(message) { }

        public sealed class BadJob(string why) : Failure($"The job file can't be sent: {why}")
        {
            public string Why { get; } = why;
            public override bool Equals(object? obj) => obj is BadJob o && o.Why == Why;
            public override int GetHashCode() => HashCode.Combine(1, Why);
        }

        public sealed class Unpriced(string model) : Failure($"No price is known for {model}, so its worst case can't be bounded. Nothing was sent.")
        {
            public string Model { get; } = model;
            public override bool Equals(object? obj) => obj is Unpriced o && o.Model == Model;
            public override int GetHashCode() => HashCode.Combine(2, Model);
        }

        public sealed class OverCap(double spent, double worst, double cap)
            : Failure(string.Format(CultureInfo.InvariantCulture,
                "Refused: the ledger holds ${0:F4}, and this call could cost up to ${1:F4}, which would pass the cap of ${2:F2}. Nothing was sent.", spent, worst, cap))
        {
            public double Spent { get; } = spent;
            public double Worst { get; } = worst;
            public double Cap { get; } = cap;
            public override bool Equals(object? obj) => obj is OverCap o && o.Spent == Spent && o.Worst == Worst && o.Cap == Cap;
            public override int GetHashCode() => HashCode.Combine(3, Spent, Worst, Cap);
        }

        public sealed class CapAboveCeiling(double cap)
            : Failure(string.Format(CultureInfo.InvariantCulture, "A cap of ${0:F2} is above the ${1:F2} all paid testing may spend.", cap, CeilingUSD))
        {
            public double Cap { get; } = cap;
            public override bool Equals(object? obj) => obj is CapAboveCeiling o && o.Cap == Cap;
            public override int GetHashCode() => HashCode.Combine(4, Cap);
        }

        public sealed class NoKey(string provider) : Failure($"No API key for {provider} in the Keychain or the environment. Nothing was sent.")
        {
            public string Provider { get; } = provider;
            public override bool Equals(object? obj) => obj is NoKey o && o.Provider == Provider;
            public override int GetHashCode() => HashCode.Combine(5, Provider);
        }

        public sealed class Ledger(string why) : Failure($"The ledger can't be used: {why}")
        {
            public string Why { get; } = why;
            public override bool Equals(object? obj) => obj is Ledger o && o.Why == Why;
            public override int GetHashCode() => HashCode.Combine(6, Why);
        }

        /// A settled call cost more than its worst case, so the bound itself is wrong.
        public sealed class BoundBroken(string job)
            : Failure($"Refused: {job} cost more than its worst case, so the worst-case rule is wrong. Fix it before any other call. Nothing was sent.")
        {
            public string Job { get; } = job;
            public override bool Equals(object? obj) => obj is BoundBroken o && o.Job == Job;
            public override int GetHashCode() => HashCode.Combine(7, Job);
        }

        /// The reply's file (or the folder kept for replies that can't be written there) can't be written. Nothing was sent.
        public sealed class Output(string why) : Failure($"Refused: {why}. Nothing was sent.")
        {
            public string Why { get; } = why;
            public override bool Equals(object? obj) => obj is Output o && o.Why == Why;
            public override int GetHashCode() => HashCode.Combine(8, Why);
        }

        /// A paid reply couldn't be written to its file. `Kept` is where it was saved instead; when that failed too,
        /// `Reply` holds it, for the command to print.
        public sealed class ReplyNotSaved(string @out, string why, string? kept, string? reply)
            : Failure(kept is not null
                ? $"The call was paid for, but its reply couldn't be written to {@out} ({why}). The reply is kept at {kept}."
                : $"The call was paid for, but its reply couldn't be written to {@out} ({why}), nor kept beside the ledger. The reply is printed below.")
        {
            public string Out { get; } = @out;
            public string Why { get; } = why;
            public string? Kept { get; } = kept;
            public string? Reply { get; } = reply;
            public override bool Equals(object? obj) => obj is ReplyNotSaved o && o.Out == Out && o.Why == Why && o.Kept == Kept && o.Reply == Reply;
            public override int GetHashCode() => HashCode.Combine(9, Out, Why, Kept, Reply);
        }
    }

    /// The request the app would send for `job`.
    public static ChatRequest Request(Job job)
    {
        if (job.ModelProvider is null) throw new Failure.BadJob($"unknown provider {job.Provider ?? ""}");
        if (job.Model.Trim(' ', '\t').Length == 0) throw new Failure.BadJob("no model");
        if (job.MaxTokens <= 0) throw new Failure.BadJob("maxTokens must be above 0");
        ThinkingMode thinking;
        switch (job.Thinking ?? "default")
        {
            case "on": thinking = ThinkingMode.Adaptive; break;
            case "off": thinking = ThinkingMode.Disabled; break;
            case "default": thinking = ThinkingMode.ProviderDefault; break;
            case var other: throw new Failure.BadJob($"thinking is on, off or default, not {other}");
        }
        List<ChatMessage> messages;
        if (job.User is { } user && job.Messages is null)
        {
            messages = [ChatMessage.User(user)];
        }
        else if (job.User is null && job.Messages is { Count: > 0 } list)
        {
            messages = list.Select(m => m.Role switch
            {
                "user" => ChatMessage.User(m.Text),
                "assistant" => ChatMessage.Assistant(m.Text),
                _ => throw new Failure.BadJob($"a message's role is user or assistant, not {m.Role}"),
            }).ToList();
        }
        else
        {
            throw new Failure.BadJob("give either user or messages");
        }
        if (messages[^1].Role != ChatMessage.RoleType.User) throw new Failure.BadJob("the last message must be the user's");
        return new ChatRequest(
            job.Model, [new SystemBlock(job.System, job.CacheSystem ?? true)], messages, job.MaxTokens, ChatRequest.PurposeType.Other,
            thinking, job.Effort, job.Schema);
    }

    /// The most a request can be billed at list prices: every input token priced as a cache write (or as input, if that
    /// costs more), at most `WorstCharactersPerToken` characters a token plus the overhead, and the whole output limit.
    public sealed record WorstCase
    {
        [JsonRequired] public int InputTokens { get; set; }
        [JsonRequired] public int OutputTokens { get; set; }
        [JsonRequired] public double CostUSD { get; set; }

        public WorstCase(int inputTokens, int outputTokens, double costUSD) { InputTokens = inputTokens; OutputTokens = outputTokens; CostUSD = costUSD; }
        [JsonConstructor] internal WorstCase() { }
    }

    public static WorstCase WorstCaseOf(ChatRequest request, DateTimeOffset? on = null)
    {
        if (Pricing.PricingFor(request.Model, on ?? DateTimeOffset.UtcNow) is not { } pricing) throw new Failure.Unpriced(request.Model);
        var characters = request.System.Sum(b => Encoding.UTF8.GetByteCount(b.Text));
        characters += request.Messages.Sum(m => Encoding.UTF8.GetByteCount(m.Text));
        if (request.JsonSchema is { } schema)
        {
            try { characters += JsonSerializer.SerializeToUtf8Bytes(schema, CoreJson.Default.JSONValue).Length; } catch { }
        }
        var input = (int)Math.Ceiling(characters / WorstCharactersPerToken) + WorstOverheadTokens;
        var usage = pricing.CacheWriteMultiplier > 1
            ? new Usage(outputTokens: request.MaxTokens, cacheWriteTokens: input)
            : new Usage(inputTokens: input, outputTokens: request.MaxTokens);
        return new WorstCase(input, request.MaxTokens, pricing.Cost(usage));
    }

    /// One line of the ledger. Each call writes two: `reserved` at its worst case before it is sent, then `settled` at
    /// what it cost. A call that failed after it was sent is settled at its worst case: what it cost is unknown.
    public sealed record Entry
    {
        [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset Time { get; set; }
        public string? Job { get; set; }
        /// The call both lines belong to.
        public string? Call { get; set; }
        /// reserved or settled.
        public string? State { get; set; }
        [JsonRequired] public string Model { get; set; } = "";
        public Usage? Usage { get; set; }
        [JsonRequired] public double CostUSD { get; set; }
        [JsonRequired] public double WorstCaseUSD { get; set; }
        [JsonRequired] public string Charged { get; set; } = "";
        public string? StopReason { get; set; }
        public string? Error { get; set; }

        public Entry(
            DateTimeOffset time, string? job, string? call, string? state, string model, Usage? usage, double costUSD, double worstCaseUSD,
            string charged, string? stopReason = null, string? error = null)
        {
            Time = time; Job = job; Call = call; State = state; Model = model; Usage = usage; CostUSD = costUSD; WorstCaseUSD = worstCaseUSD;
            Charged = charged; StopReason = stopReason; Error = error;
        }

        [JsonConstructor] internal Entry() { }
    }

    /// The ledger's entries. Only a file that does not exist is an empty ledger: any other failure to see or read it, and
    /// any line that can't be read, stops everything, since the cap would then be read short.
    public static List<Entry> Entries(string ledger)
    {
        FileSystemInfo info;
        try
        {
            info = new FileInfo(ledger);
            // A dangling link is there but can't be read: it is not an absent file.
            if (!info.Exists && info.LinkTarget is null)
            {
                if (System.IO.Directory.Exists(ledger)) throw new Failure.Ledger($"can't read {ledger}");
                var parent = Path.GetDirectoryName(ledger);
                if (parent is not null && System.IO.Directory.Exists(parent))
                {
                    // The folder is there; if it can't be listed, the file can't be seen either.
                    try { _ = System.IO.Directory.GetFileSystemEntries(parent).Length; }
                    catch (Exception error) when (error is not Failure) { throw new Failure.Ledger($"can't see {ledger}: {error.Message}"); }
                }
                return [];
            }
        }
        catch (Failure) { throw; }
        catch (Exception error) { throw new Failure.Ledger($"can't see {ledger}: {error.Message}"); }
        string text;
        try { text = File.ReadAllText(ledger, Encoding.UTF8); }
        catch { throw new Failure.Ledger($"can't read {ledger}"); }
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var entries = new List<Entry>();
        for (var index = 0; index < lines.Length; index++)
        {
            try
            {
                entries.Add(JsonSerializer.Deserialize(lines[index], SessionJson.Default.DevCallEntry) ?? throw new JsonException());
            }
            catch
            {
                throw new Failure.Ledger($"line {index + 1} isn't an entry");
            }
        }
        return entries;
    }

    /// What the ledger holds: every settled call at its cost, and every reservation never settled at its worst case.
    public static double Spent(string ledger) => Spent(Entries(ledger));

    internal static double Spent(List<Entry> entries)
    {
        var settled = entries.Where(e => e.State == "settled" && e.Call is not null).Select(e => e.Call!).ToHashSet();
        return entries.Aggregate(0.0, (sum, entry) =>
            entry.State == "reserved" && entry.Call is { } call && settled.Contains(call) ? sum : sum + entry.CostUSD);
    }

    /// Where a paid reply is kept, by its call id, when its `out` file can't be written: a folder beside the ledger.
    public static string KeptReplies(string beside) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(beside)) ?? ".", "dev-replies");

    /// A result as the command writes it.
    public static byte[] Encoded(Result result) =>
        SwiftJSON.PrettySorted(JsonSerializer.SerializeToUtf8Bytes(result, SessionJson.Default.DevCallResult));

    /// Makes `out`'s folder and the folder for kept replies, and writes the call's reservation to `out`, so a call is
    /// sent only once its reply has somewhere it can be written.
    internal static void PrepareOutput(string @out, string keep, string? job, string call)
    {
        try
        {
            System.IO.Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(@out))!);
            var note = new JSONValue.Object(new() { ["state"] = "reserved", ["job"] = job ?? "", ["call"] = call }).CompactText;
            AtomicFile.Write(@out, Encoding.UTF8.GetBytes(note));
        }
        catch (Exception error)
        {
            throw new Failure.Output($"the reply can't be written to {@out}: {error.Message}");
        }
        try
        {
            System.IO.Directory.CreateDirectory(keep);
            var probe = Path.Combine(keep, $".write-check-{call}");
            File.WriteAllBytes(probe, []);
            File.Delete(probe);
        }
        catch (Exception error)
        {
            throw new Failure.Output($"the folder for replies that can't be saved, {keep}, can't be written: {error.Message}");
        }
    }

    /// What `Run` wrote.
    public sealed record Result
    {
        public string? Job { get; set; }
        [JsonRequired] public string Model { get; set; } = "";
        [JsonRequired] public string Text { get; set; } = "";
        [JsonRequired] public string StopReason { get; set; } = "";
        [JsonRequired] public Usage Usage { get; set; } = new();
        [JsonRequired] public double CostUSD { get; set; }
        [JsonRequired] public double WorstCaseUSD { get; set; }
        [JsonRequired] public double SpentBeforeUSD { get; set; }
        [JsonRequired] public double SpentAfterUSD { get; set; }
        [JsonRequired] public double CapUSD { get; set; }
        public double? FirstTokenSeconds { get; set; }
        [JsonRequired] public double TotalSeconds { get; set; }

        public Result(
            string? job, string model, string text, string stopReason, Usage usage, double costUSD, double worstCaseUSD, double spentBeforeUSD,
            double spentAfterUSD, double capUSD, double? firstTokenSeconds, double totalSeconds)
        {
            Job = job; Model = model; Text = text; StopReason = stopReason; Usage = usage; CostUSD = costUSD; WorstCaseUSD = worstCaseUSD;
            SpentBeforeUSD = spentBeforeUSD; SpentAfterUSD = spentAfterUSD; CapUSD = capUSD; FirstTokenSeconds = firstTokenSeconds;
            TotalSeconds = totalSeconds;
        }

        [JsonConstructor] internal Result() { }
    }

    /// Checks the cap, reserves the call's worst case in the ledger, sends the job and settles its cost. The ledger is
    /// locked from the check to the settling, so two runs at once can't both pass the same check.
    ///
    /// - Parameters:
    ///   - hasKey: whether a key is present; with none the call is never built.
    ///   - out: where the reply goes. Its folder is made and written to before the call is sent, or nothing is sent. If
    ///     writing the reply there still fails, the reply is kept in `KeptReplies(ledger)` under the call's id,
    ///     and `Failure.ReplyNotSaved` says where: a paid reply is never dropped.
    ///   - makeModel: builds the client, reading the key as the app does. Called only once every check has passed.
    public static async Task<Result> Run(
        Job job, string ledger, double capUSD, bool hasKey, string? @out, Func<DateTimeOffset>? now, Func<IChatModel> makeModel)
    {
        now ??= () => DateTimeOffset.UtcNow;
        if (capUSD > CeilingUSD + 1e-9) throw new Failure.CapAboveCeiling(capUSD);
        var request = Request(job);
        var worst = WorstCaseOf(request, now());
        if (!hasKey) throw new Failure.NoKey(job.ModelProvider is { } provider ? RawEnum.Of(provider) : "the provider");
        using var @lock = new LedgerLock(ledger);
        var entries = Entries(ledger);
        if (entries.FirstOrDefault(e => e.State == "settled" && e.CostUSD > e.WorstCaseUSD + 1e-9) is { } broken)
            throw new Failure.BoundBroken(broken.Job ?? broken.Call ?? "a call");
        var before = Spent(entries);
        if (!(before + worst.CostUSD <= capUSD + 1e-9)) throw new Failure.OverCap(before, worst.CostUSD, capUSD);
        var call = Guid.NewGuid().ToString().ToUpperInvariant();
        var keep = KeptReplies(ledger);
        if (@out is not null) PrepareOutput(@out, keep, job.Id, call);
        var model = makeModel();
        Append(new Entry(now(), job.Id, call, "reserved", job.Model, null, worst.CostUSD, worst.CostUSD, "worst case, before sending"), ledger);
        ChatCompletion completion;
        try
        {
            completion = await model.Complete(request).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            Append(new Entry(now(), job.Id, call, "settled", job.Model, null, worst.CostUSD, worst.CostUSD,
                "worst case: the call failed after it was sent", error: Redacted(error.Message)), ledger);
            if (@out is not null) { try { File.Delete(@out); } catch { } }
            throw;
        }
        // The higher of the two prices when the reply names another model than the job: never read a cost short.
        var replyModel = completion.Model.Length == 0 ? job.Model : completion.Model;
        var prices = new[] { Pricing.Cost(completion.Usage, replyModel, now()), Pricing.Cost(completion.Usage, job.Model, now()) }
            .Where(p => p is not null).Select(p => p!.Value).ToList();
        double? priced = prices.Count == 0 ? null : prices.Max();
        var cost = Math.Max(priced ?? worst.CostUSD, 0);
        Append(new Entry(now(), job.Id, call, "settled", replyModel, completion.Usage, cost, worst.CostUSD,
            priced is null ? "worst case: the reply's model has no price" : "usage at list prices", RawEnum.Of(completion.StopReason)), ledger);
        var result = new Result(
            job.Id, completion.Model, completion.Text, RawEnum.Of(completion.StopReason), completion.Usage, cost, worst.CostUSD, before,
            before + cost, capUSD, completion.TimeToFirstToken, completion.TotalTime);
        if (@out is not null) Save(result, @out, keep, call);
        return result;
    }

    public static Task<Result> Run(Job job, string ledger, bool hasKey, Func<IChatModel> makeModel, double capUSD = DefaultCapUSD, string? @out = null) =>
        Run(job, ledger, capUSD, hasKey, @out, null, makeModel);

    /// Writes a paid reply to `out`; if that fails, keeps it under the call's id beside the ledger, and says where.
    internal static void Save(Result result, string @out, string keep, string call)
    {
        var data = Encoded(result);
        try
        {
            AtomicFile.Write(@out, data);
        }
        catch (Exception failed)
        {
            var kept = Path.Combine(keep, $"{call}.json");
            try
            {
                System.IO.Directory.CreateDirectory(keep);
                AtomicFile.Write(kept, data);
            }
            catch
            {
                throw new Failure.ReplyNotSaved(@out, failed.Message, null, Encoding.UTF8.GetString(data));
            }
            throw new Failure.ReplyNotSaved(@out, failed.Message, kept, null);
        }
    }

    /// An error's text with anything shaped like a key or a key parameter cut out, for the ledger and the terminal. The
    /// clients send keys in headers, which errors don't print; this is the second guard.
    public static string Redacted(string text)
    {
        var @out = text;
        foreach (var pattern in new[] { @"sk-[A-Za-z0-9_\-]{8,}", @"AIza[0-9A-Za-z_\-]{16,}", @"gsk_[A-Za-z0-9]{8,}",
                                        @"(?i)(key|token|authorization)([""']?\s*[:=]\s*[""']?)[^\s""'&,}]+" })
        {
            var template = pattern.StartsWith("(?i)", StringComparison.Ordinal) ? "$1$2[redacted]" : "[redacted]";
            @out = Regex.Replace(@out, pattern, template);
        }
        return @out;
    }

    internal static void Append(Entry entry, string ledger)
    {
        var line = SwiftJSON.PrettySorted(JsonSerializer.SerializeToUtf8Bytes(entry, SessionJson.Default.DevCallEntry));
        // One line per entry, sorted keys: the pretty printer's text, collapsed.
        var compact = JSONValue.Parse(line).CompactText + "\n";
        try
        {
            using var handle = new FileStream(ledger, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            handle.Seek(0, SeekOrigin.End);
            var bytes = Encoding.UTF8.GetBytes(compact);
            handle.Write(bytes, 0, bytes.Length);
            handle.Flush(true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new Failure.Ledger($"can't open {ledger} to append");
        }
    }
}

/// An exclusive lock on the ledger, held from the cap check to the append. It is a file beside the ledger: on Windows a lock on
/// the ledger itself would stop the ledger being read.
internal sealed class LedgerLock : IDisposable
{
    private readonly FileStream handle;

    public LedgerLock(string ledger)
    {
        try
        {
            System.IO.Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ledger))!);
            // The ledger exists from here on, as `open(O_CREAT)` makes it.
            using (new FileStream(ledger, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite)) { }
        }
        catch (Exception)
        {
            throw new DevCall.Failure.Ledger($"can't open {ledger}");
        }
        var path = ledger + ".lock";
        FileStream? opened = null;
        for (var tries = 0; tries < 6000 && opened is null; tries++)
        {
            try
            {
                opened = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                Thread.Sleep(10);
            }
            catch (Exception)
            {
                throw new DevCall.Failure.Ledger($"can't lock {ledger}");
            }
        }
        handle = opened ?? throw new DevCall.Failure.Ledger($"can't lock {ledger}");
    }

    public void Dispose() => handle.Dispose();
}
