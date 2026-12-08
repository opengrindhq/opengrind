"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 50
COLS = 50
TOP = 100_000


def random_grid(rng):
    # Distinct values picked at random from the whole allowed range.
    values = rng.sample(list(range(1, TOP + 1)), ROWS * COLS)
    return {"matrix": [values[i * COLS:(i + 1) * COLS] for i in range(ROWS)]}


def planted_grid(rng):
    # One cell is the smallest in its row and the largest in its column. The rest of its row is above
    # the middle value and the rest of its column is below it. Other cells are random.
    r = rng.int(0, ROWS - 1)
    c = rng.int(0, COLS - 1)
    middle = 50_000
    high = rng.sample(list(range(middle + 1, TOP + 1)), COLS - 1)
    low = rng.sample(list(range(1, middle)), ROWS - 1)
    used = set(high) | set(low) | {middle}
    rest = [v for v in range(1, TOP + 1) if v not in used]
    fill = rng.sample(rest, (ROWS - 1) * (COLS - 1))
    high_iter = iter(high)
    low_iter = iter(low)
    fill_iter = iter(fill)
    grid = [[0] * COLS for _ in range(ROWS)]
    for i in range(ROWS):
        for j in range(COLS):
            if i == r and j == c:
                grid[i][j] = middle
            elif i == r:
                grid[i][j] = next(high_iter)
            elif j == c:
                grid[i][j] = next(low_iter)
            else:
                grid[i][j] = next(fill_iter)
    return {"matrix": grid}


def ladder_grid(rng):
    # Values climb row by row. Only the bottom-left cell is lucky: it is its row's smallest and the
    # largest of its column. Fixed on purpose, so the generator takes no random choices.
    return {"matrix": [[i * COLS + j + 1 for j in range(COLS)] for i in range(ROWS)]}
