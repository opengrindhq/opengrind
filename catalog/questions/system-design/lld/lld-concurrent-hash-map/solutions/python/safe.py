from store import Store
from stripes import Stripes

NONE = -1
BLOCKED = -2
REFUSED = -3
MOST = 2147483647


class SafeMap:
    """Applies the input rules and the lock rules to each call, then lets the store do the work."""

    def __init__(self, buckets, stripe_count):
        self.store = Store(max(1, buckets))
        self.stripes = Stripes(max(1, stripe_count))

    def put(self, thread, key, value):
        if key == "" or value < 0:
            return REFUSED
        if self.stripes.blocked(thread, key):
            return BLOCKED
        return self.store.put(key, value)

    def get(self, key):
        return self.store.get(key)

    def remove(self, thread, key):
        if key == "":
            return REFUSED
        if self.stripes.blocked(thread, key):
            return BLOCKED
        return self.store.remove(key)

    def contains_key(self, key):
        return self.store.get(key) >= 0

    def size(self):
        return self.store.size()

    def keys(self):
        return self.store.keys()

    def bucket_of(self, key):
        return NONE if key == "" else self.store.bucket_of(key)

    def lock_key(self, thread, key):
        if key == "":
            return ""
        return "granted" if self.stripes.acquire(thread, key) else "waiting"

    def unlock_key(self, thread, key):
        if key == "":
            return []
        return self.stripes.release(thread, key)

    def holder(self, key):
        return "" if key == "" else self.stripes.holder(key)

    def stripe_of(self, key):
        return NONE if key == "" else self.stripes.stripe_of(key)

    def bucket_count(self):
        return self.store.bucket_count()

    def pending(self):
        return self.store.pending()

    def migrate(self, count):
        return self.store.migrate(count)

    def put_if_absent(self, thread, key, value):
        if key == "" or value < 0:
            return REFUSED
        if self.stripes.blocked(thread, key):
            return BLOCKED
        existing = self.store.get(key)
        if existing >= 0:
            return existing
        self.store.put(key, value)
        return NONE

    def update_add(self, thread, key, delta):
        if key == "":
            return REFUSED
        if self.stripes.blocked(thread, key):
            return BLOCKED
        result = max(self.store.get(key), 0) + delta
        if result < 0 or result > MOST:
            return REFUSED
        self.store.put(key, result)
        return result
