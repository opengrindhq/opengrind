class DetectSquares:
    def __init__(self):
        self.points = []

    def add(self, point):
        self.points.append((point[0], point[1]))

    def count(self, point):
        x, y = point
        ways = 0
        for px, py in self.points:
            if px == x or abs(px - x) != abs(py - y):
                continue
            # Count the copies of each of the two other corners by scanning the whole list.
            a = sum(1 for qx, qy in self.points if qx == px and qy == y)
            b = sum(1 for qx, qy in self.points if qx == x and qy == py)
            ways += a * b
        return ways
