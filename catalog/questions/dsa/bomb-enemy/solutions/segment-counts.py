def max_enemy_kills(grid):
    m, n = len(grid), len(grid[0])
    row_kills = [[0] * n for _ in range(m)]
    col_kills = [[0] * n for _ in range(m)]
    # Each row: count a stretch from left up to right, the next wall or the edge.
    for r in range(m):
        j = 0
        while j < n:
            if grid[r][j] == 'W':
                j += 1
                continue
            left, right, row_count = j, j, 0
            while right < n and grid[r][right] != 'W':
                if grid[r][right] == 'E':
                    row_count += 1
                right += 1
            for k in range(left, right):
                row_kills[r][k] = row_count
            j = right
    # Each column: count a stretch from top down to bottom, the next wall or the edge.
    for c in range(n):
        i = 0
        while i < m:
            if grid[i][c] == 'W':
                i += 1
                continue
            top, bottom, col_count = i, i, 0
            while bottom < m and grid[bottom][c] != 'W':
                if grid[bottom][c] == 'E':
                    col_count += 1
                bottom += 1
            for k in range(top, bottom):
                col_kills[k][c] = col_count
            i = bottom
    best = 0
    for row in range(m):
        for col in range(n):
            if grid[row][col] == '0':
                kills = row_kills[row][col] + col_kills[row][col]
                best = max(best, kills)
    return best
