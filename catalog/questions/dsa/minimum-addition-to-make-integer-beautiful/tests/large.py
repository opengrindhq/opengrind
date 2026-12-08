"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**12


def random_pair(rng):
    # Any n up to the limit with any target: most answers are small, a few are huge.
    return {"n": rng.int(1, LIMIT), "target": rng.int(1, 150)}


def near_limit(rng):
    # Just under the limit, so the rounding walks up through many nines.
    return {"n": LIMIT - rng.int(1000, 10**6), "target": rng.int(1, 9)}


def wide_random(rng):
    # Large n with a target of 1: the rounding has to reach a far-off power of ten.
    return {"n": rng.int(10**11, LIMIT - 1), "target": 1}
