import random


class Solution:
    def __init__(self, w: list[int]):
        # Wrong on purpose: the weights are never used, so every index is equally likely.
        self.n = len(w)

    def pick_index(self) -> int:
        return random.randrange(self.n)
