class MyHashSet:
    BUCKETS = 1000

    def __init__(self):
        self.buckets = [[] for _ in range(self.BUCKETS)]

    def add(self, key):
        slot = key % self.BUCKETS
        bucket = self.buckets[slot]
        missing = key not in bucket
        if missing:
            bucket.append(key)

    def remove(self, key):
        slot = key % self.BUCKETS
        bucket = self.buckets[slot]
        present = key in bucket
        if present:
            bucket.remove(key)

    def contains(self, key):
        slot = key % self.BUCKETS
        bucket = self.buckets[slot]
        return key in bucket
