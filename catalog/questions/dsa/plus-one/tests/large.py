"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def long_nines(rng):
    return {"digits": [9] * N}


def long_random(rng):
    return {"digits": [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(N - 1)]}


def long_ends_nines(rng):
    return {"digits": [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(N - 61)] + [9] * 60}
