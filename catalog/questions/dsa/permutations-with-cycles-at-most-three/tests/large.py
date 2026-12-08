"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_top(rng):
    return {"n": rng.int(99_990, 100_000)}


def big_mid(rng):
    return {"n": rng.int(60_000, 89_999)}


def big_low(rng):
    return {"n": rng.int(20_000, 59_999)}
