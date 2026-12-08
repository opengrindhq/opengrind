import java.util.ArrayList;
import java.util.List;

/** The lines of one bill and their running total. */
class Bill {
    final List<String> lines = new ArrayList<>();
    long total = 0;

    void add(String label, long cents) {
        lines.add(label + " " + cents);
        total += cents;
    }
}
