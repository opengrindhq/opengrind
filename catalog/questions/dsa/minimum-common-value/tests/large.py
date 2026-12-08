"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def disjoint_lists(rng):
    # Even values in one list, odd values in the other: nothing is shared.
    return {"nums1": [2 * i for i in range(1, N + 1)], "nums2": [2 * i + 1 for i in range(N)]}


def tail_match(rng):
    # Even values in nums1; nums2 holds odd values, then the last even value, so the one shared value sits at the end.
    return {"nums1": [2 * i for i in range(1, N + 1)], "nums2": [2 * i + 1 for i in range(N - 1)] + [2 * N]}


def random_overlap(rng):
    return {
        "nums1": sorted(rng.int(1, 10**9) for _ in range(N)),
        "nums2": sorted(rng.int(1, 10**9) for _ in range(N)),
    }
