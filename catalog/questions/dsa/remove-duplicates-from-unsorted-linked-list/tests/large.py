"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 2000


def random_row(rng):
    return {"head": [rng.int(-10000, 10000) for _ in range(N)]}


def distinct_row(rng):
    vals = list(range(-10000, 10001))
    rng.shuffle(vals)
    return {"head": vals[:N]}


def same_row(rng):
    return {"head": [10000] * N}
