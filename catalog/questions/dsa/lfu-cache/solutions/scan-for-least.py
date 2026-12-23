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
        entry = self.entries[key]
        return entry[0]

    def put(self, key, value):
        if key in self.entries:
            entry = self.entries[key]
            entry[0] = value
            self._use(key)
            return
        if len(self.entries) >= self.capacity:
            victim = min(self.entries, key=lambda k: (self.entries[k][1], self.entries[k][2]))
            removed = self.entries.pop(victim)
        self.tick += 1
        entry = [value, 1, self.tick]
        self.entries[key] = entry
