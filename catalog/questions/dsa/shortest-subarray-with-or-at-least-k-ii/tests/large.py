"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random(rng):
    nums = [rng.int(0, 1_000_000_000) for _ in range(200_000)]
    return {"nums": nums, "k": rng.int(100_000_000, 1_000_000_000)}


def max_ones(rng):
    return {"nums": [1] * 200_000, "k": 2}


def max_long(rng):
    # The first and last numbers carry the two bits needed; everything between is zero.
    return {"nums": [1] + [0] * 199_998 + [2], "k": 3}
