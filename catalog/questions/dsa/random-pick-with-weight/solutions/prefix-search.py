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
        low, high = 0, len(self.prefix) - 1
        while low < high:
            mid = (low + high) // 2
            if self.prefix[mid] >= r:
                high = mid
            else:
                low = mid + 1
        return low
