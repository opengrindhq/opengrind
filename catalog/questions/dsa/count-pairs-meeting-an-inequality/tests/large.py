"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    # Random values across the whole range, with an offset that puts about half the pairs on each side.
    nums1 = [rng.int(-10_000, 10_000) for _ in range(N)]
    nums2 = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"nums1": nums1, "nums2": nums2, "diff": rng.int(-3_000, 3_000)}


def all_qualify(rng):
    # The gap is 20,000 everywhere and the offset is 10,000, so every pair counts: 4,999,950,000 pairs.
    return {"nums1": [10_000] * N, "nums2": [-10_000] * N, "diff": 10_000}


def no_answer(rng):
    # The gaps fall as the position grows, in blocks of ten equal values, so no earlier gap is ever
    # smaller than a later one by at least one.
    nums1 = [10_000 - i // 10 for i in range(N)]
    return {"nums1": nums1, "nums2": [0] * N, "diff": -1}
