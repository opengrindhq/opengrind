"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by parameter name. Expected outputs are computed by the build, never written here."""


def all_top(rng):
    return {"answers": [999] * 1000}


def random_replies(rng):
    return {"answers": [rng.int(0, 999) for _ in range(1000)]}


def few_replies(rng):
    return {"answers": [rng.int(0, 20) for _ in range(1000)]}
