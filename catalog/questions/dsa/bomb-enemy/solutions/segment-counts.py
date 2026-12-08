def max_enemy_kills(grid):
    m, n = len(grid), len(grid[0])
    row_kills = [[0] * n for _ in range(m)]
    col_kills = [[0] * n for _ in range(m)]
    for i in range(m):
        j = 0
        while j < n:
            if grid[i][j] == 'W':
                j += 1
                continue
            end, count = j, 0
            while end < n and grid[i][end] != 'W':
                if grid[i][end] == 'E':
                    count += 1
                end += 1
            for k in range(j, end):
                row_kills[i][k] = count
            j = end
    for j in range(n):
        i = 0
        while i < m:
            if grid[i][j] == 'W':
                i += 1
                continue
            end, count = i, 0
            while end < m and grid[end][j] != 'W':
                if grid[end][j] == 'E':
                    count += 1
                end += 1
            for k in range(i, end):
                col_kills[k][j] = count
            i = end
    best = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] == '0':
                best = max(best, row_kills[i][j] + col_kills[i][j])
    return best
