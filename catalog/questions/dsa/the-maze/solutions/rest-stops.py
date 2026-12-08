DIRS = [(-1, 0), (1, 0), (0, -1), (0, 1)]


def can_stop_at(maze, start, destination):
    rows, cols = len(maze), len(maze[0])
    target = tuple(destination)
    seen = {tuple(start)}
    todo = [tuple(start)]
    while todo:
        r, c = todo.pop()
        if (r, c) == target:
            return True
        for dr, dc in DIRS:
            # Roll until the next cell is a wall; the last empty cell is the next resting place.
            nr, nc = r, c
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
            if (nr, nc) not in seen:
                seen.add((nr, nc))
                todo.append((nr, nc))
    return False
