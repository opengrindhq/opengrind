"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_random(rng):
    return {"n": rng.int(1, 1_000_000), "m": rng.int(1, 1_000_000), "k": rng.int(0, 1_000_000)}


def large_small_k(rng):
    return {"n": rng.int(900_000, 1_000_000), "m": rng.int(900_000, 1_000_000), "k": rng.int(0, 20)}


def large_square(rng):
    n = rng.int(500_000, 1_000_000)
    return {"n": n, "m": n, "k": rng.int(0, 5)}
