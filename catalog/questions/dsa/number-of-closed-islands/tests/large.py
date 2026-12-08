"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 100


def closed_snake(rng):
    # Water all round, and one long winding strip of land inside it that never touches the edge.
    grid = [[1] * SIZE for _ in range(SIZE)]
    for r in range(1, SIZE - 1):
        if r % 2 == 1:
            for c in range(1, SIZE - 1):
                grid[r][c] = 0
        else:
            c = SIZE - 2 if (r // 2) % 2 == 1 else 1
            grid[r][c] = 0
    return {"grid": grid}


def open_snake(rng):
    # The same strip, but its first cell sits on the left edge, so the whole island touches the edge.
    grid = [[1] * SIZE for _ in range(SIZE)]
    for r in range(1, SIZE - 1):
        if r % 2 == 1:
            for c in range(1, SIZE - 1):
                grid[r][c] = 0
        else:
            c = SIZE - 2 if (r // 2) % 2 == 1 else 1
            grid[r][c] = 0
    grid[1][0] = 0
    return {"grid": grid}


def random_grid(rng):
    # Land and water scattered at random across the whole grid.
    return {"grid": [[rng.int(0, 1) for _ in range(SIZE)] for _ in range(SIZE)]}
