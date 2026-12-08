import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Why an install can't go ahead. The message is what install returns. */
class InstallError extends Exception {
    InstallError(String message) {
        super(message);
    }
}

/** Working out what one install needs: a release for each package, in an order that installs requirements first. */
final class Resolver {
    private final Registry registry;
    private final Installed installed;
    private final Map<String, Release> chosen = new HashMap<>();   // name -> the release chosen for it in this install
    private final List<String> path = new ArrayList<>();           // the names being worked on, outermost first
    private final List<Release> order = new ArrayList<>();         // the releases to install, requirements first

    private Resolver(Registry registry, Installed installed) {
        this.registry = registry;
        this.installed = installed;
    }

    /**
     * The releases that `request` adds, each after every release it requires.
     *
     * A package already installed, or already chosen for this install, is never chosen again. Throws InstallError
     * when a package has no release the range accepts, or requires itself through others.
     */
    static List<Release> planInstall(Registry registry, Installed installed, Requirement request) throws InstallError {
        Resolver plan = new Resolver(registry, installed);
        plan.visit(request, null);
        return plan.order;
    }

    /** Chooses a release for one requirement, then for everything it requires, depth first. */
    private void visit(Requirement need, Release wantedBy) throws InstallError {
        if (path.contains(need.name)) {
            List<String> loop = new ArrayList<>(path.subList(path.indexOf(need.name), path.size()));
            loop.add(need.name);
            throw new InstallError("cycle: " + String.join(" > ", loop));
        }
        Release have = chosen.containsKey(need.name) ? chosen.get(need.name) : installed.find(need.name);
        if (have != null) {
            return;
        }
        Release release = registry.highest(need.name, need.wanted);
        if (release == null) throw new InstallError("missing: " + need + forWhom(wantedBy));
        chosen.put(need.name, release);
        path.add(need.name);
        visitRequirements(release);
        path.remove(path.size() - 1);
        order.add(release);
    }

    private void visitRequirements(Release release) throws InstallError {
        for (Requirement requirement : release.requires) visit(requirement, release);
    }

    /** Who asked, for an error message: nothing for the package named in the install itself. */
    private static String forWhom(Release wantedBy) {
        return wantedBy == null ? "" : " for " + wantedBy.label();
    }
}
