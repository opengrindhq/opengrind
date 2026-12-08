import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The board in order, sorted again when a query needs it and something has changed. */
final class Standings {
    private static final Comparator<Entry> BEST_FIRST =
            Comparator.comparingInt((Entry e) -> e.score).reversed().thenComparingLong(e -> e.reached);

    private final Map<String, Entry> entries = new HashMap<>();
    private List<Entry> order = new ArrayList<>();
    private Map<String, Integer> place = new HashMap<>();
    private boolean sorted = true;

    int size() { return entries.size(); }
    boolean contains(String name) { return entries.containsKey(name); }
    Entry get(String name) { return entries.get(name); }

    void add(Entry entry) { entries.put(entry.name, entry); changed(); }
    void remove(Entry entry) { entries.remove(entry.name); changed(); }

    void raiseScore(Entry entry, int score, long reached) {
        entry.score = score;
        entry.reached = reached;
        changed();
    }

    void changed() { sorted = false; }

    List<Entry> ordered() {
        if (!sorted) {
            order = new ArrayList<>(entries.values());
            order.sort(BEST_FIRST);
            place = new HashMap<>();
            for (int i = 0; i < order.size(); i++) place.put(order.get(i).name, i);
            sorted = true;
        }
        return order;
    }

    int indexOf(String name) {
        ordered();
        Integer index = place.get(name);
        return index == null ? -1 : index;
    }
}
