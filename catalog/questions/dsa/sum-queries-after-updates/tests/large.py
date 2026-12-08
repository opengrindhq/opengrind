"""Generators for the tests that need many values. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
Q = 100_000


def mid_random(rng):
    n = 60
    nums1 = [rng.int(0, 1) for _ in range(n)]
    nums2 = [rng.int(0, 1000) for _ in range(n)]
    queries = []
    for _ in range(80):
        kind = rng.int(1, 3)
        if kind == 1:
            left = rng.int(0, n - 1)
            queries.append([1, left, rng.int(left, n - 1)])
        elif kind == 2:
            queries.append([2, rng.int(0, 1000), 0])
        else:
            queries.append([3, 0, 0])
    return {"nums1": nums1, "nums2": nums2, "queries": queries}


def random_mix(rng):
    nums1 = [rng.int(0, 1) for _ in range(N)]
    nums2 = [rng.int(0, 1_000_000_000) for _ in range(N)]
    queries = []
    for _ in range(Q):
        kind = rng.int(1, 3)
        if kind == 1:
            left = rng.int(0, N - 1)
            queries.append([1, left, rng.int(left, N - 1)])
        elif kind == 2:
            queries.append([2, rng.int(0, 1_000_000), 0])
        else:
            queries.append([3, 0, 0])
    return {"nums1": nums1, "nums2": nums2, "queries": queries}


def all_ones_big(rng):
    # Every place holds 1 and every add is the largest p, so the sums grow as large as the limits allow.
    kinds = [2] * 80_000 + [3] * 20_000
    rng.shuffle(kinds)
    queries = [[2, 1_000_000, 0] if kind == 2 else [3, 0, 0] for kind in kinds]
    return {"nums1": [1] * N, "nums2": [1_000_000_000] * N, "queries": queries}


def flip_heavy(rng):
    # Wide flips that cover most of the array, mixed with a few adds and sums.
    nums1 = [rng.int(0, 1) for _ in range(N)]
    nums2 = [rng.int(0, 1000) for _ in range(N)]
    queries = []
    for _ in range(60_000):
        queries.append([1, rng.int(0, 1000), rng.int(N - 1000, N - 1)])
    for _ in range(20_000):
        queries.append([2, rng.int(0, 1_000_000), 0])
    for _ in range(20_000):
        queries.append([3, 0, 0])
    rng.shuffle(queries)
    return {"nums1": nums1, "nums2": nums2, "queries": queries}
