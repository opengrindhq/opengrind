import java.util.ArrayList;
import java.util.List;

/** Keeps written lines in memory, where a console or a file would print them. */
class MemorySink implements Sink {
    final List<String> lines = new ArrayList<>();

    @Override
    public void write(String line) {
        lines.add(line);
    }
}
