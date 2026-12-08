"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 100


def random_formulas(rng):
    variables = [[rng.int(1, 1000), rng.int(1, 1000), rng.int(1, 1000), rng.int(1, 1000)] for _ in range(COUNT)]
    return {"variables": variables, "target": rng.int(0, 1000)}


def all_same(rng):
    # Every entry is 1000 to the power 1000: its last digit is 0, so every entry has the value 0.
    return {"variables": [[1000, 1000, 1000, 1000] for _ in range(COUNT)], "target": 0}


def small_moduli(rng):
    # Random bases and exponents with small moduli, so many entries land on the target 0.
    variables = [[rng.int(1, 1000), rng.int(1, 1000), rng.int(1, 1000), rng.int(1, 9)] for _ in range(COUNT)]
    return {"variables": variables, "target": 0}
