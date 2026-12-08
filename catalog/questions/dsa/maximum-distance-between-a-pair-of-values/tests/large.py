"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_pair(rng):
    # Two random non-increasing arrays: the best pair sits wherever the random values happen to line up.
    first = sorted((rng.int(1, 100000) for _ in range(N)), reverse=True)
    second = sorted((rng.int(1, 100000) for _ in range(N)), reverse=True)
    return {"nums1": first, "nums2": second}


def staircase(rng):
    # The first array falls by one each step, and the second falls by one every two steps.
    first = [100000 - i for i in range(N)]
    second = [100000 - j // 2 for j in range(N)]
    return {"nums1": first, "nums2": second}


def no_pair(rng):
    # Every value in the first array is above every value in the second, so no pair is valid.
    return {"nums1": [100000] * N, "nums2": [1] * N}
