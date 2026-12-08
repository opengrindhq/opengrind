"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_pairs(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def falling_run(rng):
    # Values fall from 1000 to -960, so every adjacent pair is out of order at the start.
    return {"nums": [1000 - 40 * i for i in range(N)]}


def zigzag(rng):
    return {"nums": [1000 if i % 2 == 0 else -1000 for i in range(N)]}
