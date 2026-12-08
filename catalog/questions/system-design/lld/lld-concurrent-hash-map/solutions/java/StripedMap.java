import java.util.List;

/** The class the tests call. It only passes calls along to the safe map. */
class StripedMap {
    private final SafeMap map;

    public StripedMap(int buckets, int stripes) {
        map = new SafeMap(buckets, stripes);
    }

    public int put(String thread, String key, int value) {
        return map.put(thread, key, value);
    }

    public int get(String key) {
        return map.get(key);
    }

    public int remove(String thread, String key) {
        return map.remove(thread, key);
    }

    public boolean containsKey(String key) {
        return map.containsKey(key);
    }

    public int size() {
        return map.size();
    }

    public List<String> keys() {
        return map.keys();
    }

    public int bucketOf(String key) {
        return map.bucketOf(key);
    }

    public String lockKey(String thread, String key) {
        return map.lockKey(thread, key);
    }

    public List<String> unlockKey(String thread, String key) {
        return map.unlockKey(thread, key);
    }

    public String holder(String key) {
        return map.holder(key);
    }

    public int stripeOf(String key) {
        return map.stripeOf(key);
    }

    public int bucketCount() {
        return map.bucketCount();
    }

    public int pending() {
        return map.pending();
    }

    public int migrate(int count) {
        return map.migrate(count);
    }

    public int putIfAbsent(String thread, String key, int value) {
        return map.putIfAbsent(thread, key, value);
    }

    public int updateAdd(String thread, String key, int delta) {
        return map.updateAdd(thread, key, delta);
    }
}
