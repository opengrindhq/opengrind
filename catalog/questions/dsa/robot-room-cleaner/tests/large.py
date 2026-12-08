"""Generators for the random and large rooms. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _reachable_room(rng, rows, cols, percent):
    # Random inner cells, then only the cells the robot can reach from its start are kept open.
    grid = [[0] * cols for _ in range(rows)]
    for r in range(1, rows - 1):
        for c in range(1, cols - 1):
            if rng.int(1, 100) > percent:
                grid[r][c] = 1
    cells = [(r, c) for r in range(rows) for c in range(cols) if grid[r][c] == 1]
    start = rng.sample(cells, 1)[0]
    reached = {start}
    todo = [start]
    while todo:
        r, c = todo.pop()
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if grid[nr][nc] == 1 and (nr, nc) not in reached:
                reached.add((nr, nc))
                todo.append((nr, nc))
    for r in range(rows):
        for c in range(cols):
            if (r, c) not in reached:
                grid[r][c] = 0
    return {"robot": {"grid": grid, "row": start[0], "col": start[1]}}


def random_small(rng):
    return _reachable_room(rng, 6, 8, 35)


def random_large(rng):
    return _reachable_room(rng, 100, 200, 30)


def snake_large(rng):
    # One corridor that zigzags through the whole room: full rows joined by a gap at alternating ends.
    rows, cols = 100, 200
    grid = [[0] * cols for _ in range(rows)]
    for r in range(1, rows - 1):
        if r % 2 == 1:
            for c in range(1, cols - 1):
                grid[r][c] = 1
        elif (r // 2) % 2 == 1:
            grid[r][cols - 2] = 1
        else:
            grid[r][1] = 1
    return {"robot": {"grid": grid, "row": 1, "col": 1}}


def open_large(rng):
    rows, cols = 100, 200
    grid = [[0] * cols for _ in range(rows)]
    for r in range(1, rows - 1):
        for c in range(1, cols - 1):
            grid[r][c] = 1
    return {"robot": {"grid": grid, "row": 50, "col": 100}}
