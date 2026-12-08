"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 50


def random_values(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)]}


def all_fifty(rng):
    return {"nums": [50] * N}


def distinct_fifty(rng):
    values = list(range(1, 51))
    rng.shuffle(values)
    return {"nums": values}
