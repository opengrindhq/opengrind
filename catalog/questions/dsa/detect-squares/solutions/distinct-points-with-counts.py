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
            # Only a point at a 45-degree line from the query, with a positive side, can be the corner across from it.
            if px == x or abs(px - x) != abs(py - y):
                continue
            # The other two corners must both be stored. Looking up a missing point gives 0.
            ways += c * self.counts[(px, y)] * self.counts[(x, py)]
        return ways
