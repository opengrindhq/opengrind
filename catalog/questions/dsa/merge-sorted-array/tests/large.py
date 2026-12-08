"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # 100 real values in each list, with 100 empty slots at the end of nums1.
    first = sorted(rng.int(-1000, 1000) for _ in range(100))
    second = sorted(rng.int(-1000, 1000) for _ in range(100))
    return {"nums1": first + [0] * 100, "m": 100, "nums2": second, "n": 100}


def max_spread(rng):
    # The real part of nums1 is sorted, with both extremes; nums2 holds one value anywhere in range.
    return {
        "nums1": [-1_000_000_000] * 100 + [1_000_000_000] * 99 + [0],
        "m": 199,
        "nums2": [rng.int(-1_000_000_000, 1_000_000_000)],
        "n": 1,
    }
