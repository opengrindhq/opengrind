def satisfies_conditions(grid: list[list[int]]) -> bool:
    m, n = len(grid), len(grid[0])
    for j in range(n):
        for i in range(m):
            value = grid[i][j]
            for k in range(i + 1, m):
                if value != grid[k][j]:
                    return False
            if j + 1 < n and value == grid[i][j + 1]:
                return False
    return True
