"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_full(rng):
    return {"arr": [rng.int(1, 30_000) for _ in range(30_000)]}


def counting_up(rng):
    return {"arr": list(range(1, 30_001))}


def all_top(rng):
    return {"arr": [30_000] * 30_000}


def few_values(rng):
    return {"arr": [rng.int(1, 3) for _ in range(30_000)]}
