class NeighborSum:
    def __init__(self, grid: list[list[int]]):
        self.grid = grid
        self.n = len(grid)

    def adjacent_sum(self, value: int) -> int:
        return self.sum_around(value, ((-1, 0), (1, 0), (0, -1), (0, 1)))

    def diagonal_sum(self, value: int) -> int:
        return self.sum_around(value, ((-1, -1), (-1, 1), (1, -1), (1, 1)))

    def sum_around(self, value: int, steps: tuple) -> int:
        row, col = self.find_cell(value)
        total = 0
        for dr, dc in steps:
            r, c = row + dr, col + dc
            inside = 0 <= r < self.n and 0 <= c < self.n
            add = self.grid[r][c] if inside else 0
            total += add
        return total

    def find_cell(self, value: int) -> tuple[int, int]:
        for row in range(self.n):
            for col in range(self.n):
                if self.grid[row][col] == value:
                    return row, col
        return -1, -1  # never reached: the value is always in the grid
