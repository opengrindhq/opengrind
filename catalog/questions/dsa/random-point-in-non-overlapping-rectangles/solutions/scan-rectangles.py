import random


class Solution:
    def __init__(self, rects):
        self.rects = rects
        self.total = sum((x - a + 1) * (y - b + 1) for a, b, x, y in rects)

    def pick(self):
        r = random.randrange(self.total)
        for a, b, x, y in self.rects:
            width, height = x - a + 1, y - b + 1
            if r < width * height:
                return [a + r % width, b + r // width]
            r -= width * height
