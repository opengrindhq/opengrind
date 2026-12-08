from safe import SafeMap


class StripedMap:
    """The class the tests call. It only passes calls along to the safe map."""

    def __init__(self, buckets, stripes):
        self.map = SafeMap(buckets, stripes)

    def put(self, thread, key, value):
        return self.map.put(thread, key, value)

    def get(self, key):
        return self.map.get(key)

    def remove(self, thread, key):
        return self.map.remove(thread, key)

    def contains_key(self, key):
        return self.map.contains_key(key)

    def size(self):
        return self.map.size()

    def keys(self):
        return self.map.keys()

    def bucket_of(self, key):
        return self.map.bucket_of(key)

    def lock_key(self, thread, key):
        return self.map.lock_key(thread, key)

    def unlock_key(self, thread, key):
        return self.map.unlock_key(thread, key)

    def holder(self, key):
        return self.map.holder(key)

    def stripe_of(self, key):
        return self.map.stripe_of(key)

    def bucket_count(self):
        return self.map.bucket_count()

    def pending(self):
        return self.map.pending()

    def migrate(self, count):
        return self.map.migrate(count)

    def put_if_absent(self, thread, key, value):
        return self.map.put_if_absent(thread, key, value)

    def update_add(self, thread, key, delta):
        return self.map.update_add(thread, key, delta)
