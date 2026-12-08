"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def large_limit(rng):
    return {"days": 1_000_000_000}


def large_power(rng):
    return {"days": 2 ** 29}


def large_random(rng):
    return {"days": rng.int(100_000_000, 999_999_999)}
