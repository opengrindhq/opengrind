class DetectSquares:
    def __init__(self):
        self.points = []  # every point added, copies included

    def add(self, point):
        self.points.append((point[0], point[1]))

    def count(self, point):
        x, y = point
        ways = 0
        for px, py in self.points:
            width, height = abs(px - x), abs(py - y)
            squares = 0
            if width == height and width > 0:
                # Count the copies of each of the two other corners by scanning the whole list.
                on_row = self.points.count((px, y))
                on_column = self.points.count((x, py))
                squares = on_row * on_column
            ways += squares
        return ways
