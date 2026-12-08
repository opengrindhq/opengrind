"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rectangle(rng, n):
    r1 = rng.int(0, n - 1)
    r2 = rng.int(r1, n - 1)
    c1 = rng.int(0, n - 1)
    c2 = rng.int(c1, n - 1)
    return [r1, c1, r2, c2]


def random_mid(rng):
    n = rng.int(10, 40)
    return {"n": n, "queries": [random_rectangle(rng, n) for _ in range(50)]}


def random_large(rng):
    # The limits: a 500 by 500 grid and 10,000 random rectangles.
    return {"n": 500, "queries": [random_rectangle(rng, 500) for _ in range(10000)]}


def full_large(rng):
    # The whole grid, 10,000 times: the largest value any cell can reach.
    return {"n": 500, "queries": [[0, 0, 499, 499] for _ in range(10000)]}
