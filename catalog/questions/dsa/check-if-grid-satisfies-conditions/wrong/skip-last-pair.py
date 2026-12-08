def satisfies_conditions(grid: list[list[int]]) -> bool:
    # Wrong on purpose: the right-hand check stops one pair early.
    m, n = len(grid), len(grid[0])
    for i in range(m - 1):
        for j in range(n):
            if grid[i][j] != grid[i + 1][j]:
                return False
    for i in range(m):
        for j in range(n - 2):
            if grid[i][j] == grid[i][j + 1]:
                return False
    return True
