class NeighborSum:
    def __init__(self, grid: list[list[int]]):
        self.grid = grid
        self.size = len(grid)
        # Where each value sits, so a call starts from that cell.
        self.where = {value: (r, c) for r, row in enumerate(grid) for c, value in enumerate(row)}

    def adjacent_sum(self, value: int) -> int:
        r, c = self.where[value]
        total = 0
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            if 0 <= r + dr < self.size and 0 <= c + dc < self.size:
                total += self.grid[r + dr][c + dc]
        return total

    def diagonal_sum(self, value: int) -> int:
        r, c = self.where[value]
        total = 0
        for dr, dc in ((-1, -1), (-1, 1), (1, -1), (1, 1)):
            if 0 <= r + dr < self.size and 0 <= c + dc < self.size:
                total += self.grid[r + dr][c + dc]
        return total
