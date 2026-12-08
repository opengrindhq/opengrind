def has_valid_path(grid: list[list[int]]) -> bool:
    # Wrong on purpose: steps wherever the current piece opens, without checking the neighbour's piece.
    DR = (-1, 1, 0, 0)
    DC = (0, 0, -1, 1)
    BIT = (1, 2, 4, 8)
    OPEN = (0, 12, 3, 6, 10, 5, 9)
    m, n = len(grid), len(grid[0])
    seen = [[False] * n for _ in range(m)]
    seen[0][0] = True
    stack = [(0, 0)]
    while stack:
        r, c = stack.pop()
        if (r, c) == (m - 1, n - 1):
            return True
        for d in range(4):
            if not OPEN[grid[r][c]] & BIT[d]:
                continue
            nr, nc = r + DR[d], c + DC[d]
            if not (0 <= nr < m and 0 <= nc < n) or seen[nr][nc]:
                continue
            seen[nr][nc] = True
            stack.append((nr, nc))
    return False
