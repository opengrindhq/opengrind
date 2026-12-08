class Cell:
    """One square of the board."""

    def __init__(self):
        self.mine = False
        self.open = False
        self.flagged = False
        self.adjacent = 0


class Board:
    """The grid of cells, who their neighbours are, and every cell's number."""

    def __init__(self, rows, cols, mines):
        sized = rows >= 1 and cols >= 1
        self.rows = rows if sized else 0
        self.cols = cols if sized else 0
        self.cells = [[Cell() for _ in range(self.cols)] for _ in range(self.rows)]
        self.mine_count = 0
        for pair in mines:
            if len(pair) != 2:
                continue
            r, c = pair
            if self.contains(r, c) and not self.cells[r][c].mine:
                self.cells[r][c].mine = True
                self.mine_count += 1
        self._count_adjacent()

    def contains(self, row, col):
        return 0 <= row < self.rows and 0 <= col < self.cols

    def cell(self, row, col):
        return self.cells[row][col]

    def neighbours(self, row, col):
        """The cells around this one, row by row and left to right."""
        return [(r, c) for r in range(row - 1, row + 2) for c in range(col - 1, col + 2)
                if (r, c) != (row, col) and self.contains(r, c)]

    def move_mine(self, row, col):
        """Moves the mine on this cell to the first cell that has none and is not this one."""
        for r in range(self.rows):
            for c in range(self.cols):
                target = self.cells[r][c]
                if not target.mine and (r, c) != (row, col):
                    target.mine = True
                    self.cells[row][col].mine = False
                    self._count_adjacent()
                    return

    def _count_adjacent(self):
        for r in range(self.rows):
            for c in range(self.cols):
                self.cells[r][c].adjacent = sum(1 for n in self.neighbours(r, c) if self.cells[n[0]][n[1]].mine)
