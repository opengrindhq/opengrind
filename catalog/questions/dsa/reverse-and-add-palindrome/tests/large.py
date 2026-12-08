"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_n(rng):
    return {"n": rng.int(0, 1_000_000_000)}


def near_limit_n(rng):
    return {"n": rng.int(999_000_000, 1_000_000_000)}


def many_digits(rng):
    return {"n": rng.int(100_000_000, 999_999_999)}
