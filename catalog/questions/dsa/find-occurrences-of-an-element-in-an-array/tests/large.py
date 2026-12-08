"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    nums = [rng.int(1, 10_000) for _ in range(N)]
    queries = [rng.int(1, 100_000) for _ in range(N)]
    return {"nums": nums, "queries": queries, "x": rng.int(1, 10_000)}


def same_value_shuffled_queries(rng):
    queries = [i + 1 for i in range(N)]
    rng.shuffle(queries)
    return {"nums": [10_000] * N, "queries": queries, "x": 10_000}


def one_match_at_end(rng):
    return {"nums": [1] * (N - 1) + [2], "queries": [rng.int(2, 100_000) for _ in range(N)], "x": 2}
