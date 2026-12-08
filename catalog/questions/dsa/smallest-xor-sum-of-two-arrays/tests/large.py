"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs(rng):
    # 14 random values on each side, the most the constraints allow.
    first = [rng.int(0, 10000000) for _ in range(14)]
    second = [rng.int(0, 10000000) for _ in range(14)]
    return {"nums1": first, "nums2": second}


def limit_pairs(rng):
    # 14 values near the top of the range against 14 random values.
    first = [rng.int(9999000, 10000000) for _ in range(14)]
    second = [rng.int(0, 10000000) for _ in range(14)]
    return {"nums1": first, "nums2": second}
