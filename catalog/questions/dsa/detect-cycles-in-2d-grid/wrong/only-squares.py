def contains_cycle(grid: list[list[str]]) -> bool:
    # Wrong on purpose: only a two by two block of one letter counts as a loop.
    rows, cols = len(grid), len(grid[0])
    for r in range(rows - 1):
        for c in range(cols - 1):
            if grid[r][c] == grid[r][c + 1] == grid[r + 1][c] == grid[r + 1][c + 1]:
                return True
    return False
