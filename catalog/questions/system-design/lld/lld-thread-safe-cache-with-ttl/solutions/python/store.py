import threading

from models import Entry
from policy import LeastRecentlyUsed


class CacheStore:
    """The entries, their clocks and the size limit, behind one lock."""

    def __init__(self, default_ttl):
        self.entries = {}
        self.policy = LeastRecentlyUsed()
        self.lock = threading.Lock()
        self.default_ttl = max(1, default_ttl)
        self.max_size = 0
        self.uses = 0

    def put(self, key, value, now):
        self.put_for(key, value, self.default_ttl, now)

    def put_for(self, key, value, ttl, now):
        if not key or not value or ttl < 1:
            return
        with self.lock:
            self.uses += 1
            self.entries[key] = Entry(key, value, now + ttl, self.uses)
            self._trim(now)

    def get(self, key, now):
        with self.lock:
            entry = self.entries.get(key)
            if entry is None:
                return ''
            if not entry.live(now):
                del self.entries[key]
                return ''
            self.uses += 1
            entry.last_used = self.uses
            return entry.value

    def remove(self, key, now):
        with self.lock:
            entry = self.entries.pop(key, None)
            return entry is not None and entry.live(now)

    def size(self, now):
        with self.lock:
            return sum(1 for entry in self.entries.values() if entry.live(now))

    def keys(self, now):
        with self.lock:
            return sorted(key for key, entry in self.entries.items() if entry.live(now))

    def purge(self, now):
        with self.lock:
            return self._drop_expired(now)

    def stored(self):
        with self.lock:
            return len(self.entries)

    def set_max_size(self, max_size, now):
        if max_size < 1:
            return
        with self.lock:
            self.max_size = max_size
            self._trim(now)

    def _drop_expired(self, now):
        dead = [key for key, entry in self.entries.items() if not entry.live(now)]
        for key in dead:
            del self.entries[key]
        return len(dead)

    def _trim(self, now):
        if self.max_size < 1 or len(self.entries) <= self.max_size:
            return
        self._drop_expired(now)
        while len(self.entries) > self.max_size:
            victim = self.policy.victim(list(self.entries.values()))
            del self.entries[victim.key]
