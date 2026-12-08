"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_small_k(rng):
    return {"n": 20, "k": 3}


def max_half(rng):
    # The middle size at the top of the range: the most choices there are.
    return {"n": 20, "k": 10}


def random_pair(rng):
    n = rng.int(15, 20)
    return {"n": n, "k": rng.int(1, n)}
