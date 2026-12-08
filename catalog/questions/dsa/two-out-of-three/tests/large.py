"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
POOL = list(range(1, 101))


def random_lists(rng):
    return {
        "nums1": [rng.int(1, 100) for _ in range(N)],
        "nums2": [rng.int(1, 100) for _ in range(N)],
        "nums3": [rng.int(1, 100) for _ in range(N)],
    }


def dense_lists(rng):
    # Only ten different values in each list, so every list repeats its values many times.
    return {
        "nums1": [rng.int(1, 10) for _ in range(N)],
        "nums2": [rng.int(1, 10) for _ in range(N)],
        "nums3": [rng.int(1, 10) for _ in range(N)],
    }


def spread_values(rng):
    # The middle list holds every distinct value in a shuffled order, so the answer is large.
    return {
        "nums1": [rng.int(1, 100) for _ in range(N)],
        "nums2": rng.sample(POOL, N),
        "nums3": [rng.int(1, 100) for _ in range(N)],
    }
