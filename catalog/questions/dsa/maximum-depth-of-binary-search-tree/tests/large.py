"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def sorted_row(rng):
    return {"arr": list(range(1, N + 1))}


def reversed_row(rng):
    return {"arr": list(range(N, 0, -1))}


def random_row(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"arr": values}
