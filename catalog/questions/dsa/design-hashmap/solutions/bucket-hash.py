class MyHashMap:
    BUCKETS = 1000

    def __init__(self):
        self.buckets = [[] for _ in range(self.BUCKETS)]

    def _bucket(self, key: int) -> list:
        return self.buckets[key % self.BUCKETS]

    def put(self, key: int, value: int) -> None:
        bucket = self._bucket(key)
        for pair in bucket:
            if pair[0] == key:
                pair[1] = value
                return
        bucket.append([key, value])

    def get(self, key: int) -> int:
        for stored_key, value in self._bucket(key):
            if stored_key == key:
                return value
        return -1

    def remove(self, key: int) -> None:
        bucket = self._bucket(key)
        for i, (stored_key, _) in enumerate(bucket):
            if stored_key == key:
                del bucket[i]
                return
