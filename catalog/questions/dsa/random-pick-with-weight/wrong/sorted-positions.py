import bisect
import random


class Solution:
    def __init__(self, w: list[int]):
        # Wrong on purpose: the weights are sorted, so the answer is a position in the sorted list, not the original index.
        self.w = sorted(w)
        self.prefix = []
        total = 0
        for x in self.w:
            total += x
            self.prefix.append(total)
        self.total = total

    def pick_index(self) -> int:
        r = random.randint(1, self.total)
        return bisect.bisect_left(self.prefix, r)
