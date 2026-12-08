"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    return {"nums1": [rng.int(1, 6) for _ in range(N)], "nums2": [rng.int(1, 6) for _ in range(N)]}


def all_extremes(rng):
    # One side at the top of the range, the other at the bottom: the gap needs 100,000 changes of 5.
    return {"nums1": [6] * N, "nums2": [1] * N}


def mismatched_lengths(rng):
    # The long array can't come down to the short one's reach, so there is no answer.
    return {"nums1": [rng.int(5, 6) for _ in range(N)], "nums2": [rng.int(1, 2) for _ in range(3)]}
