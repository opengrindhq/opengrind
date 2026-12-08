"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 500
COLS = 200


def random_grids(rng):
    grid1 = [[rng.int(0, 1) for _ in range(COLS)] for _ in range(ROWS)]
    grid2 = [[rng.int(0, 1) for _ in range(COLS)] for _ in range(ROWS)]
    return {"grid1": grid1, "grid2": grid2}


def column_stripes(rng):
    # The first grid is all land. The second has land in every other column: 100 islands, each one column wide and the full height.
    grid1 = [[1] * COLS for _ in range(ROWS)]
    grid2 = [[1 if j % 2 == 0 else 0 for j in range(COLS)] for _ in range(ROWS)]
    return {"grid1": grid1, "grid2": grid2}


def serpentine(rng):
    # The first grid is all land. The second is one snake: full rows joined by a single cell at alternating ends.
    grid1 = [[1] * COLS for _ in range(ROWS)]
    grid2 = []
    for i in range(ROWS):
        if i % 2 == 0:
            grid2.append([1] * COLS)
        else:
            row = [0] * COLS
            row[COLS - 1 if i % 4 == 1 else 0] = 1
            grid2.append(row)
    return {"grid1": grid1, "grid2": grid2}
