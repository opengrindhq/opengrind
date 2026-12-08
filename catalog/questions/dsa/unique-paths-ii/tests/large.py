"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 100


def small_random(rng):
    rows = rng.int(1, 12)
    cols = rng.int(1, 12)
    return {"obstacle_grid": [[1 if rng.int(1, 4) == 1 else 0 for _ in range(cols)] for _ in range(rows)]}


def square_maze(rng):
    # A 17 by 17 open square in the top-left corner, then one open corridor along the bottom-right edges.
    # Every route into the corridor passes its single entrance, so the answer is C(32, 16), a large count.
    grid = [[1] * SIZE for _ in range(SIZE)]
    for row in range(17):
        for col in range(17):
            grid[row][col] = 0
    for col in range(17, SIZE):
        grid[16][col] = 0
    for row in range(16, SIZE):
        grid[row][SIZE - 1] = 0
    return {"obstacle_grid": grid}


def blocked_exit(rng):
    # Open everywhere except the two cells that lead into the bottom-right corner, so no route exists.
    grid = [[0] * SIZE for _ in range(SIZE)]
    grid[SIZE - 2][SIZE - 1] = 1
    grid[SIZE - 1][SIZE - 2] = 1
    return {"obstacle_grid": grid}


def staircase(rng):
    # One random route of open cells from corner to corner, with everything else blocked: exactly one route.
    grid = [[1] * SIZE for _ in range(SIZE)]
    row, col = 0, 0
    grid[0][0] = 0
    while (row, col) != (SIZE - 1, SIZE - 1):
        if row == SIZE - 1:
            col += 1
        elif col == SIZE - 1:
            row += 1
        elif rng.int(0, 1):
            row += 1
        else:
            col += 1
        grid[row][col] = 0
    return {"obstacle_grid": grid}
