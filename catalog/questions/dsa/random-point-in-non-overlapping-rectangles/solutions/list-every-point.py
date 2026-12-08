import random


class Solution:
    def __init__(self, rects):
        # Every covered point goes into one list, so a uniform choice from the list is a uniform point.
        self.points = []
        for a, b, x, y in rects:
            for u in range(a, x + 1):
                for v in range(b, y + 1):
                    self.points.append([u, v])

    def pick(self):
        return random.choice(self.points)
