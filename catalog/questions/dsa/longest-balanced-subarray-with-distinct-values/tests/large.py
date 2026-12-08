"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100000


def random_pairs(rng):
    return {"nums": [[rng.int(0, 2), rng.int(0, 1000000000)] for _ in range(N)]}


def distinct_cycle(rng):
    values = list(range(N))
    rng.shuffle(values)
    return {"nums": [[i % 3, values[i]] for i in range(N)]}


def descending_values(rng):
    return {"nums": [[i % 3, 1000000000 - i] for i in range(N)]}


def small_random(rng):
    return {"nums": [[rng.int(0, 2), rng.int(0, 5)] for _ in range(12)]}
