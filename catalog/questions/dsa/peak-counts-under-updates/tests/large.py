"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
Q = 100_000


def random_mix(rng):
    nums = [rng.int(1, 100_000) for _ in range(N)]
    queries = []
    for _ in range(Q):
        if rng.int(0, 2) == 0:
            queries.append([2, rng.int(0, N - 1), rng.int(1, 100_000)])
        else:
            left = rng.int(0, N - 1)
            queries.append([1, left, rng.int(left, N - 1)])
    return {"nums": nums, "queries": queries}


def zigzag_updates(rng):
    # Low and high values alternate, so almost every odd index starts as a peak.
    nums = [1 if i % 2 == 0 else 100_000 for i in range(N)]
    queries = []
    for _ in range(Q):
        if rng.int(0, 1) == 0:
            queries.append([2, rng.int(0, N - 1), rng.int(1, 100_000)])
        else:
            left = rng.int(0, N - 1)
            queries.append([1, left, rng.int(left, N - 1)])
    return {"nums": nums, "queries": queries}


def flat_ranges(rng):
    # No updates: every query asks about a wide range of equal values.
    nums = [7] * N
    queries = []
    for _ in range(Q):
        queries.append([1, rng.int(0, N // 2), rng.int(N // 2, N - 1)])
    return {"nums": nums, "queries": queries}
