"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
Q = 100_000
MAX_VALUE = 100_000


def random_queries(rng):
    nums = [rng.int(0, 3) for _ in range(N)]
    queries = []
    for _ in range(Q):
        left = rng.int(0, N - 1)
        queries.append([left, rng.int(left, N - 1)])
    return {"nums": nums, "queries": queries}


def full_cover(rng):
    # Every query covers the whole array, and every index needs all of them.
    return {"nums": [MAX_VALUE] * N, "queries": [[0, N - 1] for _ in range(Q)]}


def impossible(rng):
    nums = [rng.int(0, MAX_VALUE) for _ in range(N)]
    queries = []
    for _ in range(Q):
        left = rng.int(0, N - 1)
        queries.append([left, rng.int(left, min(N - 1, left + 50))])
    return {"nums": nums, "queries": queries}
