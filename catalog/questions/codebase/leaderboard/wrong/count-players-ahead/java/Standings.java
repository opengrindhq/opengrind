import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The board: every player's entry, and the order worked out when it is asked for. */
final class Standings {
    private static final Comparator<Entry> BEST_FIRST =
            Comparator.comparingInt((Entry e) -> e.score).reversed().thenComparingLong(e -> e.reached);

    private final Map<String, Entry> entries = new HashMap<>();

    int size() { return entries.size(); }
    boolean contains(String name) { return entries.containsKey(name); }
    Entry get(String name) { return entries.get(name); }
    void add(Entry entry) { entries.put(entry.name, entry); }
    void remove(Entry entry) { entries.remove(entry.name); }

    void raiseScore(Entry entry, int score, long reached) {
        entry.score = score;
        entry.reached = reached;
    }

    List<Entry> ordered() {
        List<Entry> order = new ArrayList<>(entries.values());
        order.sort(BEST_FIRST);
        return order;
    }

    /** The number of players ahead of this one. */
    int indexOf(String name) {
        Entry mine = entries.get(name);
        if (mine == null) return -1;
        int ahead = 0;
        for (Entry other : entries.values()) {
            if (other.score > mine.score || (other.score == mine.score && other.reached < mine.reached)) ahead++;
        }
        return ahead;
    }
}
