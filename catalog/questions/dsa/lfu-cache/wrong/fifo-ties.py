class LFUCache:
    # Wrong on purpose: among the least used keys, removes the one that was added first.
    def __init__(self, capacity):
        self.capacity = capacity
        self.entries = {}  # key -> [value, use count, insertion order]
        self.inserted = 0

    def get(self, key):
        if key not in self.entries:
            return -1
        self.entries[key][1] += 1
        return self.entries[key][0]

    def put(self, key, value):
        if key in self.entries:
            self.entries[key][0] = value
            self.entries[key][1] += 1
            return
        if len(self.entries) >= self.capacity:
            victim = min(self.entries, key=lambda k: (self.entries[k][1], self.entries[k][2]))
            del self.entries[victim]
        self.inserted += 1
        self.entries[key] = [value, 1, self.inserted]
