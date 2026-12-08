import java.util.ArrayList;
import java.util.List;

/** Writes down every change of state, oldest first. */
class TransitionLog implements StateListener {
    private final List<String> lines = new ArrayList<>();

    public void changed(long at, String before, String after) {
        lines.add(at + " " + after);
    }

    List<String> snapshot() {
        return new ArrayList<>(lines);
    }
}
