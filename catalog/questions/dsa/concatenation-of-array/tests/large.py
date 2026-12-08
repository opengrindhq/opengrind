"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(1000)]}


def max_ramp(rng):
    return {"nums": [i + 1 for i in range(1000)]}


def max_top(rng):
    return {"nums": [1000] * 1000}
