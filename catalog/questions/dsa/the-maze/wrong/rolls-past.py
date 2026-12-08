def can_stop_at(maze, start, destination):
    # Wrong on purpose: walks one cell at a time and counts passing over the destination as arriving.
    rows, cols = len(maze), len(maze[0])
    seen = {tuple(start)}
    todo = [tuple(start)]
    while todo:
        r, c = todo.pop()
        if [r, c] == list(destination):
            return True
        for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and maze[nr][nc] == 0 and (nr, nc) not in seen:
                seen.add((nr, nc))
                todo.append((nr, nc))
    return False
