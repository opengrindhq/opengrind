"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 500


def random_pair(rng):
    return {
        "nums1": [rng.int(-1000, 1000) for _ in range(SIZE)],
        "nums2": [rng.int(-1000, 1000) for _ in range(SIZE)],
    }


def skewed_pair(rng):
    # A long first array against a very short second one.
    return {
        "nums1": [rng.int(-1000, 1000) for _ in range(SIZE)],
        "nums2": [rng.int(-1000, 1000) for _ in range(3)],
    }


def negative_pair(rng):
    # Every value is negative, so the best score is the one that loses the least.
    return {
        "nums1": [rng.int(-1000, -1) for _ in range(SIZE)],
        "nums2": [rng.int(-1000, -1) for _ in range(SIZE)],
    }
