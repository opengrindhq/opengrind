import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The board in order, kept sorted as scores arrive. */
final class Standings {
    private static final Comparator<Entry> BEST_FIRST =
            Comparator.comparingInt((Entry e) -> e.score).reversed().thenComparingLong(e -> e.reached);

    private final Map<String, Entry> entries = new HashMap<>();
    private final List<Entry> order = new ArrayList<>();

    int size() { return entries.size(); }
    boolean contains(String name) { return entries.containsKey(name); }
    Entry get(String name) { return entries.get(name); }

    private void insert(Entry entry) {
        int at = Collections.binarySearch(order, entry, BEST_FIRST);
        order.add(-at - 1, entry);
    }

    void add(Entry entry) { entries.put(entry.name, entry); insert(entry); }
    void remove(Entry entry) { entries.remove(entry.name); order.remove(entry); }

    void raiseScore(Entry entry, int score, long reached) {
        order.remove(entry);
        entry.score = score;
        entry.reached = reached;
        insert(entry);
    }

    List<Entry> ordered() {
        return order;
    }

    /** Looks for the player from the top of the order. */
    int indexOf(String name) {
        Entry entry = entries.get(name);
        if (entry == null) return -1;
        return order.indexOf(entry);
    }
}
