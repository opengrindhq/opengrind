import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** Knows the approaches and which of them conflict, and builds plans that are safe. */
class Junction {
    /** In the order they are shown. */
    static final List<String> APPROACHES = List.of("N", "S", "E", "W");
    static final Map<String, String> OPPOSITE = Map.of("N", "S", "S", "N", "E", "W", "W", "E");

    boolean knows(String approach) {
        return APPROACHES.contains(approach);
    }

    boolean conflict(String a, String b) {
        return !a.equals(b) && !OPPOSITE.get(a).equals(b);
    }

    List<Phase> defaultPlan() {
        return buildPlan(List.of("N,S", "E,W"));
    }

    /** The phases for these groups, or null if the plan is not allowed. */
    List<Phase> buildPlan(List<String> groups) {
        List<Phase> plan = new ArrayList<>();
        Set<String> seen = new HashSet<>();
        for (String group : groups) {
            List<String> names = List.of(group.split(",", -1));
            for (String name : names) {
                if (!knows(name) || !seen.add(name)) {
                    return null;
                }
            }
            for (String a : names) {
                for (String b : names) {
                    if (conflict(a, b)) {
                        return null;
                    }
                }
            }
            plan.add(new Phase(names));
        }
        return seen.size() == APPROACHES.size() ? plan : null;
    }
}
