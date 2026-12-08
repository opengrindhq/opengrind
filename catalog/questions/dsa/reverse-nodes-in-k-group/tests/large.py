"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def deep_pairs(rng):
    return {"head": [rng.int(0, 1000) for _ in range(5000)], "k": 2}


def random_list(rng):
    return {"head": [rng.int(0, 1000) for _ in range(4321)], "k": 7}


def whole_list(rng):
    return {"head": [rng.int(0, 1000) for _ in range(5000)], "k": 5000}


def odd_k(rng):
    return {"head": [rng.int(0, 1000) for _ in range(5000)], "k": 333}
