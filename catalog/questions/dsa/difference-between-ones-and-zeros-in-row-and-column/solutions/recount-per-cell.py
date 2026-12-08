def ones_minus_zeros(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    result = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            row_ones = sum(grid[i])
            col_ones = sum(grid[r][j] for r in range(m))
            result[i][j] = row_ones + col_ones - (n - row_ones) - (m - col_ones)
    return result
