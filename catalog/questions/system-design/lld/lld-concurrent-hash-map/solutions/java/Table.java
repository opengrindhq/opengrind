import java.util.ArrayList;
import java.util.List;

/** One array of buckets, each a short chain of entries. */
class Table {
    private final List<List<Entry>> buckets = new ArrayList<>();

    Table(int count) {
        for (int i = 0; i < count; i++) {
            buckets.add(new ArrayList<>());
        }
    }

    int count() {
        return buckets.size();
    }

    int bucketOf(String key) {
        return Hashing.of(key) % buckets.size();
    }

    Entry find(String key) {
        for (Entry entry : buckets.get(bucketOf(key))) {
            if (entry.key.equals(key)) {
                return entry;
            }
        }
        return null;
    }

    /** Adds or replaces, and returns the old value or -1. */
    int put(String key, int value) {
        Entry entry = find(key);
        if (entry != null) {
            int previous = entry.value;
            entry.value = value;
            return previous;
        }
        buckets.get(bucketOf(key)).add(new Entry(key, value));
        return -1;
    }

    /** Takes the key out and returns its value, or -1. */
    int remove(String key) {
        List<Entry> chain = buckets.get(bucketOf(key));
        for (int i = 0; i < chain.size(); i++) {
            if (chain.get(i).key.equals(key)) {
                return chain.remove(i).value;
            }
        }
        return -1;
    }

    /** Empties one bucket and hands back what was in it. */
    List<Entry> take(int index) {
        List<Entry> chain = buckets.get(index);
        List<Entry> taken = new ArrayList<>(chain);
        chain.clear();
        return taken;
    }

    void keysInto(List<String> out) {
        for (List<Entry> chain : buckets) {
            for (Entry entry : chain) {
                out.add(entry.key);
            }
        }
    }
}
