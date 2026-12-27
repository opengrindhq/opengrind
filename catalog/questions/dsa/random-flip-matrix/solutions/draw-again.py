import itertools
import random


class Solution:
    def __init__(self, m, n):
        self.rows = m
        self.cols = n
        self.taken = set()

    def flip(self):
        # Draw until the cell is still 0.
        for draws in itertools.count(1):
            row = random.randrange(self.rows)
            col = random.randrange(self.cols)
            if (row, col) not in self.taken:
                self.taken.add((row, col))
                return [row, col]

    def reset(self):
        self.taken = set()
