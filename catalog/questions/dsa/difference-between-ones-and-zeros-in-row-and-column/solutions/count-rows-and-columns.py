def ones_minus_zeros(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    row_ones = [sum(row) for row in grid]
    col_ones = [sum(grid[r][c] for r in range(m)) for c in range(n)]
    return [
        [row_ones[i] + col_ones[j] - (n - row_ones[i]) - (m - col_ones[j]) for j in range(n)]
        for i in range(m)
    ]
