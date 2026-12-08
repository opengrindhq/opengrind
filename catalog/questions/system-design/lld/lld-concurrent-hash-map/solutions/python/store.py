from table import Table


class Store:
    """Holds the table in use and, during a resize, the old one, and keeps one count of the keys."""

    def __init__(self, buckets):
        self.current = Table(buckets)
        self.old = None
        self.cursor = 0
        self.total = 0

    def get(self, key):
        entry = self.current.find(key)
        if entry is None and self.old is not None:
            entry = self.old.find(key)
        return -1 if entry is None else entry.value

    def put(self, key, value):
        previous = self.get(key)
        if self.old is not None:
            self.old.remove(key)
        self.current.put(key, value)
        if previous < 0:
            self.total += 1
            self._maybe_grow()
        return previous

    def remove(self, key):
        previous = self.get(key)
        if previous < 0:
            return -1
        self.current.remove(key)
        if self.old is not None:
            self.old.remove(key)
        self.total -= 1
        return previous

    def _maybe_grow(self):
        if self.old is None and self.total * 4 > self.current.count() * 3:
            self.old = self.current
            self.current = Table(self.old.count() * 2)
            self.cursor = 0

    def migrate(self, count):
        moved = 0
        while self.old is not None and moved < count:
            source = self.old
            for entry in source.take(self.cursor):
                self.current.put(entry.key, entry.value)
            self.cursor += 1
            moved += 1
            if self.cursor == source.count():
                self.old = None
        return moved

    def pending(self):
        return 0 if self.old is None else self.old.count() - self.cursor

    def bucket_count(self):
        return self.current.count()

    def bucket_of(self, key):
        return self.current.bucket_of(key)

    def size(self):
        return self.total

    def keys(self):
        out = []
        self.current.keys_into(out)
        if self.old is not None:
            self.old.keys_into(out)
        return sorted(out)
