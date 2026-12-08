class MapSum:
    # Wrong on purpose: a prefix only matches a key that is exactly the same as it.
    def __init__(self):
        self.items = {}

    def insert(self, key, val):
        self.items[key] = val

    def sum(self, prefix):
        return self.items.get(prefix, 0)
