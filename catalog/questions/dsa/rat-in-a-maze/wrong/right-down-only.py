def find_paths(grid: list[list[int]]) -> list[str]:
    # Wrong on purpose: the rat may only move down or right.
    n = len(grid)
    routes = []

    def walk(r: int, c: int, route: list[str]) -> None:
        if r == n - 1 and c == n - 1:
            routes.append("".join(route))
            return
        for name, dr, dc in [("D", 1, 0), ("R", 0, 1)]:
            nr, nc = r + dr, c + dc
            if nr < n and nc < n and grid[nr][nc] == 1:
                route.append(name)
                walk(nr, nc, route)
                route.pop()

    if grid[0][0] == 1:
        walk(0, 0, [])
    return routes
