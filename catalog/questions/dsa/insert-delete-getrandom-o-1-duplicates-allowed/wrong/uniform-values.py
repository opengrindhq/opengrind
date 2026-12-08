import random


class RandomizedCollection:
    def __init__(self):
        self.counts = {}

    def insert(self, val):
        fresh = self.counts.get(val, 0) == 0
        self.counts[val] = self.counts.get(val, 0) + 1
        return fresh

    def remove(self, val):
        if self.counts.get(val, 0) == 0:
            return False
        self.counts[val] -= 1
        if self.counts[val] == 0:
            del self.counts[val]
        return True

    def get_random(self):
        # Each distinct value is equally likely here, so extra copies do not raise its odds.
        return random.choice(list(self.counts))
