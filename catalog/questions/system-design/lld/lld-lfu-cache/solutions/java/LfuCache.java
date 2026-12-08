import java.util.List;

/** The class the tests call. It only passes calls along to the cache. */
class LfuCache {
    private final Cache cache;

    public LfuCache(int capacity) {
        cache = new Cache(capacity, new LfuPolicy());
    }

    public void put(String key, int value) {
        cache.put(key, value);
    }

    public int get(String key) {
        return cache.get(key);
    }

    public int size() {
        return cache.size();
    }

    public int frequency(String key) {
        return cache.frequency(key);
    }

    public boolean remove(String key) {
        return cache.remove(key);
    }

    public List<String> evictionOrder() {
        return cache.order();
    }

    public List<String> setCapacity(int capacity) {
        return cache.resize(capacity);
    }
}
