import random


class Solution:
    def __init__(self, m, n):
        self.cols = n
        self.total = m * n
        self.free = self.total
        self.moved = {}

    def flip(self):
        r = random.randrange(self.free)
        idx = self.moved.get(r, r)
        self.free -= 1
        self.moved[r] = self.moved.get(self.free, self.free)
        return [idx // self.cols, idx % self.cols]

    def reset(self):
        self.free = self.total
        self.moved = {}
