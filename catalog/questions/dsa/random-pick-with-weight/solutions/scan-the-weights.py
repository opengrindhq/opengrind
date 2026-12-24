import random


class Solution:
    def __init__(self, w: list[int]):
        self.w = w
        self.total = sum(w)

    def pick_index(self) -> int:
        r = random.randint(1, self.total)
        left = r  # how far into the remaining weights the number still has to go
        for i, x in enumerate(self.w):
            if left <= x:
                return i
            left -= x
