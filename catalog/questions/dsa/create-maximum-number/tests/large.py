"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_max(rng):
    return {
        "nums1": [rng.int(0, 9) for _ in range(500)],
        "nums2": [rng.int(0, 9) for _ in range(500)],
        "k": 500,
    }


def random_long_k(rng):
    # k close to m + n: most digits from both lists are kept, so the merge does most of the work.
    return {
        "nums1": [rng.int(0, 9) for _ in range(500)],
        "nums2": [rng.int(0, 9) for _ in range(500)],
        "k": 997,
    }


def skewed_large(rng):
    return {
        "nums1": [rng.int(0, 9) for _ in range(500)],
        "nums2": [rng.int(0, 9) for _ in range(12)],
        "k": 400,
    }
