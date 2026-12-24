class MyHashMap:
    BUCKETS = 1000

    def __init__(self):
        self._buckets = [[] for _ in range(self.BUCKETS)]

    def put(self, key: int, value: int) -> None:
        place = key % self.BUCKETS
        bucket = self._buckets[place]
        for i, pair in enumerate(bucket):
            if pair[0] == key:
                pair[1] = value
                return
        added = [key, value]
        bucket.append(added)

    def get(self, key: int) -> int:
        place = key % self.BUCKETS
        bucket = self._buckets[place]
        for i, pair in enumerate(bucket):
            if pair[0] == key:
                return pair[1]
        return -1

    def remove(self, key: int) -> None:
        place = key % self.BUCKETS
        bucket = self._buckets[place]
        for i, pair in enumerate(bucket):
            if pair[0] == key:
                del bucket[i]
                return
