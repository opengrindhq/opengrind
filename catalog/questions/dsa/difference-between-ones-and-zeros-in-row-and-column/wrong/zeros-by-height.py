def ones_minus_zeros(grid: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: every line's zeros are worked out from the number of rows.
    m, n = len(grid), len(grid[0])
    row_ones = [0] * m
    col_ones = [0] * n
    for r in range(m):
        for c in range(n):
            row_ones[r] += grid[r][c]
            col_ones[c] += grid[r][c]
    diff = [[0] * n for _ in range(m)]
    for r in range(m):
        row_zeros = m - row_ones[r]
        row_part = row_ones[r] - row_zeros
        for c in range(n):
            col_zeros = m - col_ones[c]
            col_part = col_ones[c] - col_zeros
            diff[r][c] = row_part + col_part
    return diff
