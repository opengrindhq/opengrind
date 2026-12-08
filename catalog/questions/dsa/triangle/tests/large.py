"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 200


def random_triangle(rng):
    return {"triangle": [[rng.int(-10_000, 10_000) for _ in range(r + 1)] for r in range(ROWS)]}


def max_triangle(rng):
    return {"triangle": [[10_000] * (r + 1) for r in range(ROWS)]}


def min_triangle(rng):
    return {"triangle": [[-10_000] * (r + 1) for r in range(ROWS)]}
