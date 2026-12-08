"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIDE = 200


def random_grid(rng):
    return {"heights": [[rng.int(0, 100_000) for _ in range(SIDE)] for _ in range(SIDE)]}


def ramp_grid(rng):
    # Heights rise from the top left corner to the bottom right one, reaching the top of the range there.
    return {"heights": [[(r + c) * 100_000 // (2 * (SIDE - 1)) for c in range(SIDE)] for r in range(SIDE)]}


def flat_grid(rng):
    # Every cell at the limit: water can flow between any two neighbours, so every cell counts.
    return {"heights": [[100_000] * SIDE for _ in range(SIDE)]}
