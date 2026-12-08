/** The class the tests call. It only passes calls along to the cache. */
class PersistentCache {
    private final Cache cache = new Cache(new LogStore());

    public PersistentCache() {
    }

    public boolean put(String key, String value, long now) {
        return cache.put(key, value, Entry.NEVER);
    }

    public String get(String key, long now) {
        return cache.get(key, now);
    }

    public boolean remove(String key, long now) {
        return cache.remove(key, now);
    }

    public int size(long now) {
        return cache.size(now);
    }

    public boolean putWithTtl(String key, String value, long ttl, long now) {
        return cache.putWithTtl(key, value, ttl, now);
    }

    public int ttlLeft(String key, long now) {
        return cache.ttlLeft(key, now);
    }

    public int purge(long now) {
        return cache.purge(now);
    }

    public void tearNextWrite() {
        cache.tearNextWrite();
    }

    public int restart(long now) {
        return cache.restart(now);
    }

    public int logSize() {
        return cache.logSize();
    }

    public int compact(long now) {
        return cache.compact(now);
    }
}
