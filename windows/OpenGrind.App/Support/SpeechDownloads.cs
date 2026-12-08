// Ported whole but for Apple's recogniser, which Windows has no twin of: nothing here asks the system whether a recogniser is installed or installs one,
// so `IsAppleInstalled` is false and `AppleInstalledIfKnown` is a known no. What is a view's own on the Mac (SwiftUI redraws on any change) is
// `PropertyChanged` here, raised on the window's thread: the statuses come from the speech stack on its own threads and are handed over (`onMain`).
using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;
using Model = OpenGrind.Session.ModelManager.Model;

namespace OpenGrind.App;

/// What is on disk and what is downloading, for Settings → Voice and the setup screen: speech models (through the speech stack, with its
/// progress). One for the app (`AppModel.SpeechDownloads`), so a download started in one place shows its progress everywhere.
///
/// It also owns the voice download: the set of models a voice session needs, fetched in the background with one progress for every screen
/// (`Voice`), remembered across launches until it is complete (`ResumeIfAsked`).
public sealed class SpeechDownloads : Observable, IDisposable
{
    private Dictionary<Model, ModelManager.Status> statuses = [];
    public Dictionary<Model, ModelManager.Status> Statuses => statuses;
    private HashSet<Model> downloaded = [];
    public HashSet<Model> Downloaded => downloaded;

    private readonly SpeechStack speech;
    private readonly CancellationTokenSource stopWatching = new();
    /// Runs something on the window's thread, as the model's state is changed there only. Inline where there is no window (tests).
    private readonly Action<Action> onMain;
    /// The latest statuses not yet seen on the window's thread: ticks come many times a second, and only the last one matters.
    private Dictionary<Model, ModelManager.Status>? arrived;
    private readonly Lock gate = new();

    public SpeechDownloads(SpeechStack speech, LocalDefaults defaults, Action<Action>? onMain = null)
    {
        this.speech = speech;
        Defaults = defaults;
        this.onMain = onMain ?? (work => work());
        RefreshDownloaded();
        var updates = speech.ModelStatusUpdates();
        var stop = stopWatching.Token;
        _ = Task.Run(async () =>
        {
            try
            {
                await foreach (var latest in updates.WithCancellation(stop).ConfigureAwait(false)) Deliver(latest);
            }
            catch (OperationCanceledException) { }
        });
    }

    public void Dispose() => stopWatching.Cancel();

    private void Deliver(Dictionary<Model, ModelManager.Status> latest)
    {
        bool first;
        lock (gate)
        {
            first = arrived is null;
            arrived = latest;
        }
        if (first) onMain(Take);
    }

    private void Take()
    {
        Dictionary<Model, ModelManager.Status>? latest;
        lock (gate)
        {
            latest = arrived;
            arrived = null;
        }
        if (latest is null) return;
        // Progress ticks come many times a second: the disk is looked at again only when a model moves to another stage (finished, failed,
        // started), not on every fraction.
        var stageChanged = StagesDiffer(statuses, latest);
        if (!SameStatuses(statuses, latest))
        {
            statuses = latest;
            Changed(nameof(Statuses));
        }
        if (stageChanged) RefreshDownloaded();
        UpdateVoiceProgress();
    }

    private static bool SameStatuses(Dictionary<Model, ModelManager.Status> old, Dictionary<Model, ModelManager.Status> now) =>
        old.Count == now.Count && old.All(pair => now.TryGetValue(pair.Key, out var other) && Equals(pair.Value, other));

    public ModelManager.Status StatusOf(Model model) => statuses.GetValueOrDefault(model) ?? new ModelManager.Status.Idle();
    public bool IsDownloaded(Model model) => downloaded.Contains(model);

    /// Whether there is a file to download for `model` at all (Windows has no export of the other Parakeet models, or of Kokoro).
    public bool IsAvailable(Model model) => speech.IsAvailable(model);

    /// Windows has no recogniser of its own to install: Apple's is the Mac's.
    public bool IsAppleInstalled => false;

