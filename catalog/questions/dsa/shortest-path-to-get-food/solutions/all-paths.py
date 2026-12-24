def shortest_path_to_food(grid):
    m, n = len(grid), len(grid[0])
    best = -1
    seen = [[False] * n for _ in range(m)]

    def walk(r, c, steps):
        nonlocal best
        if grid[r][c] == "#":
            if best == -1 or steps < best:
                best = steps
            return
        seen[r][c] = True
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and not seen[nr][nc] and grid[nr][nc] != "X":
                walk(nr, nc, steps + 1)
        seen[r][c] = False  # another route may need this cell

    r, c = next((r, c) for r in range(m) for c in range(n) if grid[r][c] == "*")
    walk(r, c, 0)
    return best
