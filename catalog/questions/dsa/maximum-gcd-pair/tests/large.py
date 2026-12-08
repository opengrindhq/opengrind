"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_max(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def multiples_max(rng):
    # Values are multiples of 1,000, so many repeat and the answer is large.
    return {"nums": [rng.int(1, 100) * 1000 for _ in range(N)]}


def distinct_max(rng):
    pool = list(range(1, 100_001))
    return {"nums": rng.sample(pool, N)}
