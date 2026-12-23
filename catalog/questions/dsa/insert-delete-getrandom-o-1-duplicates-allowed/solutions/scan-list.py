import random


class RandomizedCollection:
    def __init__(self):
        self.vals = []  # every copy, in one list

    def insert(self, val):
        fresh = True
        for i in range(len(self.vals)):
            if self.vals[i] == val:
                fresh = False
                break
        self.vals.append(val)
        return fresh

    def remove(self, val):
        for i in range(len(self.vals)):
            if self.vals[i] == val:
                self.vals.pop(i)  # every copy after it shifts back one place
                return True
        return False

    def get_random(self):
        pick = random.randrange(len(self.vals))
        return self.vals[pick]
