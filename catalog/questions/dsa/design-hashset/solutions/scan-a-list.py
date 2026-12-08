class MyHashSet:
    def __init__(self):
        self.keys = []

    def add(self, key):
        if key not in self.keys:
            self.keys.append(key)

    def remove(self, key):
        if key in self.keys:
            self.keys.remove(key)

    def contains(self, key):
        return key in self.keys
