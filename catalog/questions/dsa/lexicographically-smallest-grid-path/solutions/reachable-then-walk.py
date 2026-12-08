def lex_smallest_path(grid: list[list[int]]) -> list[list[int]]:
    n = len(grid)
    m = len(grid[0])
    ok = [[False] * m for _ in range(n)]
    for r in range(n - 1, -1, -1):
        for c in range(m - 1, -1, -1):
            if grid[r][c]:
                continue
            if r == n - 1 and c == m - 1:
                ok[r][c] = True
            else:
                ok[r][c] = (c + 1 < m and ok[r][c + 1]) or (r + 1 < n and ok[r + 1][c])
    if not ok[0][0]:
        return [[-1, -1]]
    r, c = 0, 0
    path = [[0, 0]]
    while (r, c) != (n - 1, m - 1):
        if c + 1 < m and ok[r][c + 1]:
            c += 1
        else:
            r += 1
        path.append([r, c])
    return path
