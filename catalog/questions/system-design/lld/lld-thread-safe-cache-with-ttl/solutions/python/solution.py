from loading import LoadCoordinator
from store import CacheStore


class TtlCache:
    """The class the tests call. It only passes calls along."""

    def __init__(self, default_ttl):
        self.store = CacheStore(default_ttl)
        self.loads = LoadCoordinator(self.store)

    def put(self, key, value, now):
        self.store.put(key, value, now)

    def get(self, key, now):
        return self.store.get(key, now)

    def remove(self, key, now):
        return self.store.remove(key, now)

    def size(self, now):
        return self.store.size(now)

    def keys(self, now):
        return self.store.keys(now)

    def put_for(self, key, value, ttl, now):
        self.store.put_for(key, value, ttl, now)

    def stored(self):
        return self.store.stored()

    def purge(self, now):
        return self.store.purge(now)

    def begin_load(self, key, thread, now):
        return self.loads.begin(key, thread, now)

    def finish_load(self, key, thread, value, now):
        return self.loads.finish(key, thread, value, now)

    def fail_load(self, key, thread):
        return self.loads.fail(key, thread)

    def waiting(self, key):
        return self.loads.waiting(key)

    def loader(self, key):
        return self.loads.loader(key)

    def set_max_size(self, max_size, now):
        self.store.set_max_size(max_size, now)
