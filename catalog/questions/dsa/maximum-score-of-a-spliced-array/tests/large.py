"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_arrays(rng):
    return {
        "nums1": [rng.int(1, 10_000) for _ in range(N)],
        "nums2": [rng.int(1, 10_000) for _ in range(N)],
    }


def rising_falling(rng):
    # nums1 rises steadily while nums2 falls, so the best stretch to swap is the long first half, where nums2 is ahead.
    rising = [1 + i * 9_999 // (N - 1) for i in range(N)]
    return {"nums1": rising, "nums2": [10_001 - x for x in rising]}


def top_limit(rng):
    # Every value at the limit: the largest possible sums.
    return {"nums1": [10_000] * N, "nums2": [10_000] * N}
