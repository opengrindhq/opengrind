"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pair(rng):
    # Two independent random orders of all 100,000 values.
    first = list(range(N))
    second = list(range(N))
    rng.shuffle(first)
    rng.shuffle(second)
    return {"nums1": first, "nums2": second}


def identical_pair(rng):
    # Both arrays run from 0 to 99,999 in the same order.
    values = list(range(N))
    return {"nums1": values, "nums2": list(values)}


def reversed_pair(rng):
    # The second array is the first one backwards.
    values = list(range(N))
    return {"nums1": values, "nums2": values[::-1]}
