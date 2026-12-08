"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_lists(rng):
    return {
        "nums1": [rng.int(0, 1000) for _ in range(N)],
        "nums2": [rng.int(0, 1000) for _ in range(N)],
    }


def heavy_overlap(rng):
    # Both lists draw from the same four values, so the answer is nearly as long as the inputs.
    pool = [rng.int(0, 1000) for _ in range(4)]
    return {
        "nums1": [pool[rng.int(0, 3)] for _ in range(N)],
        "nums2": [pool[rng.int(0, 3)] for _ in range(N)],
    }


def all_max(rng):
    # Every value at the limit: the answer is 1000 copies of 1000.
    return {"nums1": [1000] * N, "nums2": [1000] * N}
