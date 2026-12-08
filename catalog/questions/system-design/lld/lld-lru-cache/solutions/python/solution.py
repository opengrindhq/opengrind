from store import Cache


class LruCache:
    """The class the tests call. It only passes calls along to the Cache."""

    def __init__(self, capacity):
        self.cache = Cache(capacity)

    def put(self, key, value):
        self.cache.put(key, value)

    def get(self, key):
        return self.cache.get(key)

    def has(self, key):
        return self.cache.has(key)

    def size(self):
        return self.cache.size()

    def recent_keys(self):
        return self.cache.recent_keys()

    def set_policy(self, policy):
        return self.cache.set_policy(policy)

    def hits(self):
        return self.cache.hit_count

    def misses(self):
        return self.cache.miss_count

    def evictions(self):
        return self.cache.eviction_count
