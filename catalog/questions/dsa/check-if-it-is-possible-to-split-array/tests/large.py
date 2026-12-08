"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(100)], "m": rng.int(1, 200)}


def small_values(rng):
    # Every pair sums to at most 6, so with m of 7 the answer is false, yet the whole list is large.
    return {"nums": [rng.int(1, 3) for _ in range(100)], "m": 7}


def max_values(rng):
    return {"nums": [100] * 100, "m": 200}
