def nearest_exit(maze: list[list[str]], entrance: list[int]) -> int:
    # Walk every route that never revisits a cell, and keep the shortest one that ends at an exit.
    rows, cols = len(maze), len(maze[0])
    best = -1
    start = (entrance[0], entrance[1])
    stack = [(start[0], start[1], 0, frozenset([start]))]
    while stack:
        r, c, steps, route = stack.pop()
        if steps > 0 and (r in (0, rows - 1) or c in (0, cols - 1)):
            if best == -1 or steps < best:
                best = steps
            continue
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and maze[nr][nc] == "." and (nr, nc) not in route:
                stack.append((nr, nc, steps + 1, route | {(nr, nc)}))
    return best
