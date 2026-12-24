class MapSum:
    def __init__(self):
        self.items = {}

    def insert(self, key, val):
        self.items[key] = val

    def sum(self, prefix):
        total = 0
        for key in self.items:
            if key.startswith(prefix):
                total += self.items[key]
        return total
