def max_enemy_kills(grid):
    m, n = len(grid), len(grid[0])
    best = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] != '0':
                continue
            row = sum(1 for c in range(n) if grid[i][c] == 'E')
            col = sum(1 for r in range(m) if grid[r][j] == 'E')
            best = max(best, row + col)
    return best
