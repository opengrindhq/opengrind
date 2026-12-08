import random


class Solution:
    def __init__(self, rects):
        self.rects = rects

    def pick(self):
        # Wrong on purpose: a rectangle is chosen evenly, then a point inside it, so tiny rectangles get too many picks.
        a, b, x, y = random.choice(self.rects)
        return [random.randint(a, x), random.randint(b, y)]
