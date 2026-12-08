"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# Piece number for each set of opened sides.
OPEN_OF = {
    frozenset("LR"): 1,
    frozenset("UD"): 2,
    frozenset("LD"): 3,
    frozenset("RD"): 4,
    frozenset("LU"): 5,
    frozenset("RU"): 6,
}
STEP = {(0, -1): "L", (0, 1): "R", (-1, 0): "U", (1, 0): "D"}
OPPOSITE = {"L": "R", "R": "L", "U": "D", "D": "U"}


def _lay_path(path, rows, cols):
    # Each cell on the path opens toward its path neighbours. The two ends also need a second side,
    # and they get the side opposite their one link, which points off the grid.
    grid = [[0] * cols for _ in range(rows)]
    for i, (r, c) in enumerate(path):
        needed = set()
        if i > 0:
            needed.add(STEP[(path[i - 1][0] - r, path[i - 1][1] - c)])
        if i + 1 < len(path):
            needed.add(STEP[(path[i + 1][0] - r, path[i + 1][1] - c)])
        if len(needed) == 1:
            needed.add(OPPOSITE[next(iter(needed))])
        grid[r][c] = OPEN_OF[frozenset(needed)]
    return grid


def maze(rng):
    # A random walk that only moves right or down, with random pieces off the walk.
    rows = cols = 300
    path = [(0, 0)]
    r, c = 0, 0
    while (r, c) != (rows - 1, cols - 1):
        if r == rows - 1:
            c += 1
        elif c == cols - 1:
            r += 1
        elif rng.int(0, 1):
            r += 1
        else:
            c += 1
        path.append((r, c))
    grid = _lay_path(path, rows, cols)
    on_path = set(path)
    for r in range(rows):
        for c in range(cols):
            if (r, c) not in on_path:
                grid[r][c] = rng.int(1, 6)
    return {"grid": grid}


def snake(rng):
    # Every cell lies on one serpentine walk, so the path is about 90,000 cells long.
    rows, cols = 299, 300
    path = []
    for r in range(rows):
        order = range(cols) if r % 2 == 0 else range(cols - 1, -1, -1)
        for c in order:
            path.append((r, c))
    return {"grid": _lay_path(path, rows, cols)}


def snake_cut(rng):
    grid = snake(rng)["grid"]
    # Row 150 turns downward at its right end. A straight piece there cuts the walk.
    grid[150][299] = 1
    return {"grid": grid}
