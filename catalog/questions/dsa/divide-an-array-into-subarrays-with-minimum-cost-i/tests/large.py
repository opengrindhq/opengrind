"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 50


def random_long(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)]}


def descending_long(rng):
    return {"nums": [50 - i for i in range(N)]}


def shuffled_distinct_long(rng):
    values = list(range(1, 51))
    rng.shuffle(values)
    return {"nums": values}
