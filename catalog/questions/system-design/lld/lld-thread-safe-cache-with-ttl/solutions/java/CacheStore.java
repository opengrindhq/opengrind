import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The entries, their clocks and the size limit, behind one lock. */
class CacheStore {
    private final Map<String, Entry> entries = new LinkedHashMap<>();
    private final EvictionPolicy policy = new LeastRecentlyUsed();
    private final Object lock = new Object();
    private final long defaultTtl;
    private int maxSize = 0;
    private long uses = 0;

    CacheStore(int defaultTtl) {
        this.defaultTtl = Math.max(1, defaultTtl);
    }

    void put(String key, String value, long now) {
        putFor(key, value, defaultTtl, now);
    }

    void putFor(String key, String value, long ttl, long now) {
        if (key.isEmpty() || value.isEmpty() || ttl < 1) {
            return;
        }
        synchronized (lock) {
            uses++;
            entries.put(key, new Entry(key, value, now + ttl, uses));
            trim(now);
        }
    }

    String get(String key, long now) {
        synchronized (lock) {
            Entry entry = entries.get(key);
            if (entry == null) {
                return "";
            }
            if (!entry.live(now)) {
                entries.remove(key);
                return "";
            }
            uses++;
            entry.lastUsed = uses;
            return entry.value;
        }
    }

    boolean remove(String key, long now) {
        synchronized (lock) {
            Entry entry = entries.remove(key);
            return entry != null && entry.live(now);
        }
    }

    int size(long now) {
        synchronized (lock) {
            int live = 0;
            for (Entry entry : entries.values()) {
                if (entry.live(now)) {
                    live++;
                }
            }
            return live;
        }
    }

    List<String> keys(long now) {
        synchronized (lock) {
            List<String> result = new ArrayList<>();
            for (Entry entry : entries.values()) {
                if (entry.live(now)) {
                    result.add(entry.key);
                }
            }
            Collections.sort(result);
            return result;
        }
    }

    int purge(long now) {
        synchronized (lock) {
            return dropExpired(now);
        }
    }

    int stored() {
        synchronized (lock) {
            return entries.size();
        }
    }

    void setMaxSize(int max, long now) {
        if (max < 1) {
            return;
        }
        synchronized (lock) {
            maxSize = max;
            trim(now);
        }
    }

    private int dropExpired(long now) {
        int dropped = 0;
        Iterator<Entry> it = entries.values().iterator();
        while (it.hasNext()) {
            if (!it.next().live(now)) {
                it.remove();
                dropped++;
            }
        }
        return dropped;
    }

    private void trim(long now) {
        if (maxSize < 1 || entries.size() <= maxSize) {
            return;
        }
        dropExpired(now);
        while (entries.size() > maxSize) {
            Entry victim = policy.victim(new ArrayList<>(entries.values()));
            entries.remove(victim.key);
        }
    }
}
