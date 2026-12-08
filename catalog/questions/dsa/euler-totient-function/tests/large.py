"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_prime(rng):
    return {"n": 999999937}


def big_random(rng):
    return {"n": rng.int(500_000_000, 1_000_000_000)}


def big_power(rng):
    return {"n": 536870912}
