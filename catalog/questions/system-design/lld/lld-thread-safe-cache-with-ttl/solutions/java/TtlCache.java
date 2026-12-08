import java.util.List;

/** The class the tests call. It only passes calls along. */
class TtlCache {
    private final CacheStore store;
    private final LoadCoordinator loads;

    public TtlCache(int defaultTtl) {
        store = new CacheStore(defaultTtl);
        loads = new LoadCoordinator(store);
    }

    public void put(String key, String value, long now) {
        store.put(key, value, now);
    }

    public String get(String key, long now) {
        return store.get(key, now);
    }

    public boolean remove(String key, long now) {
        return store.remove(key, now);
    }

    public int size(long now) {
        return store.size(now);
    }

    public List<String> keys(long now) {
        return store.keys(now);
    }

    public void putFor(String key, String value, long ttl, long now) {
        store.putFor(key, value, ttl, now);
    }

    public int stored() {
        return store.stored();
    }

    public int purge(long now) {
        return store.purge(now);
    }

    public String beginLoad(String key, String thread, long now) {
        return loads.begin(key, thread, now);
    }

    public List<String> finishLoad(String key, String thread, String value, long now) {
        return loads.finish(key, thread, value, now);
    }

    public List<String> failLoad(String key, String thread) {
        return loads.fail(key, thread);
    }

    public List<String> waiting(String key) {
        return loads.waiting(key);
    }

    public String loader(String key) {
        return loads.loader(key);
    }

    public void setMaxSize(int maxSize, long now) {
        store.setMaxSize(maxSize, now);
    }
}
