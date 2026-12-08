import random


class RandomizedCollection:
    def __init__(self):
        self.vals = []

    def insert(self, val):
        fresh = val not in self.vals
        self.vals.append(val)
        return fresh

    def remove(self, val):
        if val not in self.vals:
            return False
        self.vals.remove(val)
        return True

    def get_random(self):
        return random.choice(self.vals)
