using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// What Settings says about the models, the toolchains and the words of the panes: the logic with no window in it.
public class SettingsPanesTests
{
    /// A language the code runner didn't answer about is neither installed nor missing (decision of 28 Nov).
    [Fact]
    public void ALanguageNotCheckedIsNeitherInstalledNorMissing()
    {
        var report = new ToolchainReport(CodeLanguage.Programming.Select(l => new ToolchainReport.Row(l, Unchecked: l == CodeLanguage.Python, Version: l == CodeLanguage.Python ? null : "x 1")));
        var python = report.Rows[0];
        Assert.Equal(CodeLanguage.Python, python.Language);
        Assert.Equal("Couldn't check just now", python.Detail);
        Assert.Null(python.InstallCommand);
        Assert.DoesNotContain(CodeLanguage.Python, report.Missing);
        Assert.DoesNotContain(CodeLanguage.Python, report.Installed);
        Assert.Contains(CodeLanguage.Python, report.Runnable);
        Assert.False(report.IsComplete);
    }

    /// Until the code runner is on Windows, every language says so: never "Not found" (it may be installed), never a tick.
    [Fact]
    public void WithoutTheRunnerEveryLanguageSaysItIsNotOnWindowsYet()
    {
        var report = ToolchainReport.NotOnWindowsYet();
        Assert.Equal(CodeLanguage.Programming.Length, report.Rows.Count);
        Assert.All(report.Rows, row =>
        {
            Assert.Equal("Not on Windows yet", row.Detail);
            Assert.False(row.IsInstalled);
            Assert.False(row.IsMissing);
            Assert.Null(row.InstallCommand);
        });
        Assert.Empty(report.Runnable);
        Assert.True(report.IsComplete);
    }

    [Fact]
    public void AMissingLanguageOffersACommandToInstallIt()
    {
        var report = new ToolchainReport([new ToolchainReport.Row(CodeLanguage.Python)]);
        Assert.Equal("Not found", report.Rows[0].Detail);
        Assert.StartsWith("winget install", report.Rows[0].InstallCommand);
        Assert.Equal([CodeLanguage.Python], report.Missing);
    }

    [Fact]
    public void TheTalkerCaptionSaysHowThatModelReallyRuns()
    {
        var settings = new OpenGrindSettings();
        // Haiku 5.5 takes thinking off at low effort.
        Assert.Equal("Says every interviewer line, with thinking off for speed.", TalkerCaption.Text(settings));
        // Opus 5.5 can't turn thinking off, so the caption says it thinks first.
        settings.Models.Talker = new RoleModel("claude-opus-5-5", Effort.High);
        Assert.Contains("can't turn thinking off", TalkerCaption.Text(settings));
        Assert.Contains("high effort", TalkerCaption.Text(settings));
        // A server you run is told neither.
        settings.Models.Talker = new RoleModel("qwen3", Effort.Low, ModelProvider.Ollama);
        Assert.Contains("from Ollama (qwen3)", TalkerCaption.Text(settings));
        Assert.Contains("aren't sent", TalkerCaption.Text(settings));
    }

    [Fact]
    public void ASonnetTalkerAtExtraHighRunsAtHighAndTheCaptionSaysSo()
    {
        var settings = new OpenGrindSettings();
        settings.Models.Talker = new RoleModel("claude-sonnet-5-5", Effort.Xhigh);
        var caption = TalkerCaption.Text(settings);
        Assert.Contains("lowest Sonnet 5.5 allows", caption);
        Assert.Contains("doesn't allow extra high effort with thinking off, so it runs at high.", caption);
    }

    [Fact]
    public void ModelNamesAreTheCataloguesOrTheIdItself()
    {
        Assert.Equal("Haiku 5.5", TalkerCaption.ModelName(new RoleModel("claude-haiku-5-5", Effort.Low)));
        Assert.Equal("some-local-model", TalkerCaption.ModelName(new RoleModel("some-local-model", Effort.Low, ModelProvider.Custom)));
    }

    [Fact]
    public void EffortAndClipLengthsAreSaidTheWayTheMacSaysThem()
    {
        Assert.Equal("Extra high", Format.Effort(Effort.Xhigh));
        Assert.Equal("Voice in, text out", Format.Mode(IOMode.VoiceInTextOut));
        Assert.Equal("Demanding", Format.Strictness(Strictness.Demanding));
        Assert.Equal("9.6 s", Format.ClipLength(9.6));
        Assert.Equal("1:24", Format.ClipLength(84));
    }
}
