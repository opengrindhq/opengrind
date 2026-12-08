import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * The board in order: who is first, who is second, and so on.
 *
 * <p>Sorting the whole board is the expensive part, so it is done only when a query needs the order and
 * something has changed since the last sort.
 */
final class Standings {
    private static final Comparator<Entry> BEST_FIRST =
            Comparator.comparingInt((Entry e) -> e.score).thenComparingLong(e -> e.reached).reversed();

    private final Map<String, Entry> entries = new HashMap<>();  // player id -> Entry
    private List<Entry> order = new ArrayList<>();               // every entry, best first, as of the last sort
    private Map<String, Integer> place = new HashMap<>();        // player id -> index in order
    private boolean sorted = true;

    int size() {
        return entries.size();
    }

    boolean contains(String name) {
        return entries.containsKey(name);
    }

    Entry get(String name) {
        return entries.get(name);
    }

    /** Puts a new player on the board. */
    void add(Entry entry) {
        entries.put(entry.name, entry);
        changed();
    }

    /** Marks the order out of date, so the next query sorts again. */
    void changed() {
        sorted = false;
    }

    /** Every entry, best first. */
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

    /** Where the player is in ordered(), counting from 0, or -1 when they aren't on the board. */
    int indexOf(String name) {
        ordered();
        Integer index = place.get(name);
        return index == null ? -1 : index;
    }
}
