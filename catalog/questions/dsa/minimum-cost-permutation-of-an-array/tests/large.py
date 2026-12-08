"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def shuffled_fourteen(rng):
    # All 14 values in a random order: the largest size the constraints allow.
    nums = list(range(14))
    rng.shuffle(nums)
    return {"nums": nums}


def reversed_fourteen(rng):
    # Values run from 13 down to 0.
    return {"nums": [13 - i for i in range(14)]}
