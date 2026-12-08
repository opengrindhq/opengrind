import random


class RandomizedCollection:
    def __init__(self):
        self.vals = []
        self.present = set()

    def insert(self, val):
        fresh = val not in self.present
        self.present.add(val)
        self.vals.append(val)
        return fresh

    def remove(self, val):
        if val not in self.present:
            return False
        # Drops every copy of val, as a plain set would.
        self.present.discard(val)
        self.vals = [v for v in self.vals if v != val]
        return True

    def get_random(self):
        return random.choice(self.vals)
