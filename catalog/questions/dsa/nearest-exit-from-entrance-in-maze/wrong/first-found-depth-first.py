def nearest_exit(maze: list[list[str]], entrance: list[int]) -> int:
    # Wrong on purpose: the first exit a depth-first walk reaches is returned, not the nearest one.
    rows, cols = len(maze), len(maze[0])
    seen = {(entrance[0], entrance[1])}
    stack = [(entrance[0], entrance[1], 0)]
    while stack:
        r, c, steps = stack.pop()
        if steps > 0 and (r in (0, rows - 1) or c in (0, cols - 1)):
            return steps
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and maze[nr][nc] == "." and (nr, nc) not in seen:
                seen.add((nr, nc))
                stack.append((nr, nc, steps + 1))
    return -1
