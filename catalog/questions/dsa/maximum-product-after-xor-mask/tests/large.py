"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1 << 50
TOP_BITS = 50


def random_pairs(rng):
    # Both numbers anywhere below the limit, with the largest mask size: 2^50 masks, far too many to try.
    return {"a": rng.int(0, LIMIT - 1), "b": rng.int(0, LIMIT - 1), "n": TOP_BITS}


def random_wide(rng):
    # One number in the top half of the range and one small, so the two results start far apart.
    return {"a": rng.int(1 << 49, LIMIT - 1), "b": rng.int(0, 1 << 20), "n": TOP_BITS}
