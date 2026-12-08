"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

SIZE = 1000


def random_values(rng):
    return {"nums": [rng.int(1, 30) for _ in range(SIZE)]}


def all_thirty(rng):
    return {"nums": [30] * SIZE}


def all_ones(rng):
    return {"nums": [1] * SIZE}
