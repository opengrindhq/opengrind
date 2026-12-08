class MyHashSet:
    def __init__(self):
        self.buckets = [[] for _ in range(1000)]

    def add(self, key):
        bucket = self.buckets[key % 1000]
        if key not in bucket:
            bucket.append(key)

    def remove(self, key):
        bucket = self.buckets[key % 1000]
        for i in range(len(bucket) - 1):
            if bucket[i] == key:
                del bucket[i]
                break

    def contains(self, key):
        return key in self.buckets[key % 1000]
