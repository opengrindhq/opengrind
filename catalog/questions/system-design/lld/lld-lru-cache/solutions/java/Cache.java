import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;

class Cache {
    private final int capacity;
    private final Map<String, Integer> values = new HashMap<>();
    private final LinkedHashSet<String> byUse = new LinkedHashSet<>(); // least recently used first
    private final LinkedHashSet<String> byAge = new LinkedHashSet<>(); // added earliest first
    private final Map<String, Policy> policies = new HashMap<>();
    private Policy policy;
    int hitCount;
    int missCount;
    int evictionCount;

    Cache(int capacity) {
        this.capacity = capacity;
        policies.put("lru", new LeastRecentlyUsed());
        policies.put("fifo", new FirstInFirstOut());
        policy = policies.get("lru");
    }

    void put(String key, int value) {
        if (capacity <= 0) {
            return;
        }
        if (values.containsKey(key)) {
            values.put(key, value);
            touch(key);
            return;
        }
        if (values.size() >= capacity) {
            drop(policy.victim(byUse, byAge));
            evictionCount++;
        }
        values.put(key, value);
        byUse.add(key);
        byAge.add(key);
    }

    int get(String key) {
        Integer value = values.get(key);
        if (value == null) {
            missCount++;
            return -1;
        }
        hitCount++;
        touch(key);
        return value;
    }

    boolean has(String key) {
        return values.containsKey(key);
    }

    int size() {
        return values.size();
    }

    List<String> recentKeys() {
        List<String> keys = new ArrayList<>(byUse);
        Collections.reverse(keys);
        return keys;
    }

    boolean setPolicy(String name) {
        Policy chosen = policies.get(name);
        if (chosen == null) {
            return false;
        }
        policy = chosen;
        return true;
    }

    private void touch(String key) {
        byUse.remove(key);
        byUse.add(key);
    }

    private void drop(String key) {
        values.remove(key);
        byUse.remove(key);
        byAge.remove(key);
    }
}
