DIRS = [(-1, 0), (1, 0), (0, -1), (0, 1)]


def can_stop_at(maze, start, destination):
    rows, cols = len(maze), len(maze[0])
    target = tuple(destination)
    seen = {tuple(start)}
    todo = [tuple(start)]
    while todo:
        r, c = todo.pop()
        ends = []  # where the four rolls from here stop
        if (r, c) == target:
            return True
        for dr, dc in DIRS:
            # Roll until the next cell is a wall. Only the last empty cell is a stop.
            nr, nc = r, c
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
            ends.append((nr, nc))
            if (nr, nc) not in seen:
                seen.add((nr, nc))
                todo.append((nr, nc))
    return False
