using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace OpenGrind.App.Tests;

/// The MSIX manifest: what the package asks of Windows, kept to what the app needs, and its identity placeholders the maintainer fills in.
/// Windows only: the Mac's counterpart is its Info.plist and entitlements, which `mac/scripts/release.sh` checks.
public class PackageManifestTests
{
    private static readonly string App = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Where())!, "..", "OpenGrind.App"));

    private static string Where([CallerFilePath] string path = "") => path;

    private static XElement Manifest() => XDocument.Load(Path.Combine(App, "Package.appxmanifest")).Root!;

    private static XElement Child(XElement parent, string name) => parent.Elements().Single(e => e.Name.LocalName == name);

    [Fact]
    public void TheVersionIsTheProjectsWithAZeroRevision()
    {
        var project = XDocument.Load(Path.Combine(App, "OpenGrind.App.csproj"));
        var version = project.Descendants("Version").Single().Value;
        Assert.Equal(version + ".0", (string?)Child(Manifest(), "Identity").Attribute("Version"));
    }

    [Fact]
    public void OnlyTheCapabilitiesTheAppNeeds()
    {
        var names = Child(Manifest(), "Capabilities").Elements().Select(e => (string?)e.Attribute("Name")).Order().ToList();
        Assert.Equal(["internetClient", "microphone", "runFullTrust"], names);
    }

    [Fact]
    public void TheVisualCRuntimeIsADependency()
    {
        var dependency = Child(Child(Manifest(), "Dependencies"), "PackageDependency");
        Assert.Equal("Microsoft.VCLibs.140.00.UWPDesktop", (string?)dependency.Attribute("Name"));
    }

    [Fact]
    public void EveryLogoTheManifestNamesIsThereAtEveryScale()
    {
        var elements = Manifest().Descendants().Where(e => e.Name.LocalName is "VisualElements" or "DefaultTile" or "SplashScreen" or "Properties").ToList();
        var paths = elements.SelectMany(e => e.Attributes()).Where(a => a.Value.StartsWith(@"Assets\", StringComparison.Ordinal)).Select(a => a.Value).ToList();
        paths.AddRange(elements.Where(e => e.Name.LocalName == "Properties").Select(e => (string)Child(e, "Logo")));
        Assert.Equal(5, paths.Distinct().Count());
        foreach (var path in paths.Distinct())
        {
            var stem = path.Replace('\\', '/')[..^".png".Length];
            foreach (var scale in new[] { 100, 125, 150, 200, 400 }) Assert.True(File.Exists(Path.Combine(App, $"{stem}.scale-{scale}.png")), $"{stem}.scale-{scale}.png");
        }
    }

    [Fact]
    public void NoSchemeIsDeclaredBecauseGooglesIsTooLongForTheManifest()
    {
        // A scheme's name is at most 39 characters; the Google client's reversed id (formats/server.json) is longer. A packaged app can't register one at run
        // time either (the registry writes stay inside the package), so Google's sign-in answer comes back to a loopback address there (LoopbackRedirect).
        Assert.DoesNotContain(Manifest().Descendants(), e => e.Name.LocalName == "Protocol");
        var server = File.ReadAllText(Path.Combine(App, "..", "..", "formats", "server.json"));
        var id = System.Text.Json.JsonDocument.Parse(server).RootElement.GetProperty("googleClientId").GetString()!;
        Assert.True("com.googleusercontent.apps.".Length + id.Length - ".apps.googleusercontent.com".Length > 39);
    }
}
