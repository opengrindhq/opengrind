"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_n(rng):
    return {"n": rng.int(1, 10**9)}


def random_big_n(rng):
    return {"n": rng.int(5 * 10**8, 10**9)}


def multiple_of_big_power(rng):
    # A multiple of 2^20 no larger than 10^9, so the answer is at least 21.
    return {"n": rng.int(1, 953) * 2**20}
