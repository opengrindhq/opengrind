class LFUCache:
    def __init__(self, capacity):
        self.capacity = capacity
        self.entries = {}  # key -> [value, use count, tick of last use]
        self.tick = 0

    def _use(self, key):
        self.tick += 1
        entry = self.entries[key]
        entry[1] += 1
        entry[2] = self.tick

    def get(self, key):
        if key not in self.entries:
            return -1
        self._use(key)
        return self.entries[key][0]

    def put(self, key, value):
        if key in self.entries:
            self.entries[key][0] = value
            self._use(key)
            return
        if len(self.entries) >= self.capacity:
            victim = min(self.entries, key=lambda k: (self.entries[k][1], self.entries[k][2]))
            del self.entries[victim]
        self.tick += 1
        self.entries[key] = [value, 1, self.tick]
