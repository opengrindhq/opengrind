namespace OpenGrind.LLM.Tests;

/// Speed budgets: how fast something is on this machine, not whether it is right. A busy machine breaks them by definition, so they are
/// checked only when `OPENGRIND_BUDGETS=1`, which `jobs/local/local.sh budgets` sets to run them one at a time on an idle Mac
/// (docs/mac/testing.md). Everywhere else the work still runs and its checks of behaviour still hold; only the timing is not judged.
internal static class Budgets
{
    public static readonly bool On = Environment.GetEnvironmentVariable("OPENGRIND_BUDGETS") == "1";

    /// A speed budget: recorded as a failure only under `Budgets.On`.
    public static void WithinBudget(bool holds, Func<string> message)
    {
        if (!On || holds) return;
        Assert.Fail($"Over budget: {message()}");
    }
}
