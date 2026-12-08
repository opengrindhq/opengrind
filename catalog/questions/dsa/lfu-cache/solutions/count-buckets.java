import java.util.HashMap;
import java.util.LinkedHashSet;
import java.util.Map;

class LFUCache {
    private final int capacity;
    private int minCount = 0;
    private final Map<Integer, Integer> values = new HashMap<>();   // key -> value
    private final Map<Integer, Integer> counts = new HashMap<>();   // key -> use count
    // use count -> its keys, least recently used first
    private final Map<Integer, LinkedHashSet<Integer>> buckets = new HashMap<>();

    public LFUCache(int capacity) {
        this.capacity = capacity;
    }

    private void use(int key) {
        int count = counts.get(key);
        LinkedHashSet<Integer> bucket = buckets.get(count);
        bucket.remove(key);
        if (bucket.isEmpty()) {
            buckets.remove(count);
            if (minCount == count) minCount = count + 1;
        }
        counts.put(key, count + 1);
        buckets.computeIfAbsent(count + 1, c -> new LinkedHashSet<>()).add(key);
    }

    public int get(int key) {
        if (!values.containsKey(key)) return -1;
        use(key);
        return values.get(key);
    }

    public void put(int key, int value) {
        if (values.containsKey(key)) {
            values.put(key, value);
            use(key);
            return;
        }
        if (values.size() >= capacity) {
            LinkedHashSet<Integer> bucket = buckets.get(minCount);
            int victim = bucket.iterator().next();
            bucket.remove(victim);
            if (bucket.isEmpty()) buckets.remove(minCount);
            values.remove(victim);
            counts.remove(victim);
        }
        values.put(key, value);
        counts.put(key, 1);
        buckets.computeIfAbsent(1, c -> new LinkedHashSet<>()).add(key);
        minCount = 1;
    }
}
