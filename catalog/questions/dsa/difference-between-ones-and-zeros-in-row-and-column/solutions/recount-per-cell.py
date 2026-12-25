def ones_minus_zeros(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    diff = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            # Every cell counts its whole row and its whole column again.
            row_ones = sum(grid[r])
            col_ones = sum(grid[k][c] for k in range(m))
            row_part = row_ones - (n - row_ones)
            col_part = col_ones - (m - col_ones)
            diff[r][c] = row_part + col_part
    return diff
