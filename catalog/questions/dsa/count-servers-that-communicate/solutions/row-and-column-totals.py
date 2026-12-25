def count_servers(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    rows = [0] * m
    cols = [0] * n
    # First pass: each server adds one to its row's total and one to its column's.
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1:
                rows[i] += 1
                cols[j] += 1
    # Second pass: a server has company when either total is more than itself.
    total = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1:
                in_row, in_col = rows[i], cols[j]
                if in_row > 1 or in_col > 1:
                    total += 1
    return total
