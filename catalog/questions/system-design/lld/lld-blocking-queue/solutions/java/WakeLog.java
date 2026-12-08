import java.util.ArrayList;
import java.util.List;

/** The lines for threads woken since they were last read. */
class WakeLog {
    private final List<String> lines = new ArrayList<>();

    void add(String line) {
        lines.add(line);
    }

    List<String> drain() {
        List<String> out = new ArrayList<>(lines);
        lines.clear();
        return out;
    }
}
