class MyHashSet:
    def __init__(self):
        self.keys = []

    def add(self, key):
        missing = key not in self.keys
        if missing:
            self.keys.append(key)

    def remove(self, key):
        present = key in self.keys
        if present:
            self.keys.remove(key)

    def contains(self, key):
        return key in self.keys
