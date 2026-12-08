"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def slow_ones(rng):
    # One hundred equal candidates: far too many index choices to try each one.
    return {"candidates": [1] * 100, "target": 30}


def random_wide(rng):
    return {"candidates": [rng.int(1, 50) for _ in range(100)], "target": 30}


def random_dups(rng):
    return {"candidates": [rng.int(1, 6) for _ in range(100)], "target": 25}
