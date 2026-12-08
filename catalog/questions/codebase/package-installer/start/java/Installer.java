import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.StringJoiner;

/** What is installed: at most one release of each package, in the order installed. */
final class Installed {
    private final List<Release> releases = new ArrayList<>();

    /** The installed release of the package, or null. */
    Release find(String name) {
        for (Release release : releases) {
            if (release.name.equals(name)) return release;
        }
        return null;
    }

    void add(Release release) {
        releases.add(release);
    }

    List<Release> releases() {
        return new ArrayList<>(releases);
    }

    int size() {
        return releases.size();
    }
}

/** The installer the tests call: publish releases, install packages, list what is installed. */
public class Installer {
    private final Registry registry = new Registry();
    private final Installed installed = new Installed();

    /** Adds a release to the registry, such as publish("app", "1.0.0", "log ^1.4, json"). */
    public void publish(String name, String version, String requirements) {
        name = name.strip();
        if (!Requirement.NAME.matcher(name).matches()) throw new IllegalArgumentException("not a package name: '" + name + "'");
        registry.publish(name, version, requirements);
    }

    /** Installs the package and what it requires. Returns what it installed, requirements first, or why not. */
    public String install(String name, String wanted) {
        Requirement request = new Requirement(name.strip(), Range.parse(wanted));
        List<Release> order;
        try {
            order = Resolver.planInstall(registry, installed, request);
        } catch (InstallError e) {
            return e.getMessage();
        }
        for (Release release : order) installed.add(release);
        return labels(order);
    }

    /** Every installed release, by package name. */
    public String installed() {
        List<Release> releases = installed.releases();
        releases.sort(Comparator.comparing((Release release) -> release.name));
        return labels(releases);
    }

    private static String labels(List<Release> releases) {
        StringJoiner text = new StringJoiner(" ");
        for (Release release : releases) text.add(release.label());
        return text.toString();
    }
}
