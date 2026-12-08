using OpenGrind.Session;

namespace OpenGrind.App;

/// One API key's field on the first-run and Settings screens: what is stored (masked), where it came from, paste → credential store → verify, and
/// remove.
///
/// The key's value never leaves this object except into the credential store and the verification request; the screen only ever shows
/// `APIKeyStore.Masked`.
public sealed class APIKeyController : Observable
{
    public abstract record StatusType
    {
        private StatusType() { }
        public sealed record Unknown : StatusType;
        public sealed record Missing : StatusType;
        /// A key is available; `Masked` is safe to show.
        public sealed record Present(string Masked, APIKeySource Source) : StatusType;
        public sealed record Verifying : StatusType;
        public sealed record Valid(string Masked, APIKeySource Source) : StatusType;
        public sealed record Rejected(string Why) : StatusType;
        /// Couldn't tell (offline, an outage); the key is stored and may be fine.
        public sealed record Inconclusive(string Why) : StatusType;
        public sealed record Failed(string Why) : StatusType;
    }

    public APIKeyAccount Account { get; }
    private StatusType status = new StatusType.Unknown();
    public StatusType Status
    {
        get => status;
        private set => Set(ref status, value);
    }

    /// The paste field. Cleared after saving.
    private string draft = "";
    public string Draft
    {
        get => draft;
        set => Set(ref draft, value);
    }

    /// Whether a key was known to be stored when the last step failed. A failed save or Remove leaves it where it was.
    private bool keyOutlivedFailure;

    private readonly APIKeyStore keys;
    /// Whether a key is stored, as last seen; null until looked at, and again after a save or a remove. Kept so screens that ask on every redraw
    /// don't go to the credential store each time.
    private bool? storedCache;
    private readonly APIKeyVerifier? verifier;

    public APIKeyController(APIKeyAccount account, APIKeyStore keys, APIKeyVerifier? verifier = null)
    {
        Account = account;
        this.keys = keys;
        // Every model provider's key can be checked; a custom server is checked with Test connection, at its own address.
        this.verifier = APIKeyVerifier.CanVerify(account) ? verifier ?? new APIKeyVerifier() : null;
    }

    public bool CanVerify => verifier is not null;

    /// Shows what is stored without reading the key itself.
    public void Refresh()
    {
        storedCache = null;
        try
        {
            var summary = keys.Summary(Account);
            storedCache = summary is not null;
            Status = summary is { } found ? new StatusType.Present(found.Masked ?? "••••••••", found.Source) : new StatusType.Missing();
        }
        catch (Exception error) { Fail(error); }
    }

    /// Stores the pasted key in the credential store, then checks it with one free request.
    public async Task Save()
    {
        var pasted = Draft.Trim();
        if (pasted.Length == 0) return;
        try
        {
            keys.SetKey(pasted, Account);
            KeyChanges += 1;
            storedCache = null;
            Draft = "";
        }
        catch (Exception error)
        {
            Fail(error);
            return;
        }
        Refresh();
        await Verify();
    }

    /// Checks the key in use (environment or credential store).
    public async Task Verify()
    {
        if (verifier is null) return;
        string key;
        APIKeySource source;
        try
        {
            if (keys.Key(Account) is not { } found || keys.Source(Account) is not { } from)
            {
                Status = new StatusType.Missing();
                return;
            }
            key = found;
            source = from;
        }
        catch (Exception error)
        {
            Fail(error);
            return;
        }
        Status = new StatusType.Verifying();
        Status = await verifier.Verify(key, Account) switch
        {
            ClaudeKeyVerifier.Result.Valid => new StatusType.Valid(APIKeyStore.Masked(key), source),
            ClaudeKeyVerifier.Result.Rejected r => new StatusType.Rejected(r.Status == 0 ? r.Message : $"HTTP {r.Status}: {r.Message}"),
            ClaudeKeyVerifier.Result.Inconclusive i => new StatusType.Inconclusive(i.Message),
            _ => new StatusType.Inconclusive("No answer."),
        };
    }

    /// What Start's check found.
    public enum StartCheck { Accepted, Refused, Unreached, Unchecked }

    /// Start's check: the provider's free request, given `timeout`. A key the provider refuses (401 or 403) is marked rejected; a key it accepts is
    /// marked valid. An answer that never comes, or one that settles nothing, leaves the status as it was, so a key known to be good this run never
    /// turns into "couldn't verify" on a slow network.
    public async Task<StartCheck> CheckAtStart(APIKeyVerifier? other = null, TimeSpan? timeout = null)
    {
        if (!CanVerify || (other ?? verifier) is not { } checker) return StartCheck.Unchecked;
        string key;
        APIKeySource source;
        try
        {
            if (keys.Key(Account) is not { } found || keys.Source(Account) is not { } from) return StartCheck.Unchecked;
            key = found;
            source = from;
        }
        catch { return StartCheck.Unchecked; }
        var asking = checker.Verify(key, Account);
        var finished = await Task.WhenAny(asking, Task.Delay(timeout ?? TimeSpan.FromSeconds(5)));
        if (finished != asking) return StartCheck.Unreached;
        switch (await asking)
        {
            case ClaudeKeyVerifier.Result.Valid:
                Status = new StatusType.Valid(APIKeyStore.Masked(key), source);
                return StartCheck.Accepted;
            case ClaudeKeyVerifier.Result.Rejected r:
                Status = new StatusType.Rejected(r.Status == 0 ? r.Message : $"HTTP {r.Status}: {r.Message}");
                return StartCheck.Refused;
            default:
                return StartCheck.Unreached;
        }
    }

