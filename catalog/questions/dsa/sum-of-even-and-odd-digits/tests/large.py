"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_mid(rng):
    return {"n": rng.int(10_000_000, 99_999_999)}


def random_big(rng):
    return {"n": rng.int(100_000_000, 999_999_998)}
