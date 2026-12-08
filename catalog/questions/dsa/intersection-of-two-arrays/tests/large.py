"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_pair(rng):
    return {"nums1": [rng.int(0, 1000) for _ in range(N)], "nums2": [rng.int(0, 1000) for _ in range(N)]}


def dense_pair(rng):
    # Few distinct values, so both lists repeat themselves and the answer holds many shared values.
    return {"nums1": [rng.int(0, 40) * 25 for _ in range(N)], "nums2": [rng.int(0, 40) * 25 for _ in range(N)]}


def disjoint_pair(rng):
    # One list holds only even values and the other only odd ones, so nothing is shared.
    return {"nums1": [2 * rng.int(0, 500) for _ in range(N)], "nums2": [2 * rng.int(0, 499) + 1 for _ in range(N)]}