    /// Bumped whenever this controller saves or removes the key, so a check remembered for one key is never used for the next.
    public int KeyChanges { get; private set; }

    public void Remove()
    {
        try
        {
            keys.DeleteKey(Account);
            KeyChanges += 1;
            storedCache = null;
        }
        catch (Exception error)
        {
            Fail(error);
            return;
        }
        Refresh();
    }

    /// Whether a key is stored (the environment or the credential store), seen without reading it. Looked up once, then kept until this controller
    /// saves, removes or refreshes: every screen saves and removes through it.
    public bool IsKeyStored
    {
        get
        {
            if (storedCache is { } cached) return cached;
            var found = keys.HasKey(Account);
            storedCache = found;
            return found;
        }
    }

    private void Fail(Exception error)
    {
        keyOutlivedFailure = HasKey;
        Status = new StatusType.Failed(error.Message);
    }

    /// Why the last step didn't work, for screens that show the status some other way until something goes wrong.
    public string? Failure => Status is StatusType.Failed failed ? failed.Why : null;

    /// One line for the screen.
    public string Summary => Status switch
    {
        StatusType.Unknown => "Checking…",
        StatusType.Missing => "No key",
        StatusType.Present p => $"{p.Masked} · {Describe(p.Source)}",
        StatusType.Verifying => "Verifying…",
        StatusType.Valid v => $"{v.Masked} · {Describe(v.Source)} · verified",
        StatusType.Rejected r => $"Rejected: {r.Why}",
        StatusType.Inconclusive i => $"Stored, but couldn't verify it: {i.Why}",
        StatusType.Failed f => f.Why,
        _ => "",
    };

    public bool HasKey => Status switch
    {
        StatusType.Present or StatusType.Valid or StatusType.Inconclusive => true,
        StatusType.Failed => keyOutlivedFailure,
        _ => false,
    };

    /// Where the key stands, for screens that say it in words (`APIKeyEntry`, the start screen).
    public enum KeyStateType
    {
        /// Not looked at yet, or being checked.
        Checking,
        Missing,
        /// Saved, not checked this launch.
        Saved,
        /// Saved and accepted this launch.
        Verified,
        /// Saved, but the check couldn't tell (offline, an outage): it may be fine.
        Unverified,
        /// Saved, and refused when checked.
        Rejected,
        /// The credential store wouldn't save, read or remove it.
        Failed,
    }

    public KeyStateType KeyState => Status switch
    {
        StatusType.Unknown or StatusType.Verifying => KeyStateType.Checking,
        StatusType.Missing => KeyStateType.Missing,
        StatusType.Present => KeyStateType.Saved,
        StatusType.Valid => KeyStateType.Verified,
        StatusType.Inconclusive => KeyStateType.Unverified,
        StatusType.Rejected => KeyStateType.Rejected,
        _ => KeyStateType.Failed,
    };

    /// A key is there and nothing says it's wrong: accepted, or saved and not checked this launch. One that couldn't be checked is not shown as
    /// done: nothing has said it works.
    public bool LooksGood => KeyState is KeyStateType.Verified or KeyStateType.Saved;

    /// The line under a key field, in plain words, with how it should read and the system's words for a tooltip.
    public sealed record StatusLineType(string Text, StatusLineType.ToneType Tone, string? Detail = null)
    {
        public enum ToneType { Neutral, Positive, Warning, Negative }
    }

    public StatusLineType StatusLine
    {
        get
        {
            var service = Account.Provider == ModelProvider.Custom ? "The server" : Account.Provider.DisplayName;
            switch (Status)
            {
                case StatusType.Unknown: return new("Checking…", StatusLineType.ToneType.Neutral);
                case StatusType.Verifying: return new("Checking the key…", StatusLineType.ToneType.Neutral);
                case StatusType.Missing: return new("No key saved yet.", StatusLineType.ToneType.Neutral);
                case StatusType.Present p:
                    return new(p.Source == APIKeySource.Environment ? $"{p.Masked}, from the environment." : $"Saved: {p.Masked}.", StatusLineType.ToneType.Neutral);
                case StatusType.Valid v: return new($"Saved and working: {v.Masked}.", StatusLineType.ToneType.Positive);
                case StatusType.Inconclusive i:
                    return new("Saved. Couldn't check it now; it's checked again when a session starts.", StatusLineType.ToneType.Warning, i.Why);
                case StatusType.Rejected r:
                    return new($"{service} didn't accept this key. Check you copied all of it, or make a new one.", StatusLineType.ToneType.Negative, r.Why);
                case StatusType.Failed f:
                    return new("The credential store didn't let OpenGrind use the key. Try again.", StatusLineType.ToneType.Negative, f.Why);
                default: return new("", StatusLineType.ToneType.Neutral);
            }
        }
    }

    public bool IsEnvironmentOverride => Status is StatusType.Present { Source: APIKeySource.Environment } or StatusType.Valid { Source: APIKeySource.Environment };

    private static string Describe(APIKeySource source) => source == APIKeySource.Keychain ? "in the Credential Manager" : "from the environment";
}
