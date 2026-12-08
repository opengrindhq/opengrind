from models import NEVER, PUT, Change, Entry


class Cache:
    """The memory copy of the entries, kept in step with the store: every change is written first, then made here."""

    def __init__(self, store):
        self.store = store
        self.entries = {}
        self.tear_next = False
        self.down = False

    def put(self, key, value, expires_at):
        if self.down or not key or not value:
            return False
        return self._commit(Change.put(key, value, expires_at))

    def put_with_ttl(self, key, value, ttl, now):
        if ttl <= 0:
            return False
        return self.put(key, value, now + ttl)

    def get(self, key, now):
        entry = self.entries.get(key)
        if self.down or entry is None or not entry.is_live(now):
            return ""
        return entry.value

    def remove(self, key, now):
        entry = self.entries.get(key)
        if self.down or entry is None or not entry.is_live(now):
            return False
        return self._commit(Change.remove(key))

    def size(self, now):
        if self.down:
            return 0
        return sum(1 for entry in self.entries.values() if entry.is_live(now))

    def ttl_left(self, key, now):
        entry = self.entries.get(key)
        if self.down or entry is None or not entry.is_live(now) or entry.expires_at == NEVER:
            return -1
        return entry.expires_at - now

    def purge(self, now):
        if self.down:
            return 0
        expired = [key for key, entry in self.entries.items() if not entry.is_live(now)]
        for key in expired:
            del self.entries[key]
        return len(expired)

    def tear_next_write(self):
        if not self.down:
            self.tear_next = True

    def restart(self, now):
        self.tear_next = False
        self.down = False
        self.entries.clear()
        for change in self.store.load():
            self._apply(change)
        self.purge(now)
        return len(self.entries)

    def log_size(self):
        return self.store.length()

    def compact(self, now):
        if self.down:
            return -1
        self.purge(now)
        if self.tear_next:
            self.tear_next = False
            self.down = True
            return -1
        changes = [Change.put(key, entry.value, entry.expires_at) for key, entry in self.entries.items()]
        self.store.replace(changes)
        return len(changes)

    def _commit(self, change):
        if self.tear_next:
            self.tear_next = False
            self.down = True
            self.store.append_torn()
            return False
        self.store.append(change)
        self._apply(change)
        return True

    def _apply(self, change):
        if change.op == PUT:
            self.entries[change.key] = Entry(change.value, change.expires_at)
        else:
            self.entries.pop(change.key, None)
