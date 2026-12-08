EMPTY = "."


class Board:
    """The grid of settled squares, row 0 at the top. It knows what fits and which rows are full, never what falls next."""

    def __init__(self, width, height):
        self.width = width
        self.height = height
        self.grid = [[EMPTY] * width for _ in range(height)]

    def fits(self, cells):
        return all(0 <= r < self.height and 0 <= c < self.width and self.grid[r][c] == EMPTY for r, c in cells)

    def settle(self, cells, letter):
        for r, c in cells:
            self.grid[r][c] = letter

    def clear_full_rows(self):
        """Removes every full row, moves the rows above down, and says how many were removed."""
        kept = [row for row in self.grid if EMPTY in row]
        cleared = self.height - len(kept)
        self.grid = [[EMPTY] * self.width for _ in range(cleared)] + kept
        return cleared

    def row_text(self, r, falling):
        if not 0 <= r < self.height:
            return ""
        return "".join("*" if (r, c) in falling else self.grid[r][c] for c in range(self.width))
