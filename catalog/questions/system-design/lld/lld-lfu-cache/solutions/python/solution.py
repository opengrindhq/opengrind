from cache import Cache
from policy import LfuPolicy


class LfuCache:
    """The class the tests call. It only passes calls along to the cache."""

    def __init__(self, capacity):
        self.cache = Cache(capacity, LfuPolicy())

    def put(self, key, value):
        self.cache.put(key, value)

    def get(self, key):
        return self.cache.get(key)

    def size(self):
        return self.cache.size()

    def frequency(self, key):
        return self.cache.frequency(key)

    def remove(self, key):
        return self.cache.remove(key)

    def eviction_order(self):
        return self.cache.order()

    def set_capacity(self, capacity):
        return self.cache.resize(capacity)
