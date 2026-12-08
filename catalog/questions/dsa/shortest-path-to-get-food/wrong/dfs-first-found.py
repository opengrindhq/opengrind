def shortest_path_to_food(grid):
    # Wrong on purpose: returns the length of the first route depth first search reaches food by.
    m, n = len(grid), len(grid[0])
    sr, sc = next((i, j) for i in range(m) for j in range(n) if grid[i][j] == "*")
    seen = set()

    def go(r, c, steps):
        if grid[r][c] == "#":
            return steps
        seen.add((r, c))
        for dr, dc in ((1, 0), (0, 1), (-1, 0), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and (nr, nc) not in seen and grid[nr][nc] != "X":
                found = go(nr, nc, steps + 1)
                if found != -1:
                    return found
        return -1

    return go(sr, sc, 0)
