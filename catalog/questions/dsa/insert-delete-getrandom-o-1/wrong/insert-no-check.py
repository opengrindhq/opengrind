import random


class RandomizedSet:
    def __init__(self):
        self.vals = []
        self.pos = {}

    def insert(self, val):
        # Forgets to check whether val is already in the set.
        self.pos[val] = len(self.vals)
        self.vals.append(val)
        return True

    def remove(self, val):
        if val not in self.pos:
            return False
        i = self.pos.pop(val)
        last = self.vals.pop()
        if i < len(self.vals):
            self.vals[i] = last
            self.pos[last] = i
        return True

    def get_random(self):
        return random.choice(self.vals)