    /// Whether Apple's recogniser is installed, or null while the system hasn't been asked yet. The answer is known: no.
    public bool? AppleInstalledIfKnown => IsAppleInstalled;

    /// Whether some model went to another stage between `old` and `new` (a fraction alone isn't one).
    public static bool StagesDiffer(Dictionary<Model, ModelManager.Status> old, Dictionary<Model, ModelManager.Status> @new)
    {
        static int Stage(ModelManager.Status? status) => (status ?? new ModelManager.Status.Idle()) switch
        {
            ModelManager.Status.Idle => 0,
            ModelManager.Status.Downloading => 1,
            ModelManager.Status.Loading => 2,
            ModelManager.Status.Ready => 3,
            _ => 4,
        };
        return old.Keys.Union(@new.Keys).Any(key => Stage(old.GetValueOrDefault(key)) != Stage(@new.GetValueOrDefault(key)));
    }

    /// Whether `recognizer` can transcribe an interview now.
    public bool CanRun(TurnRecognizer recognizer) => recognizer.Model is { } model ? IsDownloaded(model) : IsAppleInstalled;

    /// The recogniser an interview would use with `settings` now (`SpeechStack.Recognizer` decides for real when one starts).
    public RecognizerChoice ExpectedRecognizer(RecognitionSettings settings) => RecognizerChoice.Resolve(settings.Model, CanRun);

    public void RefreshDownloaded()
    {
        var now = Enum.GetValues<Model>().Where(speech.IsDownloaded).ToHashSet();
        if (!now.SetEquals(downloaded))
        {
            downloaded = now;
            Changed(nameof(Downloaded));
        }
    }

    /// Re-reads the disk.
    public Task Refresh()
    {
        RefreshDownloaded();
        return Task.CompletedTask;
    }

    /// Downloads `model` (without loading it), with progress in `StatusOf`. A failure shows there too. A model the voice download is fetching
    /// isn't fetched twice: the speech stack hands both the same download.
    public void Download(Model model)
    {
        if (IsDownloaded(model) || IsDownloading(model)) return;
        _ = Fetch(model);
    }

    private async Task Fetch(Model model)
    {
        try
        {
            await speech.Download(model);
        }
        catch (Exception error)
        {
            Log.Error($"Downloading {RawEnum.Of(model)} failed: {error.Message}");
        }
        RefreshDownloaded();
    }

    public bool IsDownloading(Model model) => StatusOf(model) is ModelManager.Status.Downloading or ModelManager.Status.Loading;

    /// "443 MB", for a Download button.
    public static string Size(Model model) => ByteText(model.ApproximateBytes);

    /// A size as the Mac's file style says it: decimal units, three figures, "443 MB", "1.2 GB".
    public static string ByteText(long bytes)
    {
        if (bytes < 1_000) return bytes == 1 ? "1 byte" : $"{bytes} bytes";
        string[] units = ["KB", "MB", "GB", "TB"];
        var value = bytes / 1_000.0;
        var unit = 0;
        while (value >= 999.5 && unit < units.Length - 1)
        {
            value /= 1_000;
            unit++;
        }
        var figures = value >= 99.5 ? 0 : value >= 9.95 ? 1 : 2;
        var text = Math.Round(value, figures, MidpointRounding.AwayFromZero).ToString("0.##", CultureInfo.InvariantCulture);
        return $"{text} {units[unit]}";
    }

    // The voice download

    /// The voice download as screens show it.
    public abstract record VoiceState
    {
        private VoiceState() { }
        /// Nothing to show: never asked for, or finished a while ago.
        public sealed record Idle : VoiceState;
        public sealed record Downloading(VoiceProgress Progress) : VoiceState;
        /// Just finished; back to `Idle` after `FinishedLinger`.
        public sealed record Finished : VoiceState;
        /// Stopped; `RetryVoice()` carries on.
        public sealed record Failed(DownloadProblem Problem) : VoiceState;
    }

