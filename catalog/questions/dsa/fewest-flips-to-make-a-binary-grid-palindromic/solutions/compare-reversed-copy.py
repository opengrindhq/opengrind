def min_flips(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    row_flips = 0
    for r in range(m):
        row = grid[r]
        row_copy = row[::-1]
        row_differ = [i for i in range(n) if row[i] != row_copy[i]]
        row_flips += len(row_differ) // 2  # each wrong pair shows up at both of its places
    col_flips = 0
    for c in range(n):
        col = [grid[r][c] for r in range(m)]
        col_copy = col[::-1]
        col_differ = [i for i in range(m) if col[i] != col_copy[i]]
        col_flips += len(col_differ) // 2
    return min(row_flips, col_flips)
