"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values up to a million, so most of them are unique and many queries have no partner.
    nums = [rng.int(1, 10**6) for _ in range(N)]
    queries = [rng.int(0, N - 1) for _ in range(N)]
    return {"nums": nums, "queries": queries}


def few_values(rng):
    # Only 30 distinct values, so almost every index has partners at many distances.
    nums = [rng.int(1, 30) for _ in range(N)]
    queries = [rng.int(0, N - 1) for _ in range(N)]
    return {"nums": nums, "queries": queries}


def all_equal(rng):
    # One value everywhere, and every index asked once, in random order.
    queries = list(range(N))
    rng.shuffle(queries)
    return {"nums": [10**6] * N, "queries": queries}
