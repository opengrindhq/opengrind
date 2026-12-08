class MapSum:
    def __init__(self):
        self.items = {}

    def insert(self, key, val):
        self.items[key] = val

    def sum(self, prefix):
        total = 0
        for key, val in self.items.items():
            if key.startswith(prefix):
                total += val
        return total
