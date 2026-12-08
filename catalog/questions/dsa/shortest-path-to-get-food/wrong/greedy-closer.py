def shortest_path_to_food(grid):
    # Wrong on purpose: only ever step to a strictly closer neighbour.
    m, n = len(grid), len(grid[0])
    r, c = next((i, j) for i in range(m) for j in range(n) if grid[i][j] == "*")
    food = [(i, j) for i in range(m) for j in range(n) if grid[i][j] == "#"]
    if not food:
        return -1
    steps = 0
    while grid[r][c] != "#":
        here = min(abs(fr - r) + abs(fc - c) for fr, fc in food)
        best = None
        for dr, dc in ((0, 1), (1, 0), (0, -1), (-1, 0)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and grid[nr][nc] != "X":
                d = min(abs(fr - nr) + abs(fc - nc) for fr, fc in food)
                if d < here and (best is None or d < best[0]):
                    best = (d, nr, nc)
        if best is None:
            return -1
        _, r, c = best
        steps += 1
    return steps