    /// The voice download's progress, weighted by each model's size.
    public sealed record VoiceProgress(double Fraction, long BytesDone, long BytesTotal)
    {
        /// "412 MB of 1.2 GB".
        public string BytesText => $"{ByteText(BytesDone)} of {ByteText(BytesTotal)}";

        /// "34%".
        public string PercentText => $"{(int)Math.Floor(Fraction * 100)}%";
    }

    private VoiceState voice = new VoiceState.Idle();
    public VoiceState Voice
    {
        get => voice;
        private set => Set(ref voice, value);
    }

    private List<Model> voiceModels = [];
    /// The models in the voice download under way or last run, in the order they are fetched.
    public List<Model> VoiceModels
    {
        get => voiceModels;
        private set => Set(ref voiceModels, value);
    }

    /// How far each model got this launch, so progress never goes back (a model that reports none, a retry that starts over).
    private Dictionary<Model, double> voiceFractions = [];
    /// The highest overall fraction shown this run: models added mid-run grow the total, and the bar mustn't go back for it.
    private double voiceHighWater;
    /// Models this run fetches because an earlier launch asked, not the person now: their failures count towards giving up on resuming them
    /// (`ResumeFailuresKey`).
    private HashSet<Model> resumedModels = [];
    private Task? voiceTask;
    private CancellationTokenSource? lingerStop;
    /// How long `Finished` shows before going back to `Idle`.
    public TimeSpan FinishedLinger { get; set; } = TimeSpan.FromSeconds(6);
    public LocalDefaults Defaults { get; }

    /// The run of the voice download, for a test to wait on.
    internal Task? VoiceTask => voiceTask;

    /// Where the models asked for are remembered until they are all on disk.
    public const string AskedDefaultsKey = "voiceDownloadAsked";
    /// How many launches in a row each model failed to resume for a reason other than being offline. At `ResumeGiveUp` it isn't resumed again;
    /// the person can still Retry or ask.
    public const string ResumeFailuresKey = "voiceDownloadResumeFailures";
    public const int ResumeGiveUp = 2;

    public bool IsDownloadingVoice => Voice is VoiceState.Downloading;

    /// Fetches `models` in the background, one at a time, in the order given, without loading them. Asking again while it runs adds what is
    /// new to the run. Remembered until complete, so a quit or a failure carries on at the next launch (`ResumeIfAsked`).
    public void DownloadVoice(List<Model> models)
    {
        // The person asked: these are theirs now, not an earlier launch's, and get a fresh start.
        resumedModels.ExceptWith(models);
        var failures = ResumeFailures(Defaults);
        foreach (var model in models) failures.Remove(RawEnum.Of(model));
        SetFailures(failures);
        StartVoice(models);
    }

    private void StartVoice(List<Model> models)
    {
        var wanted = models.Distinct().ToList();
        Remember(wanted);
        RefreshDownloaded();
        var missing = wanted.Where(m => !IsDownloaded(m)).ToList();
        if (missing.Count == 0)
        {
            ForgetAskedIfComplete();
            // Only when the stopped run has nothing left either: other models may still be missing.
            if (Voice is VoiceState.Failed && voiceModels.All(IsDownloaded)) Voice = new VoiceState.Idle();
            return;
        }
        if (IsDownloadingVoice)
        {
            AddToRun(missing);
            UpdateVoiceProgress();
            return;
        }
        lingerStop?.Cancel();
        // After a failure the run carries on with what it had, so its total stays the same.
        if (Voice is VoiceState.Failed)
        {
            AddToRun(missing);
        }
        else
        {
            VoiceModels = missing;
            voiceFractions = [];
            voiceHighWater = 0;
        }
        Voice = new VoiceState.Downloading(new VoiceProgress(voiceHighWater, 0, 0));
        UpdateVoiceProgress();
        voiceTask = RunVoice();
    }

    private void AddToRun(List<Model> missing)
    {
        var added = missing.Where(m => !voiceModels.Contains(m)).ToList();
        if (added.Count == 0) return;
        voiceModels.AddRange(added);
        Changed(nameof(VoiceModels));
    }

