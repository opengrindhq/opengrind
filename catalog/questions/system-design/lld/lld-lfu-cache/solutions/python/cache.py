class Cache:
    """Owns the entries by key, and asks its policy who to evict."""

    def __init__(self, capacity, policy):
        self.entries = {}
        self.policy = policy
        self.capacity = max(capacity, 0)

    def get(self, key):
        entry = self.entries.get(key)
        if entry is None:
            return -1
        self.policy.used(entry)
        return entry.value

    def put(self, key, value):
        if value < 0 or self.capacity == 0:
            return
        entry = self.entries.get(key)
        if entry is not None:
            entry.value = value
            self.policy.used(entry)
            return
        if len(self.entries) >= self.capacity:
            self._evict_one()
        from models import Entry
        entry = Entry(key, value)
        self.entries[key] = entry
        self.policy.added(entry)

    def size(self):
        return len(self.entries)

    def frequency(self, key):
        entry = self.entries.get(key)
        return 0 if entry is None else entry.frequency

    def remove(self, key):
        entry = self.entries.pop(key, None)
        if entry is None:
            return False
        self.policy.removed(entry)
        return True

    def order(self):
        return self.policy.order()

    def resize(self, capacity):
        evicted = []
        if capacity < 0:
            return evicted
        self.capacity = capacity
        while len(self.entries) > self.capacity:
            evicted.append(self._evict_one())
        return evicted

    def _evict_one(self):
        victim = self.policy.victim()
        del self.entries[victim.key]
        self.policy.removed(victim)
        return victim.key
