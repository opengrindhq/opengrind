"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def random_long(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "k": rng.int(1, N // 2)}


def shuffled_distinct_long(rng):
    values = list(range(1, 1001))
    return {"nums": rng.sample(values, N), "k": N // 2}


def all_top_long(rng):
    return {"nums": [1000] * N, "k": 1}
