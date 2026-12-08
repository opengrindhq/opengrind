def max_enemy_kills(grid):
    m, n = len(grid), len(grid[0])
    best = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] != '0':
                continue
            kills = 0
            for di, dj in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                r, c = i + di, j + dj
                while 0 <= r < m and 0 <= c < n and grid[r][c] != 'W':
                    if grid[r][c] == 'E':
                        kills += 1
                    r += di
                    c += dj
            best = max(best, kills)
    return best