    /// Tries the failed voice download again.
    public void RetryVoice()
    {
        if (Voice is not VoiceState.Failed) return;
        DownloadVoice(voiceModels);
    }

    /// The network came back: a voice download that stopped for want of a connection tries again by itself. Only on a change in the network
    /// path; the words never promise it.
    public void RetryVoiceIfOffline()
    {
        if (Voice is not VoiceState.Failed { Problem.Kind: DownloadFailureKind.Offline }) return;
        StartVoice(voiceModels);
    }

    /// Carries on with a voice download asked for at an earlier launch and not finished, for the models still `needed` with the person's
    /// settings now; the rest are forgotten, and so is a model that failed to resume `ResumeGiveUp` launches in a row. The caller decides
    /// whether this launch may (`LaunchOptions.ResumesDownloads`).
    public bool ResumeIfAsked(List<Model> needed)
    {
        var asked = AskedModels(Defaults);
        if (asked.Count == 0) return false;
        RefreshDownloaded();
        var failures = ResumeFailures(Defaults);
        var given = asked.Where(m => failures.GetValueOrDefault(RawEnum.Of(m)) >= ResumeGiveUp).ToList();
        if (given.Count > 0) Log.Notice($"Not resuming after repeated failures: {string.Join(", ", given.Select(m => RawEnum.Of(m)))}");
        var resume = asked.Where(m => needed.Contains(m) && !IsDownloaded(m) && !given.Contains(m)).ToList();
        SetAsked(resume);
        if (resume.Count == 0) return false;
        Log.Notice($"Carrying on with the voice download: {string.Join(", ", resume.Select(m => RawEnum.Of(m)))}");
        resumedModels = [.. resume];
        StartVoice(resume);
        return true;
    }

    /// Settings now need only `needed`: models asked for and no longer needed are forgotten, and a stopped run drops them, so neither a Retry
    /// nor the next launch fetches them. A run under way finishes as it is.
    public void ForgetAsked(List<Model> needed)
    {
        var asked = AskedModels(Defaults);
        var kept = asked.Where(needed.Contains).ToList();
        if (!kept.SequenceEqual(asked)) SetAsked(kept);
        if (Voice is not VoiceState.Failed) return;
        var left = voiceModels.Where(m => needed.Contains(m) && !IsDownloaded(m)).ToList();
        if (left.Count == 0) Voice = new VoiceState.Idle();
        else if (!left.SequenceEqual(voiceModels)) VoiceModels = left;
    }

