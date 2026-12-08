"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_lock(rng):
    # Four digits from eight symbols: 4096 codes, the most the limits allow.
    return {"n": 4, "k": 8}


def wide_lock(rng):
    # Three digits from all ten symbols: 1000 codes, with the symbol count at its limit.
    return {"n": 3, "k": 10}


def random_lock(rng):
    # Four digits from five or six symbols, picked by the seed.
    return {"n": 4, "k": rng.int(5, 6)}
