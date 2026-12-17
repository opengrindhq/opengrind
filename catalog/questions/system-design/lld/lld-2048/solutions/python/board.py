from sliding import LineSlider


class Board:
    """The grid of numbers. It reads its lines in the order a direction asks and counts its empty cells."""

    def __init__(self, size):
        self.size = size
        self.cells = [[0] * size for _ in range(size)]
        self.slider = LineSlider()

    def in_range(self, row, col):
        return 0 <= row < self.size and 0 <= col < self.size

    def get(self, row, col):
        return self.cells[row][col] if self.in_range(row, col) else 0

    def set(self, row, col, value):
        self.cells[row][col] = value

    def row(self, row):
        return list(self.cells[row]) if 0 <= row < self.size else []

    def slide(self, direction, rule):
        """Slides every line toward the edge. Returns the points gained, or -1 if no cell changed."""
        gain, moved = 0, False
        for line in range(self.size):
            places = [direction.at(self.size, line, pos) for pos in range(self.size)]
            result = self.slider.slide([self.cells[r][c] for r, c in places], rule)
            for (r, c), value in zip(places, result.values):
                if self.cells[r][c] != value:
                    moved = True
                    self.cells[r][c] = value
            gain += result.gain
        return gain if moved else -1

    def place(self, pick, value):
        """Puts a tile on the empty cell numbered pick modulo the count, in reading order."""
        empty = [(r, c) for r in range(self.size) for c in range(self.size) if self.cells[r][c] == 0]
        if not empty:
            return
        r, c = empty[pick % len(empty)]
        self.cells[r][c] = value

    def empty_count(self):
        return sum(1 for line in self.cells for value in line if value == 0)

    def max_tile(self):
        return max(max(line) for line in self.cells)

    def has_move(self, rule):
        """True if a cell is empty or two neighbours would merge under the rule."""
        for r in range(self.size):
            for c in range(self.size):
                value = self.cells[r][c]
                if value == 0:
                    return True
                if c + 1 < self.size and rule.merges(value, self.cells[r][c + 1]):
                    return True
                if r + 1 < self.size and rule.merges(value, self.cells[r + 1][c]):
                    return True
        return False
