namespace OpenGrind.Dossier.Tests;

/// What a test needs that a fresh checkout doesn't have (the built catalog, the dev shards, a toolchain). Missing, the tests that need
/// it skip, and the first look prints one line saying what was skipped and the script that makes it, so a green run never hides a
/// quarter of the suite. Under `OPENGRIND_NO_SKIPS=1`, which `jobs/local/local.sh check` sets after making everything, nothing
/// skips: the tests run and fail on what is missing.
internal static class TestInputs
{
    public static readonly bool NoSkips = Environment.GetEnvironmentVariable("OPENGRIND_NO_SKIPS") == "1";
    private static readonly Lock gate = new();
    private static readonly HashSet<string> told = [];

    /// Whether tests needing `what` run: when it is `present`, or always under `NoSkips`.
    public static bool Need(bool present, string what, string run)
    {
        if (present || NoSkips) return true;
        bool first;
        lock (gate) first = told.Add(what);
        if (first) Console.Error.WriteLine($"SKIPPED: the tests that need {what}, for want of it. Run {run} to make it.");
        return false;
    }

    /// Skips the current test when `present` is false, saying what is missing; under `NoSkips` it runs and fails on what is missing.
    public static void Require(bool present, string what, string run)
    {
        if (Need(present, what, run)) return;
        Assert.Skip($"{what} is missing: run {run}");
    }
}
