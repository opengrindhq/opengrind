import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Owns the entries by key, and asks its policy who to evict. */
class Cache {
    private final Map<String, Entry> entries = new HashMap<>();
    private final EvictionPolicy policy;
    private int capacity;

    Cache(int capacity, EvictionPolicy policy) {
        this.capacity = Math.max(capacity, 0);
        this.policy = policy;
    }

    int get(String key) {
        Entry entry = entries.get(key);
        if (entry == null) {
            return -1;
        }
        policy.used(entry);
        return entry.value;
    }

    void put(String key, int value) {
        if (value < 0 || capacity == 0) {
            return;
        }
        Entry entry = entries.get(key);
        if (entry != null) {
            entry.value = value;
            policy.used(entry);
            return;
        }
        if (entries.size() >= capacity) {
            evictOne();
        }
        entry = new Entry(key, value);
        entries.put(key, entry);
        policy.added(entry);
    }

    int size() {
        return entries.size();
    }

    int frequency(String key) {
        Entry entry = entries.get(key);
        return entry == null ? 0 : entry.frequency;
    }

    boolean remove(String key) {
        Entry entry = entries.remove(key);
        if (entry == null) {
            return false;
        }
        policy.removed(entry);
        return true;
    }

    List<String> order() {
        return policy.order();
    }

    List<String> resize(int newCapacity) {
        List<String> evicted = new ArrayList<>();
        if (newCapacity < 0) {
            return evicted;
        }
        capacity = newCapacity;
        while (entries.size() > capacity) {
            evicted.add(evictOne());
        }
        return evicted;
    }

    private String evictOne() {
        Entry victim = policy.victim();
        entries.remove(victim.key);
        policy.removed(victim);
        return victim.key;
    }
}
