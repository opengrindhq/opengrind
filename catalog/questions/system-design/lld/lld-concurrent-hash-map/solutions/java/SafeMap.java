import java.util.ArrayList;
import java.util.List;

/** Applies the input rules and the lock rules to each call, then lets the store do the work. */
class SafeMap {
    static final int NONE = -1;
    static final int BLOCKED = -2;
    static final int REFUSED = -3;
    private static final long MOST = Integer.MAX_VALUE;

    private final Store store;
    private final Stripes stripes;

    SafeMap(int buckets, int stripeCount) {
        store = new Store(Math.max(1, buckets));
        stripes = new Stripes(Math.max(1, stripeCount));
    }

    int put(String thread, String key, int value) {
        if (key.isEmpty() || value < 0) return REFUSED;
        if (stripes.blocked(thread, key)) return BLOCKED;
        return store.put(key, value);
    }

    int get(String key) {
        return store.get(key);
    }

    int remove(String thread, String key) {
        if (key.isEmpty()) return REFUSED;
        if (stripes.blocked(thread, key)) return BLOCKED;
        return store.remove(key);
    }

    boolean containsKey(String key) {
        return store.get(key) >= 0;
    }

    int size() {
        return store.size();
    }

    List<String> keys() {
        return store.keys();
    }

    int bucketOf(String key) {
        return key.isEmpty() ? NONE : store.bucketOf(key);
    }

    String lockKey(String thread, String key) {
        if (key.isEmpty()) return "";
        return stripes.acquire(thread, key) ? "granted" : "waiting";
    }

    List<String> unlockKey(String thread, String key) {
        if (key.isEmpty()) return new ArrayList<>();
        return stripes.release(thread, key);
    }

    String holder(String key) {
        return key.isEmpty() ? "" : stripes.holder(key);
    }

    int stripeOf(String key) {
        return key.isEmpty() ? NONE : stripes.stripeOf(key);
    }

    int bucketCount() {
        return store.bucketCount();
    }

    int pending() {
        return store.pending();
    }

    int migrate(int count) {
        return store.migrate(count);
    }

    int putIfAbsent(String thread, String key, int value) {
        if (key.isEmpty() || value < 0) return REFUSED;
        if (stripes.blocked(thread, key)) return BLOCKED;
        int existing = store.get(key);
        if (existing >= 0) return existing;
        store.put(key, value);
        return NONE;
    }

    int updateAdd(String thread, String key, int delta) {
        if (key.isEmpty()) return REFUSED;
        if (stripes.blocked(thread, key)) return BLOCKED;
        long result = (long) Math.max(store.get(key), 0) + delta;
        if (result < 0 || result > MOST) return REFUSED;
        store.put(key, (int) result);
        return (int) result;
    }
}
