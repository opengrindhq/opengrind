from collections import Counter


class DetectSquares:
    def __init__(self):
        self.counts = Counter()

    def add(self, point):
        self.counts[(point[0], point[1])] += 1

    def count(self, point):
        x, y = point
        ways = 0
        for (px, py), c in self.counts.items():
            # Wrong on purpose: a stored point equal to the query has zero difference, so it passes this test and a
            # square with no area is counted.
            if abs(px - x) != abs(py - y):
                continue
            ways += c * self.counts[(px, y)] * self.counts[(x, py)]
        return ways
