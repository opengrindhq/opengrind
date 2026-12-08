class MapSum:
    # Wrong on purpose: inserting an existing key adds to its old value instead of replacing it.
    def __init__(self):
        self.items = {}

    def insert(self, key, val):
        self.items[key] = self.items.get(key, 0) + val

    def sum(self, prefix):
        total = 0
        for key, val in self.items.items():
            if key.startswith(prefix):
                total += val
        return total
