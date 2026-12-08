import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/** Holds the table in use and, during a resize, the old one, and keeps one count of the keys. */
class Store {
    private Table current;
    private Table old = null;
    private int cursor = 0;
    private int total = 0;

    Store(int buckets) {
        current = new Table(buckets);
    }

    int get(String key) {
        Entry entry = current.find(key);
        if (entry == null && old != null) {
            entry = old.find(key);
        }
        return entry == null ? -1 : entry.value;
    }

    int put(String key, int value) {
        int previous = get(key);
        if (old != null) {
            old.remove(key);
        }
        current.put(key, value);
        if (previous < 0) {
            total++;
            maybeGrow();
        }
        return previous;
    }

    int remove(String key) {
        int previous = get(key);
        if (previous < 0) {
            return -1;
        }
        current.remove(key);
        if (old != null) {
            old.remove(key);
        }
        total--;
        return previous;
    }

    private void maybeGrow() {
        if (old == null && total * 4 > current.count() * 3) {
            old = current;
            current = new Table(old.count() * 2);
            cursor = 0;
        }
    }

    int migrate(int count) {
        int moved = 0;
        while (old != null && moved < count) {
            Table source = old;
            for (Entry entry : source.take(cursor)) {
                current.put(entry.key, entry.value);
            }
            cursor++;
            moved++;
            if (cursor == source.count()) {
                old = null;
            }
        }
        return moved;
    }

    int pending() {
        return old == null ? 0 : old.count() - cursor;
    }

    int bucketCount() {
        return current.count();
    }

    int bucketOf(String key) {
        return current.bucketOf(key);
    }

    int size() {
        return total;
    }

    List<String> keys() {
        List<String> out = new ArrayList<>();
        current.keysInto(out);
        if (old != null) {
            old.keysInto(out);
        }
        Collections.sort(out);
        return out;
    }
}
