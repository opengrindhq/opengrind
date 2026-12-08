import java.util.AbstractList;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/**
 * The board in order: who is first, who is second, and so on.
 *
 * <p>The order is kept as entries change, never sorted again. It lives in blocks: short sorted lists,
 * each wholly before the next. A change touches one block, and a place is the sizes of the blocks
 * before it plus a binary search inside one. Nothing here costs more than the number of blocks.
 */
final class Standings {
    /** Best score first; on equal scores, the one that reached it first. reached is unique, so entries never tie. */
    private static final Comparator<Entry> BEST_FIRST =
            Comparator.comparingInt((Entry e) -> e.score).reversed().thenComparingLong(e -> e.reached);
    private static final int LOAD = 300; // a block splits in two when it passes twice this

    private final Map<String, Entry> entries = new HashMap<>();   // player id -> Entry
    private final List<List<Entry>> blocks = new ArrayList<>();   // sorted runs of entries
    private final List<Entry> lasts = new ArrayList<>();          // the last entry of each block

    int size() {
        return entries.size();
    }

    boolean contains(String name) {
        return entries.containsKey(name);
    }

    Entry get(String name) {
        return entries.get(name);
    }

    /** Puts a player on the board. */
    void add(Entry entry) {
        entries.put(entry.name, entry);
        insert(entry);
    }

    /** Takes a player off the board. */
    void remove(Entry entry) {
        entries.remove(entry.name);
        delete(entry);
    }

    /** Moves a player to a better score: out of the old place, then into the new one. */
    void raiseScore(Entry entry, int score, long reached) {
        delete(entry);
        entry.score = score;
        entry.reached = reached;
        insert(entry);
    }

    /** Where the player is in the order, counting from 0, or -1 when they aren't on the board. */
    int indexOf(String name) {
        Entry entry = entries.get(name);
        if (entry == null) return -1;
        int j = blockOf(entry);
        int before = 0;
        for (int b = 0; b < j; b++) before += blocks.get(b).size();
        return before + Collections.binarySearch(blocks.get(j), entry, BEST_FIRST);
    }

    /** The order as a read-only list, best first. subList and walking it read only the blocks they cover. */
    List<Entry> ordered() {
        return new AbstractList<Entry>() {
            @Override
            public int size() {
                return entries.size();
            }

            @Override
            public Entry get(int index) {
                List<Entry> one = slice(index, index + 1);
                if (one.isEmpty()) throw new IndexOutOfBoundsException(index);
                return one.get(0);
            }

            @Override
            public List<Entry> subList(int from, int to) {
                if (from < 0 || to > size() || from > to) throw new IndexOutOfBoundsException(from + ".." + to);
                return slice(from, to);
            }

            @Override
            public Iterator<Entry> iterator() {
                List<Entry> all = new ArrayList<>(entries.size());
                for (List<Entry> block : blocks) all.addAll(block);
                return Collections.unmodifiableList(all).iterator();
            }
        };
    }

    private List<Entry> slice(int start, int stop) {
        List<Entry> found = new ArrayList<>(Math.max(0, stop - start));
        int skipped = 0;
        for (List<Entry> block : blocks) {
            if (skipped >= stop) break;
            if (skipped + block.size() > start) {
                int from = Math.max(0, start - skipped), to = Math.min(block.size(), stop - skipped);
                found.addAll(block.subList(from, to));
            }
            skipped += block.size();
        }
        return found;
    }

    /** The first block whose last entry is not before entry. */
    private int blockOf(Entry entry) {
        int lo = 0, hi = lasts.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (BEST_FIRST.compare(lasts.get(mid), entry) < 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    private void insert(Entry entry) {
        if (blocks.isEmpty()) {
            List<Entry> block = new ArrayList<>();
            block.add(entry);
            blocks.add(block);
            lasts.add(entry);
            return;
        }
        int j = Math.min(blockOf(entry), blocks.size() - 1);
        List<Entry> block = blocks.get(j);
        int at = Collections.binarySearch(block, entry, BEST_FIRST);
        block.add(-at - 1, entry);
        lasts.set(j, block.get(block.size() - 1));
        if (block.size() > 2 * LOAD) {
            List<Entry> upper = new ArrayList<>(block.subList(0, LOAD));
            List<Entry> lower = new ArrayList<>(block.subList(LOAD, block.size()));
            blocks.set(j, upper);
            blocks.add(j + 1, lower);
            lasts.set(j, upper.get(upper.size() - 1));
            lasts.add(j + 1, lower.get(lower.size() - 1));
        }
    }

    private void delete(Entry entry) {
        int j = blockOf(entry);
        List<Entry> block = blocks.get(j);
        block.remove(Collections.binarySearch(block, entry, BEST_FIRST));
        if (block.isEmpty()) {
            blocks.remove(j);
            lasts.remove(j);
        } else {
            lasts.set(j, block.get(block.size() - 1));
        }
    }
}
