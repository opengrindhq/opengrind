"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

SIZE = 300


def random_grid(rng):
    grid = []
    for _ in range(SIZE):
        row = []
        for _ in range(SIZE):
            v = rng.int(1, 10)
            row.append(0 if v == 1 else (2 if v == 2 else 1))
        grid.append(row)
    return {"grid": grid}


def snake_row(rng):
    # Full rows of bombs alternate with rows of empty cells, joined at one end,
    # so a single active bomb sets off a long chain of bombs.
    grid = []
    for r in range(SIZE):
        if r % 2 == 0:
            grid.append([1] * SIZE)
        else:
            row = [0] * SIZE
            row[SIZE - 1 if r % 4 == 1 else 0] = 1
            grid.append(row)
    grid[0][0] = 2
    return {"grid": grid}


def all_active(rng):
    return {"grid": [[2] * SIZE for _ in range(SIZE)]}
