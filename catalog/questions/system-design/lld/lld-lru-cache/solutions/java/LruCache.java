import java.util.List;

/** The class the tests call. It only passes calls along to the Cache. */
class LruCache {
    private final Cache cache;

    public LruCache(int capacity) {
        cache = new Cache(capacity);
    }

    public void put(String key, int value) {
        cache.put(key, value);
    }

    public int get(String key) {
        return cache.get(key);
    }

    public boolean has(String key) {
        return cache.has(key);
    }

    public int size() {
        return cache.size();
    }

    public List<String> recentKeys() {
        return cache.recentKeys();
    }

    public boolean setPolicy(String policy) {
        return cache.setPolicy(policy);
    }

    public int hits() {
        return cache.hitCount;
    }

    public int misses() {
        return cache.missCount;
    }

    public int evictions() {
        return cache.evictionCount;
    }
}
