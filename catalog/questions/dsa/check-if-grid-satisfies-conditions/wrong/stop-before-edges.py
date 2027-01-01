def satisfies_conditions(grid: list[list[int]]) -> bool:
    # Wrong on purpose: both loops stop one short to stay inside the grid, so the edge cells skip every check.
    m, n = len(grid), len(grid[0])
    for i in range(m - 1):
        for j in range(n - 1):
            if grid[i][j] != grid[i + 1][j]:
                return False
            if grid[i][j] == grid[i][j + 1]:
                return False
    return True