    /// The models asked for and not yet known complete.
    public static List<Model> AskedModels(LocalDefaults defaults) =>
        (defaults.Get(AskedDefaultsKey) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(RawEnum.Parse<Model>).OfType<Model>().ToList();

    public static Dictionary<string, int> ResumeFailures(LocalDefaults defaults)
    {
        var failures = new Dictionary<string, int>();
        foreach (var part in (defaults.Get(ResumeFailuresKey) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = part.LastIndexOf(':');
            if (colon > 0 && int.TryParse(part[(colon + 1)..], out var count)) failures[part[..colon]] = count;
        }
        return failures;
    }

    private void SetFailures(Dictionary<string, int> failures) =>
        Defaults.Set(ResumeFailuresKey, failures.Count == 0 ? null : string.Join(",", failures.Select(pair => $"{pair.Key}:{pair.Value}")));

    private void SetAsked(List<Model> models) =>
        Defaults.Set(AskedDefaultsKey, models.Count == 0 ? null : string.Join(",", models.Select(m => RawEnum.Of(m))));

    /// Counts a resumed model's failure (not for being offline), or clears its count once it lands.
    private void NoteResumeOutcome(Model model, DownloadFailureKind? failed)
    {
        var failures = ResumeFailures(Defaults);
        var key = RawEnum.Of(model);
        if (failed is { } kind)
        {
            if (!resumedModels.Contains(model) || kind == DownloadFailureKind.Offline) return;
            failures[key] = failures.GetValueOrDefault(key) + 1;
        }
        else
        {
            if (!failures.Remove(key)) return;
        }
        SetFailures(failures);
    }

    private void Remember(List<Model> models)
    {
        var asked = AskedModels(Defaults);
        foreach (var model in models.Where(m => !asked.Contains(m))) asked.Add(model);
        SetAsked(asked);
    }

    /// Forgets what was asked once all of it is on disk: a call for models already there must not drop others still on their way.
    private void ForgetAskedIfComplete()
    {
        if (!AskedModels(Defaults).All(IsDownloaded)) return;
        SetAsked([]);
    }

    /// One model after another. A missing connection, a full disk or a folder that can't be written stops the run (the next model would fail
    /// the same way); another failure moves on to the next model and is reported at the end.
    private async Task RunVoice()
    {
        // The caller has set the state up; the run itself starts after it returns.
        await Task.Yield();
        DownloadProblem? problem = null;
        var index = 0;
        while (index < voiceModels.Count)
        {
            var model = voiceModels[index];
            index++;
            try
            {
                await speech.Download(model);
                voiceFractions[model] = 1;
                NoteResumeOutcome(model, null);
            }
            catch (Exception error)
            {
                var found = new DownloadProblem(error);
                Log.Error($"Voice download: {RawEnum.Of(model)} stopped ({found.Kind}): {found.Detail}");
                NoteResumeOutcome(model, found.Kind);
                problem ??= found;
                if (found.StopsTheRest) break;
            }
            RefreshDownloaded();
            UpdateVoiceProgress();
        }
        RefreshDownloaded();
        if (problem is not null)
        {
            Voice = new VoiceState.Failed(problem);
            return;
        }
        var left = voiceModels.Where(m => !IsDownloaded(m)).ToList();
        if (left.Count > 0)
        {
            Voice = new VoiceState.Failed(new DownloadProblem(DownloadFailureKind.Other, $"Still missing: {string.Join(", ", left.Select(m => m.DisplayName))}."));
            return;
        }
        ForgetAskedIfComplete();
        Voice = new VoiceState.Finished();
        lingerStop?.Cancel();
        var linger = new CancellationTokenSource();
        lingerStop = linger;
        _ = Linger(FinishedLinger, linger.Token);
    }

    private async Task Linger(TimeSpan linger, CancellationToken token)
    {
        try { await Task.Delay(linger, token); }
        catch (OperationCanceledException) { return; }
        if (!token.IsCancellationRequested && Voice is VoiceState.Finished) Voice = new VoiceState.Idle();
    }

    private void UpdateVoiceProgress()
    {
        if (!IsDownloadingVoice) return;
        var (progress, fractions) = VoiceProgressOf(voiceModels, statuses, downloaded, voiceFractions, voiceHighWater);
        voiceFractions = fractions;
        voiceHighWater = progress.Fraction;
        // Every screen listening to `Voice` redraws on an assignment, so only on a change.
        var state = new VoiceState.Downloading(progress);
        if (!Voice.Equals(state)) Voice = state;
    }

    /// The run's progress and each model's fraction, from the statuses the speech stack reports (the Mac's `voiceProgress`).
    ///
    /// Each model counts for its size. A model on disk, or past its download (loading, ready), counts whole; one downloading counts what it
    /// reports. One that reports no progress (`Downloading(null)`) counts what it had and fills when it lands, so the bar waits rather than
    /// guesses. A fraction never drops below `last`: a retry, or a source that starts its count again, doesn't send the bar back. Nor does
    /// the whole drop below `floor`, the highest shown this run: a model added mid-run grows the total (the bytes say so), the bar holds.
    public static (VoiceProgress Progress, Dictionary<Model, double> Fractions) VoiceProgressOf(
        List<Model> models, Dictionary<Model, ModelManager.Status> statuses, HashSet<Model> downloaded, Dictionary<Model, double> last, double floor = 0)
    {
        var fractions = new Dictionary<Model, double>();
        var done = 0.0;
        long total = 0;
        foreach (var model in models)
        {
            var now = (statuses.GetValueOrDefault(model) ?? new ModelManager.Status.Idle()) switch
            {
                ModelManager.Status.Downloading downloading => downloading.Progress ?? 0,
                ModelManager.Status.Loading or ModelManager.Status.Ready => 1,
                _ => downloaded.Contains(model) ? 1 : 0,
            };
            var fraction = Math.Min(1, Math.Max(Math.Max(now, last.GetValueOrDefault(model)), 0));
            fractions[model] = fraction;
            done += fraction * model.ApproximateBytes;
            total += model.ApproximateBytes;
        }
        var overall = Math.Max(floor, total > 0 ? done / total : 1);
        return (new VoiceProgress(overall, (long)Math.Round(done, MidpointRounding.ToEven), total), fractions);
    }
}

/// Why a download stopped, in plain words, with the system's own words kept for a tooltip.
public sealed record DownloadProblem
{
    public DownloadFailureKind Kind { get; set; }
    /// The system's description, without addresses or outside names: for a tooltip or the log.
    public string Detail { get; set; }

    public DownloadProblem(DownloadFailureKind kind, string detail)
    {
        Kind = kind;
        Detail = detail;
    }

    public DownloadProblem(Exception error) : this(DownloadFailure.Classify(error), Scrubbed(error.Message)) { }

    /// A sentence or two on what happened and what to do.
    public string Message => Kind switch
    {
        DownloadFailureKind.Offline => "No internet connection. Retry when you're online.",
        DownloadFailureKind.DiskFull => "There isn't enough free space on this PC. Free some up, then try again.",
        DownloadFailureKind.CannotSave => "OpenGrind couldn't save the files on this PC. Try again.",
        DownloadFailureKind.Server => "The download server had a problem. Try again in a few minutes.",
        _ => "The download stopped. Try again.",
    };

    /// Whether the next model would fail the same way, so the run stops here.
    public bool StopsTheRest => Kind is DownloadFailureKind.Offline or DownloadFailureKind.DiskFull or DownloadFailureKind.CannotSave;

    /// Error text with web addresses, file paths (each cut to its last part), model repository names and the model host's name taken out: the
    /// app names no outside site, and a tooltip shows no folders.
    public static string Scrubbed(string text)
    {
        text = Regex.Replace(text, @"(?i)(?:https?|file)://\S+", "the server");
        // A Windows path, "C:\Users\jane\AppData\Local\OpenGrind\models\x.bin": a folder's name may have a space in it.
        text = Regex.Replace(text, @"[A-Za-z]:\\(?:[^\\/:*?""<>|\r\n]+\\)*([^\\\s""'“”,;()<>|*?]+)\\?", "$1");
        // A folder name with a space ("Application Support") would end the path early: join it for now.
        const string joiner = "\u0001";
        for (var i = 0; i < 8; i++)
        {
            var joined = Regex.Replace(text, @"(/[^/\s“”""'’]+) ([^/\s“”""'’]+/)", "$1" + joiner + "$2");
            if (joined == text) break;
            text = joined;
        }
        text = Regex.Replace(text, @"(?<![\w.])~?(?:/[^/\s“”""'’,;()]+)+/([^/\s“”""'’,;()]+)/?", "$1");
        text = text.Replace(joiner, " ");
        // "owner/model-name-v2": a repository on the model host.
        text = Regex.Replace(text, @"\b[A-Za-z0-9_.-]+/[A-Za-z0-9_.]*[-0-9][A-Za-z0-9_.-]*", "the model files");
        text = Regex.Replace(text, @"(?i)hugging\s?face|fluid\s?inference", "the model host");
        // A host name with its port, as .NET's connection errors give it: "(example.org:443)".
        return Regex.Replace(text, @"\b(?:[A-Za-z0-9-]+\.)+(?:com|org|net|io|co|dev|ai)(?::\d+)?\b", "the server");
    }
}
