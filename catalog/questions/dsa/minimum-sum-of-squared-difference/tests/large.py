"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    return {
        "nums1": [rng.int(0, 100_000) for _ in range(N)],
        "nums2": [rng.int(0, 100_000) for _ in range(N)],
        "k1": rng.int(0, 1_000_000_000),
        "k2": rng.int(0, 1_000_000_000),
    }


def small_budget_pairs(rng):
    # A budget of a few thousand steps cannot flatten 100,000 random gaps, so the leftover logic matters.
    return {
        "nums1": [rng.int(0, 100_000) for _ in range(N)],
        "nums2": [rng.int(0, 100_000) for _ in range(N)],
        "k1": rng.int(0, 1000),
        "k2": rng.int(0, 1000),
    }


def max_gap_pairs(rng):
    # Every gap is at the limit, and the budget is large but not enough to clear them all.
    return {
        "nums1": [100_000] * N,
        "nums2": [0] * N,
        "k1": 1_000_000_000,
        "k2": 1_000_000_000,
    }
