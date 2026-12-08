import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.Deque;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.StringJoiner;

/**
 * What is installed: at most one release of each package, which ones were asked for by name, and how many installed
 * releases require each package. A release is removed once nothing asks for it.
 */
final class Installed {
    private final Map<String, Release> releases = new HashMap<>();
    private final Set<String> askedFor = new HashSet<>();           // names an install named itself
    private final Map<String, Integer> neededBy = new HashMap<>();  // name -> how many installed releases require it

    /** The installed release of the package, or null. */
    Release find(String name) {
        return releases.get(name);
    }

    void add(Release release) {
        releases.put(release.name, release);
        for (Requirement requirement : release.requires) neededBy.merge(requirement.name, 1, Integer::sum);
    }

    void askFor(String name) {
        askedFor.add(name);
    }

    /** Stops asking for the package, then removes every release nothing asks for or requires any more. */
    List<Release> remove(String name) {
        List<Release> removed = new ArrayList<>();
        if (!askedFor.remove(name)) return removed;
        Set<String> needed = new HashSet<>();
        Deque<String> stack = new ArrayDeque<>(askedFor);
        while (!stack.isEmpty()) {
            String next = stack.pop();
            if (!needed.add(next)) continue;
            for (Requirement requirement : releases.get(next).requires) stack.push(requirement.name);
        }
        for (Release release : new ArrayList<>(releases.values())) {
            if (!needed.contains(release.name)) {
                releases.remove(release.name);
                removed.add(release);
            }
        }
        return removed;
    }

    List<Release> releases() {
        return new ArrayList<>(releases.values());
    }

    int size() {
        return releases.size();
    }
}

/** The installer the tests call: publish releases, install and remove packages, list what is installed. */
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
        installed.askFor(request.name);
        return labels(order);
    }

    /** Removes the package, if an install named it, and everything only it needed. Returns what went, by name. */
    public String remove(String name) {
        List<Release> removed = installed.remove(name.strip());
        removed.sort(Comparator.comparing((Release release) -> release.name));
        return labels(removed);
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
