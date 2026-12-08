"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def near_limit(rng):
    return {"n": rng.int(900_000_000, 999_999_999)}


def random_large(rng):
    return {"n": rng.int(1, 1_000_000_000)}


def power_edge(rng):
    # Leading digit is 1 with eight digits below it, so the top place is short and the partial block matters.
    return {"n": rng.int(100_000_000, 199_999_999)}
