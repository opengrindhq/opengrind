import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** One published version of a package, and what it requires. */
final class Release {
    final String name;                  // such as "log"
    final Version version;
    final List<Requirement> requires;   // in the order listed

    Release(String name, Version version, List<Requirement> requires) {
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

/** The registry: every release anyone has published, kept by package name. */
final class Registry {
    private final List<Release> all = new ArrayList<>();

    /** Adds a release. Publishing a version that is already there replaces what it requires. */
    void publish(String name, String version, String requires) {
        Release release = new Release(name, Version.parse(version), Requirement.parseAll(requires));
        for (int i = 0; i < all.size(); i++) {
            Release old = all.get(i);
            if (old.name.equals(name) && old.version.equals(release.version)) {
                all.set(i, release);
                return;
            }
        }
        all.add(release);
    }

    /** Every release of the package, highest version first. */
    List<Release> releases(String name) {
        List<Release> found = new ArrayList<>();
        for (Release release : all) {
            if (release.name.equals(name)) found.add(release);
        }
        found.sort((x, y) -> y.version.compareTo(x.version));
        return found;
    }

    /** The release of the package with the highest version the range accepts, or null. */
    Release highest(String name, Range wanted) {
        for (Release release : releases(name)) {
            if (wanted.accepts(release.version)) return release;
        }
        return null;
    }

    int size() {
        return all.size();
    }
}
