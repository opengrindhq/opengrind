// The first screen's part of the Mac's HomeTests. What the window shows and what `CompleteOnboarding` keeps need the app model, which builds with
// WinUI only.
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public sealed class FirstLaunchTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("first-launch-").FullName;

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void WhatIsChosenIsKeptInTheOrderOffered()
    {
        var chosen = new Preparing();
        chosen.Toggle("ml");
        chosen.Toggle("swe");
        Assert.Equal(["swe", "ml"], chosen.Choices);
        Assert.False(chosen.IsComplete, "the years are still to be said");
        chosen.Years = "3-5";
        Assert.True(chosen.IsComplete);
        chosen.Toggle("swe");
        chosen.Toggle("ml");
        Assert.Empty(chosen.Choices);
        Assert.False(chosen.IsComplete, "the years alone don't start it");
    }

    /// The screen works on a copy of the settings' own: leaving it without Start must change nothing.
    [Fact]
    public void ChoosingOnACopyLeavesTheOriginal()
    {
        var kept = new Preparing { Choices = ["swe"], Years = "3-5" };
        var chosen = kept with { };
        chosen.Toggle("ml");
        chosen.Years = "10";
        Assert.Equal(["swe"], kept.Choices);
        Assert.Equal("3-5", kept.Years);
    }

    [Fact]
    public void SomeoneWhoClosedTheOldWelcomeIsNotAskedAgain()
    {
        // As a version from before the first screen wrote it.
        File.WriteAllText(Path.Combine(folder, "defaults.json"), """
            {
              "onboardingDone": true,
              "showSidebar": true,
              "showTopics": false,
              "solutionLanguage": "python",
              "thinkFirst": false,
              "exploreSubjects": {},
              "recentPlaces": []
            }
            """);
        Assert.True(LocalDefaults.Load(folder).OnboardingDone);
    }

    [Fact]
    public void ANewInstallIsAskedOnceAndTheAnswerIsKept()
    {
        var defaults = LocalDefaults.Load(folder);
        Assert.False(defaults.OnboardingDone);
        defaults.OnboardingDone = true;
        defaults.Save();
        Assert.True(LocalDefaults.Load(folder).OnboardingDone);
    }
}
