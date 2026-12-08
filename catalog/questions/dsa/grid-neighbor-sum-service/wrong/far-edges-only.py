class NeighborSum:
    def __init__(self, grid: list[list[int]]):
        self.grid = grid
        self.size = len(grid)
        self.where = {value: (r, c) for r, row in enumerate(grid) for c, value in enumerate(row)}

    def adjacent_sum(self, value: int) -> int:
        # Wrong on purpose: only the far edges are checked, so an index of -1 wraps to the last row or column.
        r, c = self.where[value]
        total = 0
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if nr < self.size and nc < self.size:
                total += self.grid[nr][nc]
        return total

    def diagonal_sum(self, value: int) -> int:
        # Wrong on purpose: the same slip as adjacent_sum.
        r, c = self.where[value]
        total = 0
        for nr, nc in ((r - 1, c - 1), (r - 1, c + 1), (r + 1, c - 1), (r + 1, c + 1)):
            if nr < self.size and nc < self.size:
                total += self.grid[nr][nc]
        return total
