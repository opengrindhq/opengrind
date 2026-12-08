import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The memory copy of the entries, kept in step with the store: every change is written first, then made here. */
class Cache {
    private final Store store;
    private final Map<String, Entry> entries = new LinkedHashMap<>();
    private boolean tearNext = false;
    private boolean down = false;

    Cache(Store store) {
        this.store = store;
    }

    boolean put(String key, String value, long expiresAt) {
        if (down || key.isEmpty() || value.isEmpty()) {
            return false;
        }
        return commit(Change.put(key, value, expiresAt));
    }

    boolean putWithTtl(String key, String value, long ttl, long now) {
        if (ttl <= 0) {
            return false;
        }
        return put(key, value, now + ttl);
    }

    String get(String key, long now) {
        Entry entry = entries.get(key);
        if (down || entry == null || !entry.isLive(now)) {
            return "";
        }
        return entry.value;
    }

    boolean remove(String key, long now) {
        Entry entry = entries.get(key);
        if (down || entry == null || !entry.isLive(now)) {
            return false;
        }
        return commit(Change.remove(key));
    }

    int size(long now) {
        if (down) {
            return 0;
        }
        int live = 0;
        for (Entry entry : entries.values()) {
            if (entry.isLive(now)) {
                live++;
            }
        }
        return live;
    }

    int ttlLeft(String key, long now) {
        Entry entry = entries.get(key);
        if (down || entry == null || !entry.isLive(now) || entry.expiresAt == Entry.NEVER) {
            return -1;
        }
        return (int) (entry.expiresAt - now);
    }

    int purge(long now) {
        if (down) {
            return 0;
        }
        int removed = 0;
        Iterator<Entry> it = entries.values().iterator();
        while (it.hasNext()) {
            if (!it.next().isLive(now)) {
                it.remove();
                removed++;
            }
        }
        return removed;
    }

    void tearNextWrite() {
        if (!down) {
            tearNext = true;
        }
    }

    int restart(long now) {
        tearNext = false;
        down = false;
        entries.clear();
        for (Change change : store.load()) {
            apply(change);
        }
        purge(now);
        return entries.size();
    }

    int logSize() {
        return store.length();
    }

    int compact(long now) {
        if (down) {
            return -1;
        }
        purge(now);
        if (tearNext) {
            tearNext = false;
            down = true;
            return -1;
        }
        List<Change> changes = new ArrayList<>();
        for (Map.Entry<String, Entry> item : entries.entrySet()) {
            changes.add(Change.put(item.getKey(), item.getValue().value, item.getValue().expiresAt));
        }
        store.replace(changes);
        return changes.size();
    }

    private boolean commit(Change change) {
        if (tearNext) {
            tearNext = false;
            down = true;
            store.appendTorn();
            return false;
        }
        store.append(change);
        apply(change);
        return true;
    }

    private void apply(Change change) {
        if (Change.PUT.equals(change.op)) {
            entries.put(change.key, new Entry(change.value, change.expiresAt));
        } else {
            entries.remove(change.key);
        }
    }
}
