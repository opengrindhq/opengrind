import java.util.List;
import java.util.Map;

/** One state machine: the current state and the moves allowed from each state. */
class Lifecycle {
    String state;
    private final Map<String, List<String>> moves;

    Lifecycle(String start, Map<String, List<String>> moves) {
        this.state = start;
        this.moves = moves;
    }

    boolean canMoveTo(String next) {
        return moves.getOrDefault(state, List.of()).contains(next);
    }

    boolean moveTo(String next) {
        if (!canMoveTo(next)) return false;
        state = next;
        return true;
    }
}
