import bisect
import random


class Solution:
    def __init__(self, rects):
        self.rects = rects
        self.totals = []  # covered points up to and including each rectangle
        total = 0
        for a, b, x, y in rects:
            total += (x - a + 1) * (y - b + 1)
            self.totals.append(total)

    def pick(self):
        r = random.randrange(self.totals[-1])
        # The first rectangle whose running total is above r holds the point.
        i = bisect.bisect_right(self.totals, r)
        a, b, x, y = self.rects[i]
        offset = r - (self.totals[i - 1] if i else 0)
        width = x - a + 1
        across = offset % width
        up = offset // width
        return [a + across, b + up]
