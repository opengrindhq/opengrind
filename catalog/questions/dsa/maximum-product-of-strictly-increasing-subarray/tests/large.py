"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-9, 9) for _ in range(N)]}


def negative_row(rng):
    return {"nums": [rng.int(-9, -1) for _ in range(N)]}


def sawtooth_row(rng):
    # Runs climb from -9 to 9 and restart, so every run is long and mixes signs.
    return {"nums": [(i % 19) - 9 for i in range(N)]}
