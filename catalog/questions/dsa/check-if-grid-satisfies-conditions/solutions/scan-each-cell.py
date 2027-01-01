def satisfies_conditions(grid: list[list[int]]) -> bool:
    m, n = len(grid), len(grid[0])
    for i in range(m):
        for j in range(n):
            value = grid[i][j]
            if i + 1 < m:
                below = grid[i + 1][j]
                if value != below:
                    return False
            if j + 1 < n:
                right = grid[i][j + 1]
                if value == right:
                    return False
    return True
