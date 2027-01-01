def balanced_row_subset(grid):
    m = len(grid)
    n = len(grid[0])
    for subset in range(1, 1 << m):
        rows = [i for i in range(m) if subset >> i & 1]
        limit = len(rows) // 2
        sums = [sum(grid[i][j] for i in rows) for j in range(n)]
        most = max(sums)
        if most <= limit:
            return rows
    return []
