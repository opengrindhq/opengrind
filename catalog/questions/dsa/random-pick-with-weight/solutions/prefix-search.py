import bisect
import random


class Solution:
    def __init__(self, w: list[int]):
        self.prefix = []
        total = 0
        for x in w:
            total += x
            self.prefix.append(total)
        self.total = total

    def pick_index(self) -> int:
        # Every index owns as many numbers from 1 to the total as its weight, so a random number lands in its stretch.
        r = random.randint(1, self.total)
        return bisect.bisect_left(self.prefix, r)
