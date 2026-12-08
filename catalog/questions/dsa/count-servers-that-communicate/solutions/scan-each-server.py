def count_servers(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    total = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1:
                row_mate = any(grid[i][k] for k in range(n) if k != j)
                col_mate = any(grid[k][j] for k in range(m) if k != i)
                if row_mate or col_mate:
                    total += 1
    return total
