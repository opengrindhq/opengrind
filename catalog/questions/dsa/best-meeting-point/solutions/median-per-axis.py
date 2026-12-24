def min_total_distance(grid):
    m, n = len(grid), len(grid[0])
    rows, cols = [], []
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 1:
                rows.append(r)
    for c in range(n):
        for r in range(m):
            if grid[r][c] == 1:
                cols.append(c)
    total = 0
    for values in (rows, cols):
        median = values[len(values) // 2]
        for v in values:
            walk = abs(v - median)
            total += walk
    return total
