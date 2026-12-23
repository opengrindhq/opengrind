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
        i = self.vals.index(val)
        self.vals.pop(i)  # every value after it shifts one place left
        return True

    def get_random(self):
        pick = random.randrange(len(self.vals))
        return self.vals[pick]
