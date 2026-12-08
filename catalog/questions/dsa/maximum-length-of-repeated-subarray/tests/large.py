"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 1000


def random_arrays(rng):
    return {
        "nums1": [rng.int(0, 100) for _ in range(LENGTH)],
        "nums2": [rng.int(0, 100) for _ in range(LENGTH)],
    }


def all_equal(rng):
    value = rng.int(0, 100)
    return {"nums1": [value] * LENGTH, "nums2": [value] * LENGTH}


def two_values(rng):
    return {
        "nums1": [rng.int(0, 1) for _ in range(LENGTH)],
        "nums2": [rng.int(0, 1) for _ in range(LENGTH)],
    }
