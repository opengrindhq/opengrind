def find_paths(grid: list[list[int]]) -> list[str]:
    # Wrong on purpose: a cell stays marked after the rat backs out of it, so later routes cannot use it.
    n = len(grid)
    moves = [("D", 1, 0), ("L", 0, -1), ("R", 0, 1), ("U", -1, 0)]
    seen = [[False] * n for _ in range(n)]
    routes = []

    def walk(r: int, c: int, route: list[str]) -> None:
        if r == n - 1 and c == n - 1:
            routes.append("".join(route))
            return
        for name, dr, dc in moves:
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < n and grid[nr][nc] == 1 and not seen[nr][nc]:
                seen[nr][nc] = True
                route.append(name)
                walk(nr, nc, route)
                route.pop()

    if grid[0][0] == 1:
        seen[0][0] = True
        walk(0, 0, [])
    return routes
