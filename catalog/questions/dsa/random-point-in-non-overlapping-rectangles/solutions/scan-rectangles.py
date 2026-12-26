import random


class Solution:
    def __init__(self, rects):
        self.rects = rects
        self.total = sum((x - a + 1) * (y - b + 1) for a, b, x, y in rects)

    def pick(self):
        r = random.randrange(self.total)
        offset = r  # how far past the start of this rectangle's numbers r is
        for a, b, x, y in self.rects:
            width, height = x - a + 1, y - b + 1
            size = width * height
            if offset < size:
                across = offset % width
                up = offset // width
                return [a + across, b + up]
            offset -= size
