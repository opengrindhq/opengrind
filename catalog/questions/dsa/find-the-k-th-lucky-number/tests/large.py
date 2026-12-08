"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_k(rng):
    return {"k": rng.int(1, 1_000_000_000)}


def near_max(rng):
    return {"k": 1_000_000_000 - 7}
