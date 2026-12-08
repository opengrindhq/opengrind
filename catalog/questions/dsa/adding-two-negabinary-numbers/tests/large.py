"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Two numbers of the full 1000 digits, each starting with the required 1.
    arr1 = [1] + [rng.int(0, 1) for _ in range(999)]
    arr2 = [1] + [rng.int(0, 1) for _ in range(999)]
    return {"arr1": arr1, "arr2": arr2}


def all_ones_pair(rng):
    # Every digit is 1 in both numbers: the carries chain through the whole length.
    return {"arr1": [1] * 1000, "arr2": [1] * 1000}


def alternating_pair(rng):
    # A long run of 1, 0 against a single 1 at each end: the two numbers are far apart in shape.
    return {"arr1": [1, 0] * 500, "arr2": [1] + [0] * 998 + [1]}
