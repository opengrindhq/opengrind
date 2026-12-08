"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 200


def random_pair(rng):
    return {"nums1": [rng.int(0, 9) for _ in range(N)], "nums2": [rng.int(0, 9) for _ in range(N)]}


def all_nines(rng):
    # Every value at the limit: the counts grow fast, so the modulo matters.
    return {"nums1": [9] * N, "nums2": [9] * N}


def sparse_zeros(rng):
    # Mostly zeros, so many totals repeat.
    return {
        "nums1": [rng.int(1, 9) if rng.int(0, 4) == 0 else 0 for _ in range(N)],
        "nums2": [rng.int(1, 9) if rng.int(0, 4) == 0 else 0 for _ in range(N)],
    }
