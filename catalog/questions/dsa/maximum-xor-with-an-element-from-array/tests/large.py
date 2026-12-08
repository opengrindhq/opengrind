"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_full(rng):
    nums = [rng.int(0, 10**9) for _ in range(N)]
    queries = [[rng.int(0, 10**9), rng.int(0, 10**9)] for _ in range(N)]
    return {"nums": nums, "queries": queries}


def limits_near_top(rng):
    # Numbers and limits crowd the top of the range, where the largest values are.
    nums = [rng.int(10**9 - 10**6, 10**9) for _ in range(N)]
    queries = [[rng.int(0, 10**9), 10**9 - rng.int(0, 10**4)] for _ in range(N)]
    return {"nums": nums, "queries": queries}


def small_values(rng):
    # Few distinct values, so many repeats and many queries with no qualifying number.
    nums = [rng.int(0, 100) for _ in range(N)]
    queries = [[rng.int(0, 100), rng.int(0, 100)] for _ in range(N)]
    return {"nums": nums, "queries": queries}
