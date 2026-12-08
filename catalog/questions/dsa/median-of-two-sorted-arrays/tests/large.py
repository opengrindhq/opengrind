"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**6
LEN = 1000


def _sorted_values(rng, count):
    return sorted(rng.int(-LIMIT, LIMIT) for _ in range(count))


def random_both(rng):
    return {"nums1": _sorted_values(rng, LEN), "nums2": _sorted_values(rng, LEN)}


def one_list_full(rng):
    # One list empty, the other at its largest allowed length.
    return {"nums1": [], "nums2": _sorted_values(rng, LEN)}


def split_extremes(rng):
    # Half the numbers at the bottom of the range, half at the top: the median is the average of the two ends.
    return {"nums1": [-LIMIT] * LEN, "nums2": [LIMIT] * LEN}


def lopsided(rng):
    return {"nums1": _sorted_values(rng, 400), "nums2": _sorted_values(rng, LEN)}
