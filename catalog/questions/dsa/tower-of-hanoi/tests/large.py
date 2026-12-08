"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_disks(rng):
    # The constraint limit: 2047 moves, the longest answer allowed.
    return {"n": 11}
