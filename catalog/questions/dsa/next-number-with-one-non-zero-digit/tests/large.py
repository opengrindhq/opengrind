"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_big(rng):
    return {"n": rng.int(1, 10**18)}


def nine_lead(rng):
    # Eighteen digits, starting with 9.
    return {"n": 9 * 10**17 + rng.int(0, 10**17 - 1)}


def one_lead(rng):
    # Eighteen digits, starting with 1.
    return {"n": 10**17 + rng.int(0, 10**17 - 1)}
