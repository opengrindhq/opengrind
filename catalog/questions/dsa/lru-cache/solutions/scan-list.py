class LRUCache:
    def __init__(self, capacity):
        self.capacity = capacity
        self.pairs = []  # (key, value), least recent first

    def get(self, key):
        for i, (k, v) in enumerate(self.pairs):
            if k == key:
                del self.pairs[i]
                self.pairs.append((k, v))
                return v
        return -1

    def put(self, key, value):
        for i, (k, _) in enumerate(self.pairs):
            if k == key:
                del self.pairs[i]
                break
        else:
            if len(self.pairs) == self.capacity:
                del self.pairs[0]
        self.pairs.append((key, value))
