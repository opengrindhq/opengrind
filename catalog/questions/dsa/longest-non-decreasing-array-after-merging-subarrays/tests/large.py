"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_small_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def all_ones(rng):
    return {"nums": [1] * N}


def sawtooth(rng):
    return {"nums": [1 + (i % 1000) * 100 for i in range(N)]}
