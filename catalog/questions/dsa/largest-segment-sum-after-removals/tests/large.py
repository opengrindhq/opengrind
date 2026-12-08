"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_order(rng):
    nums = [rng.int(1, 1_000_000_000) for _ in range(N)]
    queries = list(range(N))
    rng.shuffle(queries)
    return {"nums": nums, "remove_queries": queries}


def in_order(rng):
    return {"nums": [1_000_000_000] * N, "remove_queries": list(range(N))}


def evens_first(rng):
    nums = [rng.int(1, 1000) for _ in range(N)]
    return {"nums": nums, "remove_queries": list(range(0, N, 2)) + list(range(1, N, 2))}
