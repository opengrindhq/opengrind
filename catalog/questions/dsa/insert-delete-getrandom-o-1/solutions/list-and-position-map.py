import random


class RandomizedSet:
    def __init__(self):
        self.vals = []
        self.pos = {}  # value -> its index in vals

    def insert(self, val):
        if val in self.pos:
            return False
        self.pos[val] = len(self.vals)
        self.vals.append(val)
        return True

    def remove(self, val):
        if val not in self.pos:
            return False
        i = self.pos.pop(val)
        last = self.vals.pop()
        if i < len(self.vals):
            # Move the last value into the gap, so the list stays packed.
            self.vals[i] = last
            self.pos[last] = i
        return True

    def get_random(self):
        pick = random.randrange(len(self.vals))
        return self.vals[pick]
