"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    matrix = [[rng.int(0, 1) for _ in range(12)] for _ in range(12)]
    return {"matrix": matrix, "num_select": rng.int(1, 12)}


def dense_grid(rng):
    # About 80% ones: most rows need many columns, so few can be covered.
    matrix = [[1 if rng.int(0, 9) < 8 else 0 for _ in range(12)] for _ in range(12)]
    return {"matrix": matrix, "num_select": 6}


def sparse_grid(rng):
    # About 20% ones: many rows are covered by a few picks.
    matrix = [[1 if rng.int(0, 9) < 2 else 0 for _ in range(12)] for _ in range(12)]
    return {"matrix": matrix, "num_select": rng.int(4, 9)}
