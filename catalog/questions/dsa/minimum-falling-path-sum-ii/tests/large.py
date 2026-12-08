"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_grid(rng):
    return {"grid": [[rng.int(-99, 99) for _ in range(N)] for _ in range(N)]}


def all_high(rng):
    # Every cell at the top of the range: the largest possible total.
    return {"grid": [[99] * N for _ in range(N)]}


def all_low(rng):
    # Every cell at the bottom of the range: the most negative possible total.
    return {"grid": [[-99] * N for _ in range(N)]}


def staircase(rng):
    # Values wrap through the whole range in a fixed pattern, so no simple rule finds the cheap cells.
    return {"grid": [[(i * 3 + j * 7) % 199 - 99 for j in range(N)] for i in range(N)]}
