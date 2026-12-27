import random


class Solution:
    def __init__(self, m, n):
        self.cols = n
        self.total = m * n
        self.free = self.total
        # slot -> the cell moved into it. A slot not in here stands for the cell with its own number.
        self.moved = {}

    def flip(self):
        slot = random.randrange(self.free)
        cell = self.moved.get(slot, slot)
        self.free -= 1
        # The last slot drops out of the range, so its cell moves into the drawn slot.
        last_slot = self.free
        last_cell = self.moved.get(last_slot, last_slot)
        self.moved[slot] = last_cell
        return [cell // self.cols, cell % self.cols]

    def reset(self):
        self.free = self.total
        self.moved = {}
