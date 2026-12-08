import java.util.ArrayList;
import java.util.List;

/** One place lines go: its own format, lowest level and buffer, in front of a sink. */
class Destination {
    final String name;
    private final Sink sink;
    private Layout layout = new PatternLayout(PatternLayout.DEFAULT);
    private int threshold = 0;
    private int bufferSize = 0;
    private final List<String> held = new ArrayList<>();

    Destination(String name, Sink sink) {
        this.name = name;
        this.sink = sink;
    }

    void setFormat(String pattern) {
        layout = new PatternLayout(pattern);
    }

    void setThreshold(int rank) {
        threshold = rank;
    }

    boolean accept(LogEvent event) {
        if (Level.rank(event.level) < threshold) return false;
        held.add(layout.format(event));
        if (bufferSize == 0 || held.size() >= bufferSize || "error".equals(event.level)) {
            flush();
        }
        return true;
    }

    int flush() {
        int moved = held.size();
        for (String line : held) {
            sink.write(line);
        }
        held.clear();
        return moved;
    }

    void setBuffer(int size) {
        flush();
        bufferSize = size;
    }
}
