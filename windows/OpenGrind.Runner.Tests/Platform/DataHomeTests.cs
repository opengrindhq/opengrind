namespace OpenGrind.Runner.Tests;

/// Where a PC's files go: its own folder, or an installed package's real `LocalState`.
public class DataHomeTests
{
    [Fact]
    public void WithNoPackageItIsTheFolderUnderLocalAppData() =>
        Assert.Equal(Path.Combine(@"C:\Users\ada\AppData\Local", "OpenGrind"), DataHome.Resolve(null, @"C:\Users\ada\AppData\Local"));

    [Fact]
    public void WithAPackageItIsThePackagesLocalStateNotTheRedirectedFolder()
    {
        var home = DataHome.Resolve("OpenGrind_abc123", @"C:\Users\ada\AppData\Local");
        Assert.Equal(Path.Combine(@"C:\Users\ada\AppData\Local", "Packages", "OpenGrind_abc123", "LocalState"), home);
        Assert.DoesNotContain("LocalCache", home);
    }

    [Fact]
    public void ABlankFamilyNameIsNoPackage() =>
        Assert.EndsWith("OpenGrind", DataHome.Resolve("", "/x"));

    [Fact]
    public void ThisProcessHasNoPackage() =>
        Assert.EndsWith("OpenGrind", DataHome.Root);
}
