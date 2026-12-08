def regions_by_slashes(grid):
    n = len(grid)
    m = 3 * n
    # Each cell becomes a 3 by 3 block; a slash or backslash fills one diagonal of it with wall.
    wall = [[False] * m for _ in range(m)]
    for i in range(n):
        for j in range(n):
            c = grid[i][j]
            for k in range(3):
                if c == "/":
                    wall[3 * i + k][3 * j + 2 - k] = True
                elif c == "\\":
                    wall[3 * i + k][3 * j + k] = True
    seen = [[False] * m for _ in range(m)]
    regions = 0
    for si in range(m):
        for sj in range(m):
            if wall[si][sj] or seen[si][sj]:
                continue
            regions += 1
            seen[si][sj] = True
            stack = [(si, sj)]
            while stack:
                x, y = stack.pop()
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < m and 0 <= ny < m and not wall[nx][ny] and not seen[nx][ny]:
                        seen[nx][ny] = True
                        stack.append((nx, ny))
    return regions
