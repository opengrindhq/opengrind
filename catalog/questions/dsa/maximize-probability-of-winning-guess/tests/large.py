"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LIMIT = 1_000_000_000


def large_random_high(rng):
    n = rng.int(900_000_000, LIMIT)
    return {"n": n, "rival": rng.int(1, n)}


def large_random_low(rng):
    n = rng.int(900_000_000, LIMIT)
    return {"n": n, "rival": rng.int(1, 1000)}


def large_near_middle(rng):
    return {"n": LIMIT, "rival": rng.int(499_000_000, 501_000_000)}
