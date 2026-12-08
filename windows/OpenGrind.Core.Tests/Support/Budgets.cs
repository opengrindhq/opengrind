namespace OpenGrind.Core.Tests;

/// Speed budgets: how fast something is on this machine, not whether it is right. A busy machine breaks them by definition, so they
/// are checked only when `OPENGRIND_BUDGETS=1`, which `jobs/local/local.sh budgets` sets to run them one at a time on an idle machine
/// (docs/mac/testing.md). Everywhere else the work still runs and its checks of behaviour still hold; only the timing is not judged.
///
/// A test that is only a budget is `[Fact(Skip = "a speed budget: jobs/local/local.sh budgets runs it", SkipUnless = nameof(On), SkipType = typeof(Budgets))]`
/// (Swift's `.enabled(if: Budgets.on, ...)`).
public static class Budgets
{
    public static bool On => Environment.GetEnvironmentVariable("OPENGRIND_BUDGETS") == "1";

    /// A speed budget: recorded as a failure only under `On`.
    public static void WithinBudget(bool holds, Func<string> message)
    {
        if (!On || holds) return;
        Assert.Fail($"Over budget: {message()}");
    }

    public static void WithinBudget(bool holds, string message) => WithinBudget(holds, () => message);
}
