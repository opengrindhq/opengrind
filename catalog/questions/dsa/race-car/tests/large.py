"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_target(rng):
    return {"target": 10_000}


def random_large(rng):
    return {"target": rng.int(5_000, 8_191)}


def just_past_power(rng):
    # 2^13 + 1: just past a power of two, between the landing spots 2^13 - 1 and 2^14 - 1.
    return {"target": 8_193}
