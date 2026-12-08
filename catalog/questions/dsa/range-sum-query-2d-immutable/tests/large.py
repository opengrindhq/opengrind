"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIDE = 200
QUERIES = 10000


def random_grid_queries(rng):
    matrix = [[rng.int(-10000, 10000) for _ in range(SIDE)] for _ in range(SIDE)]
    inputs = [[matrix, SIDE, SIDE]]
    for _ in range(QUERIES):
        r1 = rng.int(0, SIDE - 1)
        r2 = rng.int(r1, SIDE - 1)
        c1 = rng.int(0, SIDE - 1)
        c2 = rng.int(c1, SIDE - 1)
        inputs.append([r1, c1, r2, c2])
    return {"calls": ["NumMatrix"] + ["sum_region"] * QUERIES, "inputs": inputs}


def whole_grid_queries(rng):
    # Every cell at the top of the value range, and every query asks for the whole grid: the largest possible total.
    matrix = [[10000] * SIDE for _ in range(SIDE)]
    inputs = [[matrix, SIDE, SIDE]] + [[0, 0, SIDE - 1, SIDE - 1] for _ in range(QUERIES)]
    return {"calls": ["NumMatrix"] + ["sum_region"] * QUERIES, "inputs": inputs}
