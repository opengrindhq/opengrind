"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_lists(rng):
    nums1 = sorted(rng.int(-10**9, 10**9) for _ in range(100_000))
    nums2 = sorted(rng.int(-10**9, 10**9) for _ in range(100_000))
    return {"nums1": nums1, "nums2": nums2, "k": 10_000}


def repeated_small(rng):
    nums1 = sorted(rng.int(-3, 3) for _ in range(100_000))
    nums2 = sorted(rng.int(-3, 3) for _ in range(100_000))
    return {"nums1": nums1, "nums2": nums2, "k": 10_000}


def skewed_lists(rng):
    nums1 = sorted(rng.int(0, 10**9) for _ in range(100_000))
    nums2 = [rng.int(-10**9, 0)]
    return {"nums1": nums1, "nums2": nums2, "k": 10_000}


def counting_lists(rng):
    return {"nums1": list(range(1, 100_001)), "nums2": list(range(1, 100_001)), "k": 10_000}
