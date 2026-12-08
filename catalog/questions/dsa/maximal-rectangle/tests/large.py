"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 200
COLS = 200


def random_dense(rng):
    # About 80 percent of the cells are ones.
    grid = [["1" if rng.int(1, 10) <= 8 else "0" for _ in range(COLS)] for _ in range(ROWS)]
    return {"matrix": grid}


def random_sparse(rng):
    # About half of the cells are ones.
    grid = [["1" if rng.int(0, 1) else "0" for _ in range(COLS)] for _ in range(ROWS)]
    return {"matrix": grid}


def full_ones(rng):
    # Every cell is a one, so the whole grid is the answer.
    return {"matrix": [["1"] * COLS for _ in range(ROWS)]}
