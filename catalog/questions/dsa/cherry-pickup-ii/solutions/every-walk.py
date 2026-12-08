def cherry_pickup(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    def walk(row: int, a: int, b: int) -> int:
        # Cherries from this row down, with the robots in columns a and b.
        here = grid[row][a] if a == b else grid[row][a] + grid[row][b]
        if row == rows - 1:
            return here
        best = 0
        for na in (a - 1, a, a + 1):
            for nb in (b - 1, b, b + 1):
                if 0 <= na < cols and 0 <= nb < cols:
                    best = max(best, walk(row + 1, na, nb))
        return here + best

    return walk(0, 0, cols - 1)
