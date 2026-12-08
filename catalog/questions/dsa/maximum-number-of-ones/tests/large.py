"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_random(rng):
    n = rng.int(1, 1000)
    return {"width": 1000, "height": 1000, "n": n, "limit": rng.int(0, n * n)}


def big_full(rng):
    return {"width": 1000, "height": 1000, "n": 1000, "limit": 1000000}


def big_odd(rng):
    n = rng.int(900, 999)
    return {"width": 999, "height": 1000, "n": n, "limit": rng.int(0, n * n)}
