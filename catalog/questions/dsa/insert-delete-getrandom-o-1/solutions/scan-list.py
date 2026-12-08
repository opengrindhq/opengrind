import random


class RandomizedSet:
    def __init__(self):
        self.vals = []

    def insert(self, val):
        if val in self.vals:
            return False
        self.vals.append(val)
        return True

    def remove(self, val):
        if val not in self.vals:
            return False
        self.vals.remove(val)
        return True

    def get_random(self):
        return random.choice(self.vals)
