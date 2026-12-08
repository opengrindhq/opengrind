"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    return {"digits": [rng.int(0, 9) for _ in range(100)]}


def all_eights(rng):
    return {"digits": [8] * 100}


def cycling_digits(rng):
    return {"digits": [i % 10 for i in range(100)]}
