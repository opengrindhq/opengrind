"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    nums2 = rng.sample(list(range(0, 10_001)), 1000)
    return {"nums1": rng.sample(nums2, 300), "nums2": nums2}


def rising_pair(rng):
    nums2 = [i * 10 for i in range(1000)]
    return {"nums1": nums2[::2], "nums2": nums2}


def falling_pair(rng):
    nums2 = [10_000 - i * 10 for i in range(1000)]
    return {"nums1": nums2[:300], "nums2": nums2}
