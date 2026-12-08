import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.Map;
import java.util.Set;

/** The table of allowed moves. It only says whether one status may follow another. */
class Workflow {
    static final String START = "todo";

    private final Map<String, Set<String>> moves = new LinkedHashMap<>();

    Workflow() {
        allow("todo", "in-progress");
        allow("in-progress", "todo");
        allow("in-progress", "review");
        allow("review", "in-progress");
        allow("review", "done");
    }

    boolean allow(String from, String to) {
        if (from.isEmpty() || to.isEmpty() || from.equals(to)) return false;
        moves.computeIfAbsent(to, k -> new LinkedHashSet<>());
        return moves.computeIfAbsent(from, k -> new LinkedHashSet<>()).add(to);
    }

    boolean canMove(String from, String to) {
        Set<String> targets = moves.get(from);
        return targets != null && targets.contains(to);
    }
}
