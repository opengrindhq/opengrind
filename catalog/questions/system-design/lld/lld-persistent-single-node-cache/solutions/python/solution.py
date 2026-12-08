from cache import Cache
from models import NEVER
from store import LogStore


class PersistentCache:
    """The class the tests call. It only passes calls along to the cache."""

    def __init__(self):
        self.cache = Cache(LogStore())

    def put(self, key, value, now):
        return self.cache.put(key, value, NEVER)

    def get(self, key, now):
        return self.cache.get(key, now)

    def remove(self, key, now):
        return self.cache.remove(key, now)

    def size(self, now):
        return self.cache.size(now)

    def put_with_ttl(self, key, value, ttl, now):
        return self.cache.put_with_ttl(key, value, ttl, now)

    def ttl_left(self, key, now):
        return self.cache.ttl_left(key, now)

    def purge(self, now):
        return self.cache.purge(now)

    def tear_next_write(self):
        self.cache.tear_next_write()

    def restart(self, now):
        return self.cache.restart(now)

    def log_size(self):
        return self.cache.log_size()

    def compact(self, now):
        return self.cache.compact(now)
