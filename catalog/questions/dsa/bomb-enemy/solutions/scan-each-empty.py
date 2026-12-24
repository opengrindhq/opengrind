def max_enemy_kills(grid):
    m, n = len(grid), len(grid[0])
    best = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] != '0':
                continue
            kills = 0
            left = right = c
            while left > 0 and grid[r][left - 1] != 'W':
                left -= 1
                if grid[r][left] == 'E':
                    kills += 1
            while right < n - 1 and grid[r][right + 1] != 'W':
                right += 1
                if grid[r][right] == 'E':
                    kills += 1
            top = bottom = r
            while top > 0 and grid[top - 1][c] != 'W':
                top -= 1
                if grid[top][c] == 'E':
                    kills += 1
            while bottom < m - 1 and grid[bottom + 1][c] != 'W':
                bottom += 1
                if grid[bottom][c] == 'E':
                    kills += 1
            best = max(best, kills)
    return best
