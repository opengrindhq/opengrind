"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_ones(rng):
    return {"nums1": [1] * N, "nums2": [1] * N, "k": 1}


def random_pairs(rng):
    return {
        "nums1": [rng.int(1, 1_000_000) for _ in range(N)],
        "nums2": [rng.int(1, 1_000_000) for _ in range(N)],
        "k": rng.int(1, 1_000),
    }


def dense_values(rng):
    # Small values repeat a lot, so many pairs are good and many positions share a value.
    return {
        "nums1": [rng.int(1, 1_000) for _ in range(N)],
        "nums2": [rng.int(1, 1_000) for _ in range(N)],
        "k": 1,
    }


def no_match_large(rng):
    # Every nums2 value times k is above 10^6, the largest value nums1 can hold.
    return {
        "nums1": [rng.int(1, 1_000_000) for _ in range(N)],
        "nums2": [rng.int(1_001, 1_000_000) for _ in range(N)],
        "k": 1_000,
    }
