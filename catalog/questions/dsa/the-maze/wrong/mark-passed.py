def can_stop_at(maze, start, destination):
    # Wrong on purpose: every cell a roll passes over is marked as seen, so it can never be a resting place.
    rows, cols = len(maze), len(maze[0])
    seen = {tuple(start)}
    todo = [tuple(start)]
    while todo:
        r, c = todo.pop()
        if [r, c] == list(destination):
            return True
        for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            path = []
            nr, nc = r, c
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
                path.append((nr, nc))
            for cell in path[:-1]:
                seen.add(cell)
            end = path[-1] if path else (r, c)
            if end not in seen:
                seen.add(end)
                todo.append(end)
    return False
