def balanced_row_subset(grid):
    m = len(grid)
    n = len(grid[0])
    for subset in range(1, 1 << m):
        rows = [i for i in range(m) if subset >> i & 1]
        k = len(rows)
        if all(sum(grid[i][j] for i in rows) <= k // 2 for j in range(n)):
            return rows
    return []
