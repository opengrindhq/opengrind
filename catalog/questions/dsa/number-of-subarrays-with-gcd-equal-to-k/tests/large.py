"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_at_limit(rng):
    return {"nums": [10**9] * 1000, "k": 10**9}


def multiples_of_six(rng):
    return {"nums": [6 * rng.int(1, 100000) for _ in range(1000)], "k": 6}


def random_values(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(1000)], "k": 1}
