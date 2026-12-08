"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {
        "nums1": [rng.int(1, 1_000_000) for _ in range(N)],
        "nums2": [rng.int(1, 1_000_000) for _ in range(N)],
        "k": rng.int(1, N),
    }


def many_ties(rng):
    return {
        "nums1": [rng.int(1, 50) for _ in range(N)],
        "nums2": [rng.int(1, 1_000_000) for _ in range(N)],
        "k": rng.int(1, 500),
    }


def sorted_run(rng):
    return {
        "nums1": [i + 1 for i in range(N)],
        "nums2": [rng.int(1, 1_000_000) for _ in range(N)],
        "k": rng.int(1, 100),
    }
