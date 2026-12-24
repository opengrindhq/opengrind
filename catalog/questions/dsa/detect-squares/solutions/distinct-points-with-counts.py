from collections import Counter


class DetectSquares:
    def __init__(self):
        self.counts = Counter()  # (x, y) -> how many copies are stored

    def add(self, point):
        self.counts[(point[0], point[1])] += 1

    def count(self, point):
        x, y = point
        ways = 0
        for (px, py), copies in self.counts.items():
            width, height = abs(px - x), abs(py - y)
            squares = 0
            # Equal and above zero: this point can be the corner across from the query.
            if width == height and width > 0:
                # The other two corners have no choice left. Looking up a missing point gives 0.
                on_row = self.counts[(px, y)]
                on_column = self.counts[(x, py)]
                squares = copies * on_row * on_column
            ways += squares
        return ways
