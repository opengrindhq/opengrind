"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # Independent random values: few positions match, so the answer is usually small.
    n = rng.int(60000, 100000)
    nums1 = [rng.int(1, n) for _ in range(n)]
    nums2 = [rng.int(1, n) for _ in range(n)]
    return {"nums1": nums1, "nums2": nums2}


def crowded_value(rng):
    # Half of nums1 and a tenth of nums2 hold 1, so many matching positions share one value.
    n = rng.int(60000, 100000)
    nums1 = [1 if rng.int(0, 1) == 0 else rng.int(2, n) for _ in range(n)]
    nums2 = [1 if rng.int(0, 9) == 0 else rng.int(2, n) for _ in range(n)]
    return {"nums1": nums1, "nums2": nums2}


def all_same(rng):
    # Every index holds 1 in both arrays, so no swap can ever help.
    n = rng.int(90000, 100000)
    return {"nums1": [1] * n, "nums2": [1] * n}
