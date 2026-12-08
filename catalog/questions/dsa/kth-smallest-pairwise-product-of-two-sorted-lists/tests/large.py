"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def random_arrays(rng):
    nums1 = sorted(rng.sample(range(-100000, 100001), N))
    nums2 = sorted(rng.sample(range(-100000, 100001), N))
    return {"nums1": nums1, "nums2": nums2, "k": rng.int(1, N * N)}


def positive_arrays(rng):
    # All products are positive and large, so the answer needs 64-bit numbers.
    nums1 = sorted(rng.sample(range(1, 100001), N))
    nums2 = sorted(rng.sample(range(1, 100001), N))
    return {"nums1": nums1, "nums2": nums2, "k": N * N // 2}


def split_extremes(rng):
    # Half the values sit at -10^5 and half at 10^5, so most products are exactly -10^10 or 10^10.
    half = N // 2
    nums1 = [-100000] * half + [100000] * half
    nums2 = [-100000] * half + [100000] * half
    return {"nums1": nums1, "nums2": nums2, "k": 2 * half * half + 1}
