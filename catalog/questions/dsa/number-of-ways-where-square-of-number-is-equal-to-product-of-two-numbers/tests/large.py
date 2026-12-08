"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def dense_small(rng):
    # Small values repeat a lot, so many products equal a square.
    return {"nums1": [rng.int(1, 60) for _ in range(N)], "nums2": [rng.int(1, 60) for _ in range(N)]}


def wide_random(rng):
    return {"nums1": [rng.int(1, 100_000) for _ in range(N)], "nums2": [rng.int(1, 100_000) for _ in range(N)]}


def all_ones(rng):
    # Every triplet works: 2 * 1000 * C(1000, 2) = 999,000,000.
    return {"nums1": [1] * N, "nums2": [1] * N}
