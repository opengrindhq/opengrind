class MyHashSet:
    BUCKETS = 1000

    def __init__(self):
        self.buckets = [[] for _ in range(self.BUCKETS)]

    def _bucket(self, key):
        return self.buckets[key % self.BUCKETS]

    def add(self, key):
        bucket = self._bucket(key)
        if key not in bucket:
            bucket.append(key)

    def remove(self, key):
        bucket = self._bucket(key)
        if key in bucket:
            bucket.remove(key)

    def contains(self, key):
        return key in self._bucket(key)
