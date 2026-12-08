"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIDE = 100


def random_grid(rng):
    return {"heights": [[rng.int(1, 1_000_000) for _ in range(SIDE)] for _ in range(SIDE)]}


def ramp_grid(rng):
    # Heights grow steadily across each row and down the grid, with no flat stretch to rest on.
    return {"heights": [[(r * SIDE + c) * 100 + 1 for c in range(SIDE)] for r in range(SIDE)]}


def checker_grid(rng):
    # Neighbours always differ by the largest amount the limits allow.
    return {"heights": [[1_000_000 if (r + c) % 2 else 1 for c in range(SIDE)] for r in range(SIDE)]}
