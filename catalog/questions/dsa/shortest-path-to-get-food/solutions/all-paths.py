def shortest_path_to_food(grid):
    m, n = len(grid), len(grid[0])
    start = next((r, c) for r in range(m) for c in range(n) if grid[r][c] == "*")
    best = [-1]
    seen = {start}

    def walk(r, c, steps):
        if grid[r][c] == "#":
            if best[0] == -1 or steps < best[0]:
                best[0] = steps
            return
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and (nr, nc) not in seen and grid[nr][nc] != "X":
                seen.add((nr, nc))
                walk(nr, nc, steps + 1)
                seen.remove((nr, nc))

    walk(start[0], start[1], 0)
    return best[0]
