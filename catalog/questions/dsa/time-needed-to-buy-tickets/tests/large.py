"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_queue(rng):
    return {"tickets": [100] * 100, "k": 37}


def random_queue(rng):
    return {"tickets": [rng.int(1, 100) for _ in range(100)], "k": rng.int(0, 99)}
