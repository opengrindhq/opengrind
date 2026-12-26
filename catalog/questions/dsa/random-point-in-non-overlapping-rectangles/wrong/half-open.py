import random


class Solution:
    def __init__(self, rects):
        # Wrong on purpose: each rectangle is counted without its top and right edges.
        self.rects = rects
        self.sizes = [(x - a) * (y - b) for a, b, x, y in rects]
        self.total = sum(self.sizes)

    def pick(self):
        r = random.randrange(self.total)
        offset = r
        for (a, b, x, y), size in zip(self.rects, self.sizes):
            if offset < size:
                width = x - a
                across = offset % width
                up = offset // width
                return [a + across, b + up]
            offset -= size
