from hashing import Hashing
from models import Entry


class Table:
    """One array of buckets, each a short chain of entries."""

    def __init__(self, count):
        self.buckets = [[] for _ in range(count)]

    def count(self):
        return len(self.buckets)

    def bucket_of(self, key):
        return Hashing.of(key) % len(self.buckets)

    def find(self, key):
        for entry in self.buckets[self.bucket_of(key)]:
            if entry.key == key:
                return entry
        return None

    def put(self, key, value):
        """Adds or replaces, and returns the old value or -1."""
        entry = self.find(key)
        if entry is not None:
            previous = entry.value
            entry.value = value
            return previous
        self.buckets[self.bucket_of(key)].append(Entry(key, value))
        return -1

    def remove(self, key):
        """Takes the key out and returns its value, or -1."""
        chain = self.buckets[self.bucket_of(key)]
        for i, entry in enumerate(chain):
            if entry.key == key:
                del chain[i]
                return entry.value
        return -1

    def take(self, index):
        """Empties one bucket and hands back what was in it."""
        taken = list(self.buckets[index])
        self.buckets[index].clear()
        return taken

    def keys_into(self, out):
        for chain in self.buckets:
            for entry in chain:
                out.append(entry.key)
