import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/** One published version of a package, and what it requires. */
final class Release {
    final String name;                  // such as "log"
    final String version;               // as shown, such as "1.4.2"
    final List<Requirement> requires;   // in the order listed

    Release(String name, String version, List<Requirement> requires) {
        this.name = name;
        this.version = version;
        this.requires = requires;
    }

    String label() {
        return name + "@" + version;
    }

    @Override
    public String toString() {
        return "Release(" + label() + ")";
    }
}

/** The registry: every release anyone has published. */
final class Registry {
    private final List<Release> releases = new ArrayList<>();

    /** Adds a release. Publishing a version that is already there replaces what it requires. */
    void publish(String name, String version, String requires) {
        Release release = new Release(name, Version.parse(version).toString(), Requirement.parseAll(requires));
        for (int i = 0; i < releases.size(); i++) {
            Release old = releases.get(i);
            if (old.name.equals(name) && old.version.equals(release.version)) {
                releases.set(i, release);
                return;
            }
        }
        releases.add(release);
    }

    /** Every release of the package, in the order published. */
    List<Release> releases(String name) {
        List<Release> found = new ArrayList<>();
        for (Release release : releases) {
            if (release.name.equals(name)) found.add(release);
        }
        return found;
    }

    /** The release of the package with the highest version the range accepts, or null. */
    Release highest(String name, Range wanted) {
        List<Release> matches = new ArrayList<>();
        for (Release release : releases(name)) {
            if (wanted.accepts(Version.parse(release.version))) matches.add(release);
        }
        return matches.stream().max(Comparator.comparing((Release release) -> release.version)).orElse(null);
    }

    int size() {
        return releases.size();
    }
}
