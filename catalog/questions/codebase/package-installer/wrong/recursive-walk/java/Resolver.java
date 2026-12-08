import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** Why an install can't go ahead. The message is what install returns. */
class InstallError extends Exception {
    InstallError(String message) {
        super(message);
    }
}

/** Working out what one install needs, by calling itself for each requirement. */
final class Resolver {
    private final Registry registry;
    private final Installed installed;
    private final Map<String, Release> chosen = new HashMap<>();
    private final List<String> path = new ArrayList<>();
    private final Set<String> onPath = new HashSet<>();
    private final List<Release> order = new ArrayList<>();

    private Resolver(Registry registry, Installed installed) {
        this.registry = registry;
        this.installed = installed;
    }

    static List<Release> planInstall(Registry registry, Installed installed, Requirement request) throws InstallError {
        Resolver plan = new Resolver(registry, installed);
        plan.visit(request, null);
        return plan.order;
    }

    private void visit(Requirement need, Release wantedBy) throws InstallError {
        if (onPath.contains(need.name)) {
            List<String> loop = new ArrayList<>(path.subList(path.indexOf(need.name), path.size()));
            loop.add(need.name);
            throw new InstallError("cycle: " + String.join(" > ", loop));
        }
        Release have = chosen.containsKey(need.name) ? chosen.get(need.name) : installed.find(need.name);
        if (have != null) {
            if (!need.wanted.accepts(have.version)) {
                throw new InstallError("conflict: " + need + forWhom(wantedBy) + ", have " + have.label());
            }
            return;
        }
        Release release = registry.highest(need.name, need.wanted);
        if (release == null) throw new InstallError("missing: " + need + forWhom(wantedBy));
        chosen.put(need.name, release);
        onPath.add(need.name);
        path.add(need.name);
        for (Requirement requirement : release.requires) visit(requirement, release);
        path.remove(path.size() - 1);
        onPath.remove(need.name);
        order.add(release);
    }

    private static String forWhom(Release wantedBy) {
        return wantedBy == null ? "" : " for " + wantedBy.label();
    }
}
