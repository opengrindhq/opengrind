def ones_minus_zeros(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    # First pass: count the ones in every row and every column, once.
    row_ones = [0] * m
    col_ones = [0] * n
    for r in range(m):
        for c in range(n):
            row_ones[r] += grid[r][c]
            col_ones[c] += grid[r][c]
    # Second pass: a line's part is its ones minus its zeros. A row has n cells, a column has m.
    diff = [[0] * n for _ in range(m)]
    for r in range(m):
        row_zeros = n - row_ones[r]
        row_part = row_ones[r] - row_zeros
        for c in range(n):
            col_zeros = m - col_ones[c]
            col_part = col_ones[c] - col_zeros
            diff[r][c] = row_part + col_part
    return diff
