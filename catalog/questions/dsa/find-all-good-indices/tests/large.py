"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_large(rng):
    return {"nums": [rng.int(1, 10**6) for _ in range(100000)], "k": 1000}


def valley_large(rng):
    # A falling run of 50,000 values, then a rising run. The window checks pass for a long stretch
    # on each side, so checking every window in full is too slow at this size.
    half = 50000
    down = [10**6 - i for i in range(half)]
    up = [500000 + i for i in range(half)]
    return {"nums": down + up, "k": 25000}


def ties_large(rng):
    return {"nums": [10**6] * 100000, "k": 49999}
