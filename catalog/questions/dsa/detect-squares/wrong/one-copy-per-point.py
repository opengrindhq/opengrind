class DetectSquares:
    def __init__(self):
        # Wrong on purpose: keeps each point once, so a repeated point stops counting as a second point.
        self.points = set()

    def add(self, point):
        self.points.add((point[0], point[1]))

    def count(self, point):
        x, y = point
        ways = 0
        for px, py in self.points:
            if px == x or abs(px - x) != abs(py - y):
                continue
            if (px, y) in self.points and (x, py) in self.points:
                ways += 1
        return ways
