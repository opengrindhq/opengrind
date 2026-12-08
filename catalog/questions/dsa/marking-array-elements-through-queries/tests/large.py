"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_queries(rng):
    nums = [rng.int(1, 10**5) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, 3)] for _ in range(N)]
    return {"nums": nums, "queries": queries}


def all_max_values(rng):
    # Every value at the limit: the first sum alone is about 10^10, too big for 32 bits.
    nums = [10**5] * N
    queries = [[rng.int(0, N - 1), rng.int(0, 1)] for _ in range(N)]
    return {"nums": nums, "queries": queries}


def increasing_values(rng):
    nums = [i + 1 for i in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, 5)] for _ in range(N)]
    return {"nums": nums, "queries": queries}
