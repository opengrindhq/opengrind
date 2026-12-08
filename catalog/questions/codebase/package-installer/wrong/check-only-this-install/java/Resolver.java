import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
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

/**
 * Working out what one install needs: a release for each package, in an order that installs requirements first.
 *
 * The walk is depth first, in the order requirements are listed, with an explicit stack: a chain of any length fits.
 */
final class Resolver {
    /** A release on the path, and the index of its next requirement. */
    private static final class Step {
        final Release release;
        int next;

        Step(Release release) {
            this.release = release;
        }
    }

    private final Registry registry;
    private final Installed installed;
    private final Map<String, Release> chosen = new HashMap<>();   // name -> the release chosen for it in this install
    private final Deque<Step> path = new ArrayDeque<>();           // outermost last
    private final Set<String> onPath = new HashSet<>();
    private final List<Release> order = new ArrayList<>();         // the releases to install, requirements first

    private Resolver(Registry registry, Installed installed) {
        this.registry = registry;
        this.installed = installed;
    }

    /**
     * The releases that `request` adds, each after every release it requires.
     *
     * A package already installed, or already chosen for this install, is never chosen again, and every later
     * requirement of it must accept its version. Throws InstallError when a package has no release the range
     * accepts, when a range doesn't accept the version already chosen, or when a package requires itself.
     */
    static List<Release> planInstall(Registry registry, Installed installed, Requirement request) throws InstallError {
        Resolver plan = new Resolver(registry, installed);
        plan.visit(request, null);
        while (!plan.path.isEmpty()) {
            Step top = plan.path.peek();
            if (top.next < top.release.requires.size()) {
                plan.visit(top.release.requires.get(top.next++), top.release);
            } else {
                plan.path.pop();
                plan.onPath.remove(top.release.name);
                plan.order.add(top.release);
            }
        }
        return plan.order;
    }

    /** Chooses a release for one requirement and puts it on the path; its requirements come next. */
    private void visit(Requirement need, Release wantedBy) throws InstallError {
        if (onPath.contains(need.name)) {
            List<String> names = new ArrayList<>();
            path.descendingIterator().forEachRemaining(step -> names.add(step.release.name));
            List<String> loop = new ArrayList<>(names.subList(names.indexOf(need.name), names.size()));
            loop.add(need.name);
            throw new InstallError("cycle: " + String.join(" > ", loop));
        }
        Release have = chosen.containsKey(need.name) ? chosen.get(need.name) : installed.find(need.name);
        if (have != null) {
            if (chosen.containsKey(need.name) && !need.wanted.accepts(have.version)) {
                throw new InstallError("conflict: " + need + forWhom(wantedBy) + ", have " + have.label());
            }
            return;
        }
        Release release = registry.highest(need.name, need.wanted);
        if (release == null) throw new InstallError("missing: " + need + forWhom(wantedBy));
        chosen.put(need.name, release);
        onPath.add(need.name);
        path.push(new Step(release));
    }

    /** Who asked, for an error message: nothing for the package named in the install itself. */
    private static String forWhom(Release wantedBy) {
        return wantedBy == null ? "" : " for " + wantedBy.label();
    }
}
