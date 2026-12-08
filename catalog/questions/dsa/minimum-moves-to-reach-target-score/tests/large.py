"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_target(rng):
    return {"target": rng.int(1, 10**9), "max_doubles": rng.int(0, 100)}


def near_limit(rng):
    return {"target": rng.int(9 * 10**8, 10**9), "max_doubles": 100}
