DIRECTIONS = ((0, 1), (1, 0), (1, 1), (1, -1))  # across, down, and the two diagonals


class Board:
    """A square grid of cells, each empty or holding one player's mark."""

    def __init__(self, size):
        self.size = size
        self.cells = [["" for _ in range(size)] for _ in range(size)]
        self.filled = 0

    def inside(self, row, col):
        return 0 <= row < self.size and 0 <= col < self.size

    def mark_at(self, row, col):
        return self.cells[row][col]

    def place(self, row, col, mark):
        self.cells[row][col] = mark
        self.filled += 1

    def is_full(self):
        return self.filled == self.size * self.size

    def is_empty(self):
        return self.filled == 0

    def longest_run(self, row, col):
        """The longest straight run of this cell's mark that passes through the cell."""
        mark = self.cells[row][col]
        best = 0
        for dr, dc in DIRECTIONS:
            run = 1 + self._count(row, col, dr, dc, mark) + self._count(row, col, -dr, -dc, mark)
            best = max(best, run)
        return best

    def _count(self, row, col, dr, dc, mark):
        steps = 0
        r, c = row + dr, col + dc
        while self.inside(r, c) and self.cells[r][c] == mark:
            steps += 1
            r, c = r + dr, c + dc
        return steps
