"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# A perfect tree with twelve full depths has 2^12 - 1 nodes. Its level-order list has no gaps.
NODES = 4095


def perfect_random(rng):
    return {"root": [rng.int(-1000, 1000) for _ in range(NODES)]}


def perfect_extremes(rng):
    return {"root": [rng.int(0, 1) * 2000 - 1000 for _ in range(NODES)]}
