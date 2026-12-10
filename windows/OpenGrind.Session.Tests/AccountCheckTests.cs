namespace OpenGrind.Session.Tests;

/// The hourly sync asks what became of the account only while something waits for the server; otherwise once a launch and once a day.
public class AccountCheckTests
{
    [Fact]
    public void APostOrOpenFlagWaits()
    {
        Assert.True(AccountCheck.IsWaiting(["live", "held"], []));
        Assert.True(AccountCheck.IsWaiting(["unsent"], []));
        Assert.False(AccountCheck.IsWaiting(["live", "hidden"], []));
        var open = new LocalQuestionFlag(null, "a", "other", status: LocalQuestionFlag.Open);
        var unsent = new LocalQuestionFlag(null, "b", "other");
        var fixedFlag = new LocalQuestionFlag(null, "c", "other", status: LocalQuestionFlag.Fixed);
        var refused = new LocalQuestionFlag(null, "d", "other", status: LocalQuestionFlag.Refused);
        Assert.True(AccountCheck.IsWaiting([], [fixedFlag, open]));
        Assert.False(AccountCheck.IsWaiting([], [unsent, fixedFlag, refused]));
    }

    [Fact]
    public void DueOnLaunchThenHalfHourlyWhileWaitingElseDaily()
    {
        var now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        Assert.True(AccountCheck.IsDue(null, false, now));
        Assert.False(AccountCheck.IsDue(now.AddSeconds(-1_200), true, now));
        Assert.True(AccountCheck.IsDue(now.AddSeconds(-1_800), true, now));
        Assert.False(AccountCheck.IsDue(now.AddHours(-23), false, now));
        Assert.True(AccountCheck.IsDue(now.AddHours(-24), false, now));
    }
}
