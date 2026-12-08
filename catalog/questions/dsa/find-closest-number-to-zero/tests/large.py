"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_wide(rng):
    return {"nums": [rng.int(-100000, 100000) for _ in range(1000)]}


def many_ties(rng):
    # Every positive value has its negative partner, so most of the closest pairs are ties.
    half = [rng.int(1, 100000) for _ in range(500)]
    nums = half + [-x for x in half]
    rng.shuffle(nums)
    return {"nums": nums}


def at_the_limits(rng):
    # Values sit at the limits, with one random value somewhere in the middle of the range.
    nums = [100000 if rng.int(0, 1) == 0 else -100000 for _ in range(999)]
    nums.append(rng.int(-100000, 100000))
    rng.shuffle(nums)
    return {"nums": nums}
