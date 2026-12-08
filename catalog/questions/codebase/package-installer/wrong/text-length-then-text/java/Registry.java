import java.util.ArrayList;
import java.util.Comparator;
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
    private final Map<String, TreeMap<Version, Release>> byName = new HashMap<>();
    private final Map<String, List<Release>> newestFirst = new HashMap<>(); // dropped when the package gets a release

    /** Adds a release. Publishing a version that is already there replaces what it requires. */
    void publish(String name, String version, String requires) {
        Version number = Version.parse(version);
        byName.computeIfAbsent(name, n -> new TreeMap<>()).put(number, new Release(name, number, Requirement.parseAll(requires)));
        newestFirst.remove(name);
    }

    /** Every release of the package, highest version first. */
    List<Release> releases(String name) {
        List<Release> order = newestFirst.get(name);
        if (order == null) {
            TreeMap<Version, Release> releases = byName.get(name);
            order = releases == null ? new ArrayList<>() : new ArrayList<>(releases.values());
            order.sort(Comparator.comparing((Release r) -> r.version.toString().length()).thenComparing(r -> r.version.toString()).reversed());
            newestFirst.put(name, order);
        }
        return order;
    }

    /** The release of the package with the highest version the range accepts, or null. */
    Release highest(String name, Range wanted) {
        for (Release release : releases(name)) {
            if (wanted.accepts(release.version)) return release;
        }
        return null;
    }

    int size() {
        int size = 0;
        for (TreeMap<Version, Release> releases : byName.values()) size += releases.size();
        return size;
    }
}
