import random


class Solution:
    def __init__(self, w: list[int]):
        self.w = w
        self.total = sum(w)

    def pick_index(self) -> int:
        r = random.randint(1, self.total)
        for i, x in enumerate(self.w):
            if r <= x:
                return i
            r -= x
